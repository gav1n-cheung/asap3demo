
using System.Net;

namespace Asap3.Core.Domain
{
    public interface IAsap3Protocol : IDisposable
    {
        /// <summary>
        /// Connect to the Asap3 server
        /// </summary>
        /// <param name="host">the config of connection</param>
        /// <returns></returns>
       Task<bool> ConnectAsync(IPEndPoint host);
        /// <summary>
        /// Disconnect from the Asap3 server
        /// </summary>
        /// <returns></returns>
        Task<bool> DisconnectAsync();
        /// <summary>
        /// Gets a value indicating whether the connection to the remote service is currently established.
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// Send the IAsap3Message to the Asap3 server
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        Task<bool> SendMessageAsync(byte[] sendMessage, CancellationToken ct);
        /// <summary>
        /// Asynchronously receives the next available message from the underlying source.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The task result contains an <see cref="IAsap3Message"/>
        /// instance if a message is available; otherwise, <see langword="null"/>.</returns>
       Task<byte[]> ReceiveMessageAsync(CancellationToken ct);
        /// <summary>
        /// Occurs when a new ASAP3 message is received.
        /// </summary>
        /// <remarks>Subscribers can handle this event to process incoming ASAP3 messages as they arrive.
        /// The event provides the received message as an argument of type <see cref="IAsap3Message"/>.</remarks>
        event EventHandler<IAsap3Message>? MessageReceived;
    }
}
