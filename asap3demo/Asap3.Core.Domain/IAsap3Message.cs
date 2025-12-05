namespace Asap3.Core.Domain
{
    public interface IAsap3Message
    {
        public ushort Length { get; }
        public byte[] RawData { get; }
        public short CheckSum { get; }
    }
    public interface IAsap3MessageAuSy: IAsap3Message
    {
        Command Command { get; }
        byte[] Parameter { get; } 
    }
    public interface IAsap3MessageMc: IAsap3Message
    {
        Status Status { get; }
        byte[] Data { get; }
    }
} 