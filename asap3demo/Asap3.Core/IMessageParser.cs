
namespace Asap3.Core.Domain
{
    public interface IMessageParser
    {
        byte[] GetSendCommand(int command, byte[] parameter);
    }
}
