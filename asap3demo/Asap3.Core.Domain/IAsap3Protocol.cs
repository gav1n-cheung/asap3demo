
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
        /// Parses a binary message from the specified data buffer and returns an object representing the message.
        /// </summary>
        /// <param name="data">A read-only span of bytes containing the binary data to parse. The data must be formatted according to the
        /// expected message protocol.</param>
        /// <returns>An object implementing <see cref="IAsap3Message"/> that represents the parsed message. Returns <c>null</c>
        /// if the data does not contain a valid message.</returns>
        IAsap3MessageMc ParseMessage(ReadOnlySpan<byte> data);
        /// <summary>
        /// Serializes the specified ASAP3 message into a byte array suitable for transmission or storage.
        /// </summary>
        /// <param name="message">The ASAP3 message to serialize. Cannot be null.</param>
        /// <returns>A byte array containing the serialized representation of the message.</returns>
        byte[] CreateMessageBytes(IAsap3CommandAuSy message);
        /// <summary>
        /// Occurs when a new ASAP3 message is received.
        /// </summary>
        /// <remarks>Subscribers can handle this event to process incoming ASAP3 messages as they arrive.
        /// The event provides the received message as an argument of type <see cref="IAsap3Message"/>.</remarks>
        event EventHandler<IAsap3Message>? MessageReceived;
    }
}
