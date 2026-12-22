/*
 * This file has been generated. Please do not modify
 * it directly.
 *
 * Copyright 2017-2026 DeusO GmbH
 */

using System;
using System.Collections;
using System.Collections.Generic;
using DeusO.AES70;

/// <summary>
/// Encoding tests for all data types. They are run by
/// <see cref="EncodingTests" />.
/// </summary>
public static class SimpleEncodingTest
{
    public static void TestOcaBaseDataType(Random random)
    {
        EncodingTests.Check<OcaBaseDataType>(
            random,
            TestHelpers.RandomOcaBaseDataType,
            EncodersOcaBaseDataType.OCP1EncodedLength,
            EncodersOcaBaseDataType.OCP1Encode,
            EncodersOcaBaseDataType.OCP1Decode);
    }

    public static void TestOcaBoolean(Random random)
    {
        EncodingTests.Check<System.Boolean>(
            random,
            TestHelpers.RandomBoolean,
            OCP1.EncodedLengthBoolean,
            OCP1.EncodeBoolean,
            OCP1.DecodeBoolean);
    }

    public static void TestOcaInt8(Random random)
    {
        EncodingTests.Check<System.SByte>(
            random,
            TestHelpers.RandomInt8,
            OCP1.EncodedLengthInt8,
            OCP1.EncodeInt8,
            OCP1.DecodeInt8);
    }

    public static void TestOcaInt16(Random random)
    {
        EncodingTests.Check<System.Int16>(
            random,
            TestHelpers.RandomInt16,
            OCP1.EncodedLengthInt16,
            OCP1.EncodeInt16,
            OCP1.DecodeInt16);
    }

    public static void TestOcaInt32(Random random)
    {
        EncodingTests.Check<System.Int32>(
            random,
            TestHelpers.RandomInt32,
            OCP1.EncodedLengthInt32,
            OCP1.EncodeInt32,
            OCP1.DecodeInt32);
    }

    public static void TestOcaInt64(Random random)
    {
        EncodingTests.Check<System.Int64>(
            random,
            TestHelpers.RandomInt64,
            OCP1.EncodedLengthInt64,
            OCP1.EncodeInt64,
            OCP1.DecodeInt64);
    }

    public static void TestOcaUint8(Random random)
    {
        EncodingTests.Check<System.Byte>(
            random,
            TestHelpers.RandomUInt8,
            OCP1.EncodedLengthUInt8,
            OCP1.EncodeUInt8,
            OCP1.DecodeUInt8);
    }

    public static void TestOcaUint16(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaUint32(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaUint64(Random random)
    {
        EncodingTests.Check<System.UInt64>(
            random,
            TestHelpers.RandomUInt64,
            OCP1.EncodedLengthUInt64,
            OCP1.EncodeUInt64,
            OCP1.DecodeUInt64);
    }

    public static void TestOcaFloat32(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaFloat64(Random random)
    {
        EncodingTests.Check<System.Double>(
            random,
            TestHelpers.RandomDouble,
            OCP1.EncodedLengthDouble,
            OCP1.EncodeDouble,
            OCP1.DecodeDouble);
    }

    public static void TestOcaString(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaBitstring(Random random)
    {
        EncodingTests.Check<BitArray>(
            random,
            TestHelpers.RandomBitstring,
            OCP1.EncodedLengthBitstring,
            OCP1.EncodeBitstring,
            OCP1.DecodeBitstring);
    }

    public static void TestOcaBlob(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaLongBlob(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomLongBlob,
            OCP1.EncodedLengthLongBlob,
            OCP1.EncodeLongBlob,
            OCP1.DecodeLongBlob);
    }

    public static void TestOcaOrganizationID(Random random)
    {
        EncodingTests.Check<byte[/* 3 */]>(
            random,
            TestHelpers.RandomBlobFixedLen(3),
            OCP1.MakeEncodedLengthBlobFixedLen(3),
            OCP1.MakeEncoderBlobFixedLen(3),
            OCP1.DecoderBlobFixedLen(3));
    }

    public static void TestOcaClassID(Random random)
    {
        EncodingTests.Check<System.UInt16[]>(
            random,
            TestHelpers.RandomArray<System.UInt16>(TestHelpers.RandomUInt16),
            OCP1.MakeEncodedLengthArray<System.UInt16>(OCP1.EncodedLengthUInt16),
            OCP1.MakeEncoderArray<System.UInt16>(OCP1.EncodeUInt16),
            OCP1.DecoderArray<System.UInt16>(OCP1.DecodeUInt16));
    }

    public static void TestOcaDeviceGenericState(Random random)
    {
        EncodingTests.Check<OcaDeviceGenericState>(
            random,
            TestHelpers.RandomOcaDeviceGenericState,
            EncodersOcaDeviceGenericState.OCP1EncodedLength,
            EncodersOcaDeviceGenericState.OCP1Encode,
            EncodersOcaDeviceGenericState.OCP1Decode);
    }

    public static void TestOcaDeviceOperationalState(Random random)
    {
        EncodingTests.Check<OcaDeviceOperationalState>(
            random,
            TestHelpers.RandomOcaDeviceOperationalState,
            OcaDeviceOperationalState.OCP1EncodedLength,
            OcaDeviceOperationalState.OCP1Encoder,
            OcaDeviceOperationalState.OCP1Decode);
    }

    public static void TestOcaComponent(Random random)
    {
        EncodingTests.Check<OcaComponent>(
            random,
            TestHelpers.RandomOcaComponent,
            EncodersOcaComponent.OCP1EncodedLength,
            EncodersOcaComponent.OCP1Encode,
            EncodersOcaComponent.OCP1Decode);
    }

    public static void TestOcaVersion(Random random)
    {
        EncodingTests.Check<OcaVersion>(
            random,
            TestHelpers.RandomOcaVersion,
            OcaVersion.OCP1EncodedLength,
            OcaVersion.OCP1Encoder,
            OcaVersion.OCP1Decode);
    }

    public static void TestOcaExecutableType(Random random)
    {
        EncodingTests.Check<OcaExecutableType>(
            random,
            TestHelpers.RandomOcaExecutableType,
            EncodersOcaExecutableType.OCP1EncodedLength,
            EncodersOcaExecutableType.OCP1Encode,
            EncodersOcaExecutableType.OCP1Decode);
    }

    public static void TestOcaJobDisposition(Random random)
    {
        EncodingTests.Check<OcaJobDisposition>(
            random,
            TestHelpers.RandomOcaJobDisposition,
            EncodersOcaJobDisposition.OCP1EncodedLength,
            EncodersOcaJobDisposition.OCP1Encode,
            EncodersOcaJobDisposition.OCP1Decode);
    }

    public static void TestOcaID32(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaProgramRunMode(Random random)
    {
        EncodingTests.Check<OcaProgramRunMode>(
            random,
            TestHelpers.RandomBitSet16<OcaProgramRunMode>,
            OCP1.EncodedLengthBitSet16<OcaProgramRunMode>,
            OCP1.EncodeBitSet16<OcaProgramRunMode>,
            OCP1.DecodeBitSet16<OcaProgramRunMode>);
    }

    public static void TestOcaTime(Random random)
    {
        EncodingTests.Check<OcaTime>(
            random,
            TestHelpers.RandomOcaTime,
            OcaTime.OCP1EncodedLength,
            OcaTime.OCP1Encoder,
            OcaTime.OCP1Decode);
    }

    public static void TestOcaWhenPhysicalAbsolute(Random random)
    {
        EncodingTests.Check<OcaWhenPhysicalAbsolute>(
            random,
            TestHelpers.RandomOcaWhenPhysicalAbsolute,
            OcaWhenPhysicalAbsolute.OCP1EncodedLength,
            OcaWhenPhysicalAbsolute.OCP1Encoder,
            OcaWhenPhysicalAbsolute.OCP1Decode);
    }

    public static void TestOcaWhenPhysicalRelative(Random random)
    {
        EncodingTests.Check<OcaWhenPhysicalRelative>(
            random,
            TestHelpers.RandomOcaWhenPhysicalRelative,
            OcaWhenPhysicalRelative.OCP1EncodedLength,
            OcaWhenPhysicalRelative.OCP1Encoder,
            OcaWhenPhysicalRelative.OCP1Decode);
    }

    public static void TestOcaWhen(Random random)
    {
        EncodingTests.Check<OneOf.OneOf<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>>(
            random,
            TestHelpers.RandomVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(TestHelpers.RandomOcaWhenPhysicalAbsolute, TestHelpers.RandomOcaWhenPhysicalRelative),
            OCP1.MakeEncodedLengthVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(OcaWhenPhysicalAbsolute.OCP1EncodedLength, OcaWhenPhysicalRelative.OCP1EncodedLength),
            OCP1.MakeEncoderVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(OcaWhenPhysicalAbsolute.OCP1Encoder, OcaWhenPhysicalRelative.OCP1Encoder),
            OCP1.DecoderVariant<OcaWhenPhysicalAbsolute, OcaWhenPhysicalRelative>(OcaWhenPhysicalAbsolute.OCP1Decode, OcaWhenPhysicalRelative.OCP1Decode));
    }

    public static void TestOcaJobQueueItem(Random random)
    {
        EncodingTests.Check<OcaJobQueueItem>(
            random,
            TestHelpers.RandomOcaJobQueueItem,
            OcaJobQueueItem.OCP1EncodedLength,
            OcaJobQueueItem.OCP1Encoder,
            OcaJobQueueItem.OCP1Decode);
    }

    public static void TestOcaGenericEndState(Random random)
    {
        EncodingTests.Check<OcaGenericEndState>(
            random,
            TestHelpers.RandomOcaGenericEndState,
            EncodersOcaGenericEndState.OCP1EncodedLength,
            EncodersOcaGenericEndState.OCP1Encode,
            EncodersOcaGenericEndState.OCP1Decode);
    }

    public static void TestOcaMimeType(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaTypedBlob(Random random)
    {
        EncodingTests.Check<OcaTypedBlob>(
            random,
            TestHelpers.RandomOcaTypedBlob,
            OcaTypedBlob.OCP1EncodedLength,
            OcaTypedBlob.OCP1Encoder,
            OcaTypedBlob.OCP1Decode);
    }

    public static void TestOcaProgramResult(Random random)
    {
        EncodingTests.Check<OcaProgramResult>(
            random,
            TestHelpers.RandomOcaProgramResult,
            OcaProgramResult.OCP1EncodedLength,
            OcaProgramResult.OCP1Encoder,
            OcaProgramResult.OCP1Decode);
    }

    public static void TestOcaCommandResult(Random random)
    {
        EncodingTests.Check<OcaCommandResult>(
            random,
            TestHelpers.RandomOcaCommandResult,
            OcaCommandResult.OCP1EncodedLength,
            OcaCommandResult.OCP1Encoder,
            OcaCommandResult.OCP1Decode);
    }

    public static void TestOcaCommandSetResult(Random random)
    {
        EncodingTests.Check<OcaCommandSetResult>(
            random,
            TestHelpers.RandomOcaCommandSetResult,
            OcaCommandSetResult.OCP1EncodedLength,
            OcaCommandSetResult.OCP1Encoder,
            OcaCommandSetResult.OCP1Decode);
    }

    public static void TestOcaSecurityType(Random random)
    {
        EncodingTests.Check<OcaSecurityType>(
            random,
            TestHelpers.RandomOcaSecurityType,
            EncodersOcaSecurityType.OCP1EncodedLength,
            EncodersOcaSecurityType.OCP1Encode,
            EncodersOcaSecurityType.OCP1Decode);
    }

    public static void TestOcaLockState(Random random)
    {
        EncodingTests.Check<OcaLockState>(
            random,
            TestHelpers.RandomOcaLockState,
            EncodersOcaLockState.OCP1EncodedLength,
            EncodersOcaLockState.OCP1Encode,
            EncodersOcaLockState.OCP1Decode);
    }

    public static void TestOcaClassVersionNumber(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaClassIdentification(Random random)
    {
        EncodingTests.Check<OcaClassIdentification>(
            random,
            TestHelpers.RandomOcaClassIdentification,
            OcaClassIdentification.OCP1EncodedLength,
            OcaClassIdentification.OCP1Encoder,
            OcaClassIdentification.OCP1Decode);
    }

    public static void TestOcaONo(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaNetworkHostID(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaOPath(Random random)
    {
        EncodingTests.Check<OcaOPath>(
            random,
            TestHelpers.RandomOcaOPath,
            OcaOPath.OCP1EncodedLength,
            OcaOPath.OCP1Encoder,
            OcaOPath.OCP1Decode);
    }

    public static void TestOcaRolePath(Random random)
    {
        EncodingTests.Check<System.String[]>(
            random,
            TestHelpers.RandomArray<System.String>(TestHelpers.RandomString),
            OCP1.MakeEncodedLengthArray<System.String>(OCP1.EncodedLengthString),
            OCP1.MakeEncoderArray<System.String>(OCP1.EncodeString),
            OCP1.DecoderArray<System.String>(OCP1.DecodeString));
    }

    public static void TestOcaONoPath(Random random)
    {
        EncodingTests.Check<System.UInt32[]>(
            random,
            TestHelpers.RandomArray<System.UInt32>(TestHelpers.RandomUInt32),
            OCP1.MakeEncodedLengthArray<System.UInt32>(OCP1.EncodedLengthUInt32),
            OCP1.MakeEncoderArray<System.UInt32>(OCP1.EncodeUInt32),
            OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32));
    }

    public static void TestOcaObjectIdentification(Random random)
    {
        EncodingTests.Check<OcaObjectIdentification>(
            random,
            TestHelpers.RandomOcaObjectIdentification,
            OcaObjectIdentification.OCP1EncodedLength,
            OcaObjectIdentification.OCP1Encoder,
            OcaObjectIdentification.OCP1Decode);
    }

    public static void TestOcaMethodID(Random random)
    {
        EncodingTests.Check<OcaMethodID>(
            random,
            TestHelpers.RandomOcaMethodID,
            OcaMethodID.OCP1EncodedLength,
            OcaMethodID.OCP1Encoder,
            OcaMethodID.OCP1Decode);
    }

    public static void TestOcaPropertyID(Random random)
    {
        EncodingTests.Check<OcaPropertyID>(
            random,
            TestHelpers.RandomOcaPropertyID,
            OcaPropertyID.OCP1EncodedLength,
            OcaPropertyID.OCP1Encoder,
            OcaPropertyID.OCP1Decode);
    }

    public static void TestOcaEventID(Random random)
    {
        EncodingTests.Check<OcaEventID>(
            random,
            TestHelpers.RandomOcaEventID,
            OcaEventID.OCP1EncodedLength,
            OcaEventID.OCP1Encoder,
            OcaEventID.OCP1Decode);
    }

    public static void TestOcaPropertyDescriptor(Random random)
    {
        EncodingTests.Check<OcaPropertyDescriptor>(
            random,
            TestHelpers.RandomOcaPropertyDescriptor,
            OcaPropertyDescriptor.OCP1EncodedLength,
            OcaPropertyDescriptor.OCP1Encoder,
            OcaPropertyDescriptor.OCP1Decode);
    }

    public static void TestOcaProperty(Random random)
    {
        EncodingTests.Check<OcaProperty>(
            random,
            TestHelpers.RandomOcaProperty,
            OcaProperty.OCP1EncodedLength,
            OcaProperty.OCP1Encoder,
            OcaProperty.OCP1Decode);
    }

    public static void TestOcaCounterSetID(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaID16(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaCounterUpdate(Random random)
    {
        EncodingTests.Check<OcaCounterUpdate>(
            random,
            TestHelpers.RandomOcaCounterUpdate,
            OcaCounterUpdate.OCP1EncodedLength,
            OcaCounterUpdate.OCP1Encoder,
            OcaCounterUpdate.OCP1Decode);
    }

    public static void TestOcaStatus(Random random)
    {
        EncodingTests.Check<OcaStatus>(
            random,
            TestHelpers.RandomOcaStatus,
            EncodersOcaStatus.OCP1EncodedLength,
            EncodersOcaStatus.OCP1Encode,
            EncodersOcaStatus.OCP1Decode);
    }

    public static void TestOcaActionObjectSearchResultFlags(Random random)
    {
        EncodingTests.Check<OcaActionObjectSearchResultFlags>(
            random,
            TestHelpers.RandomBitSet16<OcaActionObjectSearchResultFlags>,
            OCP1.EncodedLengthBitSet16<OcaActionObjectSearchResultFlags>,
            OCP1.EncodeBitSet16<OcaActionObjectSearchResultFlags>,
            OCP1.DecodeBitSet16<OcaActionObjectSearchResultFlags>);
    }

    public static void TestOcaActionObjectSearchResult(Random random)
    {
        EncodingTests.Check<OcaActionObjectSearchResult>(
            random,
            TestHelpers.RandomOcaActionObjectSearchResult,
            OcaActionObjectSearchResult.OCP1EncodedLength,
            OcaActionObjectSearchResult.OCP1Encoder,
            OcaActionObjectSearchResult.OCP1Decode);
    }

    public static void TestOcaDatasetSearchResult(Random random)
    {
        EncodingTests.Check<OcaDatasetSearchResult>(
            random,
            TestHelpers.RandomOcaDatasetSearchResult,
            OcaDatasetSearchResult.OCP1EncodedLength,
            OcaDatasetSearchResult.OCP1Encoder,
            OcaDatasetSearchResult.OCP1Decode);
    }

    public static void TestOcaBlockConfigurability(Random random)
    {
        EncodingTests.Check<OcaBlockConfigurability>(
            random,
            TestHelpers.RandomBitSet16<OcaBlockConfigurability>,
            OCP1.EncodedLengthBitSet16<OcaBlockConfigurability>,
            OCP1.EncodeBitSet16<OcaBlockConfigurability>,
            OCP1.DecodeBitSet16<OcaBlockConfigurability>);
    }

    public static void TestOcaGlobalTypeIdentifier(Random random)
    {
        EncodingTests.Check<OcaGlobalTypeIdentifier>(
            random,
            TestHelpers.RandomOcaGlobalTypeIdentifier,
            OcaGlobalTypeIdentifier.OCP1EncodedLength,
            OcaGlobalTypeIdentifier.OCP1Encoder,
            OcaGlobalTypeIdentifier.OCP1Decode);
    }

    public static void TestOcaJsonValue(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaParameterRecord(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaAdaptationIdentifier(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaUUID(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaParameterMask(Random random)
    {
        EncodingTests.Check<OcaParameterMask>(
            random,
            TestHelpers.RandomBitSet16<OcaParameterMask>,
            OCP1.EncodedLengthBitSet16<OcaParameterMask>,
            OCP1.EncodeBitSet16<OcaParameterMask>,
            OCP1.DecodeBitSet16<OcaParameterMask>);
    }

    public static void TestOcaStringComparisonType(Random random)
    {
        EncodingTests.Check<OcaStringComparisonType>(
            random,
            TestHelpers.RandomOcaStringComparisonType,
            EncodersOcaStringComparisonType.OCP1EncodedLength,
            EncodersOcaStringComparisonType.OCP1Encode,
            EncodersOcaStringComparisonType.OCP1Decode);
    }

    public static void TestOcaPositionDescriptorFieldFlags(Random random)
    {
        EncodingTests.Check<OcaPositionDescriptorFieldFlags>(
            random,
            TestHelpers.RandomBitSet16<OcaPositionDescriptorFieldFlags>,
            OCP1.EncodedLengthBitSet16<OcaPositionDescriptorFieldFlags>,
            OCP1.EncodeBitSet16<OcaPositionDescriptorFieldFlags>,
            OCP1.DecodeBitSet16<OcaPositionDescriptorFieldFlags>);
    }

    public static void TestOcaPositionCoordinateSystem(Random random)
    {
        EncodingTests.Check<OcaPositionCoordinateSystem>(
            random,
            TestHelpers.RandomOcaPositionCoordinateSystem,
            EncodersOcaPositionCoordinateSystem.OCP1EncodedLength,
            EncodersOcaPositionCoordinateSystem.OCP1Encode,
            EncodersOcaPositionCoordinateSystem.OCP1Decode);
    }

    public static void TestOcaPositionDescriptor(Random random)
    {
        EncodingTests.Check<OcaPositionDescriptor>(
            random,
            TestHelpers.RandomOcaPositionDescriptor,
            OcaPositionDescriptor.OCP1EncodedLength,
            OcaPositionDescriptor.OCP1Encoder,
            OcaPositionDescriptor.OCP1Decode);
    }

    public static void TestOcaMediaStreamEndpoint(Random random)
    {
        EncodingTests.Check<OcaMediaStreamEndpoint>(
            random,
            TestHelpers.RandomOcaMediaStreamEndpoint,
            OcaMediaStreamEndpoint.OCP1EncodedLength,
            OcaMediaStreamEndpoint.OCP1Encoder,
            OcaMediaStreamEndpoint.OCP1Decode);
    }

    public static void TestOcaMediaStreamEndpointState(Random random)
    {
        EncodingTests.Check<OcaMediaStreamEndpointState>(
            random,
            TestHelpers.RandomOcaMediaStreamEndpointState,
            EncodersOcaMediaStreamEndpointState.OCP1EncodedLength,
            EncodersOcaMediaStreamEndpointState.OCP1Encode,
            EncodersOcaMediaStreamEndpointState.OCP1Decode);
    }

    public static void TestOcaMediaStreamEndpointStatus(Random random)
    {
        EncodingTests.Check<OcaMediaStreamEndpointStatus>(
            random,
            TestHelpers.RandomOcaMediaStreamEndpointStatus,
            OcaMediaStreamEndpointStatus.OCP1EncodedLength,
            OcaMediaStreamEndpointStatus.OCP1Encoder,
            OcaMediaStreamEndpointStatus.OCP1Decode);
    }

    public static void TestOcaMediaStreamEndpointCommand(Random random)
    {
        EncodingTests.Check<OcaMediaStreamEndpointCommand>(
            random,
            TestHelpers.RandomOcaMediaStreamEndpointCommand,
            EncodersOcaMediaStreamEndpointCommand.OCP1EncodedLength,
            EncodersOcaMediaStreamEndpointCommand.OCP1Encode,
            EncodersOcaMediaStreamEndpointCommand.OCP1Decode);
    }

    public static void TestOcaMediaStreamModeCapabilityDirection(Random random)
    {
        EncodingTests.Check<OcaMediaStreamModeCapabilityDirection>(
            random,
            TestHelpers.RandomBitSet16<OcaMediaStreamModeCapabilityDirection>,
            OCP1.EncodedLengthBitSet16<OcaMediaStreamModeCapabilityDirection>,
            OCP1.EncodeBitSet16<OcaMediaStreamModeCapabilityDirection>,
            OCP1.DecodeBitSet16<OcaMediaStreamModeCapabilityDirection>);
    }

    public static void TestOcaMediaStreamModeCapability(Random random)
    {
        EncodingTests.Check<OcaMediaStreamModeCapability>(
            random,
            TestHelpers.RandomOcaMediaStreamModeCapability,
            OcaMediaStreamModeCapability.OCP1EncodedLength,
            OcaMediaStreamModeCapability.OCP1Encoder,
            OcaMediaStreamModeCapability.OCP1Decode);
    }

    public static void TestOcaMediaTransportSessionID(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaMediaTransportSessionConnectionID(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaMediaTransportSessionConnection(Random random)
    {
        EncodingTests.Check<OcaMediaTransportSessionConnection>(
            random,
            TestHelpers.RandomOcaMediaTransportSessionConnection,
            OcaMediaTransportSessionConnection.OCP1EncodedLength,
            OcaMediaTransportSessionConnection.OCP1Encoder,
            OcaMediaTransportSessionConnection.OCP1Decode);
    }

    public static void TestOcaMediaTransportSessionConnectionState(Random random)
    {
        EncodingTests.Check<OcaMediaTransportSessionConnectionState>(
            random,
            TestHelpers.RandomOcaMediaTransportSessionConnectionState,
            OcaMediaTransportSessionConnectionState.OCP1EncodedLength,
            OcaMediaTransportSessionConnectionState.OCP1Encoder,
            OcaMediaTransportSessionConnectionState.OCP1Decode);
    }

    public static void TestOcaMediaTransportSession(Random random)
    {
        EncodingTests.Check<OcaMediaTransportSession>(
            random,
            TestHelpers.RandomOcaMediaTransportSession,
            OcaMediaTransportSession.OCP1EncodedLength,
            OcaMediaTransportSession.OCP1Encoder,
            OcaMediaTransportSession.OCP1Decode);
    }

    public static void TestOcaMediaTransportSessionState(Random random)
    {
        EncodingTests.Check<OcaMediaTransportSessionState>(
            random,
            TestHelpers.RandomOcaMediaTransportSessionState,
            EncodersOcaMediaTransportSessionState.OCP1EncodedLength,
            EncodersOcaMediaTransportSessionState.OCP1Encode,
            EncodersOcaMediaTransportSessionState.OCP1Decode);
    }

    public static void TestOcaMediaTransportSessionStatus(Random random)
    {
        EncodingTests.Check<OcaMediaTransportSessionStatus>(
            random,
            TestHelpers.RandomOcaMediaTransportSessionStatus,
            OcaMediaTransportSessionStatus.OCP1EncodedLength,
            OcaMediaTransportSessionStatus.OCP1Encoder,
            OcaMediaTransportSessionStatus.OCP1Decode);
    }

    public static void TestOcaIOSessionHandle(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaLogSeverityLevel(Random random)
    {
        EncodingTests.Check<System.Int32>(
            random,
            TestHelpers.RandomInt32,
            OCP1.EncodedLengthInt32,
            OCP1.EncodeInt32,
            OCP1.DecodeInt32);
    }

    public static void TestOcaLogRecord(Random random)
    {
        EncodingTests.Check<OcaLogRecord>(
            random,
            TestHelpers.RandomOcaLogRecord,
            OcaLogRecord.OCP1EncodedLength,
            OcaLogRecord.OCP1Encoder,
            OcaLogRecord.OCP1Decode);
    }

    public static void TestOcaLogFilter(Random random)
    {
        EncodingTests.Check<OcaLogFilter>(
            random,
            TestHelpers.RandomOcaLogFilter,
            OcaLogFilter.OCP1EncodedLength,
            OcaLogFilter.OCP1Encoder,
            OcaLogFilter.OCP1Decode);
    }

    public static void TestOcaMediaPlayOption(Random random)
    {
        EncodingTests.Check<OcaMediaPlayOption>(
            random,
            TestHelpers.RandomOcaMediaPlayOption,
            EncodersOcaMediaPlayOption.OCP1EncodedLength,
            EncodersOcaMediaPlayOption.OCP1Encode,
            EncodersOcaMediaPlayOption.OCP1Decode);
    }

    public static void TestOcaMediaRecorderPlayerState(Random random)
    {
        EncodingTests.Check<OcaMediaRecorderPlayerState>(
            random,
            TestHelpers.RandomOcaMediaRecorderPlayerState,
            EncodersOcaMediaRecorderPlayerState.OCP1EncodedLength,
            EncodersOcaMediaRecorderPlayerState.OCP1Encode,
            EncodersOcaMediaRecorderPlayerState.OCP1Decode);
    }

    public static void TestOcaMediaAccessMode(Random random)
    {
        EncodingTests.Check<OcaMediaAccessMode>(
            random,
            TestHelpers.RandomOcaMediaAccessMode,
            EncodersOcaMediaAccessMode.OCP1EncodedLength,
            EncodersOcaMediaAccessMode.OCP1Encode,
            EncodersOcaMediaAccessMode.OCP1Decode);
    }

    public static void TestOcaMediaTrackFunction(Random random)
    {
        EncodingTests.Check<OcaMediaTrackFunction>(
            random,
            TestHelpers.RandomBitSet16<OcaMediaTrackFunction>,
            OCP1.EncodedLengthBitSet16<OcaMediaTrackFunction>,
            OCP1.EncodeBitSet16<OcaMediaTrackFunction>,
            OCP1.DecodeBitSet16<OcaMediaTrackFunction>);
    }

    public static void TestOcaMediaVolumePositionType(Random random)
    {
        EncodingTests.Check<OcaMediaVolumePositionType>(
            random,
            TestHelpers.RandomOcaMediaVolumePositionType,
            EncodersOcaMediaVolumePositionType.OCP1EncodedLength,
            EncodersOcaMediaVolumePositionType.OCP1Encode,
            EncodersOcaMediaVolumePositionType.OCP1Decode);
    }

    public static void TestOcaMediaVolumePosition(Random random)
    {
        EncodingTests.Check<OcaMediaVolumePosition>(
            random,
            TestHelpers.RandomOcaMediaVolumePosition,
            OcaMediaVolumePosition.OCP1EncodedLength,
            OcaMediaVolumePosition.OCP1Encoder,
            OcaMediaVolumePosition.OCP1Decode);
    }

    public static void TestOcaCommand(Random random)
    {
        EncodingTests.Check<OcaCommand>(
            random,
            TestHelpers.RandomOcaCommand,
            OcaCommand.OCP1EncodedLength,
            OcaCommand.OCP1Encoder,
            OcaCommand.OCP1Decode);
    }

    public static void TestOcaManagerDescriptor(Random random)
    {
        EncodingTests.Check<OcaManagerDescriptor>(
            random,
            TestHelpers.RandomOcaManagerDescriptor,
            OcaManagerDescriptor.OCP1EncodedLength,
            OcaManagerDescriptor.OCP1Encoder,
            OcaManagerDescriptor.OCP1Decode);
    }

    public static void TestOcaManufacturer(Random random)
    {
        EncodingTests.Check<OcaManufacturer>(
            random,
            TestHelpers.RandomOcaManufacturer,
            OcaManufacturer.OCP1EncodedLength,
            OcaManufacturer.OCP1Encoder,
            OcaManufacturer.OCP1Decode);
    }

    public static void TestOcaProduct(Random random)
    {
        EncodingTests.Check<OcaProduct>(
            random,
            TestHelpers.RandomOcaProduct,
            OcaProduct.OCP1EncodedLength,
            OcaProduct.OCP1Encoder,
            OcaProduct.OCP1Decode);
    }

    public static void TestOcaDeviceState(Random random)
    {
        EncodingTests.Check<OcaDeviceState>(
            random,
            TestHelpers.RandomBitSet16<OcaDeviceState>,
            OCP1.EncodedLengthBitSet16<OcaDeviceState>,
            OCP1.EncodeBitSet16<OcaDeviceState>,
            OCP1.DecodeBitSet16<OcaDeviceState>);
    }

    public static void TestOcaModelGUID(Random random)
    {
        EncodingTests.Check<OcaModelGUID>(
            random,
            TestHelpers.RandomOcaModelGUID,
            OcaModelGUID.OCP1EncodedLength,
            OcaModelGUID.OCP1Encoder,
            OcaModelGUID.OCP1Decode);
    }

    public static void TestOcaModelDescription(Random random)
    {
        EncodingTests.Check<OcaModelDescription>(
            random,
            TestHelpers.RandomOcaModelDescription,
            OcaModelDescription.OCP1EncodedLength,
            OcaModelDescription.OCP1Encoder,
            OcaModelDescription.OCP1Decode);
    }

    public static void TestOcaResetCause(Random random)
    {
        EncodingTests.Check<OcaResetCause>(
            random,
            TestHelpers.RandomOcaResetCause,
            EncodersOcaResetCause.OCP1EncodedLength,
            EncodersOcaResetCause.OCP1Encode,
            EncodersOcaResetCause.OCP1Decode);
    }

    public static void TestOcaPowerState(Random random)
    {
        EncodingTests.Check<OcaPowerState>(
            random,
            TestHelpers.RandomOcaPowerState,
            EncodersOcaPowerState.OCP1EncodedLength,
            EncodersOcaPowerState.OCP1Encode,
            EncodersOcaPowerState.OCP1Decode);
    }

    public static void TestOcaEvent(Random random)
    {
        EncodingTests.Check<OcaEvent>(
            random,
            TestHelpers.RandomOcaEvent,
            OcaEvent.OCP1EncodedLength,
            OcaEvent.OCP1Encoder,
            OcaEvent.OCP1Decode);
    }

    public static void TestOcaMethod(Random random)
    {
        EncodingTests.Check<OcaMethod>(
            random,
            TestHelpers.RandomOcaMethod,
            OcaMethod.OCP1EncodedLength,
            OcaMethod.OCP1Encoder,
            OcaMethod.OCP1Decode);
    }

    public static void TestOcaGroupException(Random random)
    {
        EncodingTests.Check<OcaGroupException>(
            random,
            TestHelpers.RandomOcaGroupException,
            OcaGroupException.OCP1EncodedLength,
            OcaGroupException.OCP1Encoder,
            OcaGroupException.OCP1Decode);
    }

    public static void TestOcaPropertyChangeType(Random random)
    {
        EncodingTests.Check<OcaPropertyChangeType>(
            random,
            TestHelpers.RandomOcaPropertyChangeType,
            EncodersOcaPropertyChangeType.OCP1EncodedLength,
            EncodersOcaPropertyChangeType.OCP1Encode,
            EncodersOcaPropertyChangeType.OCP1Decode);
    }

    public static void TestOcaLibVolID(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaMediaConnectorElement(Random random)
    {
        EncodingTests.Check<OcaMediaConnectorElement>(
            random,
            TestHelpers.RandomBitSet16<OcaMediaConnectorElement>,
            OCP1.EncodedLengthBitSet16<OcaMediaConnectorElement>,
            OCP1.EncodeBitSet16<OcaMediaConnectorElement>,
            OCP1.DecodeBitSet16<OcaMediaConnectorElement>);
    }

    public static void TestOcaMediaConnectorID(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaMediaConnectorState(Random random)
    {
        EncodingTests.Check<OcaMediaConnectorState>(
            random,
            TestHelpers.RandomOcaMediaConnectorState,
            EncodersOcaMediaConnectorState.OCP1EncodedLength,
            EncodersOcaMediaConnectorState.OCP1Encode,
            EncodersOcaMediaConnectorState.OCP1Decode);
    }

    public static void TestOcaMediaConnectorStatus(Random random)
    {
        EncodingTests.Check<OcaMediaConnectorStatus>(
            random,
            TestHelpers.RandomOcaMediaConnectorStatus,
            OcaMediaConnectorStatus.OCP1EncodedLength,
            OcaMediaConnectorStatus.OCP1Encoder,
            OcaMediaConnectorStatus.OCP1Decode);
    }

    public static void TestOcaTaskID(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaTaskState(Random random)
    {
        EncodingTests.Check<OcaTaskState>(
            random,
            TestHelpers.RandomOcaTaskState,
            EncodersOcaTaskState.OCP1EncodedLength,
            EncodersOcaTaskState.OCP1Encode,
            EncodersOcaTaskState.OCP1Decode);
    }

    public static void TestOcaTaskStatus(Random random)
    {
        EncodingTests.Check<OcaTaskStatus>(
            random,
            TestHelpers.RandomOcaTaskStatus,
            OcaTaskStatus.OCP1EncodedLength,
            OcaTaskStatus.OCP1Encoder,
            OcaTaskStatus.OCP1Decode);
    }

    public static void TestOcaLibVolIdentifier(Random random)
    {
        EncodingTests.Check<OcaLibVolIdentifier>(
            random,
            TestHelpers.RandomOcaLibVolIdentifier,
            OcaLibVolIdentifier.OCP1EncodedLength,
            OcaLibVolIdentifier.OCP1Encoder,
            OcaLibVolIdentifier.OCP1Decode);
    }

    public static void TestOcaDB(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaDBFS(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaPortID(Random random)
    {
        EncodingTests.Check<OcaPortID>(
            random,
            TestHelpers.RandomOcaPortID,
            OcaPortID.OCP1EncodedLength,
            OcaPortID.OCP1Encoder,
            OcaPortID.OCP1Decode);
    }

    public static void TestOcaMediaFrameFormat(Random random)
    {
        EncodingTests.Check<OcaMediaFrameFormat>(
            random,
            TestHelpers.RandomOcaMediaFrameFormat,
            EncodersOcaMediaFrameFormat.OCP1EncodedLength,
            EncodersOcaMediaFrameFormat.OCP1Encode,
            EncodersOcaMediaFrameFormat.OCP1Decode);
    }

    public static void TestOcaMediaStreamMode(Random random)
    {
        EncodingTests.Check<OcaMediaStreamMode>(
            random,
            TestHelpers.RandomOcaMediaStreamMode,
            OcaMediaStreamMode.OCP1EncodedLength,
            OcaMediaStreamMode.OCP1Encoder,
            OcaMediaStreamMode.OCP1Decode);
    }

    public static void TestOcaMediaStreamCastMode(Random random)
    {
        EncodingTests.Check<OcaMediaStreamCastMode>(
            random,
            TestHelpers.RandomOcaMediaStreamCastMode,
            EncodersOcaMediaStreamCastMode.OCP1EncodedLength,
            EncodersOcaMediaStreamCastMode.OCP1Encode,
            EncodersOcaMediaStreamCastMode.OCP1Decode);
    }

    public static void TestOcaMediaStreamParameters(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaMediaConnection(Random random)
    {
        EncodingTests.Check<OcaMediaConnection>(
            random,
            TestHelpers.RandomOcaMediaConnection,
            OcaMediaConnection.OCP1EncodedLength,
            OcaMediaConnection.OCP1Encoder,
            OcaMediaConnection.OCP1Decode);
    }

    public static void TestOcaMediaCodingSchemeID(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaMediaCoding(Random random)
    {
        EncodingTests.Check<OcaMediaCoding>(
            random,
            TestHelpers.RandomOcaMediaCoding,
            OcaMediaCoding.OCP1EncodedLength,
            OcaMediaCoding.OCP1Encoder,
            OcaMediaCoding.OCP1Decode);
    }

    public static void TestOcaMediaSourceConnector(Random random)
    {
        EncodingTests.Check<OcaMediaSourceConnector>(
            random,
            TestHelpers.RandomOcaMediaSourceConnector,
            OcaMediaSourceConnector.OCP1EncodedLength,
            OcaMediaSourceConnector.OCP1Encoder,
            OcaMediaSourceConnector.OCP1Decode);
    }

    public static void TestOcaMediaSinkConnector(Random random)
    {
        EncodingTests.Check<OcaMediaSinkConnector>(
            random,
            TestHelpers.RandomOcaMediaSinkConnector,
            OcaMediaSinkConnector.OCP1EncodedLength,
            OcaMediaSinkConnector.OCP1Encoder,
            OcaMediaSinkConnector.OCP1Decode);
    }

    public static void TestOcaGrouperStatusChangeType(Random random)
    {
        EncodingTests.Check<OcaGrouperStatusChangeType>(
            random,
            TestHelpers.RandomOcaGrouperStatusChangeType,
            EncodersOcaGrouperStatusChangeType.OCP1EncodedLength,
            EncodersOcaGrouperStatusChangeType.OCP1Encode,
            EncodersOcaGrouperStatusChangeType.OCP1Decode);
    }

    public static void TestOcaNotificationDeliveryMode(Random random)
    {
        EncodingTests.Check<OcaNotificationDeliveryMode>(
            random,
            TestHelpers.RandomOcaNotificationDeliveryMode,
            EncodersOcaNotificationDeliveryMode.OCP1EncodedLength,
            EncodersOcaNotificationDeliveryMode.OCP1Encode,
            EncodersOcaNotificationDeliveryMode.OCP1Decode);
    }

    public static void TestOcaSubscriptionManagerState(Random random)
    {
        EncodingTests.Check<OcaSubscriptionManagerState>(
            random,
            TestHelpers.RandomOcaSubscriptionManagerState,
            EncodersOcaSubscriptionManagerState.OCP1EncodedLength,
            EncodersOcaSubscriptionManagerState.OCP1Encode,
            EncodersOcaSubscriptionManagerState.OCP1Decode);
    }

    public static void TestOcaDBz(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaDBr(Random random)
    {
        EncodingTests.Check<OcaDBr>(
            random,
            TestHelpers.RandomOcaDBr,
            OcaDBr.OCP1EncodedLength,
            OcaDBr.OCP1Encoder,
            OcaDBr.OCP1Decode);
    }

    public static void TestOcaDBV(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaDBu(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaVoltage(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaCurrent(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaImpedance(Random random)
    {
        EncodingTests.Check<OcaImpedance>(
            random,
            TestHelpers.RandomOcaImpedance,
            OcaImpedance.OCP1EncodedLength,
            OcaImpedance.OCP1Encoder,
            OcaImpedance.OCP1Decode);
    }

    public static void TestOcaMuteState(Random random)
    {
        EncodingTests.Check<OcaMuteState>(
            random,
            TestHelpers.RandomOcaMuteState,
            EncodersOcaMuteState.OCP1EncodedLength,
            EncodersOcaMuteState.OCP1Encode,
            EncodersOcaMuteState.OCP1Decode);
    }

    public static void TestOcaPolarityState(Random random)
    {
        EncodingTests.Check<OcaPolarityState>(
            random,
            TestHelpers.RandomOcaPolarityState,
            EncodersOcaPolarityState.OCP1EncodedLength,
            EncodersOcaPolarityState.OCP1Encode,
            EncodersOcaPolarityState.OCP1Decode);
    }

    public static void TestOcaDelayUnit(Random random)
    {
        EncodingTests.Check<OcaDelayUnit>(
            random,
            TestHelpers.RandomOcaDelayUnit,
            EncodersOcaDelayUnit.OCP1EncodedLength,
            EncodersOcaDelayUnit.OCP1Encode,
            EncodersOcaDelayUnit.OCP1Decode);
    }

    public static void TestOcaDelayValue(Random random)
    {
        EncodingTests.Check<OcaDelayValue>(
            random,
            TestHelpers.RandomOcaDelayValue,
            OcaDelayValue.OCP1EncodedLength,
            OcaDelayValue.OCP1Encoder,
            OcaDelayValue.OCP1Decode);
    }

    public static void TestOcaFrequency(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaTransferFunction(Random random)
    {
        EncodingTests.Check<OcaTransferFunction>(
            random,
            TestHelpers.RandomOcaTransferFunction,
            OcaTransferFunction.OCP1EncodedLength,
            OcaTransferFunction.OCP1Encoder,
            OcaTransferFunction.OCP1Decode);
    }

    public static void TestOcaPeriod(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaClassicalFilterShape(Random random)
    {
        EncodingTests.Check<OcaClassicalFilterShape>(
            random,
            TestHelpers.RandomOcaClassicalFilterShape,
            EncodersOcaClassicalFilterShape.OCP1EncodedLength,
            EncodersOcaClassicalFilterShape.OCP1Encode,
            EncodersOcaClassicalFilterShape.OCP1Decode);
    }

    public static void TestOcaFilterPassband(Random random)
    {
        EncodingTests.Check<OcaFilterPassband>(
            random,
            TestHelpers.RandomOcaFilterPassband,
            EncodersOcaFilterPassband.OCP1EncodedLength,
            EncodersOcaFilterPassband.OCP1Encode,
            EncodersOcaFilterPassband.OCP1Decode);
    }

    public static void TestOcaParametricEQShape(Random random)
    {
        EncodingTests.Check<OcaParametricEQShape>(
            random,
            TestHelpers.RandomOcaParametricEQShape,
            EncodersOcaParametricEQShape.OCP1EncodedLength,
            EncodersOcaParametricEQShape.OCP1Encode,
            EncodersOcaParametricEQShape.OCP1Decode);
    }

    public static void TestOcaDynamicsFunction(Random random)
    {
        EncodingTests.Check<OcaDynamicsFunction>(
            random,
            TestHelpers.RandomOcaDynamicsFunction,
            EncodersOcaDynamicsFunction.OCP1EncodedLength,
            EncodersOcaDynamicsFunction.OCP1Encode,
            EncodersOcaDynamicsFunction.OCP1Decode);
    }

    public static void TestOcaPilotToneDetectorSpec(Random random)
    {
        EncodingTests.Check<OcaPilotToneDetectorSpec>(
            random,
            TestHelpers.RandomOcaPilotToneDetectorSpec,
            OcaPilotToneDetectorSpec.OCP1EncodedLength,
            OcaPilotToneDetectorSpec.OCP1Encoder,
            OcaPilotToneDetectorSpec.OCP1Decode);
    }

    public static void TestOcaWaveformType(Random random)
    {
        EncodingTests.Check<OcaWaveformType>(
            random,
            TestHelpers.RandomOcaWaveformType,
            EncodersOcaWaveformType.OCP1EncodedLength,
            EncodersOcaWaveformType.OCP1Encode,
            EncodersOcaWaveformType.OCP1Decode);
    }

    public static void TestOcaSweepType(Random random)
    {
        EncodingTests.Check<OcaSweepType>(
            random,
            TestHelpers.RandomOcaSweepType,
            EncodersOcaSweepType.OCP1EncodedLength,
            EncodersOcaSweepType.OCP1Encode,
            EncodersOcaSweepType.OCP1Decode);
    }

    public static void TestOcaMediaStreamEndpointID(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaTimeDeliveryParameters_StreamEndpoint(Random random)
    {
        EncodingTests.Check<OcaTimeDeliveryParameters_StreamEndpoint>(
            random,
            TestHelpers.RandomOcaTimeDeliveryParameters_StreamEndpoint,
            OcaTimeDeliveryParameters_StreamEndpoint.OCP1EncodedLength,
            OcaTimeDeliveryParameters_StreamEndpoint.OCP1Encoder,
            OcaTimeDeliveryParameters_StreamEndpoint.OCP1Decode);
    }

    public static void TestOcaIODirection(Random random)
    {
        EncodingTests.Check<OcaIODirection>(
            random,
            TestHelpers.RandomOcaIODirection,
            EncodersOcaIODirection.OCP1EncodedLength,
            EncodersOcaIODirection.OCP1Encode,
            EncodersOcaIODirection.OCP1Decode);
    }

    public static void TestOcaAdaptationData(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaUnitOfMeasure(Random random)
    {
        EncodingTests.Check<OcaUnitOfMeasure>(
            random,
            TestHelpers.RandomOcaUnitOfMeasure,
            EncodersOcaUnitOfMeasure.OCP1EncodedLength,
            EncodersOcaUnitOfMeasure.OCP1Encode,
            EncodersOcaUnitOfMeasure.OCP1Decode);
    }

    public static void TestOcaPresentationUnit(Random random)
    {
        EncodingTests.Check<OcaPresentationUnit>(
            random,
            TestHelpers.RandomOcaPresentationUnit,
            EncodersOcaPresentationUnit.OCP1EncodedLength,
            EncodersOcaPresentationUnit.OCP1Encode,
            EncodersOcaPresentationUnit.OCP1Decode);
    }

    public static void TestOcaMatrixCoordinates(Random random)
    {
        EncodingTests.Check<OcaMatrixCoordinates>(
            random,
            TestHelpers.RandomOcaMatrixCoordinates,
            OcaMatrixCoordinates.OCP1EncodedLength,
            OcaMatrixCoordinates.OCP1Encoder,
            OcaMatrixCoordinates.OCP1Decode);
    }

    public static void TestOcaMatrixCommand(Random random)
    {
        EncodingTests.Check<OcaMatrixCommand>(
            random,
            TestHelpers.RandomOcaMatrixCommand,
            OcaMatrixCommand.OCP1EncodedLength,
            OcaMatrixCommand.OCP1Encoder,
            OcaMatrixCommand.OCP1Decode);
    }

    public static void TestOcaTemperature(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaLevelDetectionLaw(Random random)
    {
        EncodingTests.Check<OcaLevelDetectionLaw>(
            random,
            TestHelpers.RandomOcaLevelDetectionLaw,
            EncodersOcaLevelDetectionLaw.OCP1EncodedLength,
            EncodersOcaLevelDetectionLaw.OCP1Encode,
            EncodersOcaLevelDetectionLaw.OCP1Decode);
    }

    public static void TestOcaSensorReadingState(Random random)
    {
        EncodingTests.Check<OcaSensorReadingState>(
            random,
            TestHelpers.RandomOcaSensorReadingState,
            EncodersOcaSensorReadingState.OCP1EncodedLength,
            EncodersOcaSensorReadingState.OCP1Encode,
            EncodersOcaSensorReadingState.OCP1Decode);
    }

    public static void TestOcaLevelMeterLaw(Random random)
    {
        EncodingTests.Check<OcaLevelMeterLaw>(
            random,
            TestHelpers.RandomOcaLevelMeterLaw,
            EncodersOcaLevelMeterLaw.OCP1EncodedLength,
            EncodersOcaLevelMeterLaw.OCP1Encode,
            EncodersOcaLevelMeterLaw.OCP1Decode);
    }

    public static void TestOcaSamplingRateConverterType(Random random)
    {
        EncodingTests.Check<OcaSamplingRateConverterType>(
            random,
            TestHelpers.RandomOcaSamplingRateConverterType,
            EncodersOcaSamplingRateConverterType.OCP1EncodedLength,
            EncodersOcaSamplingRateConverterType.OCP1Encode,
            EncodersOcaSamplingRateConverterType.OCP1Decode);
    }

    public static void TestOcaPortClockMapEntry(Random random)
    {
        EncodingTests.Check<OcaPortClockMapEntry>(
            random,
            TestHelpers.RandomOcaPortClockMapEntry,
            OcaPortClockMapEntry.OCP1EncodedLength,
            OcaPortClockMapEntry.OCP1Encoder,
            OcaPortClockMapEntry.OCP1Decode);
    }

    public static void TestOcaPortIdentification(Random random)
    {
        EncodingTests.Check<OcaPortIdentification>(
            random,
            TestHelpers.RandomOcaPortIdentification,
            OcaPortIdentification.OCP1EncodedLength,
            OcaPortIdentification.OCP1Encoder,
            OcaPortIdentification.OCP1Decode);
    }

    public static void TestOcaBlockMember(Random random)
    {
        EncodingTests.Check<OcaBlockMember>(
            random,
            TestHelpers.RandomOcaBlockMember,
            OcaBlockMember.OCP1EncodedLength,
            OcaBlockMember.OCP1Encoder,
            OcaBlockMember.OCP1Decode);
    }

    public static void TestOcaPort(Random random)
    {
        EncodingTests.Check<OcaPort>(
            random,
            TestHelpers.RandomOcaPort,
            OcaPort.OCP1EncodedLength,
            OcaPort.OCP1Encoder,
            OcaPort.OCP1Decode);
    }

    public static void TestOcaSignalPath(Random random)
    {
        EncodingTests.Check<OcaSignalPath>(
            random,
            TestHelpers.RandomOcaSignalPath,
            OcaSignalPath.OCP1EncodedLength,
            OcaSignalPath.OCP1Encoder,
            OcaSignalPath.OCP1Decode);
    }

    public static void TestOcaProtoONo(Random random)
    {
        EncodingTests.Check<System.UInt32>(
            random,
            TestHelpers.RandomUInt32,
            OCP1.EncodedLengthUInt32,
            OCP1.EncodeUInt32,
            OCP1.DecodeUInt32);
    }

    public static void TestOcaProtoMember(Random random)
    {
        EncodingTests.Check<OcaProtoMember>(
            random,
            TestHelpers.RandomOcaProtoMember,
            OcaProtoMember.OCP1EncodedLength,
            OcaProtoMember.OCP1Encoder,
            OcaProtoMember.OCP1Decode);
    }

    public static void TestOcaProtoObjectIdentification(Random random)
    {
        EncodingTests.Check<OcaProtoObjectIdentification>(
            random,
            TestHelpers.RandomOcaProtoObjectIdentification,
            OcaProtoObjectIdentification.OCP1EncodedLength,
            OcaProtoObjectIdentification.OCP1Encoder,
            OcaProtoObjectIdentification.OCP1Decode);
    }

    public static void TestOcaProtoPortID(Random random)
    {
        EncodingTests.Check<OcaProtoPortID>(
            random,
            TestHelpers.RandomOcaProtoPortID,
            OcaProtoPortID.OCP1EncodedLength,
            OcaProtoPortID.OCP1Encoder,
            OcaProtoPortID.OCP1Decode);
    }

    public static void TestOcaProtoPort(Random random)
    {
        EncodingTests.Check<OcaProtoPort>(
            random,
            TestHelpers.RandomOcaProtoPort,
            OcaProtoPort.OCP1EncodedLength,
            OcaProtoPort.OCP1Encoder,
            OcaProtoPort.OCP1Decode);
    }

    public static void TestOcaProtoPortClockMapEntry(Random random)
    {
        EncodingTests.Check<OcaProtoPortClockMapEntry>(
            random,
            TestHelpers.RandomOcaProtoPortClockMapEntry,
            OcaProtoPortClockMapEntry.OCP1EncodedLength,
            OcaProtoPortClockMapEntry.OCP1Encoder,
            OcaProtoPortClockMapEntry.OCP1Decode);
    }

    public static void TestOcaProtoSignalPath(Random random)
    {
        EncodingTests.Check<OcaProtoSignalPath>(
            random,
            TestHelpers.RandomOcaProtoSignalPath,
            OcaProtoSignalPath.OCP1EncodedLength,
            OcaProtoSignalPath.OCP1Encoder,
            OcaProtoSignalPath.OCP1Decode);
    }

    public static void TestOcaMatrixCoordinate(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaObjectSearchResult(Random random)
    {
        EncodingTests.Check<OcaObjectSearchResult>(
            random,
            TestHelpers.RandomOcaObjectSearchResult,
            OcaObjectSearchResult.OCP1EncodedLength,
            OcaObjectSearchResult.OCP1Encoder,
            OcaObjectSearchResult.OCP1Decode);
    }

    public static void TestOcaObjectSearchResultFlags(Random random)
    {
        EncodingTests.Check<OcaObjectSearchResultFlags>(
            random,
            TestHelpers.RandomBitSet16<OcaObjectSearchResultFlags>,
            OCP1.EncodedLengthBitSet16<OcaObjectSearchResultFlags>,
            OCP1.EncodeBitSet16<OcaObjectSearchResultFlags>,
            OCP1.DecodeBitSet16<OcaObjectSearchResultFlags>);
    }

    public static void TestOcaGrouperGroup(Random random)
    {
        EncodingTests.Check<OcaGrouperGroup>(
            random,
            TestHelpers.RandomOcaGrouperGroup,
            OcaGrouperGroup.OCP1EncodedLength,
            OcaGrouperGroup.OCP1Encoder,
            OcaGrouperGroup.OCP1Decode);
    }

    public static void TestOcaGrouperCitizen(Random random)
    {
        EncodingTests.Check<OcaGrouperCitizen>(
            random,
            TestHelpers.RandomOcaGrouperCitizen,
            OcaGrouperCitizen.OCP1EncodedLength,
            OcaGrouperCitizen.OCP1Encoder,
            OcaGrouperCitizen.OCP1Decode);
    }

    public static void TestOcaGrouperEnrollment(Random random)
    {
        EncodingTests.Check<OcaGrouperEnrollment>(
            random,
            TestHelpers.RandomOcaGrouperEnrollment,
            OcaGrouperEnrollment.OCP1EncodedLength,
            OcaGrouperEnrollment.OCP1Encoder,
            OcaGrouperEnrollment.OCP1Decode);
    }

    public static void TestOcaGrouperMode(Random random)
    {
        EncodingTests.Check<OcaGrouperMode>(
            random,
            TestHelpers.RandomOcaGrouperMode,
            EncodersOcaGrouperMode.OCP1EncodedLength,
            EncodersOcaGrouperMode.OCP1Encode,
            EncodersOcaGrouperMode.OCP1Decode);
    }

    public static void TestOcaObserverState(Random random)
    {
        EncodingTests.Check<OcaObserverState>(
            random,
            TestHelpers.RandomOcaObserverState,
            EncodersOcaObserverState.OCP1EncodedLength,
            EncodersOcaObserverState.OCP1Encode,
            EncodersOcaObserverState.OCP1Decode);
    }

    public static void TestOcaRelationalOperator(Random random)
    {
        EncodingTests.Check<OcaRelationalOperator>(
            random,
            TestHelpers.RandomOcaRelationalOperator,
            EncodersOcaRelationalOperator.OCP1EncodedLength,
            EncodersOcaRelationalOperator.OCP1Encode,
            EncodersOcaRelationalOperator.OCP1Decode);
    }

    public static void TestOcaConstructionParameter(Random random)
    {
        EncodingTests.Check<OcaConstructionParameter>(
            random,
            TestHelpers.RandomOcaConstructionParameter,
            OcaConstructionParameter.OCP1EncodedLength,
            OcaConstructionParameter.OCP1Encoder,
            OcaConstructionParameter.OCP1Decode);
    }

    public static void TestOcaPowerSupplyType(Random random)
    {
        EncodingTests.Check<OcaPowerSupplyType>(
            random,
            TestHelpers.RandomOcaPowerSupplyType,
            EncodersOcaPowerSupplyType.OCP1EncodedLength,
            EncodersOcaPowerSupplyType.OCP1Encode,
            EncodersOcaPowerSupplyType.OCP1Decode);
    }

    public static void TestOcaPowerSupplyLocation(Random random)
    {
        EncodingTests.Check<OcaPowerSupplyLocation>(
            random,
            TestHelpers.RandomOcaPowerSupplyLocation,
            EncodersOcaPowerSupplyLocation.OCP1EncodedLength,
            EncodersOcaPowerSupplyLocation.OCP1Encode,
            EncodersOcaPowerSupplyLocation.OCP1Decode);
    }

    public static void TestOcaPowerSupplyState(Random random)
    {
        EncodingTests.Check<OcaPowerSupplyState>(
            random,
            TestHelpers.RandomOcaPowerSupplyState,
            EncodersOcaPowerSupplyState.OCP1EncodedLength,
            EncodersOcaPowerSupplyState.OCP1Encode,
            EncodersOcaPowerSupplyState.OCP1Decode);
    }

    public static void TestOcaRamperCommand(Random random)
    {
        EncodingTests.Check<OcaRamperCommand>(
            random,
            TestHelpers.RandomOcaRamperCommand,
            EncodersOcaRamperCommand.OCP1EncodedLength,
            EncodersOcaRamperCommand.OCP1Encode,
            EncodersOcaRamperCommand.OCP1Decode);
    }

    public static void TestOcaRamperState(Random random)
    {
        EncodingTests.Check<OcaRamperState>(
            random,
            TestHelpers.RandomOcaRamperState,
            EncodersOcaRamperState.OCP1EncodedLength,
            EncodersOcaRamperState.OCP1Encode,
            EncodersOcaRamperState.OCP1Decode);
    }

    public static void TestOcaTimeMode(Random random)
    {
        EncodingTests.Check<OcaTimeMode>(
            random,
            TestHelpers.RandomOcaTimeMode,
            EncodersOcaTimeMode.OCP1EncodedLength,
            EncodersOcaTimeMode.OCP1Encode,
            EncodersOcaTimeMode.OCP1Decode);
    }

    public static void TestOcaTask(Random random)
    {
        EncodingTests.Check<OcaTask>(
            random,
            TestHelpers.RandomOcaTask,
            OcaTask.OCP1EncodedLength,
            OcaTask.OCP1Encoder,
            OcaTask.OCP1Decode);
    }

    public static void TestOcaTaskCommand(Random random)
    {
        EncodingTests.Check<OcaTaskCommand>(
            random,
            TestHelpers.RandomOcaTaskCommand,
            EncodersOcaTaskCommand.OCP1EncodedLength,
            EncodersOcaTaskCommand.OCP1Encode,
            EncodersOcaTaskCommand.OCP1Decode);
    }

    public static void TestOcaTaskManagerState(Random random)
    {
        EncodingTests.Check<OcaTaskManagerState>(
            random,
            TestHelpers.RandomOcaTaskManagerState,
            EncodersOcaTaskManagerState.OCP1EncodedLength,
            EncodersOcaTaskManagerState.OCP1Encode,
            EncodersOcaTaskManagerState.OCP1Decode);
    }

    public static void TestOcaRamperInterpolationLaw(Random random)
    {
        EncodingTests.Check<OcaRamperInterpolationLaw>(
            random,
            TestHelpers.RandomOcaRamperInterpolationLaw,
            EncodersOcaRamperInterpolationLaw.OCP1EncodedLength,
            EncodersOcaRamperInterpolationLaw.OCP1Encode,
            EncodersOcaRamperInterpolationLaw.OCP1Decode);
    }

    public static void TestOcaLibVolStandardTypeID(Random random)
    {
        EncodingTests.Check<OcaLibVolStandardTypeID>(
            random,
            TestHelpers.RandomOcaLibVolStandardTypeID,
            EncodersOcaLibVolStandardTypeID.OCP1EncodedLength,
            EncodersOcaLibVolStandardTypeID.OCP1Encode,
            EncodersOcaLibVolStandardTypeID.OCP1Decode);
    }

    public static void TestOcaLibVolType(Random random)
    {
        EncodingTests.Check<OcaLibVolType>(
            random,
            TestHelpers.RandomOcaLibVolType,
            OcaLibVolType.OCP1EncodedLength,
            OcaLibVolType.OCP1Encoder,
            OcaLibVolType.OCP1Decode);
    }

    public static void TestOcaLibraryIdentifier(Random random)
    {
        EncodingTests.Check<OcaLibraryIdentifier>(
            random,
            TestHelpers.RandomOcaLibraryIdentifier,
            OcaLibraryIdentifier.OCP1EncodedLength,
            OcaLibraryIdentifier.OCP1Encoder,
            OcaLibraryIdentifier.OCP1Decode);
    }

    public static void TestOcaLibAccess(Random random)
    {
        EncodingTests.Check<OcaLibAccess>(
            random,
            TestHelpers.RandomOcaLibAccess,
            EncodersOcaLibAccess.OCP1EncodedLength,
            EncodersOcaLibAccess.OCP1Encode,
            EncodersOcaLibAccess.OCP1Decode);
    }

    public static void TestOcaLibVolMetadata(Random random)
    {
        EncodingTests.Check<OcaLibVolMetadata>(
            random,
            TestHelpers.RandomOcaLibVolMetadata,
            OcaLibVolMetadata.OCP1EncodedLength,
            OcaLibVolMetadata.OCP1Encoder,
            OcaLibVolMetadata.OCP1Decode);
    }

    public static void TestOcaLibVolData_ParamSet(Random random)
    {
        EncodingTests.Check<OcaLibVolData_ParamSet>(
            random,
            TestHelpers.RandomOcaLibVolData_ParamSet,
            OcaLibVolData_ParamSet.OCP1EncodedLength,
            OcaLibVolData_ParamSet.OCP1Encoder,
            OcaLibVolData_ParamSet.OCP1Decode);
    }

    public static void TestOcaLibParamSetAssignment(Random random)
    {
        EncodingTests.Check<OcaLibParamSetAssignment>(
            random,
            TestHelpers.RandomOcaLibParamSetAssignment,
            OcaLibParamSetAssignment.OCP1EncodedLength,
            OcaLibParamSetAssignment.OCP1Encoder,
            OcaLibParamSetAssignment.OCP1Decode);
    }

    public static void TestOcaLibVolData_Patch(Random random)
    {
        EncodingTests.Check<OcaLibVolData_Patch>(
            random,
            TestHelpers.RandomOcaLibVolData_Patch,
            OcaLibVolData_Patch.OCP1EncodedLength,
            OcaLibVolData_Patch.OCP1Encoder,
            OcaLibVolData_Patch.OCP1Decode);
    }

    public static void TestOcaLibVolData_Program(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaTaskGenericState(Random random)
    {
        EncodingTests.Check<OcaTaskGenericState>(
            random,
            TestHelpers.RandomOcaTaskGenericState,
            EncodersOcaTaskGenericState.OCP1EncodedLength,
            EncodersOcaTaskGenericState.OCP1Encode,
            EncodersOcaTaskGenericState.OCP1Decode);
    }

    public static void TestOcaTaskOperationalState(Random random)
    {
        EncodingTests.Check<OcaTaskOperationalState>(
            random,
            TestHelpers.RandomOcaTaskOperationalState,
            OcaTaskOperationalState.OCP1EncodedLength,
            OcaTaskOperationalState.OCP1Encoder,
            OcaTaskOperationalState.OCP1Decode);
    }

    public static void TestOcaTaskSchedulerState(Random random)
    {
        EncodingTests.Check<OcaTaskSchedulerState>(
            random,
            TestHelpers.RandomOcaTaskSchedulerState,
            EncodersOcaTaskSchedulerState.OCP1EncodedLength,
            EncodersOcaTaskSchedulerState.OCP1Encode,
            EncodersOcaTaskSchedulerState.OCP1Decode);
    }

    public static void TestOcaNetworkAddress(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaNetworkLinkType(Random random)
    {
        EncodingTests.Check<OcaNetworkLinkType>(
            random,
            TestHelpers.RandomOcaNetworkLinkType,
            EncodersOcaNetworkLinkType.OCP1EncodedLength,
            EncodersOcaNetworkLinkType.OCP1Encode,
            EncodersOcaNetworkLinkType.OCP1Decode);
    }

    public static void TestOcaApplicationNetworkServiceID(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaNetworkSystemInterfaceDescriptor(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaApplicationNetworkState(Random random)
    {
        EncodingTests.Check<OcaApplicationNetworkState>(
            random,
            TestHelpers.RandomOcaApplicationNetworkState,
            EncodersOcaApplicationNetworkState.OCP1EncodedLength,
            EncodersOcaApplicationNetworkState.OCP1Encode,
            EncodersOcaApplicationNetworkState.OCP1Decode);
    }

    public static void TestOcaApplicationNetworkCommand(Random random)
    {
        EncodingTests.Check<OcaApplicationNetworkCommand>(
            random,
            TestHelpers.RandomOcaApplicationNetworkCommand,
            EncodersOcaApplicationNetworkCommand.OCP1EncodedLength,
            EncodersOcaApplicationNetworkCommand.OCP1Encode,
            EncodersOcaApplicationNetworkCommand.OCP1Decode);
    }

    public static void TestOcaNetworkMediaProtocol(Random random)
    {
        EncodingTests.Check<OcaNetworkMediaProtocol>(
            random,
            TestHelpers.RandomOcaNetworkMediaProtocol,
            EncodersOcaNetworkMediaProtocol.OCP1EncodedLength,
            EncodersOcaNetworkMediaProtocol.OCP1Encode,
            EncodersOcaNetworkMediaProtocol.OCP1Decode);
    }

    public static void TestOcaNetworkControlProtocol(Random random)
    {
        EncodingTests.Check<OcaNetworkControlProtocol>(
            random,
            TestHelpers.RandomOcaNetworkControlProtocol,
            EncodersOcaNetworkControlProtocol.OCP1EncodedLength,
            EncodersOcaNetworkControlProtocol.OCP1Encode,
            EncodersOcaNetworkControlProtocol.OCP1Decode);
    }

    public static void TestOcaMediaConnectorCommand(Random random)
    {
        EncodingTests.Check<OcaMediaConnectorCommand>(
            random,
            TestHelpers.RandomOcaMediaConnectorCommand,
            EncodersOcaMediaConnectorCommand.OCP1EncodedLength,
            EncodersOcaMediaConnectorCommand.OCP1Encode,
            EncodersOcaMediaConnectorCommand.OCP1Decode);
    }

    public static void TestOcaNetworkInterfaceState(Random random)
    {
        EncodingTests.Check<OcaNetworkInterfaceState>(
            random,
            TestHelpers.RandomOcaNetworkInterfaceState,
            EncodersOcaNetworkInterfaceState.OCP1EncodedLength,
            EncodersOcaNetworkInterfaceState.OCP1Encode,
            EncodersOcaNetworkInterfaceState.OCP1Decode);
    }

    public static void TestOcaNetworkInterfaceStatus(Random random)
    {
        EncodingTests.Check<OcaNetworkInterfaceStatus>(
            random,
            TestHelpers.RandomOcaNetworkInterfaceStatus,
            OcaNetworkInterfaceStatus.OCP1EncodedLength,
            OcaNetworkInterfaceStatus.OCP1Encoder,
            OcaNetworkInterfaceStatus.OCP1Decode);
    }

    public static void TestOcaNetworkInterfaceCommand(Random random)
    {
        EncodingTests.Check<OcaNetworkInterfaceCommand>(
            random,
            TestHelpers.RandomOcaNetworkInterfaceCommand,
            EncodersOcaNetworkInterfaceCommand.OCP1EncodedLength,
            EncodersOcaNetworkInterfaceCommand.OCP1Encode,
            EncodersOcaNetworkInterfaceCommand.OCP1Decode);
    }

    public static void TestOcaNetworkAdvertisingService(Random random)
    {
        EncodingTests.Check<OcaNetworkAdvertisingService>(
            random,
            TestHelpers.RandomOcaNetworkAdvertisingService,
            EncodersOcaNetworkAdvertisingService.OCP1EncodedLength,
            EncodersOcaNetworkAdvertisingService.OCP1Encode,
            EncodersOcaNetworkAdvertisingService.OCP1Decode);
    }

    public static void TestOcaNetworkAdvertisingMechanism(Random random)
    {
        EncodingTests.Check<OcaNetworkAdvertisingMechanism>(
            random,
            TestHelpers.RandomOcaNetworkAdvertisingMechanism,
            OcaNetworkAdvertisingMechanism.OCP1EncodedLength,
            OcaNetworkAdvertisingMechanism.OCP1Encoder,
            OcaNetworkAdvertisingMechanism.OCP1Decode);
    }

    public static void TestOcaNetworkInterfaceAssignment(Random random)
    {
        EncodingTests.Check<OcaNetworkInterfaceAssignment>(
            random,
            TestHelpers.RandomOcaNetworkInterfaceAssignment,
            OcaNetworkInterfaceAssignment.OCP1EncodedLength,
            OcaNetworkInterfaceAssignment.OCP1Encoder,
            OcaNetworkInterfaceAssignment.OCP1Decode);
    }

    public static void TestOcaMediaTransportTimingParameters(Random random)
    {
        EncodingTests.Check<OcaMediaTransportTimingParameters>(
            random,
            TestHelpers.RandomOcaMediaTransportTimingParameters,
            OcaMediaTransportTimingParameters.OCP1EncodedLength,
            OcaMediaTransportTimingParameters.OCP1Encoder,
            OcaMediaTransportTimingParameters.OCP1Decode);
    }

    public static void TestOcaSDPString(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaCounterNotifierFilterParameters(Random random)
    {
        EncodingTests.Check<OcaCounterNotifierFilterParameters>(
            random,
            TestHelpers.RandomOcaCounterNotifierFilterParameters,
            OcaCounterNotifierFilterParameters.OCP1EncodedLength,
            OcaCounterNotifierFilterParameters.OCP1Encoder,
            OcaCounterNotifierFilterParameters.OCP1Decode);
    }

    public static void TestOcaMediaClockAvailability(Random random)
    {
        EncodingTests.Check<OcaMediaClockAvailability>(
            random,
            TestHelpers.RandomOcaMediaClockAvailability,
            EncodersOcaMediaClockAvailability.OCP1EncodedLength,
            EncodersOcaMediaClockAvailability.OCP1Encode,
            EncodersOcaMediaClockAvailability.OCP1Decode);
    }

    public static void TestOcaMediaClockRate(Random random)
    {
        EncodingTests.Check<OcaMediaClockRate>(
            random,
            TestHelpers.RandomOcaMediaClockRate,
            OcaMediaClockRate.OCP1EncodedLength,
            OcaMediaClockRate.OCP1Encoder,
            OcaMediaClockRate.OCP1Decode);
    }

    public static void TestOcaTimeReferenceType(Random random)
    {
        EncodingTests.Check<OcaTimeReferenceType>(
            random,
            TestHelpers.RandomOcaTimeReferenceType,
            EncodersOcaTimeReferenceType.OCP1EncodedLength,
            EncodersOcaTimeReferenceType.OCP1Encode,
            EncodersOcaTimeReferenceType.OCP1Decode);
    }

    public static void TestOcaTimeProtocol(Random random)
    {
        EncodingTests.Check<OcaTimeProtocol>(
            random,
            TestHelpers.RandomOcaTimeProtocol,
            EncodersOcaTimeProtocol.OCP1EncodedLength,
            EncodersOcaTimeProtocol.OCP1Encode,
            EncodersOcaTimeProtocol.OCP1Decode);
    }

    public static void TestOcaTimeDeliveryMechanism(Random random)
    {
        EncodingTests.Check<OcaTimeDeliveryMechanism>(
            random,
            TestHelpers.RandomOcaTimeDeliveryMechanism,
            EncodersOcaTimeDeliveryMechanism.OCP1EncodedLength,
            EncodersOcaTimeDeliveryMechanism.OCP1Encode,
            EncodersOcaTimeDeliveryMechanism.OCP1Decode);
    }

    public static void TestOcaTimeSourceAvailability(Random random)
    {
        EncodingTests.Check<OcaTimeSourceAvailability>(
            random,
            TestHelpers.RandomOcaTimeSourceAvailability,
            EncodersOcaTimeSourceAvailability.OCP1EncodedLength,
            EncodersOcaTimeSourceAvailability.OCP1Encode,
            EncodersOcaTimeSourceAvailability.OCP1Decode);
    }

    public static void TestOcaTimeSourceSyncStatus(Random random)
    {
        EncodingTests.Check<OcaTimeSourceSyncStatus>(
            random,
            TestHelpers.RandomOcaTimeSourceSyncStatus,
            EncodersOcaTimeSourceSyncStatus.OCP1EncodedLength,
            EncodersOcaTimeSourceSyncStatus.OCP1Encode,
            EncodersOcaTimeSourceSyncStatus.OCP1Decode);
    }

    public static void TestOcaIntervalBounds(Random random)
    {
        EncodingTests.Check<OcaIntervalBounds>(
            random,
            TestHelpers.RandomBitSet16<OcaIntervalBounds>,
            OCP1.EncodedLengthBitSet16<OcaIntervalBounds>,
            OCP1.EncodeBitSet16<OcaIntervalBounds>,
            OCP1.DecodeBitSet16<OcaIntervalBounds>);
    }

    public static void TestOcaCounter(Random random)
    {
        EncodingTests.Check<OcaCounter>(
            random,
            TestHelpers.RandomOcaCounter,
            OcaCounter.OCP1EncodedLength,
            OcaCounter.OCP1Encoder,
            OcaCounter.OCP1Decode);
    }

    public static void TestOcaCounterSet(Random random)
    {
        EncodingTests.Check<OcaCounterSet>(
            random,
            TestHelpers.RandomOcaCounterSet,
            OcaCounterSet.OCP1EncodedLength,
            OcaCounterSet.OCP1Encoder,
            OcaCounterSet.OCP1Decode);
    }

    public static void TestOcaTimeInterval(Random random)
    {
        EncodingTests.Check<System.Single>(
            random,
            TestHelpers.RandomSingle,
            OCP1.EncodedLengthSingle,
            OCP1.EncodeSingle,
            OCP1.DecodeSingle);
    }

    public static void TestOcaNetworkNodeID(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaStreamConnectorPinIndex(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaNetworkSystemInterfaceID(Random random)
    {
        EncodingTests.Check<OcaNetworkSystemInterfaceID>(
            random,
            TestHelpers.RandomOcaNetworkSystemInterfaceID,
            OcaNetworkSystemInterfaceID.OCP1EncodedLength,
            OcaNetworkSystemInterfaceID.OCP1Encoder,
            OcaNetworkSystemInterfaceID.OCP1Decode);
    }

    public static void TestOcaNetworkSignalChannelID(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaNetworkStatistics(Random random)
    {
        EncodingTests.Check<OcaNetworkStatistics>(
            random,
            TestHelpers.RandomOcaNetworkStatistics,
            OcaNetworkStatistics.OCP1EncodedLength,
            OcaNetworkStatistics.OCP1Encoder,
            OcaNetworkStatistics.OCP1Decode);
    }

    public static void TestOcaStreamConnectorID(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaStreamID(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaStreamParameters(Random random)
    {
        EncodingTests.Check<System.Byte[]>(
            random,
            TestHelpers.RandomBlob,
            OCP1.EncodedLengthBlob,
            OCP1.EncodeBlob,
            OCP1.DecodeBlob);
    }

    public static void TestOcaStreamConnectorIdentification(Random random)
    {
        EncodingTests.Check<OcaStreamConnectorIdentification>(
            random,
            TestHelpers.RandomOcaStreamConnectorIdentification,
            OcaStreamConnectorIdentification.OCP1EncodedLength,
            OcaStreamConnectorIdentification.OCP1Encoder,
            OcaStreamConnectorIdentification.OCP1Decode);
    }

    public static void TestOcaStreamIndex(Random random)
    {
        EncodingTests.Check<System.UInt16>(
            random,
            TestHelpers.RandomUInt16,
            OCP1.EncodedLengthUInt16,
            OCP1.EncodeUInt16,
            OCP1.DecodeUInt16);
    }

    public static void TestOcaStreamType(Random random)
    {
        EncodingTests.Check<OcaStreamType>(
            random,
            TestHelpers.RandomOcaStreamType,
            EncodersOcaStreamType.OCP1EncodedLength,
            EncodersOcaStreamType.OCP1Encode,
            EncodersOcaStreamType.OCP1Decode);
    }

    public static void TestOcaStreamStatus(Random random)
    {
        EncodingTests.Check<OcaStreamStatus>(
            random,
            TestHelpers.RandomOcaStreamStatus,
            EncodersOcaStreamStatus.OCP1EncodedLength,
            EncodersOcaStreamStatus.OCP1Encode,
            EncodersOcaStreamStatus.OCP1Decode);
    }

    public static void TestOcaStream(Random random)
    {
        EncodingTests.Check<OcaStream>(
            random,
            TestHelpers.RandomOcaStream,
            OcaStream.OCP1EncodedLength,
            OcaStream.OCP1Encoder,
            OcaStream.OCP1Decode);
    }

    public static void TestOcaMediaClockLockState(Random random)
    {
        EncodingTests.Check<OcaMediaClockLockState>(
            random,
            TestHelpers.RandomOcaMediaClockLockState,
            EncodersOcaMediaClockLockState.OCP1EncodedLength,
            EncodersOcaMediaClockLockState.OCP1Encode,
            EncodersOcaMediaClockLockState.OCP1Decode);
    }

    public static void TestOcaMediaClockType(Random random)
    {
        EncodingTests.Check<OcaMediaClockType>(
            random,
            TestHelpers.RandomOcaMediaClockType,
            EncodersOcaMediaClockType.OCP1EncodedLength,
            EncodersOcaMediaClockType.OCP1Encode,
            EncodersOcaMediaClockType.OCP1Decode);
    }

    public static void TestOcaNetworkStatus(Random random)
    {
        EncodingTests.Check<OcaNetworkStatus>(
            random,
            TestHelpers.RandomOcaNetworkStatus,
            EncodersOcaNetworkStatus.OCP1EncodedLength,
            EncodersOcaNetworkStatus.OCP1Encode,
            EncodersOcaNetworkStatus.OCP1Decode);
    }

    public static void TestOcaStreamConnectorStatus(Random random)
    {
        EncodingTests.Check<OcaStreamConnectorStatus>(
            random,
            TestHelpers.RandomOcaStreamConnectorStatus,
            EncodersOcaStreamConnectorStatus.OCP1EncodedLength,
            EncodersOcaStreamConnectorStatus.OCP1Encode,
            EncodersOcaStreamConnectorStatus.OCP1Decode);
    }

    public static void TestOcaNetworkSignalChannelStatus(Random random)
    {
        EncodingTests.Check<OcaNetworkSignalChannelStatus>(
            random,
            TestHelpers.RandomOcaNetworkSignalChannelStatus,
            EncodersOcaNetworkSignalChannelStatus.OCP1EncodedLength,
            EncodersOcaNetworkSignalChannelStatus.OCP1Encode,
            EncodersOcaNetworkSignalChannelStatus.OCP1Decode);
    }

    public static void TestOcaNetworkMediaSourceOrSink(Random random)
    {
        EncodingTests.Check<OcaNetworkMediaSourceOrSink>(
            random,
            TestHelpers.RandomOcaNetworkMediaSourceOrSink,
            EncodersOcaNetworkMediaSourceOrSink.OCP1EncodedLength,
            EncodersOcaNetworkMediaSourceOrSink.OCP1Encode,
            EncodersOcaNetworkMediaSourceOrSink.OCP1Decode);
    }

    public static void TestOcaTimeNTP(Random random)
    {
        EncodingTests.Check<System.UInt64>(
            random,
            TestHelpers.RandomUInt64,
            OCP1.EncodedLengthUInt64,
            OCP1.EncodeUInt64,
            OCP1.DecodeUInt64);
    }

    public static void TestOcaTimeOfDay(Random random)
    {
        EncodingTests.Check<System.UInt64>(
            random,
            TestHelpers.RandomUInt64,
            OCP1.EncodedLengthUInt64,
            OCP1.EncodeUInt64,
            OCP1.DecodeUInt64);
    }

    public static void TestOcaIP4Address(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaIP4AddressAndPrefix(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaIP4Gateway(Random random)
    {
        EncodingTests.Check<OcaIP4Gateway>(
            random,
            TestHelpers.RandomOcaIP4Gateway,
            OcaIP4Gateway.OCP1EncodedLength,
            OcaIP4Gateway.OCP1Encoder,
            OcaIP4Gateway.OCP1Decode);
    }

    public static void TestOcaIP4AutoconfigMode(Random random)
    {
        EncodingTests.Check<OcaIP4AutoconfigMode>(
            random,
            TestHelpers.RandomOcaIP4AutoconfigMode,
            EncodersOcaIP4AutoconfigMode.OCP1EncodedLength,
            EncodersOcaIP4AutoconfigMode.OCP1Encode,
            EncodersOcaIP4AutoconfigMode.OCP1Decode);
    }

    public static void TestOcaIP4NetworkSettings(Random random)
    {
        EncodingTests.Check<OcaIP4NetworkSettings>(
            random,
            TestHelpers.RandomOcaIP4NetworkSettings,
            OcaIP4NetworkSettings.OCP1EncodedLength,
            OcaIP4NetworkSettings.OCP1Encoder,
            OcaIP4NetworkSettings.OCP1Decode);
    }

    public static void TestOcaIP6Address(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaIP6AddressAndPrefix(Random random)
    {
        EncodingTests.Check<System.String>(
            random,
            TestHelpers.RandomString,
            OCP1.EncodedLengthString,
            OCP1.EncodeString,
            OCP1.DecodeString);
    }

    public static void TestOcaIP6AutoconfigMode(Random random)
    {
        EncodingTests.Check<OcaIP6AutoconfigMode>(
            random,
            TestHelpers.RandomOcaIP6AutoconfigMode,
            EncodersOcaIP6AutoconfigMode.OCP1EncodedLength,
            EncodersOcaIP6AutoconfigMode.OCP1Encode,
            EncodersOcaIP6AutoconfigMode.OCP1Decode);
    }

    public static void TestOcaIP6Gateway(Random random)
    {
        EncodingTests.Check<OcaIP6Gateway>(
            random,
            TestHelpers.RandomOcaIP6Gateway,
            OcaIP6Gateway.OCP1EncodedLength,
            OcaIP6Gateway.OCP1Encoder,
            OcaIP6Gateway.OCP1Decode);
    }

    public static void TestOcaIP6NetworkSettings(Random random)
    {
        EncodingTests.Check<OcaIP6NetworkSettings>(
            random,
            TestHelpers.RandomOcaIP6NetworkSettings,
            OcaIP6NetworkSettings.OCP1EncodedLength,
            OcaIP6NetworkSettings.OCP1Encoder,
            OcaIP6NetworkSettings.OCP1Decode);
    }
}
