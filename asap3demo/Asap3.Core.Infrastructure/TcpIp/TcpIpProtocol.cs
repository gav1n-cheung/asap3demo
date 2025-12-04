using Asap3.Core.Domain;
using System.Net;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public class TcpIpProtocol : IAsap3Protocol
    {
        public bool IsConnected => throw new NotImplementedException();

        public event EventHandler<IAsap3Message>? MessageReceived;

        public Task<bool> ConnectAsync(DnsEndPoint host)
        {
            throw new NotImplementedException();
        }

        public byte[] CreateMessageBytes(IAsap3Message message)
        {
            throw new NotImplementedException();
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
    }
}
