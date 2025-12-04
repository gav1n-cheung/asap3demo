using Asap3.Core.Domain;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public class TcpIpMessageMc : IAsap3MessageMc
    {
        public Status Status => throw new NotImplementedException();

        public byte[] Data => throw new NotImplementedException();

        public int Length => throw new NotImplementedException();

        public byte[] RawData => throw new NotImplementedException();

        public byte CheckSum => throw new NotImplementedException();
    }

    public class TcpIpMessageAuSy : IAsap3MessageAuSy
    {
        public Command Command => throw new NotImplementedException();
        public byte[] Parameter => throw new NotImplementedException();
        public int Length => throw new NotImplementedException();
        public byte[] RawData => throw new NotImplementedException();
        public byte CheckSum => throw new NotImplementedException();
}
}
