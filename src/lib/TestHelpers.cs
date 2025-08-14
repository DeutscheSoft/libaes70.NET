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
    public static class TestHelpers
    {
        public static System.Boolean RandomBoolean(Random random)
        {
            return (random.Next() & 1) == 0;
        }

        public static byte RandomUInt8(Random random)
        {
            return (byte)random.Next();
        }

        public static ushort RandomUInt16(Random random)
        {
            return (ushort)random.Next();
        }

        public static uint RandomUInt32(Random random)
        {
            return (uint)random.Next();
        }

        public static ulong RandomUInt64(Random random)
        {
            var tmp = new byte[8];
            random.NextBytes(tmp);
            return (ulong)System.BitConverter.ToInt64(tmp, 0);
        }

        public static sbyte RandomInt8(Random random)
        {
            return (sbyte)RandomUInt8(random);
        }

        public static short RandomInt16(Random random)
        {
            return (short)RandomUInt16(random);
        }

        public static int RandomInt32(Random random)
        {
            return (int)RandomUInt32(random);
        }

        public static long RandomInt64(Random random)
        {
            return (long)RandomUInt64(random);
        }

        public static float RandomSingle(Random random)
        {
            return (float)random.NextDouble();
        }

        public static double RandomDouble(Random random)
        {
            return random.NextDouble();
        }

        public static T RandomBitSet16<T>(Random random)
          where T : OcaBitSet16, new()
        {
            T ret = new T();
            ret.set(RandomUInt16(random));
            return ret;
        }

        public static byte[] RandomBlob(Random random, ushort len)
        {
            var tmp = new byte[len];
            random.NextBytes(tmp);
            return tmp;
        }

        public static byte[] RandomBlob(Random random)
        {
            return RandomBlob(random, (ushort)(random.Next() & 0xff));
        }

        public static string RandomString(Random random)
        {
            return System.Text.Encoding.Unicode.GetString(RandomBlob(random));
        }

        public static BitArray RandomBitstring(Random random)
        {
            return new BitArray(RandomBlob(random, (ushort)(random.Next() & 0xff)));
        }

        public delegate T RandomFunc<T>(Random random);

        public static RandomFunc<BitArray> RandomBitstringFixedLen(ushort len)
        {
            return (Random random) =>
            {
                var ret = new BitArray((int)len);
                for (ushort i = 0; i < len; i++)
                {
                    ret.Set((int)i, RandomBoolean(random));
                }
                return ret;
            };
        }

        public static RandomFunc<byte[]> RandomBlobFixedLen(ushort len)
        {
            return (Random random) => RandomBlob(random, len);
        }

        public static RandomFunc<T[]> RandomArray<T>(RandomFunc<T> gen)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 63;
                var ret = new T[n];
                for (int i = 0; i < n; i++)
                {
                    ret[i] = gen(random);
                }
                return ret;
            };
        }

        public static RandomFunc<T[]> RandomArrayFixedLen<T>(int N, RandomFunc<T> gen)
        {
            return (Random random) =>
            {
                var ret = new T[N];
                for (int i = 0; i < N; i++)
                {
                    ret[i] = gen(random);
                }
                return ret;
            };
        }

        public static RandomFunc<T[,]> RandomMatrix<T>(RandomFunc<T> gen)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 7;
                int k = RandomUInt16(random) & 7;
                var ret = new T[n, k];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; i < k; i++)
                    {
                        ret[i, j] = gen(random);
                    }
                }
                return ret;
            };
        }

        public static RandomFunc<Dictionary<TKey, TValue>>
          RandomMap<TKey, TValue>(RandomFunc<TKey> gen_key,
                                  RandomFunc<TValue> gen_value)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 63;
                var ret = new Dictionary<TKey, TValue>(n);
                for (int i = 0; i < n; i++)
                {
                    TKey key;
                    do
                    {
                        key = gen_key(random);
                    } while (ret.ContainsKey(key));
                    ret.Add(key, gen_value(random));
                }
                return ret;
            };
        }

        public static RandomFunc<Dictionary<TKey, List<TValue>>>
          RandomMultiMap<TKey, TValue>(RandomFunc<TKey> gen_key,
                                  RandomFunc<TValue> gen_value)
        {
            return (Random random) =>
            {
                int n = RandomUInt16(random) & 63;
                var ret = new Dictionary<TKey, List<TValue>>(n);
                for (ushort i = 0; i < n; i++)
                {
                    var tmp = new List<TValue>();

                    do
                    {
                        tmp.Add(gen_value(random));
                    } while (RandomBoolean(random));

                    TKey key;

                    do
                    {
                        key = gen_key(random);
                    } while (ret.ContainsKey(key));

                    ret.Add(key, tmp);
                }
                return ret;
            };
        }

        public static OcaBaseDataType RandomOcaBaseDataType(Random random)
        {
            return (OcaBaseDataType)Enum.ToObject(typeof(OcaBaseDataType), random.Next((int)OcaBaseDataType._Min, (int)OcaBaseDataType._Max));
        }
        public static OcaClassAuthorityID RandomOcaClassAuthorityID(Random random)
        {
            System.UInt16 Sentinel = TestHelpers.RandomUInt16(random);
            System.Byte Reserved = TestHelpers.RandomUInt8(random);
            byte[/* 3 */] OrganizationID = TestHelpers.RandomBlobFixedLen(3)(random);
            return new OcaClassAuthorityID(Sentinel, Reserved, OrganizationID);
        }
        public static OcaComponent RandomOcaComponent(Random random)
        {
            return (OcaComponent)Enum.ToObject(typeof(OcaComponent), random.Next((int)OcaComponent._Min, (int)OcaComponent._Max));
        }
        public static OcaVersion RandomOcaVersion(Random random)
        {
            System.UInt32 Major = TestHelpers.RandomUInt32(random);
            System.UInt32 Minor = TestHelpers.RandomUInt32(random);
            System.UInt32 Build = TestHelpers.RandomUInt32(random);
            OcaComponent Component = TestHelpers.RandomOcaComponent(random);
            return new OcaVersion(Major, Minor, Build, Component);
        }
        public static OcaClassIdentification RandomOcaClassIdentification(Random random)
        {
            System.UInt16[] ClassID = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
            System.UInt16 ClassVersion = TestHelpers.RandomUInt16(random);
            return new OcaClassIdentification(ClassID, ClassVersion);
        }
        public static OcaOPath RandomOcaOPath(Random random)
        {
            System.Byte[] HostID = TestHelpers.RandomBlob(random);
            System.UInt32 ONo = TestHelpers.RandomUInt32(random);
            return new OcaOPath(HostID, ONo);
        }
        public static OcaObjectIdentification RandomOcaObjectIdentification(Random random)
        {
            System.UInt32 ONo = TestHelpers.RandomUInt32(random);
            OcaClassIdentification ClassIdentification = TestHelpers.RandomOcaClassIdentification(random);
            return new OcaObjectIdentification(ONo, ClassIdentification);
        }
        public static OcaMethodID RandomOcaMethodID(Random random)
        {
            System.UInt16 DefLevel = TestHelpers.RandomUInt16(random);
            System.UInt16 MethodIndex = TestHelpers.RandomUInt16(random);
            return new OcaMethodID(DefLevel, MethodIndex);
        }
        public static OcaPropertyID RandomOcaPropertyID(Random random)
        {
            System.UInt16 DefLevel = TestHelpers.RandomUInt16(random);
            System.UInt16 PropertyIndex = TestHelpers.RandomUInt16(random);
            return new OcaPropertyID(DefLevel, PropertyIndex);
        }
        public static OcaEventID RandomOcaEventID(Random random)
        {
            System.UInt16 DefLevel = TestHelpers.RandomUInt16(random);
            System.UInt16 EventIndex = TestHelpers.RandomUInt16(random);
            return new OcaEventID(DefLevel, EventIndex);
        }
        public static OcaPropertyDescriptor RandomOcaPropertyDescriptor(Random random)
        {
            OcaPropertyID PropertyID = TestHelpers.RandomOcaPropertyID(random);
            OcaBaseDataType BaseDataType = TestHelpers.RandomOcaBaseDataType(random);
            OcaMethodID GetterMethodID = TestHelpers.RandomOcaMethodID(random);
            OcaMethodID SetterMethodID = TestHelpers.RandomOcaMethodID(random);
            return new OcaPropertyDescriptor(PropertyID, BaseDataType, GetterMethodID, SetterMethodID);
        }
        public static OcaProperty RandomOcaProperty(Random random)
        {
            System.UInt32 ONo = TestHelpers.RandomUInt32(random);
            OcaPropertyDescriptor Descriptor = TestHelpers.RandomOcaPropertyDescriptor(random);
            return new OcaProperty(ONo, Descriptor);
        }
        public static OcaStatus RandomOcaStatus(Random random)
        {
            return (OcaStatus)Enum.ToObject(typeof(OcaStatus), random.Next((int)OcaStatus._Min, (int)OcaStatus._Max));
        }
        public static OcaGlobalTypeIdentifier RandomOcaGlobalTypeIdentifier(Random random)
        {
            byte[/* 3 */] Authority = TestHelpers.RandomBlobFixedLen(3)(random);
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            return new OcaGlobalTypeIdentifier(Authority, ID);
        }
        public static OcaStringComparisonType RandomOcaStringComparisonType(Random random)
        {
            return (OcaStringComparisonType)Enum.ToObject(typeof(OcaStringComparisonType), random.Next((int)OcaStringComparisonType._Min, (int)OcaStringComparisonType._Max));
        }
        public static OcaPositionCoordinateSystem RandomOcaPositionCoordinateSystem(Random random)
        {
            return (OcaPositionCoordinateSystem)Enum.ToObject(typeof(OcaPositionCoordinateSystem), random.Next((int)OcaPositionCoordinateSystem._Min, (int)OcaPositionCoordinateSystem._Max));
        }
        public static OcaPositionDescriptor RandomOcaPositionDescriptor(Random random)
        {
            OcaPositionCoordinateSystem CoordinateSystem = TestHelpers.RandomOcaPositionCoordinateSystem(random);
            OcaBitSet16 FieldFlags = TestHelpers.RandomBitSet16<OcaBitSet16>(random);
            System.Single[] Values = TestHelpers.RandomArrayFixedLen<System.Single>(6, TestHelpers.RandomSingle)(random);
            return new OcaPositionDescriptor(CoordinateSystem, FieldFlags, Values);
        }
        public static OcaManagerDescriptor RandomOcaManagerDescriptor(Random random)
        {
            System.UInt32 ObjectNumber = TestHelpers.RandomUInt32(random);
            System.String Name = TestHelpers.RandomString(random);
            System.UInt16[] ClassID = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
            System.UInt16 ClassVersion = TestHelpers.RandomUInt16(random);
            return new OcaManagerDescriptor(ObjectNumber, Name, ClassID, ClassVersion);
        }
        public static OcaDeviceState RandomOcaDeviceState(Random random)
        {
            return new OcaDeviceState(RandomUInt16(random));
        }
        public static OcaModelGUID RandomOcaModelGUID(Random random)
        {
            byte[/* 1 */] Reserved = TestHelpers.RandomBlobFixedLen(1)(random);
            byte[/* 3 */] MfrCode = TestHelpers.RandomBlobFixedLen(3)(random);
            byte[/* 4 */] ModelCode = TestHelpers.RandomBlobFixedLen(4)(random);
            return new OcaModelGUID(Reserved, MfrCode, ModelCode);
        }
        public static OcaModelDescription RandomOcaModelDescription(Random random)
        {
            System.String Manufacturer = TestHelpers.RandomString(random);
            System.String Name = TestHelpers.RandomString(random);
            System.String Version = TestHelpers.RandomString(random);
            return new OcaModelDescription(Manufacturer, Name, Version);
        }
        public static OcaResetCause RandomOcaResetCause(Random random)
        {
            return (OcaResetCause)Enum.ToObject(typeof(OcaResetCause), random.Next((int)OcaResetCause._Min, (int)OcaResetCause._Max));
        }
        public static OcaPowerState RandomOcaPowerState(Random random)
        {
            return (OcaPowerState)Enum.ToObject(typeof(OcaPowerState), random.Next((int)OcaPowerState._Min, (int)OcaPowerState._Max));
        }
        public static OcaEvent RandomOcaEvent(Random random)
        {
            System.UInt32 EmitterONo = TestHelpers.RandomUInt32(random);
            OcaEventID EventID = TestHelpers.RandomOcaEventID(random);
            return new OcaEvent(EmitterONo, EventID);
        }
        public static OcaMethod RandomOcaMethod(Random random)
        {
            System.UInt32 ONo = TestHelpers.RandomUInt32(random);
            OcaMethodID MethodID = TestHelpers.RandomOcaMethodID(random);
            return new OcaMethod(ONo, MethodID);
        }
        public static OcaPropertyChangeType RandomOcaPropertyChangeType(Random random)
        {
            return (OcaPropertyChangeType)Enum.ToObject(typeof(OcaPropertyChangeType), random.Next((int)OcaPropertyChangeType._Min, (int)OcaPropertyChangeType._Max));
        }
        public static OcaMediaConnectorElement RandomOcaMediaConnectorElement(Random random)
        {
            return new OcaMediaConnectorElement(RandomUInt16(random));
        }
        public static OcaMediaConnectorState RandomOcaMediaConnectorState(Random random)
        {
            return (OcaMediaConnectorState)Enum.ToObject(typeof(OcaMediaConnectorState), random.Next((int)OcaMediaConnectorState._Min, (int)OcaMediaConnectorState._Max));
        }
        public static OcaMediaConnectorStatus RandomOcaMediaConnectorStatus(Random random)
        {
            System.UInt16 ConnectorID = TestHelpers.RandomUInt16(random);
            OcaMediaConnectorState State = TestHelpers.RandomOcaMediaConnectorState(random);
            System.UInt16 ErrorCode = TestHelpers.RandomUInt16(random);
            return new OcaMediaConnectorStatus(ConnectorID, State, ErrorCode);
        }
        public static OcaTaskState RandomOcaTaskState(Random random)
        {
            return (OcaTaskState)Enum.ToObject(typeof(OcaTaskState), random.Next((int)OcaTaskState._Min, (int)OcaTaskState._Max));
        }
        public static OcaTaskStatus RandomOcaTaskStatus(Random random)
        {
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            OcaTaskState State = TestHelpers.RandomOcaTaskState(random);
            System.UInt16 ErrorCode = TestHelpers.RandomUInt16(random);
            return new OcaTaskStatus(ID, State, ErrorCode);
        }
        public static OcaLibVolIdentifier RandomOcaLibVolIdentifier(Random random)
        {
            System.UInt32 Library = TestHelpers.RandomUInt32(random);
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            return new OcaLibVolIdentifier(Library, ID);
        }
        public static OcaPortMode RandomOcaPortMode(Random random)
        {
            return (OcaPortMode)Enum.ToObject(typeof(OcaPortMode), random.Next((int)OcaPortMode._Min, (int)OcaPortMode._Max));
        }
        public static OcaPortID RandomOcaPortID(Random random)
        {
            OcaPortMode Mode = TestHelpers.RandomOcaPortMode(random);
            System.UInt16 Index = TestHelpers.RandomUInt16(random);
            return new OcaPortID(Mode, Index);
        }
        public static OcaMediaStreamCastMode RandomOcaMediaStreamCastMode(Random random)
        {
            return (OcaMediaStreamCastMode)Enum.ToObject(typeof(OcaMediaStreamCastMode), random.Next((int)OcaMediaStreamCastMode._Min, (int)OcaMediaStreamCastMode._Max));
        }
        public static OcaMediaConnection RandomOcaMediaConnection(Random random)
        {
            System.Boolean Secure = TestHelpers.RandomBoolean(random);
            System.Byte[] StreamParameters = TestHelpers.RandomBlob(random);
            OcaMediaStreamCastMode StreamCastMode = TestHelpers.RandomOcaMediaStreamCastMode(random);
            System.UInt16 StreamChannelCount = TestHelpers.RandomUInt16(random);
            return new OcaMediaConnection(Secure, StreamParameters, StreamCastMode, StreamChannelCount);
        }
        public static OcaMediaCoding RandomOcaMediaCoding(Random random)
        {
            System.UInt16 CodingSchemeID = TestHelpers.RandomUInt16(random);
            System.String CodecParameters = TestHelpers.RandomString(random);
            System.UInt32 ClockONo = TestHelpers.RandomUInt32(random);
            return new OcaMediaCoding(CodingSchemeID, CodecParameters, ClockONo);
        }
        public static OcaMediaSourceConnector RandomOcaMediaSourceConnector(Random random)
        {
            System.UInt16 IDInternal = TestHelpers.RandomUInt16(random);
            System.String IDExternal = TestHelpers.RandomString(random);
            OcaMediaConnection Connection = TestHelpers.RandomOcaMediaConnection(random);
            OcaMediaCoding[] AvailableCodings = TestHelpers.RandomArray<OcaMediaCoding>(TestHelpers.RandomOcaMediaCoding)(random);
            System.UInt16 PinCount = TestHelpers.RandomUInt16(random);
            Dictionary<System.UInt16, OcaPortID> ChannelPinMap = TestHelpers.RandomMap<System.UInt16, OcaPortID>(TestHelpers.RandomUInt16, TestHelpers.RandomOcaPortID)(random);
            System.Single AlignmentLevel = TestHelpers.RandomSingle(random);
            OcaMediaCoding CurrentCoding = TestHelpers.RandomOcaMediaCoding(random);
            return new OcaMediaSourceConnector(IDInternal, IDExternal, Connection, AvailableCodings, PinCount, ChannelPinMap, AlignmentLevel, CurrentCoding);
        }
        public static OcaMediaSinkConnector RandomOcaMediaSinkConnector(Random random)
        {
            System.UInt16 IDInternal = TestHelpers.RandomUInt16(random);
            System.String IDExternal = TestHelpers.RandomString(random);
            OcaMediaConnection Connection = TestHelpers.RandomOcaMediaConnection(random);
            OcaMediaCoding[] AvailableCodings = TestHelpers.RandomArray<OcaMediaCoding>(TestHelpers.RandomOcaMediaCoding)(random);
            System.UInt16 PinCount = TestHelpers.RandomUInt16(random);
            Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap = TestHelpers.RandomMultiMap<System.UInt16, OcaPortID>(TestHelpers.RandomUInt16, TestHelpers.RandomOcaPortID)(random);
            System.Single AlignmentLevel = TestHelpers.RandomSingle(random);
            System.Single AlignmentGain = TestHelpers.RandomSingle(random);
            OcaMediaCoding CurrentCoding = TestHelpers.RandomOcaMediaCoding(random);
            return new OcaMediaSinkConnector(IDInternal, IDExternal, Connection, AvailableCodings, PinCount, ChannelPinMap, AlignmentLevel, AlignmentGain, CurrentCoding);
        }
        public static OcaGrouperStatusChangeType RandomOcaGrouperStatusChangeType(Random random)
        {
            return (OcaGrouperStatusChangeType)Enum.ToObject(typeof(OcaGrouperStatusChangeType), random.Next((int)OcaGrouperStatusChangeType._Min, (int)OcaGrouperStatusChangeType._Max));
        }
        public static OcaNotificationDeliveryMode RandomOcaNotificationDeliveryMode(Random random)
        {
            return (OcaNotificationDeliveryMode)Enum.ToObject(typeof(OcaNotificationDeliveryMode), random.Next((int)OcaNotificationDeliveryMode._Min, (int)OcaNotificationDeliveryMode._Max));
        }
        public static OcaSubscriptionManagerState RandomOcaSubscriptionManagerState(Random random)
        {
            return (OcaSubscriptionManagerState)Enum.ToObject(typeof(OcaSubscriptionManagerState), random.Next((int)OcaSubscriptionManagerState._Min, (int)OcaSubscriptionManagerState._Max));
        }
        public static OcaDBr RandomOcaDBr(Random random)
        {
            System.Single Value = TestHelpers.RandomSingle(random);
            System.Single Ref = TestHelpers.RandomSingle(random);
            return new OcaDBr(Value, Ref);
        }
        public static OcaImpedance RandomOcaImpedance(Random random)
        {
            System.Single Magnitude = TestHelpers.RandomSingle(random);
            System.Single Phase = TestHelpers.RandomSingle(random);
            return new OcaImpedance(Magnitude, Phase);
        }
        public static OcaMuteState RandomOcaMuteState(Random random)
        {
            return (OcaMuteState)Enum.ToObject(typeof(OcaMuteState), random.Next((int)OcaMuteState._Min, (int)OcaMuteState._Max));
        }
        public static OcaPolarityState RandomOcaPolarityState(Random random)
        {
            return (OcaPolarityState)Enum.ToObject(typeof(OcaPolarityState), random.Next((int)OcaPolarityState._Min, (int)OcaPolarityState._Max));
        }
        public static OcaDelayUnit RandomOcaDelayUnit(Random random)
        {
            return (OcaDelayUnit)Enum.ToObject(typeof(OcaDelayUnit), random.Next((int)OcaDelayUnit._Min, (int)OcaDelayUnit._Max));
        }
        public static OcaDelayValue RandomOcaDelayValue(Random random)
        {
            System.Single DelayValue = TestHelpers.RandomSingle(random);
            OcaDelayUnit DelayUnit = TestHelpers.RandomOcaDelayUnit(random);
            return new OcaDelayValue(DelayValue, DelayUnit);
        }
        public static OcaTransferFunction RandomOcaTransferFunction(Random random)
        {
            System.Single[] Frequency = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
            System.Single[] Amplitude = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
            System.Single[] Phase = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
            return new OcaTransferFunction(Frequency, Amplitude, Phase);
        }
        public static OcaClassicalFilterShape RandomOcaClassicalFilterShape(Random random)
        {
            return (OcaClassicalFilterShape)Enum.ToObject(typeof(OcaClassicalFilterShape), random.Next((int)OcaClassicalFilterShape._Min, (int)OcaClassicalFilterShape._Max));
        }
        public static OcaFilterPassband RandomOcaFilterPassband(Random random)
        {
            return (OcaFilterPassband)Enum.ToObject(typeof(OcaFilterPassband), random.Next((int)OcaFilterPassband._Min, (int)OcaFilterPassband._Max));
        }
        public static OcaParametricEQShape RandomOcaParametricEQShape(Random random)
        {
            return (OcaParametricEQShape)Enum.ToObject(typeof(OcaParametricEQShape), random.Next((int)OcaParametricEQShape._Min, (int)OcaParametricEQShape._Max));
        }
        public static OcaDynamicsFunction RandomOcaDynamicsFunction(Random random)
        {
            return (OcaDynamicsFunction)Enum.ToObject(typeof(OcaDynamicsFunction), random.Next((int)OcaDynamicsFunction._Min, (int)OcaDynamicsFunction._Max));
        }
        public static OcaPilotToneDetectorSpec RandomOcaPilotToneDetectorSpec(Random random)
        {
            OcaDBr Threshold = TestHelpers.RandomOcaDBr(random);
            System.Single Frequency = TestHelpers.RandomSingle(random);
            System.UInt32 PollInterval = TestHelpers.RandomUInt32(random);
            return new OcaPilotToneDetectorSpec(Threshold, Frequency, PollInterval);
        }
        public static OcaWaveformType RandomOcaWaveformType(Random random)
        {
            return (OcaWaveformType)Enum.ToObject(typeof(OcaWaveformType), random.Next((int)OcaWaveformType._Min, (int)OcaWaveformType._Max));
        }
        public static OcaSweepType RandomOcaSweepType(Random random)
        {
            return (OcaSweepType)Enum.ToObject(typeof(OcaSweepType), random.Next((int)OcaSweepType._Min, (int)OcaSweepType._Max));
        }
        public static OcaUnitOfMeasure RandomOcaUnitOfMeasure(Random random)
        {
            return (OcaUnitOfMeasure)Enum.ToObject(typeof(OcaUnitOfMeasure), random.Next((int)OcaUnitOfMeasure._Min, (int)OcaUnitOfMeasure._Max));
        }
        public static OcaPresentationUnit RandomOcaPresentationUnit(Random random)
        {
            return (OcaPresentationUnit)Enum.ToObject(typeof(OcaPresentationUnit), random.Next((int)OcaPresentationUnit._Min, (int)OcaPresentationUnit._Max));
        }
        public static OcaLevelDetectionLaw RandomOcaLevelDetectionLaw(Random random)
        {
            return (OcaLevelDetectionLaw)Enum.ToObject(typeof(OcaLevelDetectionLaw), random.Next((int)OcaLevelDetectionLaw._Min, (int)OcaLevelDetectionLaw._Max));
        }
        public static OcaSensorReadingState RandomOcaSensorReadingState(Random random)
        {
            return (OcaSensorReadingState)Enum.ToObject(typeof(OcaSensorReadingState), random.Next((int)OcaSensorReadingState._Min, (int)OcaSensorReadingState._Max));
        }
        public static OcaLevelMeterLaw RandomOcaLevelMeterLaw(Random random)
        {
            return (OcaLevelMeterLaw)Enum.ToObject(typeof(OcaLevelMeterLaw), random.Next((int)OcaLevelMeterLaw._Min, (int)OcaLevelMeterLaw._Max));
        }
        public static OcaBlockMember RandomOcaBlockMember(Random random)
        {
            OcaObjectIdentification MemberObjectIdentification = TestHelpers.RandomOcaObjectIdentification(random);
            System.UInt32 ContainerObjectNumber = TestHelpers.RandomUInt32(random);
            return new OcaBlockMember(MemberObjectIdentification, ContainerObjectNumber);
        }
        public static OcaPort RandomOcaPort(Random random)
        {
            System.UInt32 Owner = TestHelpers.RandomUInt32(random);
            OcaPortID ID = TestHelpers.RandomOcaPortID(random);
            System.String Name = TestHelpers.RandomString(random);
            return new OcaPort(Owner, ID, Name);
        }
        public static OcaSignalPath RandomOcaSignalPath(Random random)
        {
            OcaPort SourcePort = TestHelpers.RandomOcaPort(random);
            OcaPort SinkPort = TestHelpers.RandomOcaPort(random);
            return new OcaSignalPath(SourcePort, SinkPort);
        }
        public static OcaProtoObjectIdentification RandomOcaProtoObjectIdentification(Random random)
        {
            System.UInt32 POno = TestHelpers.RandomUInt32(random);
            OcaClassIdentification ClassIdentification = TestHelpers.RandomOcaClassIdentification(random);
            return new OcaProtoObjectIdentification(POno, ClassIdentification);
        }
        public static OcaProtoPortID RandomOcaProtoPortID(Random random)
        {
            OcaPortMode Mode = TestHelpers.RandomOcaPortMode(random);
            System.UInt16 Index = TestHelpers.RandomUInt16(random);
            return new OcaProtoPortID(Mode, Index);
        }
        public static OcaProtoPort RandomOcaProtoPort(Random random)
        {
            System.UInt32 Owner = TestHelpers.RandomUInt32(random);
            OcaProtoPortID ProtoID = TestHelpers.RandomOcaProtoPortID(random);
            System.String Name = TestHelpers.RandomString(random);
            return new OcaProtoPort(Owner, ProtoID, Name);
        }
        public static OcaProtoSignalPath RandomOcaProtoSignalPath(Random random)
        {
            OcaProtoPort SourceProtoPort = TestHelpers.RandomOcaProtoPort(random);
            OcaProtoPort SinkProtoPort = TestHelpers.RandomOcaProtoPort(random);
            return new OcaProtoSignalPath(SourceProtoPort, SinkProtoPort);
        }
        public static OcaObjectSearchResult RandomOcaObjectSearchResult(Random random)
        {
            System.UInt32 ONo = TestHelpers.RandomUInt32(random);
            OcaClassIdentification ClassIdentification = TestHelpers.RandomOcaClassIdentification(random);
            System.UInt32[] ContainerPath = TestHelpers.RandomArray<System.UInt32>(TestHelpers.RandomUInt32)(random);
            System.String Role = TestHelpers.RandomString(random);
            System.String Label = TestHelpers.RandomString(random);
            return new OcaObjectSearchResult(ONo, ClassIdentification, ContainerPath, Role, Label);
        }
        public static OcaObjectSearchResultFlags RandomOcaObjectSearchResultFlags(Random random)
        {
            return new OcaObjectSearchResultFlags(RandomUInt16(random));
        }
        public static OcaGrouperGroup RandomOcaGrouperGroup(Random random)
        {
            System.UInt16 Index = TestHelpers.RandomUInt16(random);
            System.String Name = TestHelpers.RandomString(random);
            System.UInt32 ProxyONo = TestHelpers.RandomUInt32(random);
            return new OcaGrouperGroup(Index, Name, ProxyONo);
        }
        public static OcaGrouperCitizen RandomOcaGrouperCitizen(Random random)
        {
            System.UInt16 Index = TestHelpers.RandomUInt16(random);
            OcaOPath ObjectPath = TestHelpers.RandomOcaOPath(random);
            System.Boolean Online = TestHelpers.RandomBoolean(random);
            return new OcaGrouperCitizen(Index, ObjectPath, Online);
        }
        public static OcaGrouperEnrollment RandomOcaGrouperEnrollment(Random random)
        {
            System.UInt16 GroupIndex = TestHelpers.RandomUInt16(random);
            System.UInt16 CitizenIndex = TestHelpers.RandomUInt16(random);
            return new OcaGrouperEnrollment(GroupIndex, CitizenIndex);
        }
        public static OcaGrouperMode RandomOcaGrouperMode(Random random)
        {
            return (OcaGrouperMode)Enum.ToObject(typeof(OcaGrouperMode), random.Next((int)OcaGrouperMode._Min, (int)OcaGrouperMode._Max));
        }
        public static OcaObserverState RandomOcaObserverState(Random random)
        {
            return (OcaObserverState)Enum.ToObject(typeof(OcaObserverState), random.Next((int)OcaObserverState._Min, (int)OcaObserverState._Max));
        }
        public static OcaRelationalOperator RandomOcaRelationalOperator(Random random)
        {
            return (OcaRelationalOperator)Enum.ToObject(typeof(OcaRelationalOperator), random.Next((int)OcaRelationalOperator._Min, (int)OcaRelationalOperator._Max));
        }
        public static OcaPowerSupplyType RandomOcaPowerSupplyType(Random random)
        {
            return (OcaPowerSupplyType)Enum.ToObject(typeof(OcaPowerSupplyType), random.Next((int)OcaPowerSupplyType._Min, (int)OcaPowerSupplyType._Max));
        }
        public static OcaPowerSupplyLocation RandomOcaPowerSupplyLocation(Random random)
        {
            return (OcaPowerSupplyLocation)Enum.ToObject(typeof(OcaPowerSupplyLocation), random.Next((int)OcaPowerSupplyLocation._Min, (int)OcaPowerSupplyLocation._Max));
        }
        public static OcaPowerSupplyState RandomOcaPowerSupplyState(Random random)
        {
            return (OcaPowerSupplyState)Enum.ToObject(typeof(OcaPowerSupplyState), random.Next((int)OcaPowerSupplyState._Min, (int)OcaPowerSupplyState._Max));
        }
        public static OcaRamperCommand RandomOcaRamperCommand(Random random)
        {
            return (OcaRamperCommand)Enum.ToObject(typeof(OcaRamperCommand), random.Next((int)OcaRamperCommand._Min, (int)OcaRamperCommand._Max));
        }
        public static OcaRamperState RandomOcaRamperState(Random random)
        {
            return (OcaRamperState)Enum.ToObject(typeof(OcaRamperState), random.Next((int)OcaRamperState._Min, (int)OcaRamperState._Max));
        }
        public static OcaTimeMode RandomOcaTimeMode(Random random)
        {
            return (OcaTimeMode)Enum.ToObject(typeof(OcaTimeMode), random.Next((int)OcaTimeMode._Min, (int)OcaTimeMode._Max));
        }
        public static OcaTimePTP RandomOcaTimePTP(Random random)
        {
            System.Boolean Negative = TestHelpers.RandomBoolean(random);
            System.UInt64 Seconds = TestHelpers.RandomUInt64(random);
            System.UInt32 Nanoseconds = TestHelpers.RandomUInt32(random);
            return new OcaTimePTP(Negative, Seconds, Nanoseconds);
        }
        public static OcaTask RandomOcaTask(Random random)
        {
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            System.String Label = TestHelpers.RandomString(random);
            OcaLibVolIdentifier ProgramID = TestHelpers.RandomOcaLibVolIdentifier(random);
            System.UInt16 GroupID = TestHelpers.RandomUInt16(random);
            OcaTimeMode TimeMode = TestHelpers.RandomOcaTimeMode(random);
            System.UInt32 TimeSourceONo = TestHelpers.RandomUInt32(random);
            OcaTimePTP StartTime = TestHelpers.RandomOcaTimePTP(random);
            OcaTimePTP Duration = TestHelpers.RandomOcaTimePTP(random);
            System.Byte[] ApplicationSpecificParameters = TestHelpers.RandomBlob(random);
            return new OcaTask(ID, Label, ProgramID, GroupID, TimeMode, TimeSourceONo, StartTime, Duration, ApplicationSpecificParameters);
        }
        public static OcaTaskCommand RandomOcaTaskCommand(Random random)
        {
            return (OcaTaskCommand)Enum.ToObject(typeof(OcaTaskCommand), random.Next((int)OcaTaskCommand._Min, (int)OcaTaskCommand._Max));
        }
        public static OcaTaskManagerState RandomOcaTaskManagerState(Random random)
        {
            return (OcaTaskManagerState)Enum.ToObject(typeof(OcaTaskManagerState), random.Next((int)OcaTaskManagerState._Min, (int)OcaTaskManagerState._Max));
        }
        public static OcaRamperInterpolationLaw RandomOcaRamperInterpolationLaw(Random random)
        {
            return (OcaRamperInterpolationLaw)Enum.ToObject(typeof(OcaRamperInterpolationLaw), random.Next((int)OcaRamperInterpolationLaw._Min, (int)OcaRamperInterpolationLaw._Max));
        }
        public static OcaLibVolStandardTypeID RandomOcaLibVolStandardTypeID(Random random)
        {
            return (OcaLibVolStandardTypeID)Enum.ToObject(typeof(OcaLibVolStandardTypeID), random.Next((int)OcaLibVolStandardTypeID._Min, (int)OcaLibVolStandardTypeID._Max));
        }
        public static OcaLibVolType RandomOcaLibVolType(Random random)
        {
            byte[/* 3 */] Authority = TestHelpers.RandomBlobFixedLen(3)(random);
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            return new OcaLibVolType(Authority, ID);
        }
        public static OcaLibraryIdentifier RandomOcaLibraryIdentifier(Random random)
        {
            OcaLibVolType Type = TestHelpers.RandomOcaLibVolType(random);
            System.UInt32 ONo = TestHelpers.RandomUInt32(random);
            return new OcaLibraryIdentifier(Type, ONo);
        }
        public static OcaLibAccess RandomOcaLibAccess(Random random)
        {
            return (OcaLibAccess)Enum.ToObject(typeof(OcaLibAccess), random.Next((int)OcaLibAccess._Min, (int)OcaLibAccess._Max));
        }
        public static OcaLibVolMetadata RandomOcaLibVolMetadata(Random random)
        {
            System.String Name = TestHelpers.RandomString(random);
            OcaLibVolType VolType = TestHelpers.RandomOcaLibVolType(random);
            OcaLibAccess Access = TestHelpers.RandomOcaLibAccess(random);
            System.UInt32 Version = TestHelpers.RandomUInt32(random);
            System.String Creator = TestHelpers.RandomString(random);
            OcaTimePTP UpDate = TestHelpers.RandomOcaTimePTP(random);
            return new OcaLibVolMetadata(Name, VolType, Access, Version, Creator, UpDate);
        }
        public static OcaLibVol RandomOcaLibVol(Random random)
        {
            OcaLibVolMetadata Metadata = TestHelpers.RandomOcaLibVolMetadata(random);
            System.Byte[] Data = TestHelpers.RandomBlob(random);
            return new OcaLibVol(Metadata, Data);
        }
        public static OcaLibVolData_ParamSet RandomOcaLibVolData_ParamSet(Random random)
        {
            System.UInt32 TargetBlockType = TestHelpers.RandomUInt32(random);
            System.Byte[] ParData = TestHelpers.RandomBlob(random);
            return new OcaLibVolData_ParamSet(TargetBlockType, ParData);
        }
        public static OcaLibParamSetAssignment RandomOcaLibParamSetAssignment(Random random)
        {
            OcaLibVolIdentifier ParamSetIdentifier = TestHelpers.RandomOcaLibVolIdentifier(random);
            System.UInt32 TargetBlockONo = TestHelpers.RandomUInt32(random);
            return new OcaLibParamSetAssignment(ParamSetIdentifier, TargetBlockONo);
        }
        public static OcaNetworkLinkType RandomOcaNetworkLinkType(Random random)
        {
            return (OcaNetworkLinkType)Enum.ToObject(typeof(OcaNetworkLinkType), random.Next((int)OcaNetworkLinkType._Min, (int)OcaNetworkLinkType._Max));
        }
        public static OcaNetworkSystemInterfaceDescriptor RandomOcaNetworkSystemInterfaceDescriptor(Random random)
        {
            System.Byte[] SystemInterfaceParameters = TestHelpers.RandomBlob(random);
            System.Byte[] MyNetworkAddress = TestHelpers.RandomBlob(random);
            return new OcaNetworkSystemInterfaceDescriptor(SystemInterfaceParameters, MyNetworkAddress);
        }
        public static OcaApplicationNetworkState RandomOcaApplicationNetworkState(Random random)
        {
            return (OcaApplicationNetworkState)Enum.ToObject(typeof(OcaApplicationNetworkState), random.Next((int)OcaApplicationNetworkState._Min, (int)OcaApplicationNetworkState._Max));
        }
        public static OcaApplicationNetworkCommand RandomOcaApplicationNetworkCommand(Random random)
        {
            return (OcaApplicationNetworkCommand)Enum.ToObject(typeof(OcaApplicationNetworkCommand), random.Next((int)OcaApplicationNetworkCommand._Min, (int)OcaApplicationNetworkCommand._Max));
        }
        public static OcaNetworkMediaProtocol RandomOcaNetworkMediaProtocol(Random random)
        {
            return (OcaNetworkMediaProtocol)Enum.ToObject(typeof(OcaNetworkMediaProtocol), random.Next((int)OcaNetworkMediaProtocol._Min, (int)OcaNetworkMediaProtocol._Max));
        }
        public static OcaNetworkControlProtocol RandomOcaNetworkControlProtocol(Random random)
        {
            return (OcaNetworkControlProtocol)Enum.ToObject(typeof(OcaNetworkControlProtocol), random.Next((int)OcaNetworkControlProtocol._Min, (int)OcaNetworkControlProtocol._Max));
        }
        public static OcaMediaConnectorCommand RandomOcaMediaConnectorCommand(Random random)
        {
            return (OcaMediaConnectorCommand)Enum.ToObject(typeof(OcaMediaConnectorCommand), random.Next((int)OcaMediaConnectorCommand._Min, (int)OcaMediaConnectorCommand._Max));
        }
        public static OcaMediaClockAvailability RandomOcaMediaClockAvailability(Random random)
        {
            return (OcaMediaClockAvailability)Enum.ToObject(typeof(OcaMediaClockAvailability), random.Next((int)OcaMediaClockAvailability._Min, (int)OcaMediaClockAvailability._Max));
        }
        public static OcaMediaClockRate RandomOcaMediaClockRate(Random random)
        {
            System.Single NominalRate = TestHelpers.RandomSingle(random);
            System.Single PullRange = TestHelpers.RandomSingle(random);
            System.Single Accuracy = TestHelpers.RandomSingle(random);
            System.Single JitterMax = TestHelpers.RandomSingle(random);
            return new OcaMediaClockRate(NominalRate, PullRange, Accuracy, JitterMax);
        }
        public static OcaTimeReferenceType RandomOcaTimeReferenceType(Random random)
        {
            return (OcaTimeReferenceType)Enum.ToObject(typeof(OcaTimeReferenceType), random.Next((int)OcaTimeReferenceType._Min, (int)OcaTimeReferenceType._Max));
        }
        public static OcaTimeProtocol RandomOcaTimeProtocol(Random random)
        {
            return (OcaTimeProtocol)Enum.ToObject(typeof(OcaTimeProtocol), random.Next((int)OcaTimeProtocol._Min, (int)OcaTimeProtocol._Max));
        }
        public static OcaTimeSourceAvailability RandomOcaTimeSourceAvailability(Random random)
        {
            return (OcaTimeSourceAvailability)Enum.ToObject(typeof(OcaTimeSourceAvailability), random.Next((int)OcaTimeSourceAvailability._Min, (int)OcaTimeSourceAvailability._Max));
        }
        public static OcaTimeSourceSyncStatus RandomOcaTimeSourceSyncStatus(Random random)
        {
            return (OcaTimeSourceSyncStatus)Enum.ToObject(typeof(OcaTimeSourceSyncStatus), random.Next((int)OcaTimeSourceSyncStatus._Min, (int)OcaTimeSourceSyncStatus._Max));
        }
        public static OcaNetworkSystemInterfaceID RandomOcaNetworkSystemInterfaceID(Random random)
        {
            System.Byte[] SystemInterfaceHandle = TestHelpers.RandomBlob(random);
            System.Byte[] MyNetworkAddress = TestHelpers.RandomBlob(random);
            return new OcaNetworkSystemInterfaceID(SystemInterfaceHandle, MyNetworkAddress);
        }
        public static OcaNetworkStatistics RandomOcaNetworkStatistics(Random random)
        {
            System.UInt32 rxPacketErrors = TestHelpers.RandomUInt32(random);
            System.UInt32 txPacketErrors = TestHelpers.RandomUInt32(random);
            return new OcaNetworkStatistics(rxPacketErrors, txPacketErrors);
        }
        public static OcaStreamConnectorIdentification RandomOcaStreamConnectorIdentification(Random random)
        {
            System.Byte[] HostID = TestHelpers.RandomBlob(random);
            System.Byte[] NetworkAddress = TestHelpers.RandomBlob(random);
            System.Byte[] NodeID = TestHelpers.RandomBlob(random);
            System.Byte[] StreamConnectorID = TestHelpers.RandomBlob(random);
            return new OcaStreamConnectorIdentification(HostID, NetworkAddress, NodeID, StreamConnectorID);
        }
        public static OcaStreamType RandomOcaStreamType(Random random)
        {
            return (OcaStreamType)Enum.ToObject(typeof(OcaStreamType), random.Next((int)OcaStreamType._Min, (int)OcaStreamType._Max));
        }
        public static OcaStreamStatus RandomOcaStreamStatus(Random random)
        {
            return (OcaStreamStatus)Enum.ToObject(typeof(OcaStreamStatus), random.Next((int)OcaStreamStatus._Min, (int)OcaStreamStatus._Max));
        }
        public static OcaStream RandomOcaStream(Random random)
        {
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
        public static OcaMediaClockLockState RandomOcaMediaClockLockState(Random random)
        {
            return (OcaMediaClockLockState)Enum.ToObject(typeof(OcaMediaClockLockState), random.Next((int)OcaMediaClockLockState._Min, (int)OcaMediaClockLockState._Max));
        }
        public static OcaMediaClockType RandomOcaMediaClockType(Random random)
        {
            return (OcaMediaClockType)Enum.ToObject(typeof(OcaMediaClockType), random.Next((int)OcaMediaClockType._Min, (int)OcaMediaClockType._Max));
        }
        public static OcaNetworkStatus RandomOcaNetworkStatus(Random random)
        {
            return (OcaNetworkStatus)Enum.ToObject(typeof(OcaNetworkStatus), random.Next((int)OcaNetworkStatus._Min, (int)OcaNetworkStatus._Max));
        }
        public static OcaStreamConnectorStatus RandomOcaStreamConnectorStatus(Random random)
        {
            return (OcaStreamConnectorStatus)Enum.ToObject(typeof(OcaStreamConnectorStatus), random.Next((int)OcaStreamConnectorStatus._Min, (int)OcaStreamConnectorStatus._Max));
        }
        public static OcaNetworkSignalChannelStatus RandomOcaNetworkSignalChannelStatus(Random random)
        {
            return (OcaNetworkSignalChannelStatus)Enum.ToObject(typeof(OcaNetworkSignalChannelStatus), random.Next((int)OcaNetworkSignalChannelStatus._Min, (int)OcaNetworkSignalChannelStatus._Max));
        }
        public static OcaNetworkMediaSourceOrSink RandomOcaNetworkMediaSourceOrSink(Random random)
        {
            return (OcaNetworkMediaSourceOrSink)Enum.ToObject(typeof(OcaNetworkMediaSourceOrSink), random.Next((int)OcaNetworkMediaSourceOrSink._Min, (int)OcaNetworkMediaSourceOrSink._Max));
        }
    }
}
