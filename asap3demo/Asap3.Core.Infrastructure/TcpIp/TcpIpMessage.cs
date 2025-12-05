using Asap3.Core.Domain;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public abstract class TcpIpMessageBase: IAsap3Message
    {
        private byte[] _rawData = Array.Empty<byte>();
        public ushort Length
        {
            get
            {
                 return (ushort)_rawData.Length;
            }
        }
        public byte[] RawData
        {
            set
            {
                if (value == null) throw new ArgumentNullException(nameof(value));
                _rawData = value;
            }
            get
            {
                return _rawData;
            }
        }
        public short CheckSum { set; get; } = 0;
    }

    public class TcpIpMessageMc : TcpIpMessageBase,IAsap3MessageMc
    {
        private byte[] _data = Array.Empty<byte>();
        public Status Status { get; init; } = new Status(MessageStatusEnum.Unknown);
        public byte[] Data
        {
            set
            {
                if (value == null) throw new ArgumentNullException(nameof(value));
                _data = value;
            }
            get
            {
                return _data;
            }
        }

        public TcpIpMessageMc(Status status, byte[] data)
        {
            Data = data;
            Status = status;
        }
    }

    public class TcpIpMessageAuSy : TcpIpMessageBase, IAsap3MessageAuSy
    {
        private byte[] _parameter = Array.Empty<byte>();
        public Command Command { get; init; }

        public byte[] Parameter
        {
            set
            {
                if (value == null) throw new ArgumentNullException(nameof(value));
                _parameter = value;
            }
            get
            {
                return _parameter;
            }
        }

        public TcpIpMessageAuSy(Command command, byte[] parmeter)
        {
            Command = command;
            Parameter = parmeter;
        }
    }
}
