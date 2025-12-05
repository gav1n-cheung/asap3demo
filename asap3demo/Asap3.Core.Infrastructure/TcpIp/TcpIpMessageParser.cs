using Asap3.Core.Domain;

namespace Asap3.Core.Infrastructure.TcpIp
{
    public class TcpIpMessageParser : IMessageParser
    {
        public byte[] ParseAuSyCommand(IAsap3MessageAuSy message)
        {
            if (message.Length < 6)
                throw new ArgumentOutOfRangeException(nameof(message)+" error: Message length must be at least 6 bytes (length, command, checksum)");
            byte[] commandBytes = new byte[message.Length];

            // Set the bytes message 0 and 1 to the length of the message
            commandBytes[0] = (byte)((message.Length >> 8) & 0xFF);
            commandBytes[1] = (byte)(message.Length & 0xFF);

            // Set the byte message 2 and 3 to the command
            commandBytes[2] = (byte)(Command.ToRaw(message.Command.CommandType) >> 8 & 0xFF);
            commandBytes[3] = (byte)(Command.ToRaw(message.Command.CommandType) & 0xFF);

            // Set the parameter bytes
            if(message.Parameter == null)
                throw new ArgumentNullException(nameof(message.Parameter) + " error: Message parameter is null.");
            if(message.Parameter.Length != message.Length - 6)
                throw new ArgumentOutOfRangeException(nameof(message.Parameter) + " error: Message parameter length does not match expected length.");
            message.Parameter.CopyTo(commandBytes, 4);

            // Set the checksum bytes
            int checksum = CalculateChecksum(commandBytes, message.Length - 2);
            commandBytes[message.Length - 2] = (byte)((checksum >> 8) & 0xFF);
            commandBytes[message.Length - 1] = (byte)(checksum & 0xFF);

            // Return the complete message bytes
            return commandBytes;
        }

        public IAsap3MessageMc ParseMcMessage(byte[] rawMessage)
        {
            if (rawMessage == null) throw new ArgumentNullException(nameof(rawMessage) + " error: Raw message is null.");
            if (rawMessage.Length<6) throw new ArgumentException(nameof(rawMessage) + " error: Raw message is too short.");
            
            short length = (short)((rawMessage[0] << 8) | rawMessage[1]);
            Status status = Status.FromRaw(new byte[]{ rawMessage[2], rawMessage[3] });
            short checksum = (short)((rawMessage[length - 2] << 8) | rawMessage[length - 1]);
            if(checksum != CalculateChecksum(rawMessage, length - 2))
            {
                throw new InvalidOperationException("Checksum mismatch in received message.");
            }
            byte[] data = new byte[length - 6];
            Array.Copy(rawMessage, 4, data, 0, data.Length);
            return new TcpIpMessageMc(status, data);
        }

        public byte[] ParseMcMessage(IAsap3MessageAuSy rawCommand)
        {
            throw new NotImplementedException();
        }

        private ushort CalculateChecksum(byte[] data, int length)
        {
            ushort checksum = 0;
            for (int i = 0; i < length; i += 2)
            {
                ushort word = (ushort)((data[i] << 8) | (i + 1 < length ? data[i + 1] : 0));
                checksum += word;
            }
            return checksum;
        }
    }
}
