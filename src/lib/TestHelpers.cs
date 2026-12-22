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
    public static partial class TestHelpers
    {
        public static OcaBaseDataType RandomOcaBaseDataType(Random random)
        {
            var values = new OcaBaseDataType[] { OcaBaseDataType.None, OcaBaseDataType.OcaBoolean, OcaBaseDataType.OcaInt8, OcaBaseDataType.OcaInt16, OcaBaseDataType.OcaInt32, OcaBaseDataType.OcaInt64, OcaBaseDataType.OcaUint8, OcaBaseDataType.OcaUint16, OcaBaseDataType.OcaUint32, OcaBaseDataType.OcaUint64, OcaBaseDataType.OcaFloat32, OcaBaseDataType.OcaFloat64, OcaBaseDataType.OcaString, OcaBaseDataType.OcaBitstring, OcaBaseDataType.OcaBlob, OcaBaseDataType.OcaBlobFixedLen, OcaBaseDataType.OcaBit };
            return values[random.Next(values.Length)];
        }
        public static OcaDeviceGenericState RandomOcaDeviceGenericState(Random random)
        {
            var values = new OcaDeviceGenericState[] { OcaDeviceGenericState.NormalOperation, OcaDeviceGenericState.Initializaing, OcaDeviceGenericState.Updating, OcaDeviceGenericState.Fault, OcaDeviceGenericState.ExpansionBase };
            return values[random.Next(values.Length)];
        }
        public static OcaDeviceOperationalState RandomOcaDeviceOperationalState(Random random)
        {
            OcaDeviceGenericState Generic = TestHelpers.RandomOcaDeviceGenericState(random);
            System.Byte[] Details = TestHelpers.RandomBlob(random);
            return new OcaDeviceOperationalState(Generic, Details);
        }
        public static OcaComponent RandomOcaComponent(Random random)
        {
            var values = new OcaComponent[] { OcaComponent.BootLoader };
            return values[random.Next(values.Length)];
        }
        public static OcaVersion RandomOcaVersion(Random random)
        {
            System.UInt32 Major = TestHelpers.RandomUInt32(random);
            System.UInt32 Minor = TestHelpers.RandomUInt32(random);
            System.UInt32 Build = TestHelpers.RandomUInt32(random);
            OcaComponent Component = TestHelpers.RandomOcaComponent(random);
            return new OcaVersion(Major, Minor, Build, Component);
        }
        public static OcaExecutableType RandomOcaExecutableType(Random random)
        {
            var values = new OcaExecutableType[] { OcaExecutableType.Undefined, OcaExecutableType.Program, OcaExecutableType.Commandset };
            return values[random.Next(values.Length)];
        }
        public static OcaJobDisposition RandomOcaJobDisposition(Random random)
        {
            var values = new OcaJobDisposition[] { OcaJobDisposition.RunStarted, OcaJobDisposition.ItemDeleted, OcaJobDisposition.FailedToStart_TaskNotAvailable, OcaJobDisposition.FailedToStart_TaskNotCompatible, OcaJobDisposition.FailedToStart_ResourceUnavailable, OcaJobDisposition.FailedToStart_DeviceError };
            return values[random.Next(values.Length)];
        }
        public static OcaTime RandomOcaTime(Random random)
        {
            System.Boolean Negative = TestHelpers.RandomBoolean(random);
            System.UInt64 Seconds = TestHelpers.RandomUInt64(random);
            System.UInt32 Nanoseconds = TestHelpers.RandomUInt32(random);
            return new OcaTime(Negative, Seconds, Nanoseconds);
        }
        public static OcaWhenPhysicalAbsolute RandomOcaWhenPhysicalAbsolute(Random random)
        {
            System.UInt32 TimeRefONo = TestHelpers.RandomUInt32(random);
            OcaTime Value = TestHelpers.RandomOcaTime(random);
            return new OcaWhenPhysicalAbsolute(TimeRefONo, Value);
        }
        public static OcaWhenPhysicalRelative RandomOcaWhenPhysicalRelative(Random random)
        {
            System.UInt32 TimeRefONo = TestHelpers.RandomUInt32(random);
            OcaTime Value = TestHelpers.RandomOcaTime(random);
            return new OcaWhenPhysicalRelative(TimeRefONo, Value);
        }
        public static OcaJobQueueItem RandomOcaJobQueueItem(Random random)
        {
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            System.UInt32 ProgramONo = TestHelpers.RandomUInt32(random);
            OcaProgramRunMode RunMode = TestHelpers.RandomBitSet16<OcaProgramRunMode>(random);
            System.Byte[] RunParameters = TestHelpers.RandomBlob(random);
            OneOf.OneOf<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative> RunWhen = TestHelpers.RandomVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(TestHelpers.RandomOcaWhenPhysicalAbsolute, TestHelpers.RandomOcaWhenPhysicalRelative)(random);
            System.UInt32 RunWhere = TestHelpers.RandomUInt32(random);
            return new OcaJobQueueItem(ID, ProgramONo, RunMode, RunParameters, RunWhen, RunWhere);
        }
        public static OcaGenericEndState RandomOcaGenericEndState(Random random)
        {
            var values = new OcaGenericEndState[] { OcaGenericEndState.CompletedNormally, OcaGenericEndState.CompletedAbnormally, OcaGenericEndState.Interrupted, OcaGenericEndState.Failed };
            return values[random.Next(values.Length)];
        }
        public static OcaTypedBlob RandomOcaTypedBlob(Random random)
        {
            System.String ContentType = TestHelpers.RandomString(random);
            System.Byte[] Content = TestHelpers.RandomBlob(random);
            return new OcaTypedBlob(ContentType, Content);
        }
        public static OcaProgramResult RandomOcaProgramResult(Random random)
        {
            OcaGenericEndState EndState = TestHelpers.RandomOcaGenericEndState(random);
            OcaTypedBlob[] Data = TestHelpers.RandomArray<OcaTypedBlob>(TestHelpers.RandomOcaTypedBlob)(random);
            return new OcaProgramResult(EndState, Data);
        }
        public static OcaCommandResult RandomOcaCommandResult(Random random)
        {
            OcaStatus Status = TestHelpers.RandomOcaStatus(random);
            System.Byte[][] Data = TestHelpers.RandomArray<System.Byte[]>(TestHelpers.RandomLongBlob)(random);
            return new OcaCommandResult(Status, Data);
        }
        public static OcaCommandSetResult RandomOcaCommandSetResult(Random random)
        {
            OcaGenericEndState EndState = TestHelpers.RandomOcaGenericEndState(random);
            OcaCommandResult[] CommandResults = TestHelpers.RandomArray<OcaCommandResult>(TestHelpers.RandomOcaCommandResult)(random);
            return new OcaCommandSetResult(EndState, CommandResults);
        }
        public static OcaSecurityType RandomOcaSecurityType(Random random)
        {
            var values = new OcaSecurityType[] { OcaSecurityType.None, OcaSecurityType.Default };
            return values[random.Next(values.Length)];
        }
        public static OcaLockState RandomOcaLockState(Random random)
        {
            var values = new OcaLockState[] { OcaLockState.NoLock, OcaLockState.LockNoWrite, OcaLockState.LockNoReadWrite };
            return values[random.Next(values.Length)];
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
        public static OcaCounterUpdate RandomOcaCounterUpdate(Random random)
        {
            System.Byte[] CounterSetID = TestHelpers.RandomBlob(random);
            System.UInt16 CounterID = TestHelpers.RandomUInt16(random);
            System.UInt64 Value = TestHelpers.RandomUInt64(random);
            return new OcaCounterUpdate(CounterSetID, CounterID, Value);
        }
        public static OcaStatus RandomOcaStatus(Random random)
        {
            var values = new OcaStatus[] { OcaStatus.OK, OcaStatus.ProtocolVersionError, OcaStatus.DeviceError, OcaStatus.Locked, OcaStatus.BadFormat, OcaStatus.BadONo, OcaStatus.ParameterError, OcaStatus.ParameterOutOfRange, OcaStatus.NotImplemented, OcaStatus.InvalidRequest, OcaStatus.ProcessingFailed, OcaStatus.BadMethod, OcaStatus.PartiallySucceeded, OcaStatus.Timeout, OcaStatus.BufferOverflow, OcaStatus.PermissionDenied, OcaStatus.OutOfMemory, OcaStatus.Busy };
            return values[random.Next(values.Length)];
        }
        public static OcaActionObjectSearchResult RandomOcaActionObjectSearchResult(Random random)
        {
            OcaObjectIdentification Identification = TestHelpers.RandomOcaObjectIdentification(random);
            System.UInt32[] ContainerPath = TestHelpers.RandomArray<System.UInt32>(TestHelpers.RandomUInt32)(random);
            System.String Role = TestHelpers.RandomString(random);
            System.String Label = TestHelpers.RandomString(random);
            return new OcaActionObjectSearchResult(Identification, ContainerPath, Role, Label);
        }
        public static OcaDatasetSearchResult RandomOcaDatasetSearchResult(Random random)
        {
            OcaBlockMember Object = TestHelpers.RandomOcaBlockMember(random);
            System.String Name = TestHelpers.RandomString(random);
            System.String Type = TestHelpers.RandomString(random);
            return new OcaDatasetSearchResult(Object, Name, Type);
        }
        public static OcaGlobalTypeIdentifier RandomOcaGlobalTypeIdentifier(Random random)
        {
            byte[/* 3 */] Organization = TestHelpers.RandomBlobFixedLen(3)(random);
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            return new OcaGlobalTypeIdentifier(Organization, ID);
        }
        public static OcaStringComparisonType RandomOcaStringComparisonType(Random random)
        {
            var values = new OcaStringComparisonType[] { OcaStringComparisonType.Exact, OcaStringComparisonType.Substring, OcaStringComparisonType.Contains, OcaStringComparisonType.ExactCaseInsensitive, OcaStringComparisonType.SubstringCaseInsensitive, OcaStringComparisonType.ContainsCaseInsensitive };
            return values[random.Next(values.Length)];
        }
        public static OcaPositionCoordinateSystem RandomOcaPositionCoordinateSystem(Random random)
        {
            var values = new OcaPositionCoordinateSystem[] { OcaPositionCoordinateSystem.Robotic, OcaPositionCoordinateSystem.ItuAudioObjectBasedPolar, OcaPositionCoordinateSystem.ItuAudioObjectBasedCartesian, OcaPositionCoordinateSystem.ItuAudioSceneBasedPolar, OcaPositionCoordinateSystem.ItuAudioSceneBasedCartesian, OcaPositionCoordinateSystem.NAV, OcaPositionCoordinateSystem.ProprietaryBase };
            return values[random.Next(values.Length)];
        }
        public static OcaPositionDescriptor RandomOcaPositionDescriptor(Random random)
        {
            OcaPositionCoordinateSystem CoordinateSystem = TestHelpers.RandomOcaPositionCoordinateSystem(random);
            OcaPositionDescriptorFieldFlags FieldFlags = TestHelpers.RandomBitSet16<OcaPositionDescriptorFieldFlags>(random);
            System.Single[] Values = TestHelpers.RandomArrayFixedLen<System.Single>(6, TestHelpers.RandomSingle)(random);
            return new OcaPositionDescriptor(CoordinateSystem, FieldFlags, Values);
        }
        public static OcaMediaStreamEndpoint RandomOcaMediaStreamEndpoint(Random random)
        {
            System.UInt32 IDInternal = TestHelpers.RandomUInt32(random);
            System.Byte[] IDExternal = TestHelpers.RandomBlob(random);
            OcaIODirection Direction = TestHelpers.RandomOcaIODirection(random);
            System.String UserLabel = TestHelpers.RandomString(random);
            System.UInt16[] NetworkAssignmentIDs = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
            System.UInt16[] StreamModeCapabilityIDs = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
            System.UInt32 ClockONo = TestHelpers.RandomUInt32(random);
            System.Boolean ChannelMapDynamic = TestHelpers.RandomBoolean(random);
            Dictionary<System.UInt16, List<OcaPortID>> ChannelMap = TestHelpers.RandomMultiMap<System.UInt16, OcaPortID>(TestHelpers.RandomUInt16, TestHelpers.RandomOcaPortID)(random);
            System.Single AlignmentLevel = TestHelpers.RandomSingle(random);
            OcaMediaStreamMode CurrentStreamMode = TestHelpers.RandomOcaMediaStreamMode(random);
            OcaSecurityType SecurityType = TestHelpers.RandomOcaSecurityType(random);
            OcaMediaStreamCastMode StreamCastMode = TestHelpers.RandomOcaMediaStreamCastMode(random);
            System.Byte[] AdaptationData = TestHelpers.RandomBlob(random);
            System.UInt16 RedundantSetID = TestHelpers.RandomUInt16(random);
            return new OcaMediaStreamEndpoint(IDInternal, IDExternal, Direction, UserLabel, NetworkAssignmentIDs, StreamModeCapabilityIDs, ClockONo, ChannelMapDynamic, ChannelMap, AlignmentLevel, CurrentStreamMode, SecurityType, StreamCastMode, AdaptationData, RedundantSetID);
        }
        public static OcaMediaStreamEndpointState RandomOcaMediaStreamEndpointState(Random random)
        {
            var values = new OcaMediaStreamEndpointState[] { OcaMediaStreamEndpointState.Unknown, OcaMediaStreamEndpointState.NotReady, OcaMediaStreamEndpointState.Ready, OcaMediaStreamEndpointState.Connected, OcaMediaStreamEndpointState.Running, OcaMediaStreamEndpointState.ErrorHalt };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaStreamEndpointStatus RandomOcaMediaStreamEndpointStatus(Random random)
        {
            OcaMediaStreamEndpointState State = TestHelpers.RandomOcaMediaStreamEndpointState(random);
            System.UInt16 ErrorCode = TestHelpers.RandomUInt16(random);
            return new OcaMediaStreamEndpointStatus(State, ErrorCode);
        }
        public static OcaMediaStreamEndpointCommand RandomOcaMediaStreamEndpointCommand(Random random)
        {
            var values = new OcaMediaStreamEndpointCommand[] { OcaMediaStreamEndpointCommand.None, OcaMediaStreamEndpointCommand.SetReady, OcaMediaStreamEndpointCommand.Connect, OcaMediaStreamEndpointCommand.ConnectAndStart, OcaMediaStreamEndpointCommand.Disconnect, OcaMediaStreamEndpointCommand.StopAndDisconnect, OcaMediaStreamEndpointCommand.Start, OcaMediaStreamEndpointCommand.Stop };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaStreamModeCapability RandomOcaMediaStreamModeCapability(Random random)
        {
            System.UInt16 ID = TestHelpers.RandomUInt16(random);
            System.String Name = TestHelpers.RandomString(random);
            OcaMediaStreamModeCapabilityDirection Direction = TestHelpers.RandomBitSet16<OcaMediaStreamModeCapabilityDirection>(random);
            OcaMediaFrameFormat[] FrameFormatList = TestHelpers.RandomArray<OcaMediaFrameFormat>(TestHelpers.RandomOcaMediaFrameFormat)(random);
            System.String[] EncodingTypeList = TestHelpers.RandomArray<System.String>(TestHelpers.RandomString)(random);
            System.Single[] SamplingRateList = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
            System.UInt16[] ChannelCountList = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
            OcaInterval<System.UInt16> ChannelCountRange = TestHelpers.RandomInterval<System.UInt16>(TestHelpers.RandomUInt16)(random);
            System.Single[] PacketTimeList = TestHelpers.RandomArray<System.Single>(TestHelpers.RandomSingle)(random);
            OcaInterval<System.Single> PacketTimeRange = TestHelpers.RandomInterval<System.Single>(TestHelpers.RandomSingle)(random);
            return new OcaMediaStreamModeCapability(ID, Name, Direction, FrameFormatList, EncodingTypeList, SamplingRateList, ChannelCountList, ChannelCountRange, PacketTimeList, PacketTimeRange);
        }
        public static OcaMediaTransportSessionConnection RandomOcaMediaTransportSessionConnection(Random random)
        {
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            System.UInt32 LocalEndpointID = TestHelpers.RandomUInt32(random);
            System.Byte[] RemoteEndpointID = TestHelpers.RandomBlob(random);
            return new OcaMediaTransportSessionConnection(ID, LocalEndpointID, RemoteEndpointID);
        }
        public static OcaMediaTransportSessionConnectionState RandomOcaMediaTransportSessionConnectionState(Random random)
        {
            OcaMediaStreamEndpointState LocalEndpointState = TestHelpers.RandomOcaMediaStreamEndpointState(random);
            OcaMediaStreamEndpointState RemoteEndpointState = TestHelpers.RandomOcaMediaStreamEndpointState(random);
            return new OcaMediaTransportSessionConnectionState(LocalEndpointState, RemoteEndpointState);
        }
        public static OcaMediaTransportSession RandomOcaMediaTransportSession(Random random)
        {
            System.UInt32 IDInternal = TestHelpers.RandomUInt32(random);
            System.Byte[] IDExternal = TestHelpers.RandomBlob(random);
            System.String UserLabel = TestHelpers.RandomString(random);
            System.Boolean StreamingEnabled = TestHelpers.RandomBoolean(random);
            System.Byte[] AdaptationData = TestHelpers.RandomBlob(random);
            OcaMediaTransportSessionConnection[] Connections = TestHelpers.RandomArray<OcaMediaTransportSessionConnection>(TestHelpers.RandomOcaMediaTransportSessionConnection)(random);
            Dictionary<System.UInt32, OcaMediaTransportSessionConnectionState> ConnectionStates = TestHelpers.RandomMap<System.UInt32, OcaMediaTransportSessionConnectionState>(TestHelpers.RandomUInt32, TestHelpers.RandomOcaMediaTransportSessionConnectionState)(random);
            return new OcaMediaTransportSession(IDInternal, IDExternal, UserLabel, StreamingEnabled, AdaptationData, Connections, ConnectionStates);
        }
        public static OcaMediaTransportSessionState RandomOcaMediaTransportSessionState(Random random)
        {
            var values = new OcaMediaTransportSessionState[] { OcaMediaTransportSessionState.Unconfigured, OcaMediaTransportSessionState.Configured, OcaMediaTransportSessionState.ConnectedNotStreaming, OcaMediaTransportSessionState.ConnectedStreaming, OcaMediaTransportSessionState.Error };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaTransportSessionStatus RandomOcaMediaTransportSessionStatus(Random random)
        {
            OcaMediaTransportSessionState State = TestHelpers.RandomOcaMediaTransportSessionState(random);
            System.Byte[] AdaptationData = TestHelpers.RandomBlob(random);
            return new OcaMediaTransportSessionStatus(State, AdaptationData);
        }
        public static OcaLogRecord RandomOcaLogRecord(Random random)
        {
            System.UInt32 FunctionalCategory = TestHelpers.RandomUInt32(random);
            System.Int32 Severity = TestHelpers.RandomInt32(random);
            System.UInt32 EmitterONo = TestHelpers.RandomUInt32(random);
            OcaTime Timestamp = TestHelpers.RandomOcaTime(random);
            System.Byte[] Payload = TestHelpers.RandomBlob(random);
            return new OcaLogRecord(FunctionalCategory, Severity, EmitterONo, Timestamp, Payload);
        }
        public static OcaLogFilter RandomOcaLogFilter(Random random)
        {
            System.UInt32 FunctionalCategory = TestHelpers.RandomUInt32(random);
            OcaInterval<System.Int32> SeverityRange = TestHelpers.RandomInterval<System.Int32>(TestHelpers.RandomInt32)(random);
            System.UInt32 EmitterONo = TestHelpers.RandomUInt32(random);
            OcaInterval<OcaTime> TimestampRange = TestHelpers.RandomInterval<OcaTime>(TestHelpers.RandomOcaTime)(random);
            return new OcaLogFilter(FunctionalCategory, SeverityRange, EmitterONo, TimestampRange);
        }
        public static OcaMediaPlayOption RandomOcaMediaPlayOption(Random random)
        {
            var values = new OcaMediaPlayOption[] { OcaMediaPlayOption.Normal, OcaMediaPlayOption.Autoclose, OcaMediaPlayOption.RepeatInterval };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaRecorderPlayerState RandomOcaMediaRecorderPlayerState(Random random)
        {
            var values = new OcaMediaRecorderPlayerState[] { OcaMediaRecorderPlayerState.Idle, OcaMediaRecorderPlayerState.Stopped, OcaMediaRecorderPlayerState.Seeking, OcaMediaRecorderPlayerState.Recording, OcaMediaRecorderPlayerState.Playing };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaAccessMode RandomOcaMediaAccessMode(Random random)
        {
            var values = new OcaMediaAccessMode[] { OcaMediaAccessMode.None, OcaMediaAccessMode.Play, OcaMediaAccessMode.Record };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaVolumePositionType RandomOcaMediaVolumePositionType(Random random)
        {
            var values = new OcaMediaVolumePositionType[] { OcaMediaVolumePositionType.Samples, OcaMediaVolumePositionType.Seconds };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaVolumePosition RandomOcaMediaVolumePosition(Random random)
        {
            OcaMediaVolumePositionType PositionType = TestHelpers.RandomOcaMediaVolumePositionType(random);
            System.UInt64 Position = TestHelpers.RandomUInt64(random);
            return new OcaMediaVolumePosition(PositionType, Position);
        }
        public static OcaCommand RandomOcaCommand(Random random)
        {
            OcaMethod Method = TestHelpers.RandomOcaMethod(random);
            System.Byte[][] Parameters = TestHelpers.RandomArray<System.Byte[]>(TestHelpers.RandomLongBlob)(random);
            return new OcaCommand(Method, Parameters);
        }
        public static OcaManagerDescriptor RandomOcaManagerDescriptor(Random random)
        {
            System.UInt32 ObjectNumber = TestHelpers.RandomUInt32(random);
            System.String Name = TestHelpers.RandomString(random);
            System.UInt16[] ClassID = TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16)(random);
            System.UInt16 ClassVersion = TestHelpers.RandomUInt16(random);
            return new OcaManagerDescriptor(ObjectNumber, Name, ClassID, ClassVersion);
        }
        public static OcaManufacturer RandomOcaManufacturer(Random random)
        {
            System.String Name = TestHelpers.RandomString(random);
            byte[/* 3 */] OrganizationID = TestHelpers.RandomBlobFixedLen(3)(random);
            System.String Website = TestHelpers.RandomString(random);
            System.String BusinessContact = TestHelpers.RandomString(random);
            System.String TechnicalContact = TestHelpers.RandomString(random);
            return new OcaManufacturer(Name, OrganizationID, Website, BusinessContact, TechnicalContact);
        }
        public static OcaProduct RandomOcaProduct(Random random)
        {
            System.String Name = TestHelpers.RandomString(random);
            System.String ModelID = TestHelpers.RandomString(random);
            System.String RevisionLevel = TestHelpers.RandomString(random);
            System.String BrandName = TestHelpers.RandomString(random);
            System.String UUID = TestHelpers.RandomString(random);
            System.String Description = TestHelpers.RandomString(random);
            return new OcaProduct(Name, ModelID, RevisionLevel, BrandName, UUID, Description);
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
            var values = new OcaResetCause[] { OcaResetCause.PowerOn, OcaResetCause.InternalError, OcaResetCause.Upgrade, OcaResetCause.ExternalRequest, OcaResetCause.Unknown };
            return values[random.Next(values.Length)];
        }
        public static OcaPowerState RandomOcaPowerState(Random random)
        {
            var values = new OcaPowerState[] { OcaPowerState.None, OcaPowerState.Working, OcaPowerState.Standby, OcaPowerState.Off };
            return values[random.Next(values.Length)];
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
        public static OcaGroupException RandomOcaGroupException(Random random)
        {
            System.UInt32 ONo = TestHelpers.RandomUInt32(random);
            OcaMethodID MethodID = TestHelpers.RandomOcaMethodID(random);
            OcaStatus Status = TestHelpers.RandomOcaStatus(random);
            return new OcaGroupException(ONo, MethodID, Status);
        }
        public static OcaPropertyChangeType RandomOcaPropertyChangeType(Random random)
        {
            var values = new OcaPropertyChangeType[] { OcaPropertyChangeType.CurrentChanged, OcaPropertyChangeType.MinChanged, OcaPropertyChangeType.MaxChanged, OcaPropertyChangeType.ItemAdded, OcaPropertyChangeType.ItemChanged, OcaPropertyChangeType.ItemDeleted };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaConnectorState RandomOcaMediaConnectorState(Random random)
        {
            var values = new OcaMediaConnectorState[] { OcaMediaConnectorState.Stopped, OcaMediaConnectorState.SettingUp, OcaMediaConnectorState.Running, OcaMediaConnectorState.Paused, OcaMediaConnectorState.Fault };
            return values[random.Next(values.Length)];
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
            var values = new OcaTaskState[] { OcaTaskState.None, OcaTaskState.NotPrepared, OcaTaskState.Disabled, OcaTaskState.Enabled, OcaTaskState.Running, OcaTaskState.Completed, OcaTaskState.Failed, OcaTaskState.Stopped, OcaTaskState.Aborted };
            return values[random.Next(values.Length)];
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
        public static OcaPortID RandomOcaPortID(Random random)
        {
            OcaIODirection Direction = TestHelpers.RandomOcaIODirection(random);
            System.UInt16 Index = TestHelpers.RandomUInt16(random);
            return new OcaPortID(Direction, Index);
        }
        public static OcaMediaFrameFormat RandomOcaMediaFrameFormat(Random random)
        {
            var values = new OcaMediaFrameFormat[] { OcaMediaFrameFormat.Undefined, OcaMediaFrameFormat.RTP, OcaMediaFrameFormat.AAF, OcaMediaFrameFormat.CRF_MILAN, OcaMediaFrameFormat.IEC_61883_6, OcaMediaFrameFormat.USB_AUDIO_2_0, OcaMediaFrameFormat.ExtensionPoint };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaStreamMode RandomOcaMediaStreamMode(Random random)
        {
            OcaMediaFrameFormat FrameFormat = TestHelpers.RandomOcaMediaFrameFormat(random);
            System.String EncodingType = TestHelpers.RandomString(random);
            System.Single SamplingRate = TestHelpers.RandomSingle(random);
            System.UInt16 ChannelCount = TestHelpers.RandomUInt16(random);
            System.Single PacketTime = TestHelpers.RandomSingle(random);
            return new OcaMediaStreamMode(FrameFormat, EncodingType, SamplingRate, ChannelCount, PacketTime);
        }
        public static OcaMediaStreamCastMode RandomOcaMediaStreamCastMode(Random random)
        {
            var values = new OcaMediaStreamCastMode[] { OcaMediaStreamCastMode.Unknown, OcaMediaStreamCastMode.Unicast, OcaMediaStreamCastMode.Multicast };
            return values[random.Next(values.Length)];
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
            var values = new OcaGrouperStatusChangeType[] { OcaGrouperStatusChangeType.citizenAdded, OcaGrouperStatusChangeType.citizenDeleted, OcaGrouperStatusChangeType.citizenConnectionLost, OcaGrouperStatusChangeType.citizenConnectionReEstablished, OcaGrouperStatusChangeType.citizenError, OcaGrouperStatusChangeType.enrollment, OcaGrouperStatusChangeType.unEnrollment };
            return values[random.Next(values.Length)];
        }
        public static OcaNotificationDeliveryMode RandomOcaNotificationDeliveryMode(Random random)
        {
            var values = new OcaNotificationDeliveryMode[] { OcaNotificationDeliveryMode.Normal, OcaNotificationDeliveryMode.Lightweight, OcaNotificationDeliveryMode.Reliable, OcaNotificationDeliveryMode.Fast };
            return values[random.Next(values.Length)];
        }
        public static OcaSubscriptionManagerState RandomOcaSubscriptionManagerState(Random random)
        {
            var values = new OcaSubscriptionManagerState[] { OcaSubscriptionManagerState.Normal, OcaSubscriptionManagerState.EventsDisabled };
            return values[random.Next(values.Length)];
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
            var values = new OcaMuteState[] { OcaMuteState.Muted, OcaMuteState.Unmuted };
            return values[random.Next(values.Length)];
        }
        public static OcaPolarityState RandomOcaPolarityState(Random random)
        {
            var values = new OcaPolarityState[] { OcaPolarityState.NonInverted, OcaPolarityState.Inverted };
            return values[random.Next(values.Length)];
        }
        public static OcaDelayUnit RandomOcaDelayUnit(Random random)
        {
            var values = new OcaDelayUnit[] { OcaDelayUnit.Time, OcaDelayUnit.Distance, OcaDelayUnit.Samples, OcaDelayUnit.Microseconds, OcaDelayUnit.Milliseconds, OcaDelayUnit.Centimeters, OcaDelayUnit.Inches, OcaDelayUnit.Feet };
            return values[random.Next(values.Length)];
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
            var values = new OcaClassicalFilterShape[] { OcaClassicalFilterShape.Butterworth, OcaClassicalFilterShape.Bessel, OcaClassicalFilterShape.Chebyshev, OcaClassicalFilterShape.LinkwitzRiley };
            return values[random.Next(values.Length)];
        }
        public static OcaFilterPassband RandomOcaFilterPassband(Random random)
        {
            var values = new OcaFilterPassband[] { OcaFilterPassband.HiPass, OcaFilterPassband.LowPass, OcaFilterPassband.BandPass, OcaFilterPassband.BandReject, OcaFilterPassband.AllPass };
            return values[random.Next(values.Length)];
        }
        public static OcaParametricEQShape RandomOcaParametricEQShape(Random random)
        {
            var values = new OcaParametricEQShape[] { OcaParametricEQShape.None, OcaParametricEQShape.PEQ, OcaParametricEQShape.LowShelv, OcaParametricEQShape.HighShelv, OcaParametricEQShape.LowPass, OcaParametricEQShape.HighPass, OcaParametricEQShape.BandPass, OcaParametricEQShape.AllPass, OcaParametricEQShape.Notch, OcaParametricEQShape.ToneControlLowFixed, OcaParametricEQShape.ToneControlLowSliding, OcaParametricEQShape.ToneControlHighFixed, OcaParametricEQShape.ToneControlHighSliding };
            return values[random.Next(values.Length)];
        }
        public static OcaDynamicsFunction RandomOcaDynamicsFunction(Random random)
        {
            var values = new OcaDynamicsFunction[] { OcaDynamicsFunction.None, OcaDynamicsFunction.Compress, OcaDynamicsFunction.Limit, OcaDynamicsFunction.Expand, OcaDynamicsFunction.Gate };
            return values[random.Next(values.Length)];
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
            var values = new OcaWaveformType[] { OcaWaveformType.None, OcaWaveformType.DC, OcaWaveformType.Sine, OcaWaveformType.Square, OcaWaveformType.Impulse, OcaWaveformType.NoisePink, OcaWaveformType.NoiseWhite, OcaWaveformType.PolarityTest };
            return values[random.Next(values.Length)];
        }
        public static OcaSweepType RandomOcaSweepType(Random random)
        {
            var values = new OcaSweepType[] { OcaSweepType.Linear, OcaSweepType.Logarithmic, OcaSweepType.None };
            return values[random.Next(values.Length)];
        }
        public static OcaTimeDeliveryParameters_StreamEndpoint RandomOcaTimeDeliveryParameters_StreamEndpoint(Random random)
        {
            System.UInt32 EndpointOwner = TestHelpers.RandomUInt32(random);
            System.UInt32 EndpointID = TestHelpers.RandomUInt32(random);
            return new OcaTimeDeliveryParameters_StreamEndpoint(EndpointOwner, EndpointID);
        }
        public static OcaIODirection RandomOcaIODirection(Random random)
        {
            var values = new OcaIODirection[] { OcaIODirection.Input, OcaIODirection.Output };
            return values[random.Next(values.Length)];
        }
        public static OcaUnitOfMeasure RandomOcaUnitOfMeasure(Random random)
        {
            var values = new OcaUnitOfMeasure[] { OcaUnitOfMeasure.Ampere, OcaUnitOfMeasure.DegreeCelsius, OcaUnitOfMeasure.Hertz, OcaUnitOfMeasure.None, OcaUnitOfMeasure.Ohm, OcaUnitOfMeasure.Volt };
            return values[random.Next(values.Length)];
        }
        public static OcaPresentationUnit RandomOcaPresentationUnit(Random random)
        {
            var values = new OcaPresentationUnit[] { OcaPresentationUnit.dBu, OcaPresentationUnit.dBV, OcaPresentationUnit.V };
            return values[random.Next(values.Length)];
        }
        public static OcaMatrixCoordinates RandomOcaMatrixCoordinates(Random random)
        {
            System.UInt16 X = TestHelpers.RandomUInt16(random);
            System.UInt16 Y = TestHelpers.RandomUInt16(random);
            return new OcaMatrixCoordinates(X, Y);
        }
        public static OcaMatrixCommand RandomOcaMatrixCommand(Random random)
        {
            OcaMatrixCoordinates Coordinates = TestHelpers.RandomOcaMatrixCoordinates(random);
            OcaMethodID ID = TestHelpers.RandomOcaMethodID(random);
            System.Byte[][] Parameters = TestHelpers.RandomArray<System.Byte[]>(TestHelpers.RandomLongBlob)(random);
            return new OcaMatrixCommand(Coordinates, ID, Parameters);
        }
        public static OcaLevelDetectionLaw RandomOcaLevelDetectionLaw(Random random)
        {
            var values = new OcaLevelDetectionLaw[] { OcaLevelDetectionLaw.None, OcaLevelDetectionLaw.RMS, OcaLevelDetectionLaw.Peak };
            return values[random.Next(values.Length)];
        }
        public static OcaSensorReadingState RandomOcaSensorReadingState(Random random)
        {
            var values = new OcaSensorReadingState[] { OcaSensorReadingState.Unknown, OcaSensorReadingState.Valid, OcaSensorReadingState.Underrange, OcaSensorReadingState.Overrange, OcaSensorReadingState.Error };
            return values[random.Next(values.Length)];
        }
        public static OcaLevelMeterLaw RandomOcaLevelMeterLaw(Random random)
        {
            var values = new OcaLevelMeterLaw[] { OcaLevelMeterLaw.VU, OcaLevelMeterLaw.StandardVU, OcaLevelMeterLaw.PPM1, OcaLevelMeterLaw.PPM2, OcaLevelMeterLaw.LKFS, OcaLevelMeterLaw.RMS, OcaLevelMeterLaw.Peak, OcaLevelMeterLaw.ProprietaryValueBase };
            return values[random.Next(values.Length)];
        }
        public static OcaSamplingRateConverterType RandomOcaSamplingRateConverterType(Random random)
        {
            var values = new OcaSamplingRateConverterType[] { OcaSamplingRateConverterType.None, OcaSamplingRateConverterType.Synchronous, OcaSamplingRateConverterType.Asynchronous };
            return values[random.Next(values.Length)];
        }
        public static OcaPortClockMapEntry RandomOcaPortClockMapEntry(Random random)
        {
            System.UInt32 ClockONo = TestHelpers.RandomUInt32(random);
            OcaSamplingRateConverterType SRCType = TestHelpers.RandomOcaSamplingRateConverterType(random);
            return new OcaPortClockMapEntry(ClockONo, SRCType);
        }
        public static OcaPortIdentification RandomOcaPortIdentification(Random random)
        {
            System.UInt32 Owner = TestHelpers.RandomUInt32(random);
            OcaPortID ID = TestHelpers.RandomOcaPortID(random);
            return new OcaPortIdentification(Owner, ID);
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
            System.String Role = TestHelpers.RandomString(random);
            return new OcaPort(Owner, ID, Role);
        }
        public static OcaSignalPath RandomOcaSignalPath(Random random)
        {
            OcaPort OutputPort = TestHelpers.RandomOcaPort(random);
            OcaPort InputPort = TestHelpers.RandomOcaPort(random);
            return new OcaSignalPath(OutputPort, InputPort);
        }
        public static OcaProtoMember RandomOcaProtoMember(Random random)
        {
            System.UInt32 ProtoMemberPOno = TestHelpers.RandomUInt32(random);
            return new OcaProtoMember(ProtoMemberPOno);
        }
        public static OcaProtoObjectIdentification RandomOcaProtoObjectIdentification(Random random)
        {
            System.UInt32 POno = TestHelpers.RandomUInt32(random);
            OcaClassIdentification ClassIdentification = TestHelpers.RandomOcaClassIdentification(random);
            return new OcaProtoObjectIdentification(POno, ClassIdentification);
        }
        public static OcaProtoPortID RandomOcaProtoPortID(Random random)
        {
            OcaIODirection Direction = TestHelpers.RandomOcaIODirection(random);
            System.UInt16 Index = TestHelpers.RandomUInt16(random);
            return new OcaProtoPortID(Direction, Index);
        }
        public static OcaProtoPort RandomOcaProtoPort(Random random)
        {
            System.UInt32 Owner = TestHelpers.RandomUInt32(random);
            OcaPortID ProtoID = TestHelpers.RandomOcaPortID(random);
            System.String Name = TestHelpers.RandomString(random);
            return new OcaProtoPort(Owner, ProtoID, Name);
        }
        public static OcaProtoPortClockMapEntry RandomOcaProtoPortClockMapEntry(Random random)
        {
            OneOf.OneOf<System.UInt32, System.UInt32> ClockONo = TestHelpers.RandomVariant<System.UInt32, System.UInt32>(TestHelpers.RandomUInt32, TestHelpers.RandomUInt32)(random);
            OcaSamplingRateConverterType SRCType = TestHelpers.RandomOcaSamplingRateConverterType(random);
            return new OcaProtoPortClockMapEntry(ClockONo, SRCType);
        }
        public static OcaProtoSignalPath RandomOcaProtoSignalPath(Random random)
        {
            OcaProtoPort OutputProtoPort = TestHelpers.RandomOcaProtoPort(random);
            OcaProtoPort InputProtoPort = TestHelpers.RandomOcaProtoPort(random);
            return new OcaProtoSignalPath(OutputProtoPort, InputProtoPort);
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
            var values = new OcaGrouperMode[] { OcaGrouperMode.Hierarchical, OcaGrouperMode.PeerToPeer };
            return values[random.Next(values.Length)];
        }
        public static OcaObserverState RandomOcaObserverState(Random random)
        {
            var values = new OcaObserverState[] { OcaObserverState.NotTriggered, OcaObserverState.Triggered };
            return values[random.Next(values.Length)];
        }
        public static OcaRelationalOperator RandomOcaRelationalOperator(Random random)
        {
            var values = new OcaRelationalOperator[] { OcaRelationalOperator.None, OcaRelationalOperator.Equality, OcaRelationalOperator.Inequality, OcaRelationalOperator.GreaterThan, OcaRelationalOperator.GreaterThanOrEqual, OcaRelationalOperator.LessThan, OcaRelationalOperator.LessThanOrEqual };
            return values[random.Next(values.Length)];
        }
        public static OcaConstructionParameter RandomOcaConstructionParameter(Random random)
        {
            OcaPropertyID ID = TestHelpers.RandomOcaPropertyID(random);
            System.Byte[] Value = TestHelpers.RandomBlob(random);
            return new OcaConstructionParameter(ID, Value);
        }
        public static OcaPowerSupplyType RandomOcaPowerSupplyType(Random random)
        {
            var values = new OcaPowerSupplyType[] { OcaPowerSupplyType.None, OcaPowerSupplyType.Mains, OcaPowerSupplyType.Battery, OcaPowerSupplyType.Phantom, OcaPowerSupplyType.Solar };
            return values[random.Next(values.Length)];
        }
        public static OcaPowerSupplyLocation RandomOcaPowerSupplyLocation(Random random)
        {
            var values = new OcaPowerSupplyLocation[] { OcaPowerSupplyLocation.Unspecified, OcaPowerSupplyLocation.Internal, OcaPowerSupplyLocation.External };
            return values[random.Next(values.Length)];
        }
        public static OcaPowerSupplyState RandomOcaPowerSupplyState(Random random)
        {
            var values = new OcaPowerSupplyState[] { OcaPowerSupplyState.Off, OcaPowerSupplyState.Unavailable, OcaPowerSupplyState.Available, OcaPowerSupplyState.Active };
            return values[random.Next(values.Length)];
        }
        public static OcaRamperCommand RandomOcaRamperCommand(Random random)
        {
            var values = new OcaRamperCommand[] { OcaRamperCommand.Enable, OcaRamperCommand.Start, OcaRamperCommand.Halt };
            return values[random.Next(values.Length)];
        }
        public static OcaRamperState RandomOcaRamperState(Random random)
        {
            var values = new OcaRamperState[] { OcaRamperState.NotInitialized, OcaRamperState.Initialized, OcaRamperState.Scheduled, OcaRamperState.Enabled, OcaRamperState.Ramping };
            return values[random.Next(values.Length)];
        }
        public static OcaTimeMode RandomOcaTimeMode(Random random)
        {
            var values = new OcaTimeMode[] { OcaTimeMode.Absolute, OcaTimeMode.Relative };
            return values[random.Next(values.Length)];
        }
        public static OcaTask RandomOcaTask(Random random)
        {
            System.UInt32 ID = TestHelpers.RandomUInt32(random);
            System.String Label = TestHelpers.RandomString(random);
            OcaLibVolIdentifier ProgramID = TestHelpers.RandomOcaLibVolIdentifier(random);
            System.UInt16 GroupID = TestHelpers.RandomUInt16(random);
            OcaTimeMode TimeMode = TestHelpers.RandomOcaTimeMode(random);
            System.UInt32 TimeSourceONo = TestHelpers.RandomUInt32(random);
            OcaTime StartTime = TestHelpers.RandomOcaTime(random);
            System.Single Duration = TestHelpers.RandomSingle(random);
            System.Byte[] ApplicationSpecificParameters = TestHelpers.RandomBlob(random);
            return new OcaTask(ID, Label, ProgramID, GroupID, TimeMode, TimeSourceONo, StartTime, Duration, ApplicationSpecificParameters);
        }
        public static OcaTaskCommand RandomOcaTaskCommand(Random random)
        {
            var values = new OcaTaskCommand[] { OcaTaskCommand.None, OcaTaskCommand.Prepare, OcaTaskCommand.Start, OcaTaskCommand.Stop, OcaTaskCommand.Abort, OcaTaskCommand.Disable, OcaTaskCommand.Clear };
            return values[random.Next(values.Length)];
        }
        public static OcaTaskManagerState RandomOcaTaskManagerState(Random random)
        {
            var values = new OcaTaskManagerState[] { OcaTaskManagerState.None, OcaTaskManagerState.Enabled, OcaTaskManagerState.Disabled };
            return values[random.Next(values.Length)];
        }
        public static OcaRamperInterpolationLaw RandomOcaRamperInterpolationLaw(Random random)
        {
            var values = new OcaRamperInterpolationLaw[] { OcaRamperInterpolationLaw.Linear, OcaRamperInterpolationLaw.ReverseLinear, OcaRamperInterpolationLaw.Sine, OcaRamperInterpolationLaw.Exponential };
            return values[random.Next(values.Length)];
        }
        public static OcaLibVolStandardTypeID RandomOcaLibVolStandardTypeID(Random random)
        {
            var values = new OcaLibVolStandardTypeID[] { OcaLibVolStandardTypeID.None, OcaLibVolStandardTypeID.ParamSet, OcaLibVolStandardTypeID.Patch, OcaLibVolStandardTypeID.Program };
            return values[random.Next(values.Length)];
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
            var values = new OcaLibAccess[] { OcaLibAccess.None, OcaLibAccess.ReadOnly, OcaLibAccess.ReadExpand, OcaLibAccess.Full };
            return values[random.Next(values.Length)];
        }
        public static OcaLibVolMetadata RandomOcaLibVolMetadata(Random random)
        {
            System.String Name = TestHelpers.RandomString(random);
            OcaLibVolType VolType = TestHelpers.RandomOcaLibVolType(random);
            OcaLibAccess Access = TestHelpers.RandomOcaLibAccess(random);
            System.UInt32 Version = TestHelpers.RandomUInt32(random);
            System.String Creator = TestHelpers.RandomString(random);
            OcaTime UpDate = TestHelpers.RandomOcaTime(random);
            return new OcaLibVolMetadata(Name, VolType, Access, Version, Creator, UpDate);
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
        public static OcaLibVolData_Patch RandomOcaLibVolData_Patch(Random random)
        {
            OcaLibParamSetAssignment[] Assignments = TestHelpers.RandomArray<OcaLibParamSetAssignment>(TestHelpers.RandomOcaLibParamSetAssignment)(random);
            return new OcaLibVolData_Patch(Assignments);
        }
        public static OcaTaskGenericState RandomOcaTaskGenericState(Random random)
        {
            var values = new OcaTaskGenericState[] { OcaTaskGenericState.None, OcaTaskGenericState.Idle, OcaTaskGenericState.Ready, OcaTaskGenericState.Running, OcaTaskGenericState.Ended };
            return values[random.Next(values.Length)];
        }
        public static OcaTaskOperationalState RandomOcaTaskOperationalState(Random random)
        {
            OcaTaskGenericState Generic = TestHelpers.RandomOcaTaskGenericState(random);
            OcaTypedBlob[] Details = TestHelpers.RandomArray<OcaTypedBlob>(TestHelpers.RandomOcaTypedBlob)(random);
            return new OcaTaskOperationalState(Generic, Details);
        }
        public static OcaTaskSchedulerState RandomOcaTaskSchedulerState(Random random)
        {
            var values = new OcaTaskSchedulerState[] { OcaTaskSchedulerState.Unknown, OcaTaskSchedulerState.Running, OcaTaskSchedulerState.Paused, OcaTaskSchedulerState.Draining, OcaTaskSchedulerState.Stopped };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkLinkType RandomOcaNetworkLinkType(Random random)
        {
            var values = new OcaNetworkLinkType[] { OcaNetworkLinkType.None, OcaNetworkLinkType.EthernetWired, OcaNetworkLinkType.EthernetWireless, OcaNetworkLinkType.USB, OcaNetworkLinkType.SerialP2P };
            return values[random.Next(values.Length)];
        }
        public static OcaApplicationNetworkState RandomOcaApplicationNetworkState(Random random)
        {
            var values = new OcaApplicationNetworkState[] { OcaApplicationNetworkState.Unknown, OcaApplicationNetworkState.NotReady, OcaApplicationNetworkState.Readying };
            return values[random.Next(values.Length)];
        }
        public static OcaApplicationNetworkCommand RandomOcaApplicationNetworkCommand(Random random)
        {
            var values = new OcaApplicationNetworkCommand[] { OcaApplicationNetworkCommand.None, OcaApplicationNetworkCommand.Prepare, OcaApplicationNetworkCommand.Start };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkMediaProtocol RandomOcaNetworkMediaProtocol(Random random)
        {
            var values = new OcaNetworkMediaProtocol[] { OcaNetworkMediaProtocol.None, OcaNetworkMediaProtocol.AV3, OcaNetworkMediaProtocol.AVBTP, OcaNetworkMediaProtocol.Dante, OcaNetworkMediaProtocol.Cobranet, OcaNetworkMediaProtocol.AES67, OcaNetworkMediaProtocol.SMPTEAudio, OcaNetworkMediaProtocol.LiveWire, OcaNetworkMediaProtocol.ExtensionPoint };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkControlProtocol RandomOcaNetworkControlProtocol(Random random)
        {
            var values = new OcaNetworkControlProtocol[] { OcaNetworkControlProtocol.None, OcaNetworkControlProtocol.OCP01, OcaNetworkControlProtocol.OCP02, OcaNetworkControlProtocol.OCP03 };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaConnectorCommand RandomOcaMediaConnectorCommand(Random random)
        {
            var values = new OcaMediaConnectorCommand[] { OcaMediaConnectorCommand.None, OcaMediaConnectorCommand.Start, OcaMediaConnectorCommand.Pause };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkInterfaceState RandomOcaNetworkInterfaceState(Random random)
        {
            var values = new OcaNetworkInterfaceState[] { OcaNetworkInterfaceState.NotReady, OcaNetworkInterfaceState.Ready, OcaNetworkInterfaceState.Fault };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkInterfaceStatus RandomOcaNetworkInterfaceStatus(Random random)
        {
            OcaNetworkInterfaceState State = TestHelpers.RandomOcaNetworkInterfaceState(random);
            System.Byte[] AdaptationData = TestHelpers.RandomBlob(random);
            return new OcaNetworkInterfaceStatus(State, AdaptationData);
        }
        public static OcaNetworkInterfaceCommand RandomOcaNetworkInterfaceCommand(Random random)
        {
            var values = new OcaNetworkInterfaceCommand[] { OcaNetworkInterfaceCommand.Start, OcaNetworkInterfaceCommand.Stop, OcaNetworkInterfaceCommand.Restart };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkAdvertisingService RandomOcaNetworkAdvertisingService(Random random)
        {
            var values = new OcaNetworkAdvertisingService[] { OcaNetworkAdvertisingService.DNSSD, OcaNetworkAdvertisingService.MDNS_DNSSD, OcaNetworkAdvertisingService.NMOS, OcaNetworkAdvertisingService.ExpansionBase };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkAdvertisingMechanism RandomOcaNetworkAdvertisingMechanism(Random random)
        {
            OcaNetworkAdvertisingService Service = TestHelpers.RandomOcaNetworkAdvertisingService(random);
            System.String Parameters = TestHelpers.RandomString(random);
            return new OcaNetworkAdvertisingMechanism(Service, Parameters);
        }
        public static OcaNetworkInterfaceAssignment RandomOcaNetworkInterfaceAssignment(Random random)
        {
            System.UInt16 ID = TestHelpers.RandomUInt16(random);
            System.UInt32 NetworkInterfaceONo = TestHelpers.RandomUInt32(random);
            System.Byte[] NetworkBindingParameters = TestHelpers.RandomBlob(random);
            System.String[] SecurityKeyIdentities = TestHelpers.RandomArray<System.String>(TestHelpers.RandomString)(random);
            OcaNetworkAdvertisingMechanism[] AdvertisingMechanisms = TestHelpers.RandomArray<OcaNetworkAdvertisingMechanism>(TestHelpers.RandomOcaNetworkAdvertisingMechanism)(random);
            return new OcaNetworkInterfaceAssignment(ID, NetworkInterfaceONo, NetworkBindingParameters, SecurityKeyIdentities, AdvertisingMechanisms);
        }
        public static OcaMediaTransportTimingParameters RandomOcaMediaTransportTimingParameters(Random random)
        {
            System.Single MinReceiveBufferCapacity = TestHelpers.RandomSingle(random);
            System.Single MaxReceiveBufferCapacity = TestHelpers.RandomSingle(random);
            System.Single TransmissionTimeVariation = TestHelpers.RandomSingle(random);
            return new OcaMediaTransportTimingParameters(MinReceiveBufferCapacity, MaxReceiveBufferCapacity, TransmissionTimeVariation);
        }
        public static OcaCounterNotifierFilterParameters RandomOcaCounterNotifierFilterParameters(Random random)
        {
            System.UInt64 Threshold = TestHelpers.RandomUInt64(random);
            OcaRelationalOperator Operator = TestHelpers.RandomOcaRelationalOperator(random);
            System.Single Period = TestHelpers.RandomSingle(random);
            System.UInt64 CountDelta = TestHelpers.RandomUInt64(random);
            return new OcaCounterNotifierFilterParameters(Threshold, Operator, Period, CountDelta);
        }
        public static OcaMediaClockAvailability RandomOcaMediaClockAvailability(Random random)
        {
            var values = new OcaMediaClockAvailability[] { OcaMediaClockAvailability.Unavailable, OcaMediaClockAvailability.Available };
            return values[random.Next(values.Length)];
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
            var values = new OcaTimeReferenceType[] { OcaTimeReferenceType.Undefined, OcaTimeReferenceType.Local, OcaTimeReferenceType.Private, OcaTimeReferenceType.TAI, OcaTimeReferenceType.ExpansionBase };
            return values[random.Next(values.Length)];
        }
        public static OcaTimeProtocol RandomOcaTimeProtocol(Random random)
        {
            var values = new OcaTimeProtocol[] { OcaTimeProtocol.Undefined, OcaTimeProtocol.None, OcaTimeProtocol.Private, OcaTimeProtocol.NTP, OcaTimeProtocol.SNTP, OcaTimeProtocol.IEEE1588_2002, OcaTimeProtocol.IEEE1588_2008, OcaTimeProtocol.IEEE_802_1AS, OcaTimeProtocol.StreamEndpoint, OcaTimeProtocol.AES11, OcaTimeProtocol.Genlock, OcaTimeProtocol.ExpansionBase };
            return values[random.Next(values.Length)];
        }
        public static OcaTimeDeliveryMechanism RandomOcaTimeDeliveryMechanism(Random random)
        {
            var values = new OcaTimeDeliveryMechanism[] { OcaTimeDeliveryMechanism.Undefined, OcaTimeDeliveryMechanism.Local, OcaTimeDeliveryMechanism.Private, OcaTimeDeliveryMechanism.NTP, OcaTimeDeliveryMechanism.SNTP, OcaTimeDeliveryMechanism.IEEE1588_2002, OcaTimeDeliveryMechanism.IEEE1588_2008, OcaTimeDeliveryMechanism.IEEE1588_2019, OcaTimeDeliveryMechanism.IEEE8021AS, OcaTimeDeliveryMechanism.StreamEndpoint, OcaTimeDeliveryMechanism.AES11, OcaTimeDeliveryMechanism.TerrestrialRadio, OcaTimeDeliveryMechanism.GPS, OcaTimeDeliveryMechanism.Galileo, OcaTimeDeliveryMechanism.GLONASS, OcaTimeDeliveryMechanism.Beidou, OcaTimeDeliveryMechanism.INRSS, OcaTimeDeliveryMechanism.ExpansionBase, OcaTimeDeliveryMechanism.None, OcaTimeDeliveryMechanism.IEEE1588v1, OcaTimeDeliveryMechanism.IEEE1588v2, OcaTimeDeliveryMechanism.IEEE1588v2_1 };
            return values[random.Next(values.Length)];
        }
        public static OcaTimeSourceAvailability RandomOcaTimeSourceAvailability(Random random)
        {
            var values = new OcaTimeSourceAvailability[] { OcaTimeSourceAvailability.Unavailable, OcaTimeSourceAvailability.Available };
            return values[random.Next(values.Length)];
        }
        public static OcaTimeSourceSyncStatus RandomOcaTimeSourceSyncStatus(Random random)
        {
            var values = new OcaTimeSourceSyncStatus[] { OcaTimeSourceSyncStatus.Undefined, OcaTimeSourceSyncStatus.Unsynchronized, OcaTimeSourceSyncStatus.Synchronizing, OcaTimeSourceSyncStatus.Synchronized };
            return values[random.Next(values.Length)];
        }
        public static OcaCounter RandomOcaCounter(Random random)
        {
            System.UInt16 ID = TestHelpers.RandomUInt16(random);
            System.UInt64 Value = TestHelpers.RandomUInt64(random);
            System.UInt64 InitialValue = TestHelpers.RandomUInt64(random);
            System.String Role = TestHelpers.RandomString(random);
            System.UInt32[] Notifiers = TestHelpers.RandomArray<System.UInt32>(TestHelpers.RandomUInt32)(random);
            return new OcaCounter(ID, Value, InitialValue, Role, Notifiers);
        }
        public static OcaCounterSet RandomOcaCounterSet(Random random)
        {
            System.Byte[] ID = TestHelpers.RandomBlob(random);
            OcaCounter[] Counters = TestHelpers.RandomArray<OcaCounter>(TestHelpers.RandomOcaCounter)(random);
            return new OcaCounterSet(ID, Counters);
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
            var values = new OcaStreamType[] { OcaStreamType.None, OcaStreamType.Unicast, OcaStreamType.Multicast };
            return values[random.Next(values.Length)];
        }
        public static OcaStreamStatus RandomOcaStreamStatus(Random random)
        {
            var values = new OcaStreamStatus[] { OcaStreamStatus.NotConnected, OcaStreamStatus.Connected, OcaStreamStatus.Paused };
            return values[random.Next(values.Length)];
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
            var values = new OcaMediaClockLockState[] { OcaMediaClockLockState.Undefined, OcaMediaClockLockState.Locked, OcaMediaClockLockState.Synchronizing, OcaMediaClockLockState.FreeRun, OcaMediaClockLockState.Stopped };
            return values[random.Next(values.Length)];
        }
        public static OcaMediaClockType RandomOcaMediaClockType(Random random)
        {
            var values = new OcaMediaClockType[] { OcaMediaClockType.None, OcaMediaClockType.Internal, OcaMediaClockType.Network, OcaMediaClockType.External };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkStatus RandomOcaNetworkStatus(Random random)
        {
            var values = new OcaNetworkStatus[] { OcaNetworkStatus.Unknown, OcaNetworkStatus.Ready, OcaNetworkStatus.StartingUp, OcaNetworkStatus.Stopped };
            return values[random.Next(values.Length)];
        }
        public static OcaStreamConnectorStatus RandomOcaStreamConnectorStatus(Random random)
        {
            var values = new OcaStreamConnectorStatus[] { OcaStreamConnectorStatus.NotAvailable, OcaStreamConnectorStatus.Idle, OcaStreamConnectorStatus.Connected, OcaStreamConnectorStatus.Paused };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkSignalChannelStatus RandomOcaNetworkSignalChannelStatus(Random random)
        {
            var values = new OcaNetworkSignalChannelStatus[] { OcaNetworkSignalChannelStatus.NotConnected, OcaNetworkSignalChannelStatus.Connected, OcaNetworkSignalChannelStatus.Muted };
            return values[random.Next(values.Length)];
        }
        public static OcaNetworkMediaSourceOrSink RandomOcaNetworkMediaSourceOrSink(Random random)
        {
            var values = new OcaNetworkMediaSourceOrSink[] { OcaNetworkMediaSourceOrSink.None, OcaNetworkMediaSourceOrSink.Source, OcaNetworkMediaSourceOrSink.Sink };
            return values[random.Next(values.Length)];
        }
        public static OcaIP4Gateway RandomOcaIP4Gateway(Random random)
        {
            System.String DestinationPrefix = TestHelpers.RandomString(random);
            System.String GatewayAddress = TestHelpers.RandomString(random);
            System.UInt16 Metric = TestHelpers.RandomUInt16(random);
            return new OcaIP4Gateway(DestinationPrefix, GatewayAddress, Metric);
        }
        public static OcaIP4AutoconfigMode RandomOcaIP4AutoconfigMode(Random random)
        {
            var values = new OcaIP4AutoconfigMode[] { OcaIP4AutoconfigMode.None, OcaIP4AutoconfigMode.DHCP, OcaIP4AutoconfigMode.DHCP_LINKLOCAL, OcaIP4AutoconfigMode.LINKLOCAL };
            return values[random.Next(values.Length)];
        }
        public static OcaIP4NetworkSettings RandomOcaIP4NetworkSettings(Random random)
        {
            System.String AddressAndPrefix = TestHelpers.RandomString(random);
            OcaIP4AutoconfigMode AutoconfigMode = TestHelpers.RandomOcaIP4AutoconfigMode(random);
            System.String DhcpServerAddress = TestHelpers.RandomString(random);
            System.String DefaultGatewayAddress = TestHelpers.RandomString(random);
            OcaIP4Gateway[] AdditionalGateways = TestHelpers.RandomArray<OcaIP4Gateway>(TestHelpers.RandomOcaIP4Gateway)(random);
            System.String[] DnsServerAddresses = TestHelpers.RandomArray<System.String>(TestHelpers.RandomString)(random);
            System.String AdditionalParameters = TestHelpers.RandomString(random);
            return new OcaIP4NetworkSettings(AddressAndPrefix, AutoconfigMode, DhcpServerAddress, DefaultGatewayAddress, AdditionalGateways, DnsServerAddresses, AdditionalParameters);
        }
        public static OcaIP6AutoconfigMode RandomOcaIP6AutoconfigMode(Random random)
        {
            var values = new OcaIP6AutoconfigMode[] { OcaIP6AutoconfigMode.NONE, OcaIP6AutoconfigMode.SLAAC, OcaIP6AutoconfigMode.DHCP_STATELESS, OcaIP6AutoconfigMode.DHCP_STATEFUL };
            return values[random.Next(values.Length)];
        }
        public static OcaIP6Gateway RandomOcaIP6Gateway(Random random)
        {
            System.String DestinationPrefix = TestHelpers.RandomString(random);
            System.String GatewayAddress = TestHelpers.RandomString(random);
            System.UInt16 Metric = TestHelpers.RandomUInt16(random);
            return new OcaIP6Gateway(DestinationPrefix, GatewayAddress, Metric);
        }
        public static OcaIP6NetworkSettings RandomOcaIP6NetworkSettings(Random random)
        {
            System.String AddressAndPrefix = TestHelpers.RandomString(random);
            OcaIP6AutoconfigMode AutoconfigMode = TestHelpers.RandomOcaIP6AutoconfigMode(random);
            System.String LinkLocalAddress = TestHelpers.RandomString(random);
            System.String DhcpServerAddress = TestHelpers.RandomString(random);
            System.String DefaultGatewayAddress = TestHelpers.RandomString(random);
            OcaIP6Gateway[] AdditionalGateways = TestHelpers.RandomArray<OcaIP6Gateway>(TestHelpers.RandomOcaIP6Gateway)(random);
            System.String[] DnsServerAddresses = TestHelpers.RandomArray<System.String>(TestHelpers.RandomString)(random);
            System.String AdditionalParameters = TestHelpers.RandomString(random);
            return new OcaIP6NetworkSettings(AddressAndPrefix, AutoconfigMode, LinkLocalAddress, DhcpServerAddress, DefaultGatewayAddress, AdditionalGateways, DnsServerAddresses, AdditionalParameters);
        }
    }
}
