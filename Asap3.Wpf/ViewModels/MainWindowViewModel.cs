using Prism.Mvvm;
using Prism.Commands;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Asap3.Core.Domain;
using Asap3.UI.Services;
using Asap3.Application;

namespace Asap3.UI.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly ICommandFactory _commandFactory;
        private readonly IMessageParser _messageParser;
        private readonly Asap3ClientUseCase _asap3Client;
        private CancellationTokenSource _cts = new();

        // Bindings
        private string _serverIp = "127.0.0.1";
        public string ServerIp { get => _serverIp; set => SetProperty(ref _serverIp, value); }

        private int _serverPort = 60000;
        public int ServerPort { get => _serverPort; set => SetProperty(ref _serverPort, value); }

        private int _timeoutMs = 3000;
        public int TimeoutMs { get => _timeoutMs; set => SetProperty(ref _timeoutMs, value); }

        private bool _isConnected;
        public bool IsConnected { get => _isConnected; set => SetProperty(ref _isConnected, value); }

        private bool _canConnect = true;
        public bool CanConnect { get => _canConnect; set => SetProperty(ref _canConnect, value); }

        private string _statusLog = string.Empty;
        public string StatusLog { get => _statusLog; set => SetProperty(ref _statusLog, value); }

        private string _busyMessage = string.Empty;
        public string BusyMessage { get => _busyMessage; set => SetProperty(ref _busyMessage, value); }

        public DelegateCommand ConnectCommand { get; } 
        public DelegateCommand SendCommand { get; }
        public DelegateCommand ReceviceCommand { get; }
        public DelegateCommand DisconnectCommand { get; }

        public MainWindowViewModel(Asap3ClientUseCase asap3Client, IAsap3ModuleFactory moduleFactory)
        {
            _asap3Client = asap3Client?? throw new ArgumentException(nameof(asap3Client));
            _commandFactory = moduleFactory?.CreateCommandFactory()??throw new ArgumentException(nameof(moduleFactory));
            _messageParser = moduleFactory?.CreateMessageParser()??throw new ArgumentException(nameof(moduleFactory));

            ConnectCommand = new DelegateCommand(async () => await ConnectAsync(), CanExecuteConnect)
                .ObservesProperty(() => CanConnect);
            SendCommand =new DelegateCommand(async () => await SendCommandAndGetResponse(BuildTestCommand()), () => IsConnected)
                .ObservesProperty(() => IsConnected);
            ReceviceCommand = new DelegateCommand(() => { /* Implement receive logic if needed */ }, () => IsConnected)
                .ObservesProperty(() => IsConnected);
            DisconnectCommand = new DelegateCommand(async () => await DisConnectAsync(), () => IsConnected)
                .ObservesProperty(() => IsConnected);
        }

        private bool CanExecuteConnect() => CanConnect;

        private async Task ConnectAsync()
        {
            var host = new IPEndPoint(IPAddress.Parse(ServerIp), ServerPort);
            if (await _asap3Client.ConnectAsync(host))
            {
                IsConnected = true;
                CanConnect = false;
            }
        }

        private async Task DisConnectAsync()
        {
            if(await _asap3Client.DisconnectAsync())
            {
                IsConnected = false;
                CanConnect = true;
            }
        }

        private async Task<(IAsap3Message notify, IAsap3Message result)?> SendCommandAndGetResponse(IAsap3CommandAuSy command)
        {
            return _asap3Client.SendCommandAndExecuteAsync(
                 BuildTestCommand(),
                 TimeSpan.FromMilliseconds(TimeoutMs),
                 TimeSpan.FromMilliseconds(TimeoutMs),
                 _cts.Token).Result;
        }

        private void AppendStatus(string text)
        {
            StatusLog += $"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}";
        }

        private IAsap3CommandAuSy BuildTestCommand()
        {
            return _commandFactory.CreateReadCommand(CommandEnum.Init, Array.Empty<byte>());
        }

        private string FormatMessage(IAsap3Message msg)
        {
            // 将消息转为可读文本显示到 UI
            return msg.ToString();
        }
    }
}