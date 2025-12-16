
namespace Asap3.Core.Domain
{
    public enum CommandEnum : ushort
    {
        Init = 2,
        Identify = 20,
        SelectA2lFile = 3,
        SwitchOnline = 4,
        SetOnlineAcquireList = 12,
        GetParameter = 14,
        SetParameter = 15,
        GetOnlineData = 19,
    }
    // struct而不是class，表示按值存储，性能好
    public readonly record struct Command(CommandEnum CommandType)
    {
        //    public CommandEnum CommandType { get; }
        //    public Command(CommandEnum commandType)
        //{
        //    CommandType = commandType;
        //}
        public static ReadOnlySpan<byte> ToBytesRaw(Command command)
        {
            ushort rawCommand = (ushort)command.CommandType;
            return new byte[] {
                (byte)((rawCommand >> 8) & 0xFF),
                (byte)(rawCommand & 0xFF)
            };
        }

        public static ushort ToWordRaw(Command command)
        {
            return (ushort)command.CommandType;
        }
    }
}
