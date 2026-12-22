using System;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace DeusO.AES70
{

    /// <summary>
    /// A protocol error.
    /// </summary>
    /// <remarks>
    /// This exception is thrown by this library in situations where invalid data has been received from a peer.
    /// This usually results in the corresponding connection to be closed.
    /// </remarks>
    public class ProtocolError : Exception
    {
        /// <summary>
        /// Generic constructor.
        /// </summary>
        public ProtocolError() : this("ProtocolError")
        {
        }

        /// <summary>
        /// Creates a protocol error with a given error message.
        /// </summary>
        public ProtocolError(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// A command error. This is used to represent errors when calling a remove method.
    /// </summary>
    public class CommandError : Exception
    {

        /// <summary>
        /// The error code. This is never <see cref="OcaStatus.OK"/>. 
        /// </summary>
        public readonly OcaStatus Status;

        /// <summary>
        /// Creates a command error for the given status.
        /// </summary>
        public CommandError(OcaStatus status) : base(status.ToString())
        {
            this.Status = status;
        }
    }

    /// <summary>
    /// This class represents OCA parameters.
    /// </summary>
    /// <remarks>
    /// Parameters occur in different places, e.g. as arguments or return values of a remote call.
    /// </remarks>
    public struct Parameters : OCP1.IDataType
    {
        /// <summary>
        /// The number of arguments.
        /// </summary>
        public byte count;

        /// <summary>
        /// The actual arguments encoded as a byte array.
        /// </summary>
        public byte[] data;

        /// <summary>
        /// Creates a parameter struct with the given <c>count</c> and <c>data</c>.
        /// </summary>
        public Parameters(byte count, byte[] data)
        {
            this.count = count;
            this.data = data;
        }

        /// <summary>
        /// Returns the length in bytes of the OCP.1 encoding.
        /// </summary>
        /// <returns></returns>
        public uint OCP1EncodedLength()
        {
            uint ret = 1;
            if (data != null) ret += (uint)data.Length;
            return ret;
        }

        /// <summary>
        /// Encodes the parameters.
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="pos"></param>
        /// <returns></returns>
        public uint OCP1Encode(byte[] buffer, uint pos)
        {
            buffer[pos++] = count;

            if (data != null)
            {
                Buffer.BlockCopy(data, 0, buffer, (int)pos, (int)data.Length);
                pos += (uint)data.Length;
            }

            return pos;
        }

        /// <summary>
        /// Decodes parameters.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, uint size,
                                      out Parameters v)
        {
            byte count;
            byte[] data;
            count = buffer[pos++];

            if (size > 0)
            {
                if (count == 0)
                {
                    throw new ProtocolError("Garbage data at the end of parameters.");
                }
                data = new byte[size];
                Buffer.BlockCopy(buffer, (int)pos, data, 0, (int)size);
                v = new Parameters(count, data);
                pos += size;
            }
            else
            {
                if (count > 0)
                {
                    throw new ProtocolError("Non-zero number of parameters but no data left.");
                }
                v = new Parameters();
            }

            return pos;
        }
    }

    /// <summary>
    /// Message types.
    /// </summary>
    public static class PDU
    {
        /// <summary>
        /// Command message (without Response).
        /// </summary>
        public const byte CMD = 0;

        /// <summary>
        /// Command message (with Response).
        /// </summary>
        public const byte CMD_RRQ = 1;

        /// <summary>
        /// Notification message.
        /// </summary>
        public const byte NTF = 2;

        /// <summary>
        /// Response message.
        /// </summary>
        public const byte RSP = 3;

        /// <summary>
        /// Keepalive message.
        /// </summary>
        public const byte KEEPALIVE = 4;

        /// <summary>
        /// Notification message for EV2 subscriptions.
        /// </summary>
        public const byte NTF2 = 5;
    }

    /// <summary>
    /// Interface for all Protocol data unit types.
    /// </summary>
    public interface PDUType
    {
        /// <summary>
        /// Returns the type.
        /// </summary>
        byte GetPDUType();

        /// <summary>
        /// Returns the length of the encoding of this object.
        /// </summary>
        uint OCP1EncodedLength();

        /// <summary>
        /// Encodes this object.
        /// </summary>
        uint OCP1Encode(byte[] buffer, uint pos);
    }

    /// <summary>
    /// Base class for both <see cref='Command' /> and
    /// <see cref='CommandRrq' />.
    /// </summary>
    public abstract class CommandBase
    {
        /// <summary>The command handle.</summary>
        public uint handle;

        /// <summary>The target object number.</summary>
        public uint target;

        /// <summary>The method to call.</summary>
        public OcaMethodID method;

        /// <summary>Encoded parameter data.</summary>
        public Parameters parameters;

        /// <summary>
        /// Crease a CommandBase.
        /// </summary>
        public CommandBase(uint handle, uint target,
                           OcaMethodID method, Parameters parameters)
        {
            this.handle = handle;
            this.target = target;
            this.method = method;
            this.parameters = parameters;
        }

        /// <summary>
        /// Returns the length of the encoding of this object.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint ret = 0;
            ret += 4; // size header
            ret += 4; // handle
            ret += 4; // target
            ret += method.OCP1EncodedLength();
            ret += parameters.OCP1EncodedLength();
            return ret;
        }

        /// <summary>
        /// Encodes this object.
        /// </summary>
        public uint OCP1Encode(byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, OCP1EncodedLength());
            pos = OCP1.EncodeUInt32(buffer, pos, handle);
            pos = OCP1.EncodeUInt32(buffer, pos, target);
            pos = method.OCP1Encode(buffer, pos);
            pos = parameters.OCP1Encode(buffer, pos);
            return pos;
        }
    }

    /// <summary>
    /// A command message (without Response).
    /// </summary>
    public class Command : CommandBase, PDUType
    {
        /// <summary>
        /// Creates a command.
        /// </summary>
        public Command(uint handle, uint target, OcaMethodID method,
                       Parameters parameters)
          : base(handle, target, method, parameters) { }

        /// <summary>
        /// Returns the type.
        /// </summary>
        public byte GetPDUType()
        {
            return PDU.CMD;
        }

        /// <summary>
        /// Decodes a command.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                      out Command v)
        {
            uint size;
            uint handle;
            uint target;
            OcaMethodID method;
            Parameters parameters;

            const uint MIN_SIZE = 4 + 4 + 4 + 4 + 1;

            pos = OCP1.DecodeUInt32(buffer, pos, out size);
            if (size < MIN_SIZE)
            {
                throw new ProtocolError("Command too small.");
            }
            if (pos + size - 4 > end)
            {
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

    /// <summary>
    /// Command message (with Response).
    /// </summary>
    public class CommandRrq : CommandBase, PDUType
    {

        /// <summary>
        /// Creates a command.
        /// </summary>
        public CommandRrq(uint handle, uint target, OcaMethodID method,
                       Parameters parameters)
          : base(handle, target, method, parameters) { }

        /// <summary>
        /// Returns the type.
        /// </summary>
        public byte GetPDUType()
        {
            return PDU.CMD_RRQ;
        }

        /// <summary>
        /// Decodes a command.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                               out CommandRrq v)
        {
            uint size;
            uint handle;
            uint target;
            OcaMethodID method;
            Parameters parameters;

            const uint MIN_SIZE = 4 + 4 + 4 + 4 + 1;

            pos = OCP1.DecodeUInt32(buffer, pos, out size);
            if (size < MIN_SIZE)
            {
                throw new ProtocolError("CommandRrq too small.");
            }
            if (pos + size - 4 > end)
            {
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

    /// <summary>
    /// A notification message.
    /// </summary>
    public class Notification : PDUType
    {
        /// <summary>Notification handle.</summary>
        public ulong handle;

        /// <summary>Event identification.</summary>
        public OcaEvent Event;

        /// <summary>Event context. Usually null.</summary>
        public System.Byte[] context;

        /// <summary>Event parameters.</summary>
        public Parameters parameters;

        /// <summary>
        /// The target object number. This is part of <see cref="handle"/>.
        /// </summary>
        public uint TargetObjectNumber
        {
            get
            {
                return (uint)handle;
            }
        }

        /// <summary>
        /// Returns the target method. This is not implemented,
        /// yet.
        /// </summary>
        public OcaMethodID TargetMethod
        {
            /* FIXME: make this work */
            get { return new OcaMethodID(0, 0); }
        }

        /// <summary>
        /// Creates a notification.
        /// </summary>
        public Notification(ulong handle, OcaEvent Event,
                            byte[] context, Parameters parameters)
        {
            this.handle = handle;
            this.Event = Event;
            this.parameters = parameters;
        }

        /// <summary>
        /// Returns the type.
        /// </summary>
        public byte GetPDUType()
        {
            return PDU.NTF;
        }

        /// <summary>
        /// Returns the length of the encoding of this object.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint ret = 0;
            ret += 4; // size
            ret += 8; // handle
            ret += OCP1.EncodedLengthBlob(context);
            ret += Event.OCP1EncodedLength();
            ret += parameters.OCP1EncodedLength();
            return ret;
        }

        /// <summary>
        /// Decodes a notification.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                               out Notification v)
        {
            uint size;
            // handle contains both the object number of the target, and the
            // message index.
            ulong handle;
            OcaEvent Event;
            byte[] context;
            byte param_count;
            Parameters parameters;

            const uint MIN_SIZE = 4 + 8 + 4 + 1;

            pos = OCP1.DecodeUInt32(buffer, pos, out size);
            if (size < MIN_SIZE)
            {
                throw new ProtocolError("Notification too small.");
            }
            uint pdu_end = pos + size - 4;

            if (pdu_end > end)
            {
                throw new ProtocolError("Notification larger than message.");
            }

            pos = OCP1.DecodeUInt64(buffer, pos, out handle);
            param_count = buffer[pos++];
            if (param_count == 0)
                throw new ProtocolError("Notification with 0 parameters.");
            pos = OCP1.DecodeBlob(buffer, pos, out context);
            pos = OcaEvent.OCP1Decode(buffer, pos, out Event);

            byte[] data = new byte[pdu_end - pos];
            Buffer.BlockCopy(buffer, (int)pos, data, 0, (int)(pdu_end - pos));

            pos = pdu_end;

            /* We do not include the Event */
            param_count--;

            parameters = new Parameters(param_count, data);
            v = new Notification(handle, Event, context, parameters);
            return pos;
        }

        /// <summary>
        /// Encodes this object.
        /// </summary>
        public uint OCP1Encode(byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, OCP1EncodedLength());
            pos = Event.OCP1Encode(buffer, pos);
            pos = parameters.OCP1Encode(buffer, pos);
            return pos;
        }
    }

    /// <summary>
    /// A notification for subscriptions created using
    /// <c>OcaSubscriptionManager.AddSubscription2</c>. This mechanism is called
    /// EV2 and does not exist in AES70-2018.
    /// </summary>
    public class Notification2 : PDUType
    {
        // size, event and exception flag
        private const uint HEADER_SIZE = 4 + 8 + 1;

        /// <summary>Event identification.</summary>
        public OcaEvent Event;

        /// <summary>
        /// If true, the device has terminated the subscription and
        /// <see cref="parameters" /> contains the reason.
        /// </summary>
        public bool IsException;

        /// <summary>
        /// Event parameters. The number of parameters is not transmitted.
        /// <c>count</c> is one if there is any data.
        /// </summary>
        public Parameters parameters;

        /// <summary>
        /// Creates a notification.
        /// </summary>
        public Notification2(OcaEvent Event, bool IsException, byte[] data)
        {
            this.Event = Event;
            this.IsException = IsException;
            this.parameters = new Parameters((byte)(data == null || data.Length == 0 ? 0 : 1), data);
        }

        /// <summary>
        /// Returns the type.
        /// </summary>
        public byte GetPDUType()
        {
            return PDU.NTF2;
        }

        /// <summary>
        /// Returns the length of the encoding of this object.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            return HEADER_SIZE + (uint)(parameters.data == null ? 0 : parameters.data.Length);
        }

        /// <summary>
        /// Decodes a notification.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, uint end, out Notification2 v)
        {
            uint size;
            OcaEvent Event;
            bool IsException;

            if (end - pos < HEADER_SIZE)
            {
                throw new ProtocolError("Notification2 larger than message.");
            }

            uint start = pos;

            pos = OCP1.DecodeUInt32(buffer, pos, out size);

            if (size < HEADER_SIZE)
            {
                throw new ProtocolError("Notification2 too small.");
            }

            if (size > end - start)
            {
                throw new ProtocolError("Notification2 larger than message.");
            }

            pos = OcaEvent.OCP1Decode(buffer, pos, out Event);
            pos = OCP1.DecodeBoolean(buffer, pos, out IsException);

            byte[] data = new byte[size - HEADER_SIZE];
            Buffer.BlockCopy(buffer, (int)pos, data, 0, data.Length);

            v = new Notification2(Event, IsException, data);
            return start + size;
        }

        /// <summary>
        /// Encodes this object.
        /// </summary>
        public uint OCP1Encode(byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, OCP1EncodedLength());
            pos = Event.OCP1Encode(buffer, pos);
            pos = OCP1.EncodeBoolean(buffer, pos, IsException);
            if (parameters.data != null)
            {
                Buffer.BlockCopy(parameters.data, 0, buffer, (int)pos, parameters.data.Length);
                pos += (uint)parameters.data.Length;
            }
            return pos;
        }
    }

    /// <summary>
    /// A command Response.
    /// </summary>
    public class Response : PDUType
    {

        /// <summary>Command handle.</summary>
        public uint handle;

        /// <summary>The status.</summary>
        public OcaStatus status;

        /// <summary>The encoded return values.</summary>
        public Parameters parameters;

        /// <summary>
        /// Creates a response.
        /// </summary>
        public Response(uint handle, OcaStatus status, Parameters parameters)
        {
            this.handle = handle;
            this.status = status;
            this.parameters = parameters;
        }

        /// <summary>
        /// Returns the type.
        /// </summary>
        public byte GetPDUType()
        {
            return PDU.RSP;
        }

        /// <summary>
        /// Returns the length of the encoding of this object.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            uint ret = 0;
            ret += 4; // size header
            ret += 4; // handle
            ret += 1; // status
            ret += parameters.OCP1EncodedLength();
            return ret;
        }

        /// <summary>
        /// Decodes a response.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, uint end,
                                               out Response v)
        {
            uint size;
            uint handle;
            OcaStatus status;
            Parameters parameters;

            const uint MIN_SIZE = 4 + 4 + 1 + 1;

            pos = OCP1.DecodeUInt32(buffer, pos, out size);
            if (size < MIN_SIZE)
            {
                throw new ProtocolError("Response too small.");
            }
            if (pos + size - 4 > end)
            {
                throw new ProtocolError("Response larger than message.");
            }
            size -= MIN_SIZE;
            pos = OCP1.DecodeUInt32(buffer, pos, out handle);
            pos = EncodersOcaStatus.OCP1Decode(buffer, pos, out status);
            pos = Parameters.OCP1Decode(buffer, pos, size, out parameters);
            v = new Response(handle, status, parameters);
            return pos;
        }

        /// <summary>
        /// Encodes this object.
        /// </summary>
        public uint OCP1Encode(byte[] buffer, uint pos)
        {
            pos = OCP1.EncodeUInt32(buffer, pos, OCP1EncodedLength());
            pos = OCP1.EncodeUInt32(buffer, pos, handle);
            pos = EncodersOcaStatus.OCP1Encode(buffer, pos, status);
            pos = parameters.OCP1Encode(buffer, pos);
            return pos;
        }
    }

    /// <summary>
    /// A Keepalive message.
    /// </summary>
    public class Keepalive : PDUType
    {
        /// <summary>
        /// Returns the type.
        /// </summary>
        public byte GetPDUType()
        {
            return PDU.KEEPALIVE;
        }

        private uint time;
        private bool UseMilliseconds;

        /// <summary>
        /// Returns the keepalive interval in milliseconds.
        /// </summary>
        public uint Milliseconds
        {
            get
            {
                if (UseMilliseconds) return time;
                return time * 1000;
            }
            set
            {
                UseMilliseconds = true;
                time = value;
            }
        }

        /// <summary>
        /// Interval between keep alive packets in seconds.
        /// </summary>
        /// <remarks>
        /// If the message contained a value in milliseconds, this
        /// value will be rounded up to the next integral value.
        /// </remarks>
        public uint Seconds
        {
            get
            {
                if (UseMilliseconds) return (time + 999) / 1000;
                return time;
            }
            set
            {
                UseMilliseconds = false;
                time = value;
            }
        }

        /// <summary>
        /// Creates a keepalive packet.
        /// </summary>
        public Keepalive(uint time, bool UseMilliseconds = true)
        {
            this.time = time;
            this.UseMilliseconds = UseMilliseconds;
        }

        /// <summary>
        /// Decodes a keepalive.
        /// </summary>
        public static uint OCP1Decode(byte[] buffer, uint pos, uint end, out Keepalive v)
        {
            uint len = end - pos;

            // Timeout in ms
            if (len == 4)
            {
                uint time;
                pos = OCP1.DecodeUInt32(buffer, pos, out time);
                v = new Keepalive(time, true);
            }
            else if (len == 2)
            {
                ushort time;
                pos = OCP1.DecodeUInt16(buffer, pos, out time);
                v = new Keepalive((uint)time, false);
            }
            else
            {
                throw new ProtocolError("Malformed Keepalive packet.");
            }

            return pos;
        }

        /// <summary>
        /// Encodes this object.
        /// </summary>
        public uint OCP1Encode(byte[] buffer, uint pos)
        {
            if (UseMilliseconds)
            {
                return OCP1.EncodeUInt32(buffer, pos, time);
            }
            else
            {
                return OCP1.EncodeUInt16(buffer, pos, (ushort)time);
            }
        }

        /// <summary>
        /// Returns the length of the encoding of this object.
        /// </summary>
        public uint OCP1EncodedLength()
        {
            if (UseMilliseconds)
            {
                return 4;
            }
            else
            {
                return 2;
            }
        }
    }

    internal struct byte_buffer
    {
        public byte[] buffer;
        public uint pos;
        public uint end;

        public byte_buffer(byte[] data) : this(data, 0, (uint)data.Length)
        {
        }

        public byte_buffer(byte[] data, uint pos, uint end)
        {
            this.buffer = data;
            this.pos = pos;
            this.end = end;
        }

        public bool IsNull()
        {
            return buffer == null;
        }

        public uint GetCapacity()
        {
            if (buffer == null) return 0;
            return (uint)buffer.Length;
        }

        public uint GetLength()
        {
            if (buffer == null) return 0;
            return end - pos;
        }

        public uint GetSpace()
        {
            if (buffer == null) return 0;
            return (uint)buffer.Length - end;
        }

        public uint GetEmptySpace()
        {
            if (buffer == null) return 0;
            return pos + (uint)buffer.Length - end;
        }

        public void MakeSpace(uint bytes)
        {
            if (bytes == 0) return;
            if (end > 0 && end == pos)
            {
                end = pos = 0;
            }
            if (GetSpace() >= bytes) return;

            if (buffer == null)
            {
                buffer = new byte[bytes];
                pos = 0;
                end = 0;
            }
            else if (bytes <= GetEmptySpace())
            {
                Compact();
            }
            else
            {
                uint capacity = GetCapacity();
                bytes += GetLength();

                do
                {
                    capacity *= 2;
                } while (capacity < bytes);

                byte[] new_buffer = new byte[capacity];

                if (GetLength() > 0)
                {
                    CopyTo(new_buffer, 0);
                    buffer = new_buffer;
                    end = GetLength();
                    pos = 0;
                }
                else
                {
                    buffer = new_buffer;
                    pos = end = 0;
                }
            }
        }

        public void Compact()
        {
            if (pos == 0) return;

            if (end > pos)
            {
                Buffer.BlockCopy(buffer, (int)pos, buffer, 0, (int)(end - pos));
                end -= pos;
                pos = 0;
            }
            else
            {
                pos = end = 0;
            }
        }

        public uint CopyTo(byte[] dst, uint dst_offset = 0)
        {
            Buffer.BlockCopy(buffer, (int)pos, dst, (int)dst_offset, (int)GetLength());
            return GetLength();
        }

        public byte[] Get()
        {
            byte[] ret = new byte[GetLength()];

            if (GetLength() > 0)
                CopyTo(ret);

            return ret;
        }

        public void Clear()
        {
            pos = end = 0;
        }

        public byte_buffer Append(byte_buffer b)
        {

            if (b.GetLength() == 0) return this;

            if (GetEmptySpace() >= b.GetLength())
            {
                Compact();
                end += b.CopyTo(buffer, end);
                return this;
            }
            else if (b.GetEmptySpace() >= GetLength())
            {
                return b.Prepend(this);
            }
            else
            {
                MakeSpace(b.GetLength());
                end += b.CopyTo(buffer, end);
                return this;
            }
        }

        public byte_buffer Prepend(byte_buffer b)
        {

            if (b.GetLength() == 0) return this;

            uint len = b.GetLength();

            if (GetEmptySpace() >= len)
            {
                if (len <= pos)
                {
                    b.CopyTo(buffer, pos - len);
                    pos -= len;
                }
                else
                {
                    Buffer.BlockCopy(buffer, (int)pos, buffer,
                                     (int)(pos + (len - pos)), (int)GetLength());
                    end += (len - pos);
                    b.CopyTo(buffer, 0);
                    pos = 0;
                }
                return this;
            }
            else
            {
                return b.Append(this);
            }
        }

        public async Task<uint> WriteAsync(System.IO.Stream stream)
        {
            //Console.WriteLine("Writing {0} bytes of data.", GetLength());
            await stream.WriteAsync(buffer, (int)pos, (int)GetLength());
            return GetLength();
        }

        public async Task<uint> WriteAsync(System.Net.Sockets.UdpClient client)
        {
            if (pos != 0) Compact();
            await client.SendAsync(buffer, (int)GetLength());
            return GetLength();
        }

        public async Task<int> ReadAsync(System.IO.Stream stream)
        {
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

    /// <summary>
    /// A OCP.1 Message parser.
    /// </summary>
    public class MessageParser
    {
        private byte_buffer buffer;

        const uint MSG_HEADER_SIZE = 2 + 4 + 1 + 2;

        /// <summary>
        /// Add data to the parser.
        /// </summary>
        public void Feed(byte[] data, uint length)
        {
            buffer = buffer.Append(new byte_buffer(data, 0, length));
        }

        /// <summary>
        /// Add data to the parser.
        /// </summary>
        public void Feed(byte[] data)
        {
            buffer = buffer.Append(new byte_buffer(data));
        }

        /// <summary>
        /// Returns the number of bytes stored in the buffer.
        /// </summary>
        public uint GetLength()
        {
            return buffer.GetLength();
        }

        /// <summary>
        /// Parse one message.
        /// </summary>
        /// <returns>
        /// Returns an array of protocol data units. If no complete message is in the buffer, null is returned.
        /// </returns>
        public PDUType[] Parse()
        {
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

            if (sync_value != 0x3b)
            {
                throw new ProtocolError("Invalid sync value.");
            }

            pos = OCP1.DecodeUInt16(buffer, pos, out protocol_version);
            pos = OCP1.DecodeUInt32(buffer, pos, out size);

            if (size < MSG_HEADER_SIZE)
            {
                throw new ProtocolError("Message too small.");
            }

            type = buffer[pos++];
            pos = OCP1.DecodeUInt16(buffer, pos, out count);

            /* not enough data in buffer */
            if (end - pos + MSG_HEADER_SIZE < size)
                return null;

            end = pos + size - MSG_HEADER_SIZE;

            if (count == 0)
            {
                throw new ProtocolError("Received an empty message.");
            }

            PDUType[] ret = new PDUType[count];

            switch (type)
            {
                case PDU.CMD:
                    for (ushort i = 0; i < count; i++)
                    {
                        Command tmp;
                        pos = Command.OCP1Decode(buffer, pos, end, out tmp);
                        ret[i] = (PDUType)tmp;
                    }
                    break;
                case PDU.CMD_RRQ:
                    for (ushort i = 0; i < count; i++)
                    {
                        CommandRrq tmp;
                        pos = CommandRrq.OCP1Decode(buffer, pos, end, out tmp);
                        ret[i] = (PDUType)tmp;
                    }
                    break;
                case PDU.NTF:
                    for (ushort i = 0; i < count; i++)
                    {
                        Notification tmp;
                        pos = Notification.OCP1Decode(buffer, pos, end, out tmp);
                        ret[i] = (PDUType)tmp;
                    }
                    break;
                case PDU.NTF2:
                    for (ushort i = 0; i < count; i++)
                    {
                        Notification2 tmp;
                        pos = Notification2.OCP1Decode(buffer, pos, end, out tmp);
                        ret[i] = (PDUType)tmp;
                    }
                    break;
                case PDU.RSP:
                    for (ushort i = 0; i < count; i++)
                    {
                        Response tmp;
                        pos = Response.OCP1Decode(buffer, pos, end, out tmp);
                        ret[i] = (PDUType)tmp;
                    }
                    break;
                case PDU.KEEPALIVE:
                    if (count == 1)
                    {
                        Keepalive tmp;
                        pos = Keepalive.OCP1Decode(buffer, pos, end, out tmp);
                        ret[0] = (PDUType)tmp;
                    }
                    else
                        throw new ProtocolError("Reveiced message with more than one Keepalive packet.");
                    break;
                default:
                    /* TODO: maybe forward compat ? */
                    throw new ProtocolError("Received an unsupported PDU type.");
            }

            if (end != pos)
            {
                throw new ProtocolError("Trailing garbage bytes in message.");
            }

            this.buffer.pos = pos;

            return ret;
        }

        /// <summary>
        /// Add data to the parser and try to parser one message.
        /// </summary>
        public PDUType[] Parse(byte[] data)
        {
            Feed(data);
            return Parse();
        }

        /// <summary>
        /// Read data from the stream and try parsing one message.
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public async Task<PDUType[]> ReadAsync(System.IO.Stream stream)
        {
            byte_buffer tmp = new byte_buffer(new byte[4096], 0, 0);

            await tmp.ReadAsync(stream);

            buffer = buffer.Append(tmp);

            return Parse();
        }

        /// <summary>
        /// Start receiving data into the buffer.
        /// </summary>
        /// <param name="socket"></param>
        /// <param name="socketFlags"></param>
        /// <param name="callback"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public IAsyncResult BeginReceive(Socket socket,
                                         SocketFlags socketFlags,
                                         AsyncCallback callback,
                                         object state)
        {
            buffer.MakeSpace(4096);
            return buffer.BeginReceive(socket, socketFlags, callback, state);
        }

        /// <summary>
        /// Complete an async operation started with a call to <see cref="BeginReceive"/> 
        /// </summary>
        /// <param name="socket"></param>
        /// <param name="result"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        public int EndReceive(Socket socket, IAsyncResult result,
                                    out SocketError error)
        {
            return buffer.EndReceive(socket, result, out error);
        }
    }

    internal struct EncodedPDU
    {
        public byte type;
        public byte[] data;
    }

    internal struct MessageHeader
    {
        public uint length;
        public ushort count;
        public byte type;
    }

    public class MessageGenerator
    {
        private ConcurrentQueue<EncodedPDU> queue = new ConcurrentQueue<EncodedPDU>();

        public int Count
        {
            get { return queue.Count; }
        }

        public void Add(PDUType pdu)
        {
            byte[] data = new byte[pdu.OCP1EncodedLength()];
            pdu.OCP1Encode(data, 0);

            EncodedPDU tmp;

            tmp.type = pdu.GetPDUType();
            tmp.data = data;

            queue.Enqueue(tmp);
        }

        public byte[] Generate(uint message_limit, uint packet_limit)
        {
            List<EncodedPDU> pdus = new List<EncodedPDU>();
            List<MessageHeader> messages = new List<MessageHeader>();

            uint packet_length = 0;
            bool more_space = true;

            while (packet_length < packet_limit && more_space && queue.Count > 0)
            {
                uint message_length = 10;
                byte type;
                uint pdu_count = 1;

                {
                    EncodedPDU pdu;

                    if (!queue.TryDequeue(out pdu))
                        break;

                    pdus.Add(pdu);

                    message_length += (uint)pdu.data.Length;
                    type = pdu.type;
                }

                while (message_length < message_limit && pdu_count < 0xfffe)
                {
                    EncodedPDU pdu;

                    if (!queue.TryPeek(out pdu))
                        break;

                    if (pdu.type != type)
                        break;

                    // we never bundle keepalive messages, however if they
                    // are identical we can just drop them
                    if (type == PDU.KEEPALIVE)
                    {
                        // this is not the fastest way to compare these arrays but this is
                        // also not an important case to optimize.
                        if (pdus[0].data.SequenceEqual(pdu.data))
                        {
                            // drop the packet and continue
                            queue.TryDequeue(out pdu);
                            continue;
                        }
                        break;
                    }

                    uint length = (uint)pdu.data.Length;

                    if (message_length + length > message_limit ||
                        message_length + packet_length + length > packet_limit)
                    {
                        more_space = false;
                        break;
                    }

                    message_length += length;
                    pdus.Add(pdu);
                    queue.TryDequeue(out pdu);
                    pdu_count++;
                }

                MessageHeader header;
                header.length = message_length;
                header.count = (ushort)pdu_count;
                header.type = type;

                messages.Add(header);
                packet_length += message_length;
            }

            if (packet_length == 0) return null;

            byte[] data = new byte[packet_length];
            uint pos = 0;
            int j = 0;

            foreach (MessageHeader msg in messages)
            {
                pos = MessageWriter.EncodeHeaderTo(data, pos, msg.type, msg.count, msg.length);

                for (int k = 0; k < (int)msg.count; k++)
                {
                    byte[] pdu = pdus[j + k].data;
                    Buffer.BlockCopy(pdu, 0, data, (int)pos, pdu.Length);
                    pos += (uint)pdu.Length;
                }

                j += msg.count;
            }

            return data;
        }
    }

    /// <summary>
    /// A class for writing OCP.1 encoded messages.
    /// </summary>
    public class MessageWriter
    {
        byte_buffer buffer;

        const uint MSG_HEADER_SIZE = 2 + 4 + 1 + 2;

        /// <summary>
        /// Protocol version used by this message writer.
        /// </summary>
        public ushort ProtocolVersion;

        /// <summary>
        /// Creates a message writer for the given protocol version.
        /// </summary>
        public MessageWriter(ushort ProtocolVersion = 1)
        {
            this.ProtocolVersion = ProtocolVersion;
        }

        static uint EncodedLength(PDUType[] pdus)
        {
            uint bytes = MSG_HEADER_SIZE;

            if (pdus == null || pdus.Length == 0)
            {
                throw new Exception("Cannot send empty message.");
            }

            if (pdus.Length > 0xffff)
            {
                throw new Exception("Messages cannot contain more than USHORT_MAX pdus.");
            }

            byte type = pdus[0].GetPDUType();

            foreach (PDUType pdu in pdus)
            {
                if (type != pdu.GetPDUType())
                    throw new ProtocolError("Messages can only contain one PDU type.");
                bytes += pdu.OCP1EncodedLength();
            }

            // one additional byte for the sync value
            return bytes + 1;
        }

        public static uint EncodeHeaderTo(byte[] dst, uint pos, byte type, ushort count, uint bytes, ushort ProtocolVersion = 1)
        {
            dst[pos++] = 0x3b;
            pos = OCP1.EncodeUInt16(dst, pos, ProtocolVersion);
            // We do not count the sync_value
            pos = OCP1.EncodeUInt32(dst, pos, bytes - 1);
            dst[pos++] = type;
            pos = OCP1.EncodeUInt16(dst, pos, count);

            return pos;
        }

        static uint EncodeMessageTo(byte[] buffer, uint pos, PDUType[] pdus, uint bytes, ushort ProtocolVersion = 1)
        {
            byte type = pdus[0].GetPDUType();
            ushort count = (ushort)pdus.Length;

            pos = EncodeHeaderTo(buffer, pos, type, count, bytes, ProtocolVersion);

            foreach (PDUType pdu in pdus)
            {
                pos = pdu.OCP1Encode(buffer, pos);
            }
            return pos;
        }

        public static byte[] EncodeMessage(PDUType[] pdus)
        {
            uint bytes = EncodedLength(pdus);
            byte[] buffer = new byte[bytes];
            EncodeMessageTo(buffer, 0, pdus, bytes);
            return buffer;
        }

        /// <summary>
        /// Encode one message into the buffer.
        /// </summary>
        /// <param name="pdus">The protocol data units for this message. All need to be of the same type.</param>
        public void CreateMessage(PDUType[] pdus)
        {
            uint bytes = EncodedLength(pdus);

            lock (this)
            {
                this.buffer.MakeSpace(bytes + 1);

                // If one of the encoders generates an error, we do not want to keep
                // the Writer in a broken state.
                uint pos = this.buffer.end;
                byte[] buffer = this.buffer.buffer;

                pos = EncodeMessageTo(buffer, pos, pdus, bytes, this.ProtocolVersion);

                //Console.WriteLine("Creating message of length {0}.", pos - this.buffer.end);
                this.buffer.end = pos;
            }
        }

        /// <summary>
        /// Asynchronously write all data from the buffer into the stream.
        /// </summary>
        /// <param name="stream">Stream to write into.</param>
        /// <returns>The number of bytes written.</returns>
        public Task<uint> WriteAsync(System.IO.Stream stream)
        {
            byte_buffer tmp;

            lock (this)
            {
                tmp = buffer;

                if (tmp.GetLength() == 0) return Task.FromResult(0u);

                buffer = new byte_buffer();
            }

            try
            {
                return tmp.WriteAsync(stream);
            }
            catch (Exception)
            {
                lock (this)
                {
                    buffer = tmp.Append(buffer);
                }
                throw;
            }
        }

        public Task<uint> WriteAsync(System.Net.Sockets.UdpClient client)
        {
            byte_buffer tmp;

            lock (this)
            {
                tmp = buffer;

                if (tmp.GetLength() == 0) return Task.FromResult(0u);

                buffer = new byte_buffer();
            }

            try
            {
                return tmp.WriteAsync(client);
            }
            catch (Exception)
            {
                lock (this)
                {
                    buffer = tmp.Append(buffer);
                }
                throw;
            }
        }

        /// <summary>
        /// Add a message to the buffer and write the buffer to the stream.
        /// </summary>
        /// <param name="stream">The stream to write to.</param>
        /// <param name="pdus">The protocol data units to create a message from.</param>
        /// <returns>The number of bytes written.</returns>
        public Task<uint> WriteAsync(System.IO.Stream stream, PDUType[] pdus)
        {
            CreateMessage(pdus);
            return WriteAsync(stream);
        }

        /// <summary>
        /// Number of bytes currently in the buffer.
        /// </summary>
        /// <returns></returns>
        public uint GetLength()
        {
            return buffer.GetLength();
        }

        public byte[] GetPackets()
        {
            byte[] ret;

            lock (this)
            {
                ret = buffer.Get();
                buffer.Clear();
            }

            return ret;
        }
    }

}
