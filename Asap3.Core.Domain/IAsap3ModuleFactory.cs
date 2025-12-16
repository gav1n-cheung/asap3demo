
namespace Asap3.Core.Domain
{
    public interface IAsap3ModuleFactory
    {
        IAsap3Protocol CreateProtocol();
        IMessageParser CreateMessageParser();
        ICommandFactory CreateCommandFactory();
    }
}
