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

namespace DeusO.AES70 {
  /*
   * NOTE: these using declarations are not being used at all here.
   * they are only generated (and documented) for information purposes.
   * They can be useful when reading OCA documents in order to decode
   * type information.
   *
   */
  
  
  /// General-purpose short index
  using OcaUint8 = System.Byte;
  
  /// True or false
  using OcaBoolean = System.Boolean;
  
  /// Generic 8 bit integer parameter
  using OcaInt8 = System.SByte;
  
  /// Generic integer parameter
  using OcaInt16 = System.Int16;
  
  /// Generic long integer parameter
  using OcaInt32 = System.Int32;
  
  /// Generic long integer parameter
  using OcaInt64 = System.Int64;
  
  /// General-purpose short index
  using OcaUint16 = System.UInt16;
  
  using OcaUint32 = System.UInt32;
  
  using OcaUint64 = System.UInt64;
  
  /// Generic integer parameter
  using OcaFloat32 = System.Single;
  
  /// Generic integer parameter
  using OcaFloat64 = System.Double;
  
  /// General character string, UTF-8 encoded.
  using OcaString = System.String;
  
  /// Representation of a bitmask that is used on the network to send
  /// bitmask data.
  using OcaBitstring = BitArray;
  
  /// Representation of a binary large object that is used on the network to
  /// send large chunks of binary data.
  // using OcaBlob = System.Byte[];
  
  /// Class identifier field. There is one of these for each level in the
  /// ClassID. The normative definition of the Class identifier is given in
  /// Part 1 of this standard, in the section entitled "Class identifiers".
  /// The UML definition given here is intended to be identical, but in the
  /// case of any discrepancy, Part 1 shall be definitive.
  using OcaClassIDField = System.UInt16;
  
  /// Class identifier : vector that describes the class's ancestry. The
  /// normative definition of the Class identifier is given in Part 1 of
  /// this standard, in the section entitled "Class identifiers". The UML
  /// definition given here is intended to be identical, but in the case of
  /// any discrepancy, Part 1 shall be definitive..
  // using OcaClassID = System.UInt16[];
  
  /// The datatype of a 16-bit bitset member
  using OcaBitSetItem16 = System.UInt16;
  
  /// Class version number, ascending from 1.
  using OcaClassVersionNumber = System.UInt16;
  
  /// Object number of an OCA object.
  using OcaONo = System.UInt32;
  
  /// ID (name or address) of network host found by the discovery process.
  // using OcaNetworkHostID = System.Byte[];
  
  /// Role-name path from a containing block up to an object. If the
  /// containing block is the Root Block the path is an absolute path; if
  /// not, it is a relative path.
  // using OcaNamePath = System.String[];
  
  /// ONo path from a containing block up to an object. If the containing
  /// block is the Root Block the path is an absolute path; if not, it is a
  /// relative path.
  // using OcaONoPath = System.UInt32[];
  
  /// Globally unique identifier of an organization. Equal to the
  /// organization's IEEE OUI or CID. Note that the IEEE defines the OUI
  /// space and the CID space as disjoint, the this OCA identifier is always
  /// completely unique.
  // using OcaOrganizationID = byte[/* 3 */];
  
  /// Base class for classes containing event data. This base class holds
  /// the event data that every event must pass. If an event has additional
  /// parameters they must be added in derived classes, and the derived
  /// classes must take care of marshaling and unmarshaling the additional
  /// data.
  using OcaEventData = OcaEvent;
  
  /// Internal ID of media connector. Unique within its owner, which will be
  /// an OcaMediaTransportNetwork instance.
  using OcaMediaConnectorID = System.UInt16;
  
  using OcaMediaConnectorStatusChangedEventData = OcaMediaConnectorStatus;
  
  /// A ratio expressed in dB. Typically used for gain settings.
  using OcaDB = System.Single;
  
  /// An absolute level value for digital signals, expressed in dB relative
  /// to the device maximum internal digital sample value. For example, a
  /// digital signal whose peak sample value is 7dB below the maximum
  /// digital sample value shall be said to have a peak level of -7 dBFS.
  using OcaDBFS = System.Single;
  
  /// Media stream parameters. Definition is media transport type dependent.
  /// Appropriate subclasses will be defined for specific X210 adaptations.
  // using OcaMediaStreamParameters = System.Byte[];
  
  /// Codec parameters
  using OcaMediaCodingSchemeID = System.UInt16;
  
  /// Event data for events returning object lists, for example the
  /// SynchronizeState event defined in OcaSubscriptionManager.
  // using OcaObjectListEventData = System.UInt32[];
  
  /// An absolute level expressed in dB relative to the nominal device
  /// operating level. The nominal device operating level is a
  /// device-specific signal level chosen as a normal or typical signal
  /// amplitude for the device.
  using OcaDBz = System.Single;
  
  /// An absolute analogue level expressed in dB re 1 volt. This datatype
  /// may only be used for parameters that reflect analogue signal values,
  /// e.g. pre-ADC input signals and post-DAC output signals.
  using OcaDBV = System.Single;
  
  /// An absolute analogue level expressed in dB re 0.774 volts. This
  /// datatype may only be used for parameters that reflect analogue signal
  /// values, e.g. pre-ADC input signals and post-DAC output signals.
  using OcaDBu = System.Single;
  
  /// Voltage in volts.
  using OcaVoltage = System.Single;
  
  /// Current in amperes
  using OcaCurrent = System.Single;
  
  /// Strong datatype for frequency in Hertz.
  using OcaFrequency = System.Single;
  
  /// Strong datatype for frequency response.
  using OcaFrequencyResponse = Dictionary<System.Single, System.Single>;
  
  /// Time of day in OCA standard format
  using OcaTimeOfDay = System.UInt64;
  
  /// Strong datatype for time interval in seconds.
  using OcaTimeInterval = System.Single;
  
  /// General-purpose period of time in milliseconds. As this type is mostly
  /// used for management purposes an integer base type is used and it is
  /// expressed in milliseconds.
  using OcaPeriod = System.UInt32;
  
  /// Strong datatype for temperature in degrees Celsius.
  using OcaTemperature = System.Single;
  
  /// Object number of an OCA object.
  using OcaProtoONo = System.UInt32;
  
  /// Describes proto-member of a block factory
  using OcaProtoMember = System.UInt32;
  
  /// Coordinate value (x or y) for OcaMatrix. Value is zero-relative, i.e.
  /// the first row or column is number zero. A value of 65535 means all
  /// rows or columns.
  using OcaMatrixCoordinate = System.UInt16;
  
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
  /// interpreted as follows:  c1 = longitude c2 = latitude c3 = altitude rX
  /// not used rY not used rZ not used 
  using OcaPositionAndRotation = System.Single;
  
  /// ID of an OcaTaskGroup object.
  using OcaTaskGroupID = System.UInt16;
  
  /// ID of an OcaTask slot.
  using OcaTaskSlotID = System.UInt16;
  
  /// Unique identifier of a library volume within its library.
  using OcaLibVolID = System.UInt32;
  
  /// Library volume data for a Patch volume. A Patch a collection of
  /// ParamSet assignments. A ParamSet assigment is the description of a
  /// binding of a ParamSet to a block instance. To "apply" a Patch is to
  /// apply all of its assignments. To apply an assignment is to set all of
  /// its ParamSet's parameter values into its block.
  // using OcaLibVolData_Patch = OcaLibParamSetAssignment[];
  
  /// Generic host ID.
  // using OcaApplicationNetworkServiceID = System.Byte[];
  
  /// Generic network address.
  // using OcaNetworkAddress = System.Byte[];
  
  /// Codec parameters
  using OcaSDPString = System.String;
  
  /// Clock offset in NTP format
  using OcaTimeOffset = System.UInt64;
  
  /// ID (name or GUID) of network node. There may be one or more nodes per
  /// host. Nodes offer media network services, and are what is discovered
  /// by discovery processes. Each instance of OcaNetwork (or one of its
  /// subclasses) is a node.
  // using OcaNetworkNodeID = System.Byte[];
  
  /// An index of a pin of an OcaNetworkSignalChannel object. This is a CM2
  /// class, deprecated as of OCA 1.4 .
  using OcaStreamConnectorPinIndex = System.UInt16;
  
  /// External ID of a signal channel. Name or number, depending on
  /// transport architecture being used. This datatype is deprecated as of
  /// OCA 1.4
  // using OcaNetworkSignalChannelID = System.Byte[];
  
  /// Public ID of a network stream connector. Name or number, depending on
  /// transport architecture being used.
  // using OcaStreamConnectorID = System.Byte[];
  
  /// Public ID of a stream. Name or number, depending on transport
  /// architecture being used.
  // using OcaStreamID = System.Byte[];
  
  /// Media stream parameters. Definition is media transport type dependent.
  /// Appropriate subclasses will be defined for specific X210 adaptations.
  // using OcaStreamParameters = System.Byte[];
  
  /// Internal handle of a stream.
  using OcaStreamIndex = System.UInt16;
  
  
  
  /// Enum that describes all available base datatypes.
  public enum OcaBaseDataType : byte {
      None = 0,
      OcaBoolean = 1,
      OcaInt8 = 2,
      OcaInt16 = 3,
      OcaInt32 = 4,
      OcaInt64 = 5,
      OcaUint8 = 6,
      OcaUint16 = 7,
      OcaUint32 = 8,
      OcaUint64 = 9,
      OcaFloat32 = 10,
      OcaFloat64 = 11,
      OcaString = 12,
      OcaBitstring = 13,
      OcaBlob = 14,
      OcaBlobFixedLen = 15,
  };
  
  /// The datatype of an enumeration choice. Long format, used if normal
  /// 8-bit format isn't going to be big enough.
  public class OcaEnumItem16 : OCP1.DataType {
  
    public System.UInt16 Value;
  
  
    public OcaEnumItem16() {
    }
  
    public OcaEnumItem16(System.UInt16 Value) {
      this.Value = Value;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaEnumItem16 v) {
      System.UInt16 Value;
      pos = OCP1.DecodeUInt16(buffer, pos, out Value);
      v = new OcaEnumItem16(Value);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(Value);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, Value);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaEnumItem16 tmp = (OcaEnumItem16)o;
  
      return Value.Equals(tmp.Value);
    }
  
    public override int GetHashCode() {
      return Value.GetHashCode();
    }
  }
  
  /// Enumeration (16-bit) for of software &amp; firmware components in the
  /// device. Except for the boot loader, all other values of this enum are
  /// device-specific and will be specified by subclassing this class.
  public enum OcaComponent : ushort {
      BootLoader = 0,
  };
  
  /// Representation of a version number of a (hardware/software) component
  /// of a device in the form of Major.Minor.Build (e.g. 1.0.123).
  public class OcaVersion : OCP1.DataType {
  
    /// The major version number.
    public System.UInt32 Major;
  
    /// The minor version number.
    public System.UInt32 Minor;
  
    /// The build number. May be 0 if it is not used (e.g. for a hardware
    /// component).
    public System.UInt32 Build;
  
    /// The component.
    public OcaComponent Component;
  
  
    public OcaVersion() {
    }
  
    public OcaVersion(System.UInt32 Major, System.UInt32 Minor, System.UInt32 Build, OcaComponent Component) {
      this.Major = Major;
      this.Minor = Minor;
      this.Build = Build;
      this.Component = Component;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaVersion v) {
      System.UInt32 Major;
      System.UInt32 Minor;
      System.UInt32 Build;
      OcaComponent Component;
      pos = OCP1.DecodeUInt32(buffer, pos, out Major);
      pos = OCP1.DecodeUInt32(buffer, pos, out Minor);
      pos = OCP1.DecodeUInt32(buffer, pos, out Build);
      pos = OCP1.DecoderEnum16<OcaComponent>(buffer, pos, out Component);
      v = new OcaVersion(Major, Minor, Build, Component);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(Major);
      bytes += OCP1.EncodedLengthUInt32(Minor);
      bytes += OCP1.EncodedLengthUInt32(Build);
      bytes += OCP1.EncodedLengthEnum16<OcaComponent>(Component);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, Major);
      pos = OCP1.EncodeUInt32(buffer, pos, Minor);
      pos = OCP1.EncodeUInt32(buffer, pos, Build);
      pos = OCP1.EncoderEnum16<OcaComponent>(buffer, pos, Component);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaVersion tmp = (OcaVersion)o;
  
      return Major.Equals(tmp.Major) && Minor.Equals(tmp.Minor) && Build.Equals(tmp.Build) && Component.Equals(tmp.Component);
    }
  
    public override int GetHashCode() {
      return Major.GetHashCode() ^ Minor.GetHashCode() ^ Build.GetHashCode() ^ Component.GetHashCode();
    }
  }
  
  public class OcaClassIdentification : OCP1.DataType {
  
    public System.UInt16[] ClassID;
  
    /// Version number of the class.
    public System.UInt16 ClassVersion;
  
  
    public OcaClassIdentification() {
    }
  
    public OcaClassIdentification(System.UInt16[] ClassID, System.UInt16 ClassVersion) {
      this.ClassID = ClassID;
      this.ClassVersion = ClassVersion;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaClassIdentification v) {
      System.UInt16[] ClassID;
      System.UInt16 ClassVersion;
      pos = OCP1.DecoderArray<System.UInt16>(OCP1.DecodeUInt16)(buffer, pos, out ClassID);
      pos = OCP1.DecodeUInt16(buffer, pos, out ClassVersion);
      v = new OcaClassIdentification(ClassID, ClassVersion);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthArray<System.UInt16>(OCP1.EncodedLengthUInt16)(ClassID);
      bytes += OCP1.EncodedLengthUInt16(ClassVersion);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncoderArray<System.UInt16>(OCP1.EncodeUInt16)(buffer, pos, ClassID);
      pos = OCP1.EncodeUInt16(buffer, pos, ClassVersion);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaClassIdentification tmp = (OcaClassIdentification)o;
  
      return ClassID.Equals(tmp.ClassID) && ClassVersion.Equals(tmp.ClassVersion);
    }
  
    public override int GetHashCode() {
      return ClassID.GetHashCode() ^ ClassVersion.GetHashCode();
    }
  }
  
  /// Object address. Composite of network address in which object resides,
  /// and object number.
  public class OcaOPath : OCP1.DataType {
  
    /// Host ID of device that contains the referenced object.
    public System.Byte[] HostID;
  
    /// Object number of referenced object.
    public System.UInt32 ONo;
  
  
    public OcaOPath() {
    }
  
    public OcaOPath(System.Byte[] HostID, System.UInt32 ONo) {
      this.HostID = HostID;
      this.ONo = ONo;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaOPath v) {
      System.Byte[] HostID;
      System.UInt32 ONo;
      pos = OCP1.DecodeBlob(buffer, pos, out HostID);
      pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
      v = new OcaOPath(HostID, ONo);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthBlob(HostID);
      bytes += OCP1.EncodedLengthUInt32(ONo);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeBlob(buffer, pos, HostID);
      pos = OCP1.EncodeUInt32(buffer, pos, ONo);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaOPath tmp = (OcaOPath)o;
  
      return HostID.Equals(tmp.HostID) && ONo.Equals(tmp.ONo);
    }
  
    public override int GetHashCode() {
      return HostID.GetHashCode() ^ ONo.GetHashCode();
    }
  }
  
  /// Object identification. Composite of object number and object's class.
  /// Used mainly in discovery processes.
  public class OcaObjectIdentification : OCP1.DataType {
  
    /// Object number of referenced object.
    public System.UInt32 ONo;
  
    /// Class identification of referenced object.
    public OcaClassIdentification ClassIdentification;
  
  
    public OcaObjectIdentification() {
    }
  
    public OcaObjectIdentification(System.UInt32 ONo, OcaClassIdentification ClassIdentification) {
      this.ONo = ONo;
      this.ClassIdentification = ClassIdentification;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaObjectIdentification v) {
      System.UInt32 ONo;
      OcaClassIdentification ClassIdentification;
      pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
      pos = OcaClassIdentification.OCP1Decode(buffer, pos, out ClassIdentification);
      v = new OcaObjectIdentification(ONo, ClassIdentification);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(ONo);
      bytes += OCP1.EncodedLengthClass<OcaClassIdentification>()(ClassIdentification);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, ONo);
      pos = OCP1.EncodeClass<OcaClassIdentification>()(buffer, pos, ClassIdentification);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaObjectIdentification tmp = (OcaObjectIdentification)o;
  
      return ONo.Equals(tmp.ONo) && ClassIdentification.Equals(tmp.ClassIdentification);
    }
  
    public override int GetHashCode() {
      return ONo.GetHashCode() ^ ClassIdentification.GetHashCode();
    }
  }
  
  /// Representation of an OCA method ID. A class may define at most 255
  /// methods of its own. Additional methods may be inherited, so the total
  /// number may exceed 255.
  public class OcaMethodID : OCP1.DataType {
  
    /// Level in tree of class which defines this method (1=root)
    public System.UInt16 DefLevel;
  
    /// Index of the method (in the class description).
    public System.UInt16 MethodIndex;
  
  
    public OcaMethodID() {
    }
  
    public OcaMethodID(System.UInt16 DefLevel, System.UInt16 MethodIndex) {
      this.DefLevel = DefLevel;
      this.MethodIndex = MethodIndex;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMethodID v) {
      System.UInt16 DefLevel;
      System.UInt16 MethodIndex;
      pos = OCP1.DecodeUInt16(buffer, pos, out DefLevel);
      pos = OCP1.DecodeUInt16(buffer, pos, out MethodIndex);
      v = new OcaMethodID(DefLevel, MethodIndex);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(DefLevel);
      bytes += OCP1.EncodedLengthUInt16(MethodIndex);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, DefLevel);
      pos = OCP1.EncodeUInt16(buffer, pos, MethodIndex);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMethodID tmp = (OcaMethodID)o;
  
      return DefLevel.Equals(tmp.DefLevel) && MethodIndex.Equals(tmp.MethodIndex);
    }
  
    public override int GetHashCode() {
      return DefLevel.GetHashCode() ^ MethodIndex.GetHashCode();
    }
  }
  
  /// Representation of an OCA property ID. A class may define at most 255
  /// properties of its own. Additional properties may be inherited, so the
  /// total number may exceed 255.
  public class OcaPropertyID : OCP1.DataType {
  
    /// Level in tree of class which defines this property (1=root)
    public System.UInt16 DefLevel;
  
    /// Index of the property (in the class description).
    public System.UInt16 PropertyIndex;
  
  
    public OcaPropertyID() {
    }
  
    public OcaPropertyID(System.UInt16 DefLevel, System.UInt16 PropertyIndex) {
      this.DefLevel = DefLevel;
      this.PropertyIndex = PropertyIndex;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaPropertyID v) {
      System.UInt16 DefLevel;
      System.UInt16 PropertyIndex;
      pos = OCP1.DecodeUInt16(buffer, pos, out DefLevel);
      pos = OCP1.DecodeUInt16(buffer, pos, out PropertyIndex);
      v = new OcaPropertyID(DefLevel, PropertyIndex);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(DefLevel);
      bytes += OCP1.EncodedLengthUInt16(PropertyIndex);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, DefLevel);
      pos = OCP1.EncodeUInt16(buffer, pos, PropertyIndex);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaPropertyID tmp = (OcaPropertyID)o;
  
      return DefLevel.Equals(tmp.DefLevel) && PropertyIndex.Equals(tmp.PropertyIndex);
    }
  
    public override int GetHashCode() {
      return DefLevel.GetHashCode() ^ PropertyIndex.GetHashCode();
    }
  }
  
  /// Representation of an OCA event ID. A class may define at most 255
  /// events of its own. Additional events may be inherited, so the total
  /// number may exceed 255.
  public class OcaEventID : OCP1.DataType {
  
    /// Level in tree of class which defines this event (1=root)
    public System.UInt16 DefLevel;
  
    /// Index of the event (in the class description).
    public System.UInt16 EventIndex;
  
  
    public OcaEventID() {
    }
  
    public OcaEventID(System.UInt16 DefLevel, System.UInt16 EventIndex) {
      this.DefLevel = DefLevel;
      this.EventIndex = EventIndex;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaEventID v) {
      System.UInt16 DefLevel;
      System.UInt16 EventIndex;
      pos = OCP1.DecodeUInt16(buffer, pos, out DefLevel);
      pos = OCP1.DecodeUInt16(buffer, pos, out EventIndex);
      v = new OcaEventID(DefLevel, EventIndex);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(DefLevel);
      bytes += OCP1.EncodedLengthUInt16(EventIndex);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, DefLevel);
      pos = OCP1.EncodeUInt16(buffer, pos, EventIndex);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaEventID tmp = (OcaEventID)o;
  
      return DefLevel.Equals(tmp.DefLevel) && EventIndex.Equals(tmp.EventIndex);
    }
  
    public override int GetHashCode() {
      return DefLevel.GetHashCode() ^ EventIndex.GetHashCode();
    }
  }
  
  /// Description of an OCA property, including property ID, Get and Set
  /// method IDs, and datatype.
  public class OcaPropertyDescriptor : OCP1.DataType {
  
    public OcaPropertyID PropertyID;
  
    /// The base datatype of the property. Chosen from an enum datatype that
    /// represents the available set of basedatatypes.
    public OcaBaseDataType BaseDataType;
  
    /// Method ID of GET method
    public OcaMethodID GetterMethodID;
  
    /// Method ID of SET method
    public OcaMethodID SetterMethodID;
  
  
    public OcaPropertyDescriptor() {
    }
  
    public OcaPropertyDescriptor(OcaPropertyID PropertyID, OcaBaseDataType BaseDataType, OcaMethodID GetterMethodID, OcaMethodID SetterMethodID) {
      this.PropertyID = PropertyID;
      this.BaseDataType = BaseDataType;
      this.GetterMethodID = GetterMethodID;
      this.SetterMethodID = SetterMethodID;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaPropertyDescriptor v) {
      OcaPropertyID PropertyID;
      OcaBaseDataType BaseDataType;
      OcaMethodID GetterMethodID;
      OcaMethodID SetterMethodID;
      pos = OcaPropertyID.OCP1Decode(buffer, pos, out PropertyID);
      pos = OCP1.DecoderEnum8<OcaBaseDataType>(buffer, pos, out BaseDataType);
      pos = OcaMethodID.OCP1Decode(buffer, pos, out GetterMethodID);
      pos = OcaMethodID.OCP1Decode(buffer, pos, out SetterMethodID);
      v = new OcaPropertyDescriptor(PropertyID, BaseDataType, GetterMethodID, SetterMethodID);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaPropertyID>()(PropertyID);
      bytes += OCP1.EncodedLengthEnum8<OcaBaseDataType>(BaseDataType);
      bytes += OCP1.EncodedLengthClass<OcaMethodID>()(GetterMethodID);
      bytes += OCP1.EncodedLengthClass<OcaMethodID>()(SetterMethodID);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaPropertyID>()(buffer, pos, PropertyID);
      pos = OCP1.EncoderEnum8<OcaBaseDataType>(buffer, pos, BaseDataType);
      pos = OCP1.EncodeClass<OcaMethodID>()(buffer, pos, GetterMethodID);
      pos = OCP1.EncodeClass<OcaMethodID>()(buffer, pos, SetterMethodID);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaPropertyDescriptor tmp = (OcaPropertyDescriptor)o;
  
      return PropertyID.Equals(tmp.PropertyID) && BaseDataType.Equals(tmp.BaseDataType) && GetterMethodID.Equals(tmp.GetterMethodID) && SetterMethodID.Equals(tmp.SetterMethodID);
    }
  
    public override int GetHashCode() {
      return PropertyID.GetHashCode() ^ BaseDataType.GetHashCode() ^ GetterMethodID.GetHashCode() ^ SetterMethodID.GetHashCode();
    }
  }
  
  /// Template for complete identification of an OCA property instance,
  /// including object number, property ID, Get and Set method IDs, and
  /// datatype.
  public class OcaProperty : OCP1.DataType {
  
    /// Object number
    public System.UInt32 ONo;
  
    /// Property descriptor.
    public OcaPropertyDescriptor Descriptor;
  
  
    public OcaProperty() {
    }
  
    public OcaProperty(System.UInt32 ONo, OcaPropertyDescriptor Descriptor) {
      this.ONo = ONo;
      this.Descriptor = Descriptor;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaProperty v) {
      System.UInt32 ONo;
      OcaPropertyDescriptor Descriptor;
      pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
      pos = OcaPropertyDescriptor.OCP1Decode(buffer, pos, out Descriptor);
      v = new OcaProperty(ONo, Descriptor);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(ONo);
      bytes += OCP1.EncodedLengthClass<OcaPropertyDescriptor>()(Descriptor);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, ONo);
      pos = OCP1.EncodeClass<OcaPropertyDescriptor>()(buffer, pos, Descriptor);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaProperty tmp = (OcaProperty)o;
  
      return ONo.Equals(tmp.ONo) && Descriptor.Equals(tmp.Descriptor);
    }
  
    public override int GetHashCode() {
      return ONo.GetHashCode() ^ Descriptor.GetHashCode();
    }
  }
  
  /// Standard status codes returned from method calls.
  public enum OcaStatus : byte {
      OK = 0,
      ProtocolVersionError = 1,
      DeviceError = 2,
      Locked = 3,
      BadFormat = 4,
      BadONo = 5,
      ParameterError = 6,
      ParameterOutOfRange = 7,
      NotImplemented = 8,
      InvalidRequest = 9,
      ProcessingFailed = 10,
      BadMethod = 11,
      PartiallySucceeded = 12,
      Timeout = 13,
      BufferOverflow = 14,
  };
  
  /// Type of string comparison.
  public enum OcaStringComparisonType : byte {
      Exact = 0,
      Substring = 1,
      Contains = 2,
      ExactCaseInsensitive = 3,
      SubstringCaseInsensitive = 4,
      ContainsCaseInsensitive = 5,
  };
  
  /// Structure that describes a manager instance.
  public class OcaManagerDescriptor : OCP1.DataType {
  
    /// Object number of this manager instance.
    public System.UInt32 ObjectNumber;
  
    /// Name of the manager instance.
    public System.String Name;
  
    /// ClassID of the class from which the manager instance was created.
    public System.UInt16[] ClassID;
  
    /// Version number of the class from which this instance was created.
    public System.UInt16 ClassVersion;
  
  
    public OcaManagerDescriptor() {
    }
  
    public OcaManagerDescriptor(System.UInt32 ObjectNumber, System.String Name, System.UInt16[] ClassID, System.UInt16 ClassVersion) {
      this.ObjectNumber = ObjectNumber;
      this.Name = Name;
      this.ClassID = ClassID;
      this.ClassVersion = ClassVersion;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaManagerDescriptor v) {
      System.UInt32 ObjectNumber;
      System.String Name;
      System.UInt16[] ClassID;
      System.UInt16 ClassVersion;
      pos = OCP1.DecodeUInt32(buffer, pos, out ObjectNumber);
      pos = OCP1.DecodeString(buffer, pos, out Name);
      pos = OCP1.DecoderArray<System.UInt16>(OCP1.DecodeUInt16)(buffer, pos, out ClassID);
      pos = OCP1.DecodeUInt16(buffer, pos, out ClassVersion);
      v = new OcaManagerDescriptor(ObjectNumber, Name, ClassID, ClassVersion);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(ObjectNumber);
      bytes += OCP1.EncodedLengthString(Name);
      bytes += OCP1.EncodedLengthArray<System.UInt16>(OCP1.EncodedLengthUInt16)(ClassID);
      bytes += OCP1.EncodedLengthUInt16(ClassVersion);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, ObjectNumber);
      pos = OCP1.EncodeString(buffer, pos, Name);
      pos = OCP1.EncoderArray<System.UInt16>(OCP1.EncodeUInt16)(buffer, pos, ClassID);
      pos = OCP1.EncodeUInt16(buffer, pos, ClassVersion);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaManagerDescriptor tmp = (OcaManagerDescriptor)o;
  
      return ObjectNumber.Equals(tmp.ObjectNumber) && Name.Equals(tmp.Name) && ClassID.Equals(tmp.ClassID) && ClassVersion.Equals(tmp.ClassVersion);
    }
  
    public override int GetHashCode() {
      return ObjectNumber.GetHashCode() ^ Name.GetHashCode() ^ ClassID.GetHashCode() ^ ClassVersion.GetHashCode();
    }
  }
  
  public static class OcaManagerDefaultObjectNumbers {
    public const uint DeviceManager = 1;
    public const uint SecurityManager = 2;
    public const uint FirmwareManager = 3;
    public const uint SubscriptionManager = 4;
    public const uint PowerManager = 5;
    public const uint NetworkManager = 6;
    public const uint MediaClockManager = 7;
    public const uint LibraryManager = 8;
    public const uint AudioProcessingManager = 9;
    public const uint DeviceTimeManager = 10;
    public const uint TaskManager = 11;
    public const uint CodingManager = 12;
    public const uint DiagnosticManager = 13;
  }
  
  /// Bitset defining bit flags that indicate the device states CAP devices
  /// can be in. The state is returned by the device's Device Manager on
  /// request. Any combination of the flags may be returned, unless
  /// specified otherwise for the specific flag. The value 0x0000 indicates
  /// the device is fully operational.
  public enum OcaDeviceState : ushort {
      Operational = 0x0001,
      Disabled = 0x0002,
      Error = 0x0004,
      Initializing = 0x0008,
      Updating = 0x0010,
  };
  
  /// 64 bit device type GUID.
  public class OcaModelGUID : OCP1.DataType {
  
    /// 8 reserved bits.
    public byte[/* 1 */] Reserved;
  
    /// IEEE Manufacturer code. Unique worldwide.
    public byte[/* 3 */] MfrCode;
  
    /// Model code. Unique within the given manufacturer's products. May be
    /// set freely by the manufacturer.
    public byte[/* 4 */] ModelCode;
  
  
    public OcaModelGUID() {
    }
  
    public OcaModelGUID(byte[/* 1 */] Reserved, byte[/* 3 */] MfrCode, byte[/* 4 */] ModelCode) {
      this.Reserved = Reserved;
      this.MfrCode = MfrCode;
      this.ModelCode = ModelCode;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaModelGUID v) {
      byte[/* 1 */] Reserved;
      byte[/* 3 */] MfrCode;
      byte[/* 4 */] ModelCode;
      pos = OCP1.DecoderBlobFixedLen(1)(buffer, pos, out Reserved);
      pos = OCP1.DecoderBlobFixedLen(3)(buffer, pos, out MfrCode);
      pos = OCP1.DecoderBlobFixedLen(4)(buffer, pos, out ModelCode);
      v = new OcaModelGUID(Reserved, MfrCode, ModelCode);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthBlobFixedLen(1)(Reserved);
      bytes += OCP1.EncodedLengthBlobFixedLen(3)(MfrCode);
      bytes += OCP1.EncodedLengthBlobFixedLen(4)(ModelCode);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncoderBlobFixedLen(1)(buffer, pos, Reserved);
      pos = OCP1.EncoderBlobFixedLen(3)(buffer, pos, MfrCode);
      pos = OCP1.EncoderBlobFixedLen(4)(buffer, pos, ModelCode);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaModelGUID tmp = (OcaModelGUID)o;
  
      return Reserved.Equals(tmp.Reserved) && MfrCode.Equals(tmp.MfrCode) && ModelCode.Equals(tmp.ModelCode);
    }
  
    public override int GetHashCode() {
      return Reserved.GetHashCode() ^ MfrCode.GetHashCode() ^ ModelCode.GetHashCode();
    }
  }
  
  /// Friendly description of this particular product model.
  public class OcaModelDescription : OCP1.DataType {
  
    /// Name of manufacturer.
    public System.String Manufacturer;
  
    /// Name of this model (whatever the manufacturer wants to call it).
    public System.String Name;
  
    /// Text name for the version of this model, e.g. "1.2.1a".
    public System.String Version;
  
  
    public OcaModelDescription() {
    }
  
    public OcaModelDescription(System.String Manufacturer, System.String Name, System.String Version) {
      this.Manufacturer = Manufacturer;
      this.Name = Name;
      this.Version = Version;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaModelDescription v) {
      System.String Manufacturer;
      System.String Name;
      System.String Version;
      pos = OCP1.DecodeString(buffer, pos, out Manufacturer);
      pos = OCP1.DecodeString(buffer, pos, out Name);
      pos = OCP1.DecodeString(buffer, pos, out Version);
      v = new OcaModelDescription(Manufacturer, Name, Version);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthString(Manufacturer);
      bytes += OCP1.EncodedLengthString(Name);
      bytes += OCP1.EncodedLengthString(Version);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeString(buffer, pos, Manufacturer);
      pos = OCP1.EncodeString(buffer, pos, Name);
      pos = OCP1.EncodeString(buffer, pos, Version);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaModelDescription tmp = (OcaModelDescription)o;
  
      return Manufacturer.Equals(tmp.Manufacturer) && Name.Equals(tmp.Name) && Version.Equals(tmp.Version);
    }
  
    public override int GetHashCode() {
      return Manufacturer.GetHashCode() ^ Name.GetHashCode() ^ Version.GetHashCode();
    }
  }
  
  /// Enumeration of reasons for device reset.
  public enum OcaResetCause : byte {
      PowerOn = 0,
      InternalError = 1,
      Upgrade = 2,
      ExternalRequest = 3,
  };
  
  /// Enumeration defining the power states that OCA devices can be in. The
  /// state is returned by the device's Power Manager on request.
  public enum OcaPowerState : byte {
      None = 0,
      Working = 1,
      Standby = 2,
      Off = 3,
  };
  
  /// Representation of an OCA event, i.e. the unique combination of emitter
  /// ONo and the EventID.
  public class OcaEvent : OCP1.DataType {
  
    /// Object number of the emitter.
    public System.UInt32 EmitterONo;
  
    /// Event ID of the subscribed event.
    public OcaEventID EventID;
  
  
    public OcaEvent() {
    }
  
    public OcaEvent(System.UInt32 EmitterONo, OcaEventID EventID) {
      this.EmitterONo = EmitterONo;
      this.EventID = EventID;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaEvent v) {
      System.UInt32 EmitterONo;
      OcaEventID EventID;
      pos = OCP1.DecodeUInt32(buffer, pos, out EmitterONo);
      pos = OcaEventID.OCP1Decode(buffer, pos, out EventID);
      v = new OcaEvent(EmitterONo, EventID);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(EmitterONo);
      bytes += OCP1.EncodedLengthClass<OcaEventID>()(EventID);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, EmitterONo);
      pos = OCP1.EncodeClass<OcaEventID>()(buffer, pos, EventID);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaEvent tmp = (OcaEvent)o;
  
      return EmitterONo.Equals(tmp.EmitterONo) && EventID.Equals(tmp.EventID);
    }
  
    public override int GetHashCode() {
      return EmitterONo.GetHashCode() ^ EventID.GetHashCode();
    }
  }
  
  /// Representation of an OCA method, i.e. the unique combination of an ONo
  /// and a MethodID.
  public class OcaMethod : OCP1.DataType {
  
    /// The object number
    public System.UInt32 ONo;
  
    /// The method ID
    public OcaMethodID MethodID;
  
  
    public OcaMethod() {
    }
  
    public OcaMethod(System.UInt32 ONo, OcaMethodID MethodID) {
      this.ONo = ONo;
      this.MethodID = MethodID;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMethod v) {
      System.UInt32 ONo;
      OcaMethodID MethodID;
      pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
      pos = OcaMethodID.OCP1Decode(buffer, pos, out MethodID);
      v = new OcaMethod(ONo, MethodID);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(ONo);
      bytes += OCP1.EncodedLengthClass<OcaMethodID>()(MethodID);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, ONo);
      pos = OCP1.EncodeClass<OcaMethodID>()(buffer, pos, MethodID);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMethod tmp = (OcaMethod)o;
  
      return ONo.Equals(tmp.ONo) && MethodID.Equals(tmp.MethodID);
    }
  
    public override int GetHashCode() {
      return ONo.GetHashCode() ^ MethodID.GetHashCode();
    }
  }
  
  /// Enum describing property change type.
  public enum OcaPropertyChangeType : byte {
      CurrentChanged = 1,
      MinChanged = 2,
      MaxChanged = 3,
      ItemAdded = 4,
      ItemChanged = 5,
      ItemDeleted = 6,
  };
  
  /// Bitset describing which elements of a media connector have changed.
  public enum OcaMediaConnectorElement : ushort {
      PinMap = 0x0001,
      Connection = 0x0002,
      Coding = 0x0004,
      AlignmentLevel = 0x0008,
      AlignmentGain = 0x0010,
  };
  
  /// Status options for a stream connector.
  public enum OcaMediaConnectorState : byte {
      Stopped = 0,
      SettingUp = 1,
      Running = 2,
      Paused = 3,
      Fault = 4,
  };
  
  /// Represents the current status of a media (source or sink) connector.
  public class OcaMediaConnectorStatus : OCP1.DataType {
  
    /// ID of the connector for which this status is valid
    public System.UInt16 ConnectorID;
  
    /// Connector state
    public OcaMediaConnectorState State;
  
    /// Indicates what type of error the connector is in (only relevant if the
    /// State is Fault).
    public System.UInt16 ErrorCode;
  
  
    public OcaMediaConnectorStatus() {
    }
  
    public OcaMediaConnectorStatus(System.UInt16 ConnectorID, OcaMediaConnectorState State, System.UInt16 ErrorCode) {
      this.ConnectorID = ConnectorID;
      this.State = State;
      this.ErrorCode = ErrorCode;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaConnectorStatus v) {
      System.UInt16 ConnectorID;
      OcaMediaConnectorState State;
      System.UInt16 ErrorCode;
      pos = OCP1.DecodeUInt16(buffer, pos, out ConnectorID);
      pos = OCP1.DecoderEnum8<OcaMediaConnectorState>(buffer, pos, out State);
      pos = OCP1.DecodeUInt16(buffer, pos, out ErrorCode);
      v = new OcaMediaConnectorStatus(ConnectorID, State, ErrorCode);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(ConnectorID);
      bytes += OCP1.EncodedLengthEnum8<OcaMediaConnectorState>(State);
      bytes += OCP1.EncodedLengthUInt16(ErrorCode);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
      pos = OCP1.EncoderEnum8<OcaMediaConnectorState>(buffer, pos, State);
      pos = OCP1.EncodeUInt16(buffer, pos, ErrorCode);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaConnectorStatus tmp = (OcaMediaConnectorStatus)o;
  
      return ConnectorID.Equals(tmp.ConnectorID) && State.Equals(tmp.State) && ErrorCode.Equals(tmp.ErrorCode);
    }
  
    public override int GetHashCode() {
      return ConnectorID.GetHashCode() ^ State.GetHashCode() ^ ErrorCode.GetHashCode();
    }
  }
  
  /// Enum that describes whether a port is for input or output.
  public enum OcaPortMode : byte {
      Input = 1,
      Output = 2,
  };
  
  /// Unique identifier of input or output port within a given worker or
  /// block class. Port numbers are ordinals starting at 1, and there are
  /// separate numbering spaces for input and output ports.
  public class OcaPortID : OCP1.DataType {
  
    /// Enum that indicates whether the port is for input or output.
    public OcaPortMode Mode;
  
    /// Index of port within given input or output set of specified object.
    public System.UInt16 Index;
  
  
    public OcaPortID() {
    }
  
    public OcaPortID(OcaPortMode Mode, System.UInt16 Index) {
      this.Mode = Mode;
      this.Index = Index;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaPortID v) {
      OcaPortMode Mode;
      System.UInt16 Index;
      pos = OCP1.DecoderEnum8<OcaPortMode>(buffer, pos, out Mode);
      pos = OCP1.DecodeUInt16(buffer, pos, out Index);
      v = new OcaPortID(Mode, Index);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthEnum8<OcaPortMode>(Mode);
      bytes += OCP1.EncodedLengthUInt16(Index);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncoderEnum8<OcaPortMode>(buffer, pos, Mode);
      pos = OCP1.EncodeUInt16(buffer, pos, Index);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaPortID tmp = (OcaPortID)o;
  
      return Mode.Equals(tmp.Mode) && Index.Equals(tmp.Index);
    }
  
    public override int GetHashCode() {
      return Mode.GetHashCode() ^ Index.GetHashCode();
    }
  }
  
  /// Type of media endpoint: unicast or multicast.
  public enum OcaMediaStreamCastMode : byte {
      None = 0,
      Unicast = 1,
      Multicast = 2,
  };
  
  /// A single-channel or multichannel connection between a local media
  /// connector (i.e. OcaMedia(Source/Sink)Connector instance) of an
  /// OcaMediaTransportNetwork object in this node and another ("remote")
  /// media source or sink. Normally, the remote source or sink is in
  /// another node. The remote end may or may not be an OCA-compliant
  /// device. A connection is unidirectional. Its direction is determined by
  /// the connector that owns the connection. Its direction is either: 
  /// Outbound: A signal flow from a source connector to an external
  /// destination; or Inbound: A signal flow from an external source to a
  /// sink connector.  An <see cref="DeusO.AES70.OcaMediaConnection" />
  /// object may represent a connection to either a unicast or a multicast
  /// stream. Any given OcaMedia(Source/Sink)Connector object will only have
  /// one media connection. In non-OCA documents, connections are sometimes
  /// referred to as streams or flows.
  public class OcaMediaConnection : OCP1.DataType {
  
    /// True iff connection is secure.
    public System.Boolean Secure;
  
    /// Stream parameters (encoding, sampling, etc). Details TBD
    public System.Byte[] StreamParameters;
  
    /// Unicast or multicast
    public OcaMediaStreamCastMode StreamCastMode;
  
  
    public OcaMediaConnection() {
    }
  
    public OcaMediaConnection(System.Boolean Secure, System.Byte[] StreamParameters, OcaMediaStreamCastMode StreamCastMode) {
      this.Secure = Secure;
      this.StreamParameters = StreamParameters;
      this.StreamCastMode = StreamCastMode;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaConnection v) {
      System.Boolean Secure;
      System.Byte[] StreamParameters;
      OcaMediaStreamCastMode StreamCastMode;
      pos = OCP1.DecodeBoolean(buffer, pos, out Secure);
      pos = OCP1.DecodeBlob(buffer, pos, out StreamParameters);
      pos = OCP1.DecoderEnum8<OcaMediaStreamCastMode>(buffer, pos, out StreamCastMode);
      v = new OcaMediaConnection(Secure, StreamParameters, StreamCastMode);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthBoolean(Secure);
      bytes += OCP1.EncodedLengthBlob(StreamParameters);
      bytes += OCP1.EncodedLengthEnum8<OcaMediaStreamCastMode>(StreamCastMode);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeBoolean(buffer, pos, Secure);
      pos = OCP1.EncodeBlob(buffer, pos, StreamParameters);
      pos = OCP1.EncoderEnum8<OcaMediaStreamCastMode>(buffer, pos, StreamCastMode);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaConnection tmp = (OcaMediaConnection)o;
  
      return Secure.Equals(tmp.Secure) && StreamParameters.Equals(tmp.StreamParameters) && StreamCastMode.Equals(tmp.StreamCastMode);
    }
  
    public override int GetHashCode() {
      return Secure.GetHashCode() ^ StreamParameters.GetHashCode() ^ StreamCastMode.GetHashCode();
    }
  }
  
  /// Codec ID + Coding parameters
  public class OcaMediaCoding : OCP1.DataType {
  
    /// ID of coding scheme to use.
    public System.UInt16 CodingSchemeID;
  
    /// Coding parameters. Content is coding-scheme-dependent.
    public System.String CodecParameters;
  
    /// Object number of OcaMediaClock3 object to use for this coding scheme.
    /// May be zero if no OcaMediaClock3 object is used.
    public System.UInt32 ClockONo;
  
  
    public OcaMediaCoding() {
    }
  
    public OcaMediaCoding(System.UInt16 CodingSchemeID, System.String CodecParameters, System.UInt32 ClockONo) {
      this.CodingSchemeID = CodingSchemeID;
      this.CodecParameters = CodecParameters;
      this.ClockONo = ClockONo;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaCoding v) {
      System.UInt16 CodingSchemeID;
      System.String CodecParameters;
      System.UInt32 ClockONo;
      pos = OCP1.DecodeUInt16(buffer, pos, out CodingSchemeID);
      pos = OCP1.DecodeString(buffer, pos, out CodecParameters);
      pos = OCP1.DecodeUInt32(buffer, pos, out ClockONo);
      v = new OcaMediaCoding(CodingSchemeID, CodecParameters, ClockONo);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(CodingSchemeID);
      bytes += OCP1.EncodedLengthString(CodecParameters);
      bytes += OCP1.EncodedLengthUInt32(ClockONo);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, CodingSchemeID);
      pos = OCP1.EncodeString(buffer, pos, CodecParameters);
      pos = OCP1.EncodeUInt32(buffer, pos, ClockONo);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaCoding tmp = (OcaMediaCoding)o;
  
      return CodingSchemeID.Equals(tmp.CodingSchemeID) && CodecParameters.Equals(tmp.CodecParameters) && ClockONo.Equals(tmp.ClockONo);
    }
  
    public override int GetHashCode() {
      return CodingSchemeID.GetHashCode() ^ CodecParameters.GetHashCode() ^ ClockONo.GetHashCode();
    }
  }
  
  /// Media source (i.e. output) connector. Connects to an outbound stream.
  /// Collected by OcaMediaTransportNetwork.
  public class OcaMediaSourceConnector : OCP1.DataType {
  
    /// Internal ID.
    public System.UInt16 IDInternal;
  
    /// Public name of connector. May be published to the media transport
    /// network, depending on the type of network.
    public System.String IDExternal;
  
    /// Descriptor of the stream connection to this connector. If there is no
    /// stream connected to this controller, (i.e. property Connected =
    /// FALSE), the value of this property is undefined.
    public OcaMediaConnection Connection;
  
    /// Specification of coding used by this connector.
    public OcaMediaCoding Coding;
  
    /// Number of pins in this connector.
    public System.UInt16 PinCount;
  
    /// Map of stream pins (source channels) to OCA ports (input ports) of the
    /// owning OcaMediaNetwork object. This defines what source channels are
    /// sent to the network. A pin is identified by an
    /// <see cref="DeusO.AES70.OcaUint16" /> with value 1..MaxPinCount. Not
    /// having a certain pin identifier in this map means that the pin is
    /// empty (i.e. not carrying a source channel).
    public Dictionary<System.UInt16, OcaPortID> ChannelPinMap;
  
    /// Alignment level of the interface. Note that the dBFS value is
    /// referenced to the interface's fullscale value, not to device's
    /// internal fullscale value.
    public System.Single AlignmentLevel;
  
  
    public OcaMediaSourceConnector() {
    }
  
    public OcaMediaSourceConnector(System.UInt16 IDInternal, System.String IDExternal, OcaMediaConnection Connection, OcaMediaCoding Coding, System.UInt16 PinCount, Dictionary<System.UInt16, OcaPortID> ChannelPinMap, System.Single AlignmentLevel) {
      this.IDInternal = IDInternal;
      this.IDExternal = IDExternal;
      this.Connection = Connection;
      this.Coding = Coding;
      this.PinCount = PinCount;
      this.ChannelPinMap = ChannelPinMap;
      this.AlignmentLevel = AlignmentLevel;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaSourceConnector v) {
      System.UInt16 IDInternal;
      System.String IDExternal;
      OcaMediaConnection Connection;
      OcaMediaCoding Coding;
      System.UInt16 PinCount;
      Dictionary<System.UInt16, OcaPortID> ChannelPinMap;
      System.Single AlignmentLevel;
      pos = OCP1.DecodeUInt16(buffer, pos, out IDInternal);
      pos = OCP1.DecodeString(buffer, pos, out IDExternal);
      pos = OcaMediaConnection.OCP1Decode(buffer, pos, out Connection);
      pos = OcaMediaCoding.OCP1Decode(buffer, pos, out Coding);
      pos = OCP1.DecodeUInt16(buffer, pos, out PinCount);
      pos = OCP1.DecoderMap<System.UInt16, OcaPortID>(OCP1.DecodeUInt16, OcaPortID.OCP1Decode)(buffer, pos, out ChannelPinMap);
      pos = OCP1.DecodeSingle(buffer, pos, out AlignmentLevel);
      v = new OcaMediaSourceConnector(IDInternal, IDExternal, Connection, Coding, PinCount, ChannelPinMap, AlignmentLevel);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(IDInternal);
      bytes += OCP1.EncodedLengthString(IDExternal);
      bytes += OCP1.EncodedLengthClass<OcaMediaConnection>()(Connection);
      bytes += OCP1.EncodedLengthClass<OcaMediaCoding>()(Coding);
      bytes += OCP1.EncodedLengthUInt16(PinCount);
      bytes += OCP1.EncodedLengthMap<System.UInt16, OcaPortID>(OCP1.EncodedLengthUInt16, OCP1.EncodedLengthClass<OcaPortID>())(ChannelPinMap);
      bytes += OCP1.EncodedLengthSingle(AlignmentLevel);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, IDInternal);
      pos = OCP1.EncodeString(buffer, pos, IDExternal);
      pos = OCP1.EncodeClass<OcaMediaConnection>()(buffer, pos, Connection);
      pos = OCP1.EncodeClass<OcaMediaCoding>()(buffer, pos, Coding);
      pos = OCP1.EncodeUInt16(buffer, pos, PinCount);
      pos = OCP1.EncoderMap<System.UInt16, OcaPortID>(OCP1.EncodeUInt16, OCP1.EncodeClass<OcaPortID>())(buffer, pos, ChannelPinMap);
      pos = OCP1.EncodeSingle(buffer, pos, AlignmentLevel);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaSourceConnector tmp = (OcaMediaSourceConnector)o;
  
      return IDInternal.Equals(tmp.IDInternal) && IDExternal.Equals(tmp.IDExternal) && Connection.Equals(tmp.Connection) && Coding.Equals(tmp.Coding) && PinCount.Equals(tmp.PinCount) && ChannelPinMap.Equals(tmp.ChannelPinMap) && AlignmentLevel.Equals(tmp.AlignmentLevel);
    }
  
    public override int GetHashCode() {
      return IDInternal.GetHashCode() ^ IDExternal.GetHashCode() ^ Connection.GetHashCode() ^ Coding.GetHashCode() ^ PinCount.GetHashCode() ^ ChannelPinMap.GetHashCode() ^ AlignmentLevel.GetHashCode();
    }
  }
  
  public class OcaMediaSourceConnectorChangedEventData : OCP1.DataType {
    public OcaEvent Event;
  
    /// The media source connector for which the changed event holds (i.e.
    /// that is added, deleted or changed).
    public OcaMediaSourceConnector SourceConnector;
  
    /// Indicates what type of change occurred. Only ItemAdded, ItemChanged
    /// and ItemDeleted can be used in this event data.
    public OcaPropertyChangeType ChangeType;
  
    /// Indicates which element(s) of the connector changed. If the connector
    /// is added or deleted, all bits in this bitset shall be set.
    public OcaMediaConnectorElement ChangedElement;
  
  
    public OcaMediaSourceConnectorChangedEventData() {
    }
  
    public OcaMediaSourceConnectorChangedEventData(OcaEvent Event, OcaMediaSourceConnector SourceConnector, OcaPropertyChangeType ChangeType, OcaMediaConnectorElement ChangedElement) {
      this.Event = Event;
      this.SourceConnector = SourceConnector;
      this.ChangeType = ChangeType;
      this.ChangedElement = ChangedElement;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaSourceConnectorChangedEventData v) {
      OcaEvent Event;
      OcaMediaSourceConnector SourceConnector;
      OcaPropertyChangeType ChangeType;
      OcaMediaConnectorElement ChangedElement;
      pos = OcaEvent.OCP1Decode(buffer, pos, out Event);
      pos = OcaMediaSourceConnector.OCP1Decode(buffer, pos, out SourceConnector);
      pos = OCP1.DecoderEnum8<OcaPropertyChangeType>(buffer, pos, out ChangeType);
      pos = OCP1.DecoderEnum16<OcaMediaConnectorElement>(buffer, pos, out ChangedElement);
      v = new OcaMediaSourceConnectorChangedEventData(Event, SourceConnector, ChangeType, ChangedElement);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaEvent>()(Event);
      bytes += OCP1.EncodedLengthClass<OcaMediaSourceConnector>()(SourceConnector);
      bytes += OCP1.EncodedLengthEnum8<OcaPropertyChangeType>(ChangeType);
      bytes += OCP1.EncodedLengthEnum16<OcaMediaConnectorElement>(ChangedElement);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, Event);
      pos = OCP1.EncodeClass<OcaMediaSourceConnector>()(buffer, pos, SourceConnector);
      pos = OCP1.EncoderEnum8<OcaPropertyChangeType>(buffer, pos, ChangeType);
      pos = OCP1.EncoderEnum16<OcaMediaConnectorElement>(buffer, pos, ChangedElement);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaSourceConnectorChangedEventData tmp = (OcaMediaSourceConnectorChangedEventData)o;
  
      return Event.Equals(tmp.Event) && SourceConnector.Equals(tmp.SourceConnector) && ChangeType.Equals(tmp.ChangeType) && ChangedElement.Equals(tmp.ChangedElement);
    }
  
    public override int GetHashCode() {
      return Event.GetHashCode() ^ SourceConnector.GetHashCode() ^ ChangeType.GetHashCode() ^ ChangedElement.GetHashCode();
    }
  }
  
  /// Media sink (i.e. input) connector. Connects to an inbound stream.
  /// Collected by OcaMediaTransportNetwork.
  public class OcaMediaSinkConnector : OCP1.DataType {
  
    /// Internal ID.
    public System.UInt16 IDInternal;
  
    /// Public name of connector. May be published to the media transport
    /// network, depending on the type of network.
    public System.String IDExternal;
  
    /// Descriptor of the stream connection to this connector. If there is no
    /// stream connected to this controller, (i.e. property Connected =
    /// FALSE), the value of this property is undefined.
    public OcaMediaConnection Connection;
  
    /// Specification of coding used by this connector.
    public OcaMediaCoding Coding;
  
    /// Number of pins in this connector.
    public System.UInt16 PinCount;
  
    /// Map of stream pins (sink channels) to OCA ports (output ports) of the
    /// owning OcaMediaNetwork object. This defines what pins that are
    /// received from the network are sent to what OCA ports. A pin can only
    /// carry one network channel, but can be sent to multiple ports. That is
    /// why this data member is a multimap, a pin identifier can map to
    /// multiple ports. A pin is identified by an
    /// <see cref="DeusO.AES70.OcaUint16" /> with value 1..MaxPinCount. Not
    /// having a certain pin identifier in this map means that the pin is
    /// empty (i.e. not carrying a sink channel). A pin identifier cannot be
    /// part of the map more than MaxChannelsPerPin times, unless
    /// MaxChannelsPerPin is zero.
    public Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap;
  
    /// Alignment level of the interface. Note that the dBFS value is
    /// referenced to the interface's fullscale value, not to device's
    /// internal fullscale value.
    public System.Single AlignmentLevel;
  
    /// Alignment gain for the connector. This value will be applied to all
    /// signals incoming through all pins.
    public System.Single AlignmentGain;
  
  
    public OcaMediaSinkConnector() {
    }
  
    public OcaMediaSinkConnector(System.UInt16 IDInternal, System.String IDExternal, OcaMediaConnection Connection, OcaMediaCoding Coding, System.UInt16 PinCount, Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap, System.Single AlignmentLevel, System.Single AlignmentGain) {
      this.IDInternal = IDInternal;
      this.IDExternal = IDExternal;
      this.Connection = Connection;
      this.Coding = Coding;
      this.PinCount = PinCount;
      this.ChannelPinMap = ChannelPinMap;
      this.AlignmentLevel = AlignmentLevel;
      this.AlignmentGain = AlignmentGain;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaSinkConnector v) {
      System.UInt16 IDInternal;
      System.String IDExternal;
      OcaMediaConnection Connection;
      OcaMediaCoding Coding;
      System.UInt16 PinCount;
      Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap;
      System.Single AlignmentLevel;
      System.Single AlignmentGain;
      pos = OCP1.DecodeUInt16(buffer, pos, out IDInternal);
      pos = OCP1.DecodeString(buffer, pos, out IDExternal);
      pos = OcaMediaConnection.OCP1Decode(buffer, pos, out Connection);
      pos = OcaMediaCoding.OCP1Decode(buffer, pos, out Coding);
      pos = OCP1.DecodeUInt16(buffer, pos, out PinCount);
      pos = OCP1.DecoderMultiMap<System.UInt16, OcaPortID>(OCP1.DecodeUInt16, OcaPortID.OCP1Decode)(buffer, pos, out ChannelPinMap);
      pos = OCP1.DecodeSingle(buffer, pos, out AlignmentLevel);
      pos = OCP1.DecodeSingle(buffer, pos, out AlignmentGain);
      v = new OcaMediaSinkConnector(IDInternal, IDExternal, Connection, Coding, PinCount, ChannelPinMap, AlignmentLevel, AlignmentGain);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(IDInternal);
      bytes += OCP1.EncodedLengthString(IDExternal);
      bytes += OCP1.EncodedLengthClass<OcaMediaConnection>()(Connection);
      bytes += OCP1.EncodedLengthClass<OcaMediaCoding>()(Coding);
      bytes += OCP1.EncodedLengthUInt16(PinCount);
      bytes += OCP1.EncodedLengthMultiMap<System.UInt16, OcaPortID>(OCP1.EncodedLengthUInt16, OCP1.EncodedLengthClass<OcaPortID>())(ChannelPinMap);
      bytes += OCP1.EncodedLengthSingle(AlignmentLevel);
      bytes += OCP1.EncodedLengthSingle(AlignmentGain);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, IDInternal);
      pos = OCP1.EncodeString(buffer, pos, IDExternal);
      pos = OCP1.EncodeClass<OcaMediaConnection>()(buffer, pos, Connection);
      pos = OCP1.EncodeClass<OcaMediaCoding>()(buffer, pos, Coding);
      pos = OCP1.EncodeUInt16(buffer, pos, PinCount);
      pos = OCP1.EncoderMultiMap<System.UInt16, OcaPortID>(OCP1.EncodeUInt16, OCP1.EncodeClass<OcaPortID>())(buffer, pos, ChannelPinMap);
      pos = OCP1.EncodeSingle(buffer, pos, AlignmentLevel);
      pos = OCP1.EncodeSingle(buffer, pos, AlignmentGain);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaSinkConnector tmp = (OcaMediaSinkConnector)o;
  
      return IDInternal.Equals(tmp.IDInternal) && IDExternal.Equals(tmp.IDExternal) && Connection.Equals(tmp.Connection) && Coding.Equals(tmp.Coding) && PinCount.Equals(tmp.PinCount) && ChannelPinMap.Equals(tmp.ChannelPinMap) && AlignmentLevel.Equals(tmp.AlignmentLevel) && AlignmentGain.Equals(tmp.AlignmentGain);
    }
  
    public override int GetHashCode() {
      return IDInternal.GetHashCode() ^ IDExternal.GetHashCode() ^ Connection.GetHashCode() ^ Coding.GetHashCode() ^ PinCount.GetHashCode() ^ ChannelPinMap.GetHashCode() ^ AlignmentLevel.GetHashCode() ^ AlignmentGain.GetHashCode();
    }
  }
  
  public class OcaMediaSinkConnectorChangedEventData : OCP1.DataType {
    public OcaEvent Event;
  
    /// The media source connector for which the changed event holds (i.e.
    /// that is added, deleted or changed).
    public OcaMediaSinkConnector SinkConnector;
  
    /// Indicates what type of change occurred. Only ItemAdded, ItemChanged
    /// and ItemDeleted can be used in this event data.
    public OcaPropertyChangeType ChangeType;
  
    /// Indicates which element(s) of the connector changed. If the connector
    /// is added or deleted, all bits in this bitset shall be set.
    public OcaMediaConnectorElement ChangedElement;
  
  
    public OcaMediaSinkConnectorChangedEventData() {
    }
  
    public OcaMediaSinkConnectorChangedEventData(OcaEvent Event, OcaMediaSinkConnector SinkConnector, OcaPropertyChangeType ChangeType, OcaMediaConnectorElement ChangedElement) {
      this.Event = Event;
      this.SinkConnector = SinkConnector;
      this.ChangeType = ChangeType;
      this.ChangedElement = ChangedElement;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaSinkConnectorChangedEventData v) {
      OcaEvent Event;
      OcaMediaSinkConnector SinkConnector;
      OcaPropertyChangeType ChangeType;
      OcaMediaConnectorElement ChangedElement;
      pos = OcaEvent.OCP1Decode(buffer, pos, out Event);
      pos = OcaMediaSinkConnector.OCP1Decode(buffer, pos, out SinkConnector);
      pos = OCP1.DecoderEnum8<OcaPropertyChangeType>(buffer, pos, out ChangeType);
      pos = OCP1.DecoderEnum16<OcaMediaConnectorElement>(buffer, pos, out ChangedElement);
      v = new OcaMediaSinkConnectorChangedEventData(Event, SinkConnector, ChangeType, ChangedElement);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaEvent>()(Event);
      bytes += OCP1.EncodedLengthClass<OcaMediaSinkConnector>()(SinkConnector);
      bytes += OCP1.EncodedLengthEnum8<OcaPropertyChangeType>(ChangeType);
      bytes += OCP1.EncodedLengthEnum16<OcaMediaConnectorElement>(ChangedElement);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, Event);
      pos = OCP1.EncodeClass<OcaMediaSinkConnector>()(buffer, pos, SinkConnector);
      pos = OCP1.EncoderEnum8<OcaPropertyChangeType>(buffer, pos, ChangeType);
      pos = OCP1.EncoderEnum16<OcaMediaConnectorElement>(buffer, pos, ChangedElement);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaSinkConnectorChangedEventData tmp = (OcaMediaSinkConnectorChangedEventData)o;
  
      return Event.Equals(tmp.Event) && SinkConnector.Equals(tmp.SinkConnector) && ChangeType.Equals(tmp.ChangeType) && ChangedElement.Equals(tmp.ChangedElement);
    }
  
    public override int GetHashCode() {
      return Event.GetHashCode() ^ SinkConnector.GetHashCode() ^ ChangeType.GetHashCode() ^ ChangedElement.GetHashCode();
    }
  }
  
  /// Event data for event OcaNumericObserver.Observation
  public class OcaObservationEventData : OCP1.DataType {
  
    /// The event that was raised. This field is not normally part of event
    /// data datatypes and was erroneously included this one; it is now
    /// retained for forward compatibility.
    public OcaEvent Event;
  
    /// The observed value that the event is reporting.
    public System.Double Reading;
  
  
    public OcaObservationEventData() {
    }
  
    public OcaObservationEventData(OcaEvent Event, System.Double Reading) {
      this.Event = Event;
      this.Reading = Reading;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaObservationEventData v) {
      OcaEvent Event;
      System.Double Reading;
      pos = OcaEvent.OCP1Decode(buffer, pos, out Event);
      pos = OCP1.DecodeDouble(buffer, pos, out Reading);
      v = new OcaObservationEventData(Event, Reading);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaEvent>()(Event);
      bytes += OCP1.EncodedLengthDouble(Reading);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, Event);
      pos = OCP1.EncodeDouble(buffer, pos, Reading);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaObservationEventData tmp = (OcaObservationEventData)o;
  
      return Event.Equals(tmp.Event) && Reading.Equals(tmp.Reading);
    }
  
    public override int GetHashCode() {
      return Event.GetHashCode() ^ Reading.GetHashCode();
    }
  }
  
  /// Event data for event OcaNumericObserver.Observation
  public class OcaObservationListEventData : OCP1.DataType {
  
    /// The event that was raised. This field is not normally part of event
    /// data datatypes and was erroneously included this one; it is now
    /// retained for forward compatibility.
    public OcaEvent Event;
  
    /// The list of observed values that the event is reporting.
    public System.Double[] Reading;
  
  
    public OcaObservationListEventData() {
    }
  
    public OcaObservationListEventData(OcaEvent Event, System.Double[] Reading) {
      this.Event = Event;
      this.Reading = Reading;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaObservationListEventData v) {
      OcaEvent Event;
      System.Double[] Reading;
      pos = OcaEvent.OCP1Decode(buffer, pos, out Event);
      pos = OCP1.DecoderArray<System.Double>(OCP1.DecodeDouble)(buffer, pos, out Reading);
      v = new OcaObservationListEventData(Event, Reading);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaEvent>()(Event);
      bytes += OCP1.EncodedLengthArray<System.Double>(OCP1.EncodedLengthDouble)(Reading);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, Event);
      pos = OCP1.EncoderArray<System.Double>(OCP1.EncodeDouble)(buffer, pos, Reading);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaObservationListEventData tmp = (OcaObservationListEventData)o;
  
      return Event.Equals(tmp.Event) && Reading.Equals(tmp.Reading);
    }
  
    public override int GetHashCode() {
      return Event.GetHashCode() ^ Reading.GetHashCode();
    }
  }
  
  /// Enum describing status change types, as used in OcaGrouper's
  /// StatusChange event.
  public enum OcaGrouperStatusChangeType : byte {
      citizenAdded = 1,
      citizenDeleted = 2,
      citizenConnectionLost = 3,
      citizenConnectionReEstablished = 4,
      citizenError = 5,
      enrollment = 6,
      unEnrollment = 7,
  };
  
  /// Class that defines the event data parameter for the StatusChange event
  /// defined in OcaGrouper.
  public class OcaGrouperStatusChangeEventData : OCP1.DataType {
    public OcaEvent Event;
  
    /// Index of relevant group, or zero if event is non-group-specific.
    public System.UInt16 groupIndex;
  
    /// Index of citizen within given grouper, or zero if event is
    /// non-citizen-specific.
    public System.UInt16 citizenIndex;
  
    /// Type of change.
    public OcaGrouperStatusChangeType changeType;
  
  
    public OcaGrouperStatusChangeEventData() {
    }
  
    public OcaGrouperStatusChangeEventData(OcaEvent Event, System.UInt16 groupIndex, System.UInt16 citizenIndex, OcaGrouperStatusChangeType changeType) {
      this.Event = Event;
      this.groupIndex = groupIndex;
      this.citizenIndex = citizenIndex;
      this.changeType = changeType;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaGrouperStatusChangeEventData v) {
      OcaEvent Event;
      System.UInt16 groupIndex;
      System.UInt16 citizenIndex;
      OcaGrouperStatusChangeType changeType;
      pos = OcaEvent.OCP1Decode(buffer, pos, out Event);
      pos = OCP1.DecodeUInt16(buffer, pos, out groupIndex);
      pos = OCP1.DecodeUInt16(buffer, pos, out citizenIndex);
      pos = OCP1.DecoderEnum8<OcaGrouperStatusChangeType>(buffer, pos, out changeType);
      v = new OcaGrouperStatusChangeEventData(Event, groupIndex, citizenIndex, changeType);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaEvent>()(Event);
      bytes += OCP1.EncodedLengthUInt16(groupIndex);
      bytes += OCP1.EncodedLengthUInt16(citizenIndex);
      bytes += OCP1.EncodedLengthEnum8<OcaGrouperStatusChangeType>(changeType);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, Event);
      pos = OCP1.EncodeUInt16(buffer, pos, groupIndex);
      pos = OCP1.EncodeUInt16(buffer, pos, citizenIndex);
      pos = OCP1.EncoderEnum8<OcaGrouperStatusChangeType>(buffer, pos, changeType);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaGrouperStatusChangeEventData tmp = (OcaGrouperStatusChangeEventData)o;
  
      return Event.Equals(tmp.Event) && groupIndex.Equals(tmp.groupIndex) && citizenIndex.Equals(tmp.citizenIndex) && changeType.Equals(tmp.changeType);
    }
  
    public override int GetHashCode() {
      return Event.GetHashCode() ^ groupIndex.GetHashCode() ^ citizenIndex.GetHashCode() ^ changeType.GetHashCode();
    }
  }
  
  /// Enum for subscriptions that specifies whether its notification
  /// messages are to be delivered by reliable means (e.g. TCP) or fast
  /// means (e.g. UDP).
  public enum OcaNotificationDeliveryMode : byte {
      Reliable = 1,
      Fast = 2,
  };
  
  /// Enum describing OcaSubscriptionManager states.
  public enum OcaSubscriptionManagerState : byte {
      Normal = 1,
      EventsDisabled = 2,
  };
  
  /// An absolute level expressed in dB above the given absolute reference
  /// level.
  public class OcaDBr : OCP1.DataType {
  
    /// Absolute level in decibels relative to value of Ref property.
    public System.Single Value;
  
    /// Reference level in dBz. See the definition of
    /// <see cref="DeusO.AES70.OcaDBz" /> for an explanation of the dBz unit.
    public System.Single Ref;
  
  
    public OcaDBr() {
    }
  
    public OcaDBr(System.Single Value, System.Single Ref) {
      this.Value = Value;
      this.Ref = Ref;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaDBr v) {
      System.Single Value;
      System.Single Ref;
      pos = OCP1.DecodeSingle(buffer, pos, out Value);
      pos = OCP1.DecodeSingle(buffer, pos, out Ref);
      v = new OcaDBr(Value, Ref);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthSingle(Value);
      bytes += OCP1.EncodedLengthSingle(Ref);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeSingle(buffer, pos, Value);
      pos = OCP1.EncodeSingle(buffer, pos, Ref);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaDBr tmp = (OcaDBr)o;
  
      return Value.Equals(tmp.Value) && Ref.Equals(tmp.Ref);
    }
  
    public override int GetHashCode() {
      return Value.GetHashCode() ^ Ref.GetHashCode();
    }
  }
  
  /// Complex impedance. Expressed as a magnitude and phase.
  public class OcaImpedance : OCP1.DataType {
  
    /// Impedance magnitude in ohms.
    public System.Single Magnitude;
  
    /// Impedance phase in radians.
    public System.Single Phase;
  
  
    public OcaImpedance() {
    }
  
    public OcaImpedance(System.Single Magnitude, System.Single Phase) {
      this.Magnitude = Magnitude;
      this.Phase = Phase;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaImpedance v) {
      System.Single Magnitude;
      System.Single Phase;
      pos = OCP1.DecodeSingle(buffer, pos, out Magnitude);
      pos = OCP1.DecodeSingle(buffer, pos, out Phase);
      v = new OcaImpedance(Magnitude, Phase);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthSingle(Magnitude);
      bytes += OCP1.EncodedLengthSingle(Phase);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeSingle(buffer, pos, Magnitude);
      pos = OCP1.EncodeSingle(buffer, pos, Phase);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaImpedance tmp = (OcaImpedance)o;
  
      return Magnitude.Equals(tmp.Magnitude) && Phase.Equals(tmp.Phase);
    }
  
    public override int GetHashCode() {
      return Magnitude.GetHashCode() ^ Phase.GetHashCode();
    }
  }
  
  /// Mute states
  public enum OcaMuteState : byte {
      Muted = 1,
      Unmuted = 2,
  };
  
  /// Polarity states
  public enum OcaPolarityState : byte {
      NonInverted = 1,
      Inverted = 2,
  };
  
  /// Enumeration of types of delay units that are available in OCA.
  public enum OcaDelayUnit : byte {
      Time = 1,
      Distance = 2,
      Samples = 3,
      Microseconds = 4,
      Milliseconds = 5,
      Centimeters = 6,
      Inches = 7,
      Feet = 8,
  };
  
  /// Multifield descriptor that defines a delay value element.
  public class OcaDelayValue : OCP1.DataType {
  
    /// The delay value.
    public System.Single DelayValue;
  
    /// The unit of the delay value.
    public OcaDelayUnit DelayUnit;
  
  
    public OcaDelayValue() {
    }
  
    public OcaDelayValue(System.Single DelayValue, OcaDelayUnit DelayUnit) {
      this.DelayValue = DelayValue;
      this.DelayUnit = DelayUnit;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaDelayValue v) {
      System.Single DelayValue;
      OcaDelayUnit DelayUnit;
      pos = OCP1.DecodeSingle(buffer, pos, out DelayValue);
      pos = OCP1.DecoderEnum8<OcaDelayUnit>(buffer, pos, out DelayUnit);
      v = new OcaDelayValue(DelayValue, DelayUnit);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthSingle(DelayValue);
      bytes += OCP1.EncodedLengthEnum8<OcaDelayUnit>(DelayUnit);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeSingle(buffer, pos, DelayValue);
      pos = OCP1.EncoderEnum8<OcaDelayUnit>(buffer, pos, DelayUnit);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaDelayValue tmp = (OcaDelayValue)o;
  
      return DelayValue.Equals(tmp.DelayValue) && DelayUnit.Equals(tmp.DelayUnit);
    }
  
    public override int GetHashCode() {
      return DelayValue.GetHashCode() ^ DelayUnit.GetHashCode();
    }
  }
  
  /// A complex (i.e. magnitude + phase) transfer function.
  public class OcaTransferFunction : OCP1.DataType {
  
    /// Frequencies
    public System.Single[] Frequency;
  
    /// Amplitude (not in dB)
    public System.Single[] Amplitude;
  
    /// Phase in radians.
    public System.Single[] Phase;
  
  
    public OcaTransferFunction() {
    }
  
    public OcaTransferFunction(System.Single[] Frequency, System.Single[] Amplitude, System.Single[] Phase) {
      this.Frequency = Frequency;
      this.Amplitude = Amplitude;
      this.Phase = Phase;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaTransferFunction v) {
      System.Single[] Frequency;
      System.Single[] Amplitude;
      System.Single[] Phase;
      pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(buffer, pos, out Frequency);
      pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(buffer, pos, out Amplitude);
      pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(buffer, pos, out Phase);
      v = new OcaTransferFunction(Frequency, Amplitude, Phase);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthArray<System.Single>(OCP1.EncodedLengthSingle)(Frequency);
      bytes += OCP1.EncodedLengthArray<System.Single>(OCP1.EncodedLengthSingle)(Amplitude);
      bytes += OCP1.EncodedLengthArray<System.Single>(OCP1.EncodedLengthSingle)(Phase);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, Frequency);
      pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, Amplitude);
      pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, Phase);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaTransferFunction tmp = (OcaTransferFunction)o;
  
      return Frequency.Equals(tmp.Frequency) && Amplitude.Equals(tmp.Amplitude) && Phase.Equals(tmp.Phase);
    }
  
    public override int GetHashCode() {
      return Frequency.GetHashCode() ^ Amplitude.GetHashCode() ^ Phase.GetHashCode();
    }
  }
  
  /// Enumeration of classicalr filter types that can be used by OCA
  /// objects.
  public enum OcaClassicalFilterShape : byte {
      Butterworth = 1,
      Bessel = 2,
      Chebyshev = 3,
      LinkwitzRiley = 4,
  };
  
  /// Enumeration of passband types that can be used by OCA objects.
  public enum OcaFilterPassband : byte {
      HiPass = 1,
      LowPass = 2,
      BandPass = 3,
      BandReject = 4,
      AllPass = 5,
  };
  
  /// Enumeration of curve shapes used by OcaFilterParametric.
  public enum OcaParametricEQShape : byte {
      None = 0,
      PEQ = 1,
      LowShelv = 2,
      HighShelv = 3,
      LowPass = 4,
      HighPass = 5,
      BandPass = 6,
      AllPass = 7,
      Notch = 8,
      ToneControlLowFixed = 9,
      ToneControlLowSliding = 10,
      ToneControlHighFixed = 11,
      ToneControlHighSliding = 12,
  };
  
  /// Enumeration of the types of dynamics functions available from class
  /// OcaDynamics.
  public enum OcaDynamicsFunction : byte {
      None = 0,
      Compress = 1,
      Limit = 2,
      Expand = 3,
      Gate = 4,
  };
  
  /// Multifield descriptor for a pilot tone detector element.
  public class OcaPilotToneDetectorSpec : OCP1.DataType {
  
    /// Tone level threshold in dB.
    public OcaDBr Threshold;
  
    /// Frequency of the measured tone (in Hz).
    public System.Single Frequency;
  
    /// Poll interval in milliseconds.
    public System.UInt32 PollInterval;
  
  
    public OcaPilotToneDetectorSpec() {
    }
  
    public OcaPilotToneDetectorSpec(OcaDBr Threshold, System.Single Frequency, System.UInt32 PollInterval) {
      this.Threshold = Threshold;
      this.Frequency = Frequency;
      this.PollInterval = PollInterval;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaPilotToneDetectorSpec v) {
      OcaDBr Threshold;
      System.Single Frequency;
      System.UInt32 PollInterval;
      pos = OcaDBr.OCP1Decode(buffer, pos, out Threshold);
      pos = OCP1.DecodeSingle(buffer, pos, out Frequency);
      pos = OCP1.DecodeUInt32(buffer, pos, out PollInterval);
      v = new OcaPilotToneDetectorSpec(Threshold, Frequency, PollInterval);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaDBr>()(Threshold);
      bytes += OCP1.EncodedLengthSingle(Frequency);
      bytes += OCP1.EncodedLengthUInt32(PollInterval);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaDBr>()(buffer, pos, Threshold);
      pos = OCP1.EncodeSingle(buffer, pos, Frequency);
      pos = OCP1.EncodeUInt32(buffer, pos, PollInterval);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaPilotToneDetectorSpec tmp = (OcaPilotToneDetectorSpec)o;
  
      return Threshold.Equals(tmp.Threshold) && Frequency.Equals(tmp.Frequency) && PollInterval.Equals(tmp.PollInterval);
    }
  
    public override int GetHashCode() {
      return Threshold.GetHashCode() ^ Frequency.GetHashCode() ^ PollInterval.GetHashCode();
    }
  }
  
  /// Enumeration of waveform types that can be used by OCA objects.
  public enum OcaWaveformType : byte {
      None = 0,
      DC = 1,
      Sine = 2,
      Square = 3,
      Impulse = 4,
      NoisePink = 5,
      NoiseWhite = 6,
      PolarityTest = 7,
  };
  
  /// Enumeration of waveform types that can be used by OCA objects.
  public enum OcaSweepType : byte {
      Linear = 1,
      Logarithmic = 2,
      None = 0,
  };
  
  /// Enumeration of units of measure that can be used in OCA classes. Only
  /// SI (base or derived) units are specified, so that internal
  /// calculations will not need to convert. If conversion is needed it
  /// should only be done in user interfaces. The datatype of a reading
  /// expressed in one of these units of measure is FLOAT.
  public enum OcaUnitOfMeasure : byte {
      Ampere = 4,
      DegreeCelsius = 2,
      Hertz = 1,
      None = 0,
      Ohm = 5,
      Volt = 3,
  };
  
  /// Enumeration of presentation units that can be used in OCA classes.
  /// Property values of OCA objects are always in SI units (unless
  /// explicitly documented otherwise), but the presentation unit can also
  /// be stored to indicate in which unit the value was presented in a user
  /// interface. This way another controller can also present it in that
  /// unit (i.e. doing a conversion on the controller before presenting it)
  /// to keep the user presentation uniform. Note that the presentation unit
  /// may be equal to the unit of the property (in which case of course no
  /// conversion is needed).
  public enum OcaPresentationUnit : byte {
      dBu = 0,
      dBV = 1,
      V = 2,
  };
  
  /// Enumeration of the types of level detector characteristics. Used in
  /// dynamics classes and for sensors.
  public enum OcaLevelDetectionLaw : byte {
      None = 0,
      RMS = 1,
      Peak = 2,
  };
  
  /// Enum that describes whether an OcaSensor's current reading value can
  /// be trusted, and if not, why not.
  public enum OcaSensorReadingState : byte {
      Unknown = 0,
      Valid = 1,
      Underrange = 2,
      Overrange = 3,
      Error = 4,
  };
  
  /// Enumeration of level meter laws.
  public enum OcaLevelMeterLaw : byte {
      VU = 1,
      StandardVU = 2,
      PPM1 = 3,
      PPM2 = 4,
      LKFS = 5,
      RMS = 6,
      Peak = 7,
      ProprietaryValueBase = 128,
  };
  
  /// Describes an object that is a member of a block.
  public class OcaBlockMember : OCP1.DataType {
  
    /// Object identification of a block member.
    public OcaObjectIdentification MemberObjectIdentification;
  
    /// Object number of a the block that contains the member.
    public System.UInt32 ContainerObjectNumber;
  
  
    public OcaBlockMember() {
    }
  
    public OcaBlockMember(OcaObjectIdentification MemberObjectIdentification, System.UInt32 ContainerObjectNumber) {
      this.MemberObjectIdentification = MemberObjectIdentification;
      this.ContainerObjectNumber = ContainerObjectNumber;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaBlockMember v) {
      OcaObjectIdentification MemberObjectIdentification;
      System.UInt32 ContainerObjectNumber;
      pos = OcaObjectIdentification.OCP1Decode(buffer, pos, out MemberObjectIdentification);
      pos = OCP1.DecodeUInt32(buffer, pos, out ContainerObjectNumber);
      v = new OcaBlockMember(MemberObjectIdentification, ContainerObjectNumber);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaObjectIdentification>()(MemberObjectIdentification);
      bytes += OCP1.EncodedLengthUInt32(ContainerObjectNumber);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaObjectIdentification>()(buffer, pos, MemberObjectIdentification);
      pos = OCP1.EncodeUInt32(buffer, pos, ContainerObjectNumber);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaBlockMember tmp = (OcaBlockMember)o;
  
      return MemberObjectIdentification.Equals(tmp.MemberObjectIdentification) && ContainerObjectNumber.Equals(tmp.ContainerObjectNumber);
    }
  
    public override int GetHashCode() {
      return MemberObjectIdentification.GetHashCode() ^ ContainerObjectNumber.GetHashCode();
    }
  }
  
  /// Unique identifier of type of reusable block.
  public class OcaGlobalBlockTypeIdentifier : OCP1.DataType {
  
    /// Unique identifier of organization that has authority over this
    /// reusable block type. A zero value indicates a nonexistent global block
    /// type.
    public byte[/* 3 */] Authority;
  
    /// ID of reusable block type within given Authority.
    public System.UInt32 ID;
  
  
    public OcaGlobalBlockTypeIdentifier() {
    }
  
    public OcaGlobalBlockTypeIdentifier(byte[/* 3 */] Authority, System.UInt32 ID) {
      this.Authority = Authority;
      this.ID = ID;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaGlobalBlockTypeIdentifier v) {
      byte[/* 3 */] Authority;
      System.UInt32 ID;
      pos = OCP1.DecoderBlobFixedLen(3)(buffer, pos, out Authority);
      pos = OCP1.DecodeUInt32(buffer, pos, out ID);
      v = new OcaGlobalBlockTypeIdentifier(Authority, ID);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthBlobFixedLen(3)(Authority);
      bytes += OCP1.EncodedLengthUInt32(ID);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncoderBlobFixedLen(3)(buffer, pos, Authority);
      pos = OCP1.EncodeUInt32(buffer, pos, ID);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaGlobalBlockTypeIdentifier tmp = (OcaGlobalBlockTypeIdentifier)o;
  
      return Authority.Equals(tmp.Authority) && ID.Equals(tmp.ID);
    }
  
    public override int GetHashCode() {
      return Authority.GetHashCode() ^ ID.GetHashCode();
    }
  }
  
  /// Representation of an OCA (input or output) port that is used in the
  /// signal path representation of an OCA device.
  public class OcaPort : OCP1.DataType {
  
    /// Object number of the object that owns the port.
    public System.UInt32 Owner;
  
    /// ID of the port.
    public OcaPortID ID;
  
    /// Port ID of the port.
    public System.String Name;
  
  
    public OcaPort() {
    }
  
    public OcaPort(System.UInt32 Owner, OcaPortID ID, System.String Name) {
      this.Owner = Owner;
      this.ID = ID;
      this.Name = Name;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaPort v) {
      System.UInt32 Owner;
      OcaPortID ID;
      System.String Name;
      pos = OCP1.DecodeUInt32(buffer, pos, out Owner);
      pos = OcaPortID.OCP1Decode(buffer, pos, out ID);
      pos = OCP1.DecodeString(buffer, pos, out Name);
      v = new OcaPort(Owner, ID, Name);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(Owner);
      bytes += OCP1.EncodedLengthClass<OcaPortID>()(ID);
      bytes += OCP1.EncodedLengthString(Name);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, Owner);
      pos = OCP1.EncodeClass<OcaPortID>()(buffer, pos, ID);
      pos = OCP1.EncodeString(buffer, pos, Name);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaPort tmp = (OcaPort)o;
  
      return Owner.Equals(tmp.Owner) && ID.Equals(tmp.ID) && Name.Equals(tmp.Name);
    }
  
    public override int GetHashCode() {
      return Owner.GetHashCode() ^ ID.GetHashCode() ^ Name.GetHashCode();
    }
  }
  
  /// Signal path between two object ports in the same device.
  public class OcaSignalPath : OCP1.DataType {
  
    /// Source port (i.e. output port) of the signal path.
    public OcaPort SourcePort;
  
    /// Sink port (i.e. input port) of the signal path.
    public OcaPort SinkPort;
  
  
    public OcaSignalPath() {
    }
  
    public OcaSignalPath(OcaPort SourcePort, OcaPort SinkPort) {
      this.SourcePort = SourcePort;
      this.SinkPort = SinkPort;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaSignalPath v) {
      OcaPort SourcePort;
      OcaPort SinkPort;
      pos = OcaPort.OCP1Decode(buffer, pos, out SourcePort);
      pos = OcaPort.OCP1Decode(buffer, pos, out SinkPort);
      v = new OcaSignalPath(SourcePort, SinkPort);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaPort>()(SourcePort);
      bytes += OCP1.EncodedLengthClass<OcaPort>()(SinkPort);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaPort>()(buffer, pos, SourcePort);
      pos = OCP1.EncodeClass<OcaPort>()(buffer, pos, SinkPort);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaSignalPath tmp = (OcaSignalPath)o;
  
      return SourcePort.Equals(tmp.SourcePort) && SinkPort.Equals(tmp.SinkPort);
    }
  
    public override int GetHashCode() {
      return SourcePort.GetHashCode() ^ SinkPort.GetHashCode();
    }
  }
  
  /// Prototype object identification. Composite of prototype object number
  /// and prototype object's class identification. Used in OcaBlockFactory.
  public class OcaProtoObjectIdentification : OCP1.DataType {
  
    /// Prototype object number of referenced prototype object.
    public System.UInt32 POno;
  
    /// Class identification of referenced object.
    public OcaClassIdentification ClassIdentification;
  
  
    public OcaProtoObjectIdentification() {
    }
  
    public OcaProtoObjectIdentification(System.UInt32 POno, OcaClassIdentification ClassIdentification) {
      this.POno = POno;
      this.ClassIdentification = ClassIdentification;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaProtoObjectIdentification v) {
      System.UInt32 POno;
      OcaClassIdentification ClassIdentification;
      pos = OCP1.DecodeUInt32(buffer, pos, out POno);
      pos = OcaClassIdentification.OCP1Decode(buffer, pos, out ClassIdentification);
      v = new OcaProtoObjectIdentification(POno, ClassIdentification);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(POno);
      bytes += OCP1.EncodedLengthClass<OcaClassIdentification>()(ClassIdentification);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, POno);
      pos = OCP1.EncodeClass<OcaClassIdentification>()(buffer, pos, ClassIdentification);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaProtoObjectIdentification tmp = (OcaProtoObjectIdentification)o;
  
      return POno.Equals(tmp.POno) && ClassIdentification.Equals(tmp.ClassIdentification);
    }
  
    public override int GetHashCode() {
      return POno.GetHashCode() ^ ClassIdentification.GetHashCode();
    }
  }
  
  /// Unique identifier of prototype input or output port within a block
  /// factory. Prototype port numbers are ordinals starting at 1, and there
  /// are separate numbering spaces for input and output ports.
  public class OcaProtoPortID : OCP1.DataType {
  
    /// Enum that indicates whether the prototype port is an for input or
    /// output.
    public OcaPortMode Mode;
  
    /// Number of the proto port within input or output group. 1-based.
    public System.UInt16 Index;
  
  
    public OcaProtoPortID() {
    }
  
    public OcaProtoPortID(OcaPortMode Mode, System.UInt16 Index) {
      this.Mode = Mode;
      this.Index = Index;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaProtoPortID v) {
      OcaPortMode Mode;
      System.UInt16 Index;
      pos = OCP1.DecoderEnum8<OcaPortMode>(buffer, pos, out Mode);
      pos = OCP1.DecodeUInt16(buffer, pos, out Index);
      v = new OcaProtoPortID(Mode, Index);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthEnum8<OcaPortMode>(Mode);
      bytes += OCP1.EncodedLengthUInt16(Index);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncoderEnum8<OcaPortMode>(buffer, pos, Mode);
      pos = OCP1.EncodeUInt16(buffer, pos, Index);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaProtoPortID tmp = (OcaProtoPortID)o;
  
      return Mode.Equals(tmp.Mode) && Index.Equals(tmp.Index);
    }
  
    public override int GetHashCode() {
      return Mode.GetHashCode() ^ Index.GetHashCode();
    }
  }
  
  /// Representation of an OCA (input or output) proto-port that is used in
  /// the proto-signal path representation of an OCA device.
  public class OcaProtoPort : OCP1.DataType {
  
    /// Proto-object number of the proto-member that owns the proto-port. The
    /// value of 0 (zero) is special, and refers to the block itself, rather
    /// than to any of its members.
    public System.UInt32 Owner;
  
    /// ID of the proto-port.
    public OcaProtoPortID ProtoID;
  
    /// Name of the proto-port.
    public System.String Name;
  
  
    public OcaProtoPort() {
    }
  
    public OcaProtoPort(System.UInt32 Owner, OcaProtoPortID ProtoID, System.String Name) {
      this.Owner = Owner;
      this.ProtoID = ProtoID;
      this.Name = Name;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaProtoPort v) {
      System.UInt32 Owner;
      OcaProtoPortID ProtoID;
      System.String Name;
      pos = OCP1.DecodeUInt32(buffer, pos, out Owner);
      pos = OcaProtoPortID.OCP1Decode(buffer, pos, out ProtoID);
      pos = OCP1.DecodeString(buffer, pos, out Name);
      v = new OcaProtoPort(Owner, ProtoID, Name);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(Owner);
      bytes += OCP1.EncodedLengthClass<OcaProtoPortID>()(ProtoID);
      bytes += OCP1.EncodedLengthString(Name);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, Owner);
      pos = OCP1.EncodeClass<OcaProtoPortID>()(buffer, pos, ProtoID);
      pos = OCP1.EncodeString(buffer, pos, Name);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaProtoPort tmp = (OcaProtoPort)o;
  
      return Owner.Equals(tmp.Owner) && ProtoID.Equals(tmp.ProtoID) && Name.Equals(tmp.Name);
    }
  
    public override int GetHashCode() {
      return Owner.GetHashCode() ^ ProtoID.GetHashCode() ^ Name.GetHashCode();
    }
  }
  
  /// Proto-signal path between two proto-member ports in a factory.
  public class OcaProtoSignalPath : OCP1.DataType {
  
    /// Source proto-port (i.e. output port) of the proto-signal path.
    public OcaProtoPort SourceProtoPort;
  
    /// Sink proto-port (i.e. input port) of the proto-signal path.
    public OcaProtoPort SinkProtoPort;
  
  
    public OcaProtoSignalPath() {
    }
  
    public OcaProtoSignalPath(OcaProtoPort SourceProtoPort, OcaProtoPort SinkProtoPort) {
      this.SourceProtoPort = SourceProtoPort;
      this.SinkProtoPort = SinkProtoPort;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaProtoSignalPath v) {
      OcaProtoPort SourceProtoPort;
      OcaProtoPort SinkProtoPort;
      pos = OcaProtoPort.OCP1Decode(buffer, pos, out SourceProtoPort);
      pos = OcaProtoPort.OCP1Decode(buffer, pos, out SinkProtoPort);
      v = new OcaProtoSignalPath(SourceProtoPort, SinkProtoPort);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaProtoPort>()(SourceProtoPort);
      bytes += OCP1.EncodedLengthClass<OcaProtoPort>()(SinkProtoPort);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaProtoPort>()(buffer, pos, SourceProtoPort);
      pos = OCP1.EncodeClass<OcaProtoPort>()(buffer, pos, SinkProtoPort);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaProtoSignalPath tmp = (OcaProtoSignalPath)o;
  
      return SourceProtoPort.Equals(tmp.SourceProtoPort) && SinkProtoPort.Equals(tmp.SinkProtoPort);
    }
  
    public override int GetHashCode() {
      return SourceProtoPort.GetHashCode() ^ SinkProtoPort.GetHashCode();
    }
  }
  
  /// Result of object search via the Find...() methods of OcaBlock. Dynamic
  /// format, form used depends on type of search and options. The FieldMap
  /// parameter of the Find...() methods specifies which optional fields
  /// should be returned as nonnull.
  public class OcaObjectSearchResult : OCP1.DataType {
  
    /// ONo of object found
    public System.UInt32 ONo;
  
    /// Class identification (class ID + class version) of object found
    public OcaClassIdentification ClassIdentification;
  
    /// Chain of ONos leading from root to this object's container
    public System.UInt32[] ContainerPath;
  
    /// Object role in device
    public System.String Role;
  
    /// Object user-specified label
    public System.String Label;
  
  
    public OcaObjectSearchResult() {
    }
  
    public OcaObjectSearchResult(System.UInt32 ONo, OcaClassIdentification ClassIdentification, System.UInt32[] ContainerPath, System.String Role, System.String Label) {
      this.ONo = ONo;
      this.ClassIdentification = ClassIdentification;
      this.ContainerPath = ContainerPath;
      this.Role = Role;
      this.Label = Label;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaObjectSearchResult v) {
      System.UInt32 ONo;
      OcaClassIdentification ClassIdentification;
      System.UInt32[] ContainerPath;
      System.String Role;
      System.String Label;
      pos = OCP1.DecodeUInt32(buffer, pos, out ONo);
      pos = OcaClassIdentification.OCP1Decode(buffer, pos, out ClassIdentification);
      pos = OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(buffer, pos, out ContainerPath);
      pos = OCP1.DecodeString(buffer, pos, out Role);
      pos = OCP1.DecodeString(buffer, pos, out Label);
      v = new OcaObjectSearchResult(ONo, ClassIdentification, ContainerPath, Role, Label);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(ONo);
      bytes += OCP1.EncodedLengthClass<OcaClassIdentification>()(ClassIdentification);
      bytes += OCP1.EncodedLengthArray<System.UInt32>(OCP1.EncodedLengthUInt32)(ContainerPath);
      bytes += OCP1.EncodedLengthString(Role);
      bytes += OCP1.EncodedLengthString(Label);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, ONo);
      pos = OCP1.EncodeClass<OcaClassIdentification>()(buffer, pos, ClassIdentification);
      pos = OCP1.EncoderArray<System.UInt32>(OCP1.EncodeUInt32)(buffer, pos, ContainerPath);
      pos = OCP1.EncodeString(buffer, pos, Role);
      pos = OCP1.EncodeString(buffer, pos, Label);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaObjectSearchResult tmp = (OcaObjectSearchResult)o;
  
      return ONo.Equals(tmp.ONo) && ClassIdentification.Equals(tmp.ClassIdentification) && ContainerPath.Equals(tmp.ContainerPath) && Role.Equals(tmp.Role) && Label.Equals(tmp.Label);
    }
  
    public override int GetHashCode() {
      return ONo.GetHashCode() ^ ClassIdentification.GetHashCode() ^ ContainerPath.GetHashCode() ^ Role.GetHashCode() ^ Label.GetHashCode();
    }
  }
  
  /// Bitset that describes the contents of an OcaSearchResult
  public enum OcaObjectSearchResultFlags : ushort {
      ONo = 0x0001,
      ClassIdentification = 0x0002,
      ContainerPath = 0x0004,
      Role = 0x0008,
      Label = 0x0010,
  };
  
  /// Describes a group in a grouper.
  public class OcaGrouperGroup : OCP1.DataType {
  
    /// Index of group in Grouper
    public System.UInt16 Index;
  
    /// Name of the group.
    public System.String Name;
  
    /// Object number of the group's proxy. The proxy's class is the same as
    /// the Grouper's citizen class.
    public System.UInt32 ProxyONo;
  
  
    public OcaGrouperGroup() {
    }
  
    public OcaGrouperGroup(System.UInt16 Index, System.String Name, System.UInt32 ProxyONo) {
      this.Index = Index;
      this.Name = Name;
      this.ProxyONo = ProxyONo;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaGrouperGroup v) {
      System.UInt16 Index;
      System.String Name;
      System.UInt32 ProxyONo;
      pos = OCP1.DecodeUInt16(buffer, pos, out Index);
      pos = OCP1.DecodeString(buffer, pos, out Name);
      pos = OCP1.DecodeUInt32(buffer, pos, out ProxyONo);
      v = new OcaGrouperGroup(Index, Name, ProxyONo);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(Index);
      bytes += OCP1.EncodedLengthString(Name);
      bytes += OCP1.EncodedLengthUInt32(ProxyONo);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, Index);
      pos = OCP1.EncodeString(buffer, pos, Name);
      pos = OCP1.EncodeUInt32(buffer, pos, ProxyONo);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaGrouperGroup tmp = (OcaGrouperGroup)o;
  
      return Index.Equals(tmp.Index) && Name.Equals(tmp.Name) && ProxyONo.Equals(tmp.ProxyONo);
    }
  
    public override int GetHashCode() {
      return Index.GetHashCode() ^ Name.GetHashCode() ^ ProxyONo.GetHashCode();
    }
  }
  
  /// Describes a citizen of a grouper. Refers to a specific worker object
  /// somewhere in the media network.
  public class OcaGrouperCitizen : OCP1.DataType {
  
    /// Index of citizen in Grouper
    public System.UInt16 Index;
  
    /// Object path (= hostname + object number) of the worker object that is
    /// the citizen of the grouper.
    public OcaOPath ObjectPath;
  
    /// True iff connection from grouper to citizen is healthy.
    public System.Boolean Online;
  
  
    public OcaGrouperCitizen() {
    }
  
    public OcaGrouperCitizen(System.UInt16 Index, OcaOPath ObjectPath, System.Boolean Online) {
      this.Index = Index;
      this.ObjectPath = ObjectPath;
      this.Online = Online;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaGrouperCitizen v) {
      System.UInt16 Index;
      OcaOPath ObjectPath;
      System.Boolean Online;
      pos = OCP1.DecodeUInt16(buffer, pos, out Index);
      pos = OcaOPath.OCP1Decode(buffer, pos, out ObjectPath);
      pos = OCP1.DecodeBoolean(buffer, pos, out Online);
      v = new OcaGrouperCitizen(Index, ObjectPath, Online);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(Index);
      bytes += OCP1.EncodedLengthClass<OcaOPath>()(ObjectPath);
      bytes += OCP1.EncodedLengthBoolean(Online);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, Index);
      pos = OCP1.EncodeClass<OcaOPath>()(buffer, pos, ObjectPath);
      pos = OCP1.EncodeBoolean(buffer, pos, Online);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaGrouperCitizen tmp = (OcaGrouperCitizen)o;
  
      return Index.Equals(tmp.Index) && ObjectPath.Equals(tmp.ObjectPath) && Online.Equals(tmp.Online);
    }
  
    public override int GetHashCode() {
      return Index.GetHashCode() ^ ObjectPath.GetHashCode() ^ Online.GetHashCode();
    }
  }
  
  /// Describes the enrollment of a citizen into a group.
  public class OcaGrouperEnrollment : OCP1.DataType {
  
    /// Grouper's index of group in which the citizen identified by
    /// CitizenIndex is enrolled.
    public System.UInt16 GroupIndex;
  
    /// Grouper's index of a citizen enrolled in the group identified by
    /// GroupIndex.
    public System.UInt16 CitizenIndex;
  
  
    public OcaGrouperEnrollment() {
    }
  
    public OcaGrouperEnrollment(System.UInt16 GroupIndex, System.UInt16 CitizenIndex) {
      this.GroupIndex = GroupIndex;
      this.CitizenIndex = CitizenIndex;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaGrouperEnrollment v) {
      System.UInt16 GroupIndex;
      System.UInt16 CitizenIndex;
      pos = OCP1.DecodeUInt16(buffer, pos, out GroupIndex);
      pos = OCP1.DecodeUInt16(buffer, pos, out CitizenIndex);
      v = new OcaGrouperEnrollment(GroupIndex, CitizenIndex);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(GroupIndex);
      bytes += OCP1.EncodedLengthUInt16(CitizenIndex);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, GroupIndex);
      pos = OCP1.EncodeUInt16(buffer, pos, CitizenIndex);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaGrouperEnrollment tmp = (OcaGrouperEnrollment)o;
  
      return GroupIndex.Equals(tmp.GroupIndex) && CitizenIndex.Equals(tmp.CitizenIndex);
    }
  
    public override int GetHashCode() {
      return GroupIndex.GetHashCode() ^ CitizenIndex.GetHashCode();
    }
  }
  
  /// BItset that specifies which fields in OcaPositionAndOrientation are
  /// used. A "1" value signifies that the corresponding
  /// OcaPositionAndOrientation field is used.
  public enum OcaPositionAndRotationFlags : ushort {
      c1 = 1,
      c2 = 2,
      c3 = 4,
      c4 = 8,
      c5 = 16,
      c6 = 32,
  };
  
  /// Select mode of OcaGrouper: master-slave or peer-to-peer
  public enum OcaGrouperMode : byte {
      MasterSlave = 1,
      PeerToPeer = 2,
  };
  
  /// Interpolation law for ramper to use.
  public enum OcaObserverState : byte {
      NotTriggered = 0,
      Triggered = 1,
  };
  
  /// Enumeration of relational operators that can be used in OCA classes.
  public enum OcaRelationalOperator : byte {
      None = 0,
      Equality = 1,
      Inequality = 2,
      GreaterThan = 3,
      GreaterThanOrEqual = 4,
      LessThan = 5,
      LessThanOrEqual = 6,
  };
  
  /// Type of power supply.
  public enum OcaPowerSupplyType : byte {
      None = 0,
      Mains = 1,
      Battery = 2,
      Phantom = 3,
      Solar = 4,
  };
  
  /// Physical location of a device power supply.
  public enum OcaPowerSupplyLocation : byte {
      Unspecified = 1,
      Internal = 2,
      External = 3,
  };
  
  /// Status of a device power supply.
  public enum OcaPowerSupplyState : byte {
      Off = 0,
      Unavailable = 1,
      Available = 2,
      Active = 3,
  };
  
  /// States of OcaTask object. State values change as a result of the
  /// object's having received a comment or encountering processing events
  /// (e.g. completion).
  public enum OcaTaskState : byte {
      None = 0,
      NotPrepared = 1,
      Disabled = 2,
      Enabled = 3,
      Running = 4,
      Completed = 5,
      Failed = 6,
      Stopped = 7,
      Aborted = 8,
  };
  
  /// Status of an OcaTask: task state plus a nonspecific blob named
  /// Parameter which the application can use, or not.  The initial value of
  /// Parameter is null.  The controller sets the value of Parameter via the
  /// Control() method.  If the task's state changes due to an internal
  /// event (examples: task duration value reached; or failure due to an
  /// error), Parameter is not changed. 
  public class OcaTaskStatus : OCP1.DataType {
  
    /// State of the task - running, stopped, etc.
    public OcaTaskState State;
  
    /// Application-specific state parameter.
    public System.Byte[] Parameter;
  
  
    public OcaTaskStatus() {
    }
  
    public OcaTaskStatus(OcaTaskState State, System.Byte[] Parameter) {
      this.State = State;
      this.Parameter = Parameter;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaTaskStatus v) {
      OcaTaskState State;
      System.Byte[] Parameter;
      pos = OCP1.DecoderEnum8<OcaTaskState>(buffer, pos, out State);
      pos = OCP1.DecodeBlob(buffer, pos, out Parameter);
      v = new OcaTaskStatus(State, Parameter);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthEnum8<OcaTaskState>(State);
      bytes += OCP1.EncodedLengthBlob(Parameter);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncoderEnum8<OcaTaskState>(buffer, pos, State);
      pos = OCP1.EncodeBlob(buffer, pos, Parameter);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaTaskStatus tmp = (OcaTaskStatus)o;
  
      return State.Equals(tmp.State) && Parameter.Equals(tmp.Parameter);
    }
  
    public override int GetHashCode() {
      return State.GetHashCode() ^ Parameter.GetHashCode();
    }
  }
  
  /// Commands controllers can send to OcaTasks to change their states
  public enum OcaTaskCommand : byte {
      None = 0,
      Prepare = 1,
      Enable = 2,
      Start = 3,
      Stop = 4,
      Abort = 5,
      Disable = 6,
      Clear = 7,
  };
  
  /// States of OcaTaskManager object. These states represent the overall
  /// state of task processing in the device.  Device task processing state
  /// is Enabled by default. In Enabled state, tasks may be running.  
  /// Device task processing state may be Disabled by the OcaTaskManager
  /// Disable command.  The Disable command will succeed only if no tasks
  /// are running.   Tasks may be stopped by:  passing the OcaTaskManager a
  /// Stop or Abort command, which will stop all tasks in the device; or
  /// passing a Stop or Abort command to each OcaTaskGroup agent, which will
  /// stop all the tasks in the given task groups; or  passing a Stop or
  /// Abort command to each task individually. 
  public enum OcaTaskManagerState : byte {
      None = 0,
      Enabled = 1,
      Disabled = 2,
  };
  
  /// Interpolation law for ramper to use.
  public enum OcaRamperInterpolationLaw : byte {
      Linear = 1,
      ReverseLinear = 2,
      Sine = 3,
      Exponential = 4,
  };
  
  /// Enum that describes type of data in a library volume.
  public enum OcaLibVolType : byte {
      None = 0,
      ParamSet = 1,
      Patch = 2,
  };
  
  /// Unique identifier of a library volume within the device.
  public class OcaLibVolIdentifier : OCP1.DataType {
  
    /// Library that holds the LibVol in question.
    public System.UInt32 Library;
  
    /// ID of LibVol within the given library.
    public System.UInt32 ID;
  
  
    public OcaLibVolIdentifier() {
    }
  
    public OcaLibVolIdentifier(System.UInt32 Library, System.UInt32 ID) {
      this.Library = Library;
      this.ID = ID;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaLibVolIdentifier v) {
      System.UInt32 Library;
      System.UInt32 ID;
      pos = OCP1.DecodeUInt32(buffer, pos, out Library);
      pos = OCP1.DecodeUInt32(buffer, pos, out ID);
      v = new OcaLibVolIdentifier(Library, ID);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(Library);
      bytes += OCP1.EncodedLengthUInt32(ID);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, Library);
      pos = OCP1.EncodeUInt32(buffer, pos, ID);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaLibVolIdentifier tmp = (OcaLibVolIdentifier)o;
  
      return Library.Equals(tmp.Library) && ID.Equals(tmp.ID);
    }
  
    public override int GetHashCode() {
      return Library.GetHashCode() ^ ID.GetHashCode();
    }
  }
  
  /// Library volume access modes
  public enum OcaLibAccess : byte {
      None = 0,
      ReadOnly = 1,
      ReadExpand = 2,
      Full = 3,
  };
  
  /// Descriptor of a library volume. See 03 OcaLibrary for explanation.
  public class OcaLibVolMetadata : OCP1.DataType {
  
    /// Name of library volume
    public System.String Name;
  
    public OcaLibVolType Type;
  
    /// Access mode of library volume - readonly or readwrite.
    public OcaLibAccess Access;
  
    /// Version number of library volume.
    public System.UInt32 Version;
  
    /// Name of creator of library volume.
    public System.String Creator;
  
    /// Latet update timestamp.
    public System.UInt64 UpDate;
  
  
    public OcaLibVolMetadata() {
    }
  
    public OcaLibVolMetadata(System.String Name, OcaLibVolType Type, OcaLibAccess Access, System.UInt32 Version, System.String Creator, System.UInt64 UpDate) {
      this.Name = Name;
      this.Type = Type;
      this.Access = Access;
      this.Version = Version;
      this.Creator = Creator;
      this.UpDate = UpDate;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaLibVolMetadata v) {
      System.String Name;
      OcaLibVolType Type;
      OcaLibAccess Access;
      System.UInt32 Version;
      System.String Creator;
      System.UInt64 UpDate;
      pos = OCP1.DecodeString(buffer, pos, out Name);
      pos = OCP1.DecoderEnum8<OcaLibVolType>(buffer, pos, out Type);
      pos = OCP1.DecoderEnum8<OcaLibAccess>(buffer, pos, out Access);
      pos = OCP1.DecodeUInt32(buffer, pos, out Version);
      pos = OCP1.DecodeString(buffer, pos, out Creator);
      pos = OCP1.DecodeUInt64(buffer, pos, out UpDate);
      v = new OcaLibVolMetadata(Name, Type, Access, Version, Creator, UpDate);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthString(Name);
      bytes += OCP1.EncodedLengthEnum8<OcaLibVolType>(Type);
      bytes += OCP1.EncodedLengthEnum8<OcaLibAccess>(Access);
      bytes += OCP1.EncodedLengthUInt32(Version);
      bytes += OCP1.EncodedLengthString(Creator);
      bytes += OCP1.EncodedLengthUInt64(UpDate);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeString(buffer, pos, Name);
      pos = OCP1.EncoderEnum8<OcaLibVolType>(buffer, pos, Type);
      pos = OCP1.EncoderEnum8<OcaLibAccess>(buffer, pos, Access);
      pos = OCP1.EncodeUInt32(buffer, pos, Version);
      pos = OCP1.EncodeString(buffer, pos, Creator);
      pos = OCP1.EncodeUInt64(buffer, pos, UpDate);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaLibVolMetadata tmp = (OcaLibVolMetadata)o;
  
      return Name.Equals(tmp.Name) && Type.Equals(tmp.Type) && Access.Equals(tmp.Access) && Version.Equals(tmp.Version) && Creator.Equals(tmp.Creator) && UpDate.Equals(tmp.UpDate);
    }
  
    public override int GetHashCode() {
      return Name.GetHashCode() ^ Type.GetHashCode() ^ Access.GetHashCode() ^ Version.GetHashCode() ^ Creator.GetHashCode() ^ UpDate.GetHashCode();
    }
  }
  
  /// Library volume. template. Template parameter is datatype of the
  /// volume. See 03 OcaLibrary for explanation.
  public class OcaLibVol : OCP1.DataType {
  
    /// Descriptor of library volume
    public OcaLibVolMetadata Metadata;
  
    /// Contents of library volume
    public System.Byte[] Data;
  
  
    public OcaLibVol() {
    }
  
    public OcaLibVol(OcaLibVolMetadata Metadata, System.Byte[] Data) {
      this.Metadata = Metadata;
      this.Data = Data;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaLibVol v) {
      OcaLibVolMetadata Metadata;
      System.Byte[] Data;
      pos = OcaLibVolMetadata.OCP1Decode(buffer, pos, out Metadata);
      pos = OCP1.DecodeBlob(buffer, pos, out Data);
      v = new OcaLibVol(Metadata, Data);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthClass<OcaLibVolMetadata>()(Metadata);
      bytes += OCP1.EncodedLengthBlob(Data);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeClass<OcaLibVolMetadata>()(buffer, pos, Metadata);
      pos = OCP1.EncodeBlob(buffer, pos, Data);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaLibVol tmp = (OcaLibVol)o;
  
      return Metadata.Equals(tmp.Metadata) && Data.Equals(tmp.Data);
    }
  
    public override int GetHashCode() {
      return Metadata.GetHashCode() ^ Data.GetHashCode();
    }
  }
  
  /// Library volume data for a Parset (short for Parameter Set) volume. A
  /// Parset is a collection of operating parameter settings that can be
  /// applied to a block. Each Parset is associated with a specific block
  /// type, but not with a specific instance of that type. A Parset may be
  /// applied to any block instance of the associated type. A block's type
  /// is a the object number of its factory or, for factory-defined blocks,
  /// a unique identifier set at time of manufacture.
  public class OcaLibVolData_ParamSet : OCP1.DataType {
  
    /// Block type to which this paramset applies. A block's type is a the
    /// object number of its factory or, for factory-defined blocks, a unique
    /// identifier set at time of manufacture
    public System.UInt32 TargetBlockType;
  
    /// ParamSet payload
    public System.Byte[] ParData;
  
  
    public OcaLibVolData_ParamSet() {
    }
  
    public OcaLibVolData_ParamSet(System.UInt32 TargetBlockType, System.Byte[] ParData) {
      this.TargetBlockType = TargetBlockType;
      this.ParData = ParData;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaLibVolData_ParamSet v) {
      System.UInt32 TargetBlockType;
      System.Byte[] ParData;
      pos = OCP1.DecodeUInt32(buffer, pos, out TargetBlockType);
      pos = OCP1.DecodeBlob(buffer, pos, out ParData);
      v = new OcaLibVolData_ParamSet(TargetBlockType, ParData);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(TargetBlockType);
      bytes += OCP1.EncodedLengthBlob(ParData);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, TargetBlockType);
      pos = OCP1.EncodeBlob(buffer, pos, ParData);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaLibVolData_ParamSet tmp = (OcaLibVolData_ParamSet)o;
  
      return TargetBlockType.Equals(tmp.TargetBlockType) && ParData.Equals(tmp.ParData);
    }
  
    public override int GetHashCode() {
      return TargetBlockType.GetHashCode() ^ ParData.GetHashCode();
    }
  }
  
  /// A ParamSet assigment is the description of a binding of a ParamSet to
  /// a block instance.
  public class OcaLibParamSetAssignment : OCP1.DataType {
  
    /// Identifier of the library volume that holds the paramset.
    public System.UInt16 ParamSetIdentifier;
  
    /// Object number of the block to which the paramset assignment applies.
    public System.UInt32 TargetBlockONo;
  
  
    public OcaLibParamSetAssignment() {
    }
  
    public OcaLibParamSetAssignment(System.UInt16 ParamSetIdentifier, System.UInt32 TargetBlockONo) {
      this.ParamSetIdentifier = ParamSetIdentifier;
      this.TargetBlockONo = TargetBlockONo;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaLibParamSetAssignment v) {
      System.UInt16 ParamSetIdentifier;
      System.UInt32 TargetBlockONo;
      pos = OCP1.DecodeUInt16(buffer, pos, out ParamSetIdentifier);
      pos = OCP1.DecodeUInt32(buffer, pos, out TargetBlockONo);
      v = new OcaLibParamSetAssignment(ParamSetIdentifier, TargetBlockONo);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(ParamSetIdentifier);
      bytes += OCP1.EncodedLengthUInt32(TargetBlockONo);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, ParamSetIdentifier);
      pos = OCP1.EncodeUInt32(buffer, pos, TargetBlockONo);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaLibParamSetAssignment tmp = (OcaLibParamSetAssignment)o;
  
      return ParamSetIdentifier.Equals(tmp.ParamSetIdentifier) && TargetBlockONo.Equals(tmp.TargetBlockONo);
    }
  
    public override int GetHashCode() {
      return ParamSetIdentifier.GetHashCode() ^ TargetBlockONo.GetHashCode();
    }
  }
  
  /// Types of layer 2 networks.
  public enum OcaNetworkLinkType : byte {
      None = 0,
      EthernetWired = 1,
      EthernetWireless = 2,
      USB = 3,
      SerialP2P = 4,
  };
  
  /// Descriptor of a system interface used by a network. Format is data
  /// network type dependent.
  public class OcaNetworkSystemInterfaceDescriptor : OCP1.DataType {
  
    /// Parameters for the operating system interface the network uses to do
    /// I/O.
    public System.Byte[] SystemInterfaceParameters;
  
    /// The data network address that corresponds to this system interface.
    public System.Byte[] MyNetworkAddress;
  
  
    public OcaNetworkSystemInterfaceDescriptor() {
    }
  
    public OcaNetworkSystemInterfaceDescriptor(System.Byte[] SystemInterfaceParameters, System.Byte[] MyNetworkAddress) {
      this.SystemInterfaceParameters = SystemInterfaceParameters;
      this.MyNetworkAddress = MyNetworkAddress;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaNetworkSystemInterfaceDescriptor v) {
      System.Byte[] SystemInterfaceParameters;
      System.Byte[] MyNetworkAddress;
      pos = OCP1.DecodeBlob(buffer, pos, out SystemInterfaceParameters);
      pos = OCP1.DecodeBlob(buffer, pos, out MyNetworkAddress);
      v = new OcaNetworkSystemInterfaceDescriptor(SystemInterfaceParameters, MyNetworkAddress);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthBlob(SystemInterfaceParameters);
      bytes += OCP1.EncodedLengthBlob(MyNetworkAddress);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeBlob(buffer, pos, SystemInterfaceParameters);
      pos = OCP1.EncodeBlob(buffer, pos, MyNetworkAddress);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaNetworkSystemInterfaceDescriptor tmp = (OcaNetworkSystemInterfaceDescriptor)o;
  
      return SystemInterfaceParameters.Equals(tmp.SystemInterfaceParameters) && MyNetworkAddress.Equals(tmp.MyNetworkAddress);
    }
  
    public override int GetHashCode() {
      return SystemInterfaceParameters.GetHashCode() ^ MyNetworkAddress.GetHashCode();
    }
  }
  
  /// Network states.
  public enum OcaApplicationNetworkState : byte {
      Unknown = 0,
      NotReady = 1,
      Readying = 2,
      Ready = 3,
      Running = 4,
      Paused = 5,
      Stopping = 6,
      Stopped = 7,
      Fault = 8,
  };
  
  /// Command values for OcaMediaNetwork.Control().
  public enum OcaApplicationNetworkCommand : byte {
      None = 0,
      Prepare = 1,
      Start = 2,
      Pause = 3,
      Stop = 4,
      Reset = 5,
  };
  
  /// Media transport protocols available.
  public enum OcaNetworkMediaProtocol : byte {
      None = 0,
      AV3 = 1,
      AVBTP = 2,
      Dante = 3,
      Cobranet = 4,
      AES67 = 5,
      SMPTEAudio = 6,
      LiveWire = 7,
      ExtensionPoint = 65,
  };
  
  /// Network control protocols available.
  public enum OcaNetworkControlProtocol : byte {
      None = 0,
      OCP01 = 1,
      OCP02 = 2,
      OCP03 = 3,
  };
  
  /// Command values for OcaMediaNetwork.ControlConnector(...)
  public enum OcaMediaConnectorCommand : byte {
      None = 0,
      Start = 1,
      Pause = 2,
  };
  
  /// Lock states of media clocks.
  public enum OcaMediaClockAvailability : byte {
      Unavailable = 0,
      Available = 1,
  };
  
  /// Media clock nominal rate and associated parameters.
  public class OcaMediaClockRate : OCP1.DataType {
  
    /// Nominal clock rate, in hertz.
    public System.Single NominalRate;
  
    /// Pull range in hertz. Not all clock types will specify this. Use IEEE
    /// NaN for unspecified value (OcaFrequency is IEEE floating-point).
    public System.Single PullRange;
  
    /// Accuracy in ppm. Not all clock types will specify this. Use IEEE NaN
    /// for unspecified value.
    public System.Single Accuracy;
  
    /// Maximum jitter in ppm. Not all clock types will specify this. Use IEEE
    /// NaN for unspecified value.
    public System.Single JitterMax;
  
  
    public OcaMediaClockRate() {
    }
  
    public OcaMediaClockRate(System.Single NominalRate, System.Single PullRange, System.Single Accuracy, System.Single JitterMax) {
      this.NominalRate = NominalRate;
      this.PullRange = PullRange;
      this.Accuracy = Accuracy;
      this.JitterMax = JitterMax;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaMediaClockRate v) {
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
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthSingle(NominalRate);
      bytes += OCP1.EncodedLengthSingle(PullRange);
      bytes += OCP1.EncodedLengthSingle(Accuracy);
      bytes += OCP1.EncodedLengthSingle(JitterMax);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeSingle(buffer, pos, NominalRate);
      pos = OCP1.EncodeSingle(buffer, pos, PullRange);
      pos = OCP1.EncodeSingle(buffer, pos, Accuracy);
      pos = OCP1.EncodeSingle(buffer, pos, JitterMax);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaMediaClockRate tmp = (OcaMediaClockRate)o;
  
      return NominalRate.Equals(tmp.NominalRate) && PullRange.Equals(tmp.PullRange) && Accuracy.Equals(tmp.Accuracy) && JitterMax.Equals(tmp.JitterMax);
    }
  
    public override int GetHashCode() {
      return NominalRate.GetHashCode() ^ PullRange.GetHashCode() ^ Accuracy.GetHashCode() ^ JitterMax.GetHashCode();
    }
  }
  
  /// Types of time references.
  public enum OcaTimeReferenceType : byte {
      Undefined = 0,
      Local = 1,
      Private = 2,
      GPS = 3,
      Galileo = 4,
      GLONASS = 5,
  };
  
  /// Types of time sources. See RFC7273 particularly sections 4.4-4.8 .
  public enum OcaTimeProtocol : byte {
      Undefined = 0,
      None = 1,
      Private = 2,
      NTP = 3,
      SNTP = 4,
      IEEE1588_2002 = 5,
      IEEE1588_2008 = 6,
      IEEE_AVB = 7,
      AES11 = 8,
      Genlock = 9,
  };
  
  /// States of time sources
  public enum OcaTimeSourceAvailability : byte {
      Unavailable = 0,
      Available = 1,
  };
  
  /// Time mode of OcaTask agent.
  public enum OcaTimeMode : byte {
      Absolute = 1,
      Relative = 2,
  };
  
  /// Time units of OcaTask agent.
  public enum OcaTimeUnits : byte {
      Seconds = 1,
      Samples = 2,
  };
  
  /// Synchronization statuses.
  public enum OcaTimeSourceSyncStatus : byte {
      Undefined = 0,
      Unsynchronized = 1,
      Synchronizing = 2,
      Synchronized = 3,
  };
  
  /// ID of a system interface used by a network. Format is data network
  /// type dependent.
  public class OcaNetworkSystemInterfaceID : OCP1.DataType {
  
    /// Operating system handle for the interface the network uses to do I/O.
    public System.Byte[] SystemInterfaceHandle;
  
    /// The data network address that corresponds to this system interface.
    public System.Byte[] MyNetworkAddress;
  
  
    public OcaNetworkSystemInterfaceID() {
    }
  
    public OcaNetworkSystemInterfaceID(System.Byte[] SystemInterfaceHandle, System.Byte[] MyNetworkAddress) {
      this.SystemInterfaceHandle = SystemInterfaceHandle;
      this.MyNetworkAddress = MyNetworkAddress;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaNetworkSystemInterfaceID v) {
      System.Byte[] SystemInterfaceHandle;
      System.Byte[] MyNetworkAddress;
      pos = OCP1.DecodeBlob(buffer, pos, out SystemInterfaceHandle);
      pos = OCP1.DecodeBlob(buffer, pos, out MyNetworkAddress);
      v = new OcaNetworkSystemInterfaceID(SystemInterfaceHandle, MyNetworkAddress);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthBlob(SystemInterfaceHandle);
      bytes += OCP1.EncodedLengthBlob(MyNetworkAddress);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeBlob(buffer, pos, SystemInterfaceHandle);
      pos = OCP1.EncodeBlob(buffer, pos, MyNetworkAddress);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaNetworkSystemInterfaceID tmp = (OcaNetworkSystemInterfaceID)o;
  
      return SystemInterfaceHandle.Equals(tmp.SystemInterfaceHandle) && MyNetworkAddress.Equals(tmp.MyNetworkAddress);
    }
  
    public override int GetHashCode() {
      return SystemInterfaceHandle.GetHashCode() ^ MyNetworkAddress.GetHashCode();
    }
  }
  
  /// Historical statistics of the network.
  public class OcaNetworkStatistics : OCP1.DataType {
  
    /// The number of receiver packet errors.
    public System.UInt32 rxPacketErrors;
  
    /// The number of transmitter packet errors.
    public System.UInt32 txPacketErrors;
  
  
    public OcaNetworkStatistics() {
    }
  
    public OcaNetworkStatistics(System.UInt32 rxPacketErrors, System.UInt32 txPacketErrors) {
      this.rxPacketErrors = rxPacketErrors;
      this.txPacketErrors = txPacketErrors;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaNetworkStatistics v) {
      System.UInt32 rxPacketErrors;
      System.UInt32 txPacketErrors;
      pos = OCP1.DecodeUInt32(buffer, pos, out rxPacketErrors);
      pos = OCP1.DecodeUInt32(buffer, pos, out txPacketErrors);
      v = new OcaNetworkStatistics(rxPacketErrors, txPacketErrors);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt32(rxPacketErrors);
      bytes += OCP1.EncodedLengthUInt32(txPacketErrors);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, rxPacketErrors);
      pos = OCP1.EncodeUInt32(buffer, pos, txPacketErrors);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaNetworkStatistics tmp = (OcaNetworkStatistics)o;
  
      return rxPacketErrors.Equals(tmp.rxPacketErrors) && txPacketErrors.Equals(tmp.txPacketErrors);
    }
  
    public override int GetHashCode() {
      return rxPacketErrors.GetHashCode() ^ txPacketErrors.GetHashCode();
    }
  }
  
  /// A signal source or sink connector at the far end of a stream -
  /// normally, in another device. Not all of the fields of this datatype
  /// need be used. The fields used will depend on remote device type, media
  /// transport network type, and media transport implementation. Normal
  /// usage scenarios are:  Unicast input or output: The
  /// <see cref="DeusO.AES70.OcaStream" /> object is instantiated in an
  /// OcaStreamConnector object in the local device, and it links to an
  /// OcaStreamConnector object in a remote device.  Multicast input: The
  /// <see cref="DeusO.AES70.OcaStream" /> object is instantiated in an
  /// OcaStreamConnector object in the local device, and, it may or may not
  /// link to an OcaStreamConnector object in a remote device.  Multicast
  /// output: The <see cref="DeusO.AES70.OcaStream" /> object is
  /// instantiated in an OcaStreamConnector object in the local device, but
  /// in this case does not link to any specific remote connector object.  
  public class OcaStreamConnectorIdentification : OCP1.DataType {
  
    /// Public name or binary ID of host in which this connector resides.
    public System.Byte[] HostID;
  
    /// Network address of host in which this connector resides.
    public System.Byte[] NetworkAddress;
  
    /// Public name or binary ID of node within the host to which this
    /// connector belongs.
    public System.Byte[] NodeID;
  
    /// Public name or binary ID of this stream connector.
    public System.Byte[] StreamConnectorID;
  
  
    public OcaStreamConnectorIdentification() {
    }
  
    public OcaStreamConnectorIdentification(System.Byte[] HostID, System.Byte[] NetworkAddress, System.Byte[] NodeID, System.Byte[] StreamConnectorID) {
      this.HostID = HostID;
      this.NetworkAddress = NetworkAddress;
      this.NodeID = NodeID;
      this.StreamConnectorID = StreamConnectorID;
    }
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaStreamConnectorIdentification v) {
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
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthBlob(HostID);
      bytes += OCP1.EncodedLengthBlob(NetworkAddress);
      bytes += OCP1.EncodedLengthBlob(NodeID);
      bytes += OCP1.EncodedLengthBlob(StreamConnectorID);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeBlob(buffer, pos, HostID);
      pos = OCP1.EncodeBlob(buffer, pos, NetworkAddress);
      pos = OCP1.EncodeBlob(buffer, pos, NodeID);
      pos = OCP1.EncodeBlob(buffer, pos, StreamConnectorID);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaStreamConnectorIdentification tmp = (OcaStreamConnectorIdentification)o;
  
      return HostID.Equals(tmp.HostID) && NetworkAddress.Equals(tmp.NetworkAddress) && NodeID.Equals(tmp.NodeID) && StreamConnectorID.Equals(tmp.StreamConnectorID);
    }
  
    public override int GetHashCode() {
      return HostID.GetHashCode() ^ NetworkAddress.GetHashCode() ^ NodeID.GetHashCode() ^ StreamConnectorID.GetHashCode();
    }
  }
  
  /// Type of media endpoint: unicast or multicast.
  public enum OcaStreamType : byte {
      None = 0,
      Unicast = 1,
      Multicast = 2,
  };
  
  /// Status options for a stream.
  public enum OcaStreamStatus : byte {
      NotConnected = 0,
      Connected = 1,
      Paused = 2,
  };
  
  /// A single-channel or multichannel signal flow between a local stream
  /// connector (i.e. OcaStreamConnector instance) of an OcaStreamNetwork
  /// object in this node and another ("remote") stream connector. Normally,
  /// the remote stream connector is in another node. Each stream is
  /// unidirectional. With respect to the OcaStreamNetwork object in
  /// question, a stream is either:  Outbound: A signal flow from an output
  /// connector port in the OcaStreamNetwork object to an external
  /// destination; or Inbound: A signal flow from an external source to an
  /// input connector in the OcaStreamNetwork object.  An
  /// <see cref="DeusO.AES70.OcaStream" /> object may represent either a
  /// unicast or a multicast stream. Any given OcaStreamConnector object may
  /// support multiple outbound flows, but not multiple inbound flows.
  public class OcaStream : OCP1.DataType {
  
    /// Index of most recent error encountered.
    public System.UInt16 ErrorNumber;
  
    /// Public identifier of this stream.
    public System.Byte[] IDAdvertised;
  
    /// Index of this stream. Unique within owner OcaNetwork2 object.
    public System.UInt16 Index;
  
    /// Arbitrary user-settable name for this stream.
    public System.String Label;
  
    /// Object number of OcaStreamConnector object to which this stream is
    /// connected. A value of zero means the stream is not connected to any
    /// connector in this device.
    public System.UInt32 LocalConnectorONo;
  
    /// Traffic priority of stream. Values are network implementation
    /// dependant.
    public System.UInt16 Priority;
  
    /// Full identifier of the connector at the far end of this stream.
    public OcaStreamConnectorIdentification RemoteConnectorIdentification;
  
    /// True iff connection is secure.
    public System.Boolean Secure;
  
    /// Current status of the stream.
    public OcaStreamStatus Status;
  
    /// Stream parameters (encoding, sampling, etc). Details TBD
    public System.Byte[] StreamParameters;
  
    /// Unicast or multicast
    public OcaStreamType StreamType;
  
  
    public OcaStream() {
    }
  
    public OcaStream(System.UInt16 ErrorNumber, System.Byte[] IDAdvertised, System.UInt16 Index, System.String Label, System.UInt32 LocalConnectorONo, System.UInt16 Priority, OcaStreamConnectorIdentification RemoteConnectorIdentification, System.Boolean Secure, OcaStreamStatus Status, System.Byte[] StreamParameters, OcaStreamType StreamType) {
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
  
    public static uint OCP1Decode(System.Byte[] buffer, uint pos,
                                  out OcaStream v) {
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
      pos = OCP1.DecoderEnum8<OcaStreamStatus>(buffer, pos, out Status);
      pos = OCP1.DecodeBlob(buffer, pos, out StreamParameters);
      pos = OCP1.DecoderEnum8<OcaStreamType>(buffer, pos, out StreamType);
      v = new OcaStream(ErrorNumber, IDAdvertised, Index, Label, LocalConnectorONo, Priority, RemoteConnectorIdentification, Secure, Status, StreamParameters, StreamType);
      return pos;
    }
  
    public override uint OCP1EncodedLength() {
      uint bytes = 0;
      bytes += OCP1.EncodedLengthUInt16(ErrorNumber);
      bytes += OCP1.EncodedLengthBlob(IDAdvertised);
      bytes += OCP1.EncodedLengthUInt16(Index);
      bytes += OCP1.EncodedLengthString(Label);
      bytes += OCP1.EncodedLengthUInt32(LocalConnectorONo);
      bytes += OCP1.EncodedLengthUInt16(Priority);
      bytes += OCP1.EncodedLengthClass<OcaStreamConnectorIdentification>()(RemoteConnectorIdentification);
      bytes += OCP1.EncodedLengthBoolean(Secure);
      bytes += OCP1.EncodedLengthEnum8<OcaStreamStatus>(Status);
      bytes += OCP1.EncodedLengthBlob(StreamParameters);
      bytes += OCP1.EncodedLengthEnum8<OcaStreamType>(StreamType);
      return bytes;
    }
  
    public override uint OCP1Encode(System.Byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt16(buffer, pos, ErrorNumber);
      pos = OCP1.EncodeBlob(buffer, pos, IDAdvertised);
      pos = OCP1.EncodeUInt16(buffer, pos, Index);
      pos = OCP1.EncodeString(buffer, pos, Label);
      pos = OCP1.EncodeUInt32(buffer, pos, LocalConnectorONo);
      pos = OCP1.EncodeUInt16(buffer, pos, Priority);
      pos = OCP1.EncodeClass<OcaStreamConnectorIdentification>()(buffer, pos, RemoteConnectorIdentification);
      pos = OCP1.EncodeBoolean(buffer, pos, Secure);
      pos = OCP1.EncoderEnum8<OcaStreamStatus>(buffer, pos, Status);
      pos = OCP1.EncodeBlob(buffer, pos, StreamParameters);
      pos = OCP1.EncoderEnum8<OcaStreamType>(buffer, pos, StreamType);
      return pos;
    }
  
    public override bool Equals(Object o) {
      if (o == null || GetType() != o.GetType())
        return false;
  
      OcaStream tmp = (OcaStream)o;
  
      return ErrorNumber.Equals(tmp.ErrorNumber) && IDAdvertised.Equals(tmp.IDAdvertised) && Index.Equals(tmp.Index) && Label.Equals(tmp.Label) && LocalConnectorONo.Equals(tmp.LocalConnectorONo) && Priority.Equals(tmp.Priority) && RemoteConnectorIdentification.Equals(tmp.RemoteConnectorIdentification) && Secure.Equals(tmp.Secure) && Status.Equals(tmp.Status) && StreamParameters.Equals(tmp.StreamParameters) && StreamType.Equals(tmp.StreamType);
    }
  
    public override int GetHashCode() {
      return ErrorNumber.GetHashCode() ^ IDAdvertised.GetHashCode() ^ Index.GetHashCode() ^ Label.GetHashCode() ^ LocalConnectorONo.GetHashCode() ^ Priority.GetHashCode() ^ RemoteConnectorIdentification.GetHashCode() ^ Secure.GetHashCode() ^ Status.GetHashCode() ^ StreamParameters.GetHashCode() ^ StreamType.GetHashCode();
    }
  }
  
  /// Lock states of media clocks.
  public enum OcaMediaClockLockState : byte {
      Undefined = 0,
      Locked = 1,
      Synchronizing = 2,
      FreeRun = 3,
      Stopped = 4,
  };
  
  /// Types of media clocks.
  public enum OcaMediaClockType : byte {
      None = 0,
      Internal = 1,
      Network = 2,
      External = 3,
  };
  
  /// Command repertoire of OcaRamper's Control method.
  public enum OcaRamperCommand : byte {
      Enable = 1,
      Start = 2,
      Halt = 3,
  };
  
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
  public enum OcaRamperState : byte {
      NotInitialized = 1,
      Iniitialized = 2,
      Scheduled = 3,
      Enabled = 4,
      Ramping = 5,
  };
  
  /// Network status enum.
  public enum OcaNetworkStatus : byte {
      Unknown = 0,
      Ready = 1,
      StartingUp = 2,
      Stopped = 3,
  };
  
  /// Status options for a stream connector.
  public enum OcaStreamConnectorStatus : byte {
      NotAvailable = 0,
      Idle = 1,
      Connected = 2,
      Paused = 3,
  };
  
  /// Status options for a stream.
  public enum OcaNetworkSignalChannelStatus : byte {
      NotConnected = 0,
      Connected = 1,
      Muted = 2,
  };
  
  /// enum that describes whether a port is a source (= sends program into
  /// the network; "talker") or sink (=receives program from the network;
  /// "listener")
  public enum OcaNetworkMediaSourceOrSink : byte {
      None = 0,
      Source = 1,
      Sink = 2,
  };
}