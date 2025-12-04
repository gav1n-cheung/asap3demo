
namespace Asap3.Core.Domain
{
    public enum MessageStatusEnum
    {
        LastCommandSuccess = 1,
        ShouldReInit = 2,
        MeasurementTableHasChanged = 3,
        McIsSimulation = 4,
        LastCommandInvaild = 5,
        LastCommandError = 6,
        LastCommandHasReviced = 7,
        LastCommandIsRepeated = 8,
        Unknown = 255
    }


    public record StatusMessage
    {
        public MessageStatusEnum MessageStatus { get; init; }

        public StatusMessage(MessageStatusEnum messageStatus)
        {
            MessageStatus = messageStatus;
        }

        public static StatusMessage FromRaw(byte[] rawData)
        {
            if (rawData is not { Length: >= 4 })
                return  new StatusMessage(MessageStatusEnum.Unknown);
            ushort statusRawData = (ushort)((rawData[2] << 8) | rawData[3]);
            MessageStatusEnum status = statusRawData switch
            {
                0x0000 => MessageStatusEnum.LastCommandSuccess,
                0x1232 => MessageStatusEnum.LastCommandSuccess,
                0x2343 => MessageStatusEnum.ShouldReInit,
                0x2344 => MessageStatusEnum.MeasurementTableHasChanged,
                0x3454 => MessageStatusEnum.McIsSimulation,
                0x4565 => MessageStatusEnum.LastCommandInvaild,
                0xFFFF => MessageStatusEnum.LastCommandError,
                0xAAAA => MessageStatusEnum.LastCommandHasReviced,
                0xEEEE => MessageStatusEnum.LastCommandIsRepeated,
                _ => MessageStatusEnum.Unknown,
            };
            return new StatusMessage(status);
        }
    }
}