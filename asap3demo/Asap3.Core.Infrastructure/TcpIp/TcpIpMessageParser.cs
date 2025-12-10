using System;
using Asap3.Core.Domain;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public class TcpIpMessageParser : IMessageParser
    {
        public byte[] ParseAuSyCommand(IAsap3MessageAuSy message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            byte[] result = new byte[message.Length];

            // Length (big-endian)
            result[0] = (byte)((message.Length >> 8) & 0xFF);
            result[1] = (byte)(message.Length & 0xFF);

            // Command (big-endian)
            int rawCommand = Command.ToRaw(message.Command.CommandType);
            result[2] = (byte)((rawCommand >> 8) & 0xFF);
            result[3] = (byte)(rawCommand & 0xFF);

            // Copy parameters into result starting at index 4
            if (message.Parameter != null && message.Parameter.Length > 0)
            {
                message.Parameter.CopyTo(result, 4);
            }

            result[message.Length - 2] = (byte)((message.CheckSum >> 8) & 0xFF);
            result[message.Length - 1] = (byte)(message.CheckSum & 0xFF);

            // Return the complete message bytes
            return result;
        }

        public IAsap3MessageMc ParseMcMessage(byte[] rawMessage)
        {
            if (rawMessage == null) throw new ArgumentNullException(nameof(rawMessage) + " error: Raw message is null.");
            if (rawMessage.Length<6) throw new ArgumentException(nameof(rawMessage) + " error: Raw message is too short.");
            
            short length = (short)((rawMessage[0] << 8) | rawMessage[1]);
            Status status = Status.FromRaw(new byte[]{ rawMessage[2], rawMessage[3] });
            ushort checksum = (ushort)((rawMessage[length - 2] << 8) | rawMessage[length - 1]);
            byte[] data = new byte[length - 6];
            Array.Copy(rawMessage, 4, data, 0, data.Length);
            return new TcpIpMessageMc(status, data,checksum);
        }
    }
}
