/*
 * This file has been generated. Please do not modify
 * it directly.
 *
 *
 * Copyright 2017-2018 DeusO GmbH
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


    using OcaUint8 = System.Byte;

    using OcaBoolean = System.Boolean;

    using OcaInt8 = System.SByte;

    using OcaInt16 = System.Int16;

    using OcaInt32 = System.Int32;

    using OcaInt64 = System.Int64;

    using OcaUint16 = System.UInt16;

    using OcaUint32 = System.UInt32;

    using OcaUint64 = System.UInt64;

    using OcaFloat32 = System.Single;

    using OcaFloat64 = System.Double;

    using OcaString = System.String;

    using OcaBitstring = BitArray;

    // using OcaBlob = System.Byte[];

    // using OcaOrganizationID = byte[/* 3 */];
    using OcaClassIDField = System.UInt16;

    // using OcaClassID = System.UInt16[];

    using OcaClassVersionNumber = System.UInt16;

    using OcaONo = System.UInt32;

    // using OcaNetworkHostID = System.Byte[];

    // using OcaNamePath = System.String[];

    // using OcaONoPath = System.UInt32[];

    using OcaParameterMask = OcaBitSet16;

    using OcaPositionDescriptorFieldFlags = OcaBitSet16;

    using OcaEventData = OcaEvent;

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

    using OcaFrequencyResponse = Dictionary<System.Single, System.Single>;

    using OcaPeriod = System.UInt32;

    using OcaTemperature = System.Single;

    using OcaProtoONo = System.UInt32;

    using OcaProtoMember = System.UInt32;

    using OcaMatrixCoordinate = System.UInt16;

    using OcaTaskGroupID = System.UInt16;

    using OcaPTPSeconds = System.UInt64;

    // using OcaLibVolData_Patch = OcaLibParamSetAssignment[];

    // using OcaLibVolData_Program = System.Byte[];

    // using OcaNetworkAddress = System.Byte[];

    // using OcaApplicationNetworkServiceID = System.Byte[];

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
    /// Class authority identifier. Identifies the authority for a class's
    /// definition.
    /// </summary>
    public class OcaClassAuthorityID : OCP1.IDataType
    {

        /// <summary>
        /// Sentinel signifying an Authority ID
        /// </summary>
        public System.UInt16 Sentinel;

        /// <summary>
        /// Reserved, must be zero.
        /// </summary>
        public System.Byte Reserved;

        /// <summary>
        /// Authority's IEEE public Company ID (public CID) or IEEE Organizational
        /// Unique Identifier (OUI), or the value zero, which signifies the
        /// Authority of this AES70 standard.
        /// </summary>
        public byte[/* 3 */] OrganizationID;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaClassAuthorityID() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaClassAuthorityID(System.UInt16 Sentinel, System.Byte Reserved, byte[/* 3 */] OrganizationID)
        {
            this.Sentinel = Sentinel;
            this.Reserved = Reserved;
            this.OrganizationID = OrganizationID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaClassAuthorityID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaClassAuthorityID v)
        {
            System.UInt16 Sentinel;
            System.Byte Reserved;
            byte[/* 3 */] OrganizationID;
            pos = OCP1.DecodeUInt16(buffer, pos, out Sentinel);
            pos = OCP1.DecodeUInt8(buffer, pos, out Reserved);
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out OrganizationID, 3);
            v = new OcaClassAuthorityID(Sentinel, Reserved, OrganizationID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaClassAuthorityID' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += 2;
            bytes += 1;
            bytes += OCP1.EncodedLengthBlobFixedLen(OrganizationID, 3);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaClassAuthorityID v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt16(buffer, pos, Sentinel);
            pos = OCP1.EncodeUInt8(buffer, pos, Reserved);
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, OrganizationID, 3);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaClassAuthorityID v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaClassAuthorityID' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaClassAuthorityID tmp = (OcaClassAuthorityID)o;

            return Sentinel.Equals(tmp.Sentinel) && Reserved.Equals(tmp.Reserved) && OrganizationID.Equals(tmp.OrganizationID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaClassAuthorityID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Sentinel.GetHashCode() ^ Reserved.GetHashCode() ^ OrganizationID.GetHashCode();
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
    /// Representation of a version number of a (hardware/software) component
    /// of a device in the form of Major.Minor.Build (e.g. 1.0.123).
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

            return Major.Equals(tmp.Major) && Minor.Equals(tmp.Minor) && Build.Equals(tmp.Build) && Component.Equals(tmp.Component);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaVersion.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Major.GetHashCode() ^ Minor.GetHashCode() ^ Build.GetHashCode() ^ Component.GetHashCode();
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

            return ClassID.Equals(tmp.ClassID) && ClassVersion.Equals(tmp.ClassVersion);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaClassIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ClassID.GetHashCode() ^ ClassVersion.GetHashCode();
        }

    }

    /// <summary>
    /// Object address. Composite of network address in which object resides,
    /// and object number.
    /// </summary>
    public class OcaOPath : OCP1.IDataType
    {

        /// <summary>
        /// Host ID of device that contains the referenced object.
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

            return HostID.Equals(tmp.HostID) && ONo.Equals(tmp.ONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaOPath.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return HostID.GetHashCode() ^ ONo.GetHashCode();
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

            return ONo.Equals(tmp.ONo) && ClassIdentification.Equals(tmp.ClassIdentification);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaObjectIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ONo.GetHashCode() ^ ClassIdentification.GetHashCode();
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

            return DefLevel.Equals(tmp.DefLevel) && MethodIndex.Equals(tmp.MethodIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMethodID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return DefLevel.GetHashCode() ^ MethodIndex.GetHashCode();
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

            return DefLevel.Equals(tmp.DefLevel) && PropertyIndex.Equals(tmp.PropertyIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPropertyID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return DefLevel.GetHashCode() ^ PropertyIndex.GetHashCode();
        }

    }

    /// <summary>
    /// Representation of an OCA event ID. A class may define at most 255
    /// events of its own. Additional events may be inherited, so the total
    /// number may exceed 255.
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

            return DefLevel.Equals(tmp.DefLevel) && EventIndex.Equals(tmp.EventIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaEventID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return DefLevel.GetHashCode() ^ EventIndex.GetHashCode();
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

            return PropertyID.Equals(tmp.PropertyID) && BaseDataType.Equals(tmp.BaseDataType) && GetterMethodID.Equals(tmp.GetterMethodID) && SetterMethodID.Equals(tmp.SetterMethodID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPropertyDescriptor.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return PropertyID.GetHashCode() ^ BaseDataType.GetHashCode() ^ GetterMethodID.GetHashCode() ^ SetterMethodID.GetHashCode();
        }

    }

    /// <summary>
    /// Template for complete identification of an OCA property instance,
    /// including object number, property ID, Get and Set method IDs, and
    /// datatype.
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

            return ONo.Equals(tmp.ONo) && Descriptor.Equals(tmp.Descriptor);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProperty.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ONo.GetHashCode() ^ Descriptor.GetHashCode();
        }

    }

    /// <summary>
    /// Standard status codes returned from method calls.
    /// </summary>
    public enum OcaStatus : byte
    {
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        OK = 0,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        ProtocolVersionError = 1,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        DeviceError = 2,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Locked = 3,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        BadFormat = 4,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        BadONo = 5,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        ParameterError = 6,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        ParameterOutOfRange = 7,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        NotImplemented = 8,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        InvalidRequest = 9,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        ProcessingFailed = 10,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        BadMethod = 11,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        PartiallySucceeded = 12,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        Timeout = 13,
        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        BufferOverflow = 14,
        _Min = 0,
        _Max = 14,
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
    /// Globally unique identifier of something that belongs to an
    /// organization.
    /// </summary>
    public class OcaGlobalTypeIdentifier : OCP1.IDataType
    {

        /// <summary>
        /// Unique identifier of organization that has authority over this
        /// reusable block type. A zero value indicates a global type defined by
        /// the AES70 standard itself.
        /// </summary>
        public byte[/* 3 */] Authority;

        /// <summary>
        /// ID of library volume type defined by given Authority. Value is unique
        /// within the given Authority.
        /// </summary>
        public System.UInt32 ID;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaGlobalTypeIdentifier() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaGlobalTypeIdentifier(byte[/* 3 */] Authority, System.UInt32 ID)
        {
            this.Authority = Authority;
            this.ID = ID;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaGlobalTypeIdentifier' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaGlobalTypeIdentifier v)
        {
            byte[/* 3 */] Authority;
            System.UInt32 ID;
            pos = OCP1.DecodeBlobFixedLen(buffer, pos, out Authority, 3);
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            v = new OcaGlobalTypeIdentifier(Authority, ID);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaGlobalTypeIdentifier' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlobFixedLen(Authority, 3);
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
            pos = OCP1.EncodeBlobFixedLen(buffer, pos, Authority, 3);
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

            return Authority.Equals(tmp.Authority) && ID.Equals(tmp.ID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGlobalTypeIdentifier.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Authority.GetHashCode() ^ ID.GetHashCode();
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
    /// Enumeration that designates the type of position coordinate system
    /// used. For details, see the AES70-1 description of the
    /// <see cref="DeusO.AES70.Controller.OcaPhysicalPosition" /> class.
    /// </summary>
    public enum OcaPositionCoordinateSystem : byte
    {
        /// <summary>
        /// Six-axis robotic coordinates: {X, Y, Z, rX, rY, rZ} . r&lt;axis&gt; is
        /// anticlockwise rotation around the given axis - X, Y, or Z. For
        /// details, see AES70-1, section 5.5.9.
        /// </summary>
        Robotic = 1,
        /// <summary>
        /// Object-based audio, polar version, per section 8 of the ITU radio
        /// Audio Definition Model defined in ITU-R BS.2076-1. For details, see
        /// the ITU standard and AES70-1, section 5.5.9.  Azimuth is angle in the
        /// horizontal plane with 0 degrees as straight ahead, and positive angles
        /// to the left (or anti-clockwise) when viewed from above.    Elevation
        /// is angle in the vertical plane with 0 degrees horizontally ahead, and
        /// positive angles going up.
        /// </summary>
        ItuAudioObjectBasedPolar = 2,
        /// <summary>
        /// Object-based audio, Cartesian version, per section 8 of the ITU radio
        /// Audio Definition Model defined in ITU-R BS.2076-1. For details, see
        /// the ITU standard and AES70-1, section 5.5.9.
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
        /// Audio Definition Model defined in ITU-R BS.2076-1. For details, see
        /// the ITU standard and AES70-1, section 5.5.9.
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
    /// A six-axis c1,c2,c3,c4,c5,c6) coordinate. For mechanical systems,
    /// these axes shall be interpreted as follows:  c1 = X; axial
    /// (fore-and-aft) position c2 = Y; lateral (side-to-side) position c3 =
    /// Z; vertical position c4 = rX; rotation around the X-axis, also known
    /// as Roll c5 = rY; rotation around the Y-axis, also known as Pitch c6 =
    /// rZ; rotation around the Z-axis. also known as Yaw  Rotation angles are
    /// measured according to the right-hand rule:  if the right hand "holds"
    /// an axis with the thumb pointing in the direction of ascending
    /// coordinate values, then the fingers point in the direction of
    /// ascending angle values. For GPS systems, these axes shall be
    /// interpreted as follows:  c1 = longitude c2 = latitude c3 = altitude c4
    /// : not used c5 : not used c6 : not used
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
        public OcaBitSet16 FieldFlags;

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
        public OcaPositionDescriptor(OcaPositionCoordinateSystem CoordinateSystem, OcaBitSet16 FieldFlags, System.Single[] Values)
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
            OcaBitSet16 FieldFlags;
            System.Single[] Values;
            pos = EncodersOcaPositionCoordinateSystem.OCP1Decode(buffer, pos, out CoordinateSystem);
            pos = OCP1.DecodeBitSet16<OcaBitSet16>(buffer, pos, out FieldFlags);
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
            pos = OCP1.EncodeBitSet16<OcaBitSet16>(buffer, pos, FieldFlags);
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

            return CoordinateSystem.Equals(tmp.CoordinateSystem) && FieldFlags.Equals(tmp.FieldFlags) && Values.Equals(tmp.Values);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPositionDescriptor.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return CoordinateSystem.GetHashCode() ^ FieldFlags.GetHashCode() ^ Values.GetHashCode();
        }

    }

    /// <summary>
    /// Structure that describes a manager instance.
    /// </summary>
    public class OcaManagerDescriptor : OCP1.IDataType
    {

        /// <summary>
        /// Object number of this manager instance.
        /// </summary>
        public System.UInt32 ObjectNumber;

        /// <summary>
        /// Name of the manager instance.
        /// </summary>
        public System.String Name;

        /// <summary>
        /// ClassID of the class from which the manager instance was created.
        /// </summary>
        public System.UInt16[] ClassID;

        /// <summary>
        /// Version number of the class from which this instance was created.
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

            return ObjectNumber.Equals(tmp.ObjectNumber) && Name.Equals(tmp.Name) && ClassID.Equals(tmp.ClassID) && ClassVersion.Equals(tmp.ClassVersion);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaManagerDescriptor.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ObjectNumber.GetHashCode() ^ Name.GetHashCode() ^ ClassID.GetHashCode() ^ ClassVersion.GetHashCode();
        }

    }

    /// <summary>
    /// Object numbers for the manager classes.
    /// </summary>
    public static class OcaManagerDefaultObjectNumbers
    {
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaDeviceManager' />.
        /// </summary>
        public const uint DeviceManager = 1;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaSecurityManager' />.
        /// </summary>
        public const uint SecurityManager = 2;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaFirmwareManager' />.
        /// </summary>
        public const uint FirmwareManager = 3;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaSubscriptionManager' />.
        /// </summary>
        public const uint SubscriptionManager = 4;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaPowerManager' />.
        /// </summary>
        public const uint PowerManager = 5;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaNetworkManager' />.
        /// </summary>
        public const uint NetworkManager = 6;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaMediaClockManager' />.
        /// </summary>
        public const uint MediaClockManager = 7;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaLibraryManager' />.
        /// </summary>
        public const uint LibraryManager = 8;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaAudioProcessingManager' />.
        /// </summary>
        public const uint AudioProcessingManager = 9;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaDeviceTimeManager' />.
        /// </summary>
        public const uint DeviceTimeManager = 10;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaTaskManager' />.
        /// </summary>
        public const uint TaskManager = 11;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaCodingManager' />.
        /// </summary>
        public const uint CodingManager = 12;
        /// <summary>
        /// The object number of the <see cref='DeusO.AES70.Controller.OcaDiagnosticManager' />.
        /// </summary>
        public const uint DiagnosticManager = 13;
    }

    /// <summary>
    /// Bitset defining bit flags that indicate the device states CAP devices
    /// can be in. The state is returned by the device's Device Manager on
    /// request. Any combination of the flags may be returned, unless
    /// specified otherwise for the specific flag. The value 0x0000 indicates
    /// the device is fully operational.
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
        /// The device is operational. This state 'logically follows' from the
        /// fact that the 'Initializing' and 'Updating' flags are not set (since
        /// this is not a bit flag itself).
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
        /// The device is upgrading firmware. This flag cannot be combined with
        /// the 'Initializing' flag.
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

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public bool unused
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

    };

    /// <summary>
    /// 64 bit device type GUID.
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
        /// Model code. Unique within the given manufacturer's products. May be
        /// set freely by the manufacturer.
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

            return Reserved.Equals(tmp.Reserved) && MfrCode.Equals(tmp.MfrCode) && ModelCode.Equals(tmp.ModelCode);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaModelGUID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Reserved.GetHashCode() ^ MfrCode.GetHashCode() ^ ModelCode.GetHashCode();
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

            return Manufacturer.Equals(tmp.Manufacturer) && Name.Equals(tmp.Name) && Version.Equals(tmp.Version);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaModelDescription.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Manufacturer.GetHashCode() ^ Name.GetHashCode() ^ Version.GetHashCode();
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
        /// Reset due to an external request (i.e. Reset method of DeviceManager
        /// or hardware reset pin).
        /// </summary>
        ExternalRequest = 3,
        _Min = 0,
        _Max = 3,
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
        /// The device is off, but may (depending on implementation) be awoken by
        /// a transport-dependent wakeup mechanism.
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

            return EmitterONo.Equals(tmp.EmitterONo) && EventID.Equals(tmp.EventID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaEvent.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return EmitterONo.GetHashCode() ^ EventID.GetHashCode();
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
        /// The method ID. For Null Method Identifier, value of all subfields
        /// shall be zero.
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

            return ONo.Equals(tmp.ONo) && MethodID.Equals(tmp.MethodID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMethod.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ONo.GetHashCode() ^ MethodID.GetHashCode();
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
        /// Minimum value has changed.
        /// </summary>
        MinChanged = 2,
        /// <summary>
        /// Maximum value has changed.
        /// </summary>
        MaxChanged = 3,
        /// <summary>
        /// An item has been added to a list or a map property.
        /// </summary>
        ItemAdded = 4,
        /// <summary>
        /// An item of a list or a map property has been changed.
        /// </summary>
        ItemChanged = 5,
        /// <summary>
        /// An item of a list or a map property has been deleted.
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
    /// Event data for the OcaLibVolChanged event, which signals a change in
    /// an OcaLibrary.Volumes property.
    /// </summary>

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

    };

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

            return ConnectorID.Equals(tmp.ConnectorID) && State.Equals(tmp.State) && ErrorCode.Equals(tmp.ErrorCode);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaConnectorStatus.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ConnectorID.GetHashCode() ^ State.GetHashCode() ^ ErrorCode.GetHashCode();
        }

    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>

    /// <summary>
    /// States of <see cref="DeusO.AES70.OcaTask" /> object. State values
    /// change as a result of the object's having received a comment or
    /// encountering processing events (e.g. completion).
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
    /// Status of an OcaTask: task state plus a nonspecific blob named
    /// Parameter which the application can use, or not.  The initial value of
    /// Parameter is null.  The controller sets the value of Parameter via the
    /// Control() method.  If the task's state changes due to an internal
    /// event (examples: task duration value reached; or failure due to an
    /// error), Parameter is not changed.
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

            return ID.Equals(tmp.ID) && State.Equals(tmp.State) && ErrorCode.Equals(tmp.ErrorCode);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTaskStatus.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ID.GetHashCode() ^ State.GetHashCode() ^ ErrorCode.GetHashCode();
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

            return Library.Equals(tmp.Library) && ID.Equals(tmp.ID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolIdentifier.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Library.GetHashCode() ^ ID.GetHashCode();
        }

    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>

    /// <summary>
    /// Enum that describes whether a port is for input or output.
    /// </summary>
    public enum OcaPortMode : byte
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
    /// This class contains functions for OCP1 encoding OcaPortMode.
    /// </summary>
    public static class EncodersOcaPortMode
    {
        /// <summary>
        /// Returns the length in bytes of the OCP1 encoding of OcaPortMode.
        /// </summary>
        public static uint OCP1EncodedLength(OcaPortMode v)
        {
            return 1;
        }

        /// <summary>
        /// Decoder function for Enum OcaPortMode. If the decoded value is not in
        /// the valid range for the given enum, v is set to OcaPortMode._Invalid.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, out OcaPortMode v)
        {
            byte tmp;
            pos = OCP1.DecodeUInt8(buffer, pos, out tmp);
            if (tmp >= (byte)OcaPortMode._Min && tmp <= (byte)OcaPortMode._Max)
                v = (OcaPortMode)tmp;
            else
                v = OcaPortMode._Invalid;

            return pos;
        }

        /// <summary>
        /// Encoder function for Enum OcaPortMode.
        /// </summary>
        public static uint OCP1Encode(byte[] buffer, uint pos, OcaPortMode v)
        {
            return OCP1.EncodeUInt8(buffer, pos, (byte)v);
        }
    }


    /// <summary>
    /// Unique identifier of input or output port within a given worker or
    /// block class. Port numbers are ordinals starting at 1, and there are
    /// separate numbering spaces for input and output ports.
    /// </summary>
    public struct OcaPortID : OCP1.IDataType
    {

        /// <summary>
        /// Enum that indicates whether the port is for input or output.
        /// </summary>
        public OcaPortMode Mode;

        /// <summary>
        /// Index of port within given input or output set of specified object.
        /// </summary>
        public System.UInt16 Index;



        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPortID(OcaPortMode Mode, System.UInt16 Index)
        {
            this.Mode = Mode;
            this.Index = Index;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPortID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPortID v)
        {
            OcaPortMode Mode;
            System.UInt16 Index;
            pos = EncodersOcaPortMode.OCP1Decode(buffer, pos, out Mode);
            pos = OCP1.DecodeUInt16(buffer, pos, out Index);
            v = new OcaPortID(Mode, Index);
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
            pos = EncodersOcaPortMode.OCP1Encode(buffer, pos, Mode);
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

            return Mode.Equals(tmp.Mode) && Index.Equals(tmp.Index);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPortID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Mode.GetHashCode() ^ Index.GetHashCode();
        }

    }

    /// <summary>
    /// Type of media endpoint: unicast or multicast.
    /// </summary>
    public enum OcaMediaStreamCastMode : byte
    {
        /// <summary>
        /// Undefined streamcast mode
        /// </summary>
        None = 0,
        /// <summary>
        /// Unicast stream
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
    /// <see cref="DeusO.AES70.Controller.OcaMediaTransportNetwork" /> object
    /// in this node and another ("remote") media source or sink. Normally,
    /// the remote source or sink is in another node. The remote end may or
    /// may not be an OCA-compliant device. A connection is unidirectional.
    /// Its direction is determined by the connector that owns the connection.
    /// Its direction is either:  Outbound: A signal flow from a source
    /// connector to an external destination; or Inbound: A signal flow from
    /// an external source to a sink connector.  An
    /// <see cref="DeusO.AES70.OcaMediaConnection" /> object may represent a
    /// connection to either a unicast or a multicast stream. Any given
    /// OcaMedia(Source/Sink)Connector object will only have one media
    /// connection. In non-OCA documents, connections are sometimes referred
    /// to as streams or flows.
    /// </summary>
    public class OcaMediaConnection : OCP1.IDataType
    {

        /// <summary>
        /// True iff connection is secure.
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

            return Secure.Equals(tmp.Secure) && StreamParameters.Equals(tmp.StreamParameters) && StreamCastMode.Equals(tmp.StreamCastMode) && StreamChannelCount.Equals(tmp.StreamChannelCount);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaConnection.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Secure.GetHashCode() ^ StreamParameters.GetHashCode() ^ StreamCastMode.GetHashCode() ^ StreamChannelCount.GetHashCode();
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
        /// Object number of <see cref="DeusO.AES70.Controller.OcaMediaClock3" />
        /// object to use for this coding scheme. May be zero if no
        /// <see cref="DeusO.AES70.Controller.OcaMediaClock3" /> object is used.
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

            return CodingSchemeID.Equals(tmp.CodingSchemeID) && CodecParameters.Equals(tmp.CodecParameters) && ClockONo.Equals(tmp.ClockONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaCoding.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return CodingSchemeID.GetHashCode() ^ CodecParameters.GetHashCode() ^ ClockONo.GetHashCode();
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
        /// stream connected to this controller, (i.e. property Connected =
        /// FALSE), the value of this property is undefined.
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
        /// Alignment level of the interface. Note that the dBFS value is
        /// referenced to the interface's fullscale value, not to device's
        /// internal fullscale value.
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
            bytes += 2 + (uint)ChannelPinMap.Count * 5;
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

            return IDInternal.Equals(tmp.IDInternal) && IDExternal.Equals(tmp.IDExternal) && Connection.Equals(tmp.Connection) && AvailableCodings.Equals(tmp.AvailableCodings) && PinCount.Equals(tmp.PinCount) && ChannelPinMap.Equals(tmp.ChannelPinMap) && AlignmentLevel.Equals(tmp.AlignmentLevel) && CurrentCoding.Equals(tmp.CurrentCoding);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaSourceConnector.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return IDInternal.GetHashCode() ^ IDExternal.GetHashCode() ^ Connection.GetHashCode() ^ AvailableCodings.GetHashCode() ^ PinCount.GetHashCode() ^ ChannelPinMap.GetHashCode() ^ AlignmentLevel.GetHashCode() ^ CurrentCoding.GetHashCode();
        }

    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>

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
        /// stream connected to this controller, (i.e. property Connected =
        /// FALSE), the value of this property is undefined.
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
        /// owning OcaMediaNetwork object. This defines what pins that are
        /// received from the network are sent to what OCA ports. A pin can only
        /// carry one network channel, but can be sent to multiple ports. That is
        /// why this data member is a multimap, a pin identifier can map to
        /// multiple ports. A pin is identified by an OcaUint16 with value
        /// 1..MaxPinCount. Not having a certain pin identifier in this map means
        /// that the pin is empty (i.e. not carrying a sink channel). A pin
        /// identifier cannot be part of the map more than MaxChannelsPerPin
        /// times, unless MaxChannelsPerPin is zero.
        /// </summary>
        public Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap;

        /// <summary>
        /// Alignment level of the interface. Note that the dBFS value is
        /// referenced to the interface's fullscale value, not to device's
        /// internal fullscale value.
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

            return IDInternal.Equals(tmp.IDInternal) && IDExternal.Equals(tmp.IDExternal) && Connection.Equals(tmp.Connection) && AvailableCodings.Equals(tmp.AvailableCodings) && PinCount.Equals(tmp.PinCount) && ChannelPinMap.Equals(tmp.ChannelPinMap) && AlignmentLevel.Equals(tmp.AlignmentLevel) && AlignmentGain.Equals(tmp.AlignmentGain) && CurrentCoding.Equals(tmp.CurrentCoding);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaSinkConnector.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return IDInternal.GetHashCode() ^ IDExternal.GetHashCode() ^ Connection.GetHashCode() ^ AvailableCodings.GetHashCode() ^ PinCount.GetHashCode() ^ ChannelPinMap.GetHashCode() ^ AlignmentLevel.GetHashCode() ^ AlignmentGain.GetHashCode() ^ CurrentCoding.GetHashCode();
        }

    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>

    /// <summary>
    /// Event data for events returning object lists, for example the
    /// SynchronizeState event defined in OcaSubscriptionManager.
    /// </summary>

    /// <summary>
    /// Event data for event OcaNumericObserver.Observation. Note: due to an
    /// error in AES70-2015, this class was not made a subclass of
    /// OcaEventData. Therefore, this class explicitly defines the Event
    /// property explicitly, rather than inheriting it from OcaEventData, as
    /// other event data classes do. However, the effect is the same as for
    /// all event data classes: the first property in the data structure is an
    /// <see cref="DeusO.AES70.OcaEvent" /> value.
    /// </summary>

    /// <summary>
    /// Event data for event OcaNumericObserverList.Observation. Note: due to
    /// an error in AES70-2015, this class was not made a subclass of
    /// OcaEventData. Therefore, this class explicitly defines the Event
    /// property explicitly, rather than inheriting it from OcaEventData, as
    /// other event data classes do. However, the effect is the same as for
    /// all event data classes: the first property in the data structure is an
    /// <see cref="DeusO.AES70.OcaEvent" /> value.
    /// </summary>

    /// <summary>
    /// Enum describing status change types, as used in OcaGrouper's
    /// StatusChange event.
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
        /// Previously offline citizen has lost its connection with the grouper
        /// and is now in the online state.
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
    /// Class that defines the event data parameter for the StatusChange event
    /// defined in OcaGrouper.
    /// </summary>

    /// <summary>
    /// Enum for subscriptions that specifies whether its notification
    /// messages are to be delivered by reliable means (e.g. TCP) or fast
    /// means (e.g. UDP).
    /// </summary>
    public enum OcaNotificationDeliveryMode : byte
    {
        /// <summary>
        /// Reliable delivery mode, e.g. TCP.
        /// </summary>
        Reliable = 1,
        /// <summary>
        /// Fast delivery mode, e.g. UDP.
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
    /// Enum describing
    /// <see cref="DeusO.AES70.Controller.OcaSubscriptionManager" /> states.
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
        /// Reference level in dBz. See the definition of OcaDBz for an
        /// explanation of the dBz unit.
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

            return Value.Equals(tmp.Value) && Ref.Equals(tmp.Ref);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaDBr.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Value.GetHashCode() ^ Ref.GetHashCode();
        }

        /// <summary>
        /// Returns the numerical value.
        /// </summary>
        static public implicit operator float(OcaDBr v)
        {
            return v.Value;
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

            return Magnitude.Equals(tmp.Magnitude) && Phase.Equals(tmp.Phase);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaImpedance.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Magnitude.GetHashCode() ^ Phase.GetHashCode();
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
    /// Enumeration of types of delay units that are available in OCA.
    /// </summary>
    public enum OcaDelayUnit : byte
    {
        /// <summary>
        /// Time
        /// </summary>
        Time = 1,
        /// <summary>
        /// Distance
        /// </summary>
        Distance = 2,
        /// <summary>
        /// Samples
        /// </summary>
        Samples = 3,
        /// <summary>
        /// Samples
        /// </summary>
        Microseconds = 4,
        /// <summary>
        /// Samples
        /// </summary>
        Milliseconds = 5,
        /// <summary>
        /// Samples
        /// </summary>
        Centimeters = 6,
        /// <summary>
        /// Samples
        /// </summary>
        Inches = 7,
        /// <summary>
        /// Samples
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
    /// Multifield descriptor that defines a delay value element.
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

            return DelayValue.Equals(tmp.DelayValue) && DelayUnit.Equals(tmp.DelayUnit);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaDelayValue.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return DelayValue.GetHashCode() ^ DelayUnit.GetHashCode();
        }

    }

    /// <summary>
    /// A complex (i.e. magnitude + phase) transfer function.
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
            bytes += 2 + (uint)Frequency.Length * 4;
            bytes += 2 + (uint)Amplitude.Length * 4;
            bytes += 2 + (uint)Phase.Length * 4;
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

            return Frequency.Equals(tmp.Frequency) && Amplitude.Equals(tmp.Amplitude) && Phase.Equals(tmp.Phase);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTransferFunction.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Frequency.GetHashCode() ^ Amplitude.GetHashCode() ^ Phase.GetHashCode();
        }

    }

    /// <summary>
    /// Enumeration of classicalr filter types that can be used by OCA
    /// objects.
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
        /// Linkwitz-Riley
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
        /// High pass
        /// </summary>
        HiPass = 1,
        /// <summary>
        /// Low pass
        /// </summary>
        LowPass = 2,
        /// <summary>
        /// All pass
        /// </summary>
        BandPass = 3,
        /// <summary>
        /// All pass
        /// </summary>
        BandReject = 4,
        /// <summary>
        /// All pass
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
        /// Notch
        /// </summary>
        ToneControlLowFixed = 9,
        /// <summary>
        /// Notch
        /// </summary>
        ToneControlLowSliding = 10,
        /// <summary>
        /// Notch
        /// </summary>
        ToneControlHighFixed = 11,
        /// <summary>
        /// Notch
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
        /// Gate function (expand with fixed 'infinite' downward expansion ratio).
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
    /// Multifield descriptor for a pilot tone detector element.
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

            return Threshold.Equals(tmp.Threshold) && Frequency.Equals(tmp.Frequency) && PollInterval.Equals(tmp.PollInterval);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPilotToneDetectorSpec.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Threshold.GetHashCode() ^ Frequency.GetHashCode() ^ PollInterval.GetHashCode();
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
    /// Enumeration of units of measure that can be used in OCA classes. Only
    /// SI (base or derived) units are specified, so that internal
    /// calculations will not need to convert. If conversion is needed it
    /// should only be done in user interfaces. The datatype of a reading
    /// expressed in one of these units of measure is FLOAT.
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
    /// Property values of OCA objects are always in SI units (unless
    /// explicitly documented otherwise), but the presentation unit can also
    /// be stored to indicate in which unit the value was presented in a user
    /// interface. This way another controller can also present it in that
    /// unit (i.e. doing a conversion on the controller before presenting it)
    /// to keep the user presentation uniform. Note that the presentation unit
    /// may be equal to the unit of the property (in which case of course no
    /// conversion is needed).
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
    /// Enum that describes whether an OcaSensor's current reading value can
    /// be trusted, and if not, why not.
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
        /// Classic VU meter per ANSI C16.5-1942, British Standard BS 6840, and
        /// IEC 60268-17.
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
        /// Proprietery classes shall add values of this value or greater. Values
        /// 0 to 127 are reserved.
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

            return MemberObjectIdentification.Equals(tmp.MemberObjectIdentification) && ContainerObjectNumber.Equals(tmp.ContainerObjectNumber);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaBlockMember.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return MemberObjectIdentification.GetHashCode() ^ ContainerObjectNumber.GetHashCode();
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
        /// Port ID of the port.
        /// </summary>
        public System.String Name;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaPort() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaPort(System.UInt32 Owner, OcaPortID ID, System.String Name)
        {
            this.Owner = Owner;
            this.ID = ID;
            this.Name = Name;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaPort' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaPort v)
        {
            System.UInt32 Owner;
            OcaPortID ID;
            System.String Name;
            pos = OCP1.DecodeUInt32(buffer, pos, out Owner);
            pos = OcaPortID.OCP1Decode(buffer, pos, out ID);
            pos = OCP1.DecodeString(buffer, pos, out Name);
            v = new OcaPort(Owner, ID, Name);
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
            bytes += OCP1.EncodedLengthString(Name);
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
            pos = OCP1.EncodeString(buffer, pos, Name);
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

            return Owner.Equals(tmp.Owner) && ID.Equals(tmp.ID) && Name.Equals(tmp.Name);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaPort.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Owner.GetHashCode() ^ ID.GetHashCode() ^ Name.GetHashCode();
        }

    }

    /// <summary>
    /// Signal path between two object ports in the same device.
    /// </summary>
    public class OcaSignalPath : OCP1.IDataType
    {

        /// <summary>
        /// Source port (i.e. output port) of the signal path.
        /// </summary>
        public OcaPort SourcePort;

        /// <summary>
        /// Sink port (i.e. input port) of the signal path.
        /// </summary>
        public OcaPort SinkPort;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaSignalPath() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaSignalPath(OcaPort SourcePort, OcaPort SinkPort)
        {
            this.SourcePort = SourcePort;
            this.SinkPort = SinkPort;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaSignalPath' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaSignalPath v)
        {
            OcaPort SourcePort;
            OcaPort SinkPort;
            pos = OcaPort.OCP1Decode(buffer, pos, out SourcePort);
            pos = OcaPort.OCP1Decode(buffer, pos, out SinkPort);
            v = new OcaSignalPath(SourcePort, SinkPort);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaSignalPath' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += SourcePort.OCP1EncodedLength();
            bytes += SinkPort.OCP1EncodedLength();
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
            pos = SourcePort.OCP1Encode(buffer, pos);
            pos = SinkPort.OCP1Encode(buffer, pos);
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

            return SourcePort.Equals(tmp.SourcePort) && SinkPort.Equals(tmp.SinkPort);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaSignalPath.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return SourcePort.GetHashCode() ^ SinkPort.GetHashCode();
        }

    }

    /// <summary>
    /// Prototype object identification. Composite of prototype object number
    /// and prototype object's class identification. Used in OcaBlockFactory.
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

            return POno.Equals(tmp.POno) && ClassIdentification.Equals(tmp.ClassIdentification);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoObjectIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return POno.GetHashCode() ^ ClassIdentification.GetHashCode();
        }

    }

    /// <summary>
    /// Unique identifier of prototype input or output port within a block
    /// factory. Prototype port numbers are ordinals starting at 1, and there
    /// are separate numbering spaces for input and output ports.
    /// </summary>
    public struct OcaProtoPortID : OCP1.IDataType
    {

        /// <summary>
        /// Enum that indicates whether the prototype port is an for input or
        /// output.
        /// </summary>
        public OcaPortMode Mode;

        /// <summary>
        /// Number of the proto port within input or output group. 1-based.
        /// </summary>
        public System.UInt16 Index;



        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoPortID(OcaPortMode Mode, System.UInt16 Index)
        {
            this.Mode = Mode;
            this.Index = Index;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoPortID' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoPortID v)
        {
            OcaPortMode Mode;
            System.UInt16 Index;
            pos = EncodersOcaPortMode.OCP1Decode(buffer, pos, out Mode);
            pos = OCP1.DecodeUInt16(buffer, pos, out Index);
            v = new OcaProtoPortID(Mode, Index);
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
            pos = EncodersOcaPortMode.OCP1Encode(buffer, pos, Mode);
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

            return Mode.Equals(tmp.Mode) && Index.Equals(tmp.Index);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoPortID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Mode.GetHashCode() ^ Index.GetHashCode();
        }

    }

    /// <summary>
    /// Representation of an OCA (input or output) proto-port that is used in
    /// the proto-signal path representation of an OCA device.
    /// </summary>
    public class OcaProtoPort : OCP1.IDataType
    {

        /// <summary>
        /// Proto-object number of the proto-member that owns the proto-port. The
        /// value of 0 (zero) is special, and refers to the block itself, rather
        /// than to any of its members.
        /// </summary>
        public System.UInt32 Owner;

        /// <summary>
        /// ID of the proto-port.
        /// </summary>
        public OcaProtoPortID ProtoID;

        /// <summary>
        /// Name of the proto-port.
        /// </summary>
        public System.String Name;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProtoPort() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoPort(System.UInt32 Owner, OcaProtoPortID ProtoID, System.String Name)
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
            OcaProtoPortID ProtoID;
            System.String Name;
            pos = OCP1.DecodeUInt32(buffer, pos, out Owner);
            pos = OcaProtoPortID.OCP1Decode(buffer, pos, out ProtoID);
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

            return Owner.Equals(tmp.Owner) && ProtoID.Equals(tmp.ProtoID) && Name.Equals(tmp.Name);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoPort.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Owner.GetHashCode() ^ ProtoID.GetHashCode() ^ Name.GetHashCode();
        }

    }

    /// <summary>
    /// Proto-signal path between two proto-member ports in a factory.
    /// </summary>
    public class OcaProtoSignalPath : OCP1.IDataType
    {

        /// <summary>
        /// Source proto-port (i.e. output port) of the proto-signal path.
        /// </summary>
        public OcaProtoPort SourceProtoPort;

        /// <summary>
        /// Sink proto-port (i.e. input port) of the proto-signal path.
        /// </summary>
        public OcaProtoPort SinkProtoPort;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaProtoSignalPath() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaProtoSignalPath(OcaProtoPort SourceProtoPort, OcaProtoPort SinkProtoPort)
        {
            this.SourceProtoPort = SourceProtoPort;
            this.SinkProtoPort = SinkProtoPort;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaProtoSignalPath' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaProtoSignalPath v)
        {
            OcaProtoPort SourceProtoPort;
            OcaProtoPort SinkProtoPort;
            pos = OcaProtoPort.OCP1Decode(buffer, pos, out SourceProtoPort);
            pos = OcaProtoPort.OCP1Decode(buffer, pos, out SinkProtoPort);
            v = new OcaProtoSignalPath(SourceProtoPort, SinkProtoPort);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaProtoSignalPath' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += SourceProtoPort.OCP1EncodedLength();
            bytes += SinkProtoPort.OCP1EncodedLength();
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
            pos = SourceProtoPort.OCP1Encode(buffer, pos);
            pos = SinkProtoPort.OCP1Encode(buffer, pos);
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

            return SourceProtoPort.Equals(tmp.SourceProtoPort) && SinkProtoPort.Equals(tmp.SinkProtoPort);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaProtoSignalPath.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return SourceProtoPort.GetHashCode() ^ SinkProtoPort.GetHashCode();
        }

    }

    /// <summary>
    /// Result of object search via the Find...() methods of OcaBlock. Dynamic
    /// format, form used depends on type of search and options. The FieldMap
    /// parameter of the Find...() methods specifies which optional fields
    /// should be returned as nonnull.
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
            bytes += 2 + (uint)ContainerPath.Length * 4;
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

            return ONo.Equals(tmp.ONo) && ClassIdentification.Equals(tmp.ClassIdentification) && ContainerPath.Equals(tmp.ContainerPath) && Role.Equals(tmp.Role) && Label.Equals(tmp.Label);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaObjectSearchResult.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ONo.GetHashCode() ^ ClassIdentification.GetHashCode() ^ ContainerPath.GetHashCode() ^ Role.GetHashCode() ^ Label.GetHashCode();
        }

    }

    /// <summary>
    /// Bitset that describes the contents of an OcaSearchResult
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
        /// Class identification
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
        /// Container path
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
        /// Role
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
        /// Label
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

        /// <summary>
        /// 11 unused bit positions
        /// </summary>
        public bool unused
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

    };

    /// <summary>
    /// Describes a group in a grouper.
    /// </summary>
    public class OcaGrouperGroup : OCP1.IDataType
    {

        /// <summary>
        /// Index of group in Grouper
        /// </summary>
        public System.UInt16 Index;

        /// <summary>
        /// Name of the group.
        /// </summary>
        public System.String Name;

        /// <summary>
        /// Object number of the group's proxy. The proxy's class is the same as
        /// the Grouper's citizen class.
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

            return Index.Equals(tmp.Index) && Name.Equals(tmp.Name) && ProxyONo.Equals(tmp.ProxyONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGrouperGroup.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Index.GetHashCode() ^ Name.GetHashCode() ^ ProxyONo.GetHashCode();
        }

    }

    /// <summary>
    /// Describes a citizen of a grouper. Refers to a specific worker object
    /// somewhere in the media network.
    /// </summary>
    public class OcaGrouperCitizen : OCP1.IDataType
    {

        /// <summary>
        /// Index of citizen in Grouper
        /// </summary>
        public System.UInt16 Index;

        /// <summary>
        /// Object path (= hostname + object number) of the worker object that is
        /// the citizen of the grouper.
        /// </summary>
        public OcaOPath ObjectPath;

        /// <summary>
        /// True iff connection from grouper to citizen is healthy.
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

            return Index.Equals(tmp.Index) && ObjectPath.Equals(tmp.ObjectPath) && Online.Equals(tmp.Online);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGrouperCitizen.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Index.GetHashCode() ^ ObjectPath.GetHashCode() ^ Online.GetHashCode();
        }

    }

    /// <summary>
    /// Describes the enrollment of a citizen into a group.
    /// </summary>
    public struct OcaGrouperEnrollment : OCP1.IDataType
    {

        /// <summary>
        /// Grouper's index of group in which the citizen identified by
        /// CitizenIndex is enrolled.
        /// </summary>
        public System.UInt16 GroupIndex;

        /// <summary>
        /// Grouper's index of a citizen enrolled in the group identified by
        /// GroupIndex.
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

            return GroupIndex.Equals(tmp.GroupIndex) && CitizenIndex.Equals(tmp.CitizenIndex);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaGrouperEnrollment.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return GroupIndex.GetHashCode() ^ CitizenIndex.GetHashCode();
        }

    }

    /// <summary>
    /// Select mode of OcaGrouper: master-slave or peer-to-peer
    /// </summary>
    public enum OcaGrouperMode : byte
    {
        /// <summary>
        /// <see cref="DeusO.AES70.Controller.OcaGrouper" /> is in master-slave
        /// mode.
        /// </summary>
        MasterSlave = 1,
        /// <summary>
        /// <see cref="DeusO.AES70.Controller.OcaGrouper" /> is in peer-to-peer
        /// mode.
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
    /// Interpolation law for ramper to use.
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
    /// Status of a device power supply.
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
        /// whichever is appropriate. Else return to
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
    /// States of the ramper. Here are the rules for ramper state change:  A
    /// freshly-constructed ramper's state is NotInitialized.    A ramper
    /// becomes Initialized when : The ramper is NotInitialized; AND
    /// TargetProperty has been set to a valid value; AND  Goal has been set;
    /// AND  Duration has been set.    A ramper becomes Scheduled when It is
    /// Initialized; AND Tstart and TimeMode have been set; AND (Tstart +
    /// Duration) is in the future.    A ramper becomes Enabled when it is
    /// Scheduled AND receives an Enable command.    A ramper becomes Ramping
    /// when: It is Enabled and the ramp start time is reached; OR It is
    /// Initialized, Scheduled, or Enabled and a Start command is received.
    /// Completion of a ramp or Receipt of a Halt command causes the state to
    /// become: Scheduled, if Tstart, Time Mode have been set; AND (Tstart +
    /// Duration) is in the future. Otherwise, Initialized.
    /// </summary>
    public enum OcaRamperState : byte
    {
        /// <summary>
        /// Ramper is not initialized and may not be started or enabled.
        /// </summary>
        NotInitialized = 1,
        /// <summary>
        /// Ramper is initialized sufficiently for nonscheduled ramps to work. A
        /// nonscheduled ramp is one that has no defined start time and must be
        /// started with the Start command.
        /// </summary>
        Iniitialized = 2,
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
    /// Time mode of <see cref="DeusO.AES70.OcaTask" /> agent.
    /// </summary>
    public enum OcaTimeMode : byte
    {
        /// <summary>
        /// <see cref="DeusO.AES70.Controller.OcaRamper" /> or
        /// <see cref="DeusO.AES70.OcaTask" /> time mode is absolute.
        /// </summary>
        Absolute = 1,
        /// <summary>
        /// <see cref="DeusO.AES70.Controller.OcaRamper" /> or
        /// <see cref="DeusO.AES70.OcaTask" /> time mode is relative.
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
    /// An absolute or relative PTP time. Format is standard PTP format: - 48
    /// bit integer seconds - 32 bit integer nanoseconds PLUS a boolean sign
    /// (positive=TRUE) field. Absolute times are always positive. Relative
    /// times may be positive or negative.
    /// </summary>
    public struct OcaTimePTP : OCP1.IDataType
    {

        /// <summary>
        /// TRUE if and only if time value is negative. Absolute times are always
        /// positive.
        /// </summary>
        public System.Boolean Negative;

        /// <summary>
        /// 48 bits of seconds
        /// </summary>
        public System.UInt64 Seconds;

        /// <summary>
        /// 32 bits of nano seconds
        /// </summary>
        public System.UInt32 Nanoseconds;



        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTimePTP(System.Boolean Negative, System.UInt64 Seconds, System.UInt32 Nanoseconds)
        {
            this.Negative = Negative;
            this.Seconds = Seconds;
            this.Nanoseconds = Nanoseconds;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaTimePTP' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaTimePTP v)
        {
            System.Boolean Negative;
            System.UInt64 Seconds;
            System.UInt32 Nanoseconds;
            pos = OCP1.DecodeBoolean(buffer, pos, out Negative);
            pos = OCP1.DecodeUInt64(buffer, pos, out Seconds);
            pos = OCP1.DecodeUInt32(buffer, pos, out Nanoseconds);
            v = new OcaTimePTP(Negative, Seconds, Nanoseconds);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaTimePTP' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return 13;
        }

        public static uint OCP1EncodedLength(OcaTimePTP v)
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

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaTimePTP v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaTimePTP' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaTimePTP tmp = (OcaTimePTP)o;

            return Negative.Equals(tmp.Negative) && Seconds.Equals(tmp.Seconds) && Nanoseconds.Equals(tmp.Nanoseconds);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTimePTP.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Negative.GetHashCode() ^ Seconds.GetHashCode() ^ Nanoseconds.GetHashCode();
        }

    }

    /// <summary>
    /// An execution thread that runs an AES70 Program. Programs are
    /// <see cref="DeusO.AES70.Controller.OcaLibrary" /> volumes that contain
    /// application-specific execution instructions.
    /// </summary>
    public class OcaTask : OCP1.IDataType
    {

        /// <summary>
        /// Task ID - assigned by
        /// <see cref="DeusO.AES70.Controller.OcaTaskManager" />
        /// </summary>
        public System.UInt32 ID;

        /// <summary>
        /// This was not documented in the OCA standard.
        /// </summary>
        public System.String Label;

        /// <summary>
        /// ID of program this task was given or null if it's idle.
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
        /// ONo of relevant <see cref="DeusO.AES70.Controller.OcaTimeSource" />
        /// object or zero to use device time (see OcaDeviceTimeManager).
        /// </summary>
        public System.UInt32 TimeSourceONo;

        /// <summary>
        /// Time at which to start task, or zero if task will be manually started.
        /// If TimeMode=Relative, the actual event start time equals the value of
        /// StartTime plus the absolute time that StartTime was most recently set.
        /// Datatype shall depend on value of TimeUnits: - If TimeUnits is
        /// seconds, datatype shall be OcaTimePTP; - If TimeUnits is samples,
        /// datatype shall be OcaUint64. If TimeMode=Absolute, the actual event
        /// start time equals the value of StartTime
        /// </summary>
        public OcaTimePTP StartTime;

        /// <summary>
        /// Duration of task execution, or zero to run until complete or
        /// explicitly stopped.
        /// </summary>
        public OcaTimePTP Duration;

        /// <summary>
        /// Arbitrary application-specific parameters for the Task and its
        /// Program.
        /// </summary>
        public System.Byte[] ApplicationSpecificParameters;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaTask() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaTask(System.UInt32 ID, System.String Label, OcaLibVolIdentifier ProgramID, System.UInt16 GroupID, OcaTimeMode TimeMode, System.UInt32 TimeSourceONo, OcaTimePTP StartTime, OcaTimePTP Duration, System.Byte[] ApplicationSpecificParameters)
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
            OcaTimePTP StartTime;
            OcaTimePTP Duration;
            System.Byte[] ApplicationSpecificParameters;
            pos = OCP1.DecodeUInt32(buffer, pos, out ID);
            pos = OCP1.DecodeString(buffer, pos, out Label);
            pos = OcaLibVolIdentifier.OCP1Decode(buffer, pos, out ProgramID);
            pos = OCP1.DecodeUInt16(buffer, pos, out GroupID);
            pos = EncodersOcaTimeMode.OCP1Decode(buffer, pos, out TimeMode);
            pos = OCP1.DecodeUInt32(buffer, pos, out TimeSourceONo);
            pos = OcaTimePTP.OCP1Decode(buffer, pos, out StartTime);
            pos = OcaTimePTP.OCP1Decode(buffer, pos, out Duration);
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
            bytes += 13;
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
            pos = Duration.OCP1Encode(buffer, pos);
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

            return ID.Equals(tmp.ID) && Label.Equals(tmp.Label) && ProgramID.Equals(tmp.ProgramID) && GroupID.Equals(tmp.GroupID) && TimeMode.Equals(tmp.TimeMode) && TimeSourceONo.Equals(tmp.TimeSourceONo) && StartTime.Equals(tmp.StartTime) && Duration.Equals(tmp.Duration) && ApplicationSpecificParameters.Equals(tmp.ApplicationSpecificParameters);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaTask.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ID.GetHashCode() ^ Label.GetHashCode() ^ ProgramID.GetHashCode() ^ GroupID.GetHashCode() ^ TimeMode.GetHashCode() ^ TimeSourceONo.GetHashCode() ^ StartTime.GetHashCode() ^ Duration.GetHashCode() ^ ApplicationSpecificParameters.GetHashCode();
        }

    }

    /// <summary>
    /// Commands controllers can send to OcaTasks to change their states
    /// </summary>
    public enum OcaTaskCommand : byte
    {
        /// <summary>
        /// No (invalid) encoding.
        /// </summary>
        None = 0,
        /// <summary>
        /// Initialize task. If successful, resulting task state is Disabled. In
        /// this state, a prescheduled task will not automatically run, nor can
        /// the task be started with a Start command.
        /// </summary>
        Prepare = 1,
        /// <summary>
        /// Make task available for scheduled or manual start. If successful,
        /// resulting task state is Enabled. In this state, the task can be
        /// started manually or at a scheduled time.
        /// </summary>
        Enable = 2,
        /// <summary>
        /// Start task execution immediately. If successful, resulting task state
        /// is Running.
        /// </summary>
        Start = 3,
        /// <summary>
        /// Stop task gracefully. If successful, resulting task state is Stopped.
        /// </summary>
        Stop = 4,
        /// <summary>
        /// Unconditionally terminate task immediately. Resulting task status is
        /// Aborted.
        /// </summary>
        Abort = 5,
        /// <summary>
        /// Place task into Disabled state. In this state, a prescheduled task
        /// will not automatically run, nor can the task be started with a Start
        /// command.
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
    /// States of <see cref="DeusO.AES70.Controller.OcaTaskManager" /> object.
    /// These states represent the overall state of task processing in the
    /// device.  Device task processing state is Enabled by default. In
    /// Enabled state, tasks may be running.   Device task processing state
    /// may be Disabled by the
    /// <see cref="DeusO.AES70.Controller.OcaTaskManager" /> Disable command.
    /// The Disable command will succeed only if no tasks are running.   Tasks
    /// may be stopped by:  passing the
    /// <see cref="DeusO.AES70.Controller.OcaTaskManager" /> a Stop or Abort
    /// command, which will stop all tasks in the device; or passing a Stop or
    /// Abort command to each OcaTaskGroup agent, which will stop all the
    /// tasks in the given task groups; or  passing a Stop or Abort command to
    /// each task individually.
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
        /// A program that may be run by an <see cref="DeusO.AES70.OcaTask" />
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
        /// volume type. A zero value indicates a standard library volume type
        /// defined by the AES70 standard.
        /// </summary>
        public byte[/* 3 */] Authority;

        /// <summary>
        /// ID of library volume type defined by given Authority. Value is unique
        /// within the given Authority. If Authority=0, the values of this
        /// property are given by enum OcaLibVolStandardID.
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

            return Authority.Equals(tmp.Authority) && ID.Equals(tmp.ID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolType.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Authority.GetHashCode() ^ ID.GetHashCode();
        }

    }

    /// <summary>
    /// Full identifier (type + object number) of Library (i.e. of an
    /// <see cref="DeusO.AES70.Controller.OcaLibrary" /> instance)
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

            return Type.Equals(tmp.Type) && ONo.Equals(tmp.ONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibraryIdentifier.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Type.GetHashCode() ^ ONo.GetHashCode();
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
    /// Descriptor of a library volume. See 03
    /// <see cref="DeusO.AES70.Controller.OcaLibrary" /> for explanation.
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
        public OcaTimePTP UpDate;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLibVolMetadata() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibVolMetadata(System.String Name, OcaLibVolType VolType, OcaLibAccess Access, System.UInt32 Version, System.String Creator, OcaTimePTP UpDate)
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
            OcaTimePTP UpDate;
            pos = OCP1.DecodeString(buffer, pos, out Name);
            pos = OcaLibVolType.OCP1Decode(buffer, pos, out VolType);
            pos = EncodersOcaLibAccess.OCP1Decode(buffer, pos, out Access);
            pos = OCP1.DecodeUInt32(buffer, pos, out Version);
            pos = OCP1.DecodeString(buffer, pos, out Creator);
            pos = OcaTimePTP.OCP1Decode(buffer, pos, out UpDate);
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

            return Name.Equals(tmp.Name) && VolType.Equals(tmp.VolType) && Access.Equals(tmp.Access) && Version.Equals(tmp.Version) && Creator.Equals(tmp.Creator) && UpDate.Equals(tmp.UpDate);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolMetadata.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Name.GetHashCode() ^ VolType.GetHashCode() ^ Access.GetHashCode() ^ Version.GetHashCode() ^ Creator.GetHashCode() ^ UpDate.GetHashCode();
        }

    }

    /// <summary>
    /// Library volume. template. Template parameter is datatype of the
    /// volume. See 03 <see cref="DeusO.AES70.Controller.OcaLibrary" /> for
    /// explanation.
    /// </summary>
    public class OcaLibVol : OCP1.IDataType
    {

        /// <summary>
        /// Descriptor of library volume
        /// </summary>
        public OcaLibVolMetadata Metadata;

        /// <summary>
        /// Contents of library volume. Type depends on template parameter.
        /// </summary>
        public System.Byte[] Data;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaLibVol() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaLibVol(OcaLibVolMetadata Metadata, System.Byte[] Data)
        {
            this.Metadata = Metadata;
            this.Data = Data;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaLibVol' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaLibVol v)
        {
            OcaLibVolMetadata Metadata;
            System.Byte[] Data;
            pos = OcaLibVolMetadata.OCP1Decode(buffer, pos, out Metadata);
            pos = OCP1.DecodeBlob(buffer, pos, out Data);
            v = new OcaLibVol(Metadata, Data);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaLibVol' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += Metadata.OCP1EncodedLength();
            bytes += OCP1.EncodedLengthBlob(Data);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaLibVol v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = Metadata.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeBlob(buffer, pos, Data);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaLibVol v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaLibVol' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaLibVol tmp = (OcaLibVol)o;

            return Metadata.Equals(tmp.Metadata) && Data.Equals(tmp.Data);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVol.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return Metadata.GetHashCode() ^ Data.GetHashCode();
        }

    }

    /// <summary>
    /// Library volume data for a Parset (short for Parameter Set) volume. A
    /// Parset is a collection of operating parameter settings that can be
    /// applied to a block. Each Parset is associated with a specific block
    /// type, but not with a specific instance of that type. A Parset may be
    /// applied to any block instance of the associated type. A block's type
    /// is a the object number of its factory or, for factory-defined blocks,
    /// a unique identifier set at time of manufacture.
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

            return TargetBlockType.Equals(tmp.TargetBlockType) && ParData.Equals(tmp.ParData);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibVolData_ParamSet.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return TargetBlockType.GetHashCode() ^ ParData.GetHashCode();
        }

    }

    /// <summary>
    /// A ParamSet assigment is the description of a binding of a ParamSet to
    /// a block instance.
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

            return ParamSetIdentifier.Equals(tmp.ParamSetIdentifier) && TargetBlockONo.Equals(tmp.TargetBlockONo);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaLibParamSetAssignment.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ParamSetIdentifier.GetHashCode() ^ TargetBlockONo.GetHashCode();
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
    /// Descriptor of a system interface used by a network. Format is data
    /// network type dependent.
    /// </summary>
    public class OcaNetworkSystemInterfaceDescriptor : OCP1.IDataType
    {

        /// <summary>
        /// Parameters for the operating system interface the network uses to do
        /// I/O.
        /// </summary>
        public System.Byte[] SystemInterfaceParameters;

        /// <summary>
        /// The data network address that corresponds to this system interface.
        /// </summary>
        public System.Byte[] MyNetworkAddress;


        /// <summary>
        /// Default constructor. Leaves all properties uninitialized.
        /// </summary>
        public OcaNetworkSystemInterfaceDescriptor() { }

        /// <summary>
        /// Initializes all properties to the given value.
        /// </summary>
        public OcaNetworkSystemInterfaceDescriptor(System.Byte[] SystemInterfaceParameters, System.Byte[] MyNetworkAddress)
        {
            this.SystemInterfaceParameters = SystemInterfaceParameters;
            this.MyNetworkAddress = MyNetworkAddress;
        }

        /// <summary>
        /// Decode one instance of <see cref='OcaNetworkSystemInterfaceDescriptor' />.
        /// </summary>
        public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                      out OcaNetworkSystemInterfaceDescriptor v)
        {
            System.Byte[] SystemInterfaceParameters;
            System.Byte[] MyNetworkAddress;
            pos = OCP1.DecodeBlob(buffer, pos, out SystemInterfaceParameters);
            pos = OCP1.DecodeBlob(buffer, pos, out MyNetworkAddress);
            v = new OcaNetworkSystemInterfaceDescriptor(SystemInterfaceParameters, MyNetworkAddress);
            return pos;
        }

        /// <summary>
        /// Returns the length of the encoding of <see cref='OcaNetworkSystemInterfaceDescriptor' />.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint bytes = 0;
            bytes += OCP1.EncodedLengthBlob(SystemInterfaceParameters);
            bytes += OCP1.EncodedLengthBlob(MyNetworkAddress);
            return bytes;
        }

        public static uint OCP1EncodedLength(OcaNetworkSystemInterfaceDescriptor v)
        {
            return v.OCP1EncodedLength();
        }

        /// <summary>
        /// Encode this object.
        /// </summary>
        public uint OCP1Encode(System.Byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeBlob(buffer, pos, SystemInterfaceParameters);
            pos = OCP1.EncodeBlob(buffer, pos, MyNetworkAddress);
            return pos;
        }

        public static uint OCP1Encoder(byte[] buffer, uint pos, OcaNetworkSystemInterfaceDescriptor v)
        {
            return v.OCP1Encode(buffer, pos);
        }

        /// <summary>
        /// Checks equality. Returns <c>true</c> if <c>o</c> is
        /// also of class <see cref='OcaNetworkSystemInterfaceDescriptor' /> and all their properties
        /// are equal.
        /// </summary>
        public override bool Equals(Object o)
        {
            if (o == null || GetType() != o.GetType())
                return false;

            OcaNetworkSystemInterfaceDescriptor tmp = (OcaNetworkSystemInterfaceDescriptor)o;

            return SystemInterfaceParameters.Equals(tmp.SystemInterfaceParameters) && MyNetworkAddress.Equals(tmp.MyNetworkAddress);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkSystemInterfaceDescriptor.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return SystemInterfaceParameters.GetHashCode() ^ MyNetworkAddress.GetHashCode();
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
        /// <summary>
        /// Application network is connected to host data network and is ready for
        /// connection establishing and application data transfer.
        /// </summary>
        Ready = 3,
        /// <summary>
        /// Application network is connected to host data network and is executing
        /// connection establishment and application data transfer.
        /// </summary>
        Running = 4,
        /// <summary>
        /// All application data transfer is paused, but connections are still in
        /// place.
        /// </summary>
        Paused = 5,
        /// <summary>
        /// Network is in the process of stopping all media application data
        /// transport activity and is deleting all media transport connections.
        /// </summary>
        Stopping = 6,
        /// <summary>
        /// No application data transport connections exist, but application
        /// network is still connected to host data network.
        /// </summary>
        Stopped = 7,
        /// <summary>
        /// Application network has ceased all activity due to an error, but
        /// operating storage elements have not been freed.
        /// </summary>
        Fault = 8,
        _Min = 0,
        _Max = 8,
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
        /// Commence media data connection-making and data transfer. Resulting
        /// state = Running.
        /// </summary>
        Start = 2,
        /// <summary>
        /// Temporarily halt all media data transfer, but preserve media
        /// connections. Resulting state = Paused. nb To unpause, a Start command
        /// should be used.
        /// </summary>
        Pause = 3,
        /// <summary>
        /// Cease data transfer and delete all media connections. Resulting state
        /// = Stopped.
        /// </summary>
        Stop = 4,
        /// <summary>
        /// Cease all media transfer, delete all media transport connections, and
        /// disconnect from the host data network. Resulting state = NotReady.
        /// </summary>
        Reset = 5,
        _Min = 0,
        _Max = 5,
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
        /// OCP.3 - Character XML or JSON (tbd) version of OCA protocol, for
        /// serial links and other purposes.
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
        /// Commence media data connection-making and data transfer. Resulting
        /// state = Running.
        /// </summary>
        Start = 1,
        /// <summary>
        /// Pause transferring media data, but preserve media connections.
        /// Resulting state = Paused.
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
    /// Lock states of media clocks.
    /// </summary>
    public enum OcaMediaClockAvailability : byte
    {
        /// <summary>
        /// Media clock is unavailable.
        /// </summary>
        Unavailable = 0,
        /// <summary>
        /// Media clock is available.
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
    /// Media clock nominal rate and associated parameters.
    /// </summary>
    public class OcaMediaClockRate : OCP1.IDataType
    {

        /// <summary>
        /// Nominal clock rate, in hertz.
        /// </summary>
        public System.Single NominalRate;

        /// <summary>
        /// Pull range in hertz. Not all clock types will specify this. Use IEEE
        /// NaN for unspecified value (OcaFrequency is IEEE floating-point).
        /// </summary>
        public System.Single PullRange;

        /// <summary>
        /// Accuracy in ppm. Not all clock types will specify this. Use IEEE NaN
        /// for unspecified value.
        /// </summary>
        public System.Single Accuracy;

        /// <summary>
        /// Maximum jitter in ppm. Not all clock types will specify this. Use IEEE
        /// NaN for unspecified value.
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

            return NominalRate.Equals(tmp.NominalRate) && PullRange.Equals(tmp.PullRange) && Accuracy.Equals(tmp.Accuracy) && JitterMax.Equals(tmp.JitterMax);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaMediaClockRate.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return NominalRate.GetHashCode() ^ PullRange.GetHashCode() ^ Accuracy.GetHashCode() ^ JitterMax.GetHashCode();
        }

    }

    /// <summary>
    /// Types of time references.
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
        /// Time reference is the U.S. Global Positioning System (GPS).
        /// </summary>
        GPS = 3,
        /// <summary>
        /// Time reference is the European Galileo global positioning system.
        /// </summary>
        Galileo = 4,
        /// <summary>
        /// Time reference is the Russian GLONASS global positioning system.
        /// </summary>
        GLONASS = 5,
        _Min = 0,
        _Max = 5,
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
        IEEE_AVB = 7,
        /// <summary>
        /// Time protocol is AES11.
        /// </summary>
        AES11 = 8,
        /// <summary>
        /// Time protocol is Genlock
        /// </summary>
        Genlock = 9,
        _Min = 0,
        _Max = 9,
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
    /// States of time sources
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
    /// Synchronization statuses.
    /// </summary>
    public enum OcaTimeSourceSyncStatus : byte
    {
        /// <summary>
        /// Lock state is undefined.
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
    /// ID of a system interface used by a network. Format is data network
    /// type dependent.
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

            return SystemInterfaceHandle.Equals(tmp.SystemInterfaceHandle) && MyNetworkAddress.Equals(tmp.MyNetworkAddress);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkSystemInterfaceID.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return SystemInterfaceHandle.GetHashCode() ^ MyNetworkAddress.GetHashCode();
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

            return rxPacketErrors.Equals(tmp.rxPacketErrors) && txPacketErrors.Equals(tmp.txPacketErrors);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaNetworkStatistics.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return rxPacketErrors.GetHashCode() ^ txPacketErrors.GetHashCode();
        }

    }

    /// <summary>
    /// A signal source or sink connector at the far end of a stream -
    /// normally, in another device. Not all of the fields of this datatype
    /// need be used. The fields used will depend on remote device type, media
    /// transport network type, and media transport implementation. Normal
    /// usage scenarios are:  Unicast input or output: The
    /// <see cref="DeusO.AES70.OcaStream" /> object is instantiated in an
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object in the
    /// local device, and it links to an
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object in a
    /// remote device.  Multicast input: The
    /// <see cref="DeusO.AES70.OcaStream" /> object is instantiated in an
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object in the
    /// local device, and, it may or may not link to an
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object in a
    /// remote device.  Multicast output: The
    /// <see cref="DeusO.AES70.OcaStream" /> object is instantiated in an
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object in the
    /// local device, but in this case does not link to any specific remote
    /// connector object.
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
        /// Public name or binary ID of node within the host to which this
        /// connector belongs.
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

            return HostID.Equals(tmp.HostID) && NetworkAddress.Equals(tmp.NetworkAddress) && NodeID.Equals(tmp.NodeID) && StreamConnectorID.Equals(tmp.StreamConnectorID);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaStreamConnectorIdentification.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return HostID.GetHashCode() ^ NetworkAddress.GetHashCode() ^ NodeID.GetHashCode() ^ StreamConnectorID.GetHashCode();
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
    /// connector (i.e.
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> instance) of
    /// an <see cref="DeusO.AES70.Controller.OcaStreamNetwork" /> object in
    /// this node and another ("remote") stream connector. Normally, the
    /// remote stream connector is in another node. Each stream is
    /// unidirectional. With respect to the
    /// <see cref="DeusO.AES70.Controller.OcaStreamNetwork" /> object in
    /// question, a stream is either:  Outbound: A signal flow from an output
    /// connector port in the
    /// <see cref="DeusO.AES70.Controller.OcaStreamNetwork" /> object to an
    /// external destination; or Inbound: A signal flow from an external
    /// source to an input connector in the
    /// <see cref="DeusO.AES70.Controller.OcaStreamNetwork" /> object.  An
    /// <see cref="DeusO.AES70.OcaStream" /> object may represent either a
    /// unicast or a multicast stream. Any given
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object may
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
        /// Object number of
        /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object to
        /// which this stream is connected. A value of zero means the stream is
        /// not connected to any connector in this device.
        /// </summary>
        public System.UInt32 LocalConnectorONo;

        /// <summary>
        /// Traffic priority of stream. Values are network implementation
        /// dependant.
        /// </summary>
        public System.UInt16 Priority;

        /// <summary>
        /// Full identifier of the connector at the far end of this stream.
        /// </summary>
        public OcaStreamConnectorIdentification RemoteConnectorIdentification;

        /// <summary>
        /// True iff connection is secure.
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

            return ErrorNumber.Equals(tmp.ErrorNumber) && IDAdvertised.Equals(tmp.IDAdvertised) && Index.Equals(tmp.Index) && Label.Equals(tmp.Label) && LocalConnectorONo.Equals(tmp.LocalConnectorONo) && Priority.Equals(tmp.Priority) && RemoteConnectorIdentification.Equals(tmp.RemoteConnectorIdentification) && Secure.Equals(tmp.Secure) && Status.Equals(tmp.Status) && StreamParameters.Equals(tmp.StreamParameters) && StreamType.Equals(tmp.StreamType);
        }

        /// <summary>
        /// Returns a hash value for this object. This method
        /// is compatible with <see cref='OcaStream.Equals(Object)' />.
        /// </summary>
        public override int GetHashCode()
        {
            return ErrorNumber.GetHashCode() ^ IDAdvertised.GetHashCode() ^ Index.GetHashCode() ^ Label.GetHashCode() ^ LocalConnectorONo.GetHashCode() ^ Priority.GetHashCode() ^ RemoteConnectorIdentification.GetHashCode() ^ Secure.GetHashCode() ^ Status.GetHashCode() ^ StreamParameters.GetHashCode() ^ StreamType.GetHashCode();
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
        /// Connector is connected to at least one stream but data transfer has
        /// been halted by controller request.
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
    /// enum that describes whether a port is a source (= sends program into
    /// the network; "talker") or sink (=receives program from the network;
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

}