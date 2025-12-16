using Asap3.Core.Domain;
using Asap3.Core.Infrastructure.TcpIp;

namespace Asap3.Test
{
    [TestClass]
    public sealed class Asap3CommandTest
    {
        private class FakeAsap3MessageAuSy :IAsap3CommandAuSy 
        {
            public ushort Length { get; set; }
            public byte[] RawData { get; set; }
            public ushort CheckSum { get; set; }
            public Command Command { get; set; }
            public byte[] Parameter { get; set; }
            public FakeAsap3MessageAuSy(ushort length, Command command, byte[] parameter)
            {
                Length = length;
                Command = command;
                Parameter = parameter;
                RawData = new byte[length];
                CheckSum = 0;
            }
        }


        [TestMethod]
        [TestCategory("Asap3Command")]
        public void CreateMessageBytes_CreateCommand_ReturnCorrentLength()
        {
            var protocol = new TcpIpProtocol(500);

            byte[] pramater = Array.Empty<byte>();
            ushort expectedLength = 6;
            var command = new Command(CommandEnum.Init);

            var message = new FakeAsap3MessageAuSy(expectedLength, command, pramater);
            
            byte[] result = protocol.CreateMessageBytes(message);
            
            Assert.AreEqual(expectedLength, result.Length);
        }

        [TestMethod]
        [TestCategory("Asap3Command")]
        public void CreateMessageBytes_CreateCommand_ReturnCorrentCommand()
        {
            var protocol = new TcpIpProtocol(500);
            byte[] pramater = Array.Empty<byte>();
            ushort expectedLength = 6;
            var command = new Command(CommandEnum.Init);
            var message = new FakeAsap3MessageAuSy(expectedLength, command, pramater);
            byte[] result = protocol.CreateMessageBytes(message);
            ushort commandValue = 0x0002;
            Assert.AreEqual(Command.ToWordRaw(command), commandValue);
        }

        [TestMethod]
        [TestCategory("Asap3Command")]
        public void CreateMessageBytes_CreateCommand_ReturnCorrentChecksum()
        {
            var protocol = new TcpIpProtocol(500);
            byte[] pramater = Array.Empty<byte>();
            ushort expectedLength = 6;
            var command = new Command(CommandEnum.Init);
            var message = new FakeAsap3MessageAuSy(expectedLength, command, pramater);
            byte[] result = protocol.CreateMessageBytes(message);
            //计算校验和
            short expectedChecksum = 0x0008;
            short createdChecksum = (short )(result[result.Length-2]<<8| result[result.Length-1]);
            Assert.AreEqual(expectedChecksum, createdChecksum);
        }

        [TestMethod]
        [TestCategory("Asap3Command")]
        public void CreateMessageBytes_CreateCommandWithParameter_ReturnCorrentLength()
        {
            var protocol = new TcpIpProtocol(500);
            byte[] pramater = new byte[] { 0x01, 0x02, 0x03, 0x04 };
            ushort expectedLength = 10;
            var command = new Command(CommandEnum.SetParameter);
            var message = new FakeAsap3MessageAuSy(expectedLength, command, pramater);
            byte[] result = protocol.CreateMessageBytes(message);
            Assert.AreEqual(expectedLength, result.Length);
            Assert.AreEqual(pramater.Length, result.Length - 6);
            byte[] commandParameters = new byte[4];
            Array.Copy(result, 4, commandParameters, 0, 4);
            CollectionAssert.AreEqual(pramater, commandParameters);
        }
        [TestMethod]
        public void CreateMessageBytes_CreateCommandWithErrorLength_ThrowException()
        {
            var protocol = new TcpIpProtocol(500);
            byte[] pramater = new byte[] { 0x01, 0x02, 0x03, 0x04 };
            ushort expectedLength = 10; 
            var command = new Command(CommandEnum.SetParameter);
            var message = new FakeAsap3MessageAuSy(expectedLength, command, pramater);
            message.Length = 0;
            Assert.Throws<ArgumentOutOfRangeException>(() => protocol.CreateMessageBytes(message));
        }
    }
}
