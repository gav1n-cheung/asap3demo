using Asap3.Core.Domain;
using Asap3.Core.Infrastructure.TcpIp;

namespace Asap3.UI.Services
{
    public interface IProtocolFactory
    {
        IAsap3Protocol Create(int timeoutMs);
    }

    public class ProtocolFactory : IProtocolFactory
    {
        public IAsap3Protocol Create(int timeoutMs) => new TcpIpProtocol(timeoutMs);
    }
}