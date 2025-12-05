using Asap3.Core.Domain;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public class TcpIpProtocol : IAsap3Protocol
    {
        
        private TcpClient _client = new TcpClient();
        private int _timeoutMs = 5000; 

        public bool IsConnected => _client.Connected;

        public event EventHandler<IAsap3Message>? MessageReceived;

        public async Task<bool> ConnectAsync(DnsEndPoint host, int timeoutMs)
        {
            try
            {
                await _client.ConnectAsync(host.Host, host.Port).WaitAsync(TimeSpan.FromMilliseconds(timeoutMs));
                return _client.Connected;
            }catch (OperationCanceledException)
            {
                return false;
            }catch (Exception ex)
            {
                return false;
            }
        }

        public Task<bool> ConnectAsync(DnsEndPoint host)
        {
            throw new NotImplementedException();
        }

        public byte[] CreateMessageBytes(IAsap3MessageAuSy message)
        {
        }

        public Task DisconnectAsync()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public IAsap3Message ParseMessage(ReadOnlySpan<byte> data)
        {
            throw new NotImplementedException();
        }

        public Task<IAsap3Message?> ReceiveMessageAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendMessageAysnc(IAsap3Message message)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendMessageAysnc(IAsap3MessageAuSy message)
        {
            throw new NotImplementedException();
        }
    }
}
