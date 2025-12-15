using Prism.Mvvm;
using Prism.Commands;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Asap3.Core.Domain;
using Asap3.UI.Services;

namespace Asap3.UI.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IProtocolFactory _protocolFactory;
        private IAsap3Protocol? _protocol;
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

        // Commands
        public DelegateCommand ConnectCommand { get; }
        public DelegateCommand SendCommand { get; }
        public DelegateCommand ReceiveCommand { get; }
        public DelegateCommand DisconnectCommand { get; }

        public MainWindowViewModel(IProtocolFactory protocolFactory)
        {
            _protocolFactory = protocolFactory;

            ConnectCommand = new DelegateCommand(async () => await ConnectAsync(), CanExecuteConnect)
                .ObservesProperty(() => CanConnect);
            SendCommand = new DelegateCommand(async () => await SendAsync(), () => IsConnected)
                .ObservesProperty(() => IsConnected);
            ReceiveCommand = new DelegateCommand(async () => await ReceiveAsync(), () => IsConnected)
                .ObservesProperty(() => IsConnected);
            DisconnectCommand = new DelegateCommand(async () => await DisconnectAsync(), () => IsConnected)
                .ObservesProperty(() => IsConnected);
        }

        private bool CanExecuteConnect() => CanConnect;

        private async Task ConnectAsync()
        {
            try
            {
                BusyMessage = "Connecting...";
                CanConnect = false;

                _protocol?.Dispose();
                _protocol = _protocolFactory.Create(TimeoutMs);

                var ep = new IPEndPoint(IPAddress.Parse(ServerIp), ServerPort);
                var ok = await _protocol.ConnectAsync(ep).ConfigureAwait(false);
                IsConnected = ok;
                AppendStatus(ok ? $"Connected to {ServerIp}:{ServerPort}" : "Connect failed");
            }
            catch (Exception ex)
            {
                AppendStatus($"Connect error: {ex.Message}");
                IsConnected = false;
            }
            finally
            {
                BusyMessage = "";
                CanConnect = !IsConnected;
            }
        }

        private async Task SendAsync()
        {
            if (!IsConnected || _protocol == null) return;
            try
            {
                BusyMessage = "Sending command...";

                CancellationToken ct = new CancellationToken();

                // TODO: 构造你的 AuSy 命令对象
                IAsap3CommandAuSy command = BuildTestCommand();

                var payload = _protocol.CreateMessageBytes(command);
                var ok = await _protocol.SendMessageAsync(payload,ct).ConfigureAwait(false);
                AppendStatus(ok ? "Command sent." : "Send failed.");
            }
            catch (Exception ex)
            {
                AppendStatus($"Send error: {ex.Message}");
            }
            finally
            {
                BusyMessage = "";
            }
        }

        private async Task ReceiveAsync()
        {
            if (!IsConnected || _protocol == null) return;
            try
            {
                BusyMessage = "Receiving...";
                CancellationToken ct = new CancellationToken();
                var bytes = await _protocol.ReceiveMessageAsync(ct).ConfigureAwait(false);
                if (bytes.Length == 0)
                {
                    AppendStatus("No data or server closed.");
                    return;
                }
                var msg = _protocol.ParseMessage(bytes);
                // TODO: 展示/处理 msg
                AppendStatus($"Received message: {FormatMessage(msg)}");
            }
            catch (Exception ex)
            {
                AppendStatus($"Receive error: {ex.Message}");
            }
            finally
            {
                BusyMessage = "";
            }
        }

        private async Task DisconnectAsync()
        {
            try
            {
                BusyMessage = "Disconnecting...";
                if (_protocol != null)
                {
                    await _protocol.DisconnectAsync().ConfigureAwait(false);
                    _protocol.Dispose();
                    _protocol = null;
                }
                IsConnected = false;
                CanConnect = true;
                AppendStatus("Disconnected.");
            }
            catch (Exception ex)
            {
                AppendStatus($"Disconnect error: {ex.Message}");
            }
            finally
            {
                BusyMessage = "";
            }
        }

        private void AppendStatus(string text)
        {
            StatusLog += $"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}";
        }

        private IAsap3CommandAuSy BuildTestCommand()
        {
            // 构造一个最简单的测试命令（替换为你的真实 ASAP3 命令）
            throw new NotImplementedException("Build your AuSy command here.");
        }

        private string FormatMessage(IAsap3Message msg)
        {
            // 将消息转为可读文本显示到 UI
            return msg.ToString();
        }
    }
}