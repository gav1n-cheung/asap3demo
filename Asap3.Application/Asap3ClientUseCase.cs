
using Asap3.Core.Domain;
using System.Net;

namespace Asap3.Application
{
    public sealed class Asap3ClientUseCase
    {
        private readonly IAsap3Protocol _protocol;
        private uint _errorCount = 0;
        private readonly IMessageParser _messageParser;
        private readonly ICommandFactory _commandFactory;

        public Asap3ClientUseCase(IAsap3ModuleFactory moduleFactory)
        {
            _protocol = moduleFactory.CreateProtocol();
            _messageParser = moduleFactory.CreateMessageParser();
            _commandFactory = moduleFactory.CreateCommandFactory();
        }

        public async Task<bool> ConnectAsync(IPEndPoint host)
        {
            return await _protocol.ConnectAsync(host).ConfigureAwait(false);
        }

        public async Task<bool> DisconnectAsync()
        {
            return await _protocol.DisconnectAsync().ConfigureAwait(false);
        }

        public async Task<(IAsap3Message notify, IAsap3Message result)?> SendCommandAndExecuteAsync(
            IAsap3CommandAuSy command,
            TimeSpan notifyTimeout,
            TimeSpan resultTimeout,
            CancellationToken ct = default
            )
        {
            // send the command
            var parload = _messageParser.ParseAuSyCommand(command);
            var sent = await _protocol.SendMessageAsync(parload, ct).ConfigureAwait(false);
            if (!sent) return null;

            // wait for notify
            using var notifyCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            notifyCts.CancelAfter(notifyTimeout);

            var notifyBytes = await _protocol.ReceiveMessageAsync(ct).ConfigureAwait(false);
            if (notifyBytes.Length == 0) return null;

            var notifyMessage = _messageParser.ParseMcMessage(notifyBytes);
            if (!notifyMessage.CheckNotify()) throw new InvalidOperationException("Unexpected notify message or correlation mismatch.");

            // wait for result
            using var resultCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            resultCts.CancelAfter(resultTimeout);

            var resultBytes = await _protocol.ReceiveMessageAsync(ct).ConfigureAwait(false);
            if(resultBytes.Length == 0) return null; 

            var resultMessage = _messageParser.ParseMcMessage(resultBytes);
            if (!notifyMessage.CheckExecuteResult()) _errorCount++;
            if (_errorCount >= 50) return null;
            return (notifyMessage, resultMessage);
        }
    }
}
