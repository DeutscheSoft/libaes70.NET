using System;
using System.Threading.Tasks;
using System.Net.Sockets;

namespace DeusO.AES70 {

  public class ProtocolError : Exception {
    public ProtocolError() : this("ProtocolError") {
    }

    public ProtocolError(string message) : base(message) {
    }
  }

  public class CommandError : Exception {
    public readonly OcaStatus Status;

    public CommandError(OcaStatus status) : base(status.ToString()) {
      this.Status = status;
    }
  }

  public struct Parameters : OCP1.IDataType {
    public byte count;
    public byte[] data;

    public Parameters(byte count, byte[] data) {
      this.count = count;
      this.data = data;
    }

    public uint OCP1EncodedLength() {
      uint ret = 1;
      if (data != null) ret += (uint)data.Length;
      return ret;
    }


    public uint OCP1Encode(byte[] buffer, uint pos) {
      buffer[pos++] = count;

      if (data != null) {
        Buffer.BlockCopy(data, 0, buffer, (int)pos, (int)data.Length);
        pos += (uint)data.Length;
      }

      return pos;
    }

    /// size is the length of data.
    public static uint OCP1Decode(byte[] buffer, uint pos, uint size,
                                  out Parameters v)
    {
      byte count;
      byte[] data;
      count = buffer[pos++];

      if (size > 0) {
        if (count == 0) {
          throw new ProtocolError("Garbage data at the end of parameters.");
        }
        data = new byte[size];
        Buffer.BlockCopy(buffer, (int)pos, data, 0, (int)size);
        v = new Parameters(count, data);
        pos += size;
      } else {
        if (count > 0) {
          throw new ProtocolError("Non-zero number of parameters but no data left.");
        }
        v = new Parameters();
      }

      return pos;
    }
  }

  public static class PDU {
    public const byte CMD = 0;
    public const byte CMD_RRQ = 1;
    public const byte NTF = 2;
    public const byte RSP = 3;
    public const byte KEEPALIVE = 4;
  }

  public interface PDUType {
    byte GetPDUType(); 
    uint OCP1EncodedLength();
    uint OCP1Encode(byte[] buffer, uint pos);
  }

  public abstract class CommandBase {
    /// The command handle.
    public uint handle;

    /// The target object number.
    public uint target;

    /// The method to call.
    public OcaMethodID method;

    /// Encoded parameter data.
    public Parameters parameters;
    
    public CommandBase(uint handle, uint target,
                       OcaMethodID method, Parameters parameters) 
    {
      this.handle = handle;
      this.target = target;
      this.method = method;
      this.parameters = parameters;
    }

    public uint OCP1EncodedLength() {
      uint ret = 0;
      ret += 4; // size header
      ret += 4; // handle
      ret += 4; // target
      ret += method.OCP1EncodedLength();
      ret += parameters.OCP1EncodedLength();
      return ret;   
    }

    public uint OCP1Encode(byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, OCP1EncodedLength());
      pos = OCP1.EncodeUInt32(buffer, pos, handle);
      pos = OCP1.EncodeUInt32(buffer, pos, target);
      pos = method.OCP1Encode(buffer, pos);
      pos = parameters.OCP1Encode(buffer, pos);
      return pos;
    }
  }

  public class Command : CommandBase, PDUType {
    public Command(uint handle, uint target, OcaMethodID method,
                   Parameters parameters)
      : base(handle, target, method, parameters) { }

    public byte GetPDUType() {
      return PDU.CMD;
    }

    public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                  out Command v) {
      uint size;
      uint handle;
      uint target;
      OcaMethodID method;
      Parameters parameters;

      const uint MIN_SIZE = 4 + 4 + 4 + 4 + 1;

      pos = OCP1.DecodeUInt32(buffer, pos, out size);
      if (size < MIN_SIZE) {
        throw new ProtocolError("Command too small.");
      }
      if (pos + size - 4 > end) {
        throw new ProtocolError("Command larger than message.");
      }
      size -= MIN_SIZE;
      pos = OCP1.DecodeUInt32(buffer, pos, out handle);
      pos = OCP1.DecodeUInt32(buffer, pos, out target);
      pos = OcaMethodID.OCP1Decode(buffer, pos, out method);
      pos = Parameters.OCP1Decode(buffer, pos, size, out parameters);
      v = new Command(handle, target, method, parameters);
      return pos;
    }
  }

  public class CommandRrq : CommandBase, PDUType {
    public CommandRrq(uint handle, uint target, OcaMethodID method,
                   Parameters parameters)
      : base(handle, target, method, parameters) { }

    public byte GetPDUType() {
      return PDU.CMD_RRQ;
    }

    public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                           out CommandRrq v) {
      uint size;
      uint handle;
      uint target;
      OcaMethodID method;
      Parameters parameters;

      const uint MIN_SIZE = 4 + 4 + 4 + 4 + 1;

      pos = OCP1.DecodeUInt32(buffer, pos, out size);
      if (size < MIN_SIZE) {
        throw new ProtocolError("CommandRrq too small.");
      }
      if (pos + size - 4 > end) {
        throw new ProtocolError("CommandRrq larger than message.");
      }
      size -= MIN_SIZE;
      pos = OCP1.DecodeUInt32(buffer, pos, out handle);
      pos = OCP1.DecodeUInt32(buffer, pos, out target);
      pos = OcaMethodID.OCP1Decode(buffer, pos, out method);
      pos = Parameters.OCP1Decode(buffer, pos, size, out parameters);
      v = new CommandRrq(handle, target, method, parameters);
      return pos;
    }
  }

  public class Notification : PDUType {
    /// Notification handle.
    public ulong handle;

    /// Event identification.
    public OcaEvent Event;

    /// Event context. Usually null.
    public System.Byte[] context;

    /// Event parameters.
    public Parameters parameters; 

    public uint GetTarget() {
      return (uint)handle;
    }

    public OcaMethodID GetMethod() {
      /* FIXME: make this work */
      return new OcaMethodID(0, 0);
    }

    public Notification(ulong handle, OcaEvent Event,
                        byte[] context, Parameters parameters) {
      this.handle = handle;
      this.Event = Event;
      this.parameters = parameters;
    }

    public byte GetPDUType() {
      return PDU.NTF;
    }

    public uint OCP1EncodedLength() {
      uint ret = 0;
      ret += 4; // size
      ret += 8; // handle
      ret += OCP1.EncodedLengthBlob(context);
      ret += Event.OCP1EncodedLength();
      ret += parameters.OCP1EncodedLength();
      return ret;
    }

    public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                           out Notification v) {
      uint size;
      ulong handle;
      OcaEvent Event;
      byte[] context;
      byte param_count;
      Parameters parameters;

      const uint MIN_SIZE = 4 + 8 + 4 + 1;

      pos = OCP1.DecodeUInt32(buffer, pos, out size);
      if (size < MIN_SIZE) {
        throw new ProtocolError("Notification too small.");
      }
      if (pos + size - 4 > end) {
        throw new ProtocolError("Notification larger than message.");
      }
      size -= MIN_SIZE;
      pos = OCP1.DecodeUInt64(buffer, pos, out handle);
      param_count = buffer[pos++];
      if (param_count == 0)
        throw new ProtocolError("Notification with 0 parameters.");
      pos = OCP1.DecodeBlob(buffer, pos, out context);
      pos = OcaEvent.OCP1Decode(buffer, pos, out Event);

      byte[] data = new byte[end - pos];
      Buffer.BlockCopy(buffer, (int)pos, data, 0, (int)(end - pos));

      pos = end;

      /* We do not include the Event */
      param_count --;

      parameters = new Parameters(param_count, data);
      v = new Notification(handle, Event, context, parameters);
      return pos;
    }

    public uint OCP1Encode(byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, OCP1EncodedLength());
      pos = Event.OCP1Encode(buffer, pos);
      pos = parameters.OCP1Encode(buffer, pos);
      return pos;
    }
  }

  public class Response : PDUType {

    /// Command handle.
    public uint handle;

    /// OcaStatus.
    public OcaStatus status;

    /// Encoded parameter data.
    public Parameters parameters;

    public Response(uint handle, OcaStatus status, Parameters parameters) {
      this.handle = handle;
      this.status = status;
      this.parameters = parameters;
    }

    public byte GetPDUType() {
      return PDU.RSP;
    }

    public uint OCP1EncodedLength() {
      uint ret = 0;
      ret += 4; // size header
      ret += 4; // handle
      ret += 1; // status
      ret += parameters.OCP1EncodedLength();
      return ret;   
    }

    public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                           out Response v) {
      uint size;
      uint handle;
      OcaStatus status;
      Parameters parameters;

      const uint MIN_SIZE = 4 + 4 + 1 + 1;

      pos = OCP1.DecodeUInt32(buffer, pos, out size);
      if (size < MIN_SIZE) {
        throw new ProtocolError("Response too small.");
      }
      if (pos + size - 4 > end) {
        throw new ProtocolError("Response larger than message.");
      }
      size -= MIN_SIZE;
      pos = OCP1.DecodeUInt32(buffer, pos, out handle);
      pos = OCP1.DecoderEnum8<OcaStatus>(buffer, pos, out status);
      pos = Parameters.OCP1Decode(buffer, pos, size, out parameters);
      v = new Response(handle, status, parameters);
      return pos;
    }

    public uint OCP1Encode(byte[] buffer, uint pos) {
      pos = OCP1.EncodeUInt32(buffer, pos, OCP1EncodedLength());
      pos = OCP1.EncodeUInt32(buffer, pos, handle);
      pos = OCP1.EncoderEnum8<OcaStatus>(buffer, pos, status);
      pos = parameters.OCP1Encode(buffer, pos);
      return pos;
    }
  }

  public class Keepalive {
    public byte GetPDUType() {
      return PDU.KEEPALIVE;
    }
  }

  struct byte_buffer {
    public byte[] buffer;
    public uint pos;
    public uint end;

    public byte_buffer(byte[] data) : this(data, 0, (uint)data.Length) {
    }

    public byte_buffer(byte[] data, uint pos, uint end) {
      this.buffer = data;
      this.pos = pos;
      this.end = end;
    }

    public bool IsNull() {
      return buffer == null;
    }

    public uint GetCapacity() {
      if (buffer == null) return 0;
      return (uint)buffer.Length;
    }

    public uint GetLength() {
      if (buffer == null) return 0;
      return end - pos;
    }

    public uint GetSpace() {
      if (buffer == null) return 0;
      return (uint)buffer.Length - end;
    }

    public uint GetEmptySpace() {
      if (buffer == null) return 0;
      return pos + (uint)buffer.Length - end;
    }

    public void MakeSpace(uint bytes) {
      if (bytes == 0) return;
      if (end > 0 && end == pos) {
        end = pos = 0;
      }
      if (GetSpace() >= bytes) return;

      if (buffer == null) {
        buffer = new byte[bytes];
        pos = 0;
        end = 0;
      } else if (bytes <= GetEmptySpace()) {
        Compact();
      } else {
        uint capacity = GetCapacity();
        bytes += GetLength();

        do {
          capacity *= 2;
        } while (capacity < bytes);

        byte[] new_buffer = new byte[capacity];

        if (GetLength() > 0) {
          CopyTo(new_buffer, 0);
          buffer = new_buffer;
          end = GetLength();
          pos = 0;
        } else {
          pos = end = 0;
        }
      }
    }

    public void Compact() {
      if (pos == 0) return;
      
      if (end > pos) {
        Buffer.BlockCopy(buffer, (int)pos, buffer, 0, (int)(end - pos));
        end -= pos;
        pos = 0;
      } else {
        pos = end = 0;
      }
    }

    public uint CopyTo(byte[] dst, uint dst_offset) {
      Buffer.BlockCopy(buffer, (int)pos, dst, (int)dst_offset, (int)GetLength());
      return GetLength();
    }

    public byte_buffer Append(byte_buffer b) {

      if (b.GetLength() == 0) return this;

      if (GetEmptySpace() >= b.GetLength()) {
        Compact();
        end += b.CopyTo(buffer, end);
        return this;
      } else if (b.GetEmptySpace() >= GetLength()) {
        return b.Prepend(this);
      } else {
        MakeSpace(b.GetLength());
        end += b.CopyTo(buffer, end);
        return this;
      }
    }

    public byte_buffer Prepend(byte_buffer b) {

      if (b.GetLength() == 0) return this;

      uint len = b.GetLength();

      if (GetEmptySpace() >= len) {
        if (len <= pos) {
          b.CopyTo(buffer, pos - len);
          pos -= len;
        } else {
          Buffer.BlockCopy(buffer, (int)pos, buffer,
                           (int)(pos + (len - pos)), (int)GetLength());
          end += (len - pos);
          b.CopyTo(buffer, 0);
          pos = 0;
        }
        return this;
      } else {
        return b.Append(this);
      }
    }

    public async Task<uint> WriteAsync(System.IO.Stream stream) {
      //Console.WriteLine("Writing {0} bytes of data.", GetLength());
      await stream.WriteAsync(buffer, (int)pos, (int)GetLength());
      return GetLength();
    }

    public async Task<int> ReadAsync(System.IO.Stream stream) {
      int written = await stream.ReadAsync(buffer, (int)end, (int)GetSpace());
      end += (uint)written;
      return written;
    }

    public IAsyncResult BeginReceive(Socket socket,
                                     SocketFlags socketFlags,
                                     AsyncCallback callback,
                                     object state)
    {
      return socket.BeginReceive(buffer, (int)end, (int)GetSpace(),
                                 socketFlags, callback, state);
    }

    public int EndReceive(Socket socket, IAsyncResult result,
                          out SocketError error)
    {
      int bytes = socket.EndReceive(result, out error);
      end += (uint)bytes;
      return bytes;
    }
  }

  public class MessageParser {
    private byte_buffer buffer;

    const uint MSG_HEADER_SIZE = 2 + 4 + 1 + 2;

    public void Feed(byte[] data, uint length) {
      buffer = buffer.Append(new byte_buffer(data, 0, length));
    }

    public void Feed(byte[] data) {
      buffer = buffer.Append(new byte_buffer(data));
    }

    public PDUType[] Parse() {
      byte sync_value;
      ushort protocol_version;
      uint size;
      byte type; 
      ushort count;

      /* Not enough data */
      if (this.buffer.GetLength() < MSG_HEADER_SIZE + 1)
        return null;

      byte[] buffer = this.buffer.buffer;
      uint pos = this.buffer.pos;
      uint end = this.buffer.end;


      sync_value = buffer[pos++];

      if (sync_value != 0x3b) {
        throw new ProtocolError("Invalid sync value.");
      }

      pos = OCP1.DecodeUInt16(buffer, pos, out protocol_version);
      pos = OCP1.DecodeUInt32(buffer, pos, out size);

      if (size < MSG_HEADER_SIZE) {
        throw new ProtocolError("Message too small.");
      }

      type = buffer[pos++];
      pos = OCP1.DecodeUInt16(buffer, pos, out count);

      /* not enough data in buffer */
      if (end - pos + MSG_HEADER_SIZE < size)
        return null;

      end = pos + size - MSG_HEADER_SIZE;

      if (count == 0) {
        throw new ProtocolError("Received an empty message.");
      }

      PDUType[] ret = new PDUType[count];

      switch (type) {
      case PDU.CMD:
        for (ushort i = 0; i < count; i++) {
          Command tmp;
          pos = Command.OCP1Decode(buffer, pos, end, out tmp);
          ret[i] = (PDUType)tmp;
        }
        break;
      case PDU.CMD_RRQ:
        for (ushort i = 0; i < count; i++) {
          CommandRrq tmp;
          pos = CommandRrq.OCP1Decode(buffer, pos, end, out tmp);
          ret[i] = (PDUType)tmp;
        }
        break;
      case PDU.NTF:
        for (ushort i = 0; i < count; i++) {
          Notification tmp;
          pos = Notification.OCP1Decode(buffer, pos, end, out tmp);
          ret[i] = (PDUType)tmp;
        }
        break;
      case PDU.RSP:
        for (ushort i = 0; i < count; i++) {
          Response tmp;
          pos = Response.OCP1Decode(buffer, pos, end, out tmp);
          ret[i] = (PDUType)tmp;
        }
        break;
      /*
      case PDU.KEEPALIVE:
        for (ushort i = 0; i < count; i++) {
          pos = Keepalive.OCP1Decode(buffer, pos, end, out ret[i]);
        }
        break;
      */
      default:
        /* FIXME: Error, unknown PDU type (maybe forward compat ? */
        break;
      }

      if (end != pos) {
        throw new ProtocolError("Trailing garbage bytes in message.");
      }

      this.buffer.pos = pos;

      return ret;
    }

    public PDUType[] Parse(byte[] data) {
      Feed(data);
      return Parse();
    }

    public async Task<PDUType[]> ReadAsync(System.IO.Stream stream) {
      byte_buffer tmp = new byte_buffer(new byte[4096], 0, 0);

      await tmp.ReadAsync(stream);

      buffer = buffer.Append(tmp);

      return Parse();
    }

    public IAsyncResult BeginReceive(Socket socket,
                                     SocketFlags socketFlags,
                                     AsyncCallback callback,
                                     object state) {
      buffer.MakeSpace(4096);
      return buffer.BeginReceive(socket, socketFlags, callback, state);
    }

    public PDUType[] EndReceive(Socket socket, IAsyncResult result,
                          out SocketError error)
    {
      buffer.EndReceive(socket, result, out error);

      return Parse();
    }
  }


  public class MessageWriter {
    byte_buffer buffer;

    const uint MSG_HEADER_SIZE = 2 + 4 + 1 + 2;

    public ushort ProtocolVersion;

    public MessageWriter(ushort ProtocolVersion) {
      this.ProtocolVersion = ProtocolVersion;
    }

    public MessageWriter() : this(1) {
    }

    public void CreateMessage(PDUType[] pdus) {
      uint bytes = MSG_HEADER_SIZE;

      if (pdus == null || pdus.Length == 0) {
        throw new Exception("Cannot send empty message.");
      }

      if (pdus.Length > 0xffff) {
        throw new Exception("Messages cannot contain more than USHORT_MAX pdus.");
      }

      byte type = pdus[0].GetPDUType();

      foreach (PDUType pdu in pdus) {
        if (type != pdu.GetPDUType())
          throw new ProtocolError("Messages can only contain one PDU type.");
        bytes += pdu.OCP1EncodedLength();
      }

      lock (this)
      {
        this.buffer.MakeSpace(bytes+1);

        // If one of the encoders generates an error, we do not want to keep
        // the Writer in a broken state.
        uint pos = this.buffer.end;
        byte[] buffer = this.buffer.buffer;

        buffer[pos++] = 0x3b;
        pos = OCP1.EncodeUInt16(buffer, pos, ProtocolVersion);
        // We do not count the sync_value
        pos = OCP1.EncodeUInt32(buffer, pos, bytes);
        buffer[pos++] = type;
        pos = OCP1.EncodeUInt16(buffer, pos, (ushort)pdus.Length);

        foreach (PDUType pdu in pdus) {
          pos = pdu.OCP1Encode(buffer, pos);
        }

        //Console.WriteLine("Creating message of length {0}.", pos - this.buffer.end);
        this.buffer.end = pos;
      }
    }

    public Task<uint> WriteAsync(System.IO.Stream stream) {
      byte_buffer tmp;
      
      lock (this)
      {
        tmp = buffer;

        if (tmp.GetLength() == 0) return Task.FromResult(0u);

        buffer = new byte_buffer();
      }

      try {
        return tmp.WriteAsync(stream);
      } catch (Exception) {
        lock (this)
        {
          buffer = tmp.Append(buffer);
        }
        throw;
      }
    }

    public Task<uint> WriteAsync(System.IO.Stream stream, PDUType[] pdus) {
      CreateMessage(pdus);
      return WriteAsync(stream);
    }

    public uint GetLength() {
      return buffer.GetLength();
    }
  }

}
