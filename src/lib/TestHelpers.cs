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
  public static class TestHelpers {
    public static System.Boolean RandomBoolean(Random random) {
      return (random.Next() & 1) == 0;
    }
    
    public static byte RandomUInt8(Random random) {
      return (byte)random.Next();
    }
    
    public static ushort RandomUInt16(Random random) {
      return (ushort)random.Next();
    }
    
    public static uint RandomUInt32(Random random) {
      return (uint)random.Next();
    }
    
    public static ulong RandomUInt64(Random random) {
      var tmp = new byte[8];
      random.NextBytes(tmp);
      return (ulong)System.BitConverter.ToInt64(tmp, 0);
    }
    
    public static sbyte RandomInt8(Random random) {
      return (sbyte)RandomUInt8(random);
    }
    
    public static short RandomInt16(Random random) {
      return (short)RandomUInt16(random);
    }
    
    public static int RandomInt32(Random random) {
      return (int)RandomUInt32(random);
    }
    
    public static long RandomInt64(Random random) {
      return (long)RandomUInt64(random);
    }
    
    public static float RandomSingle(Random random) {
      return (float)random.NextDouble();
    }
    
    public static double RandomDouble(Random random) {
      return random.NextDouble();
    }
    
    public static byte[] RandomBlob(Random random, ushort len) {
      var tmp = new byte[len];
      random.NextBytes(tmp);
      return tmp;
    }
    
    public static byte[] RandomBlob(Random random) {
      return RandomBlob(random, (ushort)(random.Next() & 0xffff));
    }
    
    public static string RandomString(Random random) {
      return System.Text.Encoding.ASCII.GetString(RandomBlob(random));
    }
    
    public static BitArray RandomBitstring(Random random) {
      return new BitArray(RandomBlob(random, (ushort)(random.Next() & 0xfff)));
    }
    
    public delegate T RandomFunc<T>(Random random);
    
    public static RandomFunc<BitArray> RandomBitstringFixedLen(ushort len) {
      return (Random random) => {
        var ret = new BitArray((int)len);
        for (ushort i = 0; i < len; i++) {
          ret.Set((int)i, RandomBoolean(random));
        }
        return ret;
      };
    }
    
    public static RandomFunc<byte[]> RandomBlobFixedLen(ushort len) {
      return (Random random) => RandomBlob(random, len);
    }
    
    public static RandomFunc<T[]> RandomArray<T>(RandomFunc<T> gen) {
      return (Random random) => {
        int n = RandomUInt16(random) & 0xfff;
        var ret = new T[n];
        for (int i = 0; i < n; i++) {
          ret[i] = gen(random);
        }
        return ret;
      };
    }
    
    public static RandomFunc<T[]> RandomArrayFixedLen<T>(int N, RandomFunc<T> gen) {
      return (Random random) => {
        var ret = new T[N];
        for (int i = 0; i < N; i++) {
          ret[i] = gen(random);
        }
        return ret;
      };
    }
    
    public static RandomFunc<T[,]> RandomMatrix<T>(RandomFunc<T> gen) {
      return (Random random) => {
        int n = RandomUInt16(random) & 0xff;
        int k = RandomUInt16(random) & 0xff;
        var ret = new T[n,k];
        for (int i = 0; i < n; i++) {
          for (int j = 0; i < k; i++) {
            ret[i,j] = gen(random);
          }
        }
        return ret;
      };
    }
    
    public static RandomFunc<Dictionary<TKey, TValue>>
      RandomMap<TKey, TValue>(RandomFunc<TKey> gen_key,
                              RandomFunc<TValue> gen_value) {
      return (Random random) => {
        int n = RandomUInt16(random) & 0xfff;
        var ret = new Dictionary<TKey, TValue>(n);
        for (int i = 0; i < n; i++) {
          TKey key;
          do {
            key = gen_key(random);
          } while (ret.ContainsKey(key));
          ret.Add(key, gen_value(random));
        }
        return ret;
      };
    }
    
    public static RandomFunc<Dictionary<TKey, List<TValue>>>
      RandomMultiMap<TKey, TValue>(RandomFunc<TKey> gen_key,
                              RandomFunc<TValue> gen_value) {
      return (Random random) => {
        int n = RandomUInt16(random) & 0xff;
        var ret = new Dictionary<TKey, List<TValue>>(n);
        for (ushort i = 0; i < n; i++) {
          var tmp = new List<TValue>();
    
          do {
            tmp.Add(gen_value(random));
          } while (RandomBoolean(random));
    
          TKey key;
    
          do {
            key = gen_key(random);
          } while (ret.ContainsKey(key));
    
          ret.Add(key, tmp);
        }
        return ret;
      };
    }
    
    public static OcaBaseDataType RandomOcaBaseDataType(Random random) {
      return (OcaBaseDataType)Enum.ToObject(typeof(OcaBaseDataType), random.Next() % 16);
    }
    public static OcaPortMode RandomOcaPortMode(Random random) {
      return (OcaPortMode)Enum.ToObject(typeof(OcaPortMode), random.Next() % 2);
    }
    public static OcaPortID RandomOcaPortID(Random random) {
      OcaPortMode Mode = TestHelpers.RandomOcaPortMode(random);
      System.UInt16 Index = TestHelpers.RandomUInt16(random);
      return new OcaPortID(Mode, Index);
    }
    public static OcaComponent RandomOcaComponent(Random random) {
      return (OcaComponent)Enum.ToObject(typeof(OcaComponent), random.Next() % 1);
    }
    public static OcaVersion RandomOcaVersion(Random random) {
      System.UInt32 Major = TestHelpers.RandomUInt32(random);
      System.UInt32 Minor = TestHelpers.RandomUInt32(random);
      System.UInt32 Build = TestHelpers.RandomUInt32(random);
      OcaComponent Component = TestHelpers.RandomOcaComponent(random);
      return new OcaVersion(Major, Minor, Build, Component);
    }
    public static OcaClassIdentification RandomOcaClassIdentification(Random random) {
      System.UInt16[] ClassID = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
      System.UInt16 ClassVersion = TestHelpers.RandomUInt16(random);
      return new OcaClassIdentification(ClassID, ClassVersion);
    }
    public static OcaOPath RandomOcaOPath(Random random) {
      System.Byte[] HostID = TestHelpers.RandomBlob(random);
      System.UInt32 ONo = TestHelpers.RandomUInt32(random);
      return new OcaOPath(HostID, ONo);
    }
    public static OcaObjectIdentification RandomOcaObjectIdentification(Random random) {
      System.UInt32 ONo = TestHelpers.RandomUInt32(random);
      OcaClassIdentification ClassIdentification = TestHelpers.RandomOcaClassIdentification(random);
      return new OcaObjectIdentification(ONo, ClassIdentification);
    }
    public static OcaMethodID RandomOcaMethodID(Random random) {
      System.UInt16 DefLevel = TestHelpers.RandomUInt16(random);
      System.UInt16 MethodIndex = TestHelpers.RandomUInt16(random);
      return new OcaMethodID(DefLevel, MethodIndex);
    }
    public static OcaPropertyID RandomOcaPropertyID(Random random) {
      System.UInt16 DefLevel = TestHelpers.RandomUInt16(random);
      System.UInt16 PropertyIndex = TestHelpers.RandomUInt16(random);
      return new OcaPropertyID(DefLevel, PropertyIndex);
    }
    public static OcaEventID RandomOcaEventID(Random random) {
      System.UInt16 DefLevel = TestHelpers.RandomUInt16(random);
      System.UInt16 EventIndex = TestHelpers.RandomUInt16(random);
      return new OcaEventID(DefLevel, EventIndex);
    }
    public static OcaPropertyDescriptor RandomOcaPropertyDescriptor(Random random) {
      OcaPropertyID PropertyID = TestHelpers.RandomOcaPropertyID(random);
      OcaBaseDataType BaseDataType = TestHelpers.RandomOcaBaseDataType(random);
      OcaMethodID GetterMethodID = TestHelpers.RandomOcaMethodID(random);
      OcaMethodID SetterMethodID = TestHelpers.RandomOcaMethodID(random);
      return new OcaPropertyDescriptor(PropertyID, BaseDataType, GetterMethodID, SetterMethodID);
    }
    public static OcaProperty RandomOcaProperty(Random random) {
      System.UInt32 ONo = TestHelpers.RandomUInt32(random);
      OcaPropertyDescriptor Descriptor = TestHelpers.RandomOcaPropertyDescriptor(random);
      return new OcaProperty(ONo, Descriptor);
    }
    public static OcaStatus RandomOcaStatus(Random random) {
      return (OcaStatus)Enum.ToObject(typeof(OcaStatus), random.Next() % 15);
    }
    public static OcaStringComparisonType RandomOcaStringComparisonType(Random random) {
      return (OcaStringComparisonType)Enum.ToObject(typeof(OcaStringComparisonType), random.Next() % 6);
    }
    public static OcaManagerDescriptor RandomOcaManagerDescriptor(Random random) {
      System.UInt32 ObjectNumber = TestHelpers.RandomUInt32(random);
      System.String Name = TestHelpers.RandomString(random);
      System.UInt16[] ClassID = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
      System.UInt16 ClassVersion = TestHelpers.RandomUInt16(random);
      return new OcaManagerDescriptor(ObjectNumber, Name, ClassID, ClassVersion);
    }
    public static OcaDeviceState RandomOcaDeviceState(Random random) {
      return (OcaDeviceState)Enum.ToObject(typeof(OcaDeviceState), random.Next() % 5);
    }
    public static OcaModelGUID RandomOcaModelGUID(Random random) {
      byte[/* 1 */] Reserved = TestHelpers.RandomBlobFixedLen(1)(random);
      byte[/* 3 */] MfrCode = TestHelpers.RandomBlobFixedLen(3)(random);
      byte[/* 4 */] ModelCode = TestHelpers.RandomBlobFixedLen(4)(random);
      return new OcaModelGUID(Reserved, MfrCode, ModelCode);
    }
    public static OcaModelDescription RandomOcaModelDescription(Random random) {
      System.String Manufacturer = TestHelpers.RandomString(random);
      System.String Name = TestHelpers.RandomString(random);
      System.String Version = TestHelpers.RandomString(random);
      return new OcaModelDescription(Manufacturer, Name, Version);
    }
    public static OcaResetCause RandomOcaResetCause(Random random) {
      return (OcaResetCause)Enum.ToObject(typeof(OcaResetCause), random.Next() % 4);
    }
    public static OcaPowerState RandomOcaPowerState(Random random) {
      return (OcaPowerState)Enum.ToObject(typeof(OcaPowerState), random.Next() % 4);
    }
    public static OcaEvent RandomOcaEvent(Random random) {
      System.UInt32 EmitterONo = TestHelpers.RandomUInt32(random);
      OcaEventID EventID = TestHelpers.RandomOcaEventID(random);
      return new OcaEvent(EmitterONo, EventID);
    }
    public static OcaMethod RandomOcaMethod(Random random) {
      System.UInt32 ONo = TestHelpers.RandomUInt32(random);
      OcaMethodID MethodID = TestHelpers.RandomOcaMethodID(random);
      return new OcaMethod(ONo, MethodID);
    }
    public static OcaPropertyChangeType RandomOcaPropertyChangeType(Random random) {
      return (OcaPropertyChangeType)Enum.ToObject(typeof(OcaPropertyChangeType), random.Next() % 6);
    }
    public static OcaMediaConnectorElement RandomOcaMediaConnectorElement(Random random) {
      return (OcaMediaConnectorElement)Enum.ToObject(typeof(OcaMediaConnectorElement), random.Next() % 5);
    }
    public static OcaMediaConnectorState RandomOcaMediaConnectorState(Random random) {
      return (OcaMediaConnectorState)Enum.ToObject(typeof(OcaMediaConnectorState), random.Next() % 5);
    }
    public static OcaMediaConnectorStatus RandomOcaMediaConnectorStatus(Random random) {
      System.UInt16 ConnectorID = TestHelpers.RandomUInt16(random);
      OcaMediaConnectorState State = TestHelpers.RandomOcaMediaConnectorState(random);
      System.UInt16 ErrorCode = TestHelpers.RandomUInt16(random);
      return new OcaMediaConnectorStatus(ConnectorID, State, ErrorCode);
    }
    public static OcaMediaConnectorStatusChangedEventData RandomOcaMediaConnectorStatusChangedEventData(Random random) {
      OcaEvent Event = TestHelpers.RandomOcaEvent(random);
      OcaMediaConnectorStatus ConnectorStatus = TestHelpers.RandomOcaMediaConnectorStatus(random);
      return new OcaMediaConnectorStatusChangedEventData(Event, ConnectorStatus);
    }
    public static OcaMediaStreamCastMode RandomOcaMediaStreamCastMode(Random random) {
      return (OcaMediaStreamCastMode)Enum.ToObject(typeof(OcaMediaStreamCastMode), random.Next() % 3);
    }
    public static OcaMediaConnection RandomOcaMediaConnection(Random random) {
      System.Boolean Secure = TestHelpers.RandomBoolean(random);
      System.Byte[] StreamParameters = TestHelpers.RandomBlob(random);
      OcaMediaStreamCastMode StreamCastMode = TestHelpers.RandomOcaMediaStreamCastMode(random);
      return new OcaMediaConnection(Secure, StreamParameters, StreamCastMode);
    }
    public static OcaMediaCoding RandomOcaMediaCoding(Random random) {
      System.UInt16 CodingSchemeID = TestHelpers.RandomUInt16(random);
      System.String CodecParameters = TestHelpers.RandomString(random);
      System.UInt32 ClockONo = TestHelpers.RandomUInt32(random);
      return new OcaMediaCoding(CodingSchemeID, CodecParameters, ClockONo);
    }
    public static OcaMediaSourceConnector RandomOcaMediaSourceConnector(Random random) {
      System.UInt16 IDInternal = TestHelpers.RandomUInt16(random);
      System.String IDExternal = TestHelpers.RandomString(random);
      OcaMediaConnection Connection = TestHelpers.RandomOcaMediaConnection(random);
      OcaMediaCoding Coding = TestHelpers.RandomOcaMediaCoding(random);
      System.UInt16 PinCount = TestHelpers.RandomUInt16(random);
      Dictionary<System.UInt16, OcaPortID> ChannelPinMap = TestHelpers.RandomMap<System.UInt16, OcaPortID>(TestHelpers.RandomUInt16, TestHelpers.RandomOcaPortID)(random);
      System.Single AlignmentLevel = TestHelpers.RandomSingle(random);
      return new OcaMediaSourceConnector(IDInternal, IDExternal, Connection, Coding, PinCount, ChannelPinMap, AlignmentLevel);
    }
    public static OcaMediaSourceConnectorChangedEventData RandomOcaMediaSourceConnectorChangedEventData(Random random) {
      OcaEvent Event = TestHelpers.RandomOcaEvent(random);
      OcaMediaSourceConnector SourceConnector = TestHelpers.RandomOcaMediaSourceConnector(random);
      OcaPropertyChangeType ChangeType = TestHelpers.RandomOcaPropertyChangeType(random);
      OcaMediaConnectorElement ChangedElement = TestHelpers.RandomOcaMediaConnectorElement(random);
      return new OcaMediaSourceConnectorChangedEventData(Event, SourceConnector, ChangeType, ChangedElement);
    }
    public static OcaMediaSinkConnector RandomOcaMediaSinkConnector(Random random) {
      System.UInt16 IDInternal = TestHelpers.RandomUInt16(random);
      System.String IDExternal = TestHelpers.RandomString(random);
      OcaMediaConnection Connection = TestHelpers.RandomOcaMediaConnection(random);
      OcaMediaCoding Coding = TestHelpers.RandomOcaMediaCoding(random);
      System.UInt16 PinCount = TestHelpers.RandomUInt16(random);
      Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap = TestHelpers.RandomMultiMap<System.UInt16, OcaPortID>(TestHelpers.RandomUInt16, TestHelpers.RandomOcaPortID)(random);
      System.Single AlignmentLevel = TestHelpers.RandomSingle(random);
      System.Single AlignmentGain = TestHelpers.RandomSingle(random);
      return new OcaMediaSinkConnector(IDInternal, IDExternal, Connection, Coding, PinCount, ChannelPinMap, AlignmentLevel, AlignmentGain);
    }
    public static OcaMediaSinkConnectorChangedEventData RandomOcaMediaSinkConnectorChangedEventData(Random random) {
      OcaEvent Event = TestHelpers.RandomOcaEvent(random);
      OcaMediaSinkConnector SinkConnector = TestHelpers.RandomOcaMediaSinkConnector(random);
      OcaPropertyChangeType ChangeType = TestHelpers.RandomOcaPropertyChangeType(random);
      OcaMediaConnectorElement ChangedElement = TestHelpers.RandomOcaMediaConnectorElement(random);
      return new OcaMediaSinkConnectorChangedEventData(Event, SinkConnector, ChangeType, ChangedElement);
    }
    public static OcaObjectListEventData RandomOcaObjectListEventData(Random random) {
      OcaEvent Event = TestHelpers.RandomOcaEvent(random);
      System.UInt32[] objectList = TestHelpers.RandomArray<System.UInt32>(TestHelpers.RandomUInt32)(random);
      return new OcaObjectListEventData(Event, objectList);
    }
    public static OcaObservationEventData RandomOcaObservationEventData(Random random) {
      OcaEvent Event = TestHelpers.RandomOcaEvent(random);
      System.Double Reading = TestHelpers.RandomDouble(random);
      return new OcaObservationEventData(Event, Reading);
    }
    public static OcaObservationListEventData RandomOcaObservationListEventData(Random random) {
      OcaEvent Event = TestHelpers.RandomOcaEvent(random);
      System.Double[] Reading = TestHelpers.RandomArray<System.Double>(TestHelpers.RandomDouble)(random);
      return new OcaObservationListEventData(Event, Reading);
    }
    public static OcaGrouperStatusChangeType RandomOcaGrouperStatusChangeType(Random random) {
      return (OcaGrouperStatusChangeType)Enum.ToObject(typeof(OcaGrouperStatusChangeType), random.Next() % 7);
    }
    public static OcaGrouperStatusChangeEventData RandomOcaGrouperStatusChangeEventData(Random random) {
      OcaEvent Event = TestHelpers.RandomOcaEvent(random);
      System.UInt16 groupIndex = TestHelpers.RandomUInt16(random);
      System.UInt16 citizenIndex = TestHelpers.RandomUInt16(random);
      OcaGrouperStatusChangeType changeType = TestHelpers.RandomOcaGrouperStatusChangeType(random);
      return new OcaGrouperStatusChangeEventData(Event, groupIndex, citizenIndex, changeType);
    }
    public static OcaNotificationDeliveryMode RandomOcaNotificationDeliveryMode(Random random) {
      return (OcaNotificationDeliveryMode)Enum.ToObject(typeof(OcaNotificationDeliveryMode), random.Next() % 2);
    }
    public static OcaSubscriptionManagerState RandomOcaSubscriptionManagerState(Random random) {
      return (OcaSubscriptionManagerState)Enum.ToObject(typeof(OcaSubscriptionManagerState), random.Next() % 2);
    }
    public static OcaDBr RandomOcaDBr(Random random) {
      System.Single Value = TestHelpers.RandomSingle(random);
      System.Single Ref = TestHelpers.RandomSingle(random);
      return new OcaDBr(Value, Ref);
    }
    public static OcaImpedance RandomOcaImpedance(Random random) {
      System.Single Magnitude = TestHelpers.RandomSingle(random);
      System.Single Phase = TestHelpers.RandomSingle(random);
      return new OcaImpedance(Magnitude, Phase);
    }
    public static OcaMuteState RandomOcaMuteState(Random random) {
      return (OcaMuteState)Enum.ToObject(typeof(OcaMuteState), random.Next() % 2);
    }
    public static OcaPolarityState RandomOcaPolarityState(Random random) {
      return (OcaPolarityState)Enum.ToObject(typeof(OcaPolarityState), random.Next() % 2);
    }
    public static OcaDelayUnit RandomOcaDelayUnit(Random random) {
      return (OcaDelayUnit)Enum.ToObject(typeof(OcaDelayUnit), random.Next() % 8);
    }
    public static OcaDelayValue RandomOcaDelayValue(Random random) {
      System.Single DelayValue = TestHelpers.RandomSingle(random);
      OcaDelayUnit DelayUnit = TestHelpers.RandomOcaDelayUnit(random);
      return new OcaDelayValue(DelayValue, DelayUnit);
    }
    public static OcaTransferFunction RandomOcaTransferFunction(Random random) {
      System.Single[] Frequency = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
      System.Single[] Amplitude = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
      System.Single[] Phase = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
      return new OcaTransferFunction(Frequency, Amplitude, Phase);
    }
    public static OcaClassicalFilterShape RandomOcaClassicalFilterShape(Random random) {
      return (OcaClassicalFilterShape)Enum.ToObject(typeof(OcaClassicalFilterShape), random.Next() % 4);
    }
    public static OcaFilterPassband RandomOcaFilterPassband(Random random) {
      return (OcaFilterPassband)Enum.ToObject(typeof(OcaFilterPassband), random.Next() % 5);
    }
    public static OcaParametricEQShape RandomOcaParametricEQShape(Random random) {
      return (OcaParametricEQShape)Enum.ToObject(typeof(OcaParametricEQShape), random.Next() % 13);
    }
    public static OcaDynamicsFunction RandomOcaDynamicsFunction(Random random) {
      return (OcaDynamicsFunction)Enum.ToObject(typeof(OcaDynamicsFunction), random.Next() % 5);
    }
    public static OcaPilotToneDetectorSpec RandomOcaPilotToneDetectorSpec(Random random) {
      OcaDBr Threshold = TestHelpers.RandomOcaDBr(random);
      System.Single Frequency = TestHelpers.RandomSingle(random);
      System.UInt32 PollInterval = TestHelpers.RandomUInt32(random);
      return new OcaPilotToneDetectorSpec(Threshold, Frequency, PollInterval);
    }
    public static OcaWaveformType RandomOcaWaveformType(Random random) {
      return (OcaWaveformType)Enum.ToObject(typeof(OcaWaveformType), random.Next() % 8);
    }
    public static OcaSweepType RandomOcaSweepType(Random random) {
      return (OcaSweepType)Enum.ToObject(typeof(OcaSweepType), random.Next() % 3);
    }
    public static OcaUnitOfMeasure RandomOcaUnitOfMeasure(Random random) {
      return (OcaUnitOfMeasure)Enum.ToObject(typeof(OcaUnitOfMeasure), random.Next() % 6);
    }
    public static OcaPresentationUnit RandomOcaPresentationUnit(Random random) {
      return (OcaPresentationUnit)Enum.ToObject(typeof(OcaPresentationUnit), random.Next() % 3);
    }
    public static OcaLevelDetectionLaw RandomOcaLevelDetectionLaw(Random random) {
      return (OcaLevelDetectionLaw)Enum.ToObject(typeof(OcaLevelDetectionLaw), random.Next() % 3);
    }
    public static OcaSensorReadingState RandomOcaSensorReadingState(Random random) {
      return (OcaSensorReadingState)Enum.ToObject(typeof(OcaSensorReadingState), random.Next() % 5);
    }
    public static OcaLevelMeterLaw RandomOcaLevelMeterLaw(Random random) {
      return (OcaLevelMeterLaw)Enum.ToObject(typeof(OcaLevelMeterLaw), random.Next() % 8);
    }
    public static OcaBlockMember RandomOcaBlockMember(Random random) {
      OcaObjectIdentification MemberObjectIdentification = TestHelpers.RandomOcaObjectIdentification(random);
      System.UInt32 ContainerObjectNumber = TestHelpers.RandomUInt32(random);
      return new OcaBlockMember(MemberObjectIdentification, ContainerObjectNumber);
    }
    public static OcaGlobalBlockTypeIdentifier RandomOcaGlobalBlockTypeIdentifier(Random random) {
      byte[/* 3 */] Authority = TestHelpers.RandomBlobFixedLen(3)(random);
      System.UInt32 ID = TestHelpers.RandomUInt32(random);
      return new OcaGlobalBlockTypeIdentifier(Authority, ID);
    }
    public static OcaPort RandomOcaPort(Random random) {
      System.UInt32 Owner = TestHelpers.RandomUInt32(random);
      OcaPortID ID = TestHelpers.RandomOcaPortID(random);
      System.String Name = TestHelpers.RandomString(random);
      return new OcaPort(Owner, ID, Name);
    }
    public static OcaSignalPath RandomOcaSignalPath(Random random) {
      OcaPort SourcePort = TestHelpers.RandomOcaPort(random);
      OcaPort SinkPort = TestHelpers.RandomOcaPort(random);
      return new OcaSignalPath(SourcePort, SinkPort);
    }
    public static OcaProtoObjectIdentification RandomOcaProtoObjectIdentification(Random random) {
      System.UInt32 POno = TestHelpers.RandomUInt32(random);
      OcaClassIdentification ClassIdentification = TestHelpers.RandomOcaClassIdentification(random);
      return new OcaProtoObjectIdentification(POno, ClassIdentification);
    }
    public static OcaProtoPortID RandomOcaProtoPortID(Random random) {
      OcaPortMode Mode = TestHelpers.RandomOcaPortMode(random);
      System.UInt16 Index = TestHelpers.RandomUInt16(random);
      return new OcaProtoPortID(Mode, Index);
    }
    public static OcaProtoPort RandomOcaProtoPort(Random random) {
      System.UInt32 Owner = TestHelpers.RandomUInt32(random);
      OcaProtoPortID ProtoID = TestHelpers.RandomOcaProtoPortID(random);
      System.String Name = TestHelpers.RandomString(random);
      return new OcaProtoPort(Owner, ProtoID, Name);
    }
    public static OcaProtoSignalPath RandomOcaProtoSignalPath(Random random) {
      OcaProtoPort SourceProtoPort = TestHelpers.RandomOcaProtoPort(random);
      OcaProtoPort SinkProtoPort = TestHelpers.RandomOcaProtoPort(random);
      return new OcaProtoSignalPath(SourceProtoPort, SinkProtoPort);
    }
    public static OcaObjectSearchResult RandomOcaObjectSearchResult(Random random) {
      System.UInt32 ONo = TestHelpers.RandomUInt32(random);
      OcaClassIdentification ClassIdentification = TestHelpers.RandomOcaClassIdentification(random);
      System.UInt32[] ContainerPath = TestHelpers.RandomArray<System.UInt32>(TestHelpers.RandomUInt32)(random);
      System.String Role = TestHelpers.RandomString(random);
      System.String Label = TestHelpers.RandomString(random);
      return new OcaObjectSearchResult(ONo, ClassIdentification, ContainerPath, Role, Label);
    }
    public static OcaObjectSearchResultFlags RandomOcaObjectSearchResultFlags(Random random) {
      return (OcaObjectSearchResultFlags)Enum.ToObject(typeof(OcaObjectSearchResultFlags), random.Next() % 5);
    }
    public static OcaGrouperGroup RandomOcaGrouperGroup(Random random) {
      System.UInt16 Index = TestHelpers.RandomUInt16(random);
      System.String Name = TestHelpers.RandomString(random);
      System.UInt32 ProxyONo = TestHelpers.RandomUInt32(random);
      return new OcaGrouperGroup(Index, Name, ProxyONo);
    }
    public static OcaGrouperCitizen RandomOcaGrouperCitizen(Random random) {
      System.UInt16 Index = TestHelpers.RandomUInt16(random);
      OcaOPath ObjectPath = TestHelpers.RandomOcaOPath(random);
      System.Boolean Online = TestHelpers.RandomBoolean(random);
      return new OcaGrouperCitizen(Index, ObjectPath, Online);
    }
    public static OcaGrouperEnrollment RandomOcaGrouperEnrollment(Random random) {
      System.UInt16 GroupIndex = TestHelpers.RandomUInt16(random);
      System.UInt16 CitizenIndex = TestHelpers.RandomUInt16(random);
      return new OcaGrouperEnrollment(GroupIndex, CitizenIndex);
    }
    public static OcaPositionAndRotationFlags RandomOcaPositionAndRotationFlags(Random random) {
      return (OcaPositionAndRotationFlags)Enum.ToObject(typeof(OcaPositionAndRotationFlags), random.Next() % 6);
    }
    public static OcaGrouperMode RandomOcaGrouperMode(Random random) {
      return (OcaGrouperMode)Enum.ToObject(typeof(OcaGrouperMode), random.Next() % 2);
    }
    public static OcaObserverState RandomOcaObserverState(Random random) {
      return (OcaObserverState)Enum.ToObject(typeof(OcaObserverState), random.Next() % 2);
    }
    public static OcaRelationalOperator RandomOcaRelationalOperator(Random random) {
      return (OcaRelationalOperator)Enum.ToObject(typeof(OcaRelationalOperator), random.Next() % 7);
    }
    public static OcaPowerSupplyType RandomOcaPowerSupplyType(Random random) {
      return (OcaPowerSupplyType)Enum.ToObject(typeof(OcaPowerSupplyType), random.Next() % 5);
    }
    public static OcaPowerSupplyLocation RandomOcaPowerSupplyLocation(Random random) {
      return (OcaPowerSupplyLocation)Enum.ToObject(typeof(OcaPowerSupplyLocation), random.Next() % 3);
    }
    public static OcaPowerSupplyState RandomOcaPowerSupplyState(Random random) {
      return (OcaPowerSupplyState)Enum.ToObject(typeof(OcaPowerSupplyState), random.Next() % 4);
    }
    public static OcaTaskState RandomOcaTaskState(Random random) {
      return (OcaTaskState)Enum.ToObject(typeof(OcaTaskState), random.Next() % 9);
    }
    public static OcaTaskStatus RandomOcaTaskStatus(Random random) {
      OcaTaskState State = TestHelpers.RandomOcaTaskState(random);
      System.Byte[] Parameter = TestHelpers.RandomBlob(random);
      return new OcaTaskStatus(State, Parameter);
    }
    public static OcaTaskCommand RandomOcaTaskCommand(Random random) {
      return (OcaTaskCommand)Enum.ToObject(typeof(OcaTaskCommand), random.Next() % 8);
    }
    public static OcaTaskManagerState RandomOcaTaskManagerState(Random random) {
      return (OcaTaskManagerState)Enum.ToObject(typeof(OcaTaskManagerState), random.Next() % 3);
    }
    public static OcaRamperInterpolationLaw RandomOcaRamperInterpolationLaw(Random random) {
      return (OcaRamperInterpolationLaw)Enum.ToObject(typeof(OcaRamperInterpolationLaw), random.Next() % 4);
    }
    public static OcaLibVolType RandomOcaLibVolType(Random random) {
      return (OcaLibVolType)Enum.ToObject(typeof(OcaLibVolType), random.Next() % 3);
    }
    public static OcaLibVolIdentifier RandomOcaLibVolIdentifier(Random random) {
      System.UInt32 Library = TestHelpers.RandomUInt32(random);
      System.UInt32 ID = TestHelpers.RandomUInt32(random);
      return new OcaLibVolIdentifier(Library, ID);
    }
    public static OcaLibAccess RandomOcaLibAccess(Random random) {
      return (OcaLibAccess)Enum.ToObject(typeof(OcaLibAccess), random.Next() % 4);
    }
    public static OcaLibVolMetadata RandomOcaLibVolMetadata(Random random) {
      System.String Name = TestHelpers.RandomString(random);
      OcaLibVolType Type = TestHelpers.RandomOcaLibVolType(random);
      OcaLibAccess Access = TestHelpers.RandomOcaLibAccess(random);
      System.UInt32 Version = TestHelpers.RandomUInt32(random);
      System.String Creator = TestHelpers.RandomString(random);
      System.UInt64 UpDate = TestHelpers.RandomUInt64(random);
      return new OcaLibVolMetadata(Name, Type, Access, Version, Creator, UpDate);
    }
    public static OcaLibVol RandomOcaLibVol(Random random) {
      OcaLibVolMetadata Metadata = TestHelpers.RandomOcaLibVolMetadata(random);
      System.Byte[] Data = TestHelpers.RandomBlob(random);
      return new OcaLibVol(Metadata, Data);
    }
    public static OcaLibVolData_ParamSet RandomOcaLibVolData_ParamSet(Random random) {
      System.UInt32 TargetBlockType = TestHelpers.RandomUInt32(random);
      System.Byte[] ParData = TestHelpers.RandomBlob(random);
      return new OcaLibVolData_ParamSet(TargetBlockType, ParData);
    }
    public static OcaLibParamSetAssignment RandomOcaLibParamSetAssignment(Random random) {
      System.UInt16 ParamSetIdentifier = TestHelpers.RandomUInt16(random);
      System.UInt32 TargetBlockONo = TestHelpers.RandomUInt32(random);
      return new OcaLibParamSetAssignment(ParamSetIdentifier, TargetBlockONo);
    }
    public static OcaNetworkLinkType RandomOcaNetworkLinkType(Random random) {
      return (OcaNetworkLinkType)Enum.ToObject(typeof(OcaNetworkLinkType), random.Next() % 5);
    }
    public static OcaNetworkSystemInterfaceDescriptor RandomOcaNetworkSystemInterfaceDescriptor(Random random) {
      System.Byte[] SystemInterfaceParameters = TestHelpers.RandomBlob(random);
      System.Byte[] MyNetworkAddress = TestHelpers.RandomBlob(random);
      return new OcaNetworkSystemInterfaceDescriptor(SystemInterfaceParameters, MyNetworkAddress);
    }
    public static OcaApplicationNetworkState RandomOcaApplicationNetworkState(Random random) {
      return (OcaApplicationNetworkState)Enum.ToObject(typeof(OcaApplicationNetworkState), random.Next() % 9);
    }
    public static OcaApplicationNetworkCommand RandomOcaApplicationNetworkCommand(Random random) {
      return (OcaApplicationNetworkCommand)Enum.ToObject(typeof(OcaApplicationNetworkCommand), random.Next() % 6);
    }
    public static OcaNetworkMediaProtocol RandomOcaNetworkMediaProtocol(Random random) {
      return (OcaNetworkMediaProtocol)Enum.ToObject(typeof(OcaNetworkMediaProtocol), random.Next() % 9);
    }
    public static OcaNetworkControlProtocol RandomOcaNetworkControlProtocol(Random random) {
      return (OcaNetworkControlProtocol)Enum.ToObject(typeof(OcaNetworkControlProtocol), random.Next() % 4);
    }
    public static OcaMediaConnectorCommand RandomOcaMediaConnectorCommand(Random random) {
      return (OcaMediaConnectorCommand)Enum.ToObject(typeof(OcaMediaConnectorCommand), random.Next() % 3);
    }
    public static OcaMediaClockAvailability RandomOcaMediaClockAvailability(Random random) {
      return (OcaMediaClockAvailability)Enum.ToObject(typeof(OcaMediaClockAvailability), random.Next() % 2);
    }
    public static OcaMediaClockRate RandomOcaMediaClockRate(Random random) {
      System.Single NominalRate = TestHelpers.RandomSingle(random);
      System.Single PullRange = TestHelpers.RandomSingle(random);
      System.Single Accuracy = TestHelpers.RandomSingle(random);
      System.Single JitterMax = TestHelpers.RandomSingle(random);
      return new OcaMediaClockRate(NominalRate, PullRange, Accuracy, JitterMax);
    }
    public static OcaTimeReferenceType RandomOcaTimeReferenceType(Random random) {
      return (OcaTimeReferenceType)Enum.ToObject(typeof(OcaTimeReferenceType), random.Next() % 6);
    }
    public static OcaTimeProtocol RandomOcaTimeProtocol(Random random) {
      return (OcaTimeProtocol)Enum.ToObject(typeof(OcaTimeProtocol), random.Next() % 10);
    }
    public static OcaTimeSourceAvailability RandomOcaTimeSourceAvailability(Random random) {
      return (OcaTimeSourceAvailability)Enum.ToObject(typeof(OcaTimeSourceAvailability), random.Next() % 2);
    }
    public static OcaTimeMode RandomOcaTimeMode(Random random) {
      return (OcaTimeMode)Enum.ToObject(typeof(OcaTimeMode), random.Next() % 2);
    }
    public static OcaTimeUnits RandomOcaTimeUnits(Random random) {
      return (OcaTimeUnits)Enum.ToObject(typeof(OcaTimeUnits), random.Next() % 2);
    }
    public static OcaTimeSourceSyncStatus RandomOcaTimeSourceSyncStatus(Random random) {
      return (OcaTimeSourceSyncStatus)Enum.ToObject(typeof(OcaTimeSourceSyncStatus), random.Next() % 4);
    }
    public static OcaNetworkSystemInterfaceID RandomOcaNetworkSystemInterfaceID(Random random) {
      System.Byte[] SystemInterfaceHandle = TestHelpers.RandomBlob(random);
      System.Byte[] MyNetworkAddress = TestHelpers.RandomBlob(random);
      return new OcaNetworkSystemInterfaceID(SystemInterfaceHandle, MyNetworkAddress);
    }
    public static OcaNetworkStatistics RandomOcaNetworkStatistics(Random random) {
      System.UInt32 rxPacketErrors = TestHelpers.RandomUInt32(random);
      System.UInt32 txPacketErrors = TestHelpers.RandomUInt32(random);
      return new OcaNetworkStatistics(rxPacketErrors, txPacketErrors);
    }
    public static OcaStreamConnectorIdentification RandomOcaStreamConnectorIdentification(Random random) {
      System.Byte[] HostID = TestHelpers.RandomBlob(random);
      System.Byte[] NetworkAddress = TestHelpers.RandomBlob(random);
      System.Byte[] NodeID = TestHelpers.RandomBlob(random);
      System.Byte[] StreamConnectorID = TestHelpers.RandomBlob(random);
      return new OcaStreamConnectorIdentification(HostID, NetworkAddress, NodeID, StreamConnectorID);
    }
    public static OcaStreamType RandomOcaStreamType(Random random) {
      return (OcaStreamType)Enum.ToObject(typeof(OcaStreamType), random.Next() % 3);
    }
    public static OcaStreamStatus RandomOcaStreamStatus(Random random) {
      return (OcaStreamStatus)Enum.ToObject(typeof(OcaStreamStatus), random.Next() % 3);
    }
    public static OcaStream RandomOcaStream(Random random) {
      System.UInt16 ErrorNumber = TestHelpers.RandomUInt16(random);
      System.Byte[] IDAdvertised = TestHelpers.RandomBlob(random);
      System.UInt16 Index = TestHelpers.RandomUInt16(random);
      System.String Label = TestHelpers.RandomString(random);
      System.UInt32 LocalConnectorONo = TestHelpers.RandomUInt32(random);
      System.UInt16 Priority = TestHelpers.RandomUInt16(random);
      OcaStreamConnectorIdentification RemoteConnectorIdentification = TestHelpers.RandomOcaStreamConnectorIdentification(random);
      System.Boolean Secure = TestHelpers.RandomBoolean(random);
      OcaStreamStatus Status = TestHelpers.RandomOcaStreamStatus(random);
      System.Byte[] StreamParameters = TestHelpers.RandomBlob(random);
      OcaStreamType StreamType = TestHelpers.RandomOcaStreamType(random);
      return new OcaStream(ErrorNumber, IDAdvertised, Index, Label, LocalConnectorONo, Priority, RemoteConnectorIdentification, Secure, Status, StreamParameters, StreamType);
    }
    public static OcaMediaClockLockState RandomOcaMediaClockLockState(Random random) {
      return (OcaMediaClockLockState)Enum.ToObject(typeof(OcaMediaClockLockState), random.Next() % 5);
    }
    public static OcaMediaClockType RandomOcaMediaClockType(Random random) {
      return (OcaMediaClockType)Enum.ToObject(typeof(OcaMediaClockType), random.Next() % 4);
    }
    public static OcaRamperCommand RandomOcaRamperCommand(Random random) {
      return (OcaRamperCommand)Enum.ToObject(typeof(OcaRamperCommand), random.Next() % 3);
    }
    public static OcaRamperState RandomOcaRamperState(Random random) {
      return (OcaRamperState)Enum.ToObject(typeof(OcaRamperState), random.Next() % 5);
    }
    public static OcaNetworkStatus RandomOcaNetworkStatus(Random random) {
      return (OcaNetworkStatus)Enum.ToObject(typeof(OcaNetworkStatus), random.Next() % 4);
    }
    public static OcaStreamConnectorStatus RandomOcaStreamConnectorStatus(Random random) {
      return (OcaStreamConnectorStatus)Enum.ToObject(typeof(OcaStreamConnectorStatus), random.Next() % 4);
    }
    public static OcaNetworkSignalChannelStatus RandomOcaNetworkSignalChannelStatus(Random random) {
      return (OcaNetworkSignalChannelStatus)Enum.ToObject(typeof(OcaNetworkSignalChannelStatus), random.Next() % 3);
    }
    public static OcaNetworkMediaSourceOrSink RandomOcaNetworkMediaSourceOrSink(Random random) {
      return (OcaNetworkMediaSourceOrSink)Enum.ToObject(typeof(OcaNetworkMediaSourceOrSink), random.Next() % 3);
    }
  }
}