using Asap3.Core.Domain;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public class TcpIpProtocol : IAsap3Protocol
    {

        private TcpClient? _client;
        private readonly TcpIpMessageParser _messageParser;
        private CancellationTokenSource _lifetimeCts = new CancellationTokenSource();
        private readonly ConcurrentBag<Task> _pendingTask = new();
        private bool _disposed = false;
        private int _timeoutMs;

        public bool IsConnected => _client.Connected;
        public CancellationToken CancellationToken => _lifetimeCts.Token;

        public event EventHandler<IAsap3Message>? MessageReceived;
        
        public TcpIpProtocol(int timeOutMs)
        {
            _client = new TcpClient();
            _timeoutMs = timeOutMs;
            _messageParser = new TcpIpMessageParser();
        }

        public async Task<bool> ConnectAsync(IPEndPoint host)
        {
            using var opCts = CancellationTokenSource.CreateLinkedTokenSource(_lifetimeCts.Token);
            if (_timeoutMs > 0) opCts.CancelAfter(TimeSpan.FromMilliseconds(_timeoutMs));

            var client = _client ?? new TcpClient();

            try
            {
                await client.ConnectAsync(host, opCts.Token).ConfigureAwait(false);
                _client = client;
                return true;
            }
            catch (OperationCanceledException)
            {
                try { client?.Close(); } catch { }
                client?.Dispose();
                client = null;
                return false;
            }
            catch (SocketException)
            {
                try { client?.Close(); } catch { }
                client?.Dispose();
                client = null;
                return false;
            }
            catch
            {
                try { client?.Close(); } catch { }
                client?.Dispose();
                client = null;
                return false;
            }
        }

        public Task<bool> DisconnectAsync()
        {
            try
            {
                try { _client?.Client?.Shutdown(SocketShutdown.Both); }
                catch (SocketException) { }
                catch(ObjectDisposedException) { }
                _client?.Dispose();
                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public byte[] CreateMessageBytes(IAsap3CommandAuSy message) => _messageParser.ParseAuSyCommand(message);
        public IAsap3MessageMc ParseMessage(ReadOnlySpan<byte> data) => _messageParser.ParseMcMessage(data);
        public async Task<bool> SendMessageAsync(byte[] sendMessage, CancellationToken ct)
        {
            if (sendMessage == null || sendMessage.Length == 0)
                throw new ArgumentNullException(nameof(sendMessage)+" is not available.");
            if (_client == null || !_client.Connected)
                throw new InvalidOperationException("Not connected to server.");
            var stream = _client.GetStream();
            if (stream == null)
                throw new InvalidOperationException("NetworkStream is nota available.");
            try
            {
                await stream.WriteAsync(sendMessage, 0, sendMessage.Length, ct).ConfigureAwait(false);
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            catch (IOException)
            {
                return false;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
        }

        public async Task<byte[]> ReceiveMessageAsync(CancellationToken ct)
        {
            if (_client == null) throw new OperationCanceledException("The client is not avaliable.");
            var stream = _client.GetStream();
            if (stream == null) throw new OperationCanceledException("The streamNetWork is not avaliable.");

            byte[] buffer = new byte[4096];

            try
            {
                int bytesRead = await stream.ReadAsync(buffer, ct).ConfigureAwait(false);
                if (bytesRead == 0) return Array.Empty<byte>();
                var result = new byte[bytesRead];
                Buffer.BlockCopy(buffer, 0, result, 0, bytesRead);
                return result;
            }
            catch(OperationCanceledException)
            {
                return  Array.Empty<byte>();
            }
            catch (IOException)
            {
                return Array.Empty<byte>();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (_disposed) return;
            _disposed = true;
            if (disposing)
            {
                try { _lifetimeCts.Cancel(); } catch { }
                try { _client?.Client?.Shutdown(SocketShutdown.Both); } catch { }
                try { _client?.Close(); } catch { }
                try { _client?.Dispose(); } catch { }
                try { _lifetimeCts.Dispose(); } catch { }
            }
        }
    }
}
