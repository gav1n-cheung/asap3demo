
namespace Asap3.Core.Domain
{
    public interface IMessageParser
    {
        public IAsap3MessageMc ParseMessage(byte[] rawMessage);
        public byte[] ParseCommand(IAsap3MessageAuSy rawCommand);
    }
}
