/*
 * This file has been generated. Please do not modify
 * it directly.
 *
 * Copyright 2017-2026 DeusO GmbH
 */

using System;
using System.Collections;
using System.Collections.Generic;

namespace DeusO.AES70
{
    /*
     * NOTE: these using declarations are not being used at all here.
     * they are only generated (and documented) for information purposes.
     * They can be useful when reading OCA documents in order to decode
     * type information.
     *
     */

    using OcaBoolean = System.Boolean;

    using OcaInt8 = System.SByte;

    using OcaInt16 = System.Int16;

    using OcaInt32 = System.Int32;

    using OcaInt64 = System.Int64;

    using OcaUint8 = System.Byte;

    using OcaUint16 = System.UInt16;

    using OcaUint32 = System.UInt32;

    using OcaUint64 = System.UInt64;

    using OcaFloat32 = System.Single;

    using OcaFloat64 = System.Double;

    using OcaString = System.String;

    using OcaBitstring = BitArray;

    // using OcaBlob = System.Byte[];

    // using OcaLongBlob = System.Byte[];

    // using OcaOrganizationID = byte[/* 3 */];

    // using OcaClassID = System.UInt16[];

    using OcaID32 = System.UInt32;

    using OcaWhen = OneOf.OneOf<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>;

    using OcaMimeType = System.String;

    using OcaClassVersionNumber = System.UInt16;

    using OcaONo = System.UInt32;

    // using OcaNetworkHostID = System.Byte[];

    // using OcaRolePath = System.String[];

    // using OcaONoPath = System.UInt32[];

    // using OcaCounterSetID = System.Byte[];

    using OcaID16 = System.UInt16;

    using OcaJsonValue = System.String;

    using OcaParameterRecord = System.String;

    using OcaAdaptationIdentifier = System.String;

    using OcaUUID = System.String;

    using OcaMediaTransportSessionID = System.UInt32;

    using OcaMediaTransportSessionConnectionID = System.UInt32;

    using OcaIOSessionHandle = System.UInt32;

    using OcaLogSeverityLevel = System.Int32;

    using OcaLibVolID = System.UInt32;

    using OcaMediaConnectorID = System.UInt16;

    using OcaTaskID = System.UInt32;

    using OcaDB = System.Single;

    using OcaDBFS = System.Single;

    // using OcaMediaStreamParameters = System.Byte[];

    using OcaMediaCodingSchemeID = System.UInt16;

    using OcaDBz = System.Single;

    using OcaDBV = System.Single;

    using OcaDBu = System.Single;

    using OcaVoltage = System.Single;

    using OcaCurrent = System.Single;

    using OcaFrequency = System.Single;

    using OcaPeriod = System.UInt32;

    using OcaMediaStreamEndpointID = System.UInt32;

    // using OcaAdaptationData = System.Byte[];

    using OcaTemperature = System.Single;

    using OcaProtoONo = System.UInt32;

    using OcaMatrixCoordinate = System.UInt16;

    // using OcaLibVolData_Program = System.Byte[];

    // using OcaNetworkAddress = System.Byte[];

    // using OcaApplicationNetworkServiceID = System.Byte[];

    // using OcaNetworkSystemInterfaceDescriptor = System.Byte[];

    using OcaSDPString = System.String;

    using OcaTimeInterval = System.Single;

    // using OcaNetworkNodeID = System.Byte[];

    using OcaStreamConnectorPinIndex = System.UInt16;

    // using OcaNetworkSignalChannelID = System.Byte[];

    // using OcaStreamConnectorID = System.Byte[];

    // using OcaStreamID = System.Byte[];

    // using OcaStreamParameters = System.Byte[];

    using OcaStreamIndex = System.UInt16;

    using OcaTimeNTP = System.UInt64;

    using OcaTimeOfDay = System.UInt64;

    using OcaIP4Address = System.String;

    using OcaIP4AddressAndPrefix = System.String;

    using OcaIP6Address = System.String;

    using OcaIP6AddressAndPrefix = System.String;

    /// <summary>
    /// Subclass of <see cref="System.Tuple" /> used
    /// for representing optional arguments or parameters
    /// in AES70 messages.
    /// </summary>
    public class Arguments<T1> : Tuple<T1>
    {
        /// <summary>
        /// Actual number of arguments. Cannot be bigger than <c>1</c>.
        /// </summary>
        public byte Count;

        /// <summary>
        /// Create an arguments object with the given arguments.
        /// </summary>
        public Arguments(byte Count, T1 item1) : base(item1)
        {
            this.Count = Count;
        }

        /// <summary>
        /// Returns the first argument.
        /// </summary>
        static public implicit operator T1(Arguments<T1> args)
        {
            return args.Item1;
        }
    }

    /// <summary>
    /// Subclass of <see cref="System.Tuple" /> used
    /// for representing optional arguments or parameters
    /// in AES70 messages.
    /// </summary>
    public class Arguments<T1, T2> : Tuple<T1, T2>
    {
        /// <summary>
        /// Actual number of arguments. Cannot be bigger than <c>2</c>.
        /// </summary>
        public byte Count;

        /// <summary>
        /// Create an arguments object with the given arguments.
        /// </summary>
        public Arguments(byte Count, T1 item1, T2 item2) : base(item1, item2)
        {
            this.Count = Count;
        }

        /// <summary>
        /// Returns the first argument.
        /// </summary>
        static public implicit operator T1(Arguments<T1, T2> args)
        {
            return args.Item1;
        }
    }

    /// <summary>
    /// Subclass of <see cref="System.Tuple" /> used
    /// for representing optional arguments or parameters
    /// in AES70 messages.
    /// </summary>
    public class Arguments<T1, T2, T3> : Tuple<T1, T2, T3>
    {
        /// <summary>
        /// Actual number of arguments. Cannot be bigger than <c>3</c>.
        /// </summary>
        public byte Count;

        /// <summary>
        /// Create an arguments object with the given arguments.
        /// </summary>
        public Arguments(byte Count, T1 item1, T2 item2, T3 item3) : base(item1, item2, item3)
        {
            this.Count = Count;
        }

        /// <summary>
        /// Returns the first argument.
        /// </summary>
        static public implicit operator T1(Arguments<T1, T2, T3> args)
        {
            return args.Item1;
        }
    }

    /// <summary>
    /// Subclass of <see cref="System.Tuple" /> used
    /// for representing optional arguments or parameters
    /// in AES70 messages.
    /// </summary>
    public class Arguments<T1, T2, T3, T4> : Tuple<T1, T2, T3, T4>
    {
        /// <summary>
        /// Actual number of arguments. Cannot be bigger than <c>4</c>.
        /// </summary>
        public byte Count;

        /// <summary>
        /// Create an arguments object with the given arguments.
        /// </summary>
        public Arguments(byte Count, T1 item1, T2 item2, T3 item3, T4 item4) : base(item1, item2, item3, item4)
        {
            this.Count = Count;
        }

        /// <summary>
        /// Returns the first argument.
        /// </summary>
        static public implicit operator T1(Arguments<T1, T2, T3, T4> args)
        {
            return args.Item1;
        }
    }

    /// <summary>
    /// Subclass of <see cref="System.Tuple" /> used
    /// for representing optional arguments or parameters
    /// in AES70 messages.
    /// </summary>
    public class Arguments<T1, T2, T3, T4, T5> : Tuple<T1, T2, T3, T4, T5>
    {
        /// <summary>
        /// Actual number of arguments. Cannot be bigger than <c>5</c>.
        /// </summary>
        public byte Count;

        /// <summary>
        /// Create an arguments object with the given arguments.
        /// </summary>
        public Arguments(byte Count, T1 item1, T2 item2, T3 item3, T4 item4, T5 item5) : base(item1, item2, item3, item4, item5)
        {
            this.Count = Count;
        }

        /// <summary>
        /// Returns the first argument.
        /// </summary>
        static public implicit operator T1(Arguments<T1, T2, T3, T4, T5> args)
        {
            return args.Item1;
        }
    }

    /// <summary>
    /// Subclass of <see cref="System.Tuple" /> used
    /// for representing optional arguments or parameters
    /// in AES70 messages.
    /// </summary>
    public class Arguments<T1, T2, T3, T4, T5, T6> : Tuple<T1, T2, T3, T4, T5, T6>
    {
        /// <summary>
        /// Actual number of arguments. Cannot be bigger than <c>6</c>.
        /// </summary>
        public byte Count;

        /// <summary>
        /// Create an arguments object with the given arguments.
        /// </summary>
        public Arguments(byte Count, T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6) : base(item1, item2, item3, item4, item5, item6)
        {
            this.Count = Count;
        }

        /// <summary>
        /// Returns the first argument.
        /// </summary>
        static public implicit operator T1(Arguments<T1, T2, T3, T4, T5, T6> args)
        {
            return args.Item1;
        }
    }

    /// <summary>
    /// Subclass of <see cref="System.Tuple" /> used
    /// for representing optional arguments or parameters
    /// in AES70 messages.
    /// </summary>
    public class Arguments<T1, T2, T3, T4, T5, T6, T7> : Tuple<T1, T2, T3, T4, T5, T6, T7>
    {
        /// <summary>
        /// Actual number of arguments. Cannot be bigger than <c>7</c>.
        /// </summary>
        public byte Count;

        /// <summary>
        /// Create an arguments object with the given arguments.
        /// </summary>
        public Arguments(byte Count, T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7) : base(item1, item2, item3, item4, item5, item6, item7)
        {
            this.Count = Count;
        }

        /// <summary>
        /// Returns the first argument.
        /// </summary>
        static public implicit operator T1(Arguments<T1, T2, T3, T4, T5, T6, T7> args)
        {
            return args.Item1;
        }
    }

    /// <summary>
    /// Enum that describes all available base datatypes.
    /// </summary>
    public enum OcaBaseDataType : byte
    {
        /// <summary>
        /// Undefined
        /// </summary>
        None = 0,
        /// <summary>
        /// Generic boolean
        /// </summary>
        OcaBoolean = 1,
        /// <summary>
        /// Generic UINT8
        /// </summary>
        OcaInt8 = 2,
        /// <summary>
        /// Generic UINT16
        /// </summary>
        OcaInt16 = 3,
        /// <summary>
        /// Generic UINT32
        /// </summary>
        OcaInt32 = 4,
        /// <summary>
        /// Generic UINT64
        /// </summary>
        OcaInt64 = 5,
        /// <summary>
        /// Generic UINT8
        /// </summary>
        OcaUint8 = 6,
        /// <summary>
        /// Generic UINT16
        /// </summary>
        OcaUint16 = 7,
        /// <summary>
        /// Generic UINT32
        /// </summary>
        OcaUint32 = 8,
        /// <summary>
        /// Generic UINT64
        /// </summary>
        OcaUint64 = 9,
        /// <summary>
        /// Generic 32 bit float
        /// </summary>
        OcaFloat32 = 10,
        /// <summary>
        /// Generic 64 bit float
        /// </summary>
        OcaFloat64 = 11,
        /// <summary>
        /// Character count + character array (UTF8)
        /// </summary>
        OcaString = 12,
        /// <summary>
        /// Bit count + bit array
        /// </summary>
        OcaBitstring = 13,
        /// <summary>
        /// Byte count + byte array
        /// </summary>
        OcaBlob = 14,
        /// <summary>
        /// Byte array
        /// </summary>
        OcaBlobFixedLen = 15,
        /// <summary>
        /// One bit
        /// </summary>
        OcaBit = 16,
        _Min = 0,
        _Max = 16,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaBaseDataType.
    /// </summary>
    public static class EncodersOcaBaseDataType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaBaseDataType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaBaseDataType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaBaseDataType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaBaseDataType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaBaseDataType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaBaseDataType._Min && tmp <= (byte)OcaBaseDataType._Max)
                v = (OcaBaseDataType)tmp;
            else
                v = OcaBaseDataType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaBaseDataType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaBaseDataType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Generic device states
    /// </summary>
    public enum OcaDeviceGenericState : byte
    {
        /// <summary>
        /// Device is operating normally.
        /// </summary>
        NormalOperation = 0,
        /// <summary>
        /// Device is starting or restarting.
        /// </summary>
        Initializaing = 1,
        /// <summary>
        /// Device is installing firmware.
        /// </summary>
        Updating = 2,
        /// <summary>
        /// Device has encountered a terminal error and cannot continue to operate
        /// normally without external intervention.
        /// </summary>
        Fault = 3,
        /// <summary>
        /// Base value for proprietary extensions
        /// </summary>
        ExpansionBase = 128,
        _Min = 0,
        _Max = 128,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaDeviceGenericState.
    /// </summary>
    public static class EncodersOcaDeviceGenericState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaDeviceGenericState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaDeviceGenericState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaDeviceGenericState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaDeviceGenericState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaDeviceGenericState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaDeviceGenericState._Min && tmp <= (byte)OcaDeviceGenericState._Max)
                v = (OcaDeviceGenericState)tmp;
            else
                v = OcaDeviceGenericState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaDeviceGenericState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaDeviceGenericState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Operating state of device: generic state + device-specific details
    /// </summary>
    public class OcaDeviceOperationalState : OCP1.IDataType
    {

        /// <summary>
        /// Generic device state
        /// </summary>
        public OcaDeviceGenericState Generic;

        /// <summary>
        /// Device-specific state details (optional)
        /// </summary>
        public System.Byte[] Details;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaDeviceOperationalState() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaDeviceOperationalState(OcaDeviceGenericState Generic, System.Byte[] Details)
        {
            this.Generic = Generic;
            this.Details = Details;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaDeviceOperationalState' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaDeviceOperationalState v)
        {
            OcaDeviceGenericState Generic;
            System.Byte[] Details;
            pos = EncodersOcaDeviceGenericState.OCP1Decode(buffer, pos, out Generic);
            pos = OCP1.DecodeBlob(buffer, pos, out Details);
            v = new OcaDeviceOperationalState(Generic, Details);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaDeviceOperationalState' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthBlob(Details);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaDeviceOperationalState v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaDeviceGenericState.OCP1Encode(buffer, pos, Generic);
            pos = OCP1.EncodeBlob(buffer, pos, Details);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaDeviceOperationalState v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaDeviceOperationalState' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaDeviceOperationalState tmp = (OcaDeviceOperationalState)o;

            return ContentComparer.AreEqual(Generic, tmp.Generic) && ContentComparer.AreEqual(Details, tmp.Details);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaDeviceOperationalState.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Generic) ^ ContentComparer.HashCode(Details);
        }
    }

    /// <summary>
    /// Enumeration (16-bit) for of software &amp; firmware components in the
    /// device. Except for the boot loader, all other values of this enum are
    /// device-specific and will be specified by subclassing this class.
    /// </summary>
    public enum OcaComponent : ushort
    {
        /// <summary>
        /// The boot loader image.
        /// </summary>
        BootLoader = 0,
        _Min = 0,
        _Max = 0,
        _Invalid = 65535,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaComponent.
    /// </summary>
    public static class EncodersOcaComponent
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaComponent.
        /// </summary>
        public static uint OCP1EncodedLength(OcaComponent v)
        {
            return 2;
        }

        /// <summary>
        /// Decoder function for Enum OcaComponent. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaComponent._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaComponent v)
        {
            ushort tmp;
            pos = OCP1.DecodeUInt16(buffer, pos, out tmp);
            if (tmp >= (ushort)OcaComponent._Min && tmp <= (ushort)OcaComponent._Max)
                v = (OcaComponent)tmp;
            else
                v = OcaComponent._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaComponent.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaComponent v)
        {
            return OCP1.EncodeUInt16(buffer, pos, (ushort)v);
        }
    }

    /// <summary>
    /// Representation of a version number of a (hardware/software) component of
    /// a device in the form of Major.Minor.Build (e.g. 1.0.123).
    /// </summary>
    public struct OcaVersion : OCP1.IDataType
    {

        /// <summary>
        /// The major version number.
        /// </summary>
        public System.UInt32 Major;

        /// <summary>
        /// The minor version number.
        /// </summary>
        public System.UInt32 Minor;

        /// <summary>
        /// The build number. May be 0 if it is not used (e.g. for a hardware
        /// component).
        /// </summary>
        public System.UInt32 Build;

        /// <summary>
        /// The component.
        /// </summary>
        public OcaComponent Component;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaVersion(System.UInt32 Major, System.UInt32 Minor, System.UInt32 Build, OcaComponent Component)
        {
            this.Major = Major;
            this.Minor = Minor;
            this.Build = Build;
            this.Component = Component;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaVersion' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaVersion v)
        {
            System.UInt32 Major;
            System.UInt32 Minor;
            System.UInt32 Build;
            OcaComponent Component;
            pos = OCP1.DecodeUInt32(buffer, pos, out Major);
            pos = OCP1.DecodeUInt32(buffer, pos, out Minor);
            pos = OCP1.DecodeUInt32(buffer, pos, out Build);
            pos = EncodersOcaComponent.OCP1Decode(buffer, pos, out Component);
            v = new OcaVersion(Major, Minor, Build, Component);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaVersion' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 14;
        }

        public static uint OCP1EncodedLength(OcaVersion v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, Major);
            pos = OCP1.EncodeUInt32(buffer, pos, Minor);
            pos = OCP1.EncodeUInt32(buffer, pos, Build);
            pos = EncodersOcaComponent.OCP1Encode(buffer, pos, Component);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaVersion v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaVersion' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaVersion tmp = (OcaVersion)o;

            return ContentComparer.AreEqual(Major, tmp.Major) && ContentComparer.AreEqual(Minor, tmp.Minor) && ContentComparer.AreEqual(Build, tmp.Build) && ContentComparer.AreEqual(Component, tmp.Component);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaVersion.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Major) ^ ContentComparer.HashCode(Minor) ^ ContentComparer.HashCode(Build) ^ ContentComparer.HashCode(Component);
        }
    }

    /// <summary>
    /// Types of executable - program or commandset
    /// </summary>
    public enum OcaExecutableType : byte
    {
        /// <summary>
        /// Executable type is undefined.
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Executable is a Program.
        /// </summary>
        Program = 1,
        /// <summary>
        /// Executable is a Commandset.
        /// </summary>
        Commandset = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaExecutableType.
    /// </summary>
    public static class EncodersOcaExecutableType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaExecutableType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaExecutableType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaExecutableType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaExecutableType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaExecutableType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaExecutableType._Min && tmp <= (byte)OcaExecutableType._Max)
                v = (OcaExecutableType)tmp;
            else
                v = OcaExecutableType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaExecutableType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaExecutableType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Types of run queue item disposition
    /// </summary>
    public enum OcaJobDisposition : byte
    {
        /// <summary>
        /// Task Scheduler has successfully started the Executable.
        /// </summary>
        RunStarted = 1,
        /// <summary>
        /// Controller explicitly deleted he queue item using the
        /// DeleteRunQueueItem() or ClearRunQueue() method.
        /// </summary>
        ItemDeleted = 2,
        /// <summary>
        /// Executable could not start because designated Task was busy or no free
        /// Task was available.
        /// </summary>
        FailedToStart_TaskNotAvailable = 3,
        /// <summary>
        /// Executable could not start because designated Task was incompatible with
        /// the given Program or Commandset, or the requested RunMode was not
        /// supported.
        /// </summary>
        FailedToStart_TaskNotCompatible = 4,
        /// <summary>
        /// Executable could not start because a required Device resource was
        /// unavailable.
        /// </summary>
        FailedToStart_ResourceUnavailable = 5,
        /// <summary>
        /// Executable could not start because of a Device error.
        /// </summary>
        FailedToStart_DeviceError = 6,
        _Min = 1,
        _Max = 6,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaJobDisposition.
    /// </summary>
    public static class EncodersOcaJobDisposition
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaJobDisposition.
        /// </summary>
        public static uint OCP1EncodedLength(OcaJobDisposition v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaJobDisposition. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaJobDisposition._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaJobDisposition v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaJobDisposition._Min && tmp <= (byte)OcaJobDisposition._Max)
                v = (OcaJobDisposition)tmp;
            else
                v = OcaJobDisposition._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaJobDisposition.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaJobDisposition v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Two-bit bitset that specifies run mode: Bit 1: ExecutionOrder 0 =
    /// sequential, 1 = arbitrary // execution order of steps Bit 2:
    /// RollBackOnError 0 = no rollback, 1 = rollback Thus, the RunMode value
    /// for simple sequential execution with no rollback mechanism shall be
    /// 0b00.
    /// </summary>
    public class OcaProgramRunMode : OcaBitSet16
    {
        public OcaProgramRunMode() : base()
        {
        }

        public OcaProgramRunMode(ushort data) : base(data)
        {
        }

        /// <summary>
        /// 0 =&gt; Program steps (e.g. commands) shall be executed in given
        /// sequence. 1 =&gt; Program steps may be executed nonsequentially, perhaps
        /// even in parallel.
        /// </summary>
        public bool ExecutionOrder
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// 0 -&gt; Device shall leave partial results in place after an error halt.
        /// 1 -&gt; Device shall undo partial results after an error halt.
        /// </summary>
        public bool RollbackOnError
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }
    }

    /// <summary>
    /// Absolute or relative time. Time values in PTP presentation format with
    /// added sign. - 48 bit integer seconds - 32 bit integer nanoseconds -
    /// boolean sign (positive=TRUE) field. Absolute times are always positive.
    /// Relative times may be positive or negative.
    /// </summary>
    public struct OcaTime : OCP1.IDataType
    {

        /// <summary>
        /// TRUE if and only if time value is negative. Absolute times are always
        /// positive.
        /// </summary>
        public System.Boolean Negative;

        /// <summary>
        /// 64-bit integer whose value shall not exceed that of an unsigned 48 bit
        /// integer.
        /// </summary>
        public System.UInt64 Seconds;

        /// <summary>
        /// 32 bits of nanoseconds
        /// </summary>
        public System.UInt32 Nanoseconds;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTime(System.Boolean Negative, System.UInt64 Seconds, System.UInt32 Nanoseconds)
        {
            this.Negative = Negative;
            this.Seconds = Seconds;
            this.Nanoseconds = Nanoseconds;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTime' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTime v)
        {
            System.Boolean Negative;
            System.UInt64 Seconds;
            System.UInt32 Nanoseconds;
            pos = OCP1.DecodeBoolean(buffer, pos, out Negative);
            pos = OCP1.DecodeUInt64(buffer, pos, out Seconds);
            pos = OCP1.DecodeUInt32(buffer, pos, out Nanoseconds);
            v = new OcaTime(Negative, Seconds, Nanoseconds);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTime' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 13;
        }

        public static uint OCP1EncodedLength(OcaTime v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBoolean(buffer, pos, Negative);
            pos = OCP1.EncodeUInt64(buffer, pos, Seconds);
            pos = OCP1.EncodeUInt32(buffer, pos, Nanoseconds);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTime v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTime' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTime tmp = (OcaTime)o;

            return ContentComparer.AreEqual(Negative, tmp.Negative) && ContentComparer.AreEqual(Seconds, tmp.Seconds) && ContentComparer.AreEqual(Nanoseconds, tmp.Nanoseconds);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTime.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Negative) ^ ContentComparer.HashCode(Seconds) ^ ContentComparer.HashCode(Nanoseconds);
        }
    }

    /// <summary>
    /// Absolute physical time.
    /// </summary>
    public class OcaWhenPhysicalAbsolute : OCP1.IDataType
    {

        /// <summary>
        /// ONo of an OcaTimeSource object or zero to use device time - 4 bytes
        /// </summary>
        public System.UInt32 TimeRefONo;

        /// <summary>
        /// Absolute physical time.
        /// </summary>
        public OcaTime Value;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaWhenPhysicalAbsolute() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaWhenPhysicalAbsolute(System.UInt32 TimeRefONo, OcaTime Value)
        {
            this.TimeRefONo = TimeRefONo;
            this.Value = Value;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaWhenPhysicalAbsolute' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaWhenPhysicalAbsolute v)
        {
            System.UInt32 TimeRefONo;
            OcaTime Value;
            pos = OCP1.DecodeUInt32(buffer, pos, out TimeRefONo);
            pos = OcaTime.OCP1Decode(buffer, pos, out Value);
            v = new OcaWhenPhysicalAbsolute(TimeRefONo, Value);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaWhenPhysicalAbsolute' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 17;
        }

        public static uint OCP1EncodedLength(OcaWhenPhysicalAbsolute v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, TimeRefONo);
            pos = Value.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaWhenPhysicalAbsolute v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaWhenPhysicalAbsolute' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaWhenPhysicalAbsolute tmp = (OcaWhenPhysicalAbsolute)o;

            return ContentComparer.AreEqual(TimeRefONo, tmp.TimeRefONo) && ContentComparer.AreEqual(Value, tmp.Value);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaWhenPhysicalAbsolute.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(TimeRefONo) ^ ContentComparer.HashCode(Value);
        }
    }

    /// <summary>
    /// Physical time relative to time of method call.
    /// </summary>
    public class OcaWhenPhysicalRelative : OCP1.IDataType
    {

        /// <summary>
        /// ONo of an OcaTimeSource object or zero to use device time
        /// </summary>
        public System.UInt32 TimeRefONo;

        /// <summary>
        /// Time relative to time when method using this datatype was called
        /// </summary>
        public OcaTime Value;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaWhenPhysicalRelative() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaWhenPhysicalRelative(System.UInt32 TimeRefONo, OcaTime Value)
        {
            this.TimeRefONo = TimeRefONo;
            this.Value = Value;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaWhenPhysicalRelative' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaWhenPhysicalRelative v)
        {
            System.UInt32 TimeRefONo;
            OcaTime Value;
            pos = OCP1.DecodeUInt32(buffer, pos, out TimeRefONo);
            pos = OcaTime.OCP1Decode(buffer, pos, out Value);
            v = new OcaWhenPhysicalRelative(TimeRefONo, Value);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaWhenPhysicalRelative' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 17;
        }

        public static uint OCP1EncodedLength(OcaWhenPhysicalRelative v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, TimeRefONo);
            pos = Value.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaWhenPhysicalRelative v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaWhenPhysicalRelative' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaWhenPhysicalRelative tmp = (OcaWhenPhysicalRelative)o;

            return ContentComparer.AreEqual(TimeRefONo, tmp.TimeRefONo) && ContentComparer.AreEqual(Value, tmp.Value);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaWhenPhysicalRelative.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(TimeRefONo) ^ ContentComparer.HashCode(Value);
        }
    }

    /// <summary>
    /// An item of the Job Queue in OcaTaskAgentManager.
    /// </summary>
    public class OcaJobQueueItem : OCP1.IDataType
    {

        /// <summary>
        /// ID of this queue item.
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// ONo of Executable to run
        /// </summary>
        public System.UInt32 ProgramONo;

        /// <summary>
        /// Run mode
        /// </summary>
        public OcaProgramRunMode RunMode;

        /// <summary>
        /// Run parameters to use
        /// </summary>
        public System.Byte[] RunParameters;

        /// <summary>
        /// When to run the Task
        /// </summary>
        public OneOf.OneOf<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative> RunWhen;

        /// <summary>
        /// Where to run the Task. Special values are as follows: 0 do not run 1 run
        /// on any available task in the scheduler's task list 2-4095 reserved
        /// 4096-up Value of ONo of OcaTaskAgent to use
        /// </summary>
        public System.UInt32 RunWhere;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaJobQueueItem() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaJobQueueItem(System.UInt32 ID, System.UInt32 ProgramONo, OcaProgramRunMode RunMode, System.Byte[] RunParameters, OneOf.OneOf<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative> RunWhen, System.UInt32 RunWhere)
        {
            this.ID = ID;
            this.ProgramONo = ProgramONo;
            this.RunMode = RunMode;
            this.RunParameters = RunParameters;
            this.RunWhen = RunWhen;
            this.RunWhere = RunWhere;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaJobQueueItem' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaJobQueueItem v)
        {
            System.UInt32 ID;
            System.UInt32 ProgramONo;
            OcaProgramRunMode RunMode;
            System.Byte[] RunParameters;
            OneOf.OneOf<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative> RunWhen;
            System.UInt32 RunWhere;
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            pos = OCP1.DecodeUInt32(buffer, pos, out ProgramONo);
            pos = OCP1.DecodeBitSet16<OcaProgramRunMode>(buffer, pos, out RunMode);
            pos = OCP1.DecodeBlob(buffer, pos, out RunParameters);
            pos = OCP1.DecodeVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(buffer, pos, out RunWhen, OcaWhenPhysicalAbsolute.OCP1Decode, OcaWhenPhysicalRelative.OCP1Decode);
            pos = OCP1.DecodeUInt32(buffer, pos, out RunWhere);
            v = new OcaJobQueueItem(ID, ProgramONo, RunMode, RunParameters, RunWhen, RunWhere);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaJobQueueItem' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += 4;
            bytes += 2;
            bytes += OCP1.EncodedLengthBlob(RunParameters);
            bytes += OCP1.EncodedLengthVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(RunWhen, OcaWhenPhysicalAbsolute.OCP1EncodedLength, OcaWhenPhysicalRelative.OCP1EncodedLength);
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaJobQueueItem v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ID);
            pos = OCP1.EncodeUInt32(buffer, pos, ProgramONo);
            pos = OCP1.EncodeBitSet16<OcaProgramRunMode>(buffer, pos, RunMode);
            pos = OCP1.EncodeBlob(buffer, pos, RunParameters);
            pos = OCP1.EncodeVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(buffer, pos, RunWhen, OcaWhenPhysicalAbsolute.OCP1Encoder, OcaWhenPhysicalRelative.OCP1Encoder);
            pos = OCP1.EncodeUInt32(buffer, pos, RunWhere);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaJobQueueItem v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaJobQueueItem' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaJobQueueItem tmp = (OcaJobQueueItem)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(ProgramONo, tmp.ProgramONo) && ContentComparer.AreEqual(RunMode, tmp.RunMode) && ContentComparer.AreEqual(RunParameters, tmp.RunParameters) && ContentComparer.AreEqual(RunWhen, tmp.RunWhen) && ContentComparer.AreEqual(RunWhere, tmp.RunWhere);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaJobQueueItem.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(ProgramONo) ^ ContentComparer.HashCode(RunMode) ^ ContentComparer.HashCode(RunParameters) ^ ContentComparer.HashCode(RunWhen) ^ ContentComparer.HashCode(RunWhere);
        }
    }

    /// <summary>
    /// Reasons why a Commandset terminated
    /// </summary>
    public enum OcaGenericEndState : byte
    {
        /// <summary>
        /// Commandset terminated normally
        /// </summary>
        CompletedNormally = 1,
        /// <summary>
        /// Commandset terminated in an orderly but exceptional manner.
        /// </summary>
        CompletedAbnormally = 2,
        /// <summary>
        /// Commandset execution was interrupted by controller action and did not
        /// complete.
        /// </summary>
        Interrupted = 3,
        /// <summary>
        /// Commandset encountered an error and did not complete.
        /// </summary>
        Failed = 4,
        _Min = 1,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaGenericEndState.
    /// </summary>
    public static class EncodersOcaGenericEndState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaGenericEndState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaGenericEndState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaGenericEndState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaGenericEndState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaGenericEndState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaGenericEndState._Min && tmp <= (byte)OcaGenericEndState._Max)
                v = (OcaGenericEndState)tmp;
            else
                v = OcaGenericEndState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaGenericEndState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaGenericEndState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// OcaBlob with ancillary field that shall specify the MIME type of the
    /// OcaBlob's content.
    /// </summary>
    public class OcaTypedBlob : OCP1.IDataType
    {

        /// <summary>
        /// MIME type of the content of the Content field.
        /// </summary>
        public System.String ContentType;

        /// <summary>
        /// OcaBlob whose payload has the format specified by the ContentType field.
        /// </summary>
        public System.Byte[] Content;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaTypedBlob() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTypedBlob(System.String ContentType, System.Byte[] Content)
        {
            this.ContentType = ContentType;
            this.Content = Content;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTypedBlob' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTypedBlob v)
        {
            System.String ContentType;
            System.Byte[] Content;
            pos = OCP1.DecodeString(buffer, pos, out ContentType);
            pos = OCP1.DecodeBlob(buffer, pos, out Content);
            v = new OcaTypedBlob(ContentType, Content);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTypedBlob' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(ContentType);
            bytes += OCP1.EncodedLengthBlob(Content);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaTypedBlob v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, ContentType);
            pos = OCP1.EncodeBlob(buffer, pos, Content);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTypedBlob v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTypedBlob' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTypedBlob tmp = (OcaTypedBlob)o;

            return ContentComparer.AreEqual(ContentType, tmp.ContentType) && ContentComparer.AreEqual(Content, tmp.Content);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTypedBlob.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ContentType) ^ ContentComparer.HashCode(Content);
        }
    }

    /// <summary>
    /// Execution result of a Program.
    /// </summary>
    public class OcaProgramResult : OCP1.IDataType
    {

        /// <summary>
        /// Completed normally, completed abnormally, aborted, or failed
        /// </summary>
        public OcaGenericEndState EndState;

        /// <summary>
        /// Program-specific return info - may be null.
        /// </summary>
        public OcaTypedBlob[] Data;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProgramResult() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProgramResult(OcaGenericEndState EndState, OcaTypedBlob[] Data)
        {
            this.EndState = EndState;
            this.Data = Data;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProgramResult' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProgramResult v)
        {
            OcaGenericEndState EndState;
            OcaTypedBlob[] Data;
            pos = EncodersOcaGenericEndState.OCP1Decode(buffer, pos, out EndState);
            pos = OCP1.DecodeArray<OcaTypedBlob>(buffer, pos, out Data, OcaTypedBlob.OCP1Decode);
            v = new OcaProgramResult(EndState, Data);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProgramResult' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthArray<OcaTypedBlob>(Data, OcaTypedBlob.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaProgramResult v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaGenericEndState.OCP1Encode(buffer, pos, EndState);
            pos = OCP1.EncodeArray<OcaTypedBlob>(buffer, pos, Data, OcaTypedBlob.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProgramResult v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProgramResult' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProgramResult tmp = (OcaProgramResult)o;

            return ContentComparer.AreEqual(EndState, tmp.EndState) && ContentComparer.AreEqual(Data, tmp.Data);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProgramResult.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(EndState) ^ ContentComparer.HashCode(Data);
        }
    }

    /// <summary>
    /// Execution result of a Command in a Commandset.
    /// </summary>
    public class OcaCommandResult : OCP1.IDataType
    {

        /// <summary>
        /// Status code returned by command method. nb This field replaces the
        /// previous field EndState as of AES70-2024.
        /// </summary>
        public OcaStatus Status;

        /// <summary>
        /// Command-specific return info - may be null. nb Datatype changed from
        /// OcaBlob to OcaList&lt;OcaLongBlob&gt; in AES70-2024.
        /// </summary>
        public System.Byte[][] Data;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaCommandResult() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaCommandResult(OcaStatus Status, System.Byte[][] Data)
        {
            this.Status = Status;
            this.Data = Data;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaCommandResult' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaCommandResult v)
        {
            OcaStatus Status;
            System.Byte[][] Data;
            pos = EncodersOcaStatus.OCP1Decode(buffer, pos, out Status);
            pos = OCP1.DecodeArray<System.Byte[]>(buffer, pos, out Data, OCP1.DecodeLongBlob);
            v = new OcaCommandResult(Status, Data);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaCommandResult' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthArray<System.Byte[]>(Data, OCP1.EncodedLengthLongBlob);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaCommandResult v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaStatus.OCP1Encode(buffer, pos, Status);
            pos = OCP1.EncodeArray<System.Byte[]>(buffer, pos, Data, OCP1.EncodeLongBlob);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaCommandResult v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaCommandResult' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaCommandResult tmp = (OcaCommandResult)o;

            return ContentComparer.AreEqual(Status, tmp.Status) && ContentComparer.AreEqual(Data, tmp.Data);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaCommandResult.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Status) ^ ContentComparer.HashCode(Data);
        }
    }

    /// <summary>
    /// Execution result of a Commandset
    /// </summary>
    public class OcaCommandSetResult : OCP1.IDataType
    {

        /// <summary>
        /// Completed normally, completed abnormally, aborted, or failed
        /// </summary>
        public OcaGenericEndState EndState;

        /// <summary>
        /// One entry per (successfully or unsuccessfully) executed command.
        /// Unexecuted commands are not in the list.
        /// </summary>
        public OcaCommandResult[] CommandResults;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaCommandSetResult() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaCommandSetResult(OcaGenericEndState EndState, OcaCommandResult[] CommandResults)
        {
            this.EndState = EndState;
            this.CommandResults = CommandResults;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaCommandSetResult' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaCommandSetResult v)
        {
            OcaGenericEndState EndState;
            OcaCommandResult[] CommandResults;
            pos = EncodersOcaGenericEndState.OCP1Decode(buffer, pos, out EndState);
            pos = OCP1.DecodeArray<OcaCommandResult>(buffer, pos, out CommandResults, OcaCommandResult.OCP1Decode);
            v = new OcaCommandSetResult(EndState, CommandResults);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaCommandSetResult' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthArray<OcaCommandResult>(CommandResults, OcaCommandResult.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaCommandSetResult v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaGenericEndState.OCP1Encode(buffer, pos, EndState);
            pos = OCP1.EncodeArray<OcaCommandResult>(buffer, pos, CommandResults, OcaCommandResult.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaCommandSetResult v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaCommandSetResult' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaCommandSetResult tmp = (OcaCommandSetResult)o;

            return ContentComparer.AreEqual(EndState, tmp.EndState) && ContentComparer.AreEqual(CommandResults, tmp.CommandResults);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaCommandSetResult.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(EndState) ^ ContentComparer.HashCode(CommandResults);
        }
    }

    /// <summary>
    /// Security types for stream endpoints
    /// </summary>
    public enum OcaSecurityType : byte
    {
        /// <summary>
        /// No security
        /// </summary>
        None = 0,
        /// <summary>
        /// Default security type for the current context
        /// </summary>
        Default = 1,
        _Min = 0,
        _Max = 1,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaSecurityType.
    /// </summary>
    public static class EncodersOcaSecurityType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaSecurityType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaSecurityType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaSecurityType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaSecurityType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaSecurityType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaSecurityType._Min && tmp <= (byte)OcaSecurityType._Max)
                v = (OcaSecurityType)tmp;
            else
                v = OcaSecurityType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaSecurityType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaSecurityType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Lock state of object
    /// </summary>
    public enum OcaLockState : byte
    {
        /// <summary>
        /// Not locked
        /// </summary>
        NoLock = 0,
        /// <summary>
        /// Others may read but not write. Lockholder may write.
        /// </summary>
        LockNoWrite = 1,
        /// <summary>
        /// No one except lockholder may read or write.
        /// </summary>
        LockNoReadWrite = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaLockState.
    /// </summary>
    public static class EncodersOcaLockState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaLockState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaLockState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaLockState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaLockState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaLockState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaLockState._Min && tmp <= (byte)OcaLockState._Max)
                v = (OcaLockState)tmp;
            else
                v = OcaLockState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaLockState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaLockState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>
    public class OcaClassIdentification : OCP1.IDataType
    {

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public System.UInt16[] ClassID;

        /// <summary>
        /// Version number of the class.
        /// </summary>
        public System.UInt16 ClassVersion;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaClassIdentification() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaClassIdentification(System.UInt16[] ClassID, System.UInt16 ClassVersion)
        {
            this.ClassID = ClassID;
            this.ClassVersion = ClassVersion;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaClassIdentification' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaClassIdentification v)
        {
            System.UInt16[] ClassID;
            System.UInt16 ClassVersion;
            pos = OCP1.DecodeArray<System.UInt16>(buffer, pos, out ClassID, OCP1.DecodeUInt16);
            pos = OCP1.DecodeUInt16(buffer, pos, out ClassVersion);
            v = new OcaClassIdentification(ClassID, ClassVersion);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaClassIdentification' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthArray<System.UInt16>(ClassID, OCP1.EncodedLengthUInt16);
            bytes += 2;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaClassIdentification v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeArray<System.UInt16>(buffer, pos, ClassID, OCP1.EncodeUInt16);
            pos = OCP1.EncodeUInt16(buffer, pos, ClassVersion);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaClassIdentification v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaClassIdentification' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaClassIdentification tmp = (OcaClassIdentification)o;

            return ContentComparer.AreEqual(ClassID, tmp.ClassID) && ContentComparer.AreEqual(ClassVersion, tmp.ClassVersion);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaClassIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ClassID) ^ ContentComparer.HashCode(ClassVersion);
        }
    }

    /// <summary>
    /// Object address. Composite of network address in which object resides,
    /// and object number.
    /// </summary>
    public class OcaOPath : OCP1.IDataType
    {

        /// <summary>
        /// Service ID of host that contains the referenced object, as registered in
        /// the network discovery system being used. Format depends on discovery
        /// system type. NOTE For AES70-2023 and later, the value for this property
        /// will normally be the Service Name of the target host's service, as
        /// registered in DNS-SD - see [AES70-3]. For AES70-2018, the value for this
        /// property will normally be the value of the ServiceID property of the
        /// OcaControlNetwork object that describes the target host's network
        /// connection. This property is inherited from OcaApplicationNetwork.
        /// </summary>
        public System.Byte[] HostID;

        /// <summary>
        /// Object number of referenced object.
        /// </summary>
        public System.UInt32 ONo;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaOPath() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaOPath(System.Byte[] HostID, System.UInt32 ONo)
        {
            this.HostID = HostID;
            this.ONo = ONo;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaOPath' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaOPath v)
        {
            System.Byte[] HostID;
            System.UInt32 ONo;
            pos = OCP1.DecodeBlob(buffer, pos, out HostID);
            pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
            v = new OcaOPath(HostID, ONo);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaOPath' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlob(HostID);
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaOPath v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlob(buffer, pos, HostID);
            pos = OCP1.EncodeUInt32(buffer, pos, ONo);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaOPath v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaOPath' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaOPath tmp = (OcaOPath)o;

            return ContentComparer.AreEqual(HostID, tmp.HostID) && ContentComparer.AreEqual(ONo, tmp.ONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaOPath.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(HostID) ^ ContentComparer.HashCode(ONo);
        }
    }

    /// <summary>
    /// Object identification. Composite of object number and object's class.
    /// Used mainly in discovery processes.
    /// </summary>
    public class OcaObjectIdentification : OCP1.IDataType
    {

        /// <summary>
        /// Object number of referenced object.
        /// </summary>
        public System.UInt32 ONo;

        /// <summary>
        /// Class identification of referenced object.
        /// </summary>
        public OcaClassIdentification ClassIdentification;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaObjectIdentification() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaObjectIdentification(System.UInt32 ONo, OcaClassIdentification ClassIdentification)
        {
            this.ONo = ONo;
            this.ClassIdentification = ClassIdentification;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaObjectIdentification' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaObjectIdentification v)
        {
            System.UInt32 ONo;
            OcaClassIdentification ClassIdentification;
            pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
            pos = OcaClassIdentification.OCP1Decode(buffer, pos, out ClassIdentification);
            v = new OcaObjectIdentification(ONo, ClassIdentification);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaObjectIdentification' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += ClassIdentification.OCP1EncodedLength();
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaObjectIdentification v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ONo);
            pos = ClassIdentification.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaObjectIdentification v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaObjectIdentification' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaObjectIdentification tmp = (OcaObjectIdentification)o;

            return ContentComparer.AreEqual(ONo, tmp.ONo) && ContentComparer.AreEqual(ClassIdentification, tmp.ClassIdentification);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaObjectIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ONo) ^ ContentComparer.HashCode(ClassIdentification);
        }
    }

    /// <summary>
    /// Representation of an OCA method ID. A class may define at most 255
    /// methods of its own. Additional methods may be inherited, so the total
    /// number may exceed 255.
    /// </summary>
    public struct OcaMethodID : OCP1.IDataType
    {

        /// <summary>
        /// Level in tree of class which defines this method (1=root)
        /// </summary>
        public System.UInt16 DefLevel;

        /// <summary>
        /// Index of the method (in the class description).
        /// </summary>
        public System.UInt16 MethodIndex;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMethodID(System.UInt16 DefLevel, System.UInt16 MethodIndex)
        {
            this.DefLevel = DefLevel;
            this.MethodIndex = MethodIndex;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMethodID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMethodID v)
        {
            System.UInt16 DefLevel;
            System.UInt16 MethodIndex;
            pos = OCP1.DecodeUInt16(buffer, pos, out DefLevel);
            pos = OCP1.DecodeUInt16(buffer, pos, out MethodIndex);
            v = new OcaMethodID(DefLevel, MethodIndex);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMethodID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 4;
        }

        public static uint OCP1EncodedLength(OcaMethodID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, DefLevel);
            pos = OCP1.EncodeUInt16(buffer, pos, MethodIndex);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMethodID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMethodID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMethodID tmp = (OcaMethodID)o;

            return ContentComparer.AreEqual(DefLevel, tmp.DefLevel) && ContentComparer.AreEqual(MethodIndex, tmp.MethodIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMethodID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(DefLevel) ^ ContentComparer.HashCode(MethodIndex);
        }
    }

    /// <summary>
    /// Representation of an OCA property ID. A class may define at most 255
    /// properties of its own. Additional properties may be inherited, so the
    /// total number may exceed 255.
    /// </summary>
    public struct OcaPropertyID : OCP1.IDataType
    {

        /// <summary>
        /// Level in tree of class which defines this property (1=root)
        /// </summary>
        public System.UInt16 DefLevel;

        /// <summary>
        /// Index of the property (in the class description).
        /// </summary>
        public System.UInt16 PropertyIndex;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPropertyID(System.UInt16 DefLevel, System.UInt16 PropertyIndex)
        {
            this.DefLevel = DefLevel;
            this.PropertyIndex = PropertyIndex;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPropertyID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPropertyID v)
        {
            System.UInt16 DefLevel;
            System.UInt16 PropertyIndex;
            pos = OCP1.DecodeUInt16(buffer, pos, out DefLevel);
            pos = OCP1.DecodeUInt16(buffer, pos, out PropertyIndex);
            v = new OcaPropertyID(DefLevel, PropertyIndex);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPropertyID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 4;
        }

        public static uint OCP1EncodedLength(OcaPropertyID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, DefLevel);
            pos = OCP1.EncodeUInt16(buffer, pos, PropertyIndex);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPropertyID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPropertyID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPropertyID tmp = (OcaPropertyID)o;

            return ContentComparer.AreEqual(DefLevel, tmp.DefLevel) && ContentComparer.AreEqual(PropertyIndex, tmp.PropertyIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPropertyID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(DefLevel) ^ ContentComparer.HashCode(PropertyIndex);
        }
    }

    /// <summary>
    /// Representation of an OCA event ID. A class may define at most 255 events
    /// of its own. Additional events may be inherited, so the total number may
    /// exceed 255.
    /// </summary>
    public struct OcaEventID : OCP1.IDataType
    {

        /// <summary>
        /// Level in tree of class which defines this event (1=root)
        /// </summary>
        public System.UInt16 DefLevel;

        /// <summary>
        /// Index of the event (in the class description).
        /// </summary>
        public System.UInt16 EventIndex;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaEventID(System.UInt16 DefLevel, System.UInt16 EventIndex)
        {
            this.DefLevel = DefLevel;
            this.EventIndex = EventIndex;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaEventID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaEventID v)
        {
            System.UInt16 DefLevel;
            System.UInt16 EventIndex;
            pos = OCP1.DecodeUInt16(buffer, pos, out DefLevel);
            pos = OCP1.DecodeUInt16(buffer, pos, out EventIndex);
            v = new OcaEventID(DefLevel, EventIndex);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaEventID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 4;
        }

        public static uint OCP1EncodedLength(OcaEventID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, DefLevel);
            pos = OCP1.EncodeUInt16(buffer, pos, EventIndex);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaEventID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaEventID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaEventID tmp = (OcaEventID)o;

            return ContentComparer.AreEqual(DefLevel, tmp.DefLevel) && ContentComparer.AreEqual(EventIndex, tmp.EventIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaEventID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(DefLevel) ^ ContentComparer.HashCode(EventIndex);
        }
    }

    /// <summary>
    /// Description of an OCA property, including property ID, Get and Set
    /// method IDs, and datatype.
    /// </summary>
    public struct OcaPropertyDescriptor : OCP1.IDataType
    {

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public OcaPropertyID PropertyID;

        /// <summary>
        /// The base datatype of the property. Chosen from an enum datatype that
        /// represents the available set of basedatatypes.
        /// </summary>
        public OcaBaseDataType BaseDataType;

        /// <summary>
        /// Method ID of GET method
        /// </summary>
        public OcaMethodID GetterMethodID;

        /// <summary>
        /// Method ID of SET method
        /// </summary>
        public OcaMethodID SetterMethodID;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPropertyDescriptor(OcaPropertyID PropertyID, OcaBaseDataType BaseDataType, OcaMethodID GetterMethodID, OcaMethodID SetterMethodID)
        {
            this.PropertyID = PropertyID;
            this.BaseDataType = BaseDataType;
            this.GetterMethodID = GetterMethodID;
            this.SetterMethodID = SetterMethodID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPropertyDescriptor' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPropertyDescriptor v)
        {
            OcaPropertyID PropertyID;
            OcaBaseDataType BaseDataType;
            OcaMethodID GetterMethodID;
            OcaMethodID SetterMethodID;
            pos = OcaPropertyID.OCP1Decode(buffer, pos, out PropertyID);
            pos = EncodersOcaBaseDataType.OCP1Decode(buffer, pos, out BaseDataType);
            pos = OcaMethodID.OCP1Decode(buffer, pos, out GetterMethodID);
            pos = OcaMethodID.OCP1Decode(buffer, pos, out SetterMethodID);
            v = new OcaPropertyDescriptor(PropertyID, BaseDataType, GetterMethodID, SetterMethodID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPropertyDescriptor' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 13;
        }

        public static uint OCP1EncodedLength(OcaPropertyDescriptor v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = PropertyID.OCP1Encode(buffer, pos);
            pos = EncodersOcaBaseDataType.OCP1Encode(buffer, pos, BaseDataType);
            pos = GetterMethodID.OCP1Encode(buffer, pos);
            pos = SetterMethodID.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPropertyDescriptor v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPropertyDescriptor' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPropertyDescriptor tmp = (OcaPropertyDescriptor)o;

            return ContentComparer.AreEqual(PropertyID, tmp.PropertyID) && ContentComparer.AreEqual(BaseDataType, tmp.BaseDataType) && ContentComparer.AreEqual(GetterMethodID, tmp.GetterMethodID) && ContentComparer.AreEqual(SetterMethodID, tmp.SetterMethodID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPropertyDescriptor.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(PropertyID) ^ ContentComparer.HashCode(BaseDataType) ^ ContentComparer.HashCode(GetterMethodID) ^ ContentComparer.HashCode(SetterMethodID);
        }
    }

    /// <summary>
    /// Identification of an OCA property instance, including object number,
    /// property ID, Get and Set method IDs, and datatype.
    /// </summary>
    public class OcaProperty : OCP1.IDataType
    {

        /// <summary>
        /// Object number
        /// </summary>
        public System.UInt32 ONo;

        /// <summary>
        /// Property descriptor.
        /// </summary>
        public OcaPropertyDescriptor Descriptor;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProperty() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProperty(System.UInt32 ONo, OcaPropertyDescriptor Descriptor)
        {
            this.ONo = ONo;
            this.Descriptor = Descriptor;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProperty' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProperty v)
        {
            System.UInt32 ONo;
            OcaPropertyDescriptor Descriptor;
            pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
            pos = OcaPropertyDescriptor.OCP1Decode(buffer, pos, out Descriptor);
            v = new OcaProperty(ONo, Descriptor);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProperty' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 17;
        }

        public static uint OCP1EncodedLength(OcaProperty v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ONo);
            pos = Descriptor.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProperty v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProperty' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProperty tmp = (OcaProperty)o;

            return ContentComparer.AreEqual(ONo, tmp.ONo) && ContentComparer.AreEqual(Descriptor, tmp.Descriptor);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProperty.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ONo) ^ ContentComparer.HashCode(Descriptor);
        }
    }

    /// <summary>
    /// Descriptor of a Counter update, used by OcaCounterNotifier, in its
    /// CounterUpdate() event and its GetLastUpdate() method.
    /// </summary>
    public class OcaCounterUpdate : OCP1.IDataType
    {

        /// <summary>
        /// Identifies Counterset within Device.
        /// </summary>
        public System.Byte[] CounterSetID;

        /// <summary>
        /// Identifies Counter within Counterset.
        /// </summary>
        public System.UInt16 CounterID;

        /// <summary>
        /// The Counter's value.
        /// </summary>
        public System.UInt64 Value;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaCounterUpdate() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaCounterUpdate(System.Byte[] CounterSetID, System.UInt16 CounterID, System.UInt64 Value)
        {
            this.CounterSetID = CounterSetID;
            this.CounterID = CounterID;
            this.Value = Value;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaCounterUpdate' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaCounterUpdate v)
        {
            System.Byte[] CounterSetID;
            System.UInt16 CounterID;
            System.UInt64 Value;
            pos = OCP1.DecodeBlob(buffer, pos, out CounterSetID);
            pos = OCP1.DecodeUInt16(buffer, pos, out CounterID);
            pos = OCP1.DecodeUInt64(buffer, pos, out Value);
            v = new OcaCounterUpdate(CounterSetID, CounterID, Value);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaCounterUpdate' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlob(CounterSetID);
            bytes += 2;
            bytes += 8;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaCounterUpdate v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlob(buffer, pos, CounterSetID);
            pos = OCP1.EncodeUInt16(buffer, pos, CounterID);
            pos = OCP1.EncodeUInt64(buffer, pos, Value);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaCounterUpdate v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaCounterUpdate' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaCounterUpdate tmp = (OcaCounterUpdate)o;

            return ContentComparer.AreEqual(CounterSetID, tmp.CounterSetID) && ContentComparer.AreEqual(CounterID, tmp.CounterID) && ContentComparer.AreEqual(Value, tmp.Value);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaCounterUpdate.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(CounterSetID) ^ ContentComparer.HashCode(CounterID) ^ ContentComparer.HashCode(Value);
        }
    }

    /// <summary>
    /// Standard status codes returned from method calls.
    /// </summary>
    public enum OcaStatus : byte
    {
        /// <summary>
        /// Method call was successful.
        /// </summary>
        OK = 0,
        /// <summary>
        /// Controller sent a Control Protocol PDU whose protocol version the Device
        /// cannot handle.
        /// </summary>
        ProtocolVersionError = 1,
        /// <summary>
        /// Command execution failed due to an internal Device error.
        /// </summary>
        DeviceError = 2,
        /// <summary>
        /// Command attempted to access an object with a lock status too restrictive
        /// for the requested operation.
        /// </summary>
        Locked = 3,
        /// <summary>
        /// One or more method parameters in a Command was in an invalid format.
        /// </summary>
        BadFormat = 4,
        /// <summary>
        /// Object number in a Command referenced a nonexistent object.
        /// </summary>
        BadONo = 5,
        /// <summary>
        /// One or more method parameters given in a Command was unacceptable in the
        /// current context, or a required parameter was missing.
        /// </summary>
        ParameterError = 6,
        /// <summary>
        /// One or more parameter values given in a Command was too large or too
        /// small for the current context.
        /// </summary>
        ParameterOutOfRange = 7,
        /// <summary>
        /// Method ID in Command referenced a method the Device does not implement.
        /// </summary>
        NotImplemented = 8,
        /// <summary>
        /// Command requested an action that is invalid in the current context.
        /// </summary>
        InvalidRequest = 9,
        /// <summary>
        /// Command execution failed, but not due to an internal Device error.
        /// </summary>
        ProcessingFailed = 10,
        /// <summary>
        /// Method ID in a Command referenced a nonexistent method.
        /// </summary>
        BadMethod = 11,
        /// <summary>
        /// Command execution partly succeeded. Example: in a method that operates
        /// on a specified list of items, some items were processed successfully,
        /// some not.
        /// </summary>
        PartiallySucceeded = 12,
        /// <summary>
        /// Device failed to process a Command within the given timeout time. Valid
        /// only for methods with timeout parameters.
        /// </summary>
        Timeout = 13,
        /// <summary>
        /// Device did not have enough available memory to store an incoming PDU.
        /// </summary>
        BufferOverflow = 14,
        /// <summary>
        /// Command requested an action for which the Controller had insufficient
        /// permission.
        /// </summary>
        PermissionDenied = 15,
        /// <summary>
        /// Device did not have enough available memory to process the Command.
        /// </summary>
        OutOfMemory = 16,
        /// <summary>
        /// Command could not be executed because required resources are busy.
        /// </summary>
        Busy = 17,
        _Min = 0,
        _Max = 17,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaStatus.
    /// </summary>
    public static class EncodersOcaStatus
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaStatus.
        /// </summary>
        public static uint OCP1EncodedLength(OcaStatus v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaStatus. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaStatus._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaStatus v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaStatus._Min && tmp <= (byte)OcaStatus._Max)
                v = (OcaStatus)tmp;
            else
                v = OcaStatus._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaStatus.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaStatus v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Bitset that specifies the fields to be returned by a search for Action
    /// Objects in a Block
    /// </summary>
    public class OcaActionObjectSearchResultFlags : OcaBitSet16
    {
        public OcaActionObjectSearchResultFlags() : base()
        {
        }

        public OcaActionObjectSearchResultFlags(ushort data) : base(data)
        {
        }

        /// <summary>
        /// 1 to return Object number
        /// </summary>
        public bool ONo
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// 1 to return Class identification
        /// </summary>
        public bool ClassIdentification
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// 1 to return Container path
        /// </summary>
        public bool ContainerPath
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }

        /// <summary>
        /// 1 to return Role
        /// </summary>
        public bool Role
        {
            get
            {
                return this[3];
            }
            set
            {
                this[3] = value;
            }
        }

        /// <summary>
        /// 1 to return Label
        /// </summary>
        public bool Label
        {
            get
            {
                return this[4];
            }
            set
            {
                this[4] = value;
            }
        }
    }

    /// <summary>
    /// Result of Action Object search via the FindActionObject...() methods of
    /// OcaBlock. Dynamic format, form used depends on type of search and
    /// options.
    /// </summary>
    public class OcaActionObjectSearchResult : OCP1.IDataType
    {

        /// <summary>
        /// ONo &amp; class identification of Action Object found
        /// </summary>
        public OcaObjectIdentification Identification;

        /// <summary>
        /// Array of ONos leading from root to this Action Object's Owner
        /// </summary>
        public System.UInt32[] ContainerPath;

        /// <summary>
        /// Role property of Action Object found
        /// </summary>
        public System.String Role;

        /// <summary>
        /// Label property of Action Object found
        /// </summary>
        public System.String Label;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaActionObjectSearchResult() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaActionObjectSearchResult(OcaObjectIdentification Identification, System.UInt32[] ContainerPath, System.String Role, System.String Label)
        {
            this.Identification = Identification;
            this.ContainerPath = ContainerPath;
            this.Role = Role;
            this.Label = Label;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaActionObjectSearchResult' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaActionObjectSearchResult v)
        {
            OcaObjectIdentification Identification;
            System.UInt32[] ContainerPath;
            System.String Role;
            System.String Label;
            pos = OcaObjectIdentification.OCP1Decode(buffer, pos, out Identification);
            pos = OCP1.DecodeArray<System.UInt32>(buffer, pos, out ContainerPath, OCP1.DecodeUInt32);
            pos = OCP1.DecodeString(buffer, pos, out Role);
            pos = OCP1.DecodeString(buffer, pos, out Label);
            v = new OcaActionObjectSearchResult(Identification, ContainerPath, Role, Label);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaActionObjectSearchResult' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += Identification.OCP1EncodedLength();
            bytes += OCP1.EncodedLengthArray<System.UInt32>(ContainerPath, OCP1.EncodedLengthUInt32);
            bytes += OCP1.EncodedLengthString(Role);
            bytes += OCP1.EncodedLengthString(Label);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaActionObjectSearchResult v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = Identification.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeArray<System.UInt32>(buffer, pos, ContainerPath, OCP1.EncodeUInt32);
            pos = OCP1.EncodeString(buffer, pos, Role);
            pos = OCP1.EncodeString(buffer, pos, Label);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaActionObjectSearchResult v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaActionObjectSearchResult' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaActionObjectSearchResult tmp = (OcaActionObjectSearchResult)o;

            return ContentComparer.AreEqual(Identification, tmp.Identification) && ContentComparer.AreEqual(ContainerPath, tmp.ContainerPath) && ContentComparer.AreEqual(Role, tmp.Role) && ContentComparer.AreEqual(Label, tmp.Label);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaActionObjectSearchResult.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Identification) ^ ContentComparer.HashCode(ContainerPath) ^ ContentComparer.HashCode(Role) ^ ContentComparer.HashCode(Label);
        }
    }

    /// <summary>
    /// Result of Dataset search via the FindDatasets(...) and
    /// FindDatasetsRecursive(...) methods of OcaBlock.
    /// </summary>
    public class OcaDatasetSearchResult : OCP1.IDataType
    {

        /// <summary>
        /// Member descriptor of Dataset Object
        /// </summary>
        public OcaBlockMember Object;

        /// <summary>
        /// Dataset name
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Dataset type
        /// </summary>
        public System.String Type;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaDatasetSearchResult() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaDatasetSearchResult(OcaBlockMember Object, System.String Name, System.String Type)
        {
            this.Object = Object;
            this.Name = Name;
            this.Type = Type;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaDatasetSearchResult' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaDatasetSearchResult v)
        {
            OcaBlockMember Object;
            System.String Name;
            System.String Type;
            pos = OcaBlockMember.OCP1Decode(buffer, pos, out Object);
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OCP1.DecodeString(buffer, pos, out Type);
            v = new OcaDatasetSearchResult(Object, Name, Type);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaDatasetSearchResult' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += Object.OCP1EncodedLength();
            bytes += OCP1.EncodedLengthString(Name);
            bytes += OCP1.EncodedLengthString(Type);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaDatasetSearchResult v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = Object.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = OCP1.EncodeString(buffer, pos, Type);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaDatasetSearchResult v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaDatasetSearchResult' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaDatasetSearchResult tmp = (OcaDatasetSearchResult)o;

            return ContentComparer.AreEqual(Object, tmp.Object) && ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(Type, tmp.Type);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaDatasetSearchResult.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Object) ^ ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(Type);
        }
    }

    /// <summary>
    /// Bitset that defines a Block's Configurability.
    /// </summary>
    public class OcaBlockConfigurability : OcaBitSet16
    {
        public OcaBlockConfigurability() : base()
        {
        }

        public OcaBlockConfigurability(ushort data) : base(data)
        {
        }

        /// <summary>
        /// Bit. If zero, Action Objects shall not be added or removed while Online.
        /// If one, Action Objects may be added or deleted, either by Controllers or
        /// by the Device itself.
        /// </summary>
        public bool ActionObjects
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// Bit: If zero, Signal Paths shall not be added or removed while Online.
        /// If one, Signal Paths may be added or deleted, either by Controllers or
        /// by the Device itself.
        /// </summary>
        public bool SignalPaths
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// Bit: If zero, DatasetObjects shall not be added or removed while Online.
        /// If one, Datasets may be added or deleted, either by Controllers or by
        /// the Device itself.
        /// </summary>
        public bool DatasetObjects
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }
    }

    /// <summary>
    /// Globally unique identifier of something that belongs to an organization.
    /// An identifier with both Authority and ID fields of zero shall be
    /// interpreted as a null value.
    /// </summary>
    public class OcaGlobalTypeIdentifier : OCP1.IDataType
    {

        /// <summary>
        /// Unique identifier of organization that has authority over this reusable
        /// block type.
        /// </summary>
        public byte[/* 3 */] Organization;

        /// <summary>
        /// ID of item defined by given Authority. Value is unique within the given
        /// Authority.
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaGlobalTypeIdentifier() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaGlobalTypeIdentifier(byte[/* 3 */] Organization, System.UInt32 ID)
        {
            this.Organization = Organization;
            this.ID = ID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaGlobalTypeIdentifier' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaGlobalTypeIdentifier v)
        {
            byte[/* 3 */] Organization;
            System.UInt32 ID;
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out Organization, 3);
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            v = new OcaGlobalTypeIdentifier(Organization, ID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaGlobalTypeIdentifier' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlobFixedLen(Organization, 3);
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaGlobalTypeIdentifier v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, Organization, 3);
            pos = OCP1.EncodeUInt32(buffer, pos, ID);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaGlobalTypeIdentifier v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaGlobalTypeIdentifier' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaGlobalTypeIdentifier tmp = (OcaGlobalTypeIdentifier)o;

            return ContentComparer.AreEqual(Organization, tmp.Organization) && ContentComparer.AreEqual(ID, tmp.ID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGlobalTypeIdentifier.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Organization) ^ ContentComparer.HashCode(ID);
        }
    }

    /// <summary>
    /// Bitset to indicate which method parameters contain valid data. The
    /// position of a bit in the bitset shall correspond to the ordinal position
    /// of the respective parameter of the method in question.
    /// </summary>
    public class OcaParameterMask : OcaBitSet16
    {
        public OcaParameterMask() : base()
        {
        }

        public OcaParameterMask(ushort data) : base(data)
        {
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par1
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par2
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par3
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par4
        {
            get
            {
                return this[3];
            }
            set
            {
                this[3] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par5
        {
            get
            {
                return this[4];
            }
            set
            {
                this[4] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par6
        {
            get
            {
                return this[5];
            }
            set
            {
                this[5] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par7
        {
            get
            {
                return this[6];
            }
            set
            {
                this[6] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par8
        {
            get
            {
                return this[7];
            }
            set
            {
                this[7] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par9
        {
            get
            {
                return this[8];
            }
            set
            {
                this[8] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par10
        {
            get
            {
                return this[9];
            }
            set
            {
                this[9] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par11
        {
            get
            {
                return this[10];
            }
            set
            {
                this[10] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par12
        {
            get
            {
                return this[11];
            }
            set
            {
                this[11] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par13
        {
            get
            {
                return this[12];
            }
            set
            {
                this[12] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par14
        {
            get
            {
                return this[13];
            }
            set
            {
                this[13] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par15
        {
            get
            {
                return this[14];
            }
            set
            {
                this[14] = value;
            }
        }

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool Par16
        {
            get
            {
                return this[15];
            }
            set
            {
                this[15] = value;
            }
        }
    }

    /// <summary>
    /// Type of string comparison.
    /// </summary>
    public enum OcaStringComparisonType : byte
    {
        /// <summary>
        /// Exact comparison, Case-sensitive.
        /// </summary>
        Exact = 0,
        /// <summary>
        /// Match all strings whose initial substrings equal the given key.
        /// Case-sensitive.
        /// </summary>
        Substring = 1,
        /// <summary>
        /// Match all strings that contain the given key. Case-sensitive.
        /// </summary>
        Contains = 2,
        /// <summary>
        /// Exact comparison. Case-insensitive.
        /// </summary>
        ExactCaseInsensitive = 3,
        /// <summary>
        /// Match all strings whose initial substrings equal the given key.
        /// Case-insensitive.
        /// </summary>
        SubstringCaseInsensitive = 4,
        /// <summary>
        /// Match all strings that contain the given key. Case-insensitive.
        /// </summary>
        ContainsCaseInsensitive = 5,
        _Min = 0,
        _Max = 5,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaStringComparisonType.
    /// </summary>
    public static class EncodersOcaStringComparisonType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaStringComparisonType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaStringComparisonType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaStringComparisonType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaStringComparisonType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaStringComparisonType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaStringComparisonType._Min && tmp <= (byte)OcaStringComparisonType._Max)
                v = (OcaStringComparisonType)tmp;
            else
                v = OcaStringComparisonType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaStringComparisonType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaStringComparisonType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// BItset that specifies which fields in OcaPositionAndOrientation are
    /// used. A "1" value shall signify that the corresponding
    /// OcaPositionAndOrientation field is used.
    /// </summary>
    public class OcaPositionDescriptorFieldFlags : OcaBitSet16
    {
        public OcaPositionDescriptorFieldFlags() : base()
        {
        }

        public OcaPositionDescriptorFieldFlags(ushort data) : base(data)
        {
        }

        /// <summary>
        /// TRUE if and only if Value[1] is valid
        /// </summary>
        public bool Field1
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Value[2] is valid
        /// </summary>
        public bool Field2
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Value[3] is valid
        /// </summary>
        public bool Field3
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Value[4] is valid
        /// </summary>
        public bool Field4
        {
            get
            {
                return this[3];
            }
            set
            {
                this[3] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Value[5] is valid
        /// </summary>
        public bool Field5
        {
            get
            {
                return this[4];
            }
            set
            {
                this[4] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Value[6] is valid
        /// </summary>
        public bool Field6
        {
            get
            {
                return this[5];
            }
            set
            {
                this[5] = value;
            }
        }
    }

    /// <summary>
    /// Enumeration that designates the type of position coordinate system used.
    /// For details, see the AES70-1 description of the OcaPhysicalPosition
    /// class.
    /// </summary>
    public enum OcaPositionCoordinateSystem : byte
    {
        /// <summary>
        /// Six-axis robotic coordinates: {X, Y, Z, rX, rY, rZ} . r&lt;axis&gt;
        /// shall be anticlockwise rotation around the given axis - X, Y, or Z. For
        /// details, see AES70-1, section 5.5.9.
        /// </summary>
        Robotic = 1,
        /// <summary>
        /// Object-based audio, polar version, per section 8 of the ITU radio Audio
        /// Definition Model defined in ITU-R BS.2076-1. For details, see the ITU
        /// standard and AES70-1, section 5.5.9. - Azimuth shall be angle in the
        /// horizontal plane with 0 degrees as straight ahead, and positive angles
        /// to the left (or anti-clockwise) when viewed from above. - Elevation
        /// shall be angle in the vertical plane with 0 degrees horizontally ahead,
        /// and positive angles going up.
        /// </summary>
        ItuAudioObjectBasedPolar = 2,
        /// <summary>
        /// Object-based audio, Cartesian version, per section 8 of the ITU radio
        /// Audio Definition Model defined in ITU-R BS.2076-1. For details, see the
        /// ITU standard and AES70-1, section 5.5.9.
        /// </summary>
        ItuAudioObjectBasedCartesian = 3,
        /// <summary>
        /// Scene-based audio, polar version, per section 8 of the ITU radio Audio
        /// Definition Model defined in ITU-R BS.2076-1. For details, see the ITU
        /// standard and AES70-1, section 5.5.9.
        /// </summary>
        ItuAudioSceneBasedPolar = 4,
        /// <summary>
        /// Scene-based audio, Cartesian version, per section 8 of the ITU radio
        /// Audio Definition Model defined in ITU-R BS.2076-1. For details, see the
        /// ITU standard and AES70-1, section 5.5.9.
        /// </summary>
        ItuAudioSceneBasedCartesian = 5,
        /// <summary>
        /// Terrestrial navigation format: {Longitude, Latitude, Altitude}.
        /// </summary>
        NAV = 6,
        /// <summary>
        /// Base value for proprietary extensions. Proprietary extensions shall be
        /// numbered starting from this value.
        /// </summary>
        ProprietaryBase = 128,
        _Min = 1,
        _Max = 128,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPositionCoordinateSystem.
    /// </summary>
    public static class EncodersOcaPositionCoordinateSystem
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPositionCoordinateSystem.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPositionCoordinateSystem v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPositionCoordinateSystem. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPositionCoordinateSystem._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPositionCoordinateSystem v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPositionCoordinateSystem._Min && tmp <= (byte)OcaPositionCoordinateSystem._Max)
                v = (OcaPositionCoordinateSystem)tmp;
            else
                v = OcaPositionCoordinateSystem._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPositionCoordinateSystem.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPositionCoordinateSystem v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// A six-axis (c1,c2,c3,c4,c5,c6) coordinate. For mechanical systems, these
    /// axes shall be interpreted as follows: - c1 = X; axial (fore-and-aft)
    /// position - c2 = Y; lateral (side-to-side) position - c3 = Z; vertical
    /// position - c4 = rX; rotation around the X-axis, also known as Roll - c5
    /// = rY; rotation around the Y-axis, also known as Pitch - c6 = rZ;
    /// rotation around the Z-axis. also known as Yaw Rotation angles are
    /// measured according to the right-hand rule: if the right hand "holds" an
    /// axis with the thumb pointing in the direction of ascending coordinate
    /// values, then the fingers point in the direction of ascending angle
    /// values. For GPS systems, these axes shall be interpreted as follows: -
    /// c1 = longitude - c2 = latitude - c3 = altitude - c4 : not used - c5 :
    /// not used - c6 : not used
    /// </summary>
    public class OcaPositionDescriptor : OCP1.IDataType
    {

        /// <summary>
        /// Type of position coordinate system - see AES70-1, section 5.5.9.
        /// </summary>
        public OcaPositionCoordinateSystem CoordinateSystem;

        /// <summary>
        /// Which fields of the Values[] array contain valid values.
        /// </summary>
        public OcaPositionDescriptorFieldFlags FieldFlags;

        /// <summary>
        /// The coordinates
        /// </summary>
        public System.Single[] Values;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaPositionDescriptor() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPositionDescriptor(OcaPositionCoordinateSystem CoordinateSystem, OcaPositionDescriptorFieldFlags FieldFlags, System.Single[] Values)
        {
            this.CoordinateSystem = CoordinateSystem;
            this.FieldFlags = FieldFlags;
            this.Values = Values;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPositionDescriptor' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPositionDescriptor v)
        {
            OcaPositionCoordinateSystem CoordinateSystem;
            OcaPositionDescriptorFieldFlags FieldFlags;
            System.Single[] Values;
            pos = EncodersOcaPositionCoordinateSystem.OCP1Decode(buffer, pos, out CoordinateSystem);
            pos = OCP1.DecodeBitSet16<OcaPositionDescriptorFieldFlags>(buffer, pos, out FieldFlags);
            pos = OCP1.DecodeArrayFixedLen<System.Single>(buffer, pos, out Values, 6, OCP1.DecodeSingle);
            v = new OcaPositionDescriptor(CoordinateSystem, FieldFlags, Values);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPositionDescriptor' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 27;
        }

        public static uint OCP1EncodedLength(OcaPositionDescriptor v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaPositionCoordinateSystem.OCP1Encode(buffer, pos, CoordinateSystem);
            pos = OCP1.EncodeBitSet16<OcaPositionDescriptorFieldFlags>(buffer, pos, FieldFlags);
            pos = OCP1.EncodeArrayFixedLen<System.Single>(buffer, pos, Values, 6, OCP1.EncodeSingle);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPositionDescriptor v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPositionDescriptor' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPositionDescriptor tmp = (OcaPositionDescriptor)o;

            return ContentComparer.AreEqual(CoordinateSystem, tmp.CoordinateSystem) && ContentComparer.AreEqual(FieldFlags, tmp.FieldFlags) && ContentComparer.AreEqual(Values, tmp.Values);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPositionDescriptor.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(CoordinateSystem) ^ ContentComparer.HashCode(FieldFlags) ^ ContentComparer.HashCode(Values);
        }
    }

    /// <summary>
    /// Media stream endpoint descriptor. Collected by
    /// OcaMediaTransportApplication.
    /// </summary>
    public class OcaMediaStreamEndpoint : OCP1.IDataType
    {

        /// <summary>
        /// Internal ID.
        /// </summary>
        public System.UInt32 IDInternal;

        /// <summary>
        /// Public identifier of endpoint. May be advertised on the network.
        /// </summary>
        public System.Byte[] IDExternal;

        /// <summary>
        /// Input or output (input -&gt; samples flow into endpoint from network,
        /// output-&gt;samples flow out of endpoint into network)
        /// </summary>
        public OcaIODirection Direction;

        /// <summary>
        /// Arbitrary user-settable label for endpoint.
        /// </summary>
        public System.String UserLabel;

        /// <summary>
        /// ID(s) of the Network Assignment(s) this endpoint is using.
        /// </summary>
        public System.UInt16[] NetworkAssignmentIDs;

        /// <summary>
        /// Media stream mode capabilities of this endpoint. List of indexes into
        /// OcaMediaTransportApplication.MediaStreamModeCapabilities.
        /// </summary>
        public System.UInt16[] StreamModeCapabilityIDs;

        /// <summary>
        /// ONo of OcaMediaClock3 media clock for this endpoint.
        /// </summary>
        public System.UInt32 ClockONo;

        /// <summary>
        /// TRUE if and only if channel map may be modified at runtime.
        /// </summary>
        public System.Boolean ChannelMapDynamic;

        /// <summary>
        /// Map of this endpoint's signal channels to OCA Ports of the owning
        /// OcaMediaTransportApplication object. Each input endpoint channel may be
        /// mapped to zero or more output Ports; each output endpoint channel may be
        /// mapped to at most one input Port.
        /// </summary>
        public Dictionary<System.UInt16, List<OcaPortID>> ChannelMap;

        /// <summary>
        /// Alignment Level of the endpoint. The dBFS value is referenced to the
        /// endpoint's fullscale value, not to Device's internal fullscale value.
        /// </summary>
        public System.Single AlignmentLevel;

        /// <summary>
        /// Stream mode of current connection. If there is a no current connection,
        /// value is undefined.
        /// </summary>
        public OcaMediaStreamMode CurrentStreamMode;

        /// <summary>
        /// Security type of this endpoint, if any.
        /// </summary>
        public OcaSecurityType SecurityType;

        /// <summary>
        /// Unicast or multicast
        /// </summary>
        public OcaMediaStreamCastMode StreamCastMode;

        /// <summary>
        /// Adaptation-specific connection data, e.g. IP addresses and ports of
        /// input and output endpoints. Specific media transport adaptations will
        /// define the fine-structure of this OcaBlob.
        /// </summary>
        public System.Byte[] AdaptationData;

        /// <summary>
        /// ID of redundant set this endpoint belongs to. Unique within
        /// OcaMediaTransportApplication instance.
        /// </summary>
        public System.UInt16 RedundantSetID;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaStreamEndpoint() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaStreamEndpoint(System.UInt32 IDInternal, System.Byte[] IDExternal, OcaIODirection Direction, System.String UserLabel, System.UInt16[] NetworkAssignmentIDs, System.UInt16[] StreamModeCapabilityIDs, System.UInt32 ClockONo, System.Boolean ChannelMapDynamic, Dictionary<System.UInt16, List<OcaPortID>> ChannelMap, System.Single AlignmentLevel, OcaMediaStreamMode CurrentStreamMode, OcaSecurityType SecurityType, OcaMediaStreamCastMode StreamCastMode, System.Byte[] AdaptationData, System.UInt16 RedundantSetID)
        {
            this.IDInternal = IDInternal;
            this.IDExternal = IDExternal;
            this.Direction = Direction;
            this.UserLabel = UserLabel;
            this.NetworkAssignmentIDs = NetworkAssignmentIDs;
            this.StreamModeCapabilityIDs = StreamModeCapabilityIDs;
            this.ClockONo = ClockONo;
            this.ChannelMapDynamic = ChannelMapDynamic;
            this.ChannelMap = ChannelMap;
            this.AlignmentLevel = AlignmentLevel;
            this.CurrentStreamMode = CurrentStreamMode;
            this.SecurityType = SecurityType;
            this.StreamCastMode = StreamCastMode;
            this.AdaptationData = AdaptationData;
            this.RedundantSetID = RedundantSetID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaStreamEndpoint' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaStreamEndpoint v)
        {
            System.UInt32 IDInternal;
            System.Byte[] IDExternal;
            OcaIODirection Direction;
            System.String UserLabel;
            System.UInt16[] NetworkAssignmentIDs;
            System.UInt16[] StreamModeCapabilityIDs;
            System.UInt32 ClockONo;
            System.Boolean ChannelMapDynamic;
            Dictionary<System.UInt16, List<OcaPortID>> ChannelMap;
            System.Single AlignmentLevel;
            OcaMediaStreamMode CurrentStreamMode;
            OcaSecurityType SecurityType;
            OcaMediaStreamCastMode StreamCastMode;
            System.Byte[] AdaptationData;
            System.UInt16 RedundantSetID;
            pos = OCP1.DecodeUInt32(buffer, pos, out IDInternal);
            pos = OCP1.DecodeBlob(buffer, pos, out IDExternal);
            pos = EncodersOcaIODirection.OCP1Decode(buffer, pos, out Direction);
            pos = OCP1.DecodeString(buffer, pos, out UserLabel);
            pos = OCP1.DecodeArray<System.UInt16>(buffer, pos, out NetworkAssignmentIDs, OCP1.DecodeUInt16);
            pos = OCP1.DecodeArray<System.UInt16>(buffer, pos, out StreamModeCapabilityIDs, OCP1.DecodeUInt16);
            pos = OCP1.DecodeUInt32(buffer, pos, out ClockONo);
            pos = OCP1.DecodeBoolean(buffer, pos, out ChannelMapDynamic);
            pos = OCP1.DecodeMultiMap<System.UInt16, OcaPortID>(buffer, pos, out ChannelMap, OCP1.DecodeUInt16, OcaPortID.OCP1Decode);
            pos = OCP1.DecodeSingle(buffer, pos, out AlignmentLevel);
            pos = OcaMediaStreamMode.OCP1Decode(buffer, pos, out CurrentStreamMode);
            pos = EncodersOcaSecurityType.OCP1Decode(buffer, pos, out SecurityType);
            pos = EncodersOcaMediaStreamCastMode.OCP1Decode(buffer, pos, out StreamCastMode);
            pos = OCP1.DecodeBlob(buffer, pos, out AdaptationData);
            pos = OCP1.DecodeUInt16(buffer, pos, out RedundantSetID);
            v = new OcaMediaStreamEndpoint(IDInternal, IDExternal, Direction, UserLabel, NetworkAssignmentIDs, StreamModeCapabilityIDs, ClockONo, ChannelMapDynamic, ChannelMap, AlignmentLevel, CurrentStreamMode, SecurityType, StreamCastMode, AdaptationData, RedundantSetID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaStreamEndpoint' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += OCP1.EncodedLengthBlob(IDExternal);
            bytes += 1;
            bytes += OCP1.EncodedLengthString(UserLabel);
            bytes += OCP1.EncodedLengthArray<System.UInt16>(NetworkAssignmentIDs, OCP1.EncodedLengthUInt16);
            bytes += OCP1.EncodedLengthArray<System.UInt16>(StreamModeCapabilityIDs, OCP1.EncodedLengthUInt16);
            bytes += 4;
            bytes += 1;
            bytes += OCP1.EncodedLengthMultiMap<System.UInt16, OcaPortID>(ChannelMap, OCP1.EncodedLengthUInt16, OcaPortID.OCP1EncodedLength);
            bytes += 4;
            bytes += CurrentStreamMode.OCP1EncodedLength();
            bytes += 1;
            bytes += 1;
            bytes += OCP1.EncodedLengthBlob(AdaptationData);
            bytes += 2;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaStreamEndpoint v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, IDInternal);
            pos = OCP1.EncodeBlob(buffer, pos, IDExternal);
            pos = EncodersOcaIODirection.OCP1Encode(buffer, pos, Direction);
            pos = OCP1.EncodeString(buffer, pos, UserLabel);
            pos = OCP1.EncodeArray<System.UInt16>(buffer, pos, NetworkAssignmentIDs, OCP1.EncodeUInt16);
            pos = OCP1.EncodeArray<System.UInt16>(buffer, pos, StreamModeCapabilityIDs, OCP1.EncodeUInt16);
            pos = OCP1.EncodeUInt32(buffer, pos, ClockONo);
            pos = OCP1.EncodeBoolean(buffer, pos, ChannelMapDynamic);
            pos = OCP1.EncodeMultiMap<System.UInt16, OcaPortID>(buffer, pos, ChannelMap, OCP1.EncodeUInt16, OcaPortID.OCP1Encoder);
            pos = OCP1.EncodeSingle(buffer, pos, AlignmentLevel);
            pos = CurrentStreamMode.OCP1Encode(buffer, pos);
            pos = EncodersOcaSecurityType.OCP1Encode(buffer, pos, SecurityType);
            pos = EncodersOcaMediaStreamCastMode.OCP1Encode(buffer, pos, StreamCastMode);
            pos = OCP1.EncodeBlob(buffer, pos, AdaptationData);
            pos = OCP1.EncodeUInt16(buffer, pos, RedundantSetID);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaStreamEndpoint v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaStreamEndpoint' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaStreamEndpoint tmp = (OcaMediaStreamEndpoint)o;

            return ContentComparer.AreEqual(IDInternal, tmp.IDInternal) && ContentComparer.AreEqual(IDExternal, tmp.IDExternal) && ContentComparer.AreEqual(Direction, tmp.Direction) && ContentComparer.AreEqual(UserLabel, tmp.UserLabel) && ContentComparer.AreEqual(NetworkAssignmentIDs, tmp.NetworkAssignmentIDs) && ContentComparer.AreEqual(StreamModeCapabilityIDs, tmp.StreamModeCapabilityIDs) && ContentComparer.AreEqual(ClockONo, tmp.ClockONo) && ContentComparer.AreEqual(ChannelMapDynamic, tmp.ChannelMapDynamic) && ContentComparer.AreEqual(ChannelMap, tmp.ChannelMap) && ContentComparer.AreEqual(AlignmentLevel, tmp.AlignmentLevel) && ContentComparer.AreEqual(CurrentStreamMode, tmp.CurrentStreamMode) && ContentComparer.AreEqual(SecurityType, tmp.SecurityType) && ContentComparer.AreEqual(StreamCastMode, tmp.StreamCastMode) && ContentComparer.AreEqual(AdaptationData, tmp.AdaptationData) && ContentComparer.AreEqual(RedundantSetID, tmp.RedundantSetID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaStreamEndpoint.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(IDInternal) ^ ContentComparer.HashCode(IDExternal) ^ ContentComparer.HashCode(Direction) ^ ContentComparer.HashCode(UserLabel) ^ ContentComparer.HashCode(NetworkAssignmentIDs) ^ ContentComparer.HashCode(StreamModeCapabilityIDs) ^ ContentComparer.HashCode(ClockONo) ^ ContentComparer.HashCode(ChannelMapDynamic) ^ ContentComparer.HashCode(ChannelMap) ^ ContentComparer.HashCode(AlignmentLevel) ^ ContentComparer.HashCode(CurrentStreamMode) ^ ContentComparer.HashCode(SecurityType) ^ ContentComparer.HashCode(StreamCastMode) ^ ContentComparer.HashCode(AdaptationData) ^ ContentComparer.HashCode(RedundantSetID);
        }
    }

    /// <summary>
    /// State of a stream endpoint.
    /// </summary>
    public enum OcaMediaStreamEndpointState : byte
    {
        /// <summary>
        /// State of endpoint is unknown.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Endpoint is not ready for media transport.
        /// </summary>
        NotReady = 1,
        /// <summary>
        /// Endpoint is ready for media transport but is not connected to a stream.
        /// </summary>
        Ready = 2,
        /// <summary>
        /// Endpoint has a connection but media stream data is not flowing.
        /// </summary>
        Connected = 3,
        /// <summary>
        /// Endpoint has a connection and media stream data is flowing.
        /// </summary>
        Running = 4,
        /// <summary>
        /// Data transfer has been halted due to errors.
        /// </summary>
        ErrorHalt = 5,
        _Min = 0,
        _Max = 5,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaStreamEndpointState.
    /// </summary>
    public static class EncodersOcaMediaStreamEndpointState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaStreamEndpointState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaStreamEndpointState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaStreamEndpointState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaStreamEndpointState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaStreamEndpointState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaStreamEndpointState._Min && tmp <= (byte)OcaMediaStreamEndpointState._Max)
                v = (OcaMediaStreamEndpointState)tmp;
            else
                v = OcaMediaStreamEndpointState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaStreamEndpointState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaStreamEndpointState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Current status of a media stream endpoint.
    /// </summary>
    public struct OcaMediaStreamEndpointStatus : OCP1.IDataType
    {

        /// <summary>
        /// Endpoint state
        /// </summary>
        public OcaMediaStreamEndpointState State;

        /// <summary>
        /// Indicates what type of error the endpoint has encountered. Irrelevant if
        /// State is not Fault.
        /// </summary>
        public System.UInt16 ErrorCode;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaStreamEndpointStatus(OcaMediaStreamEndpointState State, System.UInt16 ErrorCode)
        {
            this.State = State;
            this.ErrorCode = ErrorCode;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaStreamEndpointStatus' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaStreamEndpointStatus v)
        {
            OcaMediaStreamEndpointState State;
            System.UInt16 ErrorCode;
            pos = EncodersOcaMediaStreamEndpointState.OCP1Decode(buffer, pos, out State);
            pos = OCP1.DecodeUInt16(buffer, pos, out ErrorCode);
            v = new OcaMediaStreamEndpointStatus(State, ErrorCode);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaStreamEndpointStatus' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 3;
        }

        public static uint OCP1EncodedLength(OcaMediaStreamEndpointStatus v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaMediaStreamEndpointState.OCP1Encode(buffer, pos, State);
            pos = OCP1.EncodeUInt16(buffer, pos, ErrorCode);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaStreamEndpointStatus v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaStreamEndpointStatus' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaStreamEndpointStatus tmp = (OcaMediaStreamEndpointStatus)o;

            return ContentComparer.AreEqual(State, tmp.State) && ContentComparer.AreEqual(ErrorCode, tmp.ErrorCode);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaStreamEndpointStatus.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(State) ^ ContentComparer.HashCode(ErrorCode);
        }
    }

    /// <summary>
    /// Command values for
    /// OcaMediaTransportApplication.ApplyEndpointCommand(...)
    /// </summary>
    public enum OcaMediaStreamEndpointCommand : byte
    {
        /// <summary>
        /// No-op. State shall not be changed.
        /// </summary>
        None = 0,
        /// <summary>
        /// Prepare Endpoint for connection. If the command succeeds, the resulting
        /// state shall be Ready.
        /// </summary>
        SetReady = 1,
        /// <summary>
        /// Connect to a stream. If the command succeeds, the resulting state shall
        /// be Connected.
        /// </summary>
        Connect = 2,
        /// <summary>
        /// Connect to a stream. If the command succeeds, the resulting state shall
        /// be Running.
        /// </summary>
        ConnectAndStart = 3,
        /// <summary>
        /// Disconnect from a stream. If the command succeeds, the resulting state
        /// shall be Ready.
        /// </summary>
        Disconnect = 4,
        /// <summary>
        /// Stop media data transfer and disconnect from a running stream. If the
        /// command succeeds, the resulting state shall be Ready.
        /// </summary>
        StopAndDisconnect = 5,
        /// <summary>
        /// Commence media data transfer. If the command succeeds, the resulting
        /// state shall be Running.
        /// </summary>
        Start = 6,
        /// <summary>
        /// Stop media data transfer, but preserve the connection. If the command
        /// succeeds, the resulting state shall be Connected.
        /// </summary>
        Stop = 7,
        _Min = 0,
        _Max = 7,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaStreamEndpointCommand.
    /// </summary>
    public static class EncodersOcaMediaStreamEndpointCommand
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaStreamEndpointCommand.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaStreamEndpointCommand v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaStreamEndpointCommand. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaStreamEndpointCommand._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaStreamEndpointCommand v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaStreamEndpointCommand._Min && tmp <= (byte)OcaMediaStreamEndpointCommand._Max)
                v = (OcaMediaStreamEndpointCommand)tmp;
            else
                v = OcaMediaStreamEndpointCommand._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaStreamEndpointCommand.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaStreamEndpointCommand v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Bitset describing the I/O direction(s) an Endpoint supports.
    /// </summary>
    public class OcaMediaStreamModeCapabilityDirection : OcaBitSet16
    {
        public OcaMediaStreamModeCapabilityDirection() : base()
        {
        }

        public OcaMediaStreamModeCapabilityDirection(ushort data) : base(data)
        {
        }

        /// <summary>
        /// 1 if and only if capability descriptor applies to input endpoints
        /// </summary>
        public bool Input
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// 1 if and only if capability descriptor applies to output endpoints
        /// </summary>
        public bool Output
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }
    }

    /// <summary>
    /// Media stream mode capability descriptor.
    /// </summary>
    public class OcaMediaStreamModeCapability : OCP1.IDataType
    {

        /// <summary>
        /// ID of this capability
        /// </summary>
        public System.UInt16 ID;

        /// <summary>
        /// Arbitrary user-supplied name of this capability
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Supported input/output direction - input, output, or both.
        /// </summary>
        public OcaMediaStreamModeCapabilityDirection Direction;

        /// <summary>
        /// Supported frame formats
        /// </summary>
        public OcaMediaFrameFormat[] FrameFormatList;

        /// <summary>
        /// Supported encoding types
        /// </summary>
        public System.String[] EncodingTypeList;

        /// <summary>
        /// Supported sampling rates
        /// </summary>
        public System.Single[] SamplingRateList;

        /// <summary>
        /// Supported channel count list. If both a list and a range are specified,
        /// the capability includes all channel counts within the union of the two
        /// constraints.
        /// </summary>
        public System.UInt16[] ChannelCountList;

        /// <summary>
        /// Supported channel count range. If both a list and a range are specified,
        /// the capability includes all channel counts within the union of the two
        /// constraints.
        /// </summary>
        public OcaInterval<System.UInt16> ChannelCountRange;

        /// <summary>
        /// Supported packet-time value list. If both a list and a range are
        /// specified, the capability includes all packet times within the union of
        /// the two constraints.
        /// </summary>
        public System.Single[] PacketTimeList;

        /// <summary>
        /// Range of supported packet-time values. If both a list and a range are
        /// specified, the capability includes all packet times within the union of
        /// the two constraints.
        /// </summary>
        public OcaInterval<System.Single> PacketTimeRange;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaStreamModeCapability() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaStreamModeCapability(System.UInt16 ID, System.String Name, OcaMediaStreamModeCapabilityDirection Direction, OcaMediaFrameFormat[] FrameFormatList, System.String[] EncodingTypeList, System.Single[] SamplingRateList, System.UInt16[] ChannelCountList, OcaInterval<System.UInt16> ChannelCountRange, System.Single[] PacketTimeList, OcaInterval<System.Single> PacketTimeRange)
        {
            this.ID = ID;
            this.Name = Name;
            this.Direction = Direction;
            this.FrameFormatList = FrameFormatList;
            this.EncodingTypeList = EncodingTypeList;
            this.SamplingRateList = SamplingRateList;
            this.ChannelCountList = ChannelCountList;
            this.ChannelCountRange = ChannelCountRange;
            this.PacketTimeList = PacketTimeList;
            this.PacketTimeRange = PacketTimeRange;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaStreamModeCapability' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaStreamModeCapability v)
        {
            System.UInt16 ID;
            System.String Name;
            OcaMediaStreamModeCapabilityDirection Direction;
            OcaMediaFrameFormat[] FrameFormatList;
            System.String[] EncodingTypeList;
            System.Single[] SamplingRateList;
            System.UInt16[] ChannelCountList;
            OcaInterval<System.UInt16> ChannelCountRange;
            System.Single[] PacketTimeList;
            OcaInterval<System.Single> PacketTimeRange;
            pos = OCP1.DecodeUInt16(buffer, pos, out ID);
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OCP1.DecodeBitSet16<OcaMediaStreamModeCapabilityDirection>(buffer, pos, out Direction);
            pos = OCP1.DecodeArray<OcaMediaFrameFormat>(buffer, pos, out FrameFormatList, EncodersOcaMediaFrameFormat.OCP1Decode);
            pos = OCP1.DecodeArray<System.String>(buffer, pos, out EncodingTypeList, OCP1.DecodeString);
            pos = OCP1.DecodeArray<System.Single>(buffer, pos, out SamplingRateList, OCP1.DecodeSingle);
            pos = OCP1.DecodeArray<System.UInt16>(buffer, pos, out ChannelCountList, OCP1.DecodeUInt16);
            pos = OCP1.DecodeInterval<System.UInt16>(buffer, pos, out ChannelCountRange, OCP1.DecodeUInt16);
            pos = OCP1.DecodeArray<System.Single>(buffer, pos, out PacketTimeList, OCP1.DecodeSingle);
            pos = OCP1.DecodeInterval<System.Single>(buffer, pos, out PacketTimeRange, OCP1.DecodeSingle);
            v = new OcaMediaStreamModeCapability(ID, Name, Direction, FrameFormatList, EncodingTypeList, SamplingRateList, ChannelCountList, ChannelCountRange, PacketTimeList, PacketTimeRange);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaStreamModeCapability' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += OCP1.EncodedLengthString(Name);
            bytes += 2;
            bytes += OCP1.EncodedLengthArray<OcaMediaFrameFormat>(FrameFormatList, EncodersOcaMediaFrameFormat.OCP1EncodedLength);
            bytes += OCP1.EncodedLengthArray<System.String>(EncodingTypeList, OCP1.EncodedLengthString);
            bytes += OCP1.EncodedLengthArray<System.Single>(SamplingRateList, OCP1.EncodedLengthSingle);
            bytes += OCP1.EncodedLengthArray<System.UInt16>(ChannelCountList, OCP1.EncodedLengthUInt16);
            bytes += OCP1.EncodedLengthInterval<System.UInt16>(ChannelCountRange, OCP1.EncodedLengthUInt16);
            bytes += OCP1.EncodedLengthArray<System.Single>(PacketTimeList, OCP1.EncodedLengthSingle);
            bytes += OCP1.EncodedLengthInterval<System.Single>(PacketTimeRange, OCP1.EncodedLengthSingle);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaStreamModeCapability v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, ID);
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = OCP1.EncodeBitSet16<OcaMediaStreamModeCapabilityDirection>(buffer, pos, Direction);
            pos = OCP1.EncodeArray<OcaMediaFrameFormat>(buffer, pos, FrameFormatList, EncodersOcaMediaFrameFormat.OCP1Encode);
            pos = OCP1.EncodeArray<System.String>(buffer, pos, EncodingTypeList, OCP1.EncodeString);
            pos = OCP1.EncodeArray<System.Single>(buffer, pos, SamplingRateList, OCP1.EncodeSingle);
            pos = OCP1.EncodeArray<System.UInt16>(buffer, pos, ChannelCountList, OCP1.EncodeUInt16);
            pos = OCP1.EncodeInterval<System.UInt16>(buffer, pos, ChannelCountRange, OCP1.EncodeUInt16);
            pos = OCP1.EncodeArray<System.Single>(buffer, pos, PacketTimeList, OCP1.EncodeSingle);
            pos = OCP1.EncodeInterval<System.Single>(buffer, pos, PacketTimeRange, OCP1.EncodeSingle);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaStreamModeCapability v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaStreamModeCapability' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaStreamModeCapability tmp = (OcaMediaStreamModeCapability)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(Direction, tmp.Direction) && ContentComparer.AreEqual(FrameFormatList, tmp.FrameFormatList) && ContentComparer.AreEqual(EncodingTypeList, tmp.EncodingTypeList) && ContentComparer.AreEqual(SamplingRateList, tmp.SamplingRateList) && ContentComparer.AreEqual(ChannelCountList, tmp.ChannelCountList) && ContentComparer.AreEqual(ChannelCountRange, tmp.ChannelCountRange) && ContentComparer.AreEqual(PacketTimeList, tmp.PacketTimeList) && ContentComparer.AreEqual(PacketTimeRange, tmp.PacketTimeRange);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaStreamModeCapability.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(Direction) ^ ContentComparer.HashCode(FrameFormatList) ^ ContentComparer.HashCode(EncodingTypeList) ^ ContentComparer.HashCode(SamplingRateList) ^ ContentComparer.HashCode(ChannelCountList) ^ ContentComparer.HashCode(ChannelCountRange) ^ ContentComparer.HashCode(PacketTimeList) ^ ContentComparer.HashCode(PacketTimeRange);
        }
    }

    /// <summary>
    /// A Media Stream connection belonging to an OcaMediaTransportSession
    /// instance.
    /// </summary>
    public class OcaMediaTransportSessionConnection : OCP1.IDataType
    {

        /// <summary>
        /// Local ID of this connection, unique within OcaMediaTransportSession
        /// instance.
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// Value of the IDInternal property of the OcaMediaStreamEndpoint
        /// descriptor that applies to the local endpoint of the connection.
        /// </summary>
        public System.UInt32 LocalEndpointID;

        /// <summary>
        /// External ID of the remote endpoint of the connection. Typically, this
        /// will be the value of the IDexternal property of the applicable
        /// OcaMediaStreamEndpoint descriptor in the remote device.
        /// </summary>
        public System.Byte[] RemoteEndpointID;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaTransportSessionConnection() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaTransportSessionConnection(System.UInt32 ID, System.UInt32 LocalEndpointID, System.Byte[] RemoteEndpointID)
        {
            this.ID = ID;
            this.LocalEndpointID = LocalEndpointID;
            this.RemoteEndpointID = RemoteEndpointID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaTransportSessionConnection' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaTransportSessionConnection v)
        {
            System.UInt32 ID;
            System.UInt32 LocalEndpointID;
            System.Byte[] RemoteEndpointID;
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            pos = OCP1.DecodeUInt32(buffer, pos, out LocalEndpointID);
            pos = OCP1.DecodeBlob(buffer, pos, out RemoteEndpointID);
            v = new OcaMediaTransportSessionConnection(ID, LocalEndpointID, RemoteEndpointID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaTransportSessionConnection' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += 4;
            bytes += OCP1.EncodedLengthBlob(RemoteEndpointID);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaTransportSessionConnection v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ID);
            pos = OCP1.EncodeUInt32(buffer, pos, LocalEndpointID);
            pos = OCP1.EncodeBlob(buffer, pos, RemoteEndpointID);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaTransportSessionConnection v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaTransportSessionConnection' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaTransportSessionConnection tmp = (OcaMediaTransportSessionConnection)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(LocalEndpointID, tmp.LocalEndpointID) && ContentComparer.AreEqual(RemoteEndpointID, tmp.RemoteEndpointID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaTransportSessionConnection.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(LocalEndpointID) ^ ContentComparer.HashCode(RemoteEndpointID);
        }
    }

    /// <summary>
    /// State of a stream connection belonging to an OcaMediaTransportSession
    /// instance. The state of a stream connection is the union of the states of
    /// its two endpoints.
    /// </summary>
    public struct OcaMediaTransportSessionConnectionState : OCP1.IDataType
    {

        /// <summary>
        /// State of local endpoint of a connection.
        /// </summary>
        public OcaMediaStreamEndpointState LocalEndpointState;

        /// <summary>
        /// State of remote endpoint of a connection.
        /// </summary>
        public OcaMediaStreamEndpointState RemoteEndpointState;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaTransportSessionConnectionState(OcaMediaStreamEndpointState LocalEndpointState, OcaMediaStreamEndpointState RemoteEndpointState)
        {
            this.LocalEndpointState = LocalEndpointState;
            this.RemoteEndpointState = RemoteEndpointState;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaTransportSessionConnectionState' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaTransportSessionConnectionState v)
        {
            OcaMediaStreamEndpointState LocalEndpointState;
            OcaMediaStreamEndpointState RemoteEndpointState;
            pos = EncodersOcaMediaStreamEndpointState.OCP1Decode(buffer, pos, out LocalEndpointState);
            pos = EncodersOcaMediaStreamEndpointState.OCP1Decode(buffer, pos, out RemoteEndpointState);
            v = new OcaMediaTransportSessionConnectionState(LocalEndpointState, RemoteEndpointState);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaTransportSessionConnectionState' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 2;
        }

        public static uint OCP1EncodedLength(OcaMediaTransportSessionConnectionState v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaMediaStreamEndpointState.OCP1Encode(buffer, pos, LocalEndpointState);
            pos = EncodersOcaMediaStreamEndpointState.OCP1Encode(buffer, pos, RemoteEndpointState);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaTransportSessionConnectionState v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaTransportSessionConnectionState' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaTransportSessionConnectionState tmp = (OcaMediaTransportSessionConnectionState)o;

            return ContentComparer.AreEqual(LocalEndpointState, tmp.LocalEndpointState) && ContentComparer.AreEqual(RemoteEndpointState, tmp.RemoteEndpointState);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaTransportSessionConnectionState.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(LocalEndpointState) ^ ContentComparer.HashCode(RemoteEndpointState);
        }
    }

    /// <summary>
    /// Container of all the Media Transport Sessions belonging to a Media
    /// Transport Session control Agent.
    /// </summary>
    public class OcaMediaTransportSession : OCP1.IDataType
    {

        /// <summary>
        /// Internal ID, unique within OcaTransportSessionControlAgent instance.
        /// </summary>
        public System.UInt32 IDInternal;

        /// <summary>
        /// External ID, i.e. the ID that is published to the network. Format is
        /// Adaptation-specific.
        /// </summary>
        public System.Byte[] IDExternal;

        /// <summary>
        /// Arbitrary text label - not programmatically significant.
        /// </summary>
        public System.String UserLabel;

        /// <summary>
        /// TRUE if and only if media streaming is allowed. If set to FALSE, does
        /// not cause disconnection.
        /// </summary>
        public System.Boolean StreamingEnabled;

        /// <summary>
        /// Adaptation-specific data.
        /// </summary>
        public System.Byte[] AdaptationData;

        /// <summary>
        /// This session's stream connections.
        /// </summary>
        public OcaMediaTransportSessionConnection[] Connections;

        /// <summary>
        /// State(s) of session's connection(s). Map key is connection ID.
        /// </summary>
        public Dictionary<System.UInt32, OcaMediaTransportSessionConnectionState> ConnectionStates;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaTransportSession() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaTransportSession(System.UInt32 IDInternal, System.Byte[] IDExternal, System.String UserLabel, System.Boolean StreamingEnabled, System.Byte[] AdaptationData, OcaMediaTransportSessionConnection[] Connections, Dictionary<System.UInt32, OcaMediaTransportSessionConnectionState> ConnectionStates)
        {
            this.IDInternal = IDInternal;
            this.IDExternal = IDExternal;
            this.UserLabel = UserLabel;
            this.StreamingEnabled = StreamingEnabled;
            this.AdaptationData = AdaptationData;
            this.Connections = Connections;
            this.ConnectionStates = ConnectionStates;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaTransportSession' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaTransportSession v)
        {
            System.UInt32 IDInternal;
            System.Byte[] IDExternal;
            System.String UserLabel;
            System.Boolean StreamingEnabled;
            System.Byte[] AdaptationData;
            OcaMediaTransportSessionConnection[] Connections;
            Dictionary<System.UInt32, OcaMediaTransportSessionConnectionState> ConnectionStates;
            pos = OCP1.DecodeUInt32(buffer, pos, out IDInternal);
            pos = OCP1.DecodeBlob(buffer, pos, out IDExternal);
            pos = OCP1.DecodeString(buffer, pos, out UserLabel);
            pos = OCP1.DecodeBoolean(buffer, pos, out StreamingEnabled);
            pos = OCP1.DecodeBlob(buffer, pos, out AdaptationData);
            pos = OCP1.DecodeArray<OcaMediaTransportSessionConnection>(buffer, pos, out Connections, OcaMediaTransportSessionConnection.OCP1Decode);
            pos = OCP1.DecodeMap<System.UInt32, OcaMediaTransportSessionConnectionState>(buffer, pos, out ConnectionStates, OCP1.DecodeUInt32, OcaMediaTransportSessionConnectionState.OCP1Decode);
            v = new OcaMediaTransportSession(IDInternal, IDExternal, UserLabel, StreamingEnabled, AdaptationData, Connections, ConnectionStates);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaTransportSession' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += OCP1.EncodedLengthBlob(IDExternal);
            bytes += OCP1.EncodedLengthString(UserLabel);
            bytes += 1;
            bytes += OCP1.EncodedLengthBlob(AdaptationData);
            bytes += OCP1.EncodedLengthArray<OcaMediaTransportSessionConnection>(Connections, OcaMediaTransportSessionConnection.OCP1EncodedLength);
            bytes += OCP1.EncodedLengthMap<System.UInt32, OcaMediaTransportSessionConnectionState>(ConnectionStates, OCP1.EncodedLengthUInt32, OcaMediaTransportSessionConnectionState.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaTransportSession v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, IDInternal);
            pos = OCP1.EncodeBlob(buffer, pos, IDExternal);
            pos = OCP1.EncodeString(buffer, pos, UserLabel);
            pos = OCP1.EncodeBoolean(buffer, pos, StreamingEnabled);
            pos = OCP1.EncodeBlob(buffer, pos, AdaptationData);
            pos = OCP1.EncodeArray<OcaMediaTransportSessionConnection>(buffer, pos, Connections, OcaMediaTransportSessionConnection.OCP1Encoder);
            pos = OCP1.EncodeMap<System.UInt32, OcaMediaTransportSessionConnectionState>(buffer, pos, ConnectionStates, OCP1.EncodeUInt32, OcaMediaTransportSessionConnectionState.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaTransportSession v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaTransportSession' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaTransportSession tmp = (OcaMediaTransportSession)o;

            return ContentComparer.AreEqual(IDInternal, tmp.IDInternal) && ContentComparer.AreEqual(IDExternal, tmp.IDExternal) && ContentComparer.AreEqual(UserLabel, tmp.UserLabel) && ContentComparer.AreEqual(StreamingEnabled, tmp.StreamingEnabled) && ContentComparer.AreEqual(AdaptationData, tmp.AdaptationData) && ContentComparer.AreEqual(Connections, tmp.Connections) && ContentComparer.AreEqual(ConnectionStates, tmp.ConnectionStates);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaTransportSession.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(IDInternal) ^ ContentComparer.HashCode(IDExternal) ^ ContentComparer.HashCode(UserLabel) ^ ContentComparer.HashCode(StreamingEnabled) ^ ContentComparer.HashCode(AdaptationData) ^ ContentComparer.HashCode(Connections) ^ ContentComparer.HashCode(ConnectionStates);
        }
    }

    /// <summary>
    /// State of a session
    /// </summary>
    public enum OcaMediaTransportSessionState : byte
    {
        /// <summary>
        /// Session has no connection information
        /// </summary>
        Unconfigured = 1,
        /// <summary>
        /// Session has connection information but not all of its connections are
        /// actually connected.
        /// </summary>
        Configured = 2,
        /// <summary>
        /// All Media Stream connections are connected but no data is flowing.
        /// </summary>
        ConnectedNotStreaming = 3,
        /// <summary>
        /// All Media Stream connections are connected and data is flowing.
        /// </summary>
        ConnectedStreaming = 4,
        /// <summary>
        /// An error has occurred. Condition of Media Stream data flow is
        /// application- and circumstance-dependent.
        /// </summary>
        Error = 5,
        _Min = 1,
        _Max = 5,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaTransportSessionState.
    /// </summary>
    public static class EncodersOcaMediaTransportSessionState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaTransportSessionState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaTransportSessionState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaTransportSessionState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaTransportSessionState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaTransportSessionState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaTransportSessionState._Min && tmp <= (byte)OcaMediaTransportSessionState._Max)
                v = (OcaMediaTransportSessionState)tmp;
            else
                v = OcaMediaTransportSessionState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaTransportSessionState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaTransportSessionState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Status of a media transport session. Two parts: a generic part, and an
    /// application-specific part.
    /// </summary>
    public class OcaMediaTransportSessionStatus : OCP1.IDataType
    {

        /// <summary>
        /// Generic state of session
        /// </summary>
        public OcaMediaTransportSessionState State;

        /// <summary>
        /// Adaptation-dependent state data
        /// </summary>
        public System.Byte[] AdaptationData;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaTransportSessionStatus() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaTransportSessionStatus(OcaMediaTransportSessionState State, System.Byte[] AdaptationData)
        {
            this.State = State;
            this.AdaptationData = AdaptationData;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaTransportSessionStatus' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaTransportSessionStatus v)
        {
            OcaMediaTransportSessionState State;
            System.Byte[] AdaptationData;
            pos = EncodersOcaMediaTransportSessionState.OCP1Decode(buffer, pos, out State);
            pos = OCP1.DecodeBlob(buffer, pos, out AdaptationData);
            v = new OcaMediaTransportSessionStatus(State, AdaptationData);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaTransportSessionStatus' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthBlob(AdaptationData);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaTransportSessionStatus v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaMediaTransportSessionState.OCP1Encode(buffer, pos, State);
            pos = OCP1.EncodeBlob(buffer, pos, AdaptationData);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaTransportSessionStatus v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaTransportSessionStatus' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaTransportSessionStatus tmp = (OcaMediaTransportSessionStatus)o;

            return ContentComparer.AreEqual(State, tmp.State) && ContentComparer.AreEqual(AdaptationData, tmp.AdaptationData);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaTransportSessionStatus.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(State) ^ ContentComparer.HashCode(AdaptationData);
        }
    }

    /// <summary>
    /// Format of a log record. Payload format is application-specific; header
    /// data is standard.
    /// </summary>
    public class OcaLogRecord : OCP1.IDataType
    {

        /// <summary>
        /// Application-specific value used for categorizing log records for
        /// selective retrieval.
        /// </summary>
        public System.UInt32 FunctionalCategory;

        /// <summary>
        /// Severity of log record. Recommended values are the same as those for the
        /// Syslog format as specified by [RFC 5424]; see also {Wiki-004}.
        /// </summary>
        public System.Int32 Severity;

        /// <summary>
        /// ONo of object that generated the log record.
        /// </summary>
        public System.UInt32 EmitterONo;

        /// <summary>
        /// Date/time the log record was generated.
        /// </summary>
        public OcaTime Timestamp;

        /// <summary>
        /// Device- or application- specific content of the log record.
        /// </summary>
        public System.Byte[] Payload;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLogRecord() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLogRecord(System.UInt32 FunctionalCategory, System.Int32 Severity, System.UInt32 EmitterONo, OcaTime Timestamp, System.Byte[] Payload)
        {
            this.FunctionalCategory = FunctionalCategory;
            this.Severity = Severity;
            this.EmitterONo = EmitterONo;
            this.Timestamp = Timestamp;
            this.Payload = Payload;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLogRecord' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLogRecord v)
        {
            System.UInt32 FunctionalCategory;
            System.Int32 Severity;
            System.UInt32 EmitterONo;
            OcaTime Timestamp;
            System.Byte[] Payload;
            pos = OCP1.DecodeUInt32(buffer, pos, out FunctionalCategory);
            pos = OCP1.DecodeInt32(buffer, pos, out Severity);
            pos = OCP1.DecodeUInt32(buffer, pos, out EmitterONo);
            pos = OcaTime.OCP1Decode(buffer, pos, out Timestamp);
            pos = OCP1.DecodeBlob(buffer, pos, out Payload);
            v = new OcaLogRecord(FunctionalCategory, Severity, EmitterONo, Timestamp, Payload);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLogRecord' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += 4;
            bytes += 4;
            bytes += 13;
            bytes += OCP1.EncodedLengthBlob(Payload);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLogRecord v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, FunctionalCategory);
            pos = OCP1.EncodeInt32(buffer, pos, Severity);
            pos = OCP1.EncodeUInt32(buffer, pos, EmitterONo);
            pos = Timestamp.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeBlob(buffer, pos, Payload);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLogRecord v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLogRecord' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLogRecord tmp = (OcaLogRecord)o;

            return ContentComparer.AreEqual(FunctionalCategory, tmp.FunctionalCategory) && ContentComparer.AreEqual(Severity, tmp.Severity) && ContentComparer.AreEqual(EmitterONo, tmp.EmitterONo) && ContentComparer.AreEqual(Timestamp, tmp.Timestamp) && ContentComparer.AreEqual(Payload, tmp.Payload);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLogRecord.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(FunctionalCategory) ^ ContentComparer.HashCode(Severity) ^ ContentComparer.HashCode(EmitterONo) ^ ContentComparer.HashCode(Timestamp) ^ ContentComparer.HashCode(Payload);
        }
    }

    /// <summary>
    /// Filter for log entry retrieval.
    /// </summary>
    public class OcaLogFilter : OCP1.IDataType
    {

        /// <summary>
        /// Application-specific value used for categorizing log records
        /// </summary>
        public System.UInt32 FunctionalCategory;

        /// <summary>
        /// Range of severity levels to retrieve
        /// </summary>
        public OcaInterval<System.Int32> SeverityRange;

        /// <summary>
        /// ONo of object that generated the log record, or zero to accept log
        /// entries from all objects.
        /// </summary>
        public System.UInt32 EmitterONo;

        /// <summary>
        /// Range of timestamps to be accepted.
        /// </summary>
        public OcaInterval<OcaTime> TimestampRange;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLogFilter() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLogFilter(System.UInt32 FunctionalCategory, OcaInterval<System.Int32> SeverityRange, System.UInt32 EmitterONo, OcaInterval<OcaTime> TimestampRange)
        {
            this.FunctionalCategory = FunctionalCategory;
            this.SeverityRange = SeverityRange;
            this.EmitterONo = EmitterONo;
            this.TimestampRange = TimestampRange;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLogFilter' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLogFilter v)
        {
            System.UInt32 FunctionalCategory;
            OcaInterval<System.Int32> SeverityRange;
            System.UInt32 EmitterONo;
            OcaInterval<OcaTime> TimestampRange;
            pos = OCP1.DecodeUInt32(buffer, pos, out FunctionalCategory);
            pos = OCP1.DecodeInterval<System.Int32>(buffer, pos, out SeverityRange, OCP1.DecodeInt32);
            pos = OCP1.DecodeUInt32(buffer, pos, out EmitterONo);
            pos = OCP1.DecodeInterval<OcaTime>(buffer, pos, out TimestampRange, OcaTime.OCP1Decode);
            v = new OcaLogFilter(FunctionalCategory, SeverityRange, EmitterONo, TimestampRange);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLogFilter' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += OCP1.EncodedLengthInterval<System.Int32>(SeverityRange, OCP1.EncodedLengthInt32);
            bytes += 4;
            bytes += OCP1.EncodedLengthInterval<OcaTime>(TimestampRange, OcaTime.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLogFilter v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, FunctionalCategory);
            pos = OCP1.EncodeInterval<System.Int32>(buffer, pos, SeverityRange, OCP1.EncodeInt32);
            pos = OCP1.EncodeUInt32(buffer, pos, EmitterONo);
            pos = OCP1.EncodeInterval<OcaTime>(buffer, pos, TimestampRange, OcaTime.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLogFilter v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLogFilter' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLogFilter tmp = (OcaLogFilter)o;

            return ContentComparer.AreEqual(FunctionalCategory, tmp.FunctionalCategory) && ContentComparer.AreEqual(SeverityRange, tmp.SeverityRange) && ContentComparer.AreEqual(EmitterONo, tmp.EmitterONo) && ContentComparer.AreEqual(TimestampRange, tmp.TimestampRange);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLogFilter.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(FunctionalCategory) ^ ContentComparer.HashCode(SeverityRange) ^ ContentComparer.HashCode(EmitterONo) ^ ContentComparer.HashCode(TimestampRange);
        }
    }

    /// <summary>
    /// Options for media playback
    /// </summary>
    public enum OcaMediaPlayOption : byte
    {
        /// <summary>
        /// Play until end of specified interval is reached or operation is halted
        /// by a controller action.
        /// </summary>
        Normal = 0,
        /// <summary>
        /// Play until end of specified interval is reached or operation is halted
        /// by a controller action. If end of interval is reached, close session.
        /// </summary>
        Autoclose = 1,
        /// <summary>
        /// Repeat playback of specified interval until operation is halted by a
        /// controller action.
        /// </summary>
        RepeatInterval = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaPlayOption.
    /// </summary>
    public static class EncodersOcaMediaPlayOption
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaPlayOption.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaPlayOption v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaPlayOption. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaPlayOption._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaPlayOption v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaPlayOption._Min && tmp <= (byte)OcaMediaPlayOption._Max)
                v = (OcaMediaPlayOption)tmp;
            else
                v = OcaMediaPlayOption._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaPlayOption.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaPlayOption v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// State of OcaMediaRecorderPlayer object
    /// </summary>
    public enum OcaMediaRecorderPlayerState : byte
    {
        /// <summary>
        /// No media volume is open. Recorder/player is doing nothing.
        /// </summary>
        Idle = 0,
        /// <summary>
        /// Media volume is open but recorder/player is neither seeking, recording,
        /// nor playing.
        /// </summary>
        Stopped = 1,
        /// <summary>
        /// Recorder/player is locating a designated position in a media file.
        /// </summary>
        Seeking = 2,
        /// <summary>
        /// Recorder/player is recording.
        /// </summary>
        Recording = 3,
        /// <summary>
        /// Recorder/player is playing.
        /// </summary>
        Playing = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaRecorderPlayerState.
    /// </summary>
    public static class EncodersOcaMediaRecorderPlayerState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaRecorderPlayerState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaRecorderPlayerState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaRecorderPlayerState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaRecorderPlayerState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaRecorderPlayerState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaRecorderPlayerState._Min && tmp <= (byte)OcaMediaRecorderPlayerState._Max)
                v = (OcaMediaRecorderPlayerState)tmp;
            else
                v = OcaMediaRecorderPlayerState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaRecorderPlayerState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaRecorderPlayerState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Media volume access mode: record or play.
    /// </summary>
    public enum OcaMediaAccessMode : byte
    {
        /// <summary>
        /// No media volume is open.
        /// </summary>
        None = 0,
        /// <summary>
        /// Media volume will be played.
        /// </summary>
        Play = 1,
        /// <summary>
        /// Media volume will be recorded.
        /// </summary>
        Record = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaAccessMode.
    /// </summary>
    public static class EncodersOcaMediaAccessMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaAccessMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaAccessMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaAccessMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaAccessMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaAccessMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaAccessMode._Min && tmp <= (byte)OcaMediaAccessMode._Max)
                v = (OcaMediaAccessMode)tmp;
            else
                v = OcaMediaAccessMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaAccessMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaAccessMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Media track function. Controls handling of a track during
    /// OcaMediaRecorderPlayer operations.
    /// </summary>
    public class OcaMediaTrackFunction : OcaBitSet16
    {
        public OcaMediaTrackFunction() : base()
        {
        }

        public OcaMediaTrackFunction(ushort data) : base(data)
        {
        }

        /// <summary>
        /// 1 if and only if the track shall play when OcaMediaRecorderPlayer is in
        /// Play mode
        /// </summary>
        public bool PlayInPlayMode
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// 1 if and only if the track shall play when OcaMediaRecorderPlayer is in
        /// Record mode
        /// </summary>
        public bool PlayInRecordMode
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// 1 if and only if the track shall record when OcaMediaRecorderPlayer is
        /// in Record mode
        /// </summary>
        public bool RecordInRecordMode
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }
    }

    /// <summary>
    /// Type of media position specified: samples or nanoseconds
    /// </summary>
    public enum OcaMediaVolumePositionType : ushort
    {
        /// <summary>
        /// Position is specified as number of samples after start of this media
        /// volume.
        /// </summary>
        Samples = 0,
        /// <summary>
        /// Position is specified as time in floating-point seconds after start of
        /// this media volume.
        /// </summary>
        Seconds = 1,
        _Min = 0,
        _Max = 1,
        _Invalid = 65535,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaVolumePositionType.
    /// </summary>
    public static class EncodersOcaMediaVolumePositionType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaVolumePositionType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaVolumePositionType v)
        {
            return 2;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaVolumePositionType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaVolumePositionType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaVolumePositionType v)
        {
            ushort tmp;
            pos = OCP1.DecodeUInt16(buffer, pos, out tmp);
            if (tmp >= (ushort)OcaMediaVolumePositionType._Min && tmp <= (ushort)OcaMediaVolumePositionType._Max)
                v = (OcaMediaVolumePositionType)tmp;
            else
                v = OcaMediaVolumePositionType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaVolumePositionType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaVolumePositionType v)
        {
            return OCP1.EncodeUInt16(buffer, pos, (ushort)v);
        }
    }

    /// <summary>
    /// Position within a media volume - samples or seconds.
    /// </summary>
    public struct OcaMediaVolumePosition : OCP1.IDataType
    {

        /// <summary>
        /// What kind of position specification - samples or seconds.
        /// </summary>
        public OcaMediaVolumePositionType PositionType;

        /// <summary>
        /// Position - sample count or time in floating-point seconds after start of
        /// Media Volume.
        /// </summary>
        public System.UInt64 Position;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaVolumePosition(OcaMediaVolumePositionType PositionType, System.UInt64 Position)
        {
            this.PositionType = PositionType;
            this.Position = Position;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaVolumePosition' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaVolumePosition v)
        {
            OcaMediaVolumePositionType PositionType;
            System.UInt64 Position;
            pos = EncodersOcaMediaVolumePositionType.OCP1Decode(buffer, pos, out PositionType);
            pos = OCP1.DecodeUInt64(buffer, pos, out Position);
            v = new OcaMediaVolumePosition(PositionType, Position);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaVolumePosition' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 10;
        }

        public static uint OCP1EncodedLength(OcaMediaVolumePosition v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaMediaVolumePositionType.OCP1Encode(buffer, pos, PositionType);
            pos = OCP1.EncodeUInt64(buffer, pos, Position);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaVolumePosition v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaVolumePosition' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaVolumePosition tmp = (OcaMediaVolumePosition)o;

            return ContentComparer.AreEqual(PositionType, tmp.PositionType) && ContentComparer.AreEqual(Position, tmp.Position);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaVolumePosition.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(PositionType) ^ ContentComparer.HashCode(Position);
        }
    }

    /// <summary>
    /// A member of a CommandSet. See the datatype OcaCommandSet.
    /// </summary>
    public class OcaCommand : OCP1.IDataType
    {

        /// <summary>
        /// Method identification (ONo &amp; ID) of method the command invokes. nb
        /// Datatype corrected to OcaMethod in AES70-2024.
        /// </summary>
        public OcaMethod Method;

        /// <summary>
        /// Command parameters, if any. Format is method-specific. nb Datatype
        /// changed from OcaList&lt;OcaBlob&gt; to OcaList&lt;OcaLongBlob&gt; in
        /// AES70-2024.
        /// </summary>
        public System.Byte[][] Parameters;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaCommand() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaCommand(OcaMethod Method, System.Byte[][] Parameters)
        {
            this.Method = Method;
            this.Parameters = Parameters;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaCommand' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaCommand v)
        {
            OcaMethod Method;
            System.Byte[][] Parameters;
            pos = OcaMethod.OCP1Decode(buffer, pos, out Method);
            pos = OCP1.DecodeArray<System.Byte[]>(buffer, pos, out Parameters, OCP1.DecodeLongBlob);
            v = new OcaCommand(Method, Parameters);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaCommand' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 8;
            bytes += OCP1.EncodedLengthArray<System.Byte[]>(Parameters, OCP1.EncodedLengthLongBlob);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaCommand v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = Method.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeArray<System.Byte[]>(buffer, pos, Parameters, OCP1.EncodeLongBlob);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaCommand v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaCommand' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaCommand tmp = (OcaCommand)o;

            return ContentComparer.AreEqual(Method, tmp.Method) && ContentComparer.AreEqual(Parameters, tmp.Parameters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaCommand.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Method) ^ ContentComparer.HashCode(Parameters);
        }
    }

    /// <summary>
    /// Structure that describes a Manager instance.
    /// </summary>
    public class OcaManagerDescriptor : OCP1.IDataType
    {

        /// <summary>
        /// Object number of this Manager instance.
        /// </summary>
        public System.UInt32 ObjectNumber;

        /// <summary>
        /// Name of this Manager instance.
        /// </summary>
        public System.String Name;

        /// <summary>
        /// ClassID of the class from which the Manager instance was constructed.
        /// </summary>
        public System.UInt16[] ClassID;

        /// <summary>
        /// Version number of the class from which this Manager instance was
        /// constructed.
        /// </summary>
        public System.UInt16 ClassVersion;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaManagerDescriptor() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaManagerDescriptor(System.UInt32 ObjectNumber, System.String Name, System.UInt16[] ClassID, System.UInt16 ClassVersion)
        {
            this.ObjectNumber = ObjectNumber;
            this.Name = Name;
            this.ClassID = ClassID;
            this.ClassVersion = ClassVersion;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaManagerDescriptor' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaManagerDescriptor v)
        {
            System.UInt32 ObjectNumber;
            System.String Name;
            System.UInt16[] ClassID;
            System.UInt16 ClassVersion;
            pos = OCP1.DecodeUInt32(buffer, pos, out ObjectNumber);
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OCP1.DecodeArray<System.UInt16>(buffer, pos, out ClassID, OCP1.DecodeUInt16);
            pos = OCP1.DecodeUInt16(buffer, pos, out ClassVersion);
            v = new OcaManagerDescriptor(ObjectNumber, Name, ClassID, ClassVersion);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaManagerDescriptor' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += OCP1.EncodedLengthString(Name);
            bytes += OCP1.EncodedLengthArray<System.UInt16>(ClassID, OCP1.EncodedLengthUInt16);
            bytes += 2;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaManagerDescriptor v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ObjectNumber);
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = OCP1.EncodeArray<System.UInt16>(buffer, pos, ClassID, OCP1.EncodeUInt16);
            pos = OCP1.EncodeUInt16(buffer, pos, ClassVersion);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaManagerDescriptor v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaManagerDescriptor' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaManagerDescriptor tmp = (OcaManagerDescriptor)o;

            return ContentComparer.AreEqual(ObjectNumber, tmp.ObjectNumber) && ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(ClassID, tmp.ClassID) && ContentComparer.AreEqual(ClassVersion, tmp.ClassVersion);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaManagerDescriptor.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ObjectNumber) ^ ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(ClassID) ^ ContentComparer.HashCode(ClassVersion);
        }
    }

    /// <summary>
    /// Structure that describes a manufacturer.
    /// </summary>
    public class OcaManufacturer : OCP1.IDataType
    {

        /// <summary>
        /// Manufacturer's name
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Manufacturer's IEEE OUI or CID, if any. Zero value means OUI or CID is
        /// not specified.
        /// </summary>
        public byte[/* 3 */] OrganizationID;

        /// <summary>
        /// URL of the manufacturer's website. If none, an empty string shall be
        /// provided.
        /// </summary>
        public System.String Website;

        /// <summary>
        /// Contact information for business issues. If none, an empty string shall
        /// be provided.
        /// </summary>
        public System.String BusinessContact;

        /// <summary>
        /// Contact information for technical issues. If none, an empty string shall
        /// be provided.
        /// </summary>
        public System.String TechnicalContact;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaManufacturer() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaManufacturer(System.String Name, byte[/* 3 */] OrganizationID, System.String Website, System.String BusinessContact, System.String TechnicalContact)
        {
            this.Name = Name;
            this.OrganizationID = OrganizationID;
            this.Website = Website;
            this.BusinessContact = BusinessContact;
            this.TechnicalContact = TechnicalContact;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaManufacturer' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaManufacturer v)
        {
            System.String Name;
            byte[/* 3 */] OrganizationID;
            System.String Website;
            System.String BusinessContact;
            System.String TechnicalContact;
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out OrganizationID, 3);
            pos = OCP1.DecodeString(buffer, pos, out Website);
            pos = OCP1.DecodeString(buffer, pos, out BusinessContact);
            pos = OCP1.DecodeString(buffer, pos, out TechnicalContact);
            v = new OcaManufacturer(Name, OrganizationID, Website, BusinessContact, TechnicalContact);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaManufacturer' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(Name);
            bytes += OCP1.EncodedLengthBlobFixedLen(OrganizationID, 3);
            bytes += OCP1.EncodedLengthString(Website);
            bytes += OCP1.EncodedLengthString(BusinessContact);
            bytes += OCP1.EncodedLengthString(TechnicalContact);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaManufacturer v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, OrganizationID, 3);
            pos = OCP1.EncodeString(buffer, pos, Website);
            pos = OCP1.EncodeString(buffer, pos, BusinessContact);
            pos = OCP1.EncodeString(buffer, pos, TechnicalContact);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaManufacturer v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaManufacturer' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaManufacturer tmp = (OcaManufacturer)o;

            return ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(OrganizationID, tmp.OrganizationID) && ContentComparer.AreEqual(Website, tmp.Website) && ContentComparer.AreEqual(BusinessContact, tmp.BusinessContact) && ContentComparer.AreEqual(TechnicalContact, tmp.TechnicalContact);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaManufacturer.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(OrganizationID) ^ ContentComparer.HashCode(Website) ^ ContentComparer.HashCode(BusinessContact) ^ ContentComparer.HashCode(TechnicalContact);
        }
    }

    /// <summary>
    /// Structure that describes a Product.
    /// </summary>
    public class OcaProduct : OCP1.IDataType
    {

        /// <summary>
        /// Product name
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Manufacturer's unique model identifier.
        /// </summary>
        public System.String ModelID;

        /// <summary>
        /// Manufacturer's product revision level code
        /// </summary>
        public System.String RevisionLevel;

        /// <summary>
        /// Brand name under which product is sold
        /// </summary>
        public System.String BrandName;

        /// <summary>
        /// Unique UUID of product. Not manufacturer-specific.
        /// </summary>
        public System.String UUID;

        /// <summary>
        /// Text description of product
        /// </summary>
        public System.String Description;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProduct() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProduct(System.String Name, System.String ModelID, System.String RevisionLevel, System.String BrandName, System.String UUID, System.String Description)
        {
            this.Name = Name;
            this.ModelID = ModelID;
            this.RevisionLevel = RevisionLevel;
            this.BrandName = BrandName;
            this.UUID = UUID;
            this.Description = Description;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProduct' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProduct v)
        {
            System.String Name;
            System.String ModelID;
            System.String RevisionLevel;
            System.String BrandName;
            System.String UUID;
            System.String Description;
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OCP1.DecodeString(buffer, pos, out ModelID);
            pos = OCP1.DecodeString(buffer, pos, out RevisionLevel);
            pos = OCP1.DecodeString(buffer, pos, out BrandName);
            pos = OCP1.DecodeString(buffer, pos, out UUID);
            pos = OCP1.DecodeString(buffer, pos, out Description);
            v = new OcaProduct(Name, ModelID, RevisionLevel, BrandName, UUID, Description);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProduct' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(Name);
            bytes += OCP1.EncodedLengthString(ModelID);
            bytes += OCP1.EncodedLengthString(RevisionLevel);
            bytes += OCP1.EncodedLengthString(BrandName);
            bytes += OCP1.EncodedLengthString(UUID);
            bytes += OCP1.EncodedLengthString(Description);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaProduct v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = OCP1.EncodeString(buffer, pos, ModelID);
            pos = OCP1.EncodeString(buffer, pos, RevisionLevel);
            pos = OCP1.EncodeString(buffer, pos, BrandName);
            pos = OCP1.EncodeString(buffer, pos, UUID);
            pos = OCP1.EncodeString(buffer, pos, Description);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProduct v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProduct' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProduct tmp = (OcaProduct)o;

            return ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(ModelID, tmp.ModelID) && ContentComparer.AreEqual(RevisionLevel, tmp.RevisionLevel) && ContentComparer.AreEqual(BrandName, tmp.BrandName) && ContentComparer.AreEqual(UUID, tmp.UUID) && ContentComparer.AreEqual(Description, tmp.Description);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProduct.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(ModelID) ^ ContentComparer.HashCode(RevisionLevel) ^ ContentComparer.HashCode(BrandName) ^ ContentComparer.HashCode(UUID) ^ ContentComparer.HashCode(Description);
        }
    }

    /// <summary>
    /// Datatype that defines the fixed object numbers assigned to the various
    /// OcaManager objects.
    /// </summary>
    public static class OcaManagerDefaultObjectNumbers
    {
        /// <summary>
        /// Required
        /// </summary>
        public const uint DeviceManager = 1;
        /// <summary>
        /// Optional
        /// </summary>
        public const uint SecurityManager = 2;
        /// <summary>
        /// Optional
        /// </summary>
        public const uint FirmwareManager = 3;
        /// <summary>
        /// Required
        /// </summary>
        public const uint SubscriptionManager = 4;
        /// <summary>
        /// Optional
        /// </summary>
        public const uint PowerManager = 5;
        /// <summary>
        /// Required if Device has OcaNetworkInterface and/or OcaNetworkApplication
        /// objects, or subclasses of them
        /// </summary>
        public const uint NetworkManager = 6;
        /// <summary>
        /// Required if device supports AES70-controlled media transport
        /// </summary>
        public const uint MediaClockManager = 7;
        /// <summary>
        /// Deprecated in OCA 1.5
        /// </summary>
        public const uint LibraryManager = 8;
        /// <summary>
        /// Optional
        /// </summary>
        public const uint AudioProcessingManager = 9;
        /// <summary>
        /// Required if device knows what time it is
        /// </summary>
        public const uint DeviceTimeManager = 10;
        /// <summary>
        /// Deprecated in OCA 1.5
        /// </summary>
        public const uint TaskManager = 11;
        /// <summary>
        /// Deprecated in OCA 1.5
        /// </summary>
        public const uint CodingManager = 12;
        /// <summary>
        /// Optional
        /// </summary>
        public const uint DiagnosticManager = 13;
        /// <summary>
        /// Optional
        /// </summary>
        public const uint LockManager = 14;
    }

    /// <summary>
    /// Bitset defining bit flags that indicate the device states AES70 devices
    /// can be in. The state is returned by the device's Device Manager on
    /// request. Any combination of the flags may be returned, unless specified
    /// otherwise for the specific flag. The value 0x0000 indicates the device
    /// is fully operational.
    /// </summary>
    public class OcaDeviceState : OcaBitSet16
    {
        public OcaDeviceState() : base()
        {
        }

        public OcaDeviceState(ushort data) : base(data)
        {
        }

        /// <summary>
        /// The device is operational. This state 'logically follows' from the fact
        /// that the 'Initializing' and 'Updating' flags are not set (since this is
        /// not a bit flag itself).
        /// </summary>
        public bool Operational
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// The device is disabled.
        /// </summary>
        public bool Disabled
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// The device is in an error state.
        /// </summary>
        public bool Error
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }

        /// <summary>
        /// The device is initializing. This bit flag cannot be combined with the
        /// 'Updating' flag.
        /// </summary>
        public bool Initializing
        {
            get
            {
                return this[3];
            }
            set
            {
                this[3] = value;
            }
        }

        /// <summary>
        /// The device is upgrading firmware. This flag cannot be combined with the
        /// 'Initializing' flag.
        /// </summary>
        public bool Updating
        {
            get
            {
                return this[4];
            }
            set
            {
                this[4] = value;
            }
        }
    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>
    public class OcaModelGUID : OCP1.IDataType
    {

        /// <summary>
        /// 8 reserved bits.
        /// </summary>
        public byte[/* 1 */] Reserved;

        /// <summary>
        /// IEEE Manufacturer code. Unique worldwide.
        /// </summary>
        public byte[/* 3 */] MfrCode;

        /// <summary>
        /// Model code. Unique within the given manufacturer's products. May be set
        /// freely by the manufacturer.
        /// </summary>
        public byte[/* 4 */] ModelCode;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaModelGUID() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaModelGUID(byte[/* 1 */] Reserved, byte[/* 3 */] MfrCode, byte[/* 4 */] ModelCode)
        {
            this.Reserved = Reserved;
            this.MfrCode = MfrCode;
            this.ModelCode = ModelCode;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaModelGUID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaModelGUID v)
        {
            byte[/* 1 */] Reserved;
            byte[/* 3 */] MfrCode;
            byte[/* 4 */] ModelCode;
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out Reserved, 1);
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out MfrCode, 3);
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out ModelCode, 4);
            v = new OcaModelGUID(Reserved, MfrCode, ModelCode);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaModelGUID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlobFixedLen(Reserved, 1);
            bytes += OCP1.EncodedLengthBlobFixedLen(MfrCode, 3);
            bytes += OCP1.EncodedLengthBlobFixedLen(ModelCode, 4);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaModelGUID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, Reserved, 1);
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, MfrCode, 3);
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, ModelCode, 4);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaModelGUID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaModelGUID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaModelGUID tmp = (OcaModelGUID)o;

            return ContentComparer.AreEqual(Reserved, tmp.Reserved) && ContentComparer.AreEqual(MfrCode, tmp.MfrCode) && ContentComparer.AreEqual(ModelCode, tmp.ModelCode);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaModelGUID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Reserved) ^ ContentComparer.HashCode(MfrCode) ^ ContentComparer.HashCode(ModelCode);
        }
    }

    /// <summary>
    /// Friendly description of this particular product model.
    /// </summary>
    public class OcaModelDescription : OCP1.IDataType
    {

        /// <summary>
        /// Name of manufacturer.
        /// </summary>
        public System.String Manufacturer;

        /// <summary>
        /// Name of this model (whatever the manufacturer wants to call it).
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Text name for the version of this model, e.g. "1.2.1a".
        /// </summary>
        public System.String Version;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaModelDescription() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaModelDescription(System.String Manufacturer, System.String Name, System.String Version)
        {
            this.Manufacturer = Manufacturer;
            this.Name = Name;
            this.Version = Version;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaModelDescription' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaModelDescription v)
        {
            System.String Manufacturer;
            System.String Name;
            System.String Version;
            pos = OCP1.DecodeString(buffer, pos, out Manufacturer);
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OCP1.DecodeString(buffer, pos, out Version);
            v = new OcaModelDescription(Manufacturer, Name, Version);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaModelDescription' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(Manufacturer);
            bytes += OCP1.EncodedLengthString(Name);
            bytes += OCP1.EncodedLengthString(Version);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaModelDescription v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, Manufacturer);
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = OCP1.EncodeString(buffer, pos, Version);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaModelDescription v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaModelDescription' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaModelDescription tmp = (OcaModelDescription)o;

            return ContentComparer.AreEqual(Manufacturer, tmp.Manufacturer) && ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(Version, tmp.Version);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaModelDescription.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Manufacturer) ^ ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(Version);
        }
    }

    /// <summary>
    /// Enumeration of reasons for device reset.
    /// </summary>
    public enum OcaResetCause : byte
    {
        /// <summary>
        /// Reset due to powering up.
        /// </summary>
        PowerOn = 0,
        /// <summary>
        /// Reset due to internal error.
        /// </summary>
        InternalError = 1,
        /// <summary>
        /// Reset following upgrade of firmware.
        /// </summary>
        Upgrade = 2,
        /// <summary>
        /// Reset due to an external request (i.e. Reset method of DeviceManager or
        /// hardware reset pin).
        /// </summary>
        ExternalRequest = 3,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Unknown = 255,
        _Min = 0,
        _Max = 255,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaResetCause.
    /// </summary>
    public static class EncodersOcaResetCause
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaResetCause.
        /// </summary>
        public static uint OCP1EncodedLength(OcaResetCause v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaResetCause. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaResetCause._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaResetCause v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaResetCause._Min && tmp <= (byte)OcaResetCause._Max)
                v = (OcaResetCause)tmp;
            else
                v = OcaResetCause._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaResetCause.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaResetCause v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration defining the power states that OCA devices can be in. The
    /// state is returned by the device's Power Manager on request.
    /// </summary>
    public enum OcaPowerState : byte
    {
        /// <summary>
        /// Unspecified state.
        /// </summary>
        None = 0,
        /// <summary>
        /// Power is on.
        /// </summary>
        Working = 1,
        /// <summary>
        /// The device is in standby mode, but may be awoken by a call to the
        /// appropriate state-changing method of this class.
        /// </summary>
        Standby = 2,
        /// <summary>
        /// The device is off, but may (depending on implementation) be awoken by a
        /// transport-dependent wakeup mechanism.
        /// </summary>
        Off = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPowerState.
    /// </summary>
    public static class EncodersOcaPowerState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPowerState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPowerState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPowerState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPowerState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPowerState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPowerState._Min && tmp <= (byte)OcaPowerState._Max)
                v = (OcaPowerState)tmp;
            else
                v = OcaPowerState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPowerState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPowerState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Representation of an OCA event, i.e. the unique combination of emitter
    /// ONo and the EventID.
    /// </summary>
    public struct OcaEvent : OCP1.IDataType
    {

        /// <summary>
        /// Object number of the emitter.
        /// </summary>
        public System.UInt32 EmitterONo;

        /// <summary>
        /// Event ID of the subscribed event.
        /// </summary>
        public OcaEventID EventID;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaEvent(System.UInt32 EmitterONo, OcaEventID EventID)
        {
            this.EmitterONo = EmitterONo;
            this.EventID = EventID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaEvent' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaEvent v)
        {
            System.UInt32 EmitterONo;
            OcaEventID EventID;
            pos = OCP1.DecodeUInt32(buffer, pos, out EmitterONo);
            pos = OcaEventID.OCP1Decode(buffer, pos, out EventID);
            v = new OcaEvent(EmitterONo, EventID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaEvent' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 8;
        }

        public static uint OCP1EncodedLength(OcaEvent v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, EmitterONo);
            pos = EventID.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaEvent v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaEvent' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaEvent tmp = (OcaEvent)o;

            return ContentComparer.AreEqual(EmitterONo, tmp.EmitterONo) && ContentComparer.AreEqual(EventID, tmp.EventID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaEvent.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(EmitterONo) ^ ContentComparer.HashCode(EventID);
        }
    }

    /// <summary>
    /// Representation of an OCA method, i.e. the unique combination of an ONo
    /// and a MethodID. To denote the absence of a method, all field values
    /// shall be zero. Such a value is called the Null Method Identifier.
    /// </summary>
    public struct OcaMethod : OCP1.IDataType
    {

        /// <summary>
        /// The object number. For Null Method Identifier, value shall be zero.
        /// </summary>
        public System.UInt32 ONo;

        /// <summary>
        /// The method ID. For Null Method Identifier, value of all subfields shall
        /// be zero.
        /// </summary>
        public OcaMethodID MethodID;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMethod(System.UInt32 ONo, OcaMethodID MethodID)
        {
            this.ONo = ONo;
            this.MethodID = MethodID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMethod' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMethod v)
        {
            System.UInt32 ONo;
            OcaMethodID MethodID;
            pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
            pos = OcaMethodID.OCP1Decode(buffer, pos, out MethodID);
            v = new OcaMethod(ONo, MethodID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMethod' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 8;
        }

        public static uint OCP1EncodedLength(OcaMethod v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ONo);
            pos = MethodID.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMethod v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMethod' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMethod tmp = (OcaMethod)o;

            return ContentComparer.AreEqual(ONo, tmp.ONo) && ContentComparer.AreEqual(MethodID, tmp.MethodID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMethod.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ONo) ^ ContentComparer.HashCode(MethodID);
        }
    }

    /// <summary>
    /// Member of the OcaGroupExceptionEventData list.
    /// </summary>
    public struct OcaGroupException : OCP1.IDataType
    {

        /// <summary>
        /// ONo of Group Member raising the exception
        /// </summary>
        public System.UInt32 ONo;

        /// <summary>
        /// Method ID of the called method that returned a not-OK status, thereby
        /// causing the exception.
        /// </summary>
        public OcaMethodID MethodID;

        /// <summary>
        /// Status code returned by the called method.
        /// </summary>
        public OcaStatus Status;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaGroupException(System.UInt32 ONo, OcaMethodID MethodID, OcaStatus Status)
        {
            this.ONo = ONo;
            this.MethodID = MethodID;
            this.Status = Status;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaGroupException' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaGroupException v)
        {
            System.UInt32 ONo;
            OcaMethodID MethodID;
            OcaStatus Status;
            pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
            pos = OcaMethodID.OCP1Decode(buffer, pos, out MethodID);
            pos = EncodersOcaStatus.OCP1Decode(buffer, pos, out Status);
            v = new OcaGroupException(ONo, MethodID, Status);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaGroupException' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 9;
        }

        public static uint OCP1EncodedLength(OcaGroupException v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ONo);
            pos = MethodID.OCP1Encode(buffer, pos);
            pos = EncodersOcaStatus.OCP1Encode(buffer, pos, Status);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaGroupException v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaGroupException' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaGroupException tmp = (OcaGroupException)o;

            return ContentComparer.AreEqual(ONo, tmp.ONo) && ContentComparer.AreEqual(MethodID, tmp.MethodID) && ContentComparer.AreEqual(Status, tmp.Status);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGroupException.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ONo) ^ ContentComparer.HashCode(MethodID) ^ ContentComparer.HashCode(Status);
        }
    }

    /// <summary>
    /// Enum describing property change type.
    /// </summary>
    public enum OcaPropertyChangeType : byte
    {
        /// <summary>
        /// Current value has changed.
        /// </summary>
        CurrentChanged = 1,
        /// <summary>
        /// Minimum value has changed. Note that datatypes of min and max may not be
        /// the same as the datatype of the current value.
        /// </summary>
        MinChanged = 2,
        /// <summary>
        /// Maximum value has changed. Note that datatypes of min and max may not be
        /// the same as the datatype of the current value.
        /// </summary>
        MaxChanged = 3,
        /// <summary>
        /// One or more items of a list, map, or multimap property have been added.
        /// PropertyValue field of event data contains the entire property value.
        /// </summary>
        ItemAdded = 4,
        /// <summary>
        /// One or more items of a list, map, or multimap property have been
        /// changed. PropertyValue field of event data contains the entire property
        /// value.
        /// </summary>
        ItemChanged = 5,
        /// <summary>
        /// One or more items of a list, map, or multimap property have been
        /// deleted. PropertyValue field of event data contains the entire property
        /// value.
        /// </summary>
        ItemDeleted = 6,
        _Min = 1,
        _Max = 6,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPropertyChangeType.
    /// </summary>
    public static class EncodersOcaPropertyChangeType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPropertyChangeType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPropertyChangeType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPropertyChangeType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPropertyChangeType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPropertyChangeType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPropertyChangeType._Min && tmp <= (byte)OcaPropertyChangeType._Max)
                v = (OcaPropertyChangeType)tmp;
            else
                v = OcaPropertyChangeType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPropertyChangeType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPropertyChangeType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Bitset describing which elements of a media connector have changed.
    /// </summary>
    public class OcaMediaConnectorElement : OcaBitSet16
    {
        public OcaMediaConnectorElement() : base()
        {
        }

        public OcaMediaConnectorElement(ushort data) : base(data)
        {
        }

        /// <summary>
        /// Channel pin map has changed.
        /// </summary>
        public bool PinMap
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// Connection Descriptor has changed.
        /// </summary>
        public bool Connection
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// Coding descriptor of the current connection descriptor has changed.
        /// </summary>
        public bool Coding
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }

        /// <summary>
        /// Alignment level of the current connection descriptor has changed.
        /// </summary>
        public bool AlignmentLevel
        {
            get
            {
                return this[3];
            }
            set
            {
                this[3] = value;
            }
        }

        /// <summary>
        /// Alignment gain of the current connection descriptor has changed. Only
        /// for OcaMediaSinkConnectors
        /// </summary>
        public bool AlignmentGain
        {
            get
            {
                return this[4];
            }
            set
            {
                this[4] = value;
            }
        }
    }

    /// <summary>
    /// Status options for a stream connector.
    /// </summary>
    public enum OcaMediaConnectorState : byte
    {
        /// <summary>
        /// Connector has no media connection and no media data is being
        /// transferred.
        /// </summary>
        Stopped = 0,
        /// <summary>
        /// Stream connection is being set up. Media data is not flowing.
        /// </summary>
        SettingUp = 1,
        /// <summary>
        /// Media data is flowing since the connection is established.
        /// </summary>
        Running = 2,
        /// <summary>
        /// Media transfer is stopped. Existing connection is intact.
        /// </summary>
        Paused = 3,
        /// <summary>
        /// Data transfer has been halted due to errors. Working storage has not
        /// been freed.
        /// </summary>
        Fault = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaConnectorState.
    /// </summary>
    public static class EncodersOcaMediaConnectorState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaConnectorState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaConnectorState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaConnectorState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaConnectorState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaConnectorState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaConnectorState._Min && tmp <= (byte)OcaMediaConnectorState._Max)
                v = (OcaMediaConnectorState)tmp;
            else
                v = OcaMediaConnectorState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaConnectorState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaConnectorState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Represents the current status of a media (source or sink) connector.
    /// </summary>
    public struct OcaMediaConnectorStatus : OCP1.IDataType
    {

        /// <summary>
        /// ID of the connector for which this status is valid
        /// </summary>
        public System.UInt16 ConnectorID;

        /// <summary>
        /// Connector state
        /// </summary>
        public OcaMediaConnectorState State;

        /// <summary>
        /// Indicates what type of error the connector is in (only relevant if the
        /// State is Fault).
        /// </summary>
        public System.UInt16 ErrorCode;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaConnectorStatus(System.UInt16 ConnectorID, OcaMediaConnectorState State, System.UInt16 ErrorCode)
        {
            this.ConnectorID = ConnectorID;
            this.State = State;
            this.ErrorCode = ErrorCode;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaConnectorStatus' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaConnectorStatus v)
        {
            System.UInt16 ConnectorID;
            OcaMediaConnectorState State;
            System.UInt16 ErrorCode;
            pos = OCP1.DecodeUInt16(buffer, pos, out ConnectorID);
            pos = EncodersOcaMediaConnectorState.OCP1Decode(buffer, pos, out State);
            pos = OCP1.DecodeUInt16(buffer, pos, out ErrorCode);
            v = new OcaMediaConnectorStatus(ConnectorID, State, ErrorCode);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaConnectorStatus' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 5;
        }

        public static uint OCP1EncodedLength(OcaMediaConnectorStatus v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
            pos = EncodersOcaMediaConnectorState.OCP1Encode(buffer, pos, State);
            pos = OCP1.EncodeUInt16(buffer, pos, ErrorCode);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaConnectorStatus v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaConnectorStatus' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaConnectorStatus tmp = (OcaMediaConnectorStatus)o;

            return ContentComparer.AreEqual(ConnectorID, tmp.ConnectorID) && ContentComparer.AreEqual(State, tmp.State) && ContentComparer.AreEqual(ErrorCode, tmp.ErrorCode);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaConnectorStatus.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ConnectorID) ^ ContentComparer.HashCode(State) ^ ContentComparer.HashCode(ErrorCode);
        }
    }

    /// <summary>
    /// States of OcaTask object. State values change as a result of the
    /// object's having received a comment or encountering processing events
    /// (e.g. completion).
    /// </summary>
    public enum OcaTaskState : byte
    {
        /// <summary>
        /// No (invalid) encoding.
        /// </summary>
        None = 0,
        /// <summary>
        /// Task is constructed but not initialized.
        /// </summary>
        NotPrepared = 1,
        /// <summary>
        /// Task is initialized but not available to run.
        /// </summary>
        Disabled = 2,
        /// <summary>
        /// Task is available for running.
        /// </summary>
        Enabled = 3,
        /// <summary>
        /// Task is running.
        /// </summary>
        Running = 4,
        /// <summary>
        /// Task has terminated successfully.
        /// </summary>
        Completed = 5,
        /// <summary>
        /// Task has terminated unsuccessfully.
        /// </summary>
        Failed = 6,
        /// <summary>
        /// Task was gracefully stopped by a Stop command.
        /// </summary>
        Stopped = 7,
        /// <summary>
        /// Task was forcibly terminated by an Abort command.
        /// </summary>
        Aborted = 8,
        _Min = 0,
        _Max = 8,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTaskState.
    /// </summary>
    public static class EncodersOcaTaskState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTaskState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTaskState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTaskState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTaskState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTaskState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTaskState._Min && tmp <= (byte)OcaTaskState._Max)
                v = (OcaTaskState)tmp;
            else
                v = OcaTaskState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTaskState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTaskState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Status of an OcaTask: task state plus an error code that gives more
    /// detail. Deprecated in OCA 1.5.
    /// </summary>
    public struct OcaTaskStatus : OCP1.IDataType
    {

        /// <summary>
        /// ID of the task to which this state descriptor applies.
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// State of the task - running, stopped, etc.
        /// </summary>
        public OcaTaskState State;

        /// <summary>
        /// Error code. Value is application-specific.
        /// </summary>
        public System.UInt16 ErrorCode;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTaskStatus(System.UInt32 ID, OcaTaskState State, System.UInt16 ErrorCode)
        {
            this.ID = ID;
            this.State = State;
            this.ErrorCode = ErrorCode;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTaskStatus' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTaskStatus v)
        {
            System.UInt32 ID;
            OcaTaskState State;
            System.UInt16 ErrorCode;
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            pos = EncodersOcaTaskState.OCP1Decode(buffer, pos, out State);
            pos = OCP1.DecodeUInt16(buffer, pos, out ErrorCode);
            v = new OcaTaskStatus(ID, State, ErrorCode);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTaskStatus' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 7;
        }

        public static uint OCP1EncodedLength(OcaTaskStatus v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ID);
            pos = EncodersOcaTaskState.OCP1Encode(buffer, pos, State);
            pos = OCP1.EncodeUInt16(buffer, pos, ErrorCode);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTaskStatus v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTaskStatus' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTaskStatus tmp = (OcaTaskStatus)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(State, tmp.State) && ContentComparer.AreEqual(ErrorCode, tmp.ErrorCode);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTaskStatus.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(State) ^ ContentComparer.HashCode(ErrorCode);
        }
    }

    /// <summary>
    /// Unique identifier of a library volume within the device.
    /// </summary>
    public struct OcaLibVolIdentifier : OCP1.IDataType
    {

        /// <summary>
        /// Library that holds the LibVol in question.
        /// </summary>
        public System.UInt32 Library;

        /// <summary>
        /// ID of LibVol within the given library.
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibVolIdentifier(System.UInt32 Library, System.UInt32 ID)
        {
            this.Library = Library;
            this.ID = ID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibVolIdentifier' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibVolIdentifier v)
        {
            System.UInt32 Library;
            System.UInt32 ID;
            pos = OCP1.DecodeUInt32(buffer, pos, out Library);
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            v = new OcaLibVolIdentifier(Library, ID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibVolIdentifier' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 8;
        }

        public static uint OCP1EncodedLength(OcaLibVolIdentifier v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, Library);
            pos = OCP1.EncodeUInt32(buffer, pos, ID);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibVolIdentifier v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibVolIdentifier' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibVolIdentifier tmp = (OcaLibVolIdentifier)o;

            return ContentComparer.AreEqual(Library, tmp.Library) && ContentComparer.AreEqual(ID, tmp.ID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolIdentifier.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Library) ^ ContentComparer.HashCode(ID);
        }
    }

    /// <summary>
    /// Unique identifier of input or output Port within a given Worker or Block
    /// class. Port numbers are ordinals starting at 1, and there are separate
    /// numbering spaces for input and output Ports.
    /// </summary>
    public struct OcaPortID : OCP1.IDataType
    {

        /// <summary>
        /// Indicates whether the port is for input or output. Before OCA 1.5, was
        /// named Mode, with (now-renamed) datatype OcaPortMode.
        /// </summary>
        public OcaIODirection Direction;

        /// <summary>
        /// Index of port within given input or output set of specified object.
        /// </summary>
        public System.UInt16 Index;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPortID(OcaIODirection Direction, System.UInt16 Index)
        {
            this.Direction = Direction;
            this.Index = Index;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPortID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPortID v)
        {
            OcaIODirection Direction;
            System.UInt16 Index;
            pos = EncodersOcaIODirection.OCP1Decode(buffer, pos, out Direction);
            pos = OCP1.DecodeUInt16(buffer, pos, out Index);
            v = new OcaPortID(Direction, Index);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPortID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 3;
        }

        public static uint OCP1EncodedLength(OcaPortID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaIODirection.OCP1Encode(buffer, pos, Direction);
            pos = OCP1.EncodeUInt16(buffer, pos, Index);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPortID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPortID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPortID tmp = (OcaPortID)o;

            return ContentComparer.AreEqual(Direction, tmp.Direction) && ContentComparer.AreEqual(Index, tmp.Index);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPortID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Direction) ^ ContentComparer.HashCode(Index);
        }
    }

    /// <summary>
    /// Media stream frame formats.
    /// </summary>
    public enum OcaMediaFrameFormat : byte
    {
        /// <summary>
        /// Undefined frame format
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Real-Time Transport Protocol (RTP) frame format. RTP is specified in
        /// [RFC 3550].
        /// </summary>
        RTP = 1,
        /// <summary>
        /// AAF ("AVTP Audio Format") frame, as defined in IEEE 1722.1. Note: This
        /// is not the same as Advanced Authoring Format.
        /// </summary>
        AAF = 2,
        /// <summary>
        /// CRF_Milan format. Frame format of clock reference streams defined by the
        /// Milan profile of IEEE AVB.
        /// </summary>
        CRF_MILAN = 3,
        /// <summary>
        /// [IEC 61883-6] format. Audio transport frame format used by IEEE 1394
        /// (FireWire)
        /// </summary>
        IEC_61883_6 = 4,
        /// <summary>
        /// Frame format for USB 2.0 media transport.
        /// </summary>
        USB_AUDIO_2_0 = 5,
        /// <summary>
        /// Nonstandard values start at this number.
        /// </summary>
        ExtensionPoint = 65,
        _Min = 0,
        _Max = 65,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaFrameFormat.
    /// </summary>
    public static class EncodersOcaMediaFrameFormat
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaFrameFormat.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaFrameFormat v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaFrameFormat. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaFrameFormat._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaFrameFormat v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaFrameFormat._Min && tmp <= (byte)OcaMediaFrameFormat._Max)
                v = (OcaMediaFrameFormat)tmp;
            else
                v = OcaMediaFrameFormat._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaFrameFormat.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaFrameFormat v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Current media stream mode descriptor.
    /// </summary>
    public class OcaMediaStreamMode : OCP1.IDataType
    {

        /// <summary>
        /// Media frame format
        /// </summary>
        public OcaMediaFrameFormat FrameFormat;

        /// <summary>
        /// Media encoding type
        /// </summary>
        public System.String EncodingType;

        /// <summary>
        /// Media sampling rate
        /// </summary>
        public System.Single SamplingRate;

        /// <summary>
        /// Number of signal channels in the stream
        /// </summary>
        public System.UInt16 ChannelCount;

        /// <summary>
        /// Duration of the media signal fragment carried in a single network
        /// packet.
        /// </summary>
        public System.Single PacketTime;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaStreamMode() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaStreamMode(OcaMediaFrameFormat FrameFormat, System.String EncodingType, System.Single SamplingRate, System.UInt16 ChannelCount, System.Single PacketTime)
        {
            this.FrameFormat = FrameFormat;
            this.EncodingType = EncodingType;
            this.SamplingRate = SamplingRate;
            this.ChannelCount = ChannelCount;
            this.PacketTime = PacketTime;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaStreamMode' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaStreamMode v)
        {
            OcaMediaFrameFormat FrameFormat;
            System.String EncodingType;
            System.Single SamplingRate;
            System.UInt16 ChannelCount;
            System.Single PacketTime;
            pos = EncodersOcaMediaFrameFormat.OCP1Decode(buffer, pos, out FrameFormat);
            pos = OCP1.DecodeString(buffer, pos, out EncodingType);
            pos = OCP1.DecodeSingle(buffer, pos, out SamplingRate);
            pos = OCP1.DecodeUInt16(buffer, pos, out ChannelCount);
            pos = OCP1.DecodeSingle(buffer, pos, out PacketTime);
            v = new OcaMediaStreamMode(FrameFormat, EncodingType, SamplingRate, ChannelCount, PacketTime);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaStreamMode' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthString(EncodingType);
            bytes += 4;
            bytes += 2;
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaStreamMode v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaMediaFrameFormat.OCP1Encode(buffer, pos, FrameFormat);
            pos = OCP1.EncodeString(buffer, pos, EncodingType);
            pos = OCP1.EncodeSingle(buffer, pos, SamplingRate);
            pos = OCP1.EncodeUInt16(buffer, pos, ChannelCount);
            pos = OCP1.EncodeSingle(buffer, pos, PacketTime);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaStreamMode v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaStreamMode' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaStreamMode tmp = (OcaMediaStreamMode)o;

            return ContentComparer.AreEqual(FrameFormat, tmp.FrameFormat) && ContentComparer.AreEqual(EncodingType, tmp.EncodingType) && ContentComparer.AreEqual(SamplingRate, tmp.SamplingRate) && ContentComparer.AreEqual(ChannelCount, tmp.ChannelCount) && ContentComparer.AreEqual(PacketTime, tmp.PacketTime);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaStreamMode.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(FrameFormat) ^ ContentComparer.HashCode(EncodingType) ^ ContentComparer.HashCode(SamplingRate) ^ ContentComparer.HashCode(ChannelCount) ^ ContentComparer.HashCode(PacketTime);
        }
    }

    /// <summary>
    /// Transmission mode: unicast or multicast
    /// </summary>
    public enum OcaMediaStreamCastMode : byte
    {
        /// <summary>
        /// Unknown mode
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Unicast mode
        /// </summary>
        Unicast = 1,
        /// <summary>
        /// Multicast mode
        /// </summary>
        Multicast = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaStreamCastMode.
    /// </summary>
    public static class EncodersOcaMediaStreamCastMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaStreamCastMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaStreamCastMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaStreamCastMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaStreamCastMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaStreamCastMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaStreamCastMode._Min && tmp <= (byte)OcaMediaStreamCastMode._Max)
                v = (OcaMediaStreamCastMode)tmp;
            else
                v = OcaMediaStreamCastMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaStreamCastMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaStreamCastMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// A single-channel or multichannel connection between a local media
    /// connector (i.e. OcaMedia(Source/Sink)Connector instance) of an
    /// OcaMediaTransportNetwork object in this node and another ("remote")
    /// media source or sink. Normally, the remote source or sink is in another
    /// node. The remote end may or may not be an OCA-compliant device. A
    /// connection is unidirectional. Its direction is determined by the
    /// connector that owns the connection. Its direction is either: - Outbound:
    /// A signal flow from a source connector to an external destination; or -
    /// Inbound: A signal flow from an external source to a sink connector. An
    /// OcaMediaConnection object may represent a connection to either a unicast
    /// or a multicast stream. Any given OcaMedia(Source/Sink)Connector object
    /// will only have one media connection. In non-OCA documents, connections
    /// are sometimes referred to as streams or flows.
    /// </summary>
    public class OcaMediaConnection : OCP1.IDataType
    {

        /// <summary>
        /// True if and only if connection is secure.
        /// </summary>
        public System.Boolean Secure;

        /// <summary>
        /// Stream parameters (encoding, sampling, etc). Format is media network
        /// type dependent.
        /// </summary>
        public System.Byte[] StreamParameters;

        /// <summary>
        /// Unicast or multicast
        /// </summary>
        public OcaMediaStreamCastMode StreamCastMode;

        /// <summary>
        /// Number of channels in connected stream
        /// </summary>
        public System.UInt16 StreamChannelCount;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaConnection() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaConnection(System.Boolean Secure, System.Byte[] StreamParameters, OcaMediaStreamCastMode StreamCastMode, System.UInt16 StreamChannelCount)
        {
            this.Secure = Secure;
            this.StreamParameters = StreamParameters;
            this.StreamCastMode = StreamCastMode;
            this.StreamChannelCount = StreamChannelCount;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaConnection' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaConnection v)
        {
            System.Boolean Secure;
            System.Byte[] StreamParameters;
            OcaMediaStreamCastMode StreamCastMode;
            System.UInt16 StreamChannelCount;
            pos = OCP1.DecodeBoolean(buffer, pos, out Secure);
            pos = OCP1.DecodeBlob(buffer, pos, out StreamParameters);
            pos = EncodersOcaMediaStreamCastMode.OCP1Decode(buffer, pos, out StreamCastMode);
            pos = OCP1.DecodeUInt16(buffer, pos, out StreamChannelCount);
            v = new OcaMediaConnection(Secure, StreamParameters, StreamCastMode, StreamChannelCount);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaConnection' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthBlob(StreamParameters);
            bytes += 1;
            bytes += 2;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaConnection v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBoolean(buffer, pos, Secure);
            pos = OCP1.EncodeBlob(buffer, pos, StreamParameters);
            pos = EncodersOcaMediaStreamCastMode.OCP1Encode(buffer, pos, StreamCastMode);
            pos = OCP1.EncodeUInt16(buffer, pos, StreamChannelCount);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaConnection v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaConnection' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaConnection tmp = (OcaMediaConnection)o;

            return ContentComparer.AreEqual(Secure, tmp.Secure) && ContentComparer.AreEqual(StreamParameters, tmp.StreamParameters) && ContentComparer.AreEqual(StreamCastMode, tmp.StreamCastMode) && ContentComparer.AreEqual(StreamChannelCount, tmp.StreamChannelCount);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaConnection.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Secure) ^ ContentComparer.HashCode(StreamParameters) ^ ContentComparer.HashCode(StreamCastMode) ^ ContentComparer.HashCode(StreamChannelCount);
        }
    }

    /// <summary>
    /// Codec ID + Coding parameters
    /// </summary>
    public class OcaMediaCoding : OCP1.IDataType
    {

        /// <summary>
        /// ID of coding scheme to use.
        /// </summary>
        public System.UInt16 CodingSchemeID;

        /// <summary>
        /// Coding parameters. Content is coding-scheme-dependent.
        /// </summary>
        public System.String CodecParameters;

        /// <summary>
        /// Object number of OcaMediaClock3 object to use for this coding scheme.
        /// May be zero if no OcaMediaClock3 object is used.
        /// </summary>
        public System.UInt32 ClockONo;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaCoding() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaCoding(System.UInt16 CodingSchemeID, System.String CodecParameters, System.UInt32 ClockONo)
        {
            this.CodingSchemeID = CodingSchemeID;
            this.CodecParameters = CodecParameters;
            this.ClockONo = ClockONo;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaCoding' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaCoding v)
        {
            System.UInt16 CodingSchemeID;
            System.String CodecParameters;
            System.UInt32 ClockONo;
            pos = OCP1.DecodeUInt16(buffer, pos, out CodingSchemeID);
            pos = OCP1.DecodeString(buffer, pos, out CodecParameters);
            pos = OCP1.DecodeUInt32(buffer, pos, out ClockONo);
            v = new OcaMediaCoding(CodingSchemeID, CodecParameters, ClockONo);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaCoding' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += OCP1.EncodedLengthString(CodecParameters);
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaCoding v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, CodingSchemeID);
            pos = OCP1.EncodeString(buffer, pos, CodecParameters);
            pos = OCP1.EncodeUInt32(buffer, pos, ClockONo);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaCoding v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaCoding' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaCoding tmp = (OcaMediaCoding)o;

            return ContentComparer.AreEqual(CodingSchemeID, tmp.CodingSchemeID) && ContentComparer.AreEqual(CodecParameters, tmp.CodecParameters) && ContentComparer.AreEqual(ClockONo, tmp.ClockONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaCoding.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(CodingSchemeID) ^ ContentComparer.HashCode(CodecParameters) ^ ContentComparer.HashCode(ClockONo);
        }
    }

    /// <summary>
    /// Media source (i.e. output) connector. Connects to an outbound stream.
    /// Collected by OcaMediaTransportNetwork.
    /// </summary>
    public class OcaMediaSourceConnector : OCP1.IDataType
    {

        /// <summary>
        /// Internal ID.
        /// </summary>
        public System.UInt16 IDInternal;

        /// <summary>
        /// Public name of connector. May be published to the media transport
        /// network, depending on the type of network.
        /// </summary>
        public System.String IDExternal;

        /// <summary>
        /// Descriptor of the stream connection to this connector. If there is no
        /// stream connected to this controller, (i.e. property Connected = FALSE),
        /// the value of this property is undefined.
        /// </summary>
        public OcaMediaConnection Connection;

        /// <summary>
        /// List of codings available for this connector.
        /// </summary>
        public OcaMediaCoding[] AvailableCodings;

        /// <summary>
        /// Number of pins in this connector.
        /// </summary>
        public System.UInt16 PinCount;

        /// <summary>
        /// Map of stream pins (source channels) to OCA ports (input ports) of the
        /// owning OcaMediaNetwork object. This defines what source channels are
        /// sent to the network. A pin is identified by an OcaUint16 with value
        /// 1..MaxPinCount. Not having a certain pin identifier in this map means
        /// that the pin is empty (i.e. not carrying a source channel).
        /// </summary>
        public Dictionary<System.UInt16, OcaPortID> ChannelPinMap;

        /// <summary>
        /// Alignment level of the interface. Note that the dBFS value is referenced
        /// to the interface's fullscale value, not to device's internal fullscale
        /// value.
        /// </summary>
        public System.Single AlignmentLevel;

        /// <summary>
        /// Coding currently used by this connector.
        /// </summary>
        public OcaMediaCoding CurrentCoding;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaSourceConnector() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaSourceConnector(System.UInt16 IDInternal, System.String IDExternal, OcaMediaConnection Connection, OcaMediaCoding[] AvailableCodings, System.UInt16 PinCount, Dictionary<System.UInt16, OcaPortID> ChannelPinMap, System.Single AlignmentLevel, OcaMediaCoding CurrentCoding)
        {
            this.IDInternal = IDInternal;
            this.IDExternal = IDExternal;
            this.Connection = Connection;
            this.AvailableCodings = AvailableCodings;
            this.PinCount = PinCount;
            this.ChannelPinMap = ChannelPinMap;
            this.AlignmentLevel = AlignmentLevel;
            this.CurrentCoding = CurrentCoding;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaSourceConnector' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaSourceConnector v)
        {
            System.UInt16 IDInternal;
            System.String IDExternal;
            OcaMediaConnection Connection;
            OcaMediaCoding[] AvailableCodings;
            System.UInt16 PinCount;
            Dictionary<System.UInt16, OcaPortID> ChannelPinMap;
            System.Single AlignmentLevel;
            OcaMediaCoding CurrentCoding;
            pos = OCP1.DecodeUInt16(buffer, pos, out IDInternal);
            pos = OCP1.DecodeString(buffer, pos, out IDExternal);
            pos = OcaMediaConnection.OCP1Decode(buffer, pos, out Connection);
            pos = OCP1.DecodeArray<OcaMediaCoding>(buffer, pos, out AvailableCodings, OcaMediaCoding.OCP1Decode);
            pos = OCP1.DecodeUInt16(buffer, pos, out PinCount);
            pos = OCP1.DecodeMap<System.UInt16, OcaPortID>(buffer, pos, out ChannelPinMap, OCP1.DecodeUInt16, OcaPortID.OCP1Decode);
            pos = OCP1.DecodeSingle(buffer, pos, out AlignmentLevel);
            pos = OcaMediaCoding.OCP1Decode(buffer, pos, out CurrentCoding);
            v = new OcaMediaSourceConnector(IDInternal, IDExternal, Connection, AvailableCodings, PinCount, ChannelPinMap, AlignmentLevel, CurrentCoding);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaSourceConnector' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += OCP1.EncodedLengthString(IDExternal);
            bytes += Connection.OCP1EncodedLength();
            bytes += OCP1.EncodedLengthArray<OcaMediaCoding>(AvailableCodings, OcaMediaCoding.OCP1EncodedLength);
            bytes += 2;
            bytes += OCP1.EncodedLengthMap<System.UInt16, OcaPortID>(ChannelPinMap, OCP1.EncodedLengthUInt16, OcaPortID.OCP1EncodedLength);
            bytes += 4;
            bytes += CurrentCoding.OCP1EncodedLength();
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaSourceConnector v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, IDInternal);
            pos = OCP1.EncodeString(buffer, pos, IDExternal);
            pos = Connection.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeArray<OcaMediaCoding>(buffer, pos, AvailableCodings, OcaMediaCoding.OCP1Encoder);
            pos = OCP1.EncodeUInt16(buffer, pos, PinCount);
            pos = OCP1.EncodeMap<System.UInt16, OcaPortID>(buffer, pos, ChannelPinMap, OCP1.EncodeUInt16, OcaPortID.OCP1Encoder);
            pos = OCP1.EncodeSingle(buffer, pos, AlignmentLevel);
            pos = CurrentCoding.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaSourceConnector v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaSourceConnector' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaSourceConnector tmp = (OcaMediaSourceConnector)o;

            return ContentComparer.AreEqual(IDInternal, tmp.IDInternal) && ContentComparer.AreEqual(IDExternal, tmp.IDExternal) && ContentComparer.AreEqual(Connection, tmp.Connection) && ContentComparer.AreEqual(AvailableCodings, tmp.AvailableCodings) && ContentComparer.AreEqual(PinCount, tmp.PinCount) && ContentComparer.AreEqual(ChannelPinMap, tmp.ChannelPinMap) && ContentComparer.AreEqual(AlignmentLevel, tmp.AlignmentLevel) && ContentComparer.AreEqual(CurrentCoding, tmp.CurrentCoding);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaSourceConnector.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(IDInternal) ^ ContentComparer.HashCode(IDExternal) ^ ContentComparer.HashCode(Connection) ^ ContentComparer.HashCode(AvailableCodings) ^ ContentComparer.HashCode(PinCount) ^ ContentComparer.HashCode(ChannelPinMap) ^ ContentComparer.HashCode(AlignmentLevel) ^ ContentComparer.HashCode(CurrentCoding);
        }
    }

    /// <summary>
    /// Media sink (i.e. input) connector. Connects to an inbound stream.
    /// Collected by OcaMediaTransportNetwork.
    /// </summary>
    public class OcaMediaSinkConnector : OCP1.IDataType
    {

        /// <summary>
        /// Internal ID.
        /// </summary>
        public System.UInt16 IDInternal;

        /// <summary>
        /// Public name of connector. May be published to the media transport
        /// network, depending on the type of network.
        /// </summary>
        public System.String IDExternal;

        /// <summary>
        /// Descriptor of the stream connection to this connector. If there is no
        /// stream connected to this controller, (i.e. property Connected = FALSE),
        /// the value of this property is undefined.
        /// </summary>
        public OcaMediaConnection Connection;

        /// <summary>
        /// List of codings available for this connector.
        /// </summary>
        public OcaMediaCoding[] AvailableCodings;

        /// <summary>
        /// Number of pins in this connector.
        /// </summary>
        public System.UInt16 PinCount;

        /// <summary>
        /// Map of stream pins (sink channels) to OCA ports (output ports) of the
        /// owning OcaMediaNetwork object. This defines what pins that are received
        /// from the network are sent to what OCA ports. A pin can only carry one
        /// network channel, but can be sent to multiple ports. That is why this
        /// data member is a multimap, a pin identifier can map to multiple ports. A
        /// pin is identified by an OcaUint16 with value 1..MaxPinCount. Not having
        /// a certain pin identifier in this map means that the pin is empty (i.e.
        /// not carrying a sink channel). A pin identifier cannot be part of the map
        /// more than MaxChannelsPerPin times, unless MaxChannelsPerPin is zero.
        /// </summary>
        public Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap;

        /// <summary>
        /// Alignment level of the interface. Note that the dBFS value is referenced
        /// to the interface's fullscale value, not to device's internal fullscale
        /// value.
        /// </summary>
        public System.Single AlignmentLevel;

        /// <summary>
        /// Alignment gain for the connector. This value will be applied to all
        /// signals incoming through all pins.
        /// </summary>
        public System.Single AlignmentGain;

        /// <summary>
        /// Coding currently used by this connector.
        /// </summary>
        public OcaMediaCoding CurrentCoding;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaSinkConnector() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaSinkConnector(System.UInt16 IDInternal, System.String IDExternal, OcaMediaConnection Connection, OcaMediaCoding[] AvailableCodings, System.UInt16 PinCount, Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap, System.Single AlignmentLevel, System.Single AlignmentGain, OcaMediaCoding CurrentCoding)
        {
            this.IDInternal = IDInternal;
            this.IDExternal = IDExternal;
            this.Connection = Connection;
            this.AvailableCodings = AvailableCodings;
            this.PinCount = PinCount;
            this.ChannelPinMap = ChannelPinMap;
            this.AlignmentLevel = AlignmentLevel;
            this.AlignmentGain = AlignmentGain;
            this.CurrentCoding = CurrentCoding;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaSinkConnector' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaSinkConnector v)
        {
            System.UInt16 IDInternal;
            System.String IDExternal;
            OcaMediaConnection Connection;
            OcaMediaCoding[] AvailableCodings;
            System.UInt16 PinCount;
            Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap;
            System.Single AlignmentLevel;
            System.Single AlignmentGain;
            OcaMediaCoding CurrentCoding;
            pos = OCP1.DecodeUInt16(buffer, pos, out IDInternal);
            pos = OCP1.DecodeString(buffer, pos, out IDExternal);
            pos = OcaMediaConnection.OCP1Decode(buffer, pos, out Connection);
            pos = OCP1.DecodeArray<OcaMediaCoding>(buffer, pos, out AvailableCodings, OcaMediaCoding.OCP1Decode);
            pos = OCP1.DecodeUInt16(buffer, pos, out PinCount);
            pos = OCP1.DecodeMultiMap<System.UInt16, OcaPortID>(buffer, pos, out ChannelPinMap, OCP1.DecodeUInt16, OcaPortID.OCP1Decode);
            pos = OCP1.DecodeSingle(buffer, pos, out AlignmentLevel);
            pos = OCP1.DecodeSingle(buffer, pos, out AlignmentGain);
            pos = OcaMediaCoding.OCP1Decode(buffer, pos, out CurrentCoding);
            v = new OcaMediaSinkConnector(IDInternal, IDExternal, Connection, AvailableCodings, PinCount, ChannelPinMap, AlignmentLevel, AlignmentGain, CurrentCoding);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaSinkConnector' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += OCP1.EncodedLengthString(IDExternal);
            bytes += Connection.OCP1EncodedLength();
            bytes += OCP1.EncodedLengthArray<OcaMediaCoding>(AvailableCodings, OcaMediaCoding.OCP1EncodedLength);
            bytes += 2;
            bytes += OCP1.EncodedLengthMultiMap<System.UInt16, OcaPortID>(ChannelPinMap, OCP1.EncodedLengthUInt16, OcaPortID.OCP1EncodedLength);
            bytes += 4;
            bytes += 4;
            bytes += CurrentCoding.OCP1EncodedLength();
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMediaSinkConnector v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, IDInternal);
            pos = OCP1.EncodeString(buffer, pos, IDExternal);
            pos = Connection.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeArray<OcaMediaCoding>(buffer, pos, AvailableCodings, OcaMediaCoding.OCP1Encoder);
            pos = OCP1.EncodeUInt16(buffer, pos, PinCount);
            pos = OCP1.EncodeMultiMap<System.UInt16, OcaPortID>(buffer, pos, ChannelPinMap, OCP1.EncodeUInt16, OcaPortID.OCP1Encoder);
            pos = OCP1.EncodeSingle(buffer, pos, AlignmentLevel);
            pos = OCP1.EncodeSingle(buffer, pos, AlignmentGain);
            pos = CurrentCoding.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaSinkConnector v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaSinkConnector' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaSinkConnector tmp = (OcaMediaSinkConnector)o;

            return ContentComparer.AreEqual(IDInternal, tmp.IDInternal) && ContentComparer.AreEqual(IDExternal, tmp.IDExternal) && ContentComparer.AreEqual(Connection, tmp.Connection) && ContentComparer.AreEqual(AvailableCodings, tmp.AvailableCodings) && ContentComparer.AreEqual(PinCount, tmp.PinCount) && ContentComparer.AreEqual(ChannelPinMap, tmp.ChannelPinMap) && ContentComparer.AreEqual(AlignmentLevel, tmp.AlignmentLevel) && ContentComparer.AreEqual(AlignmentGain, tmp.AlignmentGain) && ContentComparer.AreEqual(CurrentCoding, tmp.CurrentCoding);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaSinkConnector.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(IDInternal) ^ ContentComparer.HashCode(IDExternal) ^ ContentComparer.HashCode(Connection) ^ ContentComparer.HashCode(AvailableCodings) ^ ContentComparer.HashCode(PinCount) ^ ContentComparer.HashCode(ChannelPinMap) ^ ContentComparer.HashCode(AlignmentLevel) ^ ContentComparer.HashCode(AlignmentGain) ^ ContentComparer.HashCode(CurrentCoding);
        }
    }

    /// <summary>
    /// Enum describing status change types, as used in OcaGrouper's
    /// StatusChange event. Deprecated in AES70-2024.
    /// </summary>
    public enum OcaGrouperStatusChangeType : byte
    {
        /// <summary>
        /// New citizen has been added to the Grouper and is now in the online
        /// state.
        /// </summary>
        citizenAdded = 1,
        /// <summary>
        /// A citizen has been deleted from the Grouper.
        /// </summary>
        citizenDeleted = 2,
        /// <summary>
        /// Previously online citizen has lost its connection with the grouper and
        /// is now in the offline state.
        /// </summary>
        citizenConnectionLost = 3,
        /// <summary>
        /// Previously offline citizen has lost its connection with the grouper and
        /// is now in the online state.
        /// </summary>
        citizenConnectionReEstablished = 4,
        /// <summary>
        /// A citizen has failed to execute a requested parameter change.
        /// </summary>
        citizenError = 5,
        /// <summary>
        /// A citizen has enrolled in a group, and is now a member of that group.
        /// </summary>
        enrollment = 6,
        /// <summary>
        /// A member has been removed from a group.
        /// </summary>
        unEnrollment = 7,
        _Min = 1,
        _Max = 7,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaGrouperStatusChangeType.
    /// </summary>
    public static class EncodersOcaGrouperStatusChangeType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaGrouperStatusChangeType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaGrouperStatusChangeType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaGrouperStatusChangeType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaGrouperStatusChangeType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaGrouperStatusChangeType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaGrouperStatusChangeType._Min && tmp <= (byte)OcaGrouperStatusChangeType._Max)
                v = (OcaGrouperStatusChangeType)tmp;
            else
                v = OcaGrouperStatusChangeType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaGrouperStatusChangeType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaGrouperStatusChangeType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enum for subscriptions that specifies whether its notification messages
    /// are to be delivered by normal means (e.g. TCP) or lightweight means
    /// (e.g. UDP).
    /// </summary>
    public enum OcaNotificationDeliveryMode : byte
    {
        /// <summary>
        /// Normal delivery mode Name was 'Reliable' in AES70-2018 and earlier.
        /// </summary>
        Normal = 1,
        /// <summary>
        /// Lightweight delivery mode. Name was 'Fast' in AES70-2018 and earlier.
        /// </summary>
        Lightweight = 2,
        /// <summary>
        /// This is an alias for Normal.
        /// </summary>
        Reliable = 1,
        /// <summary>
        /// This is an alias for Lightweight.
        /// </summary>
        Fast = 2,
        _Min = 1,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNotificationDeliveryMode.
    /// </summary>
    public static class EncodersOcaNotificationDeliveryMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNotificationDeliveryMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNotificationDeliveryMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNotificationDeliveryMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNotificationDeliveryMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNotificationDeliveryMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNotificationDeliveryMode._Min && tmp <= (byte)OcaNotificationDeliveryMode._Max)
                v = (OcaNotificationDeliveryMode)tmp;
            else
                v = OcaNotificationDeliveryMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNotificationDeliveryMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNotificationDeliveryMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enum describing OcaSubscriptionManager states.
    /// </summary>
    public enum OcaSubscriptionManagerState : byte
    {
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Normal = 1,
        /// <summary>
        /// Events are disabled.
        /// </summary>
        EventsDisabled = 2,
        _Min = 1,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaSubscriptionManagerState.
    /// </summary>
    public static class EncodersOcaSubscriptionManagerState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaSubscriptionManagerState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaSubscriptionManagerState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaSubscriptionManagerState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaSubscriptionManagerState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaSubscriptionManagerState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaSubscriptionManagerState._Min && tmp <= (byte)OcaSubscriptionManagerState._Max)
                v = (OcaSubscriptionManagerState)tmp;
            else
                v = OcaSubscriptionManagerState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaSubscriptionManagerState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaSubscriptionManagerState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// An absolute level expressed in dB above the given absolute reference
    /// level.
    /// </summary>
    public struct OcaDBr : OCP1.IDataType
    {

        /// <summary>
        /// Absolute level in decibels relative to value of Ref property.
        /// </summary>
        public System.Single Value;

        /// <summary>
        /// Reference level in dBz. See the definition of OcaDBz for an explanation
        /// of the dBz unit.
        /// </summary>
        public System.Single Ref;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaDBr(System.Single Value, System.Single Ref)
        {
            this.Value = Value;
            this.Ref = Ref;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaDBr' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaDBr v)
        {
            System.Single Value;
            System.Single Ref;
            pos = OCP1.DecodeSingle(buffer, pos, out Value);
            pos = OCP1.DecodeSingle(buffer, pos, out Ref);
            v = new OcaDBr(Value, Ref);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaDBr' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 8;
        }

        public static uint OCP1EncodedLength(OcaDBr v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeSingle(buffer, pos, Value);
            pos = OCP1.EncodeSingle(buffer, pos, Ref);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaDBr v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaDBr' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaDBr tmp = (OcaDBr)o;

            return ContentComparer.AreEqual(Value, tmp.Value) && ContentComparer.AreEqual(Ref, tmp.Ref);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaDBr.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Value) ^ ContentComparer.HashCode(Ref);
        }
    }

    /// <summary>
    /// Complex impedance. Expressed as a magnitude and phase.
    /// </summary>
    public struct OcaImpedance : OCP1.IDataType
    {

        /// <summary>
        /// Impedance magnitude in ohms.
        /// </summary>
        public System.Single Magnitude;

        /// <summary>
        /// Impedance phase in radians.
        /// </summary>
        public System.Single Phase;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaImpedance(System.Single Magnitude, System.Single Phase)
        {
            this.Magnitude = Magnitude;
            this.Phase = Phase;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaImpedance' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaImpedance v)
        {
            System.Single Magnitude;
            System.Single Phase;
            pos = OCP1.DecodeSingle(buffer, pos, out Magnitude);
            pos = OCP1.DecodeSingle(buffer, pos, out Phase);
            v = new OcaImpedance(Magnitude, Phase);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaImpedance' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 8;
        }

        public static uint OCP1EncodedLength(OcaImpedance v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeSingle(buffer, pos, Magnitude);
            pos = OCP1.EncodeSingle(buffer, pos, Phase);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaImpedance v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaImpedance' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaImpedance tmp = (OcaImpedance)o;

            return ContentComparer.AreEqual(Magnitude, tmp.Magnitude) && ContentComparer.AreEqual(Phase, tmp.Phase);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaImpedance.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Magnitude) ^ ContentComparer.HashCode(Phase);
        }
    }

    /// <summary>
    /// Mute states
    /// </summary>
    public enum OcaMuteState : byte
    {
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Muted = 1,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Unmuted = 2,
        _Min = 1,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMuteState.
    /// </summary>
    public static class EncodersOcaMuteState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMuteState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMuteState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMuteState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMuteState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMuteState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMuteState._Min && tmp <= (byte)OcaMuteState._Max)
                v = (OcaMuteState)tmp;
            else
                v = OcaMuteState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMuteState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMuteState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Polarity states
    /// </summary>
    public enum OcaPolarityState : byte
    {
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        NonInverted = 1,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Inverted = 2,
        _Min = 1,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPolarityState.
    /// </summary>
    public static class EncodersOcaPolarityState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPolarityState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPolarityState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPolarityState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPolarityState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPolarityState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPolarityState._Min && tmp <= (byte)OcaPolarityState._Max)
                v = (OcaPolarityState)tmp;
            else
                v = OcaPolarityState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPolarityState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPolarityState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of types of delay units that are available in AES70. This
    /// enumeration is deprecated in AES70-2022.
    /// </summary>
    public enum OcaDelayUnit : byte
    {
        /// <summary>
        /// PTP time value
        /// </summary>
        Time = 1,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Distance = 2,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Samples = 3,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Microseconds = 4,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Milliseconds = 5,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Centimeters = 6,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Inches = 7,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Feet = 8,
        _Min = 1,
        _Max = 8,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaDelayUnit.
    /// </summary>
    public static class EncodersOcaDelayUnit
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaDelayUnit.
        /// </summary>
        public static uint OCP1EncodedLength(OcaDelayUnit v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaDelayUnit. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaDelayUnit._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaDelayUnit v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaDelayUnit._Min && tmp <= (byte)OcaDelayUnit._Max)
                v = (OcaDelayUnit)tmp;
            else
                v = OcaDelayUnit._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaDelayUnit.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaDelayUnit v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Multifield descriptor that defines a delay value element. This datatype
    /// is deprecated in AES70-2022.
    /// </summary>
    public struct OcaDelayValue : OCP1.IDataType
    {

        /// <summary>
        /// The delay value.
        /// </summary>
        public System.Single DelayValue;

        /// <summary>
        /// The unit of the delay value.
        /// </summary>
        public OcaDelayUnit DelayUnit;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaDelayValue(System.Single DelayValue, OcaDelayUnit DelayUnit)
        {
            this.DelayValue = DelayValue;
            this.DelayUnit = DelayUnit;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaDelayValue' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaDelayValue v)
        {
            System.Single DelayValue;
            OcaDelayUnit DelayUnit;
            pos = OCP1.DecodeSingle(buffer, pos, out DelayValue);
            pos = EncodersOcaDelayUnit.OCP1Decode(buffer, pos, out DelayUnit);
            v = new OcaDelayValue(DelayValue, DelayUnit);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaDelayValue' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 5;
        }

        public static uint OCP1EncodedLength(OcaDelayValue v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeSingle(buffer, pos, DelayValue);
            pos = EncodersOcaDelayUnit.OCP1Encode(buffer, pos, DelayUnit);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaDelayValue v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaDelayValue' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaDelayValue tmp = (OcaDelayValue)o;

            return ContentComparer.AreEqual(DelayValue, tmp.DelayValue) && ContentComparer.AreEqual(DelayUnit, tmp.DelayUnit);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaDelayValue.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(DelayValue) ^ ContentComparer.HashCode(DelayUnit);
        }
    }

    /// <summary>
    /// Complex (i.e. magnitude + phase) transfer function.
    /// </summary>
    public class OcaTransferFunction : OCP1.IDataType
    {

        /// <summary>
        /// Frequencies
        /// </summary>
        public System.Single[] Frequency;

        /// <summary>
        /// Amplitude (not in dB)
        /// </summary>
        public System.Single[] Amplitude;

        /// <summary>
        /// Phase in radians.
        /// </summary>
        public System.Single[] Phase;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaTransferFunction() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTransferFunction(System.Single[] Frequency, System.Single[] Amplitude, System.Single[] Phase)
        {
            this.Frequency = Frequency;
            this.Amplitude = Amplitude;
            this.Phase = Phase;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTransferFunction' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTransferFunction v)
        {
            System.Single[] Frequency;
            System.Single[] Amplitude;
            System.Single[] Phase;
            pos = OCP1.DecodeArray<System.Single>(buffer, pos, out Frequency, OCP1.DecodeSingle);
            pos = OCP1.DecodeArray<System.Single>(buffer, pos, out Amplitude, OCP1.DecodeSingle);
            pos = OCP1.DecodeArray<System.Single>(buffer, pos, out Phase, OCP1.DecodeSingle);
            v = new OcaTransferFunction(Frequency, Amplitude, Phase);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTransferFunction' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthArray<System.Single>(Frequency, OCP1.EncodedLengthSingle);
            bytes += OCP1.EncodedLengthArray<System.Single>(Amplitude, OCP1.EncodedLengthSingle);
            bytes += OCP1.EncodedLengthArray<System.Single>(Phase, OCP1.EncodedLengthSingle);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaTransferFunction v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeArray<System.Single>(buffer, pos, Frequency, OCP1.EncodeSingle);
            pos = OCP1.EncodeArray<System.Single>(buffer, pos, Amplitude, OCP1.EncodeSingle);
            pos = OCP1.EncodeArray<System.Single>(buffer, pos, Phase, OCP1.EncodeSingle);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTransferFunction v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTransferFunction' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTransferFunction tmp = (OcaTransferFunction)o;

            return ContentComparer.AreEqual(Frequency, tmp.Frequency) && ContentComparer.AreEqual(Amplitude, tmp.Amplitude) && ContentComparer.AreEqual(Phase, tmp.Phase);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTransferFunction.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Frequency) ^ ContentComparer.HashCode(Amplitude) ^ ContentComparer.HashCode(Phase);
        }
    }

    /// <summary>
    /// Enumeration of classical filter shapes
    /// </summary>
    public enum OcaClassicalFilterShape : byte
    {
        /// <summary>
        /// Butterworth
        /// </summary>
        Butterworth = 1,
        /// <summary>
        /// Bessel
        /// </summary>
        Bessel = 2,
        /// <summary>
        /// Chebyshev. In OcaFilterClassical, ripple factor is specified by the
        /// Parameter property.
        /// </summary>
        Chebyshev = 3,
        /// <summary>
        /// Linkwitz-Riley
        /// </summary>
        LinkwitzRiley = 4,
        _Min = 1,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaClassicalFilterShape.
    /// </summary>
    public static class EncodersOcaClassicalFilterShape
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaClassicalFilterShape.
        /// </summary>
        public static uint OCP1EncodedLength(OcaClassicalFilterShape v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaClassicalFilterShape. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaClassicalFilterShape._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaClassicalFilterShape v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaClassicalFilterShape._Min && tmp <= (byte)OcaClassicalFilterShape._Max)
                v = (OcaClassicalFilterShape)tmp;
            else
                v = OcaClassicalFilterShape._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaClassicalFilterShape.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaClassicalFilterShape v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of passband types that can be used by OCA objects.
    /// </summary>
    public enum OcaFilterPassband : byte
    {
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        HiPass = 1,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        LowPass = 2,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        BandPass = 3,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        BandReject = 4,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        AllPass = 5,
        _Min = 1,
        _Max = 5,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaFilterPassband.
    /// </summary>
    public static class EncodersOcaFilterPassband
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaFilterPassband.
        /// </summary>
        public static uint OCP1EncodedLength(OcaFilterPassband v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaFilterPassband. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaFilterPassband._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaFilterPassband v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaFilterPassband._Min && tmp <= (byte)OcaFilterPassband._Max)
                v = (OcaFilterPassband)tmp;
            else
                v = OcaFilterPassband._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaFilterPassband.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaFilterPassband v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of curve shapes used by OcaFilterParametric.
    /// </summary>
    public enum OcaParametricEQShape : byte
    {
        /// <summary>
        /// No filter (i.e. flat frequency response)
        /// </summary>
        None = 0,
        /// <summary>
        /// PEQ
        /// </summary>
        PEQ = 1,
        /// <summary>
        /// Low Shelv
        /// </summary>
        LowShelv = 2,
        /// <summary>
        /// High Shelv
        /// </summary>
        HighShelv = 3,
        /// <summary>
        /// Low Pass
        /// </summary>
        LowPass = 4,
        /// <summary>
        /// High Pass
        /// </summary>
        HighPass = 5,
        /// <summary>
        /// Band Pass
        /// </summary>
        BandPass = 6,
        /// <summary>
        /// All Pass
        /// </summary>
        AllPass = 7,
        /// <summary>
        /// Notch
        /// </summary>
        Notch = 8,
        /// <summary>
        /// Bass control with fixed hinge point.
        /// </summary>
        ToneControlLowFixed = 9,
        /// <summary>
        /// Bass control with sliding hinge point (e.g. Baxandall)
        /// </summary>
        ToneControlLowSliding = 10,
        /// <summary>
        /// Treble control with fixed hinge point.
        /// </summary>
        ToneControlHighFixed = 11,
        /// <summary>
        /// Treble control with sliding hinge point (e.g. Baxandall)
        /// </summary>
        ToneControlHighSliding = 12,
        _Min = 0,
        _Max = 12,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaParametricEQShape.
    /// </summary>
    public static class EncodersOcaParametricEQShape
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaParametricEQShape.
        /// </summary>
        public static uint OCP1EncodedLength(OcaParametricEQShape v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaParametricEQShape. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaParametricEQShape._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaParametricEQShape v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaParametricEQShape._Min && tmp <= (byte)OcaParametricEQShape._Max)
                v = (OcaParametricEQShape)tmp;
            else
                v = OcaParametricEQShape._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaParametricEQShape.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaParametricEQShape v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of the types of dynamics functions available from class
    /// OcaDynamics.
    /// </summary>
    public enum OcaDynamicsFunction : byte
    {
        /// <summary>
        /// No dynamic function.
        /// </summary>
        None = 0,
        /// <summary>
        /// Upward compress function (reduce gain when input is above the given
        /// threshold).
        /// </summary>
        Compress = 1,
        /// <summary>
        /// Limit function (compress with a fixed ratio of 10:1 or greater).
        /// </summary>
        Limit = 2,
        /// <summary>
        /// Downward expand function (decrease gain when input is below the given
        /// threshhold).
        /// </summary>
        Expand = 3,
        /// <summary>
        /// Gate function (downward expand with fixed 'infinite' downward expansion
        /// ratio).
        /// </summary>
        Gate = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaDynamicsFunction.
    /// </summary>
    public static class EncodersOcaDynamicsFunction
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaDynamicsFunction.
        /// </summary>
        public static uint OCP1EncodedLength(OcaDynamicsFunction v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaDynamicsFunction. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaDynamicsFunction._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaDynamicsFunction v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaDynamicsFunction._Min && tmp <= (byte)OcaDynamicsFunction._Max)
                v = (OcaDynamicsFunction)tmp;
            else
                v = OcaDynamicsFunction._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaDynamicsFunction.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaDynamicsFunction v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Multifield descriptor for a pilot tone detector element. Deprecated in
    /// OCA 1.5.
    /// </summary>
    public class OcaPilotToneDetectorSpec : OCP1.IDataType
    {

        /// <summary>
        /// Tone level threshold in dB.
        /// </summary>
        public OcaDBr Threshold;

        /// <summary>
        /// Frequency of the measured tone (in Hz).
        /// </summary>
        public System.Single Frequency;

        /// <summary>
        /// Poll interval in milliseconds.
        /// </summary>
        public System.UInt32 PollInterval;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaPilotToneDetectorSpec() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPilotToneDetectorSpec(OcaDBr Threshold, System.Single Frequency, System.UInt32 PollInterval)
        {
            this.Threshold = Threshold;
            this.Frequency = Frequency;
            this.PollInterval = PollInterval;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPilotToneDetectorSpec' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPilotToneDetectorSpec v)
        {
            OcaDBr Threshold;
            System.Single Frequency;
            System.UInt32 PollInterval;
            pos = OcaDBr.OCP1Decode(buffer, pos, out Threshold);
            pos = OCP1.DecodeSingle(buffer, pos, out Frequency);
            pos = OCP1.DecodeUInt32(buffer, pos, out PollInterval);
            v = new OcaPilotToneDetectorSpec(Threshold, Frequency, PollInterval);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPilotToneDetectorSpec' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 16;
        }

        public static uint OCP1EncodedLength(OcaPilotToneDetectorSpec v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = Threshold.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeSingle(buffer, pos, Frequency);
            pos = OCP1.EncodeUInt32(buffer, pos, PollInterval);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPilotToneDetectorSpec v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPilotToneDetectorSpec' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPilotToneDetectorSpec tmp = (OcaPilotToneDetectorSpec)o;

            return ContentComparer.AreEqual(Threshold, tmp.Threshold) && ContentComparer.AreEqual(Frequency, tmp.Frequency) && ContentComparer.AreEqual(PollInterval, tmp.PollInterval);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPilotToneDetectorSpec.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Threshold) ^ ContentComparer.HashCode(Frequency) ^ ContentComparer.HashCode(PollInterval);
        }
    }

    /// <summary>
    /// Enumeration of waveform types that can be used by OCA objects.
    /// </summary>
    public enum OcaWaveformType : byte
    {
        /// <summary>
        /// No signal.
        /// </summary>
        None = 0,
        /// <summary>
        /// Direct current.
        /// </summary>
        DC = 1,
        /// <summary>
        /// Sine wave.
        /// </summary>
        Sine = 2,
        /// <summary>
        /// Square wave.
        /// </summary>
        Square = 3,
        /// <summary>
        /// Impulse waveform.
        /// </summary>
        Impulse = 4,
        /// <summary>
        /// Pink noise waveform.
        /// </summary>
        NoisePink = 5,
        /// <summary>
        /// White noise waveform.
        /// </summary>
        NoiseWhite = 6,
        /// <summary>
        /// Polarity test waveform (asymmetrical).
        /// </summary>
        PolarityTest = 7,
        _Min = 0,
        _Max = 7,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaWaveformType.
    /// </summary>
    public static class EncodersOcaWaveformType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaWaveformType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaWaveformType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaWaveformType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaWaveformType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaWaveformType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaWaveformType._Min && tmp <= (byte)OcaWaveformType._Max)
                v = (OcaWaveformType)tmp;
            else
                v = OcaWaveformType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaWaveformType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaWaveformType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of waveform types that can be used by OCA objects.
    /// </summary>
    public enum OcaSweepType : byte
    {
        /// <summary>
        /// Linear sweep.
        /// </summary>
        Linear = 1,
        /// <summary>
        /// Logarithmic sweep.
        /// </summary>
        Logarithmic = 2,
        /// <summary>
        /// No sweep.
        /// </summary>
        None = 0,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaSweepType.
    /// </summary>
    public static class EncodersOcaSweepType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaSweepType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaSweepType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaSweepType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaSweepType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaSweepType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaSweepType._Min && tmp <= (byte)OcaSweepType._Max)
                v = (OcaSweepType)tmp;
            else
                v = OcaSweepType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaSweepType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaSweepType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Value of OcaTimeSource.TimeDeliveryParameters when
    /// OcaTimeSource.DeliveryMechanism = StreamEndpoint. This datatype shall be
    /// rendered as a JSON object in the parameter record.
    /// </summary>
    public struct OcaTimeDeliveryParameters_StreamEndpoint : OCP1.IDataType
    {

        /// <summary>
        /// ONo of media transport network application object that owns the
        /// endpoint.
        /// </summary>
        public System.UInt32 EndpointOwner;

        /// <summary>
        /// Endpoint index within its owner.
        /// </summary>
        public System.UInt32 EndpointID;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTimeDeliveryParameters_StreamEndpoint(System.UInt32 EndpointOwner, System.UInt32 EndpointID)
        {
            this.EndpointOwner = EndpointOwner;
            this.EndpointID = EndpointID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTimeDeliveryParameters_StreamEndpoint' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTimeDeliveryParameters_StreamEndpoint v)
        {
            System.UInt32 EndpointOwner;
            System.UInt32 EndpointID;
            pos = OCP1.DecodeUInt32(buffer, pos, out EndpointOwner);
            pos = OCP1.DecodeUInt32(buffer, pos, out EndpointID);
            v = new OcaTimeDeliveryParameters_StreamEndpoint(EndpointOwner, EndpointID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTimeDeliveryParameters_StreamEndpoint' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 8;
        }

        public static uint OCP1EncodedLength(OcaTimeDeliveryParameters_StreamEndpoint v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, EndpointOwner);
            pos = OCP1.EncodeUInt32(buffer, pos, EndpointID);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTimeDeliveryParameters_StreamEndpoint v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTimeDeliveryParameters_StreamEndpoint' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTimeDeliveryParameters_StreamEndpoint tmp = (OcaTimeDeliveryParameters_StreamEndpoint)o;

            return ContentComparer.AreEqual(EndpointOwner, tmp.EndpointOwner) && ContentComparer.AreEqual(EndpointID, tmp.EndpointID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTimeDeliveryParameters_StreamEndpoint.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(EndpointOwner) ^ ContentComparer.HashCode(EndpointID);
        }
    }

    /// <summary>
    /// Enum that describes whether a port is for input or output.
    /// </summary>
    public enum OcaIODirection : byte
    {
        /// <summary>
        /// Input port
        /// </summary>
        Input = 1,
        /// <summary>
        /// Output port
        /// </summary>
        Output = 2,
        _Min = 1,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaIODirection.
    /// </summary>
    public static class EncodersOcaIODirection
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaIODirection.
        /// </summary>
        public static uint OCP1EncodedLength(OcaIODirection v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaIODirection. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaIODirection._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaIODirection v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaIODirection._Min && tmp <= (byte)OcaIODirection._Max)
                v = (OcaIODirection)tmp;
            else
                v = OcaIODirection._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaIODirection.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaIODirection v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of units of measure that can be used in OCA classes. Only SI
    /// (base or derived) units are specified, so that internal calculations
    /// will not need to convert. If conversion is needed it should only be done
    /// in user interfaces. The datatype of a reading expressed in one of these
    /// units of measure is FLOAT.
    /// </summary>
    public enum OcaUnitOfMeasure : byte
    {
        /// <summary>
        /// Electric current in Amperes.
        /// </summary>
        Ampere = 4,
        /// <summary>
        /// Temperature in degree Celsius.
        /// </summary>
        DegreeCelsius = 2,
        /// <summary>
        /// Frequency in Hertz.
        /// </summary>
        Hertz = 1,
        /// <summary>
        /// No reading.
        /// </summary>
        None = 0,
        /// <summary>
        /// Resistance, magnitude of reactance, or magnitude of impedance in Ohms.
        /// </summary>
        Ohm = 5,
        /// <summary>
        /// Voltage in Volts.
        /// </summary>
        Volt = 3,
        _Min = 0,
        _Max = 5,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaUnitOfMeasure.
    /// </summary>
    public static class EncodersOcaUnitOfMeasure
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaUnitOfMeasure.
        /// </summary>
        public static uint OCP1EncodedLength(OcaUnitOfMeasure v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaUnitOfMeasure. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaUnitOfMeasure._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaUnitOfMeasure v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaUnitOfMeasure._Min && tmp <= (byte)OcaUnitOfMeasure._Max)
                v = (OcaUnitOfMeasure)tmp;
            else
                v = OcaUnitOfMeasure._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaUnitOfMeasure.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaUnitOfMeasure v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of presentation units that can be used in OCA classes.
    /// Property values of OCA objects are always in SI units (unless explicitly
    /// documented otherwise), but the presentation unit can also be stored to
    /// indicate in which unit the value was presented in a user interface. This
    /// way another controller can also present it in that unit (i.e. doing a
    /// conversion on the controller before presenting it) to keep the user
    /// presentation uniform. Note that the presentation unit may be equal to
    /// the unit of the property (in which case of course no conversion is
    /// needed).
    /// </summary>
    public enum OcaPresentationUnit : byte
    {
        /// <summary>
        /// dB(0.775 VRMS) - voltage relative to 0.775 volts.
        /// </summary>
        dBu = 0,
        /// <summary>
        /// dB(1 VRMS) - voltage relative to 1 volt.
        /// </summary>
        dBV = 1,
        /// <summary>
        /// Voltage in plain volts.
        /// </summary>
        V = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPresentationUnit.
    /// </summary>
    public static class EncodersOcaPresentationUnit
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPresentationUnit.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPresentationUnit v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPresentationUnit. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPresentationUnit._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPresentationUnit v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPresentationUnit._Min && tmp <= (byte)OcaPresentationUnit._Max)
                v = (OcaPresentationUnit)tmp;
            else
                v = OcaPresentationUnit._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPresentationUnit.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPresentationUnit v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// (X,Y) of a Matrix Member. X=column, Y=row. Zero-relative: X=0 is first
    /// column, Y=0 is first row.
    /// </summary>
    public struct OcaMatrixCoordinates : OCP1.IDataType
    {

        /// <summary>
        /// Column index of Matrix Member. First column is numbered zero.
        /// </summary>
        public System.UInt16 X;

        /// <summary>
        /// Row index of Matrix Member. First row is numbered zero.
        /// </summary>
        public System.UInt16 Y;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMatrixCoordinates(System.UInt16 X, System.UInt16 Y)
        {
            this.X = X;
            this.Y = Y;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMatrixCoordinates' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMatrixCoordinates v)
        {
            System.UInt16 X;
            System.UInt16 Y;
            pos = OCP1.DecodeUInt16(buffer, pos, out X);
            pos = OCP1.DecodeUInt16(buffer, pos, out Y);
            v = new OcaMatrixCoordinates(X, Y);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMatrixCoordinates' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 4;
        }

        public static uint OCP1EncodedLength(OcaMatrixCoordinates v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, X);
            pos = OCP1.EncodeUInt16(buffer, pos, Y);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMatrixCoordinates v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMatrixCoordinates' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMatrixCoordinates tmp = (OcaMatrixCoordinates)o;

            return ContentComparer.AreEqual(X, tmp.X) && ContentComparer.AreEqual(Y, tmp.Y);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMatrixCoordinates.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(X) ^ ContentComparer.HashCode(Y);
        }
    }

    /// <summary>
    /// (X,Y) of a Matrix Member. X=column, Y=row. Zero-relative: X=0 is first
    /// column, Y=0 is first row.
    /// </summary>
    public class OcaMatrixCommand : OCP1.IDataType
    {

        /// <summary>
        /// Coordinates of method owner's Matrix Member. First column and first row
        /// are numbered zero.
        /// </summary>
        public OcaMatrixCoordinates Coordinates;

        /// <summary>
        /// ID of the method
        /// </summary>
        public OcaMethodID ID;

        /// <summary>
        /// Command parameters, if any. Format is method-specific.
        /// </summary>
        public System.Byte[][] Parameters;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMatrixCommand() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMatrixCommand(OcaMatrixCoordinates Coordinates, OcaMethodID ID, System.Byte[][] Parameters)
        {
            this.Coordinates = Coordinates;
            this.ID = ID;
            this.Parameters = Parameters;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMatrixCommand' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMatrixCommand v)
        {
            OcaMatrixCoordinates Coordinates;
            OcaMethodID ID;
            System.Byte[][] Parameters;
            pos = OcaMatrixCoordinates.OCP1Decode(buffer, pos, out Coordinates);
            pos = OcaMethodID.OCP1Decode(buffer, pos, out ID);
            pos = OCP1.DecodeArray<System.Byte[]>(buffer, pos, out Parameters, OCP1.DecodeLongBlob);
            v = new OcaMatrixCommand(Coordinates, ID, Parameters);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMatrixCommand' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += 4;
            bytes += OCP1.EncodedLengthArray<System.Byte[]>(Parameters, OCP1.EncodedLengthLongBlob);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaMatrixCommand v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = Coordinates.OCP1Encode(buffer, pos);
            pos = ID.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeArray<System.Byte[]>(buffer, pos, Parameters, OCP1.EncodeLongBlob);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMatrixCommand v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMatrixCommand' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMatrixCommand tmp = (OcaMatrixCommand)o;

            return ContentComparer.AreEqual(Coordinates, tmp.Coordinates) && ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(Parameters, tmp.Parameters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMatrixCommand.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Coordinates) ^ ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(Parameters);
        }
    }

    /// <summary>
    /// Enumeration of the types of level detector characteristics. Used in
    /// dynamics classes and for sensors.
    /// </summary>
    public enum OcaLevelDetectionLaw : byte
    {
        /// <summary>
        /// No detection (i.e. never trigger)
        /// </summary>
        None = 0,
        /// <summary>
        /// Detect RMS value.
        /// </summary>
        RMS = 1,
        /// <summary>
        /// Detect peak value.
        /// </summary>
        Peak = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaLevelDetectionLaw.
    /// </summary>
    public static class EncodersOcaLevelDetectionLaw
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaLevelDetectionLaw.
        /// </summary>
        public static uint OCP1EncodedLength(OcaLevelDetectionLaw v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaLevelDetectionLaw. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaLevelDetectionLaw._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaLevelDetectionLaw v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaLevelDetectionLaw._Min && tmp <= (byte)OcaLevelDetectionLaw._Max)
                v = (OcaLevelDetectionLaw)tmp;
            else
                v = OcaLevelDetectionLaw._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaLevelDetectionLaw.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaLevelDetectionLaw v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enum that describes whether an OcaSensor's current reading value can be
    /// trusted, and if not, why not.
    /// </summary>
    public enum OcaSensorReadingState : byte
    {
        /// <summary>
        /// Cannot determine validity of reading, or this feature is not
        /// implemented.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Sensor reading is valid.
        /// </summary>
        Valid = 1,
        /// <summary>
        /// Sensor is underrange, reading is not valid.
        /// </summary>
        Underrange = 2,
        /// <summary>
        /// Sensor is overrange, reading is not valid.
        /// </summary>
        Overrange = 3,
        /// <summary>
        /// Sensor is in an error state, reading is not valid.
        /// </summary>
        Error = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaSensorReadingState.
    /// </summary>
    public static class EncodersOcaSensorReadingState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaSensorReadingState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaSensorReadingState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaSensorReadingState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaSensorReadingState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaSensorReadingState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaSensorReadingState._Min && tmp <= (byte)OcaSensorReadingState._Max)
                v = (OcaSensorReadingState)tmp;
            else
                v = OcaSensorReadingState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaSensorReadingState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaSensorReadingState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of level meter laws.
    /// </summary>
    public enum OcaLevelMeterLaw : byte
    {
        /// <summary>
        /// Generic VU-style meter, characteristics defined by device.
        /// </summary>
        VU = 1,
        /// <summary>
        /// Classic VU meter per ANSI C16.5-1942, British Standard BS 6840, and IEC
        /// 60268-17.
        /// </summary>
        StandardVU = 2,
        /// <summary>
        /// IEC 60268-10 Peak Programme Meter, type I (Germany).
        /// </summary>
        PPM1 = 3,
        /// <summary>
        /// IEC 60268-10 Peak Programme Meter, type II (BBC).
        /// </summary>
        PPM2 = 4,
        /// <summary>
        /// Loudness meter as defined by ITU BS1770.
        /// </summary>
        LKFS = 5,
        /// <summary>
        /// Simple RMS meter
        /// </summary>
        RMS = 6,
        /// <summary>
        /// Simple peak meter
        /// </summary>
        Peak = 7,
        /// <summary>
        /// Proprietery classes shall add values of this value or greater. Values 0
        /// to 127 are reserved.
        /// </summary>
        ProprietaryValueBase = 128,
        _Min = 1,
        _Max = 128,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaLevelMeterLaw.
    /// </summary>
    public static class EncodersOcaLevelMeterLaw
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaLevelMeterLaw.
        /// </summary>
        public static uint OCP1EncodedLength(OcaLevelMeterLaw v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaLevelMeterLaw. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaLevelMeterLaw._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaLevelMeterLaw v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaLevelMeterLaw._Min && tmp <= (byte)OcaLevelMeterLaw._Max)
                v = (OcaLevelMeterLaw)tmp;
            else
                v = OcaLevelMeterLaw._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaLevelMeterLaw.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaLevelMeterLaw v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Types of sampling rate converters
    /// </summary>
    public enum OcaSamplingRateConverterType : byte
    {
        /// <summary>
        /// No sampling rate converter
        /// </summary>
        None = 0,
        /// <summary>
        /// Synchronous sampling rate converter
        /// </summary>
        Synchronous = 1,
        /// <summary>
        /// Asynchronous sampling rate converter
        /// </summary>
        Asynchronous = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaSamplingRateConverterType.
    /// </summary>
    public static class EncodersOcaSamplingRateConverterType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaSamplingRateConverterType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaSamplingRateConverterType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaSamplingRateConverterType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaSamplingRateConverterType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaSamplingRateConverterType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaSamplingRateConverterType._Min && tmp <= (byte)OcaSamplingRateConverterType._Max)
                v = (OcaSamplingRateConverterType)tmp;
            else
                v = OcaSamplingRateConverterType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaSamplingRateConverterType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaSamplingRateConverterType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Port clock map entry that describes the clocking and sample-rate
    /// conversion (if any) of an OcaPort.
    /// </summary>
    public struct OcaPortClockMapEntry : OCP1.IDataType
    {

        /// <summary>
        /// Object number of the OcaMediaClock3 object that clocks this port.
        /// </summary>
        public System.UInt32 ClockONo;

        /// <summary>
        /// Sampling Rate Converter (SRC) type - none, asynchronous, synchronous.
        /// </summary>
        public OcaSamplingRateConverterType SRCType;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPortClockMapEntry(System.UInt32 ClockONo, OcaSamplingRateConverterType SRCType)
        {
            this.ClockONo = ClockONo;
            this.SRCType = SRCType;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPortClockMapEntry' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPortClockMapEntry v)
        {
            System.UInt32 ClockONo;
            OcaSamplingRateConverterType SRCType;
            pos = OCP1.DecodeUInt32(buffer, pos, out ClockONo);
            pos = EncodersOcaSamplingRateConverterType.OCP1Decode(buffer, pos, out SRCType);
            v = new OcaPortClockMapEntry(ClockONo, SRCType);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPortClockMapEntry' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 5;
        }

        public static uint OCP1EncodedLength(OcaPortClockMapEntry v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ClockONo);
            pos = EncodersOcaSamplingRateConverterType.OCP1Encode(buffer, pos, SRCType);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPortClockMapEntry v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPortClockMapEntry' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPortClockMapEntry tmp = (OcaPortClockMapEntry)o;

            return ContentComparer.AreEqual(ClockONo, tmp.ClockONo) && ContentComparer.AreEqual(SRCType, tmp.SRCType);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPortClockMapEntry.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ClockONo) ^ ContentComparer.HashCode(SRCType);
        }
    }

    /// <summary>
    /// Representation of an OCA (input or output) port that is used in the
    /// signal path representation of an OCA device.
    /// </summary>
    public struct OcaPortIdentification : OCP1.IDataType
    {

        /// <summary>
        /// ONo of object that owns the port.
        /// </summary>
        public System.UInt32 Owner;

        /// <summary>
        /// ID of the port. ID={mode,index}; mode is input or output.
        /// </summary>
        public OcaPortID ID;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPortIdentification(System.UInt32 Owner, OcaPortID ID)
        {
            this.Owner = Owner;
            this.ID = ID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPortIdentification' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPortIdentification v)
        {
            System.UInt32 Owner;
            OcaPortID ID;
            pos = OCP1.DecodeUInt32(buffer, pos, out Owner);
            pos = OcaPortID.OCP1Decode(buffer, pos, out ID);
            v = new OcaPortIdentification(Owner, ID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPortIdentification' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 7;
        }

        public static uint OCP1EncodedLength(OcaPortIdentification v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, Owner);
            pos = ID.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPortIdentification v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPortIdentification' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPortIdentification tmp = (OcaPortIdentification)o;

            return ContentComparer.AreEqual(Owner, tmp.Owner) && ContentComparer.AreEqual(ID, tmp.ID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPortIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Owner) ^ ContentComparer.HashCode(ID);
        }
    }

    /// <summary>
    /// Describes an object that is a member of a block.
    /// </summary>
    public class OcaBlockMember : OCP1.IDataType
    {

        /// <summary>
        /// Object identification of a block member.
        /// </summary>
        public OcaObjectIdentification MemberObjectIdentification;

        /// <summary>
        /// Object number of a the block that contains the member.
        /// </summary>
        public System.UInt32 ContainerObjectNumber;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaBlockMember() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaBlockMember(OcaObjectIdentification MemberObjectIdentification, System.UInt32 ContainerObjectNumber)
        {
            this.MemberObjectIdentification = MemberObjectIdentification;
            this.ContainerObjectNumber = ContainerObjectNumber;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaBlockMember' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaBlockMember v)
        {
            OcaObjectIdentification MemberObjectIdentification;
            System.UInt32 ContainerObjectNumber;
            pos = OcaObjectIdentification.OCP1Decode(buffer, pos, out MemberObjectIdentification);
            pos = OCP1.DecodeUInt32(buffer, pos, out ContainerObjectNumber);
            v = new OcaBlockMember(MemberObjectIdentification, ContainerObjectNumber);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaBlockMember' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += MemberObjectIdentification.OCP1EncodedLength();
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaBlockMember v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = MemberObjectIdentification.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeUInt32(buffer, pos, ContainerObjectNumber);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaBlockMember v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaBlockMember' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaBlockMember tmp = (OcaBlockMember)o;

            return ContentComparer.AreEqual(MemberObjectIdentification, tmp.MemberObjectIdentification) && ContentComparer.AreEqual(ContainerObjectNumber, tmp.ContainerObjectNumber);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaBlockMember.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(MemberObjectIdentification) ^ ContentComparer.HashCode(ContainerObjectNumber);
        }
    }

    /// <summary>
    /// Representation of an OCA (input or output) port that is used in the
    /// signal path representation of an OCA device.
    /// </summary>
    public class OcaPort : OCP1.IDataType
    {

        /// <summary>
        /// Object number of the object that owns the port.
        /// </summary>
        public System.UInt32 Owner;

        /// <summary>
        /// ID of the port.
        /// </summary>
        public OcaPortID ID;

        /// <summary>
        /// Role of the port in the containing object. Values beginning with "oca"
        /// in any character case are reserved for AES use.
        /// </summary>
        public System.String Role;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaPort() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPort(System.UInt32 Owner, OcaPortID ID, System.String Role)
        {
            this.Owner = Owner;
            this.ID = ID;
            this.Role = Role;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPort' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPort v)
        {
            System.UInt32 Owner;
            OcaPortID ID;
            System.String Role;
            pos = OCP1.DecodeUInt32(buffer, pos, out Owner);
            pos = OcaPortID.OCP1Decode(buffer, pos, out ID);
            pos = OCP1.DecodeString(buffer, pos, out Role);
            v = new OcaPort(Owner, ID, Role);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaPort' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += 3;
            bytes += OCP1.EncodedLengthString(Role);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaPort v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, Owner);
            pos = ID.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeString(buffer, pos, Role);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaPort v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaPort' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaPort tmp = (OcaPort)o;

            return ContentComparer.AreEqual(Owner, tmp.Owner) && ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(Role, tmp.Role);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPort.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Owner) ^ ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(Role);
        }
    }

    /// <summary>
    /// Signal path between two OcaPorts in the same device.
    /// </summary>
    public class OcaSignalPath : OCP1.IDataType
    {

        /// <summary>
        /// Output port. Signal originates here.
        /// </summary>
        public OcaPort OutputPort;

        /// <summary>
        /// Input port. Signal is received here.
        /// </summary>
        public OcaPort InputPort;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaSignalPath() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaSignalPath(OcaPort OutputPort, OcaPort InputPort)
        {
            this.OutputPort = OutputPort;
            this.InputPort = InputPort;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaSignalPath' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaSignalPath v)
        {
            OcaPort OutputPort;
            OcaPort InputPort;
            pos = OcaPort.OCP1Decode(buffer, pos, out OutputPort);
            pos = OcaPort.OCP1Decode(buffer, pos, out InputPort);
            v = new OcaSignalPath(OutputPort, InputPort);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaSignalPath' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OutputPort.OCP1EncodedLength();
            bytes += InputPort.OCP1EncodedLength();
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaSignalPath v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OutputPort.OCP1Encode(buffer, pos);
            pos = InputPort.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaSignalPath v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaSignalPath' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaSignalPath tmp = (OcaSignalPath)o;

            return ContentComparer.AreEqual(OutputPort, tmp.OutputPort) && ContentComparer.AreEqual(InputPort, tmp.InputPort);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaSignalPath.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(OutputPort) ^ ContentComparer.HashCode(InputPort);
        }
    }

    /// <summary>
    /// Describes proto-member of a block factory. Deprecated in v3.
    /// </summary>
    public struct OcaProtoMember : OCP1.IDataType
    {

        /// <summary>
        /// Describes prototype of member
        /// </summary>
        public System.UInt32 ProtoMemberPOno;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoMember(System.UInt32 ProtoMemberPOno)
        {
            this.ProtoMemberPOno = ProtoMemberPOno;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoMember' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoMember v)
        {
            System.UInt32 ProtoMemberPOno;
            pos = OCP1.DecodeUInt32(buffer, pos, out ProtoMemberPOno);
            v = new OcaProtoMember(ProtoMemberPOno);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProtoMember' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 4;
        }

        public static uint OCP1EncodedLength(OcaProtoMember v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ProtoMemberPOno);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProtoMember v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProtoMember' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProtoMember tmp = (OcaProtoMember)o;

            return ContentComparer.AreEqual(ProtoMemberPOno, tmp.ProtoMemberPOno);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoMember.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ProtoMemberPOno);
        }
    }

    /// <summary>
    /// Prototype object identification. Composite of prototype object number
    /// and prototype object's class identification.
    /// </summary>
    public class OcaProtoObjectIdentification : OCP1.IDataType
    {

        /// <summary>
        /// Prototype object number of referenced prototype object.
        /// </summary>
        public System.UInt32 POno;

        /// <summary>
        /// Class identification of referenced object.
        /// </summary>
        public OcaClassIdentification ClassIdentification;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProtoObjectIdentification() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoObjectIdentification(System.UInt32 POno, OcaClassIdentification ClassIdentification)
        {
            this.POno = POno;
            this.ClassIdentification = ClassIdentification;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoObjectIdentification' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoObjectIdentification v)
        {
            System.UInt32 POno;
            OcaClassIdentification ClassIdentification;
            pos = OCP1.DecodeUInt32(buffer, pos, out POno);
            pos = OcaClassIdentification.OCP1Decode(buffer, pos, out ClassIdentification);
            v = new OcaProtoObjectIdentification(POno, ClassIdentification);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProtoObjectIdentification' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += ClassIdentification.OCP1EncodedLength();
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaProtoObjectIdentification v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, POno);
            pos = ClassIdentification.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProtoObjectIdentification v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProtoObjectIdentification' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProtoObjectIdentification tmp = (OcaProtoObjectIdentification)o;

            return ContentComparer.AreEqual(POno, tmp.POno) && ContentComparer.AreEqual(ClassIdentification, tmp.ClassIdentification);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoObjectIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(POno) ^ ContentComparer.HashCode(ClassIdentification);
        }
    }

    /// <summary>
    /// Unique identifier of prototype input or output port within a block
    /// factory. Prototype port numbers are ordinals starting at 1, and there
    /// are separate numbering spaces for input and output ports. Deprecated in
    /// AES70-2022, replaced by OcaPortID, which is identical.
    /// </summary>
    public struct OcaProtoPortID : OCP1.IDataType
    {

        /// <summary>
        /// Enum that indicates whether the prototype port is an for input or
        /// output.
        /// </summary>
        public OcaIODirection Direction;

        /// <summary>
        /// Number of the proto port within input or output group. 1-based.
        /// </summary>
        public System.UInt16 Index;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoPortID(OcaIODirection Direction, System.UInt16 Index)
        {
            this.Direction = Direction;
            this.Index = Index;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoPortID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoPortID v)
        {
            OcaIODirection Direction;
            System.UInt16 Index;
            pos = EncodersOcaIODirection.OCP1Decode(buffer, pos, out Direction);
            pos = OCP1.DecodeUInt16(buffer, pos, out Index);
            v = new OcaProtoPortID(Direction, Index);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProtoPortID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 3;
        }

        public static uint OCP1EncodedLength(OcaProtoPortID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaIODirection.OCP1Encode(buffer, pos, Direction);
            pos = OCP1.EncodeUInt16(buffer, pos, Index);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProtoPortID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProtoPortID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProtoPortID tmp = (OcaProtoPortID)o;

            return ContentComparer.AreEqual(Direction, tmp.Direction) && ContentComparer.AreEqual(Index, tmp.Index);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoPortID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Direction) ^ ContentComparer.HashCode(Index);
        }
    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>
    public class OcaProtoPort : OCP1.IDataType
    {

        /// <summary>
        /// Prototype object number of the prototype member that owns the prototype
        /// port. The value of 0 (zero) is special, and refers to the block itself,
        /// rather than to any of its members.
        /// </summary>
        public System.UInt32 Owner;

        /// <summary>
        /// ID of the prototype port.
        /// </summary>
        public OcaPortID ProtoID;

        /// <summary>
        /// Name of the prototype port.
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProtoPort() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoPort(System.UInt32 Owner, OcaPortID ProtoID, System.String Name)
        {
            this.Owner = Owner;
            this.ProtoID = ProtoID;
            this.Name = Name;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoPort' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoPort v)
        {
            System.UInt32 Owner;
            OcaPortID ProtoID;
            System.String Name;
            pos = OCP1.DecodeUInt32(buffer, pos, out Owner);
            pos = OcaPortID.OCP1Decode(buffer, pos, out ProtoID);
            pos = OCP1.DecodeString(buffer, pos, out Name);
            v = new OcaProtoPort(Owner, ProtoID, Name);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProtoPort' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += 3;
            bytes += OCP1.EncodedLengthString(Name);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaProtoPort v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, Owner);
            pos = ProtoID.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeString(buffer, pos, Name);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProtoPort v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProtoPort' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProtoPort tmp = (OcaProtoPort)o;

            return ContentComparer.AreEqual(Owner, tmp.Owner) && ContentComparer.AreEqual(ProtoID, tmp.ProtoID) && ContentComparer.AreEqual(Name, tmp.Name);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoPort.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Owner) ^ ContentComparer.HashCode(ProtoID) ^ ContentComparer.HashCode(Name);
        }
    }

    /// <summary>
    /// Entry describing the clocking and sampling rate conversion (if any) of
    /// an OcaPort. Stored in the ProtoPortClockMap property of
    /// OcaBlockFactoryAgent.
    /// </summary>
    public class OcaProtoPortClockMapEntry : OCP1.IDataType
    {

        /// <summary>
        /// Object number of the OcaMediaClock3 object that clocks this Port. Value
        /// is either a prototype ONo or a regular ONo.
        /// </summary>
        public OneOf.OneOf<System.UInt32, System.UInt32> ClockONo;

        /// <summary>
        /// Sampling rate converter type - none, asynchronous, synchronous.
        /// </summary>
        public OcaSamplingRateConverterType SRCType;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProtoPortClockMapEntry() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoPortClockMapEntry(OneOf.OneOf<System.UInt32, System.UInt32> ClockONo, OcaSamplingRateConverterType SRCType)
        {
            this.ClockONo = ClockONo;
            this.SRCType = SRCType;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoPortClockMapEntry' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoPortClockMapEntry v)
        {
            OneOf.OneOf<System.UInt32, System.UInt32> ClockONo;
            OcaSamplingRateConverterType SRCType;
            pos = OCP1.DecodeVariant<System.UInt32, System.UInt32>(buffer, pos, out ClockONo, OCP1.DecodeUInt32, OCP1.DecodeUInt32);
            pos = EncodersOcaSamplingRateConverterType.OCP1Decode(buffer, pos, out SRCType);
            v = new OcaProtoPortClockMapEntry(ClockONo, SRCType);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProtoPortClockMapEntry' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthVariant<System.UInt32, System.UInt32>(ClockONo, OCP1.EncodedLengthUInt32, OCP1.EncodedLengthUInt32);
            bytes += 1;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaProtoPortClockMapEntry v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeVariant<System.UInt32, System.UInt32>(buffer, pos, ClockONo, OCP1.EncodeUInt32, OCP1.EncodeUInt32);
            pos = EncodersOcaSamplingRateConverterType.OCP1Encode(buffer, pos, SRCType);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProtoPortClockMapEntry v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProtoPortClockMapEntry' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProtoPortClockMapEntry tmp = (OcaProtoPortClockMapEntry)o;

            return ContentComparer.AreEqual(ClockONo, tmp.ClockONo) && ContentComparer.AreEqual(SRCType, tmp.SRCType);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoPortClockMapEntry.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ClockONo) ^ ContentComparer.HashCode(SRCType);
        }
    }

    /// <summary>
    /// Prototype signal path between two prototype member ports in a factory.
    /// </summary>
    public class OcaProtoSignalPath : OCP1.IDataType
    {

        /// <summary>
        /// Output port (i.e. signal source) of the prototype signal path.
        /// </summary>
        public OcaProtoPort OutputProtoPort;

        /// <summary>
        /// Input prototype port (i.e. signal destination port) of the prototype
        /// signal path.
        /// </summary>
        public OcaProtoPort InputProtoPort;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProtoSignalPath() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoSignalPath(OcaProtoPort OutputProtoPort, OcaProtoPort InputProtoPort)
        {
            this.OutputProtoPort = OutputProtoPort;
            this.InputProtoPort = InputProtoPort;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoSignalPath' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoSignalPath v)
        {
            OcaProtoPort OutputProtoPort;
            OcaProtoPort InputProtoPort;
            pos = OcaProtoPort.OCP1Decode(buffer, pos, out OutputProtoPort);
            pos = OcaProtoPort.OCP1Decode(buffer, pos, out InputProtoPort);
            v = new OcaProtoSignalPath(OutputProtoPort, InputProtoPort);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProtoSignalPath' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OutputProtoPort.OCP1EncodedLength();
            bytes += InputProtoPort.OCP1EncodedLength();
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaProtoSignalPath v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OutputProtoPort.OCP1Encode(buffer, pos);
            pos = InputProtoPort.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaProtoSignalPath v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaProtoSignalPath' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaProtoSignalPath tmp = (OcaProtoSignalPath)o;

            return ContentComparer.AreEqual(OutputProtoPort, tmp.OutputProtoPort) && ContentComparer.AreEqual(InputProtoPort, tmp.InputProtoPort);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoSignalPath.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(OutputProtoPort) ^ ContentComparer.HashCode(InputProtoPort);
        }
    }

    /// <summary>
    /// Result of object search via the Find...() methods of OcaBlock. Dynamic
    /// format, form used depends on type of search and options. The FieldMap
    /// parameter of the Find...() methods specifies which optional fields
    /// should be returned as nonnull. Deprecated in OCA 1.5, replaced by
    /// OcaMemberSearchResult.
    /// </summary>
    public class OcaObjectSearchResult : OCP1.IDataType
    {

        /// <summary>
        /// ONo of object found
        /// </summary>
        public System.UInt32 ONo;

        /// <summary>
        /// Class identification (class ID + class version) of object found
        /// </summary>
        public OcaClassIdentification ClassIdentification;

        /// <summary>
        /// Chain of ONos leading from root to this object's container
        /// </summary>
        public System.UInt32[] ContainerPath;

        /// <summary>
        /// Object role in device
        /// </summary>
        public System.String Role;

        /// <summary>
        /// Object user-specified label
        /// </summary>
        public System.String Label;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaObjectSearchResult() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaObjectSearchResult(System.UInt32 ONo, OcaClassIdentification ClassIdentification, System.UInt32[] ContainerPath, System.String Role, System.String Label)
        {
            this.ONo = ONo;
            this.ClassIdentification = ClassIdentification;
            this.ContainerPath = ContainerPath;
            this.Role = Role;
            this.Label = Label;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaObjectSearchResult' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaObjectSearchResult v)
        {
            System.UInt32 ONo;
            OcaClassIdentification ClassIdentification;
            System.UInt32[] ContainerPath;
            System.String Role;
            System.String Label;
            pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
            pos = OcaClassIdentification.OCP1Decode(buffer, pos, out ClassIdentification);
            pos = OCP1.DecodeArray<System.UInt32>(buffer, pos, out ContainerPath, OCP1.DecodeUInt32);
            pos = OCP1.DecodeString(buffer, pos, out Role);
            pos = OCP1.DecodeString(buffer, pos, out Label);
            v = new OcaObjectSearchResult(ONo, ClassIdentification, ContainerPath, Role, Label);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaObjectSearchResult' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += ClassIdentification.OCP1EncodedLength();
            bytes += OCP1.EncodedLengthArray<System.UInt32>(ContainerPath, OCP1.EncodedLengthUInt32);
            bytes += OCP1.EncodedLengthString(Role);
            bytes += OCP1.EncodedLengthString(Label);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaObjectSearchResult v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ONo);
            pos = ClassIdentification.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeArray<System.UInt32>(buffer, pos, ContainerPath, OCP1.EncodeUInt32);
            pos = OCP1.EncodeString(buffer, pos, Role);
            pos = OCP1.EncodeString(buffer, pos, Label);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaObjectSearchResult v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaObjectSearchResult' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaObjectSearchResult tmp = (OcaObjectSearchResult)o;

            return ContentComparer.AreEqual(ONo, tmp.ONo) && ContentComparer.AreEqual(ClassIdentification, tmp.ClassIdentification) && ContentComparer.AreEqual(ContainerPath, tmp.ContainerPath) && ContentComparer.AreEqual(Role, tmp.Role) && ContentComparer.AreEqual(Label, tmp.Label);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaObjectSearchResult.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ONo) ^ ContentComparer.HashCode(ClassIdentification) ^ ContentComparer.HashCode(ContainerPath) ^ ContentComparer.HashCode(Role) ^ ContentComparer.HashCode(Label);
        }
    }

    /// <summary>
    /// Bitset that describes the contents of an OcaObjectSearchResult. In OCA
    /// 1.5, replaced by OcaActionObjectSearchResultFlags.
    /// </summary>
    public class OcaObjectSearchResultFlags : OcaBitSet16
    {
        public OcaObjectSearchResultFlags() : base()
        {
        }

        public OcaObjectSearchResultFlags(ushort data) : base(data)
        {
        }

        /// <summary>
        /// Return object number
        /// </summary>
        public bool ONo
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// Return class identification
        /// </summary>
        public bool ClassIdentification
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// Return container path
        /// </summary>
        public bool ContainerPath
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }

        /// <summary>
        /// Return role
        /// </summary>
        public bool Role
        {
            get
            {
                return this[3];
            }
            set
            {
                this[3] = value;
            }
        }

        /// <summary>
        /// Return label
        /// </summary>
        public bool Label
        {
            get
            {
                return this[4];
            }
            set
            {
                this[4] = value;
            }
        }
    }

    /// <summary>
    /// Describes a Group in a Grouper. Deprecated in AES70-2024.
    /// </summary>
    public class OcaGrouperGroup : OCP1.IDataType
    {

        /// <summary>
        /// Index of Group in Grouper
        /// </summary>
        public System.UInt16 Index;

        /// <summary>
        /// Name of Group
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Object Number of the Group's Proxy. The Proxy's class shall be the same
        /// as the Grouper's Citizen Class.
        /// </summary>
        public System.UInt32 ProxyONo;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaGrouperGroup() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaGrouperGroup(System.UInt16 Index, System.String Name, System.UInt32 ProxyONo)
        {
            this.Index = Index;
            this.Name = Name;
            this.ProxyONo = ProxyONo;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaGrouperGroup' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaGrouperGroup v)
        {
            System.UInt16 Index;
            System.String Name;
            System.UInt32 ProxyONo;
            pos = OCP1.DecodeUInt16(buffer, pos, out Index);
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OCP1.DecodeUInt32(buffer, pos, out ProxyONo);
            v = new OcaGrouperGroup(Index, Name, ProxyONo);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaGrouperGroup' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += OCP1.EncodedLengthString(Name);
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaGrouperGroup v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, Index);
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = OCP1.EncodeUInt32(buffer, pos, ProxyONo);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaGrouperGroup v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaGrouperGroup' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaGrouperGroup tmp = (OcaGrouperGroup)o;

            return ContentComparer.AreEqual(Index, tmp.Index) && ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(ProxyONo, tmp.ProxyONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGrouperGroup.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Index) ^ ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(ProxyONo);
        }
    }

    /// <summary>
    /// Describes a Citizen of a Grouper. Refers to a specific Worker object
    /// somewhere in the media network. Deprecated in AES70-2024.
    /// </summary>
    public class OcaGrouperCitizen : OCP1.IDataType
    {

        /// <summary>
        /// Index of Citizen in Grouper
        /// </summary>
        public System.UInt16 Index;

        /// <summary>
        /// Object Path (= hostname + Object Number) of the Worker object that is
        /// the Citizen of the Grouper.
        /// </summary>
        public OcaOPath ObjectPath;

        /// <summary>
        /// True if and only if connection from Grouper to Citizen is healthy.
        /// </summary>
        public System.Boolean Online;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaGrouperCitizen() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaGrouperCitizen(System.UInt16 Index, OcaOPath ObjectPath, System.Boolean Online)
        {
            this.Index = Index;
            this.ObjectPath = ObjectPath;
            this.Online = Online;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaGrouperCitizen' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaGrouperCitizen v)
        {
            System.UInt16 Index;
            OcaOPath ObjectPath;
            System.Boolean Online;
            pos = OCP1.DecodeUInt16(buffer, pos, out Index);
            pos = OcaOPath.OCP1Decode(buffer, pos, out ObjectPath);
            pos = OCP1.DecodeBoolean(buffer, pos, out Online);
            v = new OcaGrouperCitizen(Index, ObjectPath, Online);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaGrouperCitizen' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += ObjectPath.OCP1EncodedLength();
            bytes += 1;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaGrouperCitizen v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, Index);
            pos = ObjectPath.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeBoolean(buffer, pos, Online);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaGrouperCitizen v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaGrouperCitizen' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaGrouperCitizen tmp = (OcaGrouperCitizen)o;

            return ContentComparer.AreEqual(Index, tmp.Index) && ContentComparer.AreEqual(ObjectPath, tmp.ObjectPath) && ContentComparer.AreEqual(Online, tmp.Online);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGrouperCitizen.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Index) ^ ContentComparer.HashCode(ObjectPath) ^ ContentComparer.HashCode(Online);
        }
    }

    /// <summary>
    /// Describes the Enrollment of a Citizen in a Group. Deprecated in
    /// AES70-2024.
    /// </summary>
    public struct OcaGrouperEnrollment : OCP1.IDataType
    {

        /// <summary>
        /// Index of Group in which the given Citizen identified is enrolled.
        /// </summary>
        public System.UInt16 GroupIndex;

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public System.UInt16 CitizenIndex;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaGrouperEnrollment(System.UInt16 GroupIndex, System.UInt16 CitizenIndex)
        {
            this.GroupIndex = GroupIndex;
            this.CitizenIndex = CitizenIndex;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaGrouperEnrollment' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaGrouperEnrollment v)
        {
            System.UInt16 GroupIndex;
            System.UInt16 CitizenIndex;
            pos = OCP1.DecodeUInt16(buffer, pos, out GroupIndex);
            pos = OCP1.DecodeUInt16(buffer, pos, out CitizenIndex);
            v = new OcaGrouperEnrollment(GroupIndex, CitizenIndex);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaGrouperEnrollment' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 4;
        }

        public static uint OCP1EncodedLength(OcaGrouperEnrollment v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, GroupIndex);
            pos = OCP1.EncodeUInt16(buffer, pos, CitizenIndex);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaGrouperEnrollment v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaGrouperEnrollment' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaGrouperEnrollment tmp = (OcaGrouperEnrollment)o;

            return ContentComparer.AreEqual(GroupIndex, tmp.GroupIndex) && ContentComparer.AreEqual(CitizenIndex, tmp.CitizenIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGrouperEnrollment.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(GroupIndex) ^ ContentComparer.HashCode(CitizenIndex);
        }
    }

    /// <summary>
    /// Select mode of OcaGrouper: hierarchical or peer-to-peer. Deprecated in
    /// AES70-2024.
    /// </summary>
    public enum OcaGrouperMode : byte
    {
        /// <summary>
        /// OcaGrouper is in hierarchical mode.
        /// </summary>
        Hierarchical = 1,
        /// <summary>
        /// OcaGrouper is in peer-to-peer mode.
        /// </summary>
        PeerToPeer = 2,
        _Min = 1,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaGrouperMode.
    /// </summary>
    public static class EncodersOcaGrouperMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaGrouperMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaGrouperMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaGrouperMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaGrouperMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaGrouperMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaGrouperMode._Min && tmp <= (byte)OcaGrouperMode._Max)
                v = (OcaGrouperMode)tmp;
            else
                v = OcaGrouperMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaGrouperMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaGrouperMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// State of observer
    /// </summary>
    public enum OcaObserverState : byte
    {
        /// <summary>
        /// Observer is not triggered.
        /// </summary>
        NotTriggered = 0,
        /// <summary>
        /// Observer is triggered.
        /// </summary>
        Triggered = 1,
        _Min = 0,
        _Max = 1,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaObserverState.
    /// </summary>
    public static class EncodersOcaObserverState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaObserverState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaObserverState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaObserverState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaObserverState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaObserverState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaObserverState._Min && tmp <= (byte)OcaObserverState._Max)
                v = (OcaObserverState)tmp;
            else
                v = OcaObserverState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaObserverState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaObserverState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enumeration of relational operators that can be used in OCA classes.
    /// </summary>
    public enum OcaRelationalOperator : byte
    {
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        None = 0,
        /// <summary>
        /// The equality (==) operator.
        /// </summary>
        Equality = 1,
        /// <summary>
        /// The inequality (!=) operator.
        /// </summary>
        Inequality = 2,
        /// <summary>
        /// The greater than (&gt;) operator.
        /// </summary>
        GreaterThan = 3,
        /// <summary>
        /// The greater than or equal (&gt;=) operator.
        /// </summary>
        GreaterThanOrEqual = 4,
        /// <summary>
        /// The less than (&lt;) operator
        /// </summary>
        LessThan = 5,
        /// <summary>
        /// The less than or equal (&lt;=) operator.
        /// </summary>
        LessThanOrEqual = 6,
        _Min = 0,
        _Max = 6,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaRelationalOperator.
    /// </summary>
    public static class EncodersOcaRelationalOperator
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaRelationalOperator.
        /// </summary>
        public static uint OCP1EncodedLength(OcaRelationalOperator v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaRelationalOperator. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaRelationalOperator._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaRelationalOperator v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaRelationalOperator._Min && tmp <= (byte)OcaRelationalOperator._Max)
                v = (OcaRelationalOperator)tmp;
            else
                v = OcaRelationalOperator._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaRelationalOperator.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaRelationalOperator v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Construction parameter. Defines the value of a property that will be set
    /// at object construction time.
    /// </summary>
    public class OcaConstructionParameter : OCP1.IDataType
    {

        /// <summary>
        /// Property ID.
        /// </summary>
        public OcaPropertyID ID;

        /// <summary>
        /// Property value.
        /// </summary>
        public System.Byte[] Value;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaConstructionParameter() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaConstructionParameter(OcaPropertyID ID, System.Byte[] Value)
        {
            this.ID = ID;
            this.Value = Value;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaConstructionParameter' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaConstructionParameter v)
        {
            OcaPropertyID ID;
            System.Byte[] Value;
            pos = OcaPropertyID.OCP1Decode(buffer, pos, out ID);
            pos = OCP1.DecodeBlob(buffer, pos, out Value);
            v = new OcaConstructionParameter(ID, Value);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaConstructionParameter' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += OCP1.EncodedLengthBlob(Value);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaConstructionParameter v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = ID.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeBlob(buffer, pos, Value);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaConstructionParameter v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaConstructionParameter' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaConstructionParameter tmp = (OcaConstructionParameter)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(Value, tmp.Value);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaConstructionParameter.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(Value);
        }
    }

    /// <summary>
    /// Type of power supply.
    /// </summary>
    public enum OcaPowerSupplyType : byte
    {
        /// <summary>
        /// No power supply.
        /// </summary>
        None = 0,
        /// <summary>
        /// Mains-powered power supply.
        /// </summary>
        Mains = 1,
        /// <summary>
        /// Battery power supply.
        /// </summary>
        Battery = 2,
        /// <summary>
        /// Phantom power supply. Includes Power-over-Ethernet supplies.
        /// </summary>
        Phantom = 3,
        /// <summary>
        /// Solar power supply
        /// </summary>
        Solar = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPowerSupplyType.
    /// </summary>
    public static class EncodersOcaPowerSupplyType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPowerSupplyType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPowerSupplyType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPowerSupplyType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPowerSupplyType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPowerSupplyType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPowerSupplyType._Min && tmp <= (byte)OcaPowerSupplyType._Max)
                v = (OcaPowerSupplyType)tmp;
            else
                v = OcaPowerSupplyType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPowerSupplyType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPowerSupplyType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Physical location of a device power supply.
    /// </summary>
    public enum OcaPowerSupplyLocation : byte
    {
        /// <summary>
        /// Unspecified location
        /// </summary>
        Unspecified = 1,
        /// <summary>
        /// Power supply is physically inside the device.
        /// </summary>
        Internal = 2,
        /// <summary>
        /// Power supply is physically outside the device.
        /// </summary>
        External = 3,
        _Min = 1,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPowerSupplyLocation.
    /// </summary>
    public static class EncodersOcaPowerSupplyLocation
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPowerSupplyLocation.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPowerSupplyLocation v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPowerSupplyLocation. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPowerSupplyLocation._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPowerSupplyLocation v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPowerSupplyLocation._Min && tmp <= (byte)OcaPowerSupplyLocation._Max)
                v = (OcaPowerSupplyLocation)tmp;
            else
                v = OcaPowerSupplyLocation._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPowerSupplyLocation.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPowerSupplyLocation v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// State of a power supply.
    /// </summary>
    public enum OcaPowerSupplyState : byte
    {
        /// <summary>
        /// Powered down.
        /// </summary>
        Off = 0,
        /// <summary>
        /// Power supply is turned on but not available for activation.
        /// </summary>
        Unavailable = 1,
        /// <summary>
        /// Power supply is fully available for activation.
        /// </summary>
        Available = 2,
        /// <summary>
        /// Power supply is currently supplying power to the device.
        /// </summary>
        Active = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaPowerSupplyState.
    /// </summary>
    public static class EncodersOcaPowerSupplyState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPowerSupplyState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPowerSupplyState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPowerSupplyState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPowerSupplyState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPowerSupplyState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPowerSupplyState._Min && tmp <= (byte)OcaPowerSupplyState._Max)
                v = (OcaPowerSupplyState)tmp;
            else
                v = OcaPowerSupplyState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPowerSupplyState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPowerSupplyState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Command repertoire of OcaRamper's Control method.
    /// </summary>
    public enum OcaRamperCommand : byte
    {
        /// <summary>
        /// Enable the ramper. Enter Enabled state.
        /// </summary>
        Enable = 1,
        /// <summary>
        /// Unconditionally start ramping now. Enter Ramping state.
        /// </summary>
        Start = 2,
        /// <summary>
        /// If Ramping, stop ramping. Return to Initialized or Scheduled state,
        /// whichever is appropriate.
        /// </summary>
        Halt = 3,
        _Min = 1,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaRamperCommand.
    /// </summary>
    public static class EncodersOcaRamperCommand
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaRamperCommand.
        /// </summary>
        public static uint OCP1EncodedLength(OcaRamperCommand v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaRamperCommand. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaRamperCommand._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaRamperCommand v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaRamperCommand._Min && tmp <= (byte)OcaRamperCommand._Max)
                v = (OcaRamperCommand)tmp;
            else
                v = OcaRamperCommand._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaRamperCommand.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaRamperCommand v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// States of the Ramper . Here are the rules for Ramper state changes: - A
    /// freshly-constructed Ramper's state shall be NotInitialized. - A Ramper's
    /// state shall become Initialized when: Its state is NotInitialized, AND
    /// TargetProperty has been set to a valid value, AND Goal has been set, AND
    /// Duration has been set. - A Ramper's state shall become Scheduled when:
    /// It is Initialized, AND StartWhen has been set, AND The given start time
    /// + Duration is in the future. - A Ramper's state shall become Enabled
    /// when: Its state is Scheduled, AND It receives an Enable command. - A
    /// Ramper's state shall become Ramping when: It is Enabled and the ramp
    /// start time is reached, OR It is Initialized, Scheduled, or Enabled and a
    /// Start command is received. - When a ramp operation completes, or when
    /// Halt command is received: - The Ramper's state shall become Scheduled,
    /// when: StartWhen has been set, AND The given start time + Duration is in
    /// the future. - Otherwise, the Ramper's state shall become Initialized.
    /// </summary>
    public enum OcaRamperState : byte
    {
        /// <summary>
        /// Ramper is not initialized and can not be started or enabled.
        /// </summary>
        NotInitialized = 1,
        /// <summary>
        /// Ramper is initialized sufficiently for nonscheduled ramps to work. A
        /// nonscheduled ramp is one that has no defined start time and must be
        /// started with the Start command.
        /// </summary>
        Initialized = 2,
        /// <summary>
        /// Ramper is initialized sufficiently for both nonscheduled and scheduled
        /// ramps to work. A scheduled ramp is one that has a defined start time.
        /// </summary>
        Scheduled = 3,
        /// <summary>
        /// Ramper's timer is running and scheduled ramp will commence at the
        /// designated future time.
        /// </summary>
        Enabled = 4,
        /// <summary>
        /// Ramper is currently executing a ramp.
        /// </summary>
        Ramping = 5,
        _Min = 1,
        _Max = 5,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaRamperState.
    /// </summary>
    public static class EncodersOcaRamperState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaRamperState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaRamperState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaRamperState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaRamperState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaRamperState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaRamperState._Min && tmp <= (byte)OcaRamperState._Max)
                v = (OcaRamperState)tmp;
            else
                v = OcaRamperState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaRamperState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaRamperState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Time mode of OcaTask agent.
    /// </summary>
    public enum OcaTimeMode : byte
    {
        /// <summary>
        /// OcaRamper or OcaTask time mode is absolute.
        /// </summary>
        Absolute = 1,
        /// <summary>
        /// OcaRamper or OcaTask time mode is relative.
        /// </summary>
        Relative = 2,
        _Min = 1,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTimeMode.
    /// </summary>
    public static class EncodersOcaTimeMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTimeMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTimeMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTimeMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTimeMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTimeMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTimeMode._Min && tmp <= (byte)OcaTimeMode._Max)
                v = (OcaTimeMode)tmp;
            else
                v = OcaTimeMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTimeMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTimeMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// An execution thread that runs an AES70 Program. Programs are OcaLibrary
    /// volumes that contain application-specific execution instructions.
    /// Deprecated in OCA 1.5.
    /// </summary>
    public class OcaTask : OCP1.IDataType
    {

        /// <summary>
        /// Task ID - assigned by OcaTaskManager
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public System.String Label;

        /// <summary>
        /// ID of program this task was given or all null if it's idle.
        /// </summary>
        public OcaLibVolIdentifier ProgramID;

        /// <summary>
        /// ID of group the task is in, or zero if it isn't in a group
        /// </summary>
        public System.UInt16 GroupID;

        /// <summary>
        /// Absolute or Relative time.
        /// </summary>
        public OcaTimeMode TimeMode;

        /// <summary>
        /// ONo of relevant OcaTimeSource object, or zero if none.
        /// </summary>
        public System.UInt32 TimeSourceONo;

        /// <summary>
        /// Time at which to start task, or zero if task will be manually started.
        /// If TimeMode=Relative, the actual event start time equals the value of
        /// StartTime plus the absolute time that StartTime was most recently set.
        /// Datatype shall depend on value of TimeUnits: - If TimeUnits is seconds,
        /// datatype shall be OcaTime; - If TimeUnits is samples, datatype shall be
        /// OcaUint64. If TimeMode=Absolute, the actual event start time equals the
        /// value of StartTime
        /// </summary>
        public OcaTime StartTime;

        /// <summary>
        /// Duration of task execution, or zero to run until complete or explicitly
        /// stopped.
        /// </summary>
        public System.Single Duration;

        /// <summary>
        /// Arbitrary application-specific parameters for the Task and its Program.
        /// </summary>
        public System.Byte[] ApplicationSpecificParameters;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaTask() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTask(System.UInt32 ID, System.String Label, OcaLibVolIdentifier ProgramID, System.UInt16 GroupID, OcaTimeMode TimeMode, System.UInt32 TimeSourceONo, OcaTime StartTime, System.Single Duration, System.Byte[] ApplicationSpecificParameters)
        {
            this.ID = ID;
            this.Label = Label;
            this.ProgramID = ProgramID;
            this.GroupID = GroupID;
            this.TimeMode = TimeMode;
            this.TimeSourceONo = TimeSourceONo;
            this.StartTime = StartTime;
            this.Duration = Duration;
            this.ApplicationSpecificParameters = ApplicationSpecificParameters;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTask' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTask v)
        {
            System.UInt32 ID;
            System.String Label;
            OcaLibVolIdentifier ProgramID;
            System.UInt16 GroupID;
            OcaTimeMode TimeMode;
            System.UInt32 TimeSourceONo;
            OcaTime StartTime;
            System.Single Duration;
            System.Byte[] ApplicationSpecificParameters;
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            pos = OCP1.DecodeString(buffer, pos, out Label);
            pos = OcaLibVolIdentifier.OCP1Decode(buffer, pos, out ProgramID);
            pos = OCP1.DecodeUInt16(buffer, pos, out GroupID);
            pos = EncodersOcaTimeMode.OCP1Decode(buffer, pos, out TimeMode);
            pos = OCP1.DecodeUInt32(buffer, pos, out TimeSourceONo);
            pos = OcaTime.OCP1Decode(buffer, pos, out StartTime);
            pos = OCP1.DecodeSingle(buffer, pos, out Duration);
            pos = OCP1.DecodeBlob(buffer, pos, out ApplicationSpecificParameters);
            v = new OcaTask(ID, Label, ProgramID, GroupID, TimeMode, TimeSourceONo, StartTime, Duration, ApplicationSpecificParameters);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTask' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += OCP1.EncodedLengthString(Label);
            bytes += 8;
            bytes += 2;
            bytes += 1;
            bytes += 4;
            bytes += 13;
            bytes += 4;
            bytes += OCP1.EncodedLengthBlob(ApplicationSpecificParameters);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaTask v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, ID);
            pos = OCP1.EncodeString(buffer, pos, Label);
            pos = ProgramID.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeUInt16(buffer, pos, GroupID);
            pos = EncodersOcaTimeMode.OCP1Encode(buffer, pos, TimeMode);
            pos = OCP1.EncodeUInt32(buffer, pos, TimeSourceONo);
            pos = StartTime.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeSingle(buffer, pos, Duration);
            pos = OCP1.EncodeBlob(buffer, pos, ApplicationSpecificParameters);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTask v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTask' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTask tmp = (OcaTask)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(Label, tmp.Label) && ContentComparer.AreEqual(ProgramID, tmp.ProgramID) && ContentComparer.AreEqual(GroupID, tmp.GroupID) && ContentComparer.AreEqual(TimeMode, tmp.TimeMode) && ContentComparer.AreEqual(TimeSourceONo, tmp.TimeSourceONo) && ContentComparer.AreEqual(StartTime, tmp.StartTime) && ContentComparer.AreEqual(Duration, tmp.Duration) && ContentComparer.AreEqual(ApplicationSpecificParameters, tmp.ApplicationSpecificParameters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTask.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(Label) ^ ContentComparer.HashCode(ProgramID) ^ ContentComparer.HashCode(GroupID) ^ ContentComparer.HashCode(TimeMode) ^ ContentComparer.HashCode(TimeSourceONo) ^ ContentComparer.HashCode(StartTime) ^ ContentComparer.HashCode(Duration) ^ ContentComparer.HashCode(ApplicationSpecificParameters);
        }
    }

    /// <summary>
    /// Commands controllers can send to OcaTasks to change their states.
    /// Deprecated in OCA 1.5.
    /// </summary>
    public enum OcaTaskCommand : byte
    {
        /// <summary>
        /// No (invalid) encoding.
        /// </summary>
        None = 0,
        /// <summary>
        /// Initialize task. If successful, resulting task state is Ready, but the
        /// task is not running.
        /// </summary>
        Prepare = 1,
        /// <summary>
        /// Start task execution. Initial state must be Ready. If successful,
        /// resulting task state is Running. If unsuccessful, resulting state is
        /// Ended, with an externally stored result code indicating failed start.
        /// See OcaTaskExecutionResult for standard result codes.
        /// </summary>
        Start = 3,
        /// <summary>
        /// Stop task gracefully. If successful, resulting task state is Ended. If
        /// unsuccessful, resulting task state is unchanged.
        /// </summary>
        Stop = 4,
        /// <summary>
        /// Unconditionally terminate task immediately. Resulting task status is
        /// Aborted.
        /// </summary>
        Abort = 5,
        /// <summary>
        /// Place task into Disabled state. In this state, a prescheduled task will
        /// not automatically run, nor can the task be started with a Start command.
        /// </summary>
        Disable = 6,
        /// <summary>
        /// De-initialize task. Place it into the NotPrepared state.
        /// </summary>
        Clear = 7,
        _Min = 0,
        _Max = 7,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTaskCommand.
    /// </summary>
    public static class EncodersOcaTaskCommand
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTaskCommand.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTaskCommand v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTaskCommand. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTaskCommand._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTaskCommand v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTaskCommand._Min && tmp <= (byte)OcaTaskCommand._Max)
                v = (OcaTaskCommand)tmp;
            else
                v = OcaTaskCommand._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTaskCommand.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTaskCommand v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// States of OcaTaskManager object. These states represent the overall
    /// state of task processing in the device. - Device task processing state
    /// is Enabled by default. In Enabled state, tasks may be running. - Device
    /// task processing state may be Disabled by the OcaTaskManager Disable
    /// command. - The Disable command will succeed only if no tasks are
    /// running. Tasks may be stopped by: - passing the OcaTaskManager a Stop or
    /// Abort command, which will stop all tasks in the device; or - passing a
    /// Stop or Abort command to each OcaTaskGroup agent, which will stop all
    /// the tasks in the given task groups; or - passing a Stop or Abort command
    /// to each task individually. Deprecated in OCA 1.5.
    /// </summary>
    public enum OcaTaskManagerState : byte
    {
        /// <summary>
        /// No (invalid) encoding.
        /// </summary>
        None = 0,
        /// <summary>
        /// Task processing is enabled. Tasks may be running.
        /// </summary>
        Enabled = 1,
        /// <summary>
        /// Task processing is disabled. No tasks are running.
        /// </summary>
        Disabled = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTaskManagerState.
    /// </summary>
    public static class EncodersOcaTaskManagerState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTaskManagerState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTaskManagerState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTaskManagerState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTaskManagerState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTaskManagerState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTaskManagerState._Min && tmp <= (byte)OcaTaskManagerState._Max)
                v = (OcaTaskManagerState)tmp;
            else
                v = OcaTaskManagerState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTaskManagerState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTaskManagerState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Interpolation law for ramper to use.
    /// </summary>
    public enum OcaRamperInterpolationLaw : byte
    {
        /// <summary>
        /// Linear interpolation law
        /// </summary>
        Linear = 1,
        /// <summary>
        /// Reverse linear interpolation law
        /// </summary>
        ReverseLinear = 2,
        /// <summary>
        /// Sine interpolation law
        /// </summary>
        Sine = 3,
        /// <summary>
        /// Exponential interpolation law
        /// </summary>
        Exponential = 4,
        _Min = 1,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaRamperInterpolationLaw.
    /// </summary>
    public static class EncodersOcaRamperInterpolationLaw
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaRamperInterpolationLaw.
        /// </summary>
        public static uint OCP1EncodedLength(OcaRamperInterpolationLaw v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaRamperInterpolationLaw. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaRamperInterpolationLaw._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaRamperInterpolationLaw v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaRamperInterpolationLaw._Min && tmp <= (byte)OcaRamperInterpolationLaw._Max)
                v = (OcaRamperInterpolationLaw)tmp;
            else
                v = OcaRamperInterpolationLaw._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaRamperInterpolationLaw.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaRamperInterpolationLaw v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Enum that describes type of data in a standard library volume.
    /// </summary>
    public enum OcaLibVolStandardTypeID : byte
    {
        /// <summary>
        /// Empty library
        /// </summary>
        None = 0,
        /// <summary>
        /// ParamSet library
        /// </summary>
        ParamSet = 1,
        /// <summary>
        /// Patch library
        /// </summary>
        Patch = 2,
        /// <summary>
        /// A program that may be run by an OcaTask
        /// </summary>
        Program = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaLibVolStandardTypeID.
    /// </summary>
    public static class EncodersOcaLibVolStandardTypeID
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaLibVolStandardTypeID.
        /// </summary>
        public static uint OCP1EncodedLength(OcaLibVolStandardTypeID v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaLibVolStandardTypeID. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaLibVolStandardTypeID._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaLibVolStandardTypeID v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaLibVolStandardTypeID._Min && tmp <= (byte)OcaLibVolStandardTypeID._Max)
                v = (OcaLibVolStandardTypeID)tmp;
            else
                v = OcaLibVolStandardTypeID._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaLibVolStandardTypeID.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaLibVolStandardTypeID v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Globally unique identifier of a library type.
    /// </summary>
    public class OcaLibVolType : OCP1.IDataType
    {

        /// <summary>
        /// Unique identifier of organization that has authority over this library
        /// volume type.
        /// </summary>
        public byte[/* 3 */] Authority;

        /// <summary>
        /// ID of library volume type defined by given Authority. Value is unique
        /// within the given Authority. If Authority=0, the values of this property
        /// are given by enum OcaLibVolStandardID.
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLibVolType() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibVolType(byte[/* 3 */] Authority, System.UInt32 ID)
        {
            this.Authority = Authority;
            this.ID = ID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibVolType' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibVolType v)
        {
            byte[/* 3 */] Authority;
            System.UInt32 ID;
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out Authority, 3);
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            v = new OcaLibVolType(Authority, ID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibVolType' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlobFixedLen(Authority, 3);
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLibVolType v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, Authority, 3);
            pos = OCP1.EncodeUInt32(buffer, pos, ID);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibVolType v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibVolType' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibVolType tmp = (OcaLibVolType)o;

            return ContentComparer.AreEqual(Authority, tmp.Authority) && ContentComparer.AreEqual(ID, tmp.ID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolType.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Authority) ^ ContentComparer.HashCode(ID);
        }
    }

    /// <summary>
    /// Full identifier (type + object number) of Library (i.e. of an OcaLibrary
    /// instance)
    /// </summary>
    public class OcaLibraryIdentifier : OCP1.IDataType
    {

        /// <summary>
        /// Type of the library (= type of its volumes)
        /// </summary>
        public OcaLibVolType Type;

        /// <summary>
        /// Object number of library.
        /// </summary>
        public System.UInt32 ONo;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLibraryIdentifier() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibraryIdentifier(OcaLibVolType Type, System.UInt32 ONo)
        {
            this.Type = Type;
            this.ONo = ONo;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibraryIdentifier' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibraryIdentifier v)
        {
            OcaLibVolType Type;
            System.UInt32 ONo;
            pos = OcaLibVolType.OCP1Decode(buffer, pos, out Type);
            pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
            v = new OcaLibraryIdentifier(Type, ONo);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibraryIdentifier' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += Type.OCP1EncodedLength();
            bytes += 4;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLibraryIdentifier v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = Type.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeUInt32(buffer, pos, ONo);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibraryIdentifier v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibraryIdentifier' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibraryIdentifier tmp = (OcaLibraryIdentifier)o;

            return ContentComparer.AreEqual(Type, tmp.Type) && ContentComparer.AreEqual(ONo, tmp.ONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibraryIdentifier.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Type) ^ ContentComparer.HashCode(ONo);
        }
    }

    /// <summary>
    /// Library volume access modes
    /// </summary>
    public enum OcaLibAccess : byte
    {
        /// <summary>
        /// The noble savage: Can't read, can't write.
        /// </summary>
        None = 0,
        /// <summary>
        /// Look but don't touch.
        /// </summary>
        ReadOnly = 1,
        /// <summary>
        /// Read and add, but no replacement or deletion.
        /// </summary>
        ReadExpand = 2,
        /// <summary>
        /// All operations allowed.
        /// </summary>
        Full = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaLibAccess.
    /// </summary>
    public static class EncodersOcaLibAccess
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaLibAccess.
        /// </summary>
        public static uint OCP1EncodedLength(OcaLibAccess v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaLibAccess. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaLibAccess._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaLibAccess v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaLibAccess._Min && tmp <= (byte)OcaLibAccess._Max)
                v = (OcaLibAccess)tmp;
            else
                v = OcaLibAccess._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaLibAccess.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaLibAccess v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Descriptor of a library volume. See 03 OcaLibrary for explanation.
    /// </summary>
    public class OcaLibVolMetadata : OCP1.IDataType
    {

        /// <summary>
        /// Name of library volume
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Type of library volume
        /// </summary>
        public OcaLibVolType VolType;

        /// <summary>
        /// Access mode of library volume - readonly or readwrite.
        /// </summary>
        public OcaLibAccess Access;

        /// <summary>
        /// Version number of library volume.
        /// </summary>
        public System.UInt32 Version;

        /// <summary>
        /// Name of creator of library volume.
        /// </summary>
        public System.String Creator;

        /// <summary>
        /// Latest update timestamp.
        /// </summary>
        public OcaTime UpDate;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLibVolMetadata() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibVolMetadata(System.String Name, OcaLibVolType VolType, OcaLibAccess Access, System.UInt32 Version, System.String Creator, OcaTime UpDate)
        {
            this.Name = Name;
            this.VolType = VolType;
            this.Access = Access;
            this.Version = Version;
            this.Creator = Creator;
            this.UpDate = UpDate;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibVolMetadata' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibVolMetadata v)
        {
            System.String Name;
            OcaLibVolType VolType;
            OcaLibAccess Access;
            System.UInt32 Version;
            System.String Creator;
            OcaTime UpDate;
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OcaLibVolType.OCP1Decode(buffer, pos, out VolType);
            pos = EncodersOcaLibAccess.OCP1Decode(buffer, pos, out Access);
            pos = OCP1.DecodeUInt32(buffer, pos, out Version);
            pos = OCP1.DecodeString(buffer, pos, out Creator);
            pos = OcaTime.OCP1Decode(buffer, pos, out UpDate);
            v = new OcaLibVolMetadata(Name, VolType, Access, Version, Creator, UpDate);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibVolMetadata' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(Name);
            bytes += VolType.OCP1EncodedLength();
            bytes += 1;
            bytes += 4;
            bytes += OCP1.EncodedLengthString(Creator);
            bytes += 13;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLibVolMetadata v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, Name);
            pos = VolType.OCP1Encode(buffer, pos);
            pos = EncodersOcaLibAccess.OCP1Encode(buffer, pos, Access);
            pos = OCP1.EncodeUInt32(buffer, pos, Version);
            pos = OCP1.EncodeString(buffer, pos, Creator);
            pos = UpDate.OCP1Encode(buffer, pos);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibVolMetadata v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibVolMetadata' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibVolMetadata tmp = (OcaLibVolMetadata)o;

            return ContentComparer.AreEqual(Name, tmp.Name) && ContentComparer.AreEqual(VolType, tmp.VolType) && ContentComparer.AreEqual(Access, tmp.Access) && ContentComparer.AreEqual(Version, tmp.Version) && ContentComparer.AreEqual(Creator, tmp.Creator) && ContentComparer.AreEqual(UpDate, tmp.UpDate);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolMetadata.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Name) ^ ContentComparer.HashCode(VolType) ^ ContentComparer.HashCode(Access) ^ ContentComparer.HashCode(Version) ^ ContentComparer.HashCode(Creator) ^ ContentComparer.HashCode(UpDate);
        }
    }

    /// <summary>
    /// Library volume data for a Parset (short for Parameter Set) volume. A
    /// Parset is a collection of operating parameter settings that can be
    /// applied to a block. Each Parset is associated with a specific block
    /// type, but not with a specific instance of that type. A Parset may be
    /// applied to any block instance of the associated type. A block's type is
    /// a the object number of its factory or, for factory-defined blocks, a
    /// unique identifier set at time of manufacture.
    /// </summary>
    public class OcaLibVolData_ParamSet : OCP1.IDataType
    {

        /// <summary>
        /// Block type to which this paramset applies. A block's type is a the
        /// object number of its factory or, for factory-defined blocks, a unique
        /// identifier set at time of manufacture
        /// </summary>
        public System.UInt32 TargetBlockType;

        /// <summary>
        /// ParamSet payload
        /// </summary>
        public System.Byte[] ParData;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLibVolData_ParamSet() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibVolData_ParamSet(System.UInt32 TargetBlockType, System.Byte[] ParData)
        {
            this.TargetBlockType = TargetBlockType;
            this.ParData = ParData;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibVolData_ParamSet' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibVolData_ParamSet v)
        {
            System.UInt32 TargetBlockType;
            System.Byte[] ParData;
            pos = OCP1.DecodeUInt32(buffer, pos, out TargetBlockType);
            pos = OCP1.DecodeBlob(buffer, pos, out ParData);
            v = new OcaLibVolData_ParamSet(TargetBlockType, ParData);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibVolData_ParamSet' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 4;
            bytes += OCP1.EncodedLengthBlob(ParData);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLibVolData_ParamSet v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, TargetBlockType);
            pos = OCP1.EncodeBlob(buffer, pos, ParData);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibVolData_ParamSet v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibVolData_ParamSet' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibVolData_ParamSet tmp = (OcaLibVolData_ParamSet)o;

            return ContentComparer.AreEqual(TargetBlockType, tmp.TargetBlockType) && ContentComparer.AreEqual(ParData, tmp.ParData);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolData_ParamSet.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(TargetBlockType) ^ ContentComparer.HashCode(ParData);
        }
    }

    /// <summary>
    /// A ParamSet assigment is the description of a binding of a ParamSet to a
    /// block instance.
    /// </summary>
    public struct OcaLibParamSetAssignment : OCP1.IDataType
    {

        /// <summary>
        /// Identifier of the library volume that holds the paramset.
        /// </summary>
        public OcaLibVolIdentifier ParamSetIdentifier;

        /// <summary>
        /// Object number of the block to which the paramset assignment applies.
        /// </summary>
        public System.UInt32 TargetBlockONo;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibParamSetAssignment(OcaLibVolIdentifier ParamSetIdentifier, System.UInt32 TargetBlockONo)
        {
            this.ParamSetIdentifier = ParamSetIdentifier;
            this.TargetBlockONo = TargetBlockONo;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibParamSetAssignment' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibParamSetAssignment v)
        {
            OcaLibVolIdentifier ParamSetIdentifier;
            System.UInt32 TargetBlockONo;
            pos = OcaLibVolIdentifier.OCP1Decode(buffer, pos, out ParamSetIdentifier);
            pos = OCP1.DecodeUInt32(buffer, pos, out TargetBlockONo);
            v = new OcaLibParamSetAssignment(ParamSetIdentifier, TargetBlockONo);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibParamSetAssignment' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 12;
        }

        public static uint OCP1EncodedLength(OcaLibParamSetAssignment v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = ParamSetIdentifier.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeUInt32(buffer, pos, TargetBlockONo);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibParamSetAssignment v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibParamSetAssignment' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibParamSetAssignment tmp = (OcaLibParamSetAssignment)o;

            return ContentComparer.AreEqual(ParamSetIdentifier, tmp.ParamSetIdentifier) && ContentComparer.AreEqual(TargetBlockONo, tmp.TargetBlockONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibParamSetAssignment.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ParamSetIdentifier) ^ ContentComparer.HashCode(TargetBlockONo);
        }
    }

    /// <summary>
    /// Library volume data for a Patch volume. A Patch a collection of ParamSet
    /// assignments. A ParamSet assigment is the description of a binding of a
    /// ParamSet to a block instance. To "apply" a Patch is to apply all of its
    /// assignments. To apply an assignment is to set all of its ParamSet's
    /// parameter values into its block.
    /// </summary>
    public class OcaLibVolData_Patch : OCP1.IDataType
    {

        /// <summary>
        /// List of ParamSet assignments in this patch.
        /// </summary>
        public OcaLibParamSetAssignment[] Assignments;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLibVolData_Patch() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibVolData_Patch(OcaLibParamSetAssignment[] Assignments)
        {
            this.Assignments = Assignments;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibVolData_Patch' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibVolData_Patch v)
        {
            OcaLibParamSetAssignment[] Assignments;
            pos = OCP1.DecodeArray<OcaLibParamSetAssignment>(buffer, pos, out Assignments, OcaLibParamSetAssignment.OCP1Decode);
            v = new OcaLibVolData_Patch(Assignments);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibVolData_Patch' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthArray<OcaLibParamSetAssignment>(Assignments, OcaLibParamSetAssignment.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLibVolData_Patch v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeArray<OcaLibParamSetAssignment>(buffer, pos, Assignments, OcaLibParamSetAssignment.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibVolData_Patch v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibVolData_Patch' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibVolData_Patch tmp = (OcaLibVolData_Patch)o;

            return ContentComparer.AreEqual(Assignments, tmp.Assignments);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolData_Patch.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Assignments);
        }
    }

    /// <summary>
    /// States of OcaTask object. State values shall change as a result of the
    /// object's having received a Command or encountering processing events
    /// (e.g. completion).
    /// </summary>
    public enum OcaTaskGenericState : byte
    {
        /// <summary>
        /// No (invalid) encoding.
        /// </summary>
        None = 0,
        /// <summary>
        /// Task is ready to be initialized.
        /// </summary>
        Idle = 1,
        /// <summary>
        /// Task is initialized.
        /// </summary>
        Ready = 2,
        /// <summary>
        /// Task is executing.
        /// </summary>
        Running = 3,
        /// <summary>
        /// Execution has terminated. Success or failure is indicated elsewhere.
        /// </summary>
        Ended = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTaskGenericState.
    /// </summary>
    public static class EncodersOcaTaskGenericState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTaskGenericState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTaskGenericState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTaskGenericState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTaskGenericState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTaskGenericState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTaskGenericState._Min && tmp <= (byte)OcaTaskGenericState._Max)
                v = (OcaTaskGenericState)tmp;
            else
                v = OcaTaskGenericState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTaskGenericState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTaskGenericState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Operational state of task: generic state + task-specific details
    /// </summary>
    public class OcaTaskOperationalState : OCP1.IDataType
    {

        /// <summary>
        /// Generic state of this Task Agent.
        /// </summary>
        public OcaTaskGenericState Generic;

        /// <summary>
        /// Device-specific state details (optional)
        /// </summary>
        public OcaTypedBlob[] Details;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaTaskOperationalState() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTaskOperationalState(OcaTaskGenericState Generic, OcaTypedBlob[] Details)
        {
            this.Generic = Generic;
            this.Details = Details;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTaskOperationalState' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTaskOperationalState v)
        {
            OcaTaskGenericState Generic;
            OcaTypedBlob[] Details;
            pos = EncodersOcaTaskGenericState.OCP1Decode(buffer, pos, out Generic);
            pos = OCP1.DecodeArray<OcaTypedBlob>(buffer, pos, out Details, OcaTypedBlob.OCP1Decode);
            v = new OcaTaskOperationalState(Generic, Details);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTaskOperationalState' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthArray<OcaTypedBlob>(Details, OcaTypedBlob.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaTaskOperationalState v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaTaskGenericState.OCP1Encode(buffer, pos, Generic);
            pos = OCP1.EncodeArray<OcaTypedBlob>(buffer, pos, Details, OcaTypedBlob.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTaskOperationalState v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTaskOperationalState' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTaskOperationalState tmp = (OcaTaskOperationalState)o;

            return ContentComparer.AreEqual(Generic, tmp.Generic) && ContentComparer.AreEqual(Details, tmp.Details);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTaskOperationalState.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Generic) ^ ContentComparer.HashCode(Details);
        }
    }

    /// <summary>
    /// States of OcaTaskScheduler object. State values shall change when the
    /// object receives a Command or when processing events (e.g. completion)
    /// occur.
    /// </summary>
    public enum OcaTaskSchedulerState : byte
    {
        /// <summary>
        /// Scheduler is in an unknown state.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Scheduler is running normally. All functions are enabled.
        /// </summary>
        Running = 1,
        /// <summary>
        /// Scheduler is paused: no runs will be started, but controller may still
        /// manage run queues normally.
        /// </summary>
        Paused = 2,
        /// <summary>
        /// Enqueued runs are being started normally, but no new run queue items may
        /// be added. Controllers may still delete run queue items.
        /// </summary>
        Draining = 3,
        /// <summary>
        /// No runs are being scheduled and no run queue maintenance is allowed.
        /// </summary>
        Stopped = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTaskSchedulerState.
    /// </summary>
    public static class EncodersOcaTaskSchedulerState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTaskSchedulerState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTaskSchedulerState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTaskSchedulerState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTaskSchedulerState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTaskSchedulerState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTaskSchedulerState._Min && tmp <= (byte)OcaTaskSchedulerState._Max)
                v = (OcaTaskSchedulerState)tmp;
            else
                v = OcaTaskSchedulerState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTaskSchedulerState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTaskSchedulerState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Types of layer 2 networks.
    /// </summary>
    public enum OcaNetworkLinkType : byte
    {
        /// <summary>
        /// No network
        /// </summary>
        None = 0,
        /// <summary>
        /// Wired Ethernet
        /// </summary>
        EthernetWired = 1,
        /// <summary>
        /// Wireless Ethernet
        /// </summary>
        EthernetWireless = 2,
        /// <summary>
        /// USB
        /// </summary>
        USB = 3,
        /// <summary>
        /// Low-speed serial point-to-point
        /// </summary>
        SerialP2P = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkLinkType.
    /// </summary>
    public static class EncodersOcaNetworkLinkType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkLinkType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkLinkType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkLinkType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkLinkType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkLinkType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkLinkType._Min && tmp <= (byte)OcaNetworkLinkType._Max)
                v = (OcaNetworkLinkType)tmp;
            else
                v = OcaNetworkLinkType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkLinkType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkLinkType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Network states.
    /// </summary>
    public enum OcaApplicationNetworkState : byte
    {
        /// <summary>
        /// State is not known.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Application network is not connected to host data network and is
        /// therefore not ready for connection establishng or application data
        /// transfer.
        /// </summary>
        NotReady = 1,
        /// <summary>
        /// Application network is in the process of connecting to the host data
        /// network and is therefore not ready for connection establishing or
        /// application data transfer.
        /// </summary>
        Readying = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaApplicationNetworkState.
    /// </summary>
    public static class EncodersOcaApplicationNetworkState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaApplicationNetworkState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaApplicationNetworkState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaApplicationNetworkState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaApplicationNetworkState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaApplicationNetworkState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaApplicationNetworkState._Min && tmp <= (byte)OcaApplicationNetworkState._Max)
                v = (OcaApplicationNetworkState)tmp;
            else
                v = OcaApplicationNetworkState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaApplicationNetworkState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaApplicationNetworkState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Command values for OcaMediaNetwork.Control().
    /// </summary>
    public enum OcaApplicationNetworkCommand : byte
    {
        /// <summary>
        /// No-op. State is not changed.
        /// </summary>
        None = 0,
        /// <summary>
        /// Open a connection to the host data network, but do not make any media
        /// connections. Resulting state = Ready.
        /// </summary>
        Prepare = 1,
        /// <summary>
        /// Commence media data connection-making and data transfer. Resulting state
        /// = Running.
        /// </summary>
        Start = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaApplicationNetworkCommand.
    /// </summary>
    public static class EncodersOcaApplicationNetworkCommand
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaApplicationNetworkCommand.
        /// </summary>
        public static uint OCP1EncodedLength(OcaApplicationNetworkCommand v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaApplicationNetworkCommand. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaApplicationNetworkCommand._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaApplicationNetworkCommand v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaApplicationNetworkCommand._Min && tmp <= (byte)OcaApplicationNetworkCommand._Max)
                v = (OcaApplicationNetworkCommand)tmp;
            else
                v = OcaApplicationNetworkCommand._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaApplicationNetworkCommand.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaApplicationNetworkCommand v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Media transport protocols available.
    /// </summary>
    public enum OcaNetworkMediaProtocol : byte
    {
        /// <summary>
        /// No media protocol - the network does not do media transport.
        /// </summary>
        None = 0,
        /// <summary>
        /// AVnu AV3 - RTP over AVB
        /// </summary>
        AV3 = 1,
        /// <summary>
        /// IEEE 1722 / 1722.1
        /// </summary>
        AVBTP = 2,
        /// <summary>
        /// Pre-AV3 Dante with ATP transport
        /// </summary>
        Dante = 3,
        /// <summary>
        /// Cobranet
        /// </summary>
        Cobranet = 4,
        /// <summary>
        /// AES67 network.
        /// </summary>
        AES67 = 5,
        /// <summary>
        /// SMPTE 2022? Or 2071? (TBD)
        /// </summary>
        SMPTEAudio = 6,
        /// <summary>
        /// LiveWire media transport
        /// </summary>
        LiveWire = 7,
        /// <summary>
        /// Base value for addition of nonstandard (e.g. proprietary) protocol
        /// options
        /// </summary>
        ExtensionPoint = 65,
        _Min = 0,
        _Max = 65,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkMediaProtocol.
    /// </summary>
    public static class EncodersOcaNetworkMediaProtocol
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkMediaProtocol.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkMediaProtocol v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkMediaProtocol. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkMediaProtocol._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkMediaProtocol v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkMediaProtocol._Min && tmp <= (byte)OcaNetworkMediaProtocol._Max)
                v = (OcaNetworkMediaProtocol)tmp;
            else
                v = OcaNetworkMediaProtocol._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkMediaProtocol.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkMediaProtocol v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Network control protocols available.
    /// </summary>
    public enum OcaNetworkControlProtocol : byte
    {
        /// <summary>
        /// No control protocol - the network does not do control.
        /// </summary>
        None = 0,
        /// <summary>
        /// OCP.1 - OCA protocol for TCP/IP networks
        /// </summary>
        OCP01 = 1,
        /// <summary>
        /// OCP.2 - OCA protocol for USB links.
        /// </summary>
        OCP02 = 2,
        /// <summary>
        /// OCP.3 - Character XML or JSON (tbd) version of OCA protocol, for serial
        /// links and other purposes.
        /// </summary>
        OCP03 = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkControlProtocol.
    /// </summary>
    public static class EncodersOcaNetworkControlProtocol
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkControlProtocol.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkControlProtocol v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkControlProtocol. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkControlProtocol._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkControlProtocol v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkControlProtocol._Min && tmp <= (byte)OcaNetworkControlProtocol._Max)
                v = (OcaNetworkControlProtocol)tmp;
            else
                v = OcaNetworkControlProtocol._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkControlProtocol.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkControlProtocol v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Command values for OcaMediaNetwork.ControlConnector(...)
    /// </summary>
    public enum OcaMediaConnectorCommand : byte
    {
        /// <summary>
        /// No-op. State is not changed.
        /// </summary>
        None = 0,
        /// <summary>
        /// Commence media data connection-making and data transfer. Resulting state
        /// = Running.
        /// </summary>
        Start = 1,
        /// <summary>
        /// Pause transferring media data, but preserve media connections. Resulting
        /// state = Paused.
        /// </summary>
        Pause = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaConnectorCommand.
    /// </summary>
    public static class EncodersOcaMediaConnectorCommand
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaConnectorCommand.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaConnectorCommand v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaConnectorCommand. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaConnectorCommand._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaConnectorCommand v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaConnectorCommand._Min && tmp <= (byte)OcaMediaConnectorCommand._Max)
                v = (OcaMediaConnectorCommand)tmp;
            else
                v = OcaMediaConnectorCommand._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaConnectorCommand.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaConnectorCommand v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Network Interface state.
    /// </summary>
    public enum OcaNetworkInterfaceState : byte
    {
        /// <summary>
        /// Network interface is not ready for data transfer.
        /// </summary>
        NotReady = 0,
        /// <summary>
        /// Network interface is ready for data transfer.
        /// </summary>
        Ready = 1,
        /// <summary>
        /// Network interface has ceased all activity due to an error.
        /// </summary>
        Fault = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkInterfaceState.
    /// </summary>
    public static class EncodersOcaNetworkInterfaceState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkInterfaceState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkInterfaceState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkInterfaceState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkInterfaceState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkInterfaceState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkInterfaceState._Min && tmp <= (byte)OcaNetworkInterfaceState._Max)
                v = (OcaNetworkInterfaceState)tmp;
            else
                v = OcaNetworkInterfaceState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkInterfaceState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkInterfaceState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Network-type-specific network interface status.
    /// </summary>
    public class OcaNetworkInterfaceStatus : OCP1.IDataType
    {

        /// <summary>
        /// Generic state of the network interface
        /// </summary>
        public OcaNetworkInterfaceState State;

        /// <summary>
        /// Adaptation-dependent state data
        /// </summary>
        public System.Byte[] AdaptationData;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaNetworkInterfaceStatus() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaNetworkInterfaceStatus(OcaNetworkInterfaceState State, System.Byte[] AdaptationData)
        {
            this.State = State;
            this.AdaptationData = AdaptationData;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaNetworkInterfaceStatus' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaNetworkInterfaceStatus v)
        {
            OcaNetworkInterfaceState State;
            System.Byte[] AdaptationData;
            pos = EncodersOcaNetworkInterfaceState.OCP1Decode(buffer, pos, out State);
            pos = OCP1.DecodeBlob(buffer, pos, out AdaptationData);
            v = new OcaNetworkInterfaceStatus(State, AdaptationData);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaNetworkInterfaceStatus' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthBlob(AdaptationData);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaNetworkInterfaceStatus v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaNetworkInterfaceState.OCP1Encode(buffer, pos, State);
            pos = OCP1.EncodeBlob(buffer, pos, AdaptationData);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaNetworkInterfaceStatus v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaNetworkInterfaceStatus' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaNetworkInterfaceStatus tmp = (OcaNetworkInterfaceStatus)o;

            return ContentComparer.AreEqual(State, tmp.State) && ContentComparer.AreEqual(AdaptationData, tmp.AdaptationData);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkInterfaceStatus.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(State) ^ ContentComparer.HashCode(AdaptationData);
        }
    }

    /// <summary>
    /// Command values for OcaNetworkInterface.ApplyCommand().
    /// </summary>
    public enum OcaNetworkInterfaceCommand : byte
    {
        /// <summary>
        /// If State is NotReady or Fault: applies TargetNetworkSettings sets
        /// NetworkSettingsPending to FALSE sets State to Ready commences network
        /// I/O. else does nothing.
        /// </summary>
        Start = 0,
        /// <summary>
        /// Ceases network I/O and sets State to NotReady.
        /// </summary>
        Stop = 1,
        /// <summary>
        /// Performs a Stop command,. After State becomes NotReady, performs a Start
        /// command.
        /// </summary>
        Restart = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkInterfaceCommand.
    /// </summary>
    public static class EncodersOcaNetworkInterfaceCommand
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkInterfaceCommand.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkInterfaceCommand v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkInterfaceCommand. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkInterfaceCommand._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkInterfaceCommand v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkInterfaceCommand._Min && tmp <= (byte)OcaNetworkInterfaceCommand._Max)
                v = (OcaNetworkInterfaceCommand)tmp;
            else
                v = OcaNetworkInterfaceCommand._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkInterfaceCommand.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkInterfaceCommand v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Network advertising services.
    /// </summary>
    public enum OcaNetworkAdvertisingService : byte
    {
        /// <summary>
        /// Network Advertisement service DNS-SD [RFC 6763]
        /// </summary>
        DNSSD = 0,
        /// <summary>
        /// Network Advertisement service mDNS [RFC 6762] + DNS-SD [RFC 6763]
        /// </summary>
        MDNS_DNSSD = 1,
        /// <summary>
        /// Network Advertisement service defined by AMWA NMOS. {NMOS-IS-04}
        /// </summary>
        NMOS = 2,
        /// <summary>
        /// Proprietary additions start here.
        /// </summary>
        ExpansionBase = 128,
        _Min = 0,
        _Max = 128,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkAdvertisingService.
    /// </summary>
    public static class EncodersOcaNetworkAdvertisingService
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkAdvertisingService.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkAdvertisingService v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkAdvertisingService. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkAdvertisingService._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkAdvertisingService v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkAdvertisingService._Min && tmp <= (byte)OcaNetworkAdvertisingService._Max)
                v = (OcaNetworkAdvertisingService)tmp;
            else
                v = OcaNetworkAdvertisingService._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkAdvertisingService.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkAdvertisingService v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Descriptor of a Network Advertising mechanism specified by a Network
    /// Assignment.
    /// </summary>
    public class OcaNetworkAdvertisingMechanism : OCP1.IDataType
    {

        /// <summary>
        /// Advertising service used
        /// </summary>
        public OcaNetworkAdvertisingService Service;

        /// <summary>
        /// Advertising parameters. Content depends on advertising service used.
        /// </summary>
        public System.String Parameters;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaNetworkAdvertisingMechanism() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaNetworkAdvertisingMechanism(OcaNetworkAdvertisingService Service, System.String Parameters)
        {
            this.Service = Service;
            this.Parameters = Parameters;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaNetworkAdvertisingMechanism' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaNetworkAdvertisingMechanism v)
        {
            OcaNetworkAdvertisingService Service;
            System.String Parameters;
            pos = EncodersOcaNetworkAdvertisingService.OCP1Decode(buffer, pos, out Service);
            pos = OCP1.DecodeString(buffer, pos, out Parameters);
            v = new OcaNetworkAdvertisingMechanism(Service, Parameters);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaNetworkAdvertisingMechanism' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 1;
            bytes += OCP1.EncodedLengthString(Parameters);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaNetworkAdvertisingMechanism v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = EncodersOcaNetworkAdvertisingService.OCP1Encode(buffer, pos, Service);
            pos = OCP1.EncodeString(buffer, pos, Parameters);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaNetworkAdvertisingMechanism v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaNetworkAdvertisingMechanism' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaNetworkAdvertisingMechanism tmp = (OcaNetworkAdvertisingMechanism)o;

            return ContentComparer.AreEqual(Service, tmp.Service) && ContentComparer.AreEqual(Parameters, tmp.Parameters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkAdvertisingMechanism.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Service) ^ ContentComparer.HashCode(Parameters);
        }
    }

    /// <summary>
    /// Assignment of a Network Interface object to a Network Application
    /// object. Also specifies associated Network Advertising mechanism(s).
    /// </summary>
    public class OcaNetworkInterfaceAssignment : OCP1.IDataType
    {

        /// <summary>
        /// Internal ID of Network Assignment. Unique within the instance of
        /// OcaMediaTransportApplication (or subclass) that owns the Assignment.
        /// </summary>
        public System.UInt16 ID;

        /// <summary>
        /// ONo of the Network Interface
        /// </summary>
        public System.UInt32 NetworkInterfaceONo;

        /// <summary>
        /// Assignment-specific parameters. Format depends on application. For
        /// example, IP-based applications can use this field to designate the IP
        /// port being used.
        /// </summary>
        public System.Byte[] NetworkBindingParameters;

        /// <summary>
        /// List of identities of security keys that apply to this assignment.
        /// Assumes the identities refer to private shared keys registered in
        /// OcaSecurityManager.
        /// </summary>
        public System.String[] SecurityKeyIdentities;

        /// <summary>
        /// List of advertising mechanisms associated with this Assignment. May be
        /// empty.
        /// </summary>
        public OcaNetworkAdvertisingMechanism[] AdvertisingMechanisms;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaNetworkInterfaceAssignment() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaNetworkInterfaceAssignment(System.UInt16 ID, System.UInt32 NetworkInterfaceONo, System.Byte[] NetworkBindingParameters, System.String[] SecurityKeyIdentities, OcaNetworkAdvertisingMechanism[] AdvertisingMechanisms)
        {
            this.ID = ID;
            this.NetworkInterfaceONo = NetworkInterfaceONo;
            this.NetworkBindingParameters = NetworkBindingParameters;
            this.SecurityKeyIdentities = SecurityKeyIdentities;
            this.AdvertisingMechanisms = AdvertisingMechanisms;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaNetworkInterfaceAssignment' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaNetworkInterfaceAssignment v)
        {
            System.UInt16 ID;
            System.UInt32 NetworkInterfaceONo;
            System.Byte[] NetworkBindingParameters;
            System.String[] SecurityKeyIdentities;
            OcaNetworkAdvertisingMechanism[] AdvertisingMechanisms;
            pos = OCP1.DecodeUInt16(buffer, pos, out ID);
            pos = OCP1.DecodeUInt32(buffer, pos, out NetworkInterfaceONo);
            pos = OCP1.DecodeBlob(buffer, pos, out NetworkBindingParameters);
            pos = OCP1.DecodeArray<System.String>(buffer, pos, out SecurityKeyIdentities, OCP1.DecodeString);
            pos = OCP1.DecodeArray<OcaNetworkAdvertisingMechanism>(buffer, pos, out AdvertisingMechanisms, OcaNetworkAdvertisingMechanism.OCP1Decode);
            v = new OcaNetworkInterfaceAssignment(ID, NetworkInterfaceONo, NetworkBindingParameters, SecurityKeyIdentities, AdvertisingMechanisms);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaNetworkInterfaceAssignment' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += 4;
            bytes += OCP1.EncodedLengthBlob(NetworkBindingParameters);
            bytes += OCP1.EncodedLengthArray<System.String>(SecurityKeyIdentities, OCP1.EncodedLengthString);
            bytes += OCP1.EncodedLengthArray<OcaNetworkAdvertisingMechanism>(AdvertisingMechanisms, OcaNetworkAdvertisingMechanism.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaNetworkInterfaceAssignment v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, ID);
            pos = OCP1.EncodeUInt32(buffer, pos, NetworkInterfaceONo);
            pos = OCP1.EncodeBlob(buffer, pos, NetworkBindingParameters);
            pos = OCP1.EncodeArray<System.String>(buffer, pos, SecurityKeyIdentities, OCP1.EncodeString);
            pos = OCP1.EncodeArray<OcaNetworkAdvertisingMechanism>(buffer, pos, AdvertisingMechanisms, OcaNetworkAdvertisingMechanism.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaNetworkInterfaceAssignment v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaNetworkInterfaceAssignment' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaNetworkInterfaceAssignment tmp = (OcaNetworkInterfaceAssignment)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(NetworkInterfaceONo, tmp.NetworkInterfaceONo) && ContentComparer.AreEqual(NetworkBindingParameters, tmp.NetworkBindingParameters) && ContentComparer.AreEqual(SecurityKeyIdentities, tmp.SecurityKeyIdentities) && ContentComparer.AreEqual(AdvertisingMechanisms, tmp.AdvertisingMechanisms);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkInterfaceAssignment.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(NetworkInterfaceONo) ^ ContentComparer.HashCode(NetworkBindingParameters) ^ ContentComparer.HashCode(SecurityKeyIdentities) ^ ContentComparer.HashCode(AdvertisingMechanisms);
        }
    }

    /// <summary>
    /// Media transport application's transport timing parameters
    /// </summary>
    public struct OcaMediaTransportTimingParameters : OCP1.IDataType
    {

        /// <summary>
        /// Minimum receive buffer capacity in floating-point seconds
        /// </summary>
        public System.Single MinReceiveBufferCapacity;

        /// <summary>
        /// Maximum receive buffer capacity in floating-point seconds
        /// </summary>
        public System.Single MaxReceiveBufferCapacity;

        /// <summary>
        /// Transmission time variation in floating-point seconds
        /// </summary>
        public System.Single TransmissionTimeVariation;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaTransportTimingParameters(System.Single MinReceiveBufferCapacity, System.Single MaxReceiveBufferCapacity, System.Single TransmissionTimeVariation)
        {
            this.MinReceiveBufferCapacity = MinReceiveBufferCapacity;
            this.MaxReceiveBufferCapacity = MaxReceiveBufferCapacity;
            this.TransmissionTimeVariation = TransmissionTimeVariation;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaTransportTimingParameters' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaTransportTimingParameters v)
        {
            System.Single MinReceiveBufferCapacity;
            System.Single MaxReceiveBufferCapacity;
            System.Single TransmissionTimeVariation;
            pos = OCP1.DecodeSingle(buffer, pos, out MinReceiveBufferCapacity);
            pos = OCP1.DecodeSingle(buffer, pos, out MaxReceiveBufferCapacity);
            pos = OCP1.DecodeSingle(buffer, pos, out TransmissionTimeVariation);
            v = new OcaMediaTransportTimingParameters(MinReceiveBufferCapacity, MaxReceiveBufferCapacity, TransmissionTimeVariation);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaTransportTimingParameters' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 12;
        }

        public static uint OCP1EncodedLength(OcaMediaTransportTimingParameters v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeSingle(buffer, pos, MinReceiveBufferCapacity);
            pos = OCP1.EncodeSingle(buffer, pos, MaxReceiveBufferCapacity);
            pos = OCP1.EncodeSingle(buffer, pos, TransmissionTimeVariation);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaTransportTimingParameters v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaTransportTimingParameters' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaTransportTimingParameters tmp = (OcaMediaTransportTimingParameters)o;

            return ContentComparer.AreEqual(MinReceiveBufferCapacity, tmp.MinReceiveBufferCapacity) && ContentComparer.AreEqual(MaxReceiveBufferCapacity, tmp.MaxReceiveBufferCapacity) && ContentComparer.AreEqual(TransmissionTimeVariation, tmp.TransmissionTimeVariation);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaTransportTimingParameters.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(MinReceiveBufferCapacity) ^ ContentComparer.HashCode(MaxReceiveBufferCapacity) ^ ContentComparer.HashCode(TransmissionTimeVariation);
        }
    }

    /// <summary>
    /// Filter parameters for OcaCountersetNotifier.
    /// </summary>
    public class OcaCounterNotifierFilterParameters : OCP1.IDataType
    {

        /// <summary>
        /// Threshold comparison value. If Operator is zero, no threshold test is
        /// performed. See description of class OcaCounterNotifier.
        /// </summary>
        public System.UInt64 Threshold;

        /// <summary>
        /// Type of threshold comparison. See description of class
        /// OcaCounterNotifier.
        /// </summary>
        public OcaRelationalOperator Operator;

        /// <summary>
        /// Period for periodic updates, in seconds. Zero value means no periodic
        /// updates. See description of class OcaCounterNotifier.
        /// </summary>
        public System.Single Period;

        /// <summary>
        /// Count increment for "every-n-counts" updates. Absolute value, applies
        /// when counter changes by +n or -n. Zero value means no "every-n"
        /// notifications. See description of class OcaCounterNotifier.
        /// </summary>
        public System.UInt64 CountDelta;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaCounterNotifierFilterParameters() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaCounterNotifierFilterParameters(System.UInt64 Threshold, OcaRelationalOperator Operator, System.Single Period, System.UInt64 CountDelta)
        {
            this.Threshold = Threshold;
            this.Operator = Operator;
            this.Period = Period;
            this.CountDelta = CountDelta;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaCounterNotifierFilterParameters' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaCounterNotifierFilterParameters v)
        {
            System.UInt64 Threshold;
            OcaRelationalOperator Operator;
            System.Single Period;
            System.UInt64 CountDelta;
            pos = OCP1.DecodeUInt64(buffer, pos, out Threshold);
            pos = EncodersOcaRelationalOperator.OCP1Decode(buffer, pos, out Operator);
            pos = OCP1.DecodeSingle(buffer, pos, out Period);
            pos = OCP1.DecodeUInt64(buffer, pos, out CountDelta);
            v = new OcaCounterNotifierFilterParameters(Threshold, Operator, Period, CountDelta);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaCounterNotifierFilterParameters' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 21;
        }

        public static uint OCP1EncodedLength(OcaCounterNotifierFilterParameters v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt64(buffer, pos, Threshold);
            pos = EncodersOcaRelationalOperator.OCP1Encode(buffer, pos, Operator);
            pos = OCP1.EncodeSingle(buffer, pos, Period);
            pos = OCP1.EncodeUInt64(buffer, pos, CountDelta);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaCounterNotifierFilterParameters v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaCounterNotifierFilterParameters' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaCounterNotifierFilterParameters tmp = (OcaCounterNotifierFilterParameters)o;

            return ContentComparer.AreEqual(Threshold, tmp.Threshold) && ContentComparer.AreEqual(Operator, tmp.Operator) && ContentComparer.AreEqual(Period, tmp.Period) && ContentComparer.AreEqual(CountDelta, tmp.CountDelta);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaCounterNotifierFilterParameters.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(Threshold) ^ ContentComparer.HashCode(Operator) ^ ContentComparer.HashCode(Period) ^ ContentComparer.HashCode(CountDelta);
        }
    }

    /// <summary>
    /// Availability states of a Media Clock
    /// </summary>
    public enum OcaMediaClockAvailability : byte
    {
        /// <summary>
        /// Media Clock is unavailable.
        /// </summary>
        Unavailable = 0,
        /// <summary>
        /// Media Clock is available.
        /// </summary>
        Available = 1,
        _Min = 0,
        _Max = 1,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaClockAvailability.
    /// </summary>
    public static class EncodersOcaMediaClockAvailability
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaClockAvailability.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaClockAvailability v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaClockAvailability. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaClockAvailability._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaClockAvailability v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaClockAvailability._Min && tmp <= (byte)OcaMediaClockAvailability._Max)
                v = (OcaMediaClockAvailability)tmp;
            else
                v = OcaMediaClockAvailability._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaClockAvailability.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaClockAvailability v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Media Clock nominal rate and associated parameters.
    /// </summary>
    public class OcaMediaClockRate : OCP1.IDataType
    {

        /// <summary>
        /// Nominal clock rate, in hertz.
        /// </summary>
        public System.Single NominalRate;

        /// <summary>
        /// Pull range in hertz. Not all clock types will specify this. Use IEEE NaN
        /// for an unspecified value (OcaFrequency is IEEE floating-point).
        /// </summary>
        public System.Single PullRange;

        /// <summary>
        /// Accuracy in ppm. Not all clock types will specify this. Use IEEE NaN for
        /// an unspecified value.
        /// </summary>
        public System.Single Accuracy;

        /// <summary>
        /// Maximum jitter in ppm. Not all clock types will specify this. Use IEEE
        /// NaN foran unspecified value.
        /// </summary>
        public System.Single JitterMax;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaMediaClockRate() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaMediaClockRate(System.Single NominalRate, System.Single PullRange, System.Single Accuracy, System.Single JitterMax)
        {
            this.NominalRate = NominalRate;
            this.PullRange = PullRange;
            this.Accuracy = Accuracy;
            this.JitterMax = JitterMax;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaMediaClockRate' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaMediaClockRate v)
        {
            System.Single NominalRate;
            System.Single PullRange;
            System.Single Accuracy;
            System.Single JitterMax;
            pos = OCP1.DecodeSingle(buffer, pos, out NominalRate);
            pos = OCP1.DecodeSingle(buffer, pos, out PullRange);
            pos = OCP1.DecodeSingle(buffer, pos, out Accuracy);
            pos = OCP1.DecodeSingle(buffer, pos, out JitterMax);
            v = new OcaMediaClockRate(NominalRate, PullRange, Accuracy, JitterMax);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaMediaClockRate' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 16;
        }

        public static uint OCP1EncodedLength(OcaMediaClockRate v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeSingle(buffer, pos, NominalRate);
            pos = OCP1.EncodeSingle(buffer, pos, PullRange);
            pos = OCP1.EncodeSingle(buffer, pos, Accuracy);
            pos = OCP1.EncodeSingle(buffer, pos, JitterMax);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaMediaClockRate v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaMediaClockRate' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaMediaClockRate tmp = (OcaMediaClockRate)o;

            return ContentComparer.AreEqual(NominalRate, tmp.NominalRate) && ContentComparer.AreEqual(PullRange, tmp.PullRange) && ContentComparer.AreEqual(Accuracy, tmp.Accuracy) && ContentComparer.AreEqual(JitterMax, tmp.JitterMax);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaClockRate.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(NominalRate) ^ ContentComparer.HashCode(PullRange) ^ ContentComparer.HashCode(Accuracy) ^ ContentComparer.HashCode(JitterMax);
        }
    }

    /// <summary>
    /// Types of time references. This datatype is deprecated as of AES70-2023.
    /// </summary>
    public enum OcaTimeReferenceType : byte
    {
        /// <summary>
        /// Time reference is undefined.
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Time reference is internal to device.
        /// </summary>
        Local = 1,
        /// <summary>
        /// Time reference is private to the application.
        /// </summary>
        Private = 2,
        /// <summary>
        /// Time reference is International Atomic Time
        /// </summary>
        TAI = 3,
        /// <summary>
        /// Proprietary time references start here.
        /// </summary>
        ExpansionBase = 128,
        _Min = 0,
        _Max = 128,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTimeReferenceType.
    /// </summary>
    public static class EncodersOcaTimeReferenceType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTimeReferenceType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTimeReferenceType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTimeReferenceType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTimeReferenceType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTimeReferenceType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTimeReferenceType._Min && tmp <= (byte)OcaTimeReferenceType._Max)
                v = (OcaTimeReferenceType)tmp;
            else
                v = OcaTimeReferenceType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTimeReferenceType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTimeReferenceType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Types of time sources. See RFC7273 particularly sections 4.4-4.8 .
    /// </summary>
    public enum OcaTimeProtocol : byte
    {
        /// <summary>
        /// Time protocol is undefined.
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Time reference is inside device, so no network time protocol is used.
        /// </summary>
        None = 1,
        /// <summary>
        /// Time protocol is not a public standard.
        /// </summary>
        Private = 2,
        /// <summary>
        /// Time protocol is Network Time Protocol.
        /// </summary>
        NTP = 3,
        /// <summary>
        /// Time protocol is Simple Network Time Protocol.
        /// </summary>
        SNTP = 4,
        /// <summary>
        /// Time protocol is PTP (IEEE 1588), older version.
        /// </summary>
        IEEE1588_2002 = 5,
        /// <summary>
        /// Time protocol is PTP (IEEE 1588), newer version.
        /// </summary>
        IEEE1588_2008 = 6,
        /// <summary>
        /// Time protocol is IEEE 802.1as.
        /// </summary>
        IEEE_802_1AS = 7,
        /// <summary>
        /// Time protocol is derived from a stream endpoint.
        /// </summary>
        StreamEndpoint = 8,
        /// <summary>
        /// Time protocol is AES11 - see [AES11].
        /// </summary>
        AES11 = 9,
        /// <summary>
        /// Time protocol is Genlock
        /// </summary>
        Genlock = 10,
        /// <summary>
        /// Proprietary additions start here.
        /// </summary>
        ExpansionBase = 128,
        _Min = 0,
        _Max = 128,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTimeProtocol.
    /// </summary>
    public static class EncodersOcaTimeProtocol
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTimeProtocol.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTimeProtocol v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTimeProtocol. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTimeProtocol._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTimeProtocol v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTimeProtocol._Min && tmp <= (byte)OcaTimeProtocol._Max)
                v = (OcaTimeProtocol)tmp;
            else
                v = OcaTimeProtocol._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTimeProtocol.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTimeProtocol v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Types of time delivery mechanisms. See [RFC 7273] for a detailed
    /// discussion of time sources , particularly sections 4.4-4.8. See the
    /// various time delivery method specifications (e.g. [IEEE-1588] (PTP) [RFC
    /// 5905] (NTP) [AES11] for more details.
    /// </summary>
    public enum OcaTimeDeliveryMechanism : byte
    {
        /// <summary>
        /// Time delivery mechanism is undefined.
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Time reference is inside device..
        /// </summary>
        Local = 1,
        /// <summary>
        /// Time delivery mechanism is not a public standard or specification.
        /// </summary>
        Private = 2,
        /// <summary>
        /// Time delivery mechanism is Network Time Protocol. [RFC 5905]
        /// </summary>
        NTP = 3,
        /// <summary>
        /// Time delivery mechanism is Simple Network Time Protocol. [RFC 5905]
        /// </summary>
        SNTP = 4,
        /// <summary>
        /// Time delivery mechanism is IEEE1588-2002.
        /// </summary>
        IEEE1588_2002 = 5,
        /// <summary>
        /// Time delivery mechanism is IEEE 1588-2008.
        /// </summary>
        IEEE1588_2008 = 6,
        /// <summary>
        /// Time delivery mechanism is IEEE 1588-2019.
        /// </summary>
        IEEE1588_2019 = 7,
        /// <summary>
        /// Time delivery mechanism is IEEE 802.1AS, a profile of IEEE 1588-2008.
        /// </summary>
        IEEE8021AS = 8,
        /// <summary>
        /// Time delivery mechanism is an internal link to a stream endpoint that
        /// knows the time. See datatype OcaTimeDeliveryParameters_StreamEndpoint.
        /// </summary>
        StreamEndpoint = 9,
        /// <summary>
        /// Time delivery mechanism is AES11. See [AES11].
        /// </summary>
        AES11 = 11,
        /// <summary>
        /// Time delivery mechanism is a terrestrial radio signal.
        /// </summary>
        TerrestrialRadio = 12,
        /// <summary>
        /// Time delivery mechanism is the U.S. Global Positioning System (GPS).
        /// </summary>
        GPS = 13,
        /// <summary>
        /// Time delivery mechanism is the European Galileo global positioning
        /// system.
        /// </summary>
        Galileo = 14,
        /// <summary>
        /// Time delivery mechanism is the Russian GLONASS global positioning
        /// system.
        /// </summary>
        GLONASS = 15,
        /// <summary>
        /// Time delivery mechanism is the Chinese Beidou global positioning system.
        /// </summary>
        Beidou = 16,
        /// <summary>
        /// Time delivery mechanism is the Indian INRSS global positioning system.
        /// </summary>
        INRSS = 17,
        /// <summary>
        /// Proprietary additions start here.
        /// </summary>
        ExpansionBase = 128,
        /// <summary>
        /// Time reference is inside device. Name chanaged to "Local" in AES70-2023.
        /// </summary>
        None = 1,
        /// <summary>
        /// Time delivery mechanism is IEEE 1588v1, aka IEEE1588-2002. Name chanaged
        /// to "IEEE1588_2002" in AES70-2023.
        /// </summary>
        IEEE1588v1 = 5,
        /// <summary>
        /// Time delivery mechanism is IEEE 1588v2, aka IEEE1588-2008. Name chanaged
        /// to "IEEE1588_2008" in AES70-2023.
        /// </summary>
        IEEE1588v2 = 6,
        /// <summary>
        /// Time delivery mechanism is IEEE 1588v 2.1, aka IEEE1588-2019. Name
        /// chanaged to "IEEE1588_2019" in AES70-2023.
        /// </summary>
        IEEE1588v2_1 = 7,
        _Min = 0,
        _Max = 128,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTimeDeliveryMechanism.
    /// </summary>
    public static class EncodersOcaTimeDeliveryMechanism
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTimeDeliveryMechanism.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTimeDeliveryMechanism v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTimeDeliveryMechanism. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTimeDeliveryMechanism._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTimeDeliveryMechanism v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTimeDeliveryMechanism._Min && tmp <= (byte)OcaTimeDeliveryMechanism._Max)
                v = (OcaTimeDeliveryMechanism)tmp;
            else
                v = OcaTimeDeliveryMechanism._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTimeDeliveryMechanism.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTimeDeliveryMechanism v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Availability states of a time source
    /// </summary>
    public enum OcaTimeSourceAvailability : byte
    {
        /// <summary>
        /// Time source is unavailable.
        /// </summary>
        Unavailable = 0,
        /// <summary>
        /// Time source is available.
        /// </summary>
        Available = 1,
        _Min = 0,
        _Max = 1,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTimeSourceAvailability.
    /// </summary>
    public static class EncodersOcaTimeSourceAvailability
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTimeSourceAvailability.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTimeSourceAvailability v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTimeSourceAvailability. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTimeSourceAvailability._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTimeSourceAvailability v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTimeSourceAvailability._Min && tmp <= (byte)OcaTimeSourceAvailability._Max)
                v = (OcaTimeSourceAvailability)tmp;
            else
                v = OcaTimeSourceAvailability._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTimeSourceAvailability.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTimeSourceAvailability v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Synchronization status of a time source.
    /// </summary>
    public enum OcaTimeSourceSyncStatus : byte
    {
        /// <summary>
        /// Synchronization state is undefined.
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Time source is not synchronized to reference.
        /// </summary>
        Unsynchronized = 1,
        /// <summary>
        /// Time source is attempting to synchronize to reference.
        /// </summary>
        Synchronizing = 2,
        /// <summary>
        /// Time source is synchronized with reference.
        /// </summary>
        Synchronized = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaTimeSourceSyncStatus.
    /// </summary>
    public static class EncodersOcaTimeSourceSyncStatus
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaTimeSourceSyncStatus.
        /// </summary>
        public static uint OCP1EncodedLength(OcaTimeSourceSyncStatus v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaTimeSourceSyncStatus. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaTimeSourceSyncStatus._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaTimeSourceSyncStatus v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaTimeSourceSyncStatus._Min && tmp <= (byte)OcaTimeSourceSyncStatus._Max)
                v = (OcaTimeSourceSyncStatus)tmp;
            else
                v = OcaTimeSourceSyncStatus._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaTimeSourceSyncStatus.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaTimeSourceSyncStatus v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Bitset describing which bounds of an OcaInterval have been specified,
    /// and whether each specified bound is inclusive or exclusive. Bitset
    /// values have the following meanings: MinOmitted: 0 if Min is specified, 1
    /// if omitted MaxOmitted: 0 if Max is specified, 1 if omitted MinInclusive:
    /// 0 if Min is an exclusive bound, 1 if inclusive MaxInclusive: 0 if Max is
    /// an exclusive bound, 1 if inclusive Thus , for OcaInterval = {Min, Max,
    /// Bounds}, and where a means any bit value - 1 or 0 x means any number Q
    /// designates the quantity under test: {x,x,0b0000} = empty interval
    /// {x,x,0baa11} = whole number line {10,40,0b0000} = 10 &lt; Q &lt; 40
    /// {10,40,0b1100} = 10 &lt;= Q &lt;= 40 {10,x,0ba110} = 10 &lt;= Q
    /// {10,x,0ba010} = 10 &lt; Q
    /// </summary>
    public class OcaIntervalBounds : OcaBitSet16
    {
        public OcaIntervalBounds() : base()
        {
        }

        public OcaIntervalBounds(ushort data) : base(data)
        {
        }

        /// <summary>
        /// TRUE if and only if Min is omitted
        /// </summary>
        public bool MinOmitted
        {
            get
            {
                return this[0];
            }
            set
            {
                this[0] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Max is omitted
        /// </summary>
        public bool MaxOmitted
        {
            get
            {
                return this[1];
            }
            set
            {
                this[1] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Min is inclusive
        /// </summary>
        public bool MinInclusive
        {
            get
            {
                return this[2];
            }
            set
            {
                this[2] = value;
            }
        }

        /// <summary>
        /// TRUE if and only if Max is inclusive
        /// </summary>
        public bool MaxInclusive
        {
            get
            {
                return this[3];
            }
            set
            {
                this[3] = value;
            }
        }
    }

    /// <summary>
    /// A general-purpose Counter. See [AES70-1(Counters and Countersets)].
    /// </summary>
    public class OcaCounter : OCP1.IDataType
    {

        /// <summary>
        /// Counter identifier. Unique within enclosing Counterset.
        /// </summary>
        public System.UInt16 ID;

        /// <summary>
        /// The count.
        /// </summary>
        public System.UInt64 Value;

        /// <summary>
        /// Value that a reset sets in the Counter.
        /// </summary>
        public System.UInt64 InitialValue;

        /// <summary>
        /// Readonly name of Counter's function in context. Values beginning with
        /// "oca" in any character case shall be reserved for AES use.
        /// </summary>
        public System.String Role;

        /// <summary>
        /// List of ONos of Notifiers attached to this Counter. May be empty.
        /// </summary>
        public System.UInt32[] Notifiers;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaCounter() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaCounter(System.UInt16 ID, System.UInt64 Value, System.UInt64 InitialValue, System.String Role, System.UInt32[] Notifiers)
        {
            this.ID = ID;
            this.Value = Value;
            this.InitialValue = InitialValue;
            this.Role = Role;
            this.Notifiers = Notifiers;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaCounter' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaCounter v)
        {
            System.UInt16 ID;
            System.UInt64 Value;
            System.UInt64 InitialValue;
            System.String Role;
            System.UInt32[] Notifiers;
            pos = OCP1.DecodeUInt16(buffer, pos, out ID);
            pos = OCP1.DecodeUInt64(buffer, pos, out Value);
            pos = OCP1.DecodeUInt64(buffer, pos, out InitialValue);
            pos = OCP1.DecodeString(buffer, pos, out Role);
            pos = OCP1.DecodeArray<System.UInt32>(buffer, pos, out Notifiers, OCP1.DecodeUInt32);
            v = new OcaCounter(ID, Value, InitialValue, Role, Notifiers);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaCounter' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += 8;
            bytes += 8;
            bytes += OCP1.EncodedLengthString(Role);
            bytes += OCP1.EncodedLengthArray<System.UInt32>(Notifiers, OCP1.EncodedLengthUInt32);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaCounter v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, ID);
            pos = OCP1.EncodeUInt64(buffer, pos, Value);
            pos = OCP1.EncodeUInt64(buffer, pos, InitialValue);
            pos = OCP1.EncodeString(buffer, pos, Role);
            pos = OCP1.EncodeArray<System.UInt32>(buffer, pos, Notifiers, OCP1.EncodeUInt32);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaCounter v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaCounter' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaCounter tmp = (OcaCounter)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(Value, tmp.Value) && ContentComparer.AreEqual(InitialValue, tmp.InitialValue) && ContentComparer.AreEqual(Role, tmp.Role) && ContentComparer.AreEqual(Notifiers, tmp.Notifiers);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaCounter.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(Value) ^ ContentComparer.HashCode(InitialValue) ^ ContentComparer.HashCode(Role) ^ ContentComparer.HashCode(Notifiers);
        }
    }

    /// <summary>
    /// A set of Counters
    /// </summary>
    public class OcaCounterSet : OCP1.IDataType
    {

        /// <summary>
        /// Nonvolatile, unique identifier of this Counterset within this Device.
        /// </summary>
        public System.Byte[] ID;

        /// <summary>
        /// List of Counters in this Counterset.
        /// </summary>
        public OcaCounter[] Counters;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaCounterSet() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaCounterSet(System.Byte[] ID, OcaCounter[] Counters)
        {
            this.ID = ID;
            this.Counters = Counters;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaCounterSet' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaCounterSet v)
        {
            System.Byte[] ID;
            OcaCounter[] Counters;
            pos = OCP1.DecodeBlob(buffer, pos, out ID);
            pos = OCP1.DecodeArray<OcaCounter>(buffer, pos, out Counters, OcaCounter.OCP1Decode);
            v = new OcaCounterSet(ID, Counters);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaCounterSet' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlob(ID);
            bytes += OCP1.EncodedLengthArray<OcaCounter>(Counters, OcaCounter.OCP1EncodedLength);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaCounterSet v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlob(buffer, pos, ID);
            pos = OCP1.EncodeArray<OcaCounter>(buffer, pos, Counters, OcaCounter.OCP1Encoder);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaCounterSet v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaCounterSet' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaCounterSet tmp = (OcaCounterSet)o;

            return ContentComparer.AreEqual(ID, tmp.ID) && ContentComparer.AreEqual(Counters, tmp.Counters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaCounterSet.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ID) ^ ContentComparer.HashCode(Counters);
        }
    }

    /// <summary>
    /// ID of a system interface used by a network. Format is data network type
    /// dependent.
    /// </summary>
    public class OcaNetworkSystemInterfaceID : OCP1.IDataType
    {

        /// <summary>
        /// Operating system handle for the interface the network uses to do I/O.
        /// </summary>
        public System.Byte[] SystemInterfaceHandle;

        /// <summary>
        /// The data network address that corresponds to this system interface.
        /// </summary>
        public System.Byte[] MyNetworkAddress;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaNetworkSystemInterfaceID() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaNetworkSystemInterfaceID(System.Byte[] SystemInterfaceHandle, System.Byte[] MyNetworkAddress)
        {
            this.SystemInterfaceHandle = SystemInterfaceHandle;
            this.MyNetworkAddress = MyNetworkAddress;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaNetworkSystemInterfaceID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaNetworkSystemInterfaceID v)
        {
            System.Byte[] SystemInterfaceHandle;
            System.Byte[] MyNetworkAddress;
            pos = OCP1.DecodeBlob(buffer, pos, out SystemInterfaceHandle);
            pos = OCP1.DecodeBlob(buffer, pos, out MyNetworkAddress);
            v = new OcaNetworkSystemInterfaceID(SystemInterfaceHandle, MyNetworkAddress);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaNetworkSystemInterfaceID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlob(SystemInterfaceHandle);
            bytes += OCP1.EncodedLengthBlob(MyNetworkAddress);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaNetworkSystemInterfaceID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlob(buffer, pos, SystemInterfaceHandle);
            pos = OCP1.EncodeBlob(buffer, pos, MyNetworkAddress);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaNetworkSystemInterfaceID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaNetworkSystemInterfaceID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaNetworkSystemInterfaceID tmp = (OcaNetworkSystemInterfaceID)o;

            return ContentComparer.AreEqual(SystemInterfaceHandle, tmp.SystemInterfaceHandle) && ContentComparer.AreEqual(MyNetworkAddress, tmp.MyNetworkAddress);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkSystemInterfaceID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(SystemInterfaceHandle) ^ ContentComparer.HashCode(MyNetworkAddress);
        }
    }

    /// <summary>
    /// Historical statistics of the network.
    /// </summary>
    public struct OcaNetworkStatistics : OCP1.IDataType
    {

        /// <summary>
        /// The number of receiver packet errors.
        /// </summary>
        public System.UInt32 rxPacketErrors;

        /// <summary>
        /// The number of transmitter packet errors.
        /// </summary>
        public System.UInt32 txPacketErrors;

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaNetworkStatistics(System.UInt32 rxPacketErrors, System.UInt32 txPacketErrors)
        {
            this.rxPacketErrors = rxPacketErrors;
            this.txPacketErrors = txPacketErrors;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaNetworkStatistics' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaNetworkStatistics v)
        {
            System.UInt32 rxPacketErrors;
            System.UInt32 txPacketErrors;
            pos = OCP1.DecodeUInt32(buffer, pos, out rxPacketErrors);
            pos = OCP1.DecodeUInt32(buffer, pos, out txPacketErrors);
            v = new OcaNetworkStatistics(rxPacketErrors, txPacketErrors);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaNetworkStatistics' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 8;
        }

        public static uint OCP1EncodedLength(OcaNetworkStatistics v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, rxPacketErrors);
            pos = OCP1.EncodeUInt32(buffer, pos, txPacketErrors);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaNetworkStatistics v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaNetworkStatistics' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaNetworkStatistics tmp = (OcaNetworkStatistics)o;

            return ContentComparer.AreEqual(rxPacketErrors, tmp.rxPacketErrors) && ContentComparer.AreEqual(txPacketErrors, tmp.txPacketErrors);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkStatistics.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(rxPacketErrors) ^ ContentComparer.HashCode(txPacketErrors);
        }
    }

    /// <summary>
    /// A signal source or sink connector at the far end of a stream - normally,
    /// in another device. Not all of the fields of this datatype need be used.
    /// The fields used will depend on remote device type, media transport
    /// network type, and media transport implementation. Normal usage scenarios
    /// are: - Unicast input or output: The OcaStream object is instantiated in
    /// an OcaStreamConnector object in the local device, and it links to an
    /// OcaStreamConnector object in a remote device. - Multicast input: The
    /// OcaStream object is instantiated in an OcaStreamConnector object in the
    /// local device, and, it may or may not link to an OcaStreamConnector
    /// object in a remote device. - Multicast output: The OcaStream object is
    /// instantiated in an OcaStreamConnector object in the local device, but in
    /// this case does not link to any specific remote connector object.
    /// </summary>
    public class OcaStreamConnectorIdentification : OCP1.IDataType
    {

        /// <summary>
        /// Public name or binary ID of host in which this connector resides.
        /// </summary>
        public System.Byte[] HostID;

        /// <summary>
        /// Network address of host in which this connector resides.
        /// </summary>
        public System.Byte[] NetworkAddress;

        /// <summary>
        /// Public name or binary ID of node within the host to which this connector
        /// belongs.
        /// </summary>
        public System.Byte[] NodeID;

        /// <summary>
        /// Public name or binary ID of this stream connector.
        /// </summary>
        public System.Byte[] StreamConnectorID;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaStreamConnectorIdentification() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaStreamConnectorIdentification(System.Byte[] HostID, System.Byte[] NetworkAddress, System.Byte[] NodeID, System.Byte[] StreamConnectorID)
        {
            this.HostID = HostID;
            this.NetworkAddress = NetworkAddress;
            this.NodeID = NodeID;
            this.StreamConnectorID = StreamConnectorID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaStreamConnectorIdentification' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaStreamConnectorIdentification v)
        {
            System.Byte[] HostID;
            System.Byte[] NetworkAddress;
            System.Byte[] NodeID;
            System.Byte[] StreamConnectorID;
            pos = OCP1.DecodeBlob(buffer, pos, out HostID);
            pos = OCP1.DecodeBlob(buffer, pos, out NetworkAddress);
            pos = OCP1.DecodeBlob(buffer, pos, out NodeID);
            pos = OCP1.DecodeBlob(buffer, pos, out StreamConnectorID);
            v = new OcaStreamConnectorIdentification(HostID, NetworkAddress, NodeID, StreamConnectorID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaStreamConnectorIdentification' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlob(HostID);
            bytes += OCP1.EncodedLengthBlob(NetworkAddress);
            bytes += OCP1.EncodedLengthBlob(NodeID);
            bytes += OCP1.EncodedLengthBlob(StreamConnectorID);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaStreamConnectorIdentification v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlob(buffer, pos, HostID);
            pos = OCP1.EncodeBlob(buffer, pos, NetworkAddress);
            pos = OCP1.EncodeBlob(buffer, pos, NodeID);
            pos = OCP1.EncodeBlob(buffer, pos, StreamConnectorID);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaStreamConnectorIdentification v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaStreamConnectorIdentification' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaStreamConnectorIdentification tmp = (OcaStreamConnectorIdentification)o;

            return ContentComparer.AreEqual(HostID, tmp.HostID) && ContentComparer.AreEqual(NetworkAddress, tmp.NetworkAddress) && ContentComparer.AreEqual(NodeID, tmp.NodeID) && ContentComparer.AreEqual(StreamConnectorID, tmp.StreamConnectorID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaStreamConnectorIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(HostID) ^ ContentComparer.HashCode(NetworkAddress) ^ ContentComparer.HashCode(NodeID) ^ ContentComparer.HashCode(StreamConnectorID);
        }
    }

    /// <summary>
    /// Type of media endpoint: unicast or multicast.
    /// </summary>
    public enum OcaStreamType : byte
    {
        /// <summary>
        /// Unknown media endpoint type.
        /// </summary>
        None = 0,
        /// <summary>
        /// Unicast stream.
        /// </summary>
        Unicast = 1,
        /// <summary>
        /// Multicast stream
        /// </summary>
        Multicast = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaStreamType.
    /// </summary>
    public static class EncodersOcaStreamType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaStreamType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaStreamType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaStreamType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaStreamType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaStreamType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaStreamType._Min && tmp <= (byte)OcaStreamType._Max)
                v = (OcaStreamType)tmp;
            else
                v = OcaStreamType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaStreamType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaStreamType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Status options for a stream.
    /// </summary>
    public enum OcaStreamStatus : byte
    {
        /// <summary>
        /// Connection is not ready to transfer data.
        /// </summary>
        NotConnected = 0,
        /// <summary>
        /// Connection is ready for data transfer.
        /// </summary>
        Connected = 1,
        /// <summary>
        /// Connection is set up, but data transfer has been halted.
        /// </summary>
        Paused = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaStreamStatus.
    /// </summary>
    public static class EncodersOcaStreamStatus
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaStreamStatus.
        /// </summary>
        public static uint OCP1EncodedLength(OcaStreamStatus v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaStreamStatus. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaStreamStatus._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaStreamStatus v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaStreamStatus._Min && tmp <= (byte)OcaStreamStatus._Max)
                v = (OcaStreamStatus)tmp;
            else
                v = OcaStreamStatus._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaStreamStatus.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaStreamStatus v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// A single-channel or multichannel signal flow between a local stream
    /// connector (i.e. OcaStreamConnector instance) of an OcaStreamNetwork
    /// object in this node and another ("remote") stream connector. Normally,
    /// the remote stream connector is in another node. Each stream is
    /// unidirectional. With respect to the OcaStreamNetwork object in question,
    /// a stream is either: - Outbound: A signal flow from an output connector
    /// port in the OcaStreamNetwork object to an external destination; or -
    /// Inbound: A signal flow from an external source to an input connector in
    /// the OcaStreamNetwork object. An OcaStream object may represent either a
    /// unicast or a multicast stream. Any given OcaStreamConnector object may
    /// support multiple outbound flows, but not multiple inbound flows.
    /// </summary>
    public class OcaStream : OCP1.IDataType
    {

        /// <summary>
        /// Index of most recent error encountered.
        /// </summary>
        public System.UInt16 ErrorNumber;

        /// <summary>
        /// Public identifier of this stream.
        /// </summary>
        public System.Byte[] IDAdvertised;

        /// <summary>
        /// Index of this stream. Unique within owner OcaNetwork2 object.
        /// </summary>
        public System.UInt16 Index;

        /// <summary>
        /// Arbitrary user-settable name for this stream.
        /// </summary>
        public System.String Label;

        /// <summary>
        /// Object number of OcaStreamConnector object to which this stream is
        /// connected. A value of zero means the stream is not connected to any
        /// connector in this device.
        /// </summary>
        public System.UInt32 LocalConnectorONo;

        /// <summary>
        /// Traffic priority of stream. Values are network implementation dependant.
        /// </summary>
        public System.UInt16 Priority;

        /// <summary>
        /// Full identifier of the connector at the far end of this stream.
        /// </summary>
        public OcaStreamConnectorIdentification RemoteConnectorIdentification;

        /// <summary>
        /// True if and only if connection is secure.
        /// </summary>
        public System.Boolean Secure;

        /// <summary>
        /// Current status of the stream.
        /// </summary>
        public OcaStreamStatus Status;

        /// <summary>
        /// Stream parameters (encoding, sampling, etc). Details TBD
        /// </summary>
        public System.Byte[] StreamParameters;

        /// <summary>
        /// Unicast or multicast
        /// </summary>
        public OcaStreamType StreamType;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaStream() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaStream(System.UInt16 ErrorNumber, System.Byte[] IDAdvertised, System.UInt16 Index, System.String Label, System.UInt32 LocalConnectorONo, System.UInt16 Priority, OcaStreamConnectorIdentification RemoteConnectorIdentification, System.Boolean Secure, OcaStreamStatus Status, System.Byte[] StreamParameters, OcaStreamType StreamType)
        {
            this.ErrorNumber = ErrorNumber;
            this.IDAdvertised = IDAdvertised;
            this.Index = Index;
            this.Label = Label;
            this.LocalConnectorONo = LocalConnectorONo;
            this.Priority = Priority;
            this.RemoteConnectorIdentification = RemoteConnectorIdentification;
            this.Secure = Secure;
            this.Status = Status;
            this.StreamParameters = StreamParameters;
            this.StreamType = StreamType;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaStream' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaStream v)
        {
            System.UInt16 ErrorNumber;
            System.Byte[] IDAdvertised;
            System.UInt16 Index;
            System.String Label;
            System.UInt32 LocalConnectorONo;
            System.UInt16 Priority;
            OcaStreamConnectorIdentification RemoteConnectorIdentification;
            System.Boolean Secure;
            OcaStreamStatus Status;
            System.Byte[] StreamParameters;
            OcaStreamType StreamType;
            pos = OCP1.DecodeUInt16(buffer, pos, out ErrorNumber);
            pos = OCP1.DecodeBlob(buffer, pos, out IDAdvertised);
            pos = OCP1.DecodeUInt16(buffer, pos, out Index);
            pos = OCP1.DecodeString(buffer, pos, out Label);
            pos = OCP1.DecodeUInt32(buffer, pos, out LocalConnectorONo);
            pos = OCP1.DecodeUInt16(buffer, pos, out Priority);
            pos = OcaStreamConnectorIdentification.OCP1Decode(buffer, pos, out RemoteConnectorIdentification);
            pos = OCP1.DecodeBoolean(buffer, pos, out Secure);
            pos = EncodersOcaStreamStatus.OCP1Decode(buffer, pos, out Status);
            pos = OCP1.DecodeBlob(buffer, pos, out StreamParameters);
            pos = EncodersOcaStreamType.OCP1Decode(buffer, pos, out StreamType);
            v = new OcaStream(ErrorNumber, IDAdvertised, Index, Label, LocalConnectorONo, Priority, RemoteConnectorIdentification, Secure, Status, StreamParameters, StreamType);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaStream' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += OCP1.EncodedLengthBlob(IDAdvertised);
            bytes += 2;
            bytes += OCP1.EncodedLengthString(Label);
            bytes += 4;
            bytes += 2;
            bytes += RemoteConnectorIdentification.OCP1EncodedLength();
            bytes += 1;
            bytes += 1;
            bytes += OCP1.EncodedLengthBlob(StreamParameters);
            bytes += 1;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaStream v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, ErrorNumber);
            pos = OCP1.EncodeBlob(buffer, pos, IDAdvertised);
            pos = OCP1.EncodeUInt16(buffer, pos, Index);
            pos = OCP1.EncodeString(buffer, pos, Label);
            pos = OCP1.EncodeUInt32(buffer, pos, LocalConnectorONo);
            pos = OCP1.EncodeUInt16(buffer, pos, Priority);
            pos = RemoteConnectorIdentification.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeBoolean(buffer, pos, Secure);
            pos = EncodersOcaStreamStatus.OCP1Encode(buffer, pos, Status);
            pos = OCP1.EncodeBlob(buffer, pos, StreamParameters);
            pos = EncodersOcaStreamType.OCP1Encode(buffer, pos, StreamType);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaStream v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaStream' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaStream tmp = (OcaStream)o;

            return ContentComparer.AreEqual(ErrorNumber, tmp.ErrorNumber) && ContentComparer.AreEqual(IDAdvertised, tmp.IDAdvertised) && ContentComparer.AreEqual(Index, tmp.Index) && ContentComparer.AreEqual(Label, tmp.Label) && ContentComparer.AreEqual(LocalConnectorONo, tmp.LocalConnectorONo) && ContentComparer.AreEqual(Priority, tmp.Priority) && ContentComparer.AreEqual(RemoteConnectorIdentification, tmp.RemoteConnectorIdentification) && ContentComparer.AreEqual(Secure, tmp.Secure) && ContentComparer.AreEqual(Status, tmp.Status) && ContentComparer.AreEqual(StreamParameters, tmp.StreamParameters) && ContentComparer.AreEqual(StreamType, tmp.StreamType);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaStream.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(ErrorNumber) ^ ContentComparer.HashCode(IDAdvertised) ^ ContentComparer.HashCode(Index) ^ ContentComparer.HashCode(Label) ^ ContentComparer.HashCode(LocalConnectorONo) ^ ContentComparer.HashCode(Priority) ^ ContentComparer.HashCode(RemoteConnectorIdentification) ^ ContentComparer.HashCode(Secure) ^ ContentComparer.HashCode(Status) ^ ContentComparer.HashCode(StreamParameters) ^ ContentComparer.HashCode(StreamType);
        }
    }

    /// <summary>
    /// Lock states of media clocks.
    /// </summary>
    public enum OcaMediaClockLockState : byte
    {
        /// <summary>
        /// Lock state is undefined.
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Media clock is locked.
        /// </summary>
        Locked = 1,
        /// <summary>
        /// Media clock is attempting to lock.
        /// </summary>
        Synchronizing = 2,
        /// <summary>
        /// Media clock is free-running.
        /// </summary>
        FreeRun = 3,
        /// <summary>
        /// Media clock is stopped.
        /// </summary>
        Stopped = 4,
        _Min = 0,
        _Max = 4,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaClockLockState.
    /// </summary>
    public static class EncodersOcaMediaClockLockState
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaClockLockState.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaClockLockState v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaClockLockState. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaClockLockState._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaClockLockState v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaClockLockState._Min && tmp <= (byte)OcaMediaClockLockState._Max)
                v = (OcaMediaClockLockState)tmp;
            else
                v = OcaMediaClockLockState._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaClockLockState.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaClockLockState v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Types of media clocks.
    /// </summary>
    public enum OcaMediaClockType : byte
    {
        /// <summary>
        /// No network
        /// </summary>
        None = 0,
        /// <summary>
        /// Internal media clock
        /// </summary>
        Internal = 1,
        /// <summary>
        /// Network media clock
        /// </summary>
        Network = 2,
        /// <summary>
        /// External media clock input on this device
        /// </summary>
        External = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaMediaClockType.
    /// </summary>
    public static class EncodersOcaMediaClockType
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaMediaClockType.
        /// </summary>
        public static uint OCP1EncodedLength(OcaMediaClockType v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaMediaClockType. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaMediaClockType._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaMediaClockType v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaMediaClockType._Min && tmp <= (byte)OcaMediaClockType._Max)
                v = (OcaMediaClockType)tmp;
            else
                v = OcaMediaClockType._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaMediaClockType.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaMediaClockType v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Network status enum.
    /// </summary>
    public enum OcaNetworkStatus : byte
    {
        /// <summary>
        /// Status is not known for some reason.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Network is ready for data transfer.
        /// </summary>
        Ready = 1,
        /// <summary>
        /// Network is starting up.
        /// </summary>
        StartingUp = 2,
        /// <summary>
        /// Network has been stopped by a call to the Stop() method. All media
        /// connections and/or control sessions have been closed.
        /// </summary>
        Stopped = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkStatus.
    /// </summary>
    public static class EncodersOcaNetworkStatus
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkStatus.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkStatus v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkStatus. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkStatus._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkStatus v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkStatus._Min && tmp <= (byte)OcaNetworkStatus._Max)
                v = (OcaNetworkStatus)tmp;
            else
                v = OcaNetworkStatus._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkStatus.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkStatus v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Status options for a stream connector.
    /// </summary>
    public enum OcaStreamConnectorStatus : byte
    {
        /// <summary>
        /// Connector is not ready to transfer data.
        /// </summary>
        NotAvailable = 0,
        /// <summary>
        /// Connector is ready for data transfer but is not connected to any
        /// streams.
        /// </summary>
        Idle = 1,
        /// <summary>
        /// Connector is connected to at least one stream.
        /// </summary>
        Connected = 2,
        /// <summary>
        /// Connector is connected to at least one stream but data transfer has been
        /// halted by controller request.
        /// </summary>
        Paused = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaStreamConnectorStatus.
    /// </summary>
    public static class EncodersOcaStreamConnectorStatus
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaStreamConnectorStatus.
        /// </summary>
        public static uint OCP1EncodedLength(OcaStreamConnectorStatus v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaStreamConnectorStatus. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaStreamConnectorStatus._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaStreamConnectorStatus v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaStreamConnectorStatus._Min && tmp <= (byte)OcaStreamConnectorStatus._Max)
                v = (OcaStreamConnectorStatus)tmp;
            else
                v = OcaStreamConnectorStatus._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaStreamConnectorStatus.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaStreamConnectorStatus v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Status options for a stream.
    /// </summary>
    public enum OcaNetworkSignalChannelStatus : byte
    {
        /// <summary>
        /// Channel is not ready to transfer data.
        /// </summary>
        NotConnected = 0,
        /// <summary>
        /// Channel is ready for data transfer.
        /// </summary>
        Connected = 1,
        /// <summary>
        /// Channel is set up, but data transfer has been halted.
        /// </summary>
        Muted = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkSignalChannelStatus.
    /// </summary>
    public static class EncodersOcaNetworkSignalChannelStatus
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkSignalChannelStatus.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkSignalChannelStatus v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkSignalChannelStatus. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkSignalChannelStatus._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkSignalChannelStatus v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkSignalChannelStatus._Min && tmp <= (byte)OcaNetworkSignalChannelStatus._Max)
                v = (OcaNetworkSignalChannelStatus)tmp;
            else
                v = OcaNetworkSignalChannelStatus._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkSignalChannelStatus.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkSignalChannelStatus v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// enum that describes whether a port is a source (= sends program into the
    /// network; "talker") or sink (=receives program from the network;
    /// "listener")
    /// </summary>
    public enum OcaNetworkMediaSourceOrSink : byte
    {
        /// <summary>
        /// Port direction is undefined.
        /// </summary>
        None = 0,
        /// <summary>
        /// Port is source (= talker)
        /// </summary>
        Source = 1,
        /// <summary>
        /// Port is sink (=listener)
        /// </summary>
        Sink = 2,
        _Min = 0,
        _Max = 2,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaNetworkMediaSourceOrSink.
    /// </summary>
    public static class EncodersOcaNetworkMediaSourceOrSink
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaNetworkMediaSourceOrSink.
        /// </summary>
        public static uint OCP1EncodedLength(OcaNetworkMediaSourceOrSink v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaNetworkMediaSourceOrSink. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaNetworkMediaSourceOrSink._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaNetworkMediaSourceOrSink v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaNetworkMediaSourceOrSink._Min && tmp <= (byte)OcaNetworkMediaSourceOrSink._Max)
                v = (OcaNetworkMediaSourceOrSink)tmp;
            else
                v = OcaNetworkMediaSourceOrSink._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaNetworkMediaSourceOrSink.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaNetworkMediaSourceOrSink v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Descriptor of an IPV4 gateway
    /// </summary>
    public class OcaIP4Gateway : OCP1.IDataType
    {

        /// <summary>
        /// Prefix of destinations to which this gateway provides access.
        /// </summary>
        public System.String DestinationPrefix;

        /// <summary>
        /// Address of this gateway
        /// </summary>
        public System.String GatewayAddress;

        /// <summary>
        /// Cost of using this gateway. 0=lowest.
        /// </summary>
        public System.UInt16 Metric;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaIP4Gateway() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaIP4Gateway(System.String DestinationPrefix, System.String GatewayAddress, System.UInt16 Metric)
        {
            this.DestinationPrefix = DestinationPrefix;
            this.GatewayAddress = GatewayAddress;
            this.Metric = Metric;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaIP4Gateway' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaIP4Gateway v)
        {
            System.String DestinationPrefix;
            System.String GatewayAddress;
            System.UInt16 Metric;
            pos = OCP1.DecodeString(buffer, pos, out DestinationPrefix);
            pos = OCP1.DecodeString(buffer, pos, out GatewayAddress);
            pos = OCP1.DecodeUInt16(buffer, pos, out Metric);
            v = new OcaIP4Gateway(DestinationPrefix, GatewayAddress, Metric);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaIP4Gateway' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(DestinationPrefix);
            bytes += OCP1.EncodedLengthString(GatewayAddress);
            bytes += 2;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaIP4Gateway v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, DestinationPrefix);
            pos = OCP1.EncodeString(buffer, pos, GatewayAddress);
            pos = OCP1.EncodeUInt16(buffer, pos, Metric);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaIP4Gateway v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaIP4Gateway' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaIP4Gateway tmp = (OcaIP4Gateway)o;

            return ContentComparer.AreEqual(DestinationPrefix, tmp.DestinationPrefix) && ContentComparer.AreEqual(GatewayAddress, tmp.GatewayAddress) && ContentComparer.AreEqual(Metric, tmp.Metric);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaIP4Gateway.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(DestinationPrefix) ^ ContentComparer.HashCode(GatewayAddress) ^ ContentComparer.HashCode(Metric);
        }
    }

    /// <summary>
    /// Autoconfiguration mode
    /// </summary>
    public enum OcaIP4AutoconfigMode : byte
    {
        /// <summary>
        /// No autoconfig - manual address entry
        /// </summary>
        None = 0,
        /// <summary>
        /// DHCP
        /// </summary>
        DHCP = 1,
        /// <summary>
        /// DHCP with link-local fallback
        /// </summary>
        DHCP_LINKLOCAL = 2,
        /// <summary>
        /// Link-local only
        /// </summary>
        LINKLOCAL = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaIP4AutoconfigMode.
    /// </summary>
    public static class EncodersOcaIP4AutoconfigMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaIP4AutoconfigMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaIP4AutoconfigMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaIP4AutoconfigMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaIP4AutoconfigMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaIP4AutoconfigMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaIP4AutoconfigMode._Min && tmp <= (byte)OcaIP4AutoconfigMode._Max)
                v = (OcaIP4AutoconfigMode)tmp;
            else
                v = OcaIP4AutoconfigMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaIP4AutoconfigMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaIP4AutoconfigMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// IPv4 parameters for OcaNetworkInterface. Stored in the
    /// .CurrentNetworkSettings and .TargetNetworkSettings properties.
    /// </summary>
    public class OcaIP4NetworkSettings : OCP1.IDataType
    {

        /// <summary>
        /// Network address and prefix of this interface
        /// </summary>
        public System.String AddressAndPrefix;

        /// <summary>
        /// See OcaIP4AutoconfigMode definition.
        /// </summary>
        public OcaIP4AutoconfigMode AutoconfigMode;

        /// <summary>
        /// DHCP server address
        /// </summary>
        public System.String DhcpServerAddress;

        /// <summary>
        /// Address of default gateway. 0.0.0.0 means there is none.
        /// </summary>
        public System.String DefaultGatewayAddress;

        /// <summary>
        /// Descriptor(s) of specific gateway(s). May be empty.
        /// </summary>
        public OcaIP4Gateway[] AdditionalGateways;

        /// <summary>
        /// DNS server address(es)
        /// </summary>
        public System.String[] DnsServerAddresses;

        /// <summary>
        /// Additional connection parameters, if any.
        /// </summary>
        public System.String AdditionalParameters;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaIP4NetworkSettings() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaIP4NetworkSettings(System.String AddressAndPrefix, OcaIP4AutoconfigMode AutoconfigMode, System.String DhcpServerAddress, System.String DefaultGatewayAddress, OcaIP4Gateway[] AdditionalGateways, System.String[] DnsServerAddresses, System.String AdditionalParameters)
        {
            this.AddressAndPrefix = AddressAndPrefix;
            this.AutoconfigMode = AutoconfigMode;
            this.DhcpServerAddress = DhcpServerAddress;
            this.DefaultGatewayAddress = DefaultGatewayAddress;
            this.AdditionalGateways = AdditionalGateways;
            this.DnsServerAddresses = DnsServerAddresses;
            this.AdditionalParameters = AdditionalParameters;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaIP4NetworkSettings' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaIP4NetworkSettings v)
        {
            System.String AddressAndPrefix;
            OcaIP4AutoconfigMode AutoconfigMode;
            System.String DhcpServerAddress;
            System.String DefaultGatewayAddress;
            OcaIP4Gateway[] AdditionalGateways;
            System.String[] DnsServerAddresses;
            System.String AdditionalParameters;
            pos = OCP1.DecodeString(buffer, pos, out AddressAndPrefix);
            pos = EncodersOcaIP4AutoconfigMode.OCP1Decode(buffer, pos, out AutoconfigMode);
            pos = OCP1.DecodeString(buffer, pos, out DhcpServerAddress);
            pos = OCP1.DecodeString(buffer, pos, out DefaultGatewayAddress);
            pos = OCP1.DecodeArray<OcaIP4Gateway>(buffer, pos, out AdditionalGateways, OcaIP4Gateway.OCP1Decode);
            pos = OCP1.DecodeArray<System.String>(buffer, pos, out DnsServerAddresses, OCP1.DecodeString);
            pos = OCP1.DecodeString(buffer, pos, out AdditionalParameters);
            v = new OcaIP4NetworkSettings(AddressAndPrefix, AutoconfigMode, DhcpServerAddress, DefaultGatewayAddress, AdditionalGateways, DnsServerAddresses, AdditionalParameters);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaIP4NetworkSettings' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(AddressAndPrefix);
            bytes += 1;
            bytes += OCP1.EncodedLengthString(DhcpServerAddress);
            bytes += OCP1.EncodedLengthString(DefaultGatewayAddress);
            bytes += OCP1.EncodedLengthArray<OcaIP4Gateway>(AdditionalGateways, OcaIP4Gateway.OCP1EncodedLength);
            bytes += OCP1.EncodedLengthArray<System.String>(DnsServerAddresses, OCP1.EncodedLengthString);
            bytes += OCP1.EncodedLengthString(AdditionalParameters);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaIP4NetworkSettings v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, AddressAndPrefix);
            pos = EncodersOcaIP4AutoconfigMode.OCP1Encode(buffer, pos, AutoconfigMode);
            pos = OCP1.EncodeString(buffer, pos, DhcpServerAddress);
            pos = OCP1.EncodeString(buffer, pos, DefaultGatewayAddress);
            pos = OCP1.EncodeArray<OcaIP4Gateway>(buffer, pos, AdditionalGateways, OcaIP4Gateway.OCP1Encoder);
            pos = OCP1.EncodeArray<System.String>(buffer, pos, DnsServerAddresses, OCP1.EncodeString);
            pos = OCP1.EncodeString(buffer, pos, AdditionalParameters);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaIP4NetworkSettings v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaIP4NetworkSettings' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaIP4NetworkSettings tmp = (OcaIP4NetworkSettings)o;

            return ContentComparer.AreEqual(AddressAndPrefix, tmp.AddressAndPrefix) && ContentComparer.AreEqual(AutoconfigMode, tmp.AutoconfigMode) && ContentComparer.AreEqual(DhcpServerAddress, tmp.DhcpServerAddress) && ContentComparer.AreEqual(DefaultGatewayAddress, tmp.DefaultGatewayAddress) && ContentComparer.AreEqual(AdditionalGateways, tmp.AdditionalGateways) && ContentComparer.AreEqual(DnsServerAddresses, tmp.DnsServerAddresses) && ContentComparer.AreEqual(AdditionalParameters, tmp.AdditionalParameters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaIP4NetworkSettings.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(AddressAndPrefix) ^ ContentComparer.HashCode(AutoconfigMode) ^ ContentComparer.HashCode(DhcpServerAddress) ^ ContentComparer.HashCode(DefaultGatewayAddress) ^ ContentComparer.HashCode(AdditionalGateways) ^ ContentComparer.HashCode(DnsServerAddresses) ^ ContentComparer.HashCode(AdditionalParameters);
        }
    }

    /// <summary>
    /// Autoconfiguration mode
    /// </summary>
    public enum OcaIP6AutoconfigMode : byte
    {
        /// <summary>
        /// No autoconfig - manual address entry
        /// </summary>
        NONE = 0,
        /// <summary>
        /// Stateless Auto Address Configuration. Address = prefix || mac-addr;
        /// mac-addr is MAC address in IEEE EUI-64 format. See [RFC 3315].
        /// </summary>
        SLAAC = 1,
        /// <summary>
        /// Use SLAAC for address; DHCPv6 server provides ancillary info
        /// </summary>
        DHCP_STATELESS = 2,
        /// <summary>
        /// Use a DHCPv6 server for both address and ancillary info.
        /// </summary>
        DHCP_STATEFUL = 3,
        _Min = 0,
        _Max = 3,
        _Invalid = 255,
    };

    /// <summary>
    /// This class contains functions for OCP1 encoding OcaIP6AutoconfigMode.
    /// </summary>
    public static class EncodersOcaIP6AutoconfigMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaIP6AutoconfigMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaIP6AutoconfigMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaIP6AutoconfigMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaIP6AutoconfigMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaIP6AutoconfigMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaIP6AutoconfigMode._Min && tmp <= (byte)OcaIP6AutoconfigMode._Max)
                v = (OcaIP6AutoconfigMode)tmp;
            else
                v = OcaIP6AutoconfigMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaIP6AutoconfigMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaIP6AutoconfigMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }

    /// <summary>
    /// Descriptor of an IPV6 gateway
    /// </summary>
    public class OcaIP6Gateway : OCP1.IDataType
    {

        /// <summary>
        /// Prefix of destinations to which this gateway provides access.
        /// </summary>
        public System.String DestinationPrefix;

        /// <summary>
        /// Address of this gateway
        /// </summary>
        public System.String GatewayAddress;

        /// <summary>
        /// Cost of using this gateway. 0=lowest.
        /// </summary>
        public System.UInt16 Metric;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaIP6Gateway() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaIP6Gateway(System.String DestinationPrefix, System.String GatewayAddress, System.UInt16 Metric)
        {
            this.DestinationPrefix = DestinationPrefix;
            this.GatewayAddress = GatewayAddress;
            this.Metric = Metric;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaIP6Gateway' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaIP6Gateway v)
        {
            System.String DestinationPrefix;
            System.String GatewayAddress;
            System.UInt16 Metric;
            pos = OCP1.DecodeString(buffer, pos, out DestinationPrefix);
            pos = OCP1.DecodeString(buffer, pos, out GatewayAddress);
            pos = OCP1.DecodeUInt16(buffer, pos, out Metric);
            v = new OcaIP6Gateway(DestinationPrefix, GatewayAddress, Metric);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaIP6Gateway' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(DestinationPrefix);
            bytes += OCP1.EncodedLengthString(GatewayAddress);
            bytes += 2;
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaIP6Gateway v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, DestinationPrefix);
            pos = OCP1.EncodeString(buffer, pos, GatewayAddress);
            pos = OCP1.EncodeUInt16(buffer, pos, Metric);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaIP6Gateway v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaIP6Gateway' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaIP6Gateway tmp = (OcaIP6Gateway)o;

            return ContentComparer.AreEqual(DestinationPrefix, tmp.DestinationPrefix) && ContentComparer.AreEqual(GatewayAddress, tmp.GatewayAddress) && ContentComparer.AreEqual(Metric, tmp.Metric);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaIP6Gateway.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(DestinationPrefix) ^ ContentComparer.HashCode(GatewayAddress) ^ ContentComparer.HashCode(Metric);
        }
    }

    /// <summary>
    /// IPv4 parameters for OcaNetworkInterface.AdaptationData
    /// </summary>
    public class OcaIP6NetworkSettings : OCP1.IDataType
    {

        /// <summary>
        /// Current interface address including prefix len
        /// </summary>
        public System.String AddressAndPrefix;

        /// <summary>
        /// {NONE, SLAAC, DHCP_STATELESS, DHCP_STATEFUL}
        /// </summary>
        public OcaIP6AutoconfigMode AutoconfigMode;

        /// <summary>
        /// Link-local address
        /// </summary>
        public System.String LinkLocalAddress;

        /// <summary>
        /// Network address
        /// </summary>
        public System.String DhcpServerAddress;

        /// <summary>
        /// Network address
        /// </summary>
        public System.String DefaultGatewayAddress;

        /// <summary>
        /// Gateway descriptor(s)
        /// </summary>
        public OcaIP6Gateway[] AdditionalGateways;

        /// <summary>
        /// DNS server address(es)
        /// </summary>
        public System.String[] DnsServerAddresses;

        /// <summary>
        /// Additional connection parameters, if any.
        /// </summary>
        public System.String AdditionalParameters;

        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaIP6NetworkSettings() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaIP6NetworkSettings(System.String AddressAndPrefix, OcaIP6AutoconfigMode AutoconfigMode, System.String LinkLocalAddress, System.String DhcpServerAddress, System.String DefaultGatewayAddress, OcaIP6Gateway[] AdditionalGateways, System.String[] DnsServerAddresses, System.String AdditionalParameters)
        {
            this.AddressAndPrefix = AddressAndPrefix;
            this.AutoconfigMode = AutoconfigMode;
            this.LinkLocalAddress = LinkLocalAddress;
            this.DhcpServerAddress = DhcpServerAddress;
            this.DefaultGatewayAddress = DefaultGatewayAddress;
            this.AdditionalGateways = AdditionalGateways;
            this.DnsServerAddresses = DnsServerAddresses;
            this.AdditionalParameters = AdditionalParameters;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaIP6NetworkSettings' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaIP6NetworkSettings v)
        {
            System.String AddressAndPrefix;
            OcaIP6AutoconfigMode AutoconfigMode;
            System.String LinkLocalAddress;
            System.String DhcpServerAddress;
            System.String DefaultGatewayAddress;
            OcaIP6Gateway[] AdditionalGateways;
            System.String[] DnsServerAddresses;
            System.String AdditionalParameters;
            pos = OCP1.DecodeString(buffer, pos, out AddressAndPrefix);
            pos = EncodersOcaIP6AutoconfigMode.OCP1Decode(buffer, pos, out AutoconfigMode);
            pos = OCP1.DecodeString(buffer, pos, out LinkLocalAddress);
            pos = OCP1.DecodeString(buffer, pos, out DhcpServerAddress);
            pos = OCP1.DecodeString(buffer, pos, out DefaultGatewayAddress);
            pos = OCP1.DecodeArray<OcaIP6Gateway>(buffer, pos, out AdditionalGateways, OcaIP6Gateway.OCP1Decode);
            pos = OCP1.DecodeArray<System.String>(buffer, pos, out DnsServerAddresses, OCP1.DecodeString);
            pos = OCP1.DecodeString(buffer, pos, out AdditionalParameters);
            v = new OcaIP6NetworkSettings(AddressAndPrefix, AutoconfigMode, LinkLocalAddress, DhcpServerAddress, DefaultGatewayAddress, AdditionalGateways, DnsServerAddresses, AdditionalParameters);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaIP6NetworkSettings' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthString(AddressAndPrefix);
            bytes += 1;
            bytes += OCP1.EncodedLengthString(LinkLocalAddress);
            bytes += OCP1.EncodedLengthString(DhcpServerAddress);
            bytes += OCP1.EncodedLengthString(DefaultGatewayAddress);
            bytes += OCP1.EncodedLengthArray<OcaIP6Gateway>(AdditionalGateways, OcaIP6Gateway.OCP1EncodedLength);
            bytes += OCP1.EncodedLengthArray<System.String>(DnsServerAddresses, OCP1.EncodedLengthString);
            bytes += OCP1.EncodedLengthString(AdditionalParameters);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaIP6NetworkSettings v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeString(buffer, pos, AddressAndPrefix);
            pos = EncodersOcaIP6AutoconfigMode.OCP1Encode(buffer, pos, AutoconfigMode);
            pos = OCP1.EncodeString(buffer, pos, LinkLocalAddress);
            pos = OCP1.EncodeString(buffer, pos, DhcpServerAddress);
            pos = OCP1.EncodeString(buffer, pos, DefaultGatewayAddress);
            pos = OCP1.EncodeArray<OcaIP6Gateway>(buffer, pos, AdditionalGateways, OcaIP6Gateway.OCP1Encoder);
            pos = OCP1.EncodeArray<System.String>(buffer, pos, DnsServerAddresses, OCP1.EncodeString);
            pos = OCP1.EncodeString(buffer, pos, AdditionalParameters);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaIP6NetworkSettings v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaIP6NetworkSettings' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaIP6NetworkSettings tmp = (OcaIP6NetworkSettings)o;

            return ContentComparer.AreEqual(AddressAndPrefix, tmp.AddressAndPrefix) && ContentComparer.AreEqual(AutoconfigMode, tmp.AutoconfigMode) && ContentComparer.AreEqual(LinkLocalAddress, tmp.LinkLocalAddress) && ContentComparer.AreEqual(DhcpServerAddress, tmp.DhcpServerAddress) && ContentComparer.AreEqual(DefaultGatewayAddress, tmp.DefaultGatewayAddress) && ContentComparer.AreEqual(AdditionalGateways, tmp.AdditionalGateways) && ContentComparer.AreEqual(DnsServerAddresses, tmp.DnsServerAddresses) && ContentComparer.AreEqual(AdditionalParameters, tmp.AdditionalParameters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaIP6NetworkSettings.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ContentComparer.HashCode(AddressAndPrefix) ^ ContentComparer.HashCode(AutoconfigMode) ^ ContentComparer.HashCode(LinkLocalAddress) ^ ContentComparer.HashCode(DhcpServerAddress) ^ ContentComparer.HashCode(DefaultGatewayAddress) ^ ContentComparer.HashCode(AdditionalGateways) ^ ContentComparer.HashCode(DnsServerAddresses) ^ ContentComparer.HashCode(AdditionalParameters);
        }
    }

}
