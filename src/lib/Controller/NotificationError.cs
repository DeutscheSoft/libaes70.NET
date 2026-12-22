using System;

namespace DeusO.AES70.Controller
{
    /// <summary>
    /// Reason for a notification exception. This is part of
    /// <c>Ocp1Notification2ExceptionData</c> in the standard.
    /// </summary>
    public enum NotificationExceptionType : byte
    {
        /// <summary>No specific reason.</summary>
        Unspecified = 0,
        /// <summary>The device canceled the subscription.</summary>
        CanceledByDevice = 1,
        /// <summary>The object does not exist anymore.</summary>
        ObjectDeleted = 2,
        /// <summary>An error happened inside of the device.</summary>
        DeviceError = 3,
    }

    /// <summary>
    /// Describes why the device terminated a subscription.
    /// See <see cref="Device.OnNotificationError" />.
    /// </summary>
    public class NotificationError : Exception
    {
        /// <summary>
        /// The event for which no notifications will be received anymore.
        /// </summary>
        public OcaEvent Event { get; }

        /// <summary>
        /// The reason.
        /// </summary>
        public NotificationExceptionType Type { get; }

        /// <summary>
        /// If true, subscribing again might succeed.
        /// </summary>
        public bool TryAgain { get; }

        /// <summary>
        /// Additional information from the device. Can be null.
        /// </summary>
        public byte[] ExceptionData { get; }

        internal NotificationError(Notification2 ntf)
            : base("The device terminated a subscription with a notification exception.")
        {
            Event = ntf.Event;

            byte[] data = ntf.parameters.data;

            // uint8 type, boolean, blob. Any other content is ignored since the
            // subscription is gone in any case.
            if (data == null || data.Length < 4 || data.Length < 4 + (data[2] << 8 | data[3]))
                return;

            byte type;
            bool try_again;
            byte[] exception_data;
            uint pos = 0;

            pos = OCP1.DecodeUInt8(data, pos, out type);
            pos = OCP1.DecodeBoolean(data, pos, out try_again);
            OCP1.DecodeBlob(data, pos, out exception_data);

            if (type <= (byte)NotificationExceptionType.DeviceError)
                Type = (NotificationExceptionType)type;
            TryAgain = try_again;
            ExceptionData = exception_data;
        }
    }
}
