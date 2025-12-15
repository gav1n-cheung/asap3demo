
namespace Asap3.Core.Domain
{
    public interface IMessageParser
    {
        public IAsap3MessageMc ParseMcMessage(ReadOnlySpan<byte> rawMessage);
        public byte[] ParseAuSyCommand(IAsap3CommandAuSy rawCommand);
    }
}
