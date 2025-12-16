using Asap3.Core.Domain;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public class TcpIpMessageMc : IAsap3MessageMc
    {
        public Status Status { get; }
        public byte[] Data { get; }

        public ushort Length => (ushort)(6 + Data.Length);
        public ushort CheckSum { get; }

        public TcpIpMessageMc(Status status, byte[] data, ushort checksum)
        {
            Data = data;
            Status = status;
            CheckSum = TcpIpTools.CalculateChecksum(Length, Status.ToRaw(Status), data) == checksum ? checksum
                : throw new ArgumentException(nameof(checksum) + " error: Checksum does not match calculated value.");
        }

        public bool CheckNotify()
        {
            if (Status.MessageStatus == MessageStatusEnum.LastCommandHasReviced) return true;
            return false;
        }

        public bool CheckExecuteResult()
        {
            if (Status.MessageStatus == MessageStatusEnum.LastCommandSuccess) return true;
            return false;
        }
    }

    public class TcpIpCommandAusy : IAsap3CommandAuSy
    {
        public Command Command { get; }

        public byte[] Parameter { get; }

        public ushort Length => (ushort)(6 + Parameter.Length);

        public ushort CheckSum { get; }

        public TcpIpCommandAusy(Command command, byte[] parmeter)
        {
            Command = command;
            Parameter = parmeter;
            CheckSum = TcpIpTools.CalculateChecksum(Length, Command.ToWordRaw(Command), parmeter);
        }
    }
}
