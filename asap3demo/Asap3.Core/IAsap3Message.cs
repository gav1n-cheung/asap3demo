namespace Asap3.Core.Domain
{
    public interface IAsap3Message
    {
        int Length { get; }
        byte[] RawData { get; }
        byte CheckSum { get; }
    }
    public interface IAsap3MessageAuSy: IAsap3Message
    {
        byte Command { get; }
        byte[] Parameter { get; } 
    }
    public interface IAsap3MessageMc: IAsap3Message
    {
        StatusMessage Status { get; }
        byte[] Data { get; }
    }
} 