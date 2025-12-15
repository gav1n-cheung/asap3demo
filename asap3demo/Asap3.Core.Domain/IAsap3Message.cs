namespace Asap3.Core.Domain
{
    public interface IAsap3Message
    {
        public ushort Length { get; }
        public ushort CheckSum { get; }
    }
    public interface IAsap3CommandAuSy: IAsap3Message
    {
        Command Command { get; }
        byte[] Parameter { get; } 
    }
    public interface IAsap3MessageMc: IAsap3Message
    {
        Status Status { get; }
        byte[] Data { get; }
        public bool CheckNotify();
        public bool CheckExecuteResult();
    }
} 