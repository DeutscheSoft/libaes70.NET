
/*
 * These encoding tests try to check if all encoders basically work.
 * It will allow us to catch simple coding errors.
 */

using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using DeusO.AES70;

public static class TestApp {
  static int ok = 0;
  static int failed = 0;

  public static void Main(string[] args) {
    var random = new Random();
    TestOcaUint8(random);
    TestOcaBaseDataType(random);
    TestOcaBoolean(random);
    TestOcaInt8(random);
    TestOcaInt16(random);
    TestOcaInt32(random);
    TestOcaInt64(random);
    TestOcaUint16(random);
    TestOcaUint32(random);
    TestOcaUint64(random);
    TestOcaFloat32(random);
    TestOcaFloat64(random);
    TestOcaString(random);
    TestOcaBitstring(random);
    TestOcaPortMode(random);
    TestOcaPortID(random);
    TestOcaClassIDField(random);
    TestOcaComponent(random);
    TestOcaVersion(random);
    TestOcaBitSetItem16(random);
    TestOcaClassVersionNumber(random);
    TestOcaClassIdentification(random);
    TestOcaONo(random);
    TestOcaOPath(random);
    TestOcaObjectIdentification(random);
    TestOcaMethodID(random);
    TestOcaPropertyID(random);
    TestOcaEventID(random);
    TestOcaPropertyDescriptor(random);
    TestOcaProperty(random);
    TestOcaStatus(random);
    TestOcaStringComparisonType(random);
    TestOcaManagerDescriptor(random);
    TestOcaDeviceState(random);
    TestOcaModelGUID(random);
    TestOcaModelDescription(random);
    TestOcaResetCause(random);
    TestOcaPowerState(random);
    TestOcaEvent(random);
    TestOcaMethod(random);
    TestOcaPropertyChangeType(random);
    TestOcaMediaConnectorElement(random);
    TestOcaMediaConnectorID(random);
    TestOcaMediaConnectorState(random);
    TestOcaMediaConnectorStatus(random);
    TestOcaDB(random);
    TestOcaDBFS(random);
    TestOcaMediaStreamCastMode(random);
    TestOcaMediaConnection(random);
    TestOcaMediaCodingSchemeID(random);
    TestOcaMediaCoding(random);
    TestOcaMediaSourceConnector(random);
    TestOcaMediaSinkConnector(random);
    TestOcaGrouperStatusChangeType(random);
    TestOcaNotificationDeliveryMode(random);
    TestOcaSubscriptionManagerState(random);
    TestOcaDBz(random);
    TestOcaDBr(random);
    TestOcaDBV(random);
    TestOcaDBu(random);
    TestOcaVoltage(random);
    TestOcaCurrent(random);
    TestOcaImpedance(random);
    TestOcaMuteState(random);
    TestOcaPolarityState(random);
    TestOcaDelayUnit(random);
    TestOcaDelayValue(random);
    TestOcaFrequency(random);
    TestOcaFrequencyResponse(random);
    TestOcaTransferFunction(random);
    TestOcaTimeOfDay(random);
    TestOcaTimeInterval(random);
    TestOcaPeriod(random);
    TestOcaClassicalFilterShape(random);
    TestOcaFilterPassband(random);
    TestOcaParametricEQShape(random);
    TestOcaDynamicsFunction(random);
    TestOcaPilotToneDetectorSpec(random);
    TestOcaWaveformType(random);
    TestOcaSweepType(random);
    TestOcaUnitOfMeasure(random);
    TestOcaPresentationUnit(random);
    TestOcaTemperature(random);
    TestOcaLevelDetectionLaw(random);
    TestOcaSensorReadingState(random);
    TestOcaLevelMeterLaw(random);
    TestOcaBlockMember(random);
    TestOcaGlobalBlockTypeIdentifier(random);
    TestOcaPort(random);
    TestOcaSignalPath(random);
    TestOcaProtoONo(random);
    TestOcaProtoMember(random);
    TestOcaProtoObjectIdentification(random);
    TestOcaProtoPortID(random);
    TestOcaProtoPort(random);
    TestOcaProtoSignalPath(random);
    TestOcaMatrixCoordinate(random);
    TestOcaObjectSearchResult(random);
    TestOcaObjectSearchResultFlags(random);
    TestOcaGrouperGroup(random);
    TestOcaGrouperCitizen(random);
    TestOcaGrouperEnrollment(random);
    TestOcaPositionAndRotationFlags(random);
    TestOcaGrouperMode(random);
    TestOcaObserverState(random);
    TestOcaRelationalOperator(random);
    TestOcaPowerSupplyType(random);
    TestOcaPowerSupplyLocation(random);
    TestOcaPowerSupplyState(random);
    TestOcaTaskGroupID(random);
    TestOcaTaskSlotID(random);
    TestOcaTaskState(random);
    TestOcaTaskStatus(random);
    TestOcaTaskCommand(random);
    TestOcaTaskManagerState(random);
    TestOcaRamperInterpolationLaw(random);
    TestOcaLibVolType(random);
    TestOcaLibVolID(random);
    TestOcaLibVolIdentifier(random);
    TestOcaLibAccess(random);
    TestOcaLibVolMetadata(random);
    TestOcaLibVol(random);
    TestOcaLibVolData_ParamSet(random);
    TestOcaLibParamSetAssignment(random);
    TestOcaNetworkLinkType(random);
    TestOcaNetworkSystemInterfaceDescriptor(random);
    TestOcaApplicationNetworkState(random);
    TestOcaApplicationNetworkCommand(random);
    TestOcaNetworkMediaProtocol(random);
    TestOcaNetworkControlProtocol(random);
    TestOcaMediaConnectorCommand(random);
    TestOcaSDPString(random);
    TestOcaMediaClockAvailability(random);
    TestOcaMediaClockRate(random);
    TestOcaTimeReferenceType(random);
    TestOcaTimeProtocol(random);
    TestOcaTimeSourceAvailability(random);
    TestOcaTimeMode(random);
    TestOcaTimeUnits(random);
    TestOcaTimeSourceSyncStatus(random);
    TestOcaTimeOffset(random);
    TestOcaStreamConnectorPinIndex(random);
    TestOcaNetworkSystemInterfaceID(random);
    TestOcaNetworkStatistics(random);
    TestOcaStreamConnectorIdentification(random);
    TestOcaStreamIndex(random);
    TestOcaStreamType(random);
    TestOcaStreamStatus(random);
    TestOcaStream(random);
    TestOcaMediaClockLockState(random);
    TestOcaMediaClockType(random);
    TestOcaRamperCommand(random);
    TestOcaRamperState(random);
    TestOcaNetworkStatus(random);
    TestOcaStreamConnectorStatus(random);
    TestOcaNetworkSignalChannelStatus(random);
    TestOcaNetworkMediaSourceOrSink(random);
    Console.WriteLine("{0} tests ok.", ok);

    if (failed > 0)
      Console.WriteLine("{0} tests failed.", failed);
  }

  public static void TestOcaUint8(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Byte[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.Byte>(11, TestHelpers.RandomUInt8)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.Byte>(11, OCP1.EncodedLengthUInt8)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.Byte>(11, OCP1.EncodeUInt8)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.Byte>(11, OCP1.DecodeUInt8)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.Byte>(11, OCP1.EncodeUInt8)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaBaseDataType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaBaseDataType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaBaseDataType>(11, TestHelpers.RandomOcaBaseDataType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaBaseDataType>(11, OCP1.EncodedLengthEnum8<OcaBaseDataType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaBaseDataType>(11, OCP1.EncoderEnum8<OcaBaseDataType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaBaseDataType>(11, OCP1.DecoderEnum8<OcaBaseDataType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaBaseDataType>(11, OCP1.EncoderEnum8<OcaBaseDataType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaBoolean(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Boolean[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.Boolean>(11, TestHelpers.RandomBoolean)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.Boolean>(11, OCP1.EncodedLengthBoolean)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.Boolean>(11, OCP1.EncodeBoolean)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.Boolean>(11, OCP1.DecodeBoolean)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.Boolean>(11, OCP1.EncodeBoolean)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaInt8(Random random) {
    {
    }
    {
      bool _ok = true;
      System.SByte[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.SByte>(11, TestHelpers.RandomInt8)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.SByte>(11, OCP1.EncodedLengthInt8)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.SByte>(11, OCP1.EncodeInt8)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.SByte>(11, OCP1.DecodeInt8)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.SByte>(11, OCP1.EncodeInt8)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaInt16(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Int16[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.Int16>(11, TestHelpers.RandomInt16)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.Int16>(11, OCP1.EncodedLengthInt16)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.Int16>(11, OCP1.EncodeInt16)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.Int16>(11, OCP1.DecodeInt16)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.Int16>(11, OCP1.EncodeInt16)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaInt32(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Int32[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.Int32>(11, TestHelpers.RandomInt32)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.Int32>(11, OCP1.EncodedLengthInt32)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.Int32>(11, OCP1.EncodeInt32)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.Int32>(11, OCP1.DecodeInt32)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.Int32>(11, OCP1.EncodeInt32)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaInt64(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Int64[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.Int64>(11, TestHelpers.RandomInt64)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.Int64>(11, OCP1.EncodedLengthInt64)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.Int64>(11, OCP1.EncodeInt64)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.Int64>(11, OCP1.DecodeInt64)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.Int64>(11, OCP1.EncodeInt64)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaUint16(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.UInt16>(11, TestHelpers.RandomUInt16)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.UInt16>(11, OCP1.EncodedLengthUInt16)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.UInt16>(11, OCP1.EncodeUInt16)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.UInt16>(11, OCP1.DecodeUInt16)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.UInt16>(11, OCP1.EncodeUInt16)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaUint32(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt32[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.UInt32>(11, TestHelpers.RandomUInt32)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.UInt32>(11, OCP1.EncodedLengthUInt32)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.UInt32>(11, OCP1.EncodeUInt32)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.UInt32>(11, OCP1.DecodeUInt32)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.UInt32>(11, OCP1.EncodeUInt32)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaUint64(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt64[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.UInt64>(11, TestHelpers.RandomUInt64)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.UInt64>(11, OCP1.EncodedLengthUInt64)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.UInt64>(11, OCP1.EncodeUInt64)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.UInt64>(11, OCP1.DecodeUInt64)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.UInt64>(11, OCP1.EncodeUInt64)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaFloat32(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.Single>(11, TestHelpers.RandomSingle)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.Single>(11, OCP1.EncodedLengthSingle)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.Single>(11, OCP1.EncodeSingle)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.Single>(11, OCP1.DecodeSingle)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.Single>(11, OCP1.EncodeSingle)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaFloat64(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Double[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.Double>(11, TestHelpers.RandomDouble)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.Double>(11, OCP1.EncodedLengthDouble)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.Double>(11, OCP1.EncodeDouble)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.Double>(11, OCP1.DecodeDouble)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.Double>(11, OCP1.EncodeDouble)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaString(Random random) {
    {
    }
    {
      bool _ok = true;
      System.String[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<System.String>(11, TestHelpers.RandomString)(random);
      len = OCP1.EncodedLengthArrayFixedLen<System.String>(11, OCP1.EncodedLengthString)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<System.String>(11, OCP1.EncodeString)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<System.String>(11, OCP1.DecodeString)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<System.String>(11, OCP1.EncodeString)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaBitstring(Random random) {
    {
    }
    {
      bool _ok = true;
      BitArray[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<BitArray>(11, TestHelpers.RandomBitstring)(random);
      len = OCP1.EncodedLengthArrayFixedLen<BitArray>(11, OCP1.EncodedLengthBitstring)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<BitArray>(11, OCP1.EncodeBitstring)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<BitArray>(11, OCP1.DecodeBitstring)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<BitArray>(11, OCP1.EncodeBitstring)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPortMode(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPortMode[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPortMode>(11, TestHelpers.RandomOcaPortMode)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPortMode>(11, OCP1.EncodedLengthEnum8<OcaPortMode>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPortMode>(11, OCP1.EncoderEnum8<OcaPortMode>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPortMode>(11, OCP1.DecoderEnum8<OcaPortMode>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPortMode>(11, OCP1.EncoderEnum8<OcaPortMode>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPortID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPortID[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPortID>(11, TestHelpers.RandomOcaPortID)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPortID>(11, OCP1.EncodedLengthClass<OcaPortID>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPortID>(11, OCP1.EncodeClass<OcaPortID>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPortID>(11, OcaPortID.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPortID>(11, OCP1.EncodeClass<OcaPortID>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaClassIDField(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaComponent(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaComponent[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaComponent>(11, TestHelpers.RandomOcaComponent)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaComponent>(11, OCP1.EncodedLengthEnum16<OcaComponent>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaComponent>(11, OCP1.EncoderEnum16<OcaComponent>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaComponent>(11, OCP1.DecoderEnum16<OcaComponent>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaComponent>(11, OCP1.EncoderEnum16<OcaComponent>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaVersion(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaVersion[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaVersion>(11, TestHelpers.RandomOcaVersion)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaVersion>(11, OCP1.EncodedLengthClass<OcaVersion>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaVersion>(11, OCP1.EncodeClass<OcaVersion>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaVersion>(11, OcaVersion.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaVersion>(11, OCP1.EncodeClass<OcaVersion>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaBitSetItem16(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaClassVersionNumber(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaClassIdentification(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaClassIdentification[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaClassIdentification>(11, TestHelpers.RandomOcaClassIdentification)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaClassIdentification>(11, OCP1.EncodedLengthClass<OcaClassIdentification>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaClassIdentification>(11, OCP1.EncodeClass<OcaClassIdentification>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaClassIdentification>(11, OcaClassIdentification.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaClassIdentification>(11, OCP1.EncodeClass<OcaClassIdentification>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaONo(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt32 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt32(random);
      len = OCP1.EncodedLengthUInt32(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt32(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt32(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt32(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaOPath(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaOPath[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaOPath>(11, TestHelpers.RandomOcaOPath)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaOPath>(11, OCP1.EncodedLengthClass<OcaOPath>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaOPath>(11, OCP1.EncodeClass<OcaOPath>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaOPath>(11, OcaOPath.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaOPath>(11, OCP1.EncodeClass<OcaOPath>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaObjectIdentification(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaObjectIdentification[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaObjectIdentification>(11, TestHelpers.RandomOcaObjectIdentification)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaObjectIdentification>(11, OCP1.EncodedLengthClass<OcaObjectIdentification>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaObjectIdentification>(11, OCP1.EncodeClass<OcaObjectIdentification>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaObjectIdentification>(11, OcaObjectIdentification.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaObjectIdentification>(11, OCP1.EncodeClass<OcaObjectIdentification>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMethodID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMethodID[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMethodID>(11, TestHelpers.RandomOcaMethodID)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMethodID>(11, OCP1.EncodedLengthClass<OcaMethodID>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMethodID>(11, OCP1.EncodeClass<OcaMethodID>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMethodID>(11, OcaMethodID.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMethodID>(11, OCP1.EncodeClass<OcaMethodID>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPropertyID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPropertyID[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPropertyID>(11, TestHelpers.RandomOcaPropertyID)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPropertyID>(11, OCP1.EncodedLengthClass<OcaPropertyID>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPropertyID>(11, OCP1.EncodeClass<OcaPropertyID>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPropertyID>(11, OcaPropertyID.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPropertyID>(11, OCP1.EncodeClass<OcaPropertyID>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaEventID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaEventID[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaEventID>(11, TestHelpers.RandomOcaEventID)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaEventID>(11, OCP1.EncodedLengthClass<OcaEventID>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaEventID>(11, OCP1.EncodeClass<OcaEventID>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaEventID>(11, OcaEventID.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaEventID>(11, OCP1.EncodeClass<OcaEventID>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPropertyDescriptor(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPropertyDescriptor[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPropertyDescriptor>(11, TestHelpers.RandomOcaPropertyDescriptor)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPropertyDescriptor>(11, OCP1.EncodedLengthClass<OcaPropertyDescriptor>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPropertyDescriptor>(11, OCP1.EncodeClass<OcaPropertyDescriptor>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPropertyDescriptor>(11, OcaPropertyDescriptor.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPropertyDescriptor>(11, OCP1.EncodeClass<OcaPropertyDescriptor>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaProperty(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaProperty[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaProperty>(11, TestHelpers.RandomOcaProperty)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaProperty>(11, OCP1.EncodedLengthClass<OcaProperty>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaProperty>(11, OCP1.EncodeClass<OcaProperty>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaProperty>(11, OcaProperty.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaProperty>(11, OCP1.EncodeClass<OcaProperty>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaStatus>(11, TestHelpers.RandomOcaStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaStatus>(11, OCP1.EncodedLengthEnum8<OcaStatus>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaStatus>(11, OCP1.EncoderEnum8<OcaStatus>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaStatus>(11, OCP1.DecoderEnum8<OcaStatus>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaStatus>(11, OCP1.EncoderEnum8<OcaStatus>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStringComparisonType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaStringComparisonType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaStringComparisonType>(11, TestHelpers.RandomOcaStringComparisonType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaStringComparisonType>(11, OCP1.EncodedLengthEnum8<OcaStringComparisonType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaStringComparisonType>(11, OCP1.EncoderEnum8<OcaStringComparisonType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaStringComparisonType>(11, OCP1.DecoderEnum8<OcaStringComparisonType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaStringComparisonType>(11, OCP1.EncoderEnum8<OcaStringComparisonType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaManagerDescriptor(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaManagerDescriptor[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaManagerDescriptor>(11, TestHelpers.RandomOcaManagerDescriptor)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaManagerDescriptor>(11, OCP1.EncodedLengthClass<OcaManagerDescriptor>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaManagerDescriptor>(11, OCP1.EncodeClass<OcaManagerDescriptor>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaManagerDescriptor>(11, OcaManagerDescriptor.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaManagerDescriptor>(11, OCP1.EncodeClass<OcaManagerDescriptor>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDeviceState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaDeviceState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaDeviceState>(11, TestHelpers.RandomOcaDeviceState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaDeviceState>(11, OCP1.EncodedLengthEnum16<OcaDeviceState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaDeviceState>(11, OCP1.EncoderEnum16<OcaDeviceState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaDeviceState>(11, OCP1.DecoderEnum16<OcaDeviceState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaDeviceState>(11, OCP1.EncoderEnum16<OcaDeviceState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaModelGUID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaModelGUID[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaModelGUID>(11, TestHelpers.RandomOcaModelGUID)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaModelGUID>(11, OCP1.EncodedLengthClass<OcaModelGUID>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaModelGUID>(11, OCP1.EncodeClass<OcaModelGUID>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaModelGUID>(11, OcaModelGUID.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaModelGUID>(11, OCP1.EncodeClass<OcaModelGUID>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaModelDescription(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaModelDescription[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaModelDescription>(11, TestHelpers.RandomOcaModelDescription)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaModelDescription>(11, OCP1.EncodedLengthClass<OcaModelDescription>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaModelDescription>(11, OCP1.EncodeClass<OcaModelDescription>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaModelDescription>(11, OcaModelDescription.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaModelDescription>(11, OCP1.EncodeClass<OcaModelDescription>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaResetCause(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaResetCause[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaResetCause>(11, TestHelpers.RandomOcaResetCause)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaResetCause>(11, OCP1.EncodedLengthEnum8<OcaResetCause>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaResetCause>(11, OCP1.EncoderEnum8<OcaResetCause>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaResetCause>(11, OCP1.DecoderEnum8<OcaResetCause>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaResetCause>(11, OCP1.EncoderEnum8<OcaResetCause>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPowerState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPowerState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPowerState>(11, TestHelpers.RandomOcaPowerState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPowerState>(11, OCP1.EncodedLengthEnum8<OcaPowerState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPowerState>(11, OCP1.EncoderEnum8<OcaPowerState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPowerState>(11, OCP1.DecoderEnum8<OcaPowerState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPowerState>(11, OCP1.EncoderEnum8<OcaPowerState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaEvent(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaEvent[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaEvent>(11, TestHelpers.RandomOcaEvent)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaEvent>(11, OCP1.EncodedLengthClass<OcaEvent>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaEvent>(11, OCP1.EncodeClass<OcaEvent>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaEvent>(11, OcaEvent.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaEvent>(11, OCP1.EncodeClass<OcaEvent>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMethod(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMethod[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMethod>(11, TestHelpers.RandomOcaMethod)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMethod>(11, OCP1.EncodedLengthClass<OcaMethod>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMethod>(11, OCP1.EncodeClass<OcaMethod>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMethod>(11, OcaMethod.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMethod>(11, OCP1.EncodeClass<OcaMethod>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPropertyChangeType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPropertyChangeType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPropertyChangeType>(11, TestHelpers.RandomOcaPropertyChangeType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPropertyChangeType>(11, OCP1.EncodedLengthEnum8<OcaPropertyChangeType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPropertyChangeType>(11, OCP1.EncoderEnum8<OcaPropertyChangeType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPropertyChangeType>(11, OCP1.DecoderEnum8<OcaPropertyChangeType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPropertyChangeType>(11, OCP1.EncoderEnum8<OcaPropertyChangeType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaConnectorElement(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaConnectorElement[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaConnectorElement>(11, TestHelpers.RandomOcaMediaConnectorElement)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaConnectorElement>(11, OCP1.EncodedLengthEnum16<OcaMediaConnectorElement>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorElement>(11, OCP1.EncoderEnum16<OcaMediaConnectorElement>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaConnectorElement>(11, OCP1.DecoderEnum16<OcaMediaConnectorElement>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorElement>(11, OCP1.EncoderEnum16<OcaMediaConnectorElement>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaConnectorID(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaConnectorState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaConnectorState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaConnectorState>(11, TestHelpers.RandomOcaMediaConnectorState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaConnectorState>(11, OCP1.EncodedLengthEnum8<OcaMediaConnectorState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorState>(11, OCP1.EncoderEnum8<OcaMediaConnectorState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaConnectorState>(11, OCP1.DecoderEnum8<OcaMediaConnectorState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorState>(11, OCP1.EncoderEnum8<OcaMediaConnectorState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaConnectorStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaConnectorStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaConnectorStatus>(11, TestHelpers.RandomOcaMediaConnectorStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaConnectorStatus>(11, OCP1.EncodedLengthClass<OcaMediaConnectorStatus>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorStatus>(11, OCP1.EncodeClass<OcaMediaConnectorStatus>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaConnectorStatus>(11, OcaMediaConnectorStatus.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorStatus>(11, OCP1.EncodeClass<OcaMediaConnectorStatus>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDB(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDBFS(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaStreamCastMode(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaStreamCastMode[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaStreamCastMode>(11, TestHelpers.RandomOcaMediaStreamCastMode)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaStreamCastMode>(11, OCP1.EncodedLengthEnum8<OcaMediaStreamCastMode>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaStreamCastMode>(11, OCP1.EncoderEnum8<OcaMediaStreamCastMode>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaStreamCastMode>(11, OCP1.DecoderEnum8<OcaMediaStreamCastMode>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaStreamCastMode>(11, OCP1.EncoderEnum8<OcaMediaStreamCastMode>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaConnection(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaConnection[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaConnection>(11, TestHelpers.RandomOcaMediaConnection)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaConnection>(11, OCP1.EncodedLengthClass<OcaMediaConnection>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaConnection>(11, OCP1.EncodeClass<OcaMediaConnection>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaConnection>(11, OcaMediaConnection.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaConnection>(11, OCP1.EncodeClass<OcaMediaConnection>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaCodingSchemeID(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaCoding(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaCoding[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaCoding>(11, TestHelpers.RandomOcaMediaCoding)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaCoding>(11, OCP1.EncodedLengthClass<OcaMediaCoding>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaCoding>(11, OCP1.EncodeClass<OcaMediaCoding>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaCoding>(11, OcaMediaCoding.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaCoding>(11, OCP1.EncodeClass<OcaMediaCoding>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaSourceConnector(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaSourceConnector[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaSourceConnector>(11, TestHelpers.RandomOcaMediaSourceConnector)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaSourceConnector>(11, OCP1.EncodedLengthClass<OcaMediaSourceConnector>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaSourceConnector>(11, OCP1.EncodeClass<OcaMediaSourceConnector>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaSourceConnector>(11, OcaMediaSourceConnector.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaSourceConnector>(11, OCP1.EncodeClass<OcaMediaSourceConnector>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaSinkConnector(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaSinkConnector[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaSinkConnector>(11, TestHelpers.RandomOcaMediaSinkConnector)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaSinkConnector>(11, OCP1.EncodedLengthClass<OcaMediaSinkConnector>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaSinkConnector>(11, OCP1.EncodeClass<OcaMediaSinkConnector>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaSinkConnector>(11, OcaMediaSinkConnector.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaSinkConnector>(11, OCP1.EncodeClass<OcaMediaSinkConnector>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaGrouperStatusChangeType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaGrouperStatusChangeType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaGrouperStatusChangeType>(11, TestHelpers.RandomOcaGrouperStatusChangeType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaGrouperStatusChangeType>(11, OCP1.EncodedLengthEnum8<OcaGrouperStatusChangeType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaGrouperStatusChangeType>(11, OCP1.EncoderEnum8<OcaGrouperStatusChangeType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaGrouperStatusChangeType>(11, OCP1.DecoderEnum8<OcaGrouperStatusChangeType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaGrouperStatusChangeType>(11, OCP1.EncoderEnum8<OcaGrouperStatusChangeType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNotificationDeliveryMode(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNotificationDeliveryMode[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNotificationDeliveryMode>(11, TestHelpers.RandomOcaNotificationDeliveryMode)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNotificationDeliveryMode>(11, OCP1.EncodedLengthEnum8<OcaNotificationDeliveryMode>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNotificationDeliveryMode>(11, OCP1.EncoderEnum8<OcaNotificationDeliveryMode>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNotificationDeliveryMode>(11, OCP1.DecoderEnum8<OcaNotificationDeliveryMode>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNotificationDeliveryMode>(11, OCP1.EncoderEnum8<OcaNotificationDeliveryMode>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaSubscriptionManagerState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaSubscriptionManagerState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaSubscriptionManagerState>(11, TestHelpers.RandomOcaSubscriptionManagerState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaSubscriptionManagerState>(11, OCP1.EncodedLengthEnum8<OcaSubscriptionManagerState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaSubscriptionManagerState>(11, OCP1.EncoderEnum8<OcaSubscriptionManagerState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaSubscriptionManagerState>(11, OCP1.DecoderEnum8<OcaSubscriptionManagerState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaSubscriptionManagerState>(11, OCP1.EncoderEnum8<OcaSubscriptionManagerState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDBz(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDBr(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaDBr[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaDBr>(11, TestHelpers.RandomOcaDBr)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaDBr>(11, OCP1.EncodedLengthClass<OcaDBr>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaDBr>(11, OCP1.EncodeClass<OcaDBr>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaDBr>(11, OcaDBr.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaDBr>(11, OCP1.EncodeClass<OcaDBr>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDBV(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDBu(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaVoltage(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaCurrent(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaImpedance(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaImpedance[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaImpedance>(11, TestHelpers.RandomOcaImpedance)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaImpedance>(11, OCP1.EncodedLengthClass<OcaImpedance>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaImpedance>(11, OCP1.EncodeClass<OcaImpedance>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaImpedance>(11, OcaImpedance.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaImpedance>(11, OCP1.EncodeClass<OcaImpedance>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMuteState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMuteState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMuteState>(11, TestHelpers.RandomOcaMuteState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMuteState>(11, OCP1.EncodedLengthEnum8<OcaMuteState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMuteState>(11, OCP1.EncoderEnum8<OcaMuteState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMuteState>(11, OCP1.DecoderEnum8<OcaMuteState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMuteState>(11, OCP1.EncoderEnum8<OcaMuteState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPolarityState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPolarityState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPolarityState>(11, TestHelpers.RandomOcaPolarityState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPolarityState>(11, OCP1.EncodedLengthEnum8<OcaPolarityState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPolarityState>(11, OCP1.EncoderEnum8<OcaPolarityState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPolarityState>(11, OCP1.DecoderEnum8<OcaPolarityState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPolarityState>(11, OCP1.EncoderEnum8<OcaPolarityState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDelayUnit(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaDelayUnit[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaDelayUnit>(11, TestHelpers.RandomOcaDelayUnit)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaDelayUnit>(11, OCP1.EncodedLengthEnum8<OcaDelayUnit>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaDelayUnit>(11, OCP1.EncoderEnum8<OcaDelayUnit>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaDelayUnit>(11, OCP1.DecoderEnum8<OcaDelayUnit>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaDelayUnit>(11, OCP1.EncoderEnum8<OcaDelayUnit>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDelayValue(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaDelayValue[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaDelayValue>(11, TestHelpers.RandomOcaDelayValue)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaDelayValue>(11, OCP1.EncodedLengthClass<OcaDelayValue>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaDelayValue>(11, OCP1.EncodeClass<OcaDelayValue>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaDelayValue>(11, OcaDelayValue.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaDelayValue>(11, OCP1.EncodeClass<OcaDelayValue>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaFrequency(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaFrequencyResponse(Random random) {
    {
    }
    {
      bool _ok = true;
      Dictionary<System.Single, System.Single> val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomMap<System.Single, System.Single>(TestHelpers.RandomSingle, TestHelpers.RandomSingle)(random);
      len = OCP1.EncodedLengthMap<System.Single, System.Single>(OCP1.EncodedLengthSingle, OCP1.EncodedLengthSingle)(val);
      buffer = new byte[len];
      end = OCP1.EncoderMap<System.Single, System.Single>(OCP1.EncodeSingle, OCP1.EncodeSingle)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderMap<System.Single, System.Single>(OCP1.DecodeSingle, OCP1.DecodeSingle)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderMap<System.Single, System.Single>(OCP1.EncodeSingle, OCP1.EncodeSingle)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTransferFunction(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTransferFunction[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTransferFunction>(11, TestHelpers.RandomOcaTransferFunction)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTransferFunction>(11, OCP1.EncodedLengthClass<OcaTransferFunction>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTransferFunction>(11, OCP1.EncodeClass<OcaTransferFunction>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTransferFunction>(11, OcaTransferFunction.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTransferFunction>(11, OCP1.EncodeClass<OcaTransferFunction>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeOfDay(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt64 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt64(random);
      len = OCP1.EncodedLengthUInt64(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt64(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt64(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt64(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeInterval(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPeriod(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt32 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt32(random);
      len = OCP1.EncodedLengthUInt32(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt32(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt32(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt32(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaClassicalFilterShape(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaClassicalFilterShape[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaClassicalFilterShape>(11, TestHelpers.RandomOcaClassicalFilterShape)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaClassicalFilterShape>(11, OCP1.EncodedLengthEnum8<OcaClassicalFilterShape>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaClassicalFilterShape>(11, OCP1.EncoderEnum8<OcaClassicalFilterShape>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaClassicalFilterShape>(11, OCP1.DecoderEnum8<OcaClassicalFilterShape>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaClassicalFilterShape>(11, OCP1.EncoderEnum8<OcaClassicalFilterShape>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaFilterPassband(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaFilterPassband[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaFilterPassband>(11, TestHelpers.RandomOcaFilterPassband)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaFilterPassband>(11, OCP1.EncodedLengthEnum8<OcaFilterPassband>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaFilterPassband>(11, OCP1.EncoderEnum8<OcaFilterPassband>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaFilterPassband>(11, OCP1.DecoderEnum8<OcaFilterPassband>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaFilterPassband>(11, OCP1.EncoderEnum8<OcaFilterPassband>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaParametricEQShape(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaParametricEQShape[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaParametricEQShape>(11, TestHelpers.RandomOcaParametricEQShape)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaParametricEQShape>(11, OCP1.EncodedLengthEnum8<OcaParametricEQShape>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaParametricEQShape>(11, OCP1.EncoderEnum8<OcaParametricEQShape>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaParametricEQShape>(11, OCP1.DecoderEnum8<OcaParametricEQShape>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaParametricEQShape>(11, OCP1.EncoderEnum8<OcaParametricEQShape>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaDynamicsFunction(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaDynamicsFunction[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaDynamicsFunction>(11, TestHelpers.RandomOcaDynamicsFunction)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaDynamicsFunction>(11, OCP1.EncodedLengthEnum8<OcaDynamicsFunction>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaDynamicsFunction>(11, OCP1.EncoderEnum8<OcaDynamicsFunction>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaDynamicsFunction>(11, OCP1.DecoderEnum8<OcaDynamicsFunction>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaDynamicsFunction>(11, OCP1.EncoderEnum8<OcaDynamicsFunction>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPilotToneDetectorSpec(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPilotToneDetectorSpec[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPilotToneDetectorSpec>(11, TestHelpers.RandomOcaPilotToneDetectorSpec)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPilotToneDetectorSpec>(11, OCP1.EncodedLengthClass<OcaPilotToneDetectorSpec>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPilotToneDetectorSpec>(11, OCP1.EncodeClass<OcaPilotToneDetectorSpec>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPilotToneDetectorSpec>(11, OcaPilotToneDetectorSpec.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPilotToneDetectorSpec>(11, OCP1.EncodeClass<OcaPilotToneDetectorSpec>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaWaveformType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaWaveformType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaWaveformType>(11, TestHelpers.RandomOcaWaveformType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaWaveformType>(11, OCP1.EncodedLengthEnum8<OcaWaveformType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaWaveformType>(11, OCP1.EncoderEnum8<OcaWaveformType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaWaveformType>(11, OCP1.DecoderEnum8<OcaWaveformType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaWaveformType>(11, OCP1.EncoderEnum8<OcaWaveformType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaSweepType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaSweepType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaSweepType>(11, TestHelpers.RandomOcaSweepType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaSweepType>(11, OCP1.EncodedLengthEnum8<OcaSweepType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaSweepType>(11, OCP1.EncoderEnum8<OcaSweepType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaSweepType>(11, OCP1.DecoderEnum8<OcaSweepType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaSweepType>(11, OCP1.EncoderEnum8<OcaSweepType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaUnitOfMeasure(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaUnitOfMeasure[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaUnitOfMeasure>(11, TestHelpers.RandomOcaUnitOfMeasure)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaUnitOfMeasure>(11, OCP1.EncodedLengthEnum8<OcaUnitOfMeasure>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaUnitOfMeasure>(11, OCP1.EncoderEnum8<OcaUnitOfMeasure>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaUnitOfMeasure>(11, OCP1.DecoderEnum8<OcaUnitOfMeasure>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaUnitOfMeasure>(11, OCP1.EncoderEnum8<OcaUnitOfMeasure>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPresentationUnit(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPresentationUnit[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPresentationUnit>(11, TestHelpers.RandomOcaPresentationUnit)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPresentationUnit>(11, OCP1.EncodedLengthEnum8<OcaPresentationUnit>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPresentationUnit>(11, OCP1.EncoderEnum8<OcaPresentationUnit>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPresentationUnit>(11, OCP1.DecoderEnum8<OcaPresentationUnit>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPresentationUnit>(11, OCP1.EncoderEnum8<OcaPresentationUnit>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTemperature(Random random) {
    {
    }
    {
      bool _ok = true;
      System.Single val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomSingle(random);
      len = OCP1.EncodedLengthSingle(val);
      buffer = new byte[len];
      end = OCP1.EncodeSingle(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeSingle(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeSingle(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLevelDetectionLaw(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLevelDetectionLaw[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLevelDetectionLaw>(11, TestHelpers.RandomOcaLevelDetectionLaw)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLevelDetectionLaw>(11, OCP1.EncodedLengthEnum8<OcaLevelDetectionLaw>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLevelDetectionLaw>(11, OCP1.EncoderEnum8<OcaLevelDetectionLaw>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLevelDetectionLaw>(11, OCP1.DecoderEnum8<OcaLevelDetectionLaw>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLevelDetectionLaw>(11, OCP1.EncoderEnum8<OcaLevelDetectionLaw>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaSensorReadingState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaSensorReadingState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaSensorReadingState>(11, TestHelpers.RandomOcaSensorReadingState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaSensorReadingState>(11, OCP1.EncodedLengthEnum8<OcaSensorReadingState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaSensorReadingState>(11, OCP1.EncoderEnum8<OcaSensorReadingState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaSensorReadingState>(11, OCP1.DecoderEnum8<OcaSensorReadingState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaSensorReadingState>(11, OCP1.EncoderEnum8<OcaSensorReadingState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLevelMeterLaw(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLevelMeterLaw[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLevelMeterLaw>(11, TestHelpers.RandomOcaLevelMeterLaw)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLevelMeterLaw>(11, OCP1.EncodedLengthEnum8<OcaLevelMeterLaw>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLevelMeterLaw>(11, OCP1.EncoderEnum8<OcaLevelMeterLaw>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLevelMeterLaw>(11, OCP1.DecoderEnum8<OcaLevelMeterLaw>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLevelMeterLaw>(11, OCP1.EncoderEnum8<OcaLevelMeterLaw>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaBlockMember(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaBlockMember[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaBlockMember>(11, TestHelpers.RandomOcaBlockMember)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaBlockMember>(11, OCP1.EncodedLengthClass<OcaBlockMember>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaBlockMember>(11, OCP1.EncodeClass<OcaBlockMember>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaBlockMember>(11, OcaBlockMember.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaBlockMember>(11, OCP1.EncodeClass<OcaBlockMember>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaGlobalBlockTypeIdentifier(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaGlobalBlockTypeIdentifier[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaGlobalBlockTypeIdentifier>(11, TestHelpers.RandomOcaGlobalBlockTypeIdentifier)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaGlobalBlockTypeIdentifier>(11, OCP1.EncodedLengthClass<OcaGlobalBlockTypeIdentifier>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaGlobalBlockTypeIdentifier>(11, OCP1.EncodeClass<OcaGlobalBlockTypeIdentifier>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaGlobalBlockTypeIdentifier>(11, OcaGlobalBlockTypeIdentifier.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaGlobalBlockTypeIdentifier>(11, OCP1.EncodeClass<OcaGlobalBlockTypeIdentifier>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPort(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPort[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPort>(11, TestHelpers.RandomOcaPort)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPort>(11, OCP1.EncodedLengthClass<OcaPort>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPort>(11, OCP1.EncodeClass<OcaPort>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPort>(11, OcaPort.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPort>(11, OCP1.EncodeClass<OcaPort>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaSignalPath(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaSignalPath[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaSignalPath>(11, TestHelpers.RandomOcaSignalPath)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaSignalPath>(11, OCP1.EncodedLengthClass<OcaSignalPath>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaSignalPath>(11, OCP1.EncodeClass<OcaSignalPath>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaSignalPath>(11, OcaSignalPath.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaSignalPath>(11, OCP1.EncodeClass<OcaSignalPath>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaProtoONo(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt32 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt32(random);
      len = OCP1.EncodedLengthUInt32(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt32(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt32(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt32(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaProtoMember(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt32 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt32(random);
      len = OCP1.EncodedLengthUInt32(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt32(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt32(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt32(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaProtoObjectIdentification(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaProtoObjectIdentification[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaProtoObjectIdentification>(11, TestHelpers.RandomOcaProtoObjectIdentification)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaProtoObjectIdentification>(11, OCP1.EncodedLengthClass<OcaProtoObjectIdentification>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaProtoObjectIdentification>(11, OCP1.EncodeClass<OcaProtoObjectIdentification>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaProtoObjectIdentification>(11, OcaProtoObjectIdentification.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaProtoObjectIdentification>(11, OCP1.EncodeClass<OcaProtoObjectIdentification>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaProtoPortID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaProtoPortID[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaProtoPortID>(11, TestHelpers.RandomOcaProtoPortID)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaProtoPortID>(11, OCP1.EncodedLengthClass<OcaProtoPortID>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaProtoPortID>(11, OCP1.EncodeClass<OcaProtoPortID>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaProtoPortID>(11, OcaProtoPortID.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaProtoPortID>(11, OCP1.EncodeClass<OcaProtoPortID>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaProtoPort(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaProtoPort[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaProtoPort>(11, TestHelpers.RandomOcaProtoPort)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaProtoPort>(11, OCP1.EncodedLengthClass<OcaProtoPort>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaProtoPort>(11, OCP1.EncodeClass<OcaProtoPort>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaProtoPort>(11, OcaProtoPort.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaProtoPort>(11, OCP1.EncodeClass<OcaProtoPort>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaProtoSignalPath(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaProtoSignalPath[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaProtoSignalPath>(11, TestHelpers.RandomOcaProtoSignalPath)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaProtoSignalPath>(11, OCP1.EncodedLengthClass<OcaProtoSignalPath>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaProtoSignalPath>(11, OCP1.EncodeClass<OcaProtoSignalPath>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaProtoSignalPath>(11, OcaProtoSignalPath.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaProtoSignalPath>(11, OCP1.EncodeClass<OcaProtoSignalPath>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMatrixCoordinate(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaObjectSearchResult(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaObjectSearchResult[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaObjectSearchResult>(11, TestHelpers.RandomOcaObjectSearchResult)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaObjectSearchResult>(11, OCP1.EncodedLengthClass<OcaObjectSearchResult>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaObjectSearchResult>(11, OCP1.EncodeClass<OcaObjectSearchResult>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaObjectSearchResult>(11, OcaObjectSearchResult.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaObjectSearchResult>(11, OCP1.EncodeClass<OcaObjectSearchResult>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaObjectSearchResultFlags(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaObjectSearchResultFlags[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaObjectSearchResultFlags>(11, TestHelpers.RandomOcaObjectSearchResultFlags)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaObjectSearchResultFlags>(11, OCP1.EncodedLengthEnum16<OcaObjectSearchResultFlags>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaObjectSearchResultFlags>(11, OCP1.EncoderEnum16<OcaObjectSearchResultFlags>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaObjectSearchResultFlags>(11, OCP1.DecoderEnum16<OcaObjectSearchResultFlags>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaObjectSearchResultFlags>(11, OCP1.EncoderEnum16<OcaObjectSearchResultFlags>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaGrouperGroup(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaGrouperGroup[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaGrouperGroup>(11, TestHelpers.RandomOcaGrouperGroup)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaGrouperGroup>(11, OCP1.EncodedLengthClass<OcaGrouperGroup>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaGrouperGroup>(11, OCP1.EncodeClass<OcaGrouperGroup>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaGrouperGroup>(11, OcaGrouperGroup.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaGrouperGroup>(11, OCP1.EncodeClass<OcaGrouperGroup>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaGrouperCitizen(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaGrouperCitizen[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaGrouperCitizen>(11, TestHelpers.RandomOcaGrouperCitizen)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaGrouperCitizen>(11, OCP1.EncodedLengthClass<OcaGrouperCitizen>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaGrouperCitizen>(11, OCP1.EncodeClass<OcaGrouperCitizen>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaGrouperCitizen>(11, OcaGrouperCitizen.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaGrouperCitizen>(11, OCP1.EncodeClass<OcaGrouperCitizen>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaGrouperEnrollment(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaGrouperEnrollment[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaGrouperEnrollment>(11, TestHelpers.RandomOcaGrouperEnrollment)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaGrouperEnrollment>(11, OCP1.EncodedLengthClass<OcaGrouperEnrollment>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaGrouperEnrollment>(11, OCP1.EncodeClass<OcaGrouperEnrollment>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaGrouperEnrollment>(11, OcaGrouperEnrollment.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaGrouperEnrollment>(11, OCP1.EncodeClass<OcaGrouperEnrollment>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPositionAndRotationFlags(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPositionAndRotationFlags[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPositionAndRotationFlags>(11, TestHelpers.RandomOcaPositionAndRotationFlags)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPositionAndRotationFlags>(11, OCP1.EncodedLengthEnum16<OcaPositionAndRotationFlags>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPositionAndRotationFlags>(11, OCP1.EncoderEnum16<OcaPositionAndRotationFlags>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPositionAndRotationFlags>(11, OCP1.DecoderEnum16<OcaPositionAndRotationFlags>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPositionAndRotationFlags>(11, OCP1.EncoderEnum16<OcaPositionAndRotationFlags>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaGrouperMode(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaGrouperMode[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaGrouperMode>(11, TestHelpers.RandomOcaGrouperMode)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaGrouperMode>(11, OCP1.EncodedLengthEnum8<OcaGrouperMode>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaGrouperMode>(11, OCP1.EncoderEnum8<OcaGrouperMode>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaGrouperMode>(11, OCP1.DecoderEnum8<OcaGrouperMode>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaGrouperMode>(11, OCP1.EncoderEnum8<OcaGrouperMode>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaObserverState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaObserverState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaObserverState>(11, TestHelpers.RandomOcaObserverState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaObserverState>(11, OCP1.EncodedLengthEnum8<OcaObserverState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaObserverState>(11, OCP1.EncoderEnum8<OcaObserverState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaObserverState>(11, OCP1.DecoderEnum8<OcaObserverState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaObserverState>(11, OCP1.EncoderEnum8<OcaObserverState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaRelationalOperator(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaRelationalOperator[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaRelationalOperator>(11, TestHelpers.RandomOcaRelationalOperator)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaRelationalOperator>(11, OCP1.EncodedLengthEnum8<OcaRelationalOperator>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaRelationalOperator>(11, OCP1.EncoderEnum8<OcaRelationalOperator>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaRelationalOperator>(11, OCP1.DecoderEnum8<OcaRelationalOperator>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaRelationalOperator>(11, OCP1.EncoderEnum8<OcaRelationalOperator>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPowerSupplyType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPowerSupplyType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPowerSupplyType>(11, TestHelpers.RandomOcaPowerSupplyType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPowerSupplyType>(11, OCP1.EncodedLengthEnum8<OcaPowerSupplyType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPowerSupplyType>(11, OCP1.EncoderEnum8<OcaPowerSupplyType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPowerSupplyType>(11, OCP1.DecoderEnum8<OcaPowerSupplyType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPowerSupplyType>(11, OCP1.EncoderEnum8<OcaPowerSupplyType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPowerSupplyLocation(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPowerSupplyLocation[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPowerSupplyLocation>(11, TestHelpers.RandomOcaPowerSupplyLocation)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPowerSupplyLocation>(11, OCP1.EncodedLengthEnum8<OcaPowerSupplyLocation>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPowerSupplyLocation>(11, OCP1.EncoderEnum8<OcaPowerSupplyLocation>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPowerSupplyLocation>(11, OCP1.DecoderEnum8<OcaPowerSupplyLocation>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPowerSupplyLocation>(11, OCP1.EncoderEnum8<OcaPowerSupplyLocation>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaPowerSupplyState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPowerSupplyState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaPowerSupplyState>(11, TestHelpers.RandomOcaPowerSupplyState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaPowerSupplyState>(11, OCP1.EncodedLengthEnum8<OcaPowerSupplyState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaPowerSupplyState>(11, OCP1.EncoderEnum8<OcaPowerSupplyState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaPowerSupplyState>(11, OCP1.DecoderEnum8<OcaPowerSupplyState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaPowerSupplyState>(11, OCP1.EncoderEnum8<OcaPowerSupplyState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTaskGroupID(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTaskSlotID(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTaskState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTaskState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTaskState>(11, TestHelpers.RandomOcaTaskState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTaskState>(11, OCP1.EncodedLengthEnum8<OcaTaskState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTaskState>(11, OCP1.EncoderEnum8<OcaTaskState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTaskState>(11, OCP1.DecoderEnum8<OcaTaskState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTaskState>(11, OCP1.EncoderEnum8<OcaTaskState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTaskStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTaskStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTaskStatus>(11, TestHelpers.RandomOcaTaskStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTaskStatus>(11, OCP1.EncodedLengthClass<OcaTaskStatus>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTaskStatus>(11, OCP1.EncodeClass<OcaTaskStatus>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTaskStatus>(11, OcaTaskStatus.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTaskStatus>(11, OCP1.EncodeClass<OcaTaskStatus>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTaskCommand(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTaskCommand[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTaskCommand>(11, TestHelpers.RandomOcaTaskCommand)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTaskCommand>(11, OCP1.EncodedLengthEnum8<OcaTaskCommand>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTaskCommand>(11, OCP1.EncoderEnum8<OcaTaskCommand>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTaskCommand>(11, OCP1.DecoderEnum8<OcaTaskCommand>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTaskCommand>(11, OCP1.EncoderEnum8<OcaTaskCommand>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTaskManagerState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTaskManagerState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTaskManagerState>(11, TestHelpers.RandomOcaTaskManagerState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTaskManagerState>(11, OCP1.EncodedLengthEnum8<OcaTaskManagerState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTaskManagerState>(11, OCP1.EncoderEnum8<OcaTaskManagerState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTaskManagerState>(11, OCP1.DecoderEnum8<OcaTaskManagerState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTaskManagerState>(11, OCP1.EncoderEnum8<OcaTaskManagerState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaRamperInterpolationLaw(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaRamperInterpolationLaw[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaRamperInterpolationLaw>(11, TestHelpers.RandomOcaRamperInterpolationLaw)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaRamperInterpolationLaw>(11, OCP1.EncodedLengthEnum8<OcaRamperInterpolationLaw>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaRamperInterpolationLaw>(11, OCP1.EncoderEnum8<OcaRamperInterpolationLaw>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaRamperInterpolationLaw>(11, OCP1.DecoderEnum8<OcaRamperInterpolationLaw>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaRamperInterpolationLaw>(11, OCP1.EncoderEnum8<OcaRamperInterpolationLaw>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibVolType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibVolType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLibVolType>(11, TestHelpers.RandomOcaLibVolType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLibVolType>(11, OCP1.EncodedLengthEnum8<OcaLibVolType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLibVolType>(11, OCP1.EncoderEnum8<OcaLibVolType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLibVolType>(11, OCP1.DecoderEnum8<OcaLibVolType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLibVolType>(11, OCP1.EncoderEnum8<OcaLibVolType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibVolID(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt32 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt32(random);
      len = OCP1.EncodedLengthUInt32(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt32(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt32(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt32(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibVolIdentifier(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibVolIdentifier[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLibVolIdentifier>(11, TestHelpers.RandomOcaLibVolIdentifier)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLibVolIdentifier>(11, OCP1.EncodedLengthClass<OcaLibVolIdentifier>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLibVolIdentifier>(11, OCP1.EncodeClass<OcaLibVolIdentifier>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLibVolIdentifier>(11, OcaLibVolIdentifier.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLibVolIdentifier>(11, OCP1.EncodeClass<OcaLibVolIdentifier>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibAccess(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibAccess[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLibAccess>(11, TestHelpers.RandomOcaLibAccess)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLibAccess>(11, OCP1.EncodedLengthEnum8<OcaLibAccess>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLibAccess>(11, OCP1.EncoderEnum8<OcaLibAccess>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLibAccess>(11, OCP1.DecoderEnum8<OcaLibAccess>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLibAccess>(11, OCP1.EncoderEnum8<OcaLibAccess>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibVolMetadata(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibVolMetadata[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLibVolMetadata>(11, TestHelpers.RandomOcaLibVolMetadata)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLibVolMetadata>(11, OCP1.EncodedLengthClass<OcaLibVolMetadata>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLibVolMetadata>(11, OCP1.EncodeClass<OcaLibVolMetadata>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLibVolMetadata>(11, OcaLibVolMetadata.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLibVolMetadata>(11, OCP1.EncodeClass<OcaLibVolMetadata>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibVol(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibVol[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLibVol>(11, TestHelpers.RandomOcaLibVol)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLibVol>(11, OCP1.EncodedLengthClass<OcaLibVol>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLibVol>(11, OCP1.EncodeClass<OcaLibVol>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLibVol>(11, OcaLibVol.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLibVol>(11, OCP1.EncodeClass<OcaLibVol>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibVolData_ParamSet(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibVolData_ParamSet[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLibVolData_ParamSet>(11, TestHelpers.RandomOcaLibVolData_ParamSet)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLibVolData_ParamSet>(11, OCP1.EncodedLengthClass<OcaLibVolData_ParamSet>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLibVolData_ParamSet>(11, OCP1.EncodeClass<OcaLibVolData_ParamSet>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLibVolData_ParamSet>(11, OcaLibVolData_ParamSet.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLibVolData_ParamSet>(11, OCP1.EncodeClass<OcaLibVolData_ParamSet>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaLibParamSetAssignment(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibParamSetAssignment[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaLibParamSetAssignment>(11, TestHelpers.RandomOcaLibParamSetAssignment)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaLibParamSetAssignment>(11, OCP1.EncodedLengthClass<OcaLibParamSetAssignment>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaLibParamSetAssignment>(11, OCP1.EncodeClass<OcaLibParamSetAssignment>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaLibParamSetAssignment>(11, OcaLibParamSetAssignment.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaLibParamSetAssignment>(11, OCP1.EncodeClass<OcaLibParamSetAssignment>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkLinkType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkLinkType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkLinkType>(11, TestHelpers.RandomOcaNetworkLinkType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkLinkType>(11, OCP1.EncodedLengthEnum8<OcaNetworkLinkType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkLinkType>(11, OCP1.EncoderEnum8<OcaNetworkLinkType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkLinkType>(11, OCP1.DecoderEnum8<OcaNetworkLinkType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkLinkType>(11, OCP1.EncoderEnum8<OcaNetworkLinkType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkSystemInterfaceDescriptor(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkSystemInterfaceDescriptor[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, TestHelpers.RandomOcaNetworkSystemInterfaceDescriptor)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, OCP1.EncodedLengthClass<OcaNetworkSystemInterfaceDescriptor>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, OCP1.EncodeClass<OcaNetworkSystemInterfaceDescriptor>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, OcaNetworkSystemInterfaceDescriptor.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, OCP1.EncodeClass<OcaNetworkSystemInterfaceDescriptor>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaApplicationNetworkState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaApplicationNetworkState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaApplicationNetworkState>(11, TestHelpers.RandomOcaApplicationNetworkState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaApplicationNetworkState>(11, OCP1.EncodedLengthEnum8<OcaApplicationNetworkState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaApplicationNetworkState>(11, OCP1.EncoderEnum8<OcaApplicationNetworkState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaApplicationNetworkState>(11, OCP1.DecoderEnum8<OcaApplicationNetworkState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaApplicationNetworkState>(11, OCP1.EncoderEnum8<OcaApplicationNetworkState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaApplicationNetworkCommand(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaApplicationNetworkCommand[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaApplicationNetworkCommand>(11, TestHelpers.RandomOcaApplicationNetworkCommand)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaApplicationNetworkCommand>(11, OCP1.EncodedLengthEnum8<OcaApplicationNetworkCommand>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaApplicationNetworkCommand>(11, OCP1.EncoderEnum8<OcaApplicationNetworkCommand>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaApplicationNetworkCommand>(11, OCP1.DecoderEnum8<OcaApplicationNetworkCommand>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaApplicationNetworkCommand>(11, OCP1.EncoderEnum8<OcaApplicationNetworkCommand>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkMediaProtocol(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkMediaProtocol[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkMediaProtocol>(11, TestHelpers.RandomOcaNetworkMediaProtocol)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkMediaProtocol>(11, OCP1.EncodedLengthEnum8<OcaNetworkMediaProtocol>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkMediaProtocol>(11, OCP1.EncoderEnum8<OcaNetworkMediaProtocol>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkMediaProtocol>(11, OCP1.DecoderEnum8<OcaNetworkMediaProtocol>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkMediaProtocol>(11, OCP1.EncoderEnum8<OcaNetworkMediaProtocol>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkControlProtocol(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkControlProtocol[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkControlProtocol>(11, TestHelpers.RandomOcaNetworkControlProtocol)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkControlProtocol>(11, OCP1.EncodedLengthEnum8<OcaNetworkControlProtocol>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkControlProtocol>(11, OCP1.EncoderEnum8<OcaNetworkControlProtocol>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkControlProtocol>(11, OCP1.DecoderEnum8<OcaNetworkControlProtocol>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkControlProtocol>(11, OCP1.EncoderEnum8<OcaNetworkControlProtocol>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaConnectorCommand(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaConnectorCommand[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaConnectorCommand>(11, TestHelpers.RandomOcaMediaConnectorCommand)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaConnectorCommand>(11, OCP1.EncodedLengthEnum8<OcaMediaConnectorCommand>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorCommand>(11, OCP1.EncoderEnum8<OcaMediaConnectorCommand>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaConnectorCommand>(11, OCP1.DecoderEnum8<OcaMediaConnectorCommand>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaConnectorCommand>(11, OCP1.EncoderEnum8<OcaMediaConnectorCommand>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaSDPString(Random random) {
    {
    }
    {
      bool _ok = true;
      System.String val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomString(random);
      len = OCP1.EncodedLengthString(val);
      buffer = new byte[len];
      end = OCP1.EncodeString(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeString(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeString(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaClockAvailability(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaClockAvailability[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaClockAvailability>(11, TestHelpers.RandomOcaMediaClockAvailability)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaClockAvailability>(11, OCP1.EncodedLengthEnum8<OcaMediaClockAvailability>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaClockAvailability>(11, OCP1.EncoderEnum8<OcaMediaClockAvailability>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaClockAvailability>(11, OCP1.DecoderEnum8<OcaMediaClockAvailability>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaClockAvailability>(11, OCP1.EncoderEnum8<OcaMediaClockAvailability>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaClockRate(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaClockRate[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaClockRate>(11, TestHelpers.RandomOcaMediaClockRate)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaClockRate>(11, OCP1.EncodedLengthClass<OcaMediaClockRate>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaClockRate>(11, OCP1.EncodeClass<OcaMediaClockRate>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaClockRate>(11, OcaMediaClockRate.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaClockRate>(11, OCP1.EncodeClass<OcaMediaClockRate>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeReferenceType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimeReferenceType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTimeReferenceType>(11, TestHelpers.RandomOcaTimeReferenceType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTimeReferenceType>(11, OCP1.EncodedLengthEnum8<OcaTimeReferenceType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTimeReferenceType>(11, OCP1.EncoderEnum8<OcaTimeReferenceType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTimeReferenceType>(11, OCP1.DecoderEnum8<OcaTimeReferenceType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTimeReferenceType>(11, OCP1.EncoderEnum8<OcaTimeReferenceType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeProtocol(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimeProtocol[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTimeProtocol>(11, TestHelpers.RandomOcaTimeProtocol)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTimeProtocol>(11, OCP1.EncodedLengthEnum8<OcaTimeProtocol>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTimeProtocol>(11, OCP1.EncoderEnum8<OcaTimeProtocol>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTimeProtocol>(11, OCP1.DecoderEnum8<OcaTimeProtocol>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTimeProtocol>(11, OCP1.EncoderEnum8<OcaTimeProtocol>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeSourceAvailability(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimeSourceAvailability[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTimeSourceAvailability>(11, TestHelpers.RandomOcaTimeSourceAvailability)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTimeSourceAvailability>(11, OCP1.EncodedLengthEnum8<OcaTimeSourceAvailability>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTimeSourceAvailability>(11, OCP1.EncoderEnum8<OcaTimeSourceAvailability>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTimeSourceAvailability>(11, OCP1.DecoderEnum8<OcaTimeSourceAvailability>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTimeSourceAvailability>(11, OCP1.EncoderEnum8<OcaTimeSourceAvailability>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeMode(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimeMode[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTimeMode>(11, TestHelpers.RandomOcaTimeMode)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTimeMode>(11, OCP1.EncodedLengthEnum8<OcaTimeMode>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTimeMode>(11, OCP1.EncoderEnum8<OcaTimeMode>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTimeMode>(11, OCP1.DecoderEnum8<OcaTimeMode>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTimeMode>(11, OCP1.EncoderEnum8<OcaTimeMode>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeUnits(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimeUnits[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTimeUnits>(11, TestHelpers.RandomOcaTimeUnits)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTimeUnits>(11, OCP1.EncodedLengthEnum8<OcaTimeUnits>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTimeUnits>(11, OCP1.EncoderEnum8<OcaTimeUnits>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTimeUnits>(11, OCP1.DecoderEnum8<OcaTimeUnits>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTimeUnits>(11, OCP1.EncoderEnum8<OcaTimeUnits>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeSourceSyncStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimeSourceSyncStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaTimeSourceSyncStatus>(11, TestHelpers.RandomOcaTimeSourceSyncStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaTimeSourceSyncStatus>(11, OCP1.EncodedLengthEnum8<OcaTimeSourceSyncStatus>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaTimeSourceSyncStatus>(11, OCP1.EncoderEnum8<OcaTimeSourceSyncStatus>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaTimeSourceSyncStatus>(11, OCP1.DecoderEnum8<OcaTimeSourceSyncStatus>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaTimeSourceSyncStatus>(11, OCP1.EncoderEnum8<OcaTimeSourceSyncStatus>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaTimeOffset(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt64 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt64(random);
      len = OCP1.EncodedLengthUInt64(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt64(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt64(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt64(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStreamConnectorPinIndex(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkSystemInterfaceID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkSystemInterfaceID[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkSystemInterfaceID>(11, TestHelpers.RandomOcaNetworkSystemInterfaceID)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkSystemInterfaceID>(11, OCP1.EncodedLengthClass<OcaNetworkSystemInterfaceID>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkSystemInterfaceID>(11, OCP1.EncodeClass<OcaNetworkSystemInterfaceID>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkSystemInterfaceID>(11, OcaNetworkSystemInterfaceID.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkSystemInterfaceID>(11, OCP1.EncodeClass<OcaNetworkSystemInterfaceID>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkStatistics(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkStatistics[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkStatistics>(11, TestHelpers.RandomOcaNetworkStatistics)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkStatistics>(11, OCP1.EncodedLengthClass<OcaNetworkStatistics>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkStatistics>(11, OCP1.EncodeClass<OcaNetworkStatistics>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkStatistics>(11, OcaNetworkStatistics.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkStatistics>(11, OCP1.EncodeClass<OcaNetworkStatistics>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStreamConnectorIdentification(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaStreamConnectorIdentification[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaStreamConnectorIdentification>(11, TestHelpers.RandomOcaStreamConnectorIdentification)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaStreamConnectorIdentification>(11, OCP1.EncodedLengthClass<OcaStreamConnectorIdentification>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaStreamConnectorIdentification>(11, OCP1.EncodeClass<OcaStreamConnectorIdentification>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaStreamConnectorIdentification>(11, OcaStreamConnectorIdentification.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaStreamConnectorIdentification>(11, OCP1.EncodeClass<OcaStreamConnectorIdentification>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStreamIndex(Random random) {
    {
    }
    {
      bool _ok = true;
      System.UInt16 val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomUInt16(random);
      len = OCP1.EncodedLengthUInt16(val);
      buffer = new byte[len];
      end = OCP1.EncodeUInt16(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecodeUInt16(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeUInt16(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStreamType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaStreamType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaStreamType>(11, TestHelpers.RandomOcaStreamType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaStreamType>(11, OCP1.EncodedLengthEnum8<OcaStreamType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaStreamType>(11, OCP1.EncoderEnum8<OcaStreamType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaStreamType>(11, OCP1.DecoderEnum8<OcaStreamType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaStreamType>(11, OCP1.EncoderEnum8<OcaStreamType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStreamStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaStreamStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaStreamStatus>(11, TestHelpers.RandomOcaStreamStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaStreamStatus>(11, OCP1.EncodedLengthEnum8<OcaStreamStatus>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaStreamStatus>(11, OCP1.EncoderEnum8<OcaStreamStatus>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaStreamStatus>(11, OCP1.DecoderEnum8<OcaStreamStatus>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaStreamStatus>(11, OCP1.EncoderEnum8<OcaStreamStatus>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStream(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaStream[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaStream>(11, TestHelpers.RandomOcaStream)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaStream>(11, OCP1.EncodedLengthClass<OcaStream>())(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaStream>(11, OCP1.EncodeClass<OcaStream>())(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaStream>(11, OcaStream.OCP1Decode)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaStream>(11, OCP1.EncodeClass<OcaStream>())(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaClockLockState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaClockLockState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaClockLockState>(11, TestHelpers.RandomOcaMediaClockLockState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaClockLockState>(11, OCP1.EncodedLengthEnum8<OcaMediaClockLockState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaClockLockState>(11, OCP1.EncoderEnum8<OcaMediaClockLockState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaClockLockState>(11, OCP1.DecoderEnum8<OcaMediaClockLockState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaClockLockState>(11, OCP1.EncoderEnum8<OcaMediaClockLockState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaMediaClockType(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaMediaClockType[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaMediaClockType>(11, TestHelpers.RandomOcaMediaClockType)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaMediaClockType>(11, OCP1.EncodedLengthEnum8<OcaMediaClockType>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaMediaClockType>(11, OCP1.EncoderEnum8<OcaMediaClockType>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaMediaClockType>(11, OCP1.DecoderEnum8<OcaMediaClockType>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaMediaClockType>(11, OCP1.EncoderEnum8<OcaMediaClockType>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaRamperCommand(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaRamperCommand[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaRamperCommand>(11, TestHelpers.RandomOcaRamperCommand)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaRamperCommand>(11, OCP1.EncodedLengthEnum8<OcaRamperCommand>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaRamperCommand>(11, OCP1.EncoderEnum8<OcaRamperCommand>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaRamperCommand>(11, OCP1.DecoderEnum8<OcaRamperCommand>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaRamperCommand>(11, OCP1.EncoderEnum8<OcaRamperCommand>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaRamperState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaRamperState[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaRamperState>(11, TestHelpers.RandomOcaRamperState)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaRamperState>(11, OCP1.EncodedLengthEnum8<OcaRamperState>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaRamperState>(11, OCP1.EncoderEnum8<OcaRamperState>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaRamperState>(11, OCP1.DecoderEnum8<OcaRamperState>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaRamperState>(11, OCP1.EncoderEnum8<OcaRamperState>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkStatus>(11, TestHelpers.RandomOcaNetworkStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkStatus>(11, OCP1.EncodedLengthEnum8<OcaNetworkStatus>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkStatus>(11, OCP1.EncoderEnum8<OcaNetworkStatus>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkStatus>(11, OCP1.DecoderEnum8<OcaNetworkStatus>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkStatus>(11, OCP1.EncoderEnum8<OcaNetworkStatus>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaStreamConnectorStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaStreamConnectorStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaStreamConnectorStatus>(11, TestHelpers.RandomOcaStreamConnectorStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaStreamConnectorStatus>(11, OCP1.EncodedLengthEnum8<OcaStreamConnectorStatus>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaStreamConnectorStatus>(11, OCP1.EncoderEnum8<OcaStreamConnectorStatus>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaStreamConnectorStatus>(11, OCP1.DecoderEnum8<OcaStreamConnectorStatus>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaStreamConnectorStatus>(11, OCP1.EncoderEnum8<OcaStreamConnectorStatus>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkSignalChannelStatus(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkSignalChannelStatus[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkSignalChannelStatus>(11, TestHelpers.RandomOcaNetworkSignalChannelStatus)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkSignalChannelStatus>(11, OCP1.EncodedLengthEnum8<OcaNetworkSignalChannelStatus>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkSignalChannelStatus>(11, OCP1.EncoderEnum8<OcaNetworkSignalChannelStatus>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkSignalChannelStatus>(11, OCP1.DecoderEnum8<OcaNetworkSignalChannelStatus>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkSignalChannelStatus>(11, OCP1.EncoderEnum8<OcaNetworkSignalChannelStatus>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
  public static void TestOcaNetworkMediaSourceOrSink(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaNetworkMediaSourceOrSink[] val_decoded, val;
      uint len, end;
      byte[] buffer;
      
      val = TestHelpers.RandomArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, TestHelpers.RandomOcaNetworkMediaSourceOrSink)(random);
      len = OCP1.EncodedLengthArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, OCP1.EncodedLengthEnum8<OcaNetworkMediaSourceOrSink>)(val);
      buffer = new byte[len];
      end = OCP1.EncoderArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, OCP1.EncoderEnum8<OcaNetworkMediaSourceOrSink>)(buffer, 0, val);
      
      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      end = OCP1.DecoderArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, OCP1.DecoderEnum8<OcaNetworkMediaSourceOrSink>)(buffer, 0, out val_decoded);
      
      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }
      
      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncoderArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, OCP1.EncoderEnum8<OcaNetworkMediaSourceOrSink>)(nbuffer, 0, val_decoded);
      
        if (!buffer.SequenceEqual(nbuffer)) {
          Console.WriteLine("Not equal after decode: {0} vs. {1}", val, val_decoded);
          _ok = false;
        }
      }
      if (_ok) {
        ok ++;
      } else {
        failed ++;
      }
      if (!_ok) {
        Console.WriteLine("FAILED bytes: "+BitConverter.ToString(buffer));
        throw new Exception("Something was off.");
      }
    }
  }
}