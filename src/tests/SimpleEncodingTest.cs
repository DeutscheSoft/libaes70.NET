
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
    TestOcaClassAuthorityID(random);
    TestOcaComponent(random);
    TestOcaVersion(random);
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
    TestOcaGlobalTypeIdentifier(random);
    TestOcaParameterMask(random);
    TestOcaStringComparisonType(random);
    TestOcaPositionDescriptorFieldFlags(random);
    TestOcaPositionCoordinateSystem(random);
    TestOcaPositionDescriptor(random);
    TestOcaManagerDescriptor(random);
    TestOcaModelGUID(random);
    TestOcaModelDescription(random);
    TestOcaResetCause(random);
    TestOcaPowerState(random);
    TestOcaEvent(random);
    TestOcaMethod(random);
    TestOcaPropertyChangeType(random);
    TestOcaLibVolID(random);
    TestOcaMediaConnectorID(random);
    TestOcaMediaConnectorState(random);
    TestOcaMediaConnectorStatus(random);
    TestOcaTaskID(random);
    TestOcaTaskState(random);
    TestOcaTaskStatus(random);
    TestOcaLibVolIdentifier(random);
    TestOcaDB(random);
    TestOcaDBFS(random);
    TestOcaPortMode(random);
    TestOcaPortID(random);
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
    TestOcaGrouperGroup(random);
    TestOcaGrouperCitizen(random);
    TestOcaGrouperEnrollment(random);
    TestOcaGrouperMode(random);
    TestOcaObserverState(random);
    TestOcaRelationalOperator(random);
    TestOcaPowerSupplyType(random);
    TestOcaPowerSupplyLocation(random);
    TestOcaPowerSupplyState(random);
    TestOcaRamperCommand(random);
    TestOcaRamperState(random);
    TestOcaTaskGroupID(random);
    TestOcaTimeMode(random);
    TestOcaPTPSeconds(random);
    TestOcaTimePTP(random);
    TestOcaTask(random);
    TestOcaTaskCommand(random);
    TestOcaTaskManagerState(random);
    TestOcaRamperInterpolationLaw(random);
    TestOcaLibVolStandardTypeID(random);
    TestOcaLibVolType(random);
    TestOcaLibraryIdentifier(random);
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
    TestOcaTimeSourceSyncStatus(random);
    TestOcaTimeInterval(random);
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
    TestOcaNetworkStatus(random);
    TestOcaStreamConnectorStatus(random);
    TestOcaNetworkSignalChannelStatus(random);
    TestOcaNetworkMediaSourceOrSink(random);
    TestOcaTimeNTP(random);
    TestOcaTimeOfDay(random);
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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.Byte>(11, OCP1.EncodedLengthUInt8)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.Byte>(11, OCP1.EncodeUInt8)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.Byte>(11, OCP1.EncodeUInt8)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaBaseDataType>(11, EncodersOcaBaseDataType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaBaseDataType>(11, EncodersOcaBaseDataType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaBaseDataType>(11, EncodersOcaBaseDataType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaBaseDataType>(11, EncodersOcaBaseDataType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.Boolean>(11, OCP1.EncodedLengthBoolean)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.Boolean>(11, OCP1.EncodeBoolean)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.Boolean>(11, OCP1.EncodeBoolean)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.SByte>(11, OCP1.EncodedLengthInt8)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.SByte>(11, OCP1.EncodeInt8)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.SByte>(11, OCP1.EncodeInt8)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.Int16>(11, OCP1.EncodedLengthInt16)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.Int16>(11, OCP1.EncodeInt16)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.Int16>(11, OCP1.EncodeInt16)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.Int32>(11, OCP1.EncodedLengthInt32)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.Int32>(11, OCP1.EncodeInt32)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.Int32>(11, OCP1.EncodeInt32)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.Int64>(11, OCP1.EncodedLengthInt64)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.Int64>(11, OCP1.EncodeInt64)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.Int64>(11, OCP1.EncodeInt64)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.UInt16>(11, OCP1.EncodedLengthUInt16)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.UInt16>(11, OCP1.EncodeUInt16)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.UInt16>(11, OCP1.EncodeUInt16)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.UInt32>(11, OCP1.EncodedLengthUInt32)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.UInt32>(11, OCP1.EncodeUInt32)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.UInt32>(11, OCP1.EncodeUInt32)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.UInt64>(11, OCP1.EncodedLengthUInt64)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.UInt64>(11, OCP1.EncodeUInt64)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.UInt64>(11, OCP1.EncodeUInt64)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.Single>(11, OCP1.EncodedLengthSingle)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.Single>(11, OCP1.EncodeSingle)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.Single>(11, OCP1.EncodeSingle)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.Double>(11, OCP1.EncodedLengthDouble)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.Double>(11, OCP1.EncodeDouble)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.Double>(11, OCP1.EncodeDouble)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<System.String>(11, OCP1.EncodedLengthString)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<System.String>(11, OCP1.EncodeString)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<System.String>(11, OCP1.EncodeString)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<BitArray>(11, OCP1.EncodedLengthBitstring)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<BitArray>(11, OCP1.EncodeBitstring)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<BitArray>(11, OCP1.EncodeBitstring)(nbuffer, 0, val_decoded);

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
  public static void TestOcaClassAuthorityID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaClassAuthorityID[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaClassAuthorityID>(11, TestHelpers.RandomOcaClassAuthorityID)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaClassAuthorityID>(11, OcaClassAuthorityID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaClassAuthorityID>(11, OcaClassAuthorityID.OCP1Encoder)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaClassAuthorityID>(11, OcaClassAuthorityID.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaClassAuthorityID>(11, OcaClassAuthorityID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaComponent>(11, EncodersOcaComponent.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaComponent>(11, EncodersOcaComponent.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaComponent>(11, EncodersOcaComponent.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaComponent>(11, EncodersOcaComponent.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaVersion>(11, OcaVersion.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaVersion>(11, OcaVersion.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaVersion>(11, OcaVersion.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaClassIdentification>(11, OcaClassIdentification.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaClassIdentification>(11, OcaClassIdentification.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaClassIdentification>(11, OcaClassIdentification.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaOPath>(11, OcaOPath.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaOPath>(11, OcaOPath.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaOPath>(11, OcaOPath.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaObjectIdentification>(11, OcaObjectIdentification.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaObjectIdentification>(11, OcaObjectIdentification.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaObjectIdentification>(11, OcaObjectIdentification.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMethodID>(11, OcaMethodID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMethodID>(11, OcaMethodID.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMethodID>(11, OcaMethodID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPropertyID>(11, OcaPropertyID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPropertyID>(11, OcaPropertyID.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaPropertyID>(11, OcaPropertyID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaEventID>(11, OcaEventID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaEventID>(11, OcaEventID.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaEventID>(11, OcaEventID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPropertyDescriptor>(11, OcaPropertyDescriptor.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPropertyDescriptor>(11, OcaPropertyDescriptor.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaPropertyDescriptor>(11, OcaPropertyDescriptor.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaProperty>(11, OcaProperty.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaProperty>(11, OcaProperty.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaProperty>(11, OcaProperty.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaStatus>(11, EncodersOcaStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaStatus>(11, EncodersOcaStatus.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaStatus>(11, EncodersOcaStatus.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaStatus>(11, EncodersOcaStatus.OCP1Encode)(nbuffer, 0, val_decoded);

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
  public static void TestOcaGlobalTypeIdentifier(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaGlobalTypeIdentifier[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaGlobalTypeIdentifier>(11, TestHelpers.RandomOcaGlobalTypeIdentifier)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaGlobalTypeIdentifier>(11, OcaGlobalTypeIdentifier.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaGlobalTypeIdentifier>(11, OcaGlobalTypeIdentifier.OCP1Encoder)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaGlobalTypeIdentifier>(11, OcaGlobalTypeIdentifier.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaGlobalTypeIdentifier>(11, OcaGlobalTypeIdentifier.OCP1Encoder)(nbuffer, 0, val_decoded);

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
  public static void TestOcaParameterMask(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaBitSet16 val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomBitSet16<OcaBitSet16>(random);
      len = OCP1.EncodedLengthBitSet16<OcaBitSet16>(val);
      buffer = new byte[len];
      end = OCP1.EncodeBitSet16<OcaBitSet16>(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecodeBitSet16<OcaBitSet16>(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeBitSet16<OcaBitSet16>(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaStringComparisonType>(11, EncodersOcaStringComparisonType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaStringComparisonType>(11, EncodersOcaStringComparisonType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaStringComparisonType>(11, EncodersOcaStringComparisonType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaStringComparisonType>(11, EncodersOcaStringComparisonType.OCP1Encode)(nbuffer, 0, val_decoded);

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
  public static void TestOcaPositionDescriptorFieldFlags(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaBitSet16 val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomBitSet16<OcaBitSet16>(random);
      len = OCP1.EncodedLengthBitSet16<OcaBitSet16>(val);
      buffer = new byte[len];
      end = OCP1.EncodeBitSet16<OcaBitSet16>(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecodeBitSet16<OcaBitSet16>(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.EncodeBitSet16<OcaBitSet16>(nbuffer, 0, val_decoded);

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
  public static void TestOcaPositionCoordinateSystem(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPositionCoordinateSystem[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaPositionCoordinateSystem>(11, TestHelpers.RandomOcaPositionCoordinateSystem)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPositionCoordinateSystem>(11, EncodersOcaPositionCoordinateSystem.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPositionCoordinateSystem>(11, EncodersOcaPositionCoordinateSystem.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPositionCoordinateSystem>(11, EncodersOcaPositionCoordinateSystem.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPositionCoordinateSystem>(11, EncodersOcaPositionCoordinateSystem.OCP1Encode)(nbuffer, 0, val_decoded);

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
  public static void TestOcaPositionDescriptor(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPositionDescriptor[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaPositionDescriptor>(11, TestHelpers.RandomOcaPositionDescriptor)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPositionDescriptor>(11, OcaPositionDescriptor.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPositionDescriptor>(11, OcaPositionDescriptor.OCP1Encoder)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPositionDescriptor>(11, OcaPositionDescriptor.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPositionDescriptor>(11, OcaPositionDescriptor.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaManagerDescriptor>(11, OcaManagerDescriptor.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaManagerDescriptor>(11, OcaManagerDescriptor.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaManagerDescriptor>(11, OcaManagerDescriptor.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaModelGUID>(11, OcaModelGUID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaModelGUID>(11, OcaModelGUID.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaModelGUID>(11, OcaModelGUID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaModelDescription>(11, OcaModelDescription.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaModelDescription>(11, OcaModelDescription.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaModelDescription>(11, OcaModelDescription.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaResetCause>(11, EncodersOcaResetCause.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaResetCause>(11, EncodersOcaResetCause.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaResetCause>(11, EncodersOcaResetCause.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaResetCause>(11, EncodersOcaResetCause.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPowerState>(11, EncodersOcaPowerState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPowerState>(11, EncodersOcaPowerState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPowerState>(11, EncodersOcaPowerState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPowerState>(11, EncodersOcaPowerState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaEvent>(11, OcaEvent.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaEvent>(11, OcaEvent.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaEvent>(11, OcaEvent.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMethod>(11, OcaMethod.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMethod>(11, OcaMethod.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMethod>(11, OcaMethod.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPropertyChangeType>(11, EncodersOcaPropertyChangeType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPropertyChangeType>(11, EncodersOcaPropertyChangeType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPropertyChangeType>(11, EncodersOcaPropertyChangeType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPropertyChangeType>(11, EncodersOcaPropertyChangeType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaConnectorState>(11, EncodersOcaMediaConnectorState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnectorState>(11, EncodersOcaMediaConnectorState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaMediaConnectorState>(11, EncodersOcaMediaConnectorState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnectorState>(11, EncodersOcaMediaConnectorState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaConnectorStatus>(11, OcaMediaConnectorStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnectorStatus>(11, OcaMediaConnectorStatus.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnectorStatus>(11, OcaMediaConnectorStatus.OCP1Encoder)(nbuffer, 0, val_decoded);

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
  public static void TestOcaTaskID(Random random) {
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
  public static void TestOcaTaskState(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTaskState[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaTaskState>(11, TestHelpers.RandomOcaTaskState)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTaskState>(11, EncodersOcaTaskState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTaskState>(11, EncodersOcaTaskState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTaskState>(11, EncodersOcaTaskState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTaskState>(11, EncodersOcaTaskState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTaskStatus>(11, OcaTaskStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTaskStatus>(11, OcaTaskStatus.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaTaskStatus>(11, OcaTaskStatus.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibVolIdentifier>(11, OcaLibVolIdentifier.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolIdentifier>(11, OcaLibVolIdentifier.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolIdentifier>(11, OcaLibVolIdentifier.OCP1Encoder)(nbuffer, 0, val_decoded);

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
  public static void TestOcaPortMode(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaPortMode[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaPortMode>(11, TestHelpers.RandomOcaPortMode)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPortMode>(11, EncodersOcaPortMode.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPortMode>(11, EncodersOcaPortMode.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPortMode>(11, EncodersOcaPortMode.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPortMode>(11, EncodersOcaPortMode.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPortID>(11, OcaPortID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPortID>(11, OcaPortID.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaPortID>(11, OcaPortID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaStreamCastMode>(11, EncodersOcaMediaStreamCastMode.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaStreamCastMode>(11, EncodersOcaMediaStreamCastMode.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaMediaStreamCastMode>(11, EncodersOcaMediaStreamCastMode.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaStreamCastMode>(11, EncodersOcaMediaStreamCastMode.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaConnection>(11, OcaMediaConnection.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnection>(11, OcaMediaConnection.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnection>(11, OcaMediaConnection.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaCoding>(11, OcaMediaCoding.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaCoding>(11, OcaMediaCoding.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaCoding>(11, OcaMediaCoding.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaSourceConnector>(11, OcaMediaSourceConnector.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaSourceConnector>(11, OcaMediaSourceConnector.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaSourceConnector>(11, OcaMediaSourceConnector.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaSinkConnector>(11, OcaMediaSinkConnector.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaSinkConnector>(11, OcaMediaSinkConnector.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaSinkConnector>(11, OcaMediaSinkConnector.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaGrouperStatusChangeType>(11, EncodersOcaGrouperStatusChangeType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperStatusChangeType>(11, EncodersOcaGrouperStatusChangeType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaGrouperStatusChangeType>(11, EncodersOcaGrouperStatusChangeType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperStatusChangeType>(11, EncodersOcaGrouperStatusChangeType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNotificationDeliveryMode>(11, EncodersOcaNotificationDeliveryMode.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNotificationDeliveryMode>(11, EncodersOcaNotificationDeliveryMode.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaNotificationDeliveryMode>(11, EncodersOcaNotificationDeliveryMode.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaNotificationDeliveryMode>(11, EncodersOcaNotificationDeliveryMode.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaSubscriptionManagerState>(11, EncodersOcaSubscriptionManagerState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaSubscriptionManagerState>(11, EncodersOcaSubscriptionManagerState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaSubscriptionManagerState>(11, EncodersOcaSubscriptionManagerState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaSubscriptionManagerState>(11, EncodersOcaSubscriptionManagerState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaDBr>(11, OcaDBr.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaDBr>(11, OcaDBr.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaDBr>(11, OcaDBr.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaImpedance>(11, OcaImpedance.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaImpedance>(11, OcaImpedance.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaImpedance>(11, OcaImpedance.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMuteState>(11, EncodersOcaMuteState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMuteState>(11, EncodersOcaMuteState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaMuteState>(11, EncodersOcaMuteState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaMuteState>(11, EncodersOcaMuteState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPolarityState>(11, EncodersOcaPolarityState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPolarityState>(11, EncodersOcaPolarityState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPolarityState>(11, EncodersOcaPolarityState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPolarityState>(11, EncodersOcaPolarityState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaDelayUnit>(11, EncodersOcaDelayUnit.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaDelayUnit>(11, EncodersOcaDelayUnit.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaDelayUnit>(11, EncodersOcaDelayUnit.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaDelayUnit>(11, EncodersOcaDelayUnit.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaDelayValue>(11, OcaDelayValue.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaDelayValue>(11, OcaDelayValue.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaDelayValue>(11, OcaDelayValue.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthMap<System.Single, System.Single>(OCP1.EncodedLengthSingle, OCP1.EncodedLengthSingle)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderMap<System.Single, System.Single>(OCP1.EncodeSingle, OCP1.EncodeSingle)(buffer, 0, val);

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
        end = OCP1.MakeEncoderMap<System.Single, System.Single>(OCP1.EncodeSingle, OCP1.EncodeSingle)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTransferFunction>(11, OcaTransferFunction.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTransferFunction>(11, OcaTransferFunction.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaTransferFunction>(11, OcaTransferFunction.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaClassicalFilterShape>(11, EncodersOcaClassicalFilterShape.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaClassicalFilterShape>(11, EncodersOcaClassicalFilterShape.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaClassicalFilterShape>(11, EncodersOcaClassicalFilterShape.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaClassicalFilterShape>(11, EncodersOcaClassicalFilterShape.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaFilterPassband>(11, EncodersOcaFilterPassband.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaFilterPassband>(11, EncodersOcaFilterPassband.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaFilterPassband>(11, EncodersOcaFilterPassband.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaFilterPassband>(11, EncodersOcaFilterPassband.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaParametricEQShape>(11, EncodersOcaParametricEQShape.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaParametricEQShape>(11, EncodersOcaParametricEQShape.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaParametricEQShape>(11, EncodersOcaParametricEQShape.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaParametricEQShape>(11, EncodersOcaParametricEQShape.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaDynamicsFunction>(11, EncodersOcaDynamicsFunction.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaDynamicsFunction>(11, EncodersOcaDynamicsFunction.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaDynamicsFunction>(11, EncodersOcaDynamicsFunction.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaDynamicsFunction>(11, EncodersOcaDynamicsFunction.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPilotToneDetectorSpec>(11, OcaPilotToneDetectorSpec.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPilotToneDetectorSpec>(11, OcaPilotToneDetectorSpec.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaPilotToneDetectorSpec>(11, OcaPilotToneDetectorSpec.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaWaveformType>(11, EncodersOcaWaveformType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaWaveformType>(11, EncodersOcaWaveformType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaWaveformType>(11, EncodersOcaWaveformType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaWaveformType>(11, EncodersOcaWaveformType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaSweepType>(11, EncodersOcaSweepType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaSweepType>(11, EncodersOcaSweepType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaSweepType>(11, EncodersOcaSweepType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaSweepType>(11, EncodersOcaSweepType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaUnitOfMeasure>(11, EncodersOcaUnitOfMeasure.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaUnitOfMeasure>(11, EncodersOcaUnitOfMeasure.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaUnitOfMeasure>(11, EncodersOcaUnitOfMeasure.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaUnitOfMeasure>(11, EncodersOcaUnitOfMeasure.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPresentationUnit>(11, EncodersOcaPresentationUnit.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPresentationUnit>(11, EncodersOcaPresentationUnit.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPresentationUnit>(11, EncodersOcaPresentationUnit.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPresentationUnit>(11, EncodersOcaPresentationUnit.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLevelDetectionLaw>(11, EncodersOcaLevelDetectionLaw.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLevelDetectionLaw>(11, EncodersOcaLevelDetectionLaw.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaLevelDetectionLaw>(11, EncodersOcaLevelDetectionLaw.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaLevelDetectionLaw>(11, EncodersOcaLevelDetectionLaw.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaSensorReadingState>(11, EncodersOcaSensorReadingState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaSensorReadingState>(11, EncodersOcaSensorReadingState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaSensorReadingState>(11, EncodersOcaSensorReadingState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaSensorReadingState>(11, EncodersOcaSensorReadingState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLevelMeterLaw>(11, EncodersOcaLevelMeterLaw.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLevelMeterLaw>(11, EncodersOcaLevelMeterLaw.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaLevelMeterLaw>(11, EncodersOcaLevelMeterLaw.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaLevelMeterLaw>(11, EncodersOcaLevelMeterLaw.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaBlockMember>(11, OcaBlockMember.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaBlockMember>(11, OcaBlockMember.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaBlockMember>(11, OcaBlockMember.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPort>(11, OcaPort.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPort>(11, OcaPort.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaPort>(11, OcaPort.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaSignalPath>(11, OcaSignalPath.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaSignalPath>(11, OcaSignalPath.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaSignalPath>(11, OcaSignalPath.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaProtoObjectIdentification>(11, OcaProtoObjectIdentification.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaProtoObjectIdentification>(11, OcaProtoObjectIdentification.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaProtoObjectIdentification>(11, OcaProtoObjectIdentification.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaProtoPortID>(11, OcaProtoPortID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaProtoPortID>(11, OcaProtoPortID.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaProtoPortID>(11, OcaProtoPortID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaProtoPort>(11, OcaProtoPort.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaProtoPort>(11, OcaProtoPort.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaProtoPort>(11, OcaProtoPort.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaProtoSignalPath>(11, OcaProtoSignalPath.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaProtoSignalPath>(11, OcaProtoSignalPath.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaProtoSignalPath>(11, OcaProtoSignalPath.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaObjectSearchResult>(11, OcaObjectSearchResult.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaObjectSearchResult>(11, OcaObjectSearchResult.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaObjectSearchResult>(11, OcaObjectSearchResult.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaGrouperGroup>(11, OcaGrouperGroup.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperGroup>(11, OcaGrouperGroup.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperGroup>(11, OcaGrouperGroup.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaGrouperCitizen>(11, OcaGrouperCitizen.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperCitizen>(11, OcaGrouperCitizen.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperCitizen>(11, OcaGrouperCitizen.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaGrouperEnrollment>(11, OcaGrouperEnrollment.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperEnrollment>(11, OcaGrouperEnrollment.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperEnrollment>(11, OcaGrouperEnrollment.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaGrouperMode>(11, EncodersOcaGrouperMode.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperMode>(11, EncodersOcaGrouperMode.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaGrouperMode>(11, EncodersOcaGrouperMode.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaGrouperMode>(11, EncodersOcaGrouperMode.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaObserverState>(11, EncodersOcaObserverState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaObserverState>(11, EncodersOcaObserverState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaObserverState>(11, EncodersOcaObserverState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaObserverState>(11, EncodersOcaObserverState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaRelationalOperator>(11, EncodersOcaRelationalOperator.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaRelationalOperator>(11, EncodersOcaRelationalOperator.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaRelationalOperator>(11, EncodersOcaRelationalOperator.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaRelationalOperator>(11, EncodersOcaRelationalOperator.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPowerSupplyType>(11, EncodersOcaPowerSupplyType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPowerSupplyType>(11, EncodersOcaPowerSupplyType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPowerSupplyType>(11, EncodersOcaPowerSupplyType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPowerSupplyType>(11, EncodersOcaPowerSupplyType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPowerSupplyLocation>(11, EncodersOcaPowerSupplyLocation.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPowerSupplyLocation>(11, EncodersOcaPowerSupplyLocation.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPowerSupplyLocation>(11, EncodersOcaPowerSupplyLocation.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPowerSupplyLocation>(11, EncodersOcaPowerSupplyLocation.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaPowerSupplyState>(11, EncodersOcaPowerSupplyState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaPowerSupplyState>(11, EncodersOcaPowerSupplyState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaPowerSupplyState>(11, EncodersOcaPowerSupplyState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaPowerSupplyState>(11, EncodersOcaPowerSupplyState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaRamperCommand>(11, EncodersOcaRamperCommand.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaRamperCommand>(11, EncodersOcaRamperCommand.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaRamperCommand>(11, EncodersOcaRamperCommand.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaRamperCommand>(11, EncodersOcaRamperCommand.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaRamperState>(11, EncodersOcaRamperState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaRamperState>(11, EncodersOcaRamperState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaRamperState>(11, EncodersOcaRamperState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaRamperState>(11, EncodersOcaRamperState.OCP1Encode)(nbuffer, 0, val_decoded);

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
  public static void TestOcaTimeMode(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimeMode[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaTimeMode>(11, TestHelpers.RandomOcaTimeMode)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTimeMode>(11, EncodersOcaTimeMode.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTimeMode>(11, EncodersOcaTimeMode.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTimeMode>(11, EncodersOcaTimeMode.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTimeMode>(11, EncodersOcaTimeMode.OCP1Encode)(nbuffer, 0, val_decoded);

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
  public static void TestOcaPTPSeconds(Random random) {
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
  public static void TestOcaTimePTP(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTimePTP[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaTimePTP>(11, TestHelpers.RandomOcaTimePTP)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTimePTP>(11, OcaTimePTP.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTimePTP>(11, OcaTimePTP.OCP1Encoder)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTimePTP>(11, OcaTimePTP.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTimePTP>(11, OcaTimePTP.OCP1Encoder)(nbuffer, 0, val_decoded);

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
  public static void TestOcaTask(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaTask[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaTask>(11, TestHelpers.RandomOcaTask)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTask>(11, OcaTask.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTask>(11, OcaTask.OCP1Encoder)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTask>(11, OcaTask.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTask>(11, OcaTask.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTaskCommand>(11, EncodersOcaTaskCommand.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTaskCommand>(11, EncodersOcaTaskCommand.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTaskCommand>(11, EncodersOcaTaskCommand.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTaskCommand>(11, EncodersOcaTaskCommand.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTaskManagerState>(11, EncodersOcaTaskManagerState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTaskManagerState>(11, EncodersOcaTaskManagerState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTaskManagerState>(11, EncodersOcaTaskManagerState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTaskManagerState>(11, EncodersOcaTaskManagerState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaRamperInterpolationLaw>(11, EncodersOcaRamperInterpolationLaw.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaRamperInterpolationLaw>(11, EncodersOcaRamperInterpolationLaw.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaRamperInterpolationLaw>(11, EncodersOcaRamperInterpolationLaw.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaRamperInterpolationLaw>(11, EncodersOcaRamperInterpolationLaw.OCP1Encode)(nbuffer, 0, val_decoded);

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
  public static void TestOcaLibVolStandardTypeID(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibVolStandardTypeID[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaLibVolStandardTypeID>(11, TestHelpers.RandomOcaLibVolStandardTypeID)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibVolStandardTypeID>(11, EncodersOcaLibVolStandardTypeID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolStandardTypeID>(11, EncodersOcaLibVolStandardTypeID.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaLibVolStandardTypeID>(11, EncodersOcaLibVolStandardTypeID.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolStandardTypeID>(11, EncodersOcaLibVolStandardTypeID.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibVolType>(11, OcaLibVolType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolType>(11, OcaLibVolType.OCP1Encoder)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaLibVolType>(11, OcaLibVolType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolType>(11, OcaLibVolType.OCP1Encoder)(nbuffer, 0, val_decoded);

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
  public static void TestOcaLibraryIdentifier(Random random) {
    {
    }
    {
      bool _ok = true;
      OcaLibraryIdentifier[] val_decoded, val;
      uint len, end;
      byte[] buffer;

      val = TestHelpers.RandomArrayFixedLen<OcaLibraryIdentifier>(11, TestHelpers.RandomOcaLibraryIdentifier)(random);
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibraryIdentifier>(11, OcaLibraryIdentifier.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibraryIdentifier>(11, OcaLibraryIdentifier.OCP1Encoder)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaLibraryIdentifier>(11, OcaLibraryIdentifier.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibraryIdentifier>(11, OcaLibraryIdentifier.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibAccess>(11, EncodersOcaLibAccess.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibAccess>(11, EncodersOcaLibAccess.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaLibAccess>(11, EncodersOcaLibAccess.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibAccess>(11, EncodersOcaLibAccess.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibVolMetadata>(11, OcaLibVolMetadata.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolMetadata>(11, OcaLibVolMetadata.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolMetadata>(11, OcaLibVolMetadata.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibVol>(11, OcaLibVol.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibVol>(11, OcaLibVol.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibVol>(11, OcaLibVol.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibVolData_ParamSet>(11, OcaLibVolData_ParamSet.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolData_ParamSet>(11, OcaLibVolData_ParamSet.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibVolData_ParamSet>(11, OcaLibVolData_ParamSet.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaLibParamSetAssignment>(11, OcaLibParamSetAssignment.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaLibParamSetAssignment>(11, OcaLibParamSetAssignment.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaLibParamSetAssignment>(11, OcaLibParamSetAssignment.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkLinkType>(11, EncodersOcaNetworkLinkType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkLinkType>(11, EncodersOcaNetworkLinkType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaNetworkLinkType>(11, EncodersOcaNetworkLinkType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkLinkType>(11, EncodersOcaNetworkLinkType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, OcaNetworkSystemInterfaceDescriptor.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, OcaNetworkSystemInterfaceDescriptor.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkSystemInterfaceDescriptor>(11, OcaNetworkSystemInterfaceDescriptor.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaApplicationNetworkState>(11, EncodersOcaApplicationNetworkState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaApplicationNetworkState>(11, EncodersOcaApplicationNetworkState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaApplicationNetworkState>(11, EncodersOcaApplicationNetworkState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaApplicationNetworkState>(11, EncodersOcaApplicationNetworkState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaApplicationNetworkCommand>(11, EncodersOcaApplicationNetworkCommand.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaApplicationNetworkCommand>(11, EncodersOcaApplicationNetworkCommand.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaApplicationNetworkCommand>(11, EncodersOcaApplicationNetworkCommand.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaApplicationNetworkCommand>(11, EncodersOcaApplicationNetworkCommand.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkMediaProtocol>(11, EncodersOcaNetworkMediaProtocol.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkMediaProtocol>(11, EncodersOcaNetworkMediaProtocol.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaNetworkMediaProtocol>(11, EncodersOcaNetworkMediaProtocol.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkMediaProtocol>(11, EncodersOcaNetworkMediaProtocol.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkControlProtocol>(11, EncodersOcaNetworkControlProtocol.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkControlProtocol>(11, EncodersOcaNetworkControlProtocol.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaNetworkControlProtocol>(11, EncodersOcaNetworkControlProtocol.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkControlProtocol>(11, EncodersOcaNetworkControlProtocol.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaConnectorCommand>(11, EncodersOcaMediaConnectorCommand.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnectorCommand>(11, EncodersOcaMediaConnectorCommand.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaMediaConnectorCommand>(11, EncodersOcaMediaConnectorCommand.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaConnectorCommand>(11, EncodersOcaMediaConnectorCommand.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaClockAvailability>(11, EncodersOcaMediaClockAvailability.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockAvailability>(11, EncodersOcaMediaClockAvailability.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaMediaClockAvailability>(11, EncodersOcaMediaClockAvailability.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockAvailability>(11, EncodersOcaMediaClockAvailability.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaClockRate>(11, OcaMediaClockRate.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockRate>(11, OcaMediaClockRate.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockRate>(11, OcaMediaClockRate.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTimeReferenceType>(11, EncodersOcaTimeReferenceType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTimeReferenceType>(11, EncodersOcaTimeReferenceType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTimeReferenceType>(11, EncodersOcaTimeReferenceType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTimeReferenceType>(11, EncodersOcaTimeReferenceType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTimeProtocol>(11, EncodersOcaTimeProtocol.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTimeProtocol>(11, EncodersOcaTimeProtocol.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTimeProtocol>(11, EncodersOcaTimeProtocol.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTimeProtocol>(11, EncodersOcaTimeProtocol.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTimeSourceAvailability>(11, EncodersOcaTimeSourceAvailability.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTimeSourceAvailability>(11, EncodersOcaTimeSourceAvailability.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTimeSourceAvailability>(11, EncodersOcaTimeSourceAvailability.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTimeSourceAvailability>(11, EncodersOcaTimeSourceAvailability.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaTimeSourceSyncStatus>(11, EncodersOcaTimeSourceSyncStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaTimeSourceSyncStatus>(11, EncodersOcaTimeSourceSyncStatus.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaTimeSourceSyncStatus>(11, EncodersOcaTimeSourceSyncStatus.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaTimeSourceSyncStatus>(11, EncodersOcaTimeSourceSyncStatus.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkSystemInterfaceID>(11, OcaNetworkSystemInterfaceID.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkSystemInterfaceID>(11, OcaNetworkSystemInterfaceID.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkSystemInterfaceID>(11, OcaNetworkSystemInterfaceID.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkStatistics>(11, OcaNetworkStatistics.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkStatistics>(11, OcaNetworkStatistics.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkStatistics>(11, OcaNetworkStatistics.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaStreamConnectorIdentification>(11, OcaStreamConnectorIdentification.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaStreamConnectorIdentification>(11, OcaStreamConnectorIdentification.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaStreamConnectorIdentification>(11, OcaStreamConnectorIdentification.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaStreamType>(11, EncodersOcaStreamType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaStreamType>(11, EncodersOcaStreamType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaStreamType>(11, EncodersOcaStreamType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaStreamType>(11, EncodersOcaStreamType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaStreamStatus>(11, EncodersOcaStreamStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaStreamStatus>(11, EncodersOcaStreamStatus.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaStreamStatus>(11, EncodersOcaStreamStatus.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaStreamStatus>(11, EncodersOcaStreamStatus.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaStream>(11, OcaStream.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaStream>(11, OcaStream.OCP1Encoder)(buffer, 0, val);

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
        end = OCP1.MakeEncoderArrayFixedLen<OcaStream>(11, OcaStream.OCP1Encoder)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaClockLockState>(11, EncodersOcaMediaClockLockState.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockLockState>(11, EncodersOcaMediaClockLockState.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaMediaClockLockState>(11, EncodersOcaMediaClockLockState.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockLockState>(11, EncodersOcaMediaClockLockState.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaMediaClockType>(11, EncodersOcaMediaClockType.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockType>(11, EncodersOcaMediaClockType.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaMediaClockType>(11, EncodersOcaMediaClockType.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaMediaClockType>(11, EncodersOcaMediaClockType.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkStatus>(11, EncodersOcaNetworkStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkStatus>(11, EncodersOcaNetworkStatus.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaNetworkStatus>(11, EncodersOcaNetworkStatus.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkStatus>(11, EncodersOcaNetworkStatus.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaStreamConnectorStatus>(11, EncodersOcaStreamConnectorStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaStreamConnectorStatus>(11, EncodersOcaStreamConnectorStatus.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaStreamConnectorStatus>(11, EncodersOcaStreamConnectorStatus.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaStreamConnectorStatus>(11, EncodersOcaStreamConnectorStatus.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkSignalChannelStatus>(11, EncodersOcaNetworkSignalChannelStatus.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkSignalChannelStatus>(11, EncodersOcaNetworkSignalChannelStatus.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaNetworkSignalChannelStatus>(11, EncodersOcaNetworkSignalChannelStatus.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkSignalChannelStatus>(11, EncodersOcaNetworkSignalChannelStatus.OCP1Encode)(nbuffer, 0, val_decoded);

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
      len = OCP1.MakeEncodedLengthArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, EncodersOcaNetworkMediaSourceOrSink.OCP1EncodedLength)(val);
      buffer = new byte[len];
      end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, EncodersOcaNetworkMediaSourceOrSink.OCP1Encode)(buffer, 0, val);

      if (end != len) {
        Console.WriteLine("Encoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      end = OCP1.DecoderArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, EncodersOcaNetworkMediaSourceOrSink.OCP1Decode)(buffer, 0, out val_decoded);

      if (end != len) {
        Console.WriteLine("Decoder returned wrong position. {0} vs. {1}", end, len);
        _ok = false;
      }

      if (val != val_decoded && val.Equals(val_decoded)) {
        byte[] nbuffer = new byte[len];
        end = OCP1.MakeEncoderArrayFixedLen<OcaNetworkMediaSourceOrSink>(11, EncodersOcaNetworkMediaSourceOrSink.OCP1Encode)(nbuffer, 0, val_decoded);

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
  public static void TestOcaTimeNTP(Random random) {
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
}