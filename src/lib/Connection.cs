using System;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;

namespace DeusO.AES70
{

    public class ConnectionStatistics
    {
        public long TxBytes;
        public long TxMessages;
        public long TxPDUs;

        public long RxBytes;
        public long RxMessages;
        public long RxPDUs;

        public long Retries;
        public long Timeouts;

        public ConnectionStatistics()
        {
            Reset();
        }

        public void Reset()
        {
            TxBytes = 0;
            TxMessages = 0;
            TxPDUs = 0;

            RxBytes = 0;
            RxMessages = 0;
            RxPDUs = 0;

            Retries = 0;
            Timeouts = 0;
        }

        public void Add(ConnectionStatistics other)
        {
            Interlocked.Add(ref TxBytes, other.TxBytes);
            Interlocked.Add(ref TxMessages, other.TxMessages);
            Interlocked.Add(ref TxPDUs, other.TxPDUs);
            Interlocked.Add(ref RxBytes, other.RxBytes);
            Interlocked.Add(ref RxMessages, other.RxMessages);
            Interlocked.Add(ref RxPDUs, other.RxPDUs);
            Interlocked.Add(ref Retries, other.Retries);
            Interlocked.Add(ref Timeouts, other.Timeouts);
        }

        public void AddRxBytes(long bytes)
        {
            Interlocked.Add(ref RxBytes, bytes);
        }

        public void AddTxBytes(long bytes)
        {
            Interlocked.Add(ref TxBytes, bytes);
        }

        public void AddRxMessages(long bytes)
        {
            Interlocked.Add(ref RxMessages, bytes);
        }

        public void AddTxMessages(long bytes)
        {
            Interlocked.Add(ref TxMessages, bytes);
        }

        public void AddRxPDUs(long bytes)
        {
            Interlocked.Add(ref RxPDUs, bytes);
        }

        public void AddTxPDUs(long bytes)
        {
            Interlocked.Add(ref TxPDUs, bytes);
        }

        public void AddRetries(long n = 1)
        {
            Interlocked.Add(ref Retries, n);
        }

        public void AddTimeouts(long n = 1)
        {
            Interlocked.Add(ref Timeouts, n);
        }

        public string Format()
        {
            string fmt = "Rx: {0} bytes, {1} messages, {2} pdus; Tx: {3} bytes, {4} messages, {5} pdus, {6} Retries, {7} Timeouts";
            return String.Format(fmt,
                                 RxBytes, RxMessages, RxPDUs,
                                 TxBytes, TxMessages, TxPDUs,
                                 Retries, Timeouts);
        }
    }

    /// <summary>
    /// Base class for representing all connection types.
    /// </summary>
    public abstract class Connection
    {
        protected MessageParser parser = new MessageParser();

        /// <summary>
        /// Close the connection.
        /// </summary>
        public abstract void Close();

        /// <summary>
        /// Message callback will be called when a message arrives on this connection.
        /// </summary>
        public delegate void MessageCallback(PDUType[] message, object state);

        /// <summary>
        /// Close callback will be called when the connection was closed.
        /// </summary>
        public delegate void CloseCallback(object state, Exception e);

        public ConnectionStatistics stats = new ConnectionStatistics();

        public ConnectionStatistics GetStats()
        {
            return stats;
        }

        // used to synchronize a couple of methods which are called
        // rarely
        private readonly object _lock = new object();

        protected object CallbackState;
        protected MessageCallback OnMessage;
        protected CloseCallback OnClose;


        protected void OnClosed(Exception e)
        {
            CloseCallback cb;
            lock (_lock)
            {
                cb = OnClose;

                if (cb == null) return;

                OnClose = null;
            }
            cb(CallbackState, e);
        }

        /// <summary>
        /// Starts handling incoming messages on this connection asynchronously.
        /// </summary>
        /// <param name="onmessage">The function to be called for each incoming message.</param>
        /// <param name="onclose">The function to be called when the connection is closed.</param>
        /// <param name="state"></param>
        public void SetNonblocking(MessageCallback onmessage,
                                   CloseCallback onclose,
                                   object state = null)
        {
            lock (_lock)
            {
                if (OnMessage != null)
                {
                    throw new Exception("Connection is already in non-blocking mode.");
                }

                stats.Reset();

                if (state == null) state = this;

                OnMessage = onmessage;
                OnClose = onclose;
                CallbackState = state;
            }

            // start both rx and tx timers
            rxTime.Start();
            txTime.Start();
            Receiver();
        }

        protected System.Diagnostics.Stopwatch rxTime = new System.Diagnostics.Stopwatch();
        protected System.Diagnostics.Stopwatch txTime = new System.Diagnostics.Stopwatch();

        // 1 if the sender is currently running, 0 otherwise
        protected int sending = 0;

        // Maximum number of bytes sent in one 'chunk'
        protected uint packet_size_limit = 128;

        // Maximum number of bytes sent in one AES70 message
        protected uint message_size_limit = 128;

        // Delay between sending chunks (setting this to 1 here
        // helps avoid small writes on TCP connections).
        protected uint send_delay = 1;

        // True if this is a TCP connection, false for UDP.
        protected bool is_reliable = true;

        MessageGenerator send_queue = new MessageGenerator();

        /*
         * Keepalive handling
         */
        private Timer keepalive_timer;
        private Keepalive keepalive_msg;
        private long keepalive_interval;

        public long GetTxIdleTime()
        {
            return txTime.ElapsedMilliseconds;
        }

        public long GetRxIdleTime()
        {
            return rxTime.ElapsedMilliseconds;
        }

        abstract protected Task SendData(byte[] data);
        abstract protected Task<byte[]> ReceiveData();

        protected async void Receiver()
        {
            while (true)
            {
                Task<byte[]> receive_t = ReceiveData();

                PDUType[] message;

                try
                {
                    while (null != (message = parser.Parse()))
                    {
                        stats.AddRxMessages(1);
                        stats.AddRxPDUs(message.Length);

                        OnMessage(message, CallbackState);
                    }
                }
                catch (Exception e)
                {
                    // parsing error. received garbage
                    OnClosed(e);
                    Close();
                    break;
                }

                byte[] data;

                try
                {
                    data = await receive_t;

                    // shutdown from other side
                    if (data == null || data.Length == 0)
                    {
                        Close();
                    }
                    else
                    {
                        stats.AddRxBytes(data.Length);
                        rxTime.Restart();
                    }
                }
                catch (Exception e)
                {
                    OnClosed(e);
                    break;
                }

                if (!is_reliable && parser.GetLength() > 0)
                {
                    OnClosed(new ProtocolError("Incomplete Message in UDP packet."));
                    Close();
                    break;
                }

                if (data != null)
                    parser.Feed(data);
            }
        }

        private void CheckKeepalive()
        {
            if (keepalive_interval * 3 <= GetRxIdleTime())
            {
                OnClosed(new TimeoutException());
                Close();
                return;
            }
            else if (keepalive_interval <= GetTxIdleTime() && send_queue.Count == 0)
            {
                SendKeepalive();
            }
        }

        protected async void Sender()
        {
            byte[] data;

            while (null != (data = send_queue.Generate(this.message_size_limit, this.packet_size_limit)))
            {
                try
                {
                    long t = txTime.ElapsedMilliseconds;

                    if (t < this.send_delay)
                        await Task.Delay((int)(this.send_delay - (int)t));

                    txTime.Restart();
                    await SendData(data);
                    stats.AddTxBytes(data.Length);
                    stats.AddTxMessages(1);
                }
                catch (Exception e)
                {
                    OnClosed(e);
                    Close();
                    break;
                }
            }

            Interlocked.Exchange(ref sending, 0);
            Interlocked.MemoryBarrier();

            // Someone might have added something to the queue again.
            if (send_queue.Count > 0) TriggerSend();
        }

        protected void TriggerSend()
        {
            if (sending != 0) return;

            if (0 == Interlocked.CompareExchange(ref sending, 1, 0))
            {
                Sender();
            }
        }

        /// <summary>
        /// Send a message.
        /// </summary>
        /// <param name="message"></param>
        public void SendMessage(PDUType[] message)
        {
            foreach (PDUType pdu in message)
            {
                send_queue.Add(pdu);
            }
            stats.AddTxPDUs(message.Length);
            TriggerSend();
        }

        /// <summary>
        /// Send a message.
        /// </summary>
        /// <param name="message"></param>
        public void SendMessage(PDUType pdu)
        {
            send_queue.Add(pdu);
            stats.AddTxPDUs(1);
            TriggerSend();
        }

        private static void keepalive_callback(object state)
        {
            Connection con = (Connection)state;

            con.CheckKeepalive();
        }

        /// <summary>
        /// Send a keepalive message.
        /// </summary>
        public void SendKeepalive()
        {
            SendMessage(keepalive_msg);
        }

        internal void KeepaliveTimeout()
        {
            OnClosed(new Exception("Connection timed out, no packet received during keepalive interval."));
            Close();
        }

        /// <summary>
        /// Sets the keepalive interval in milliseconds.
        /// </summary>
        /// <remarks>
        /// Only the client side is allowed to set the timeout value.
        /// Note that currently this library will round up all keepalive
        /// values to integral seconds. This is because OCA 1.3 devices
        /// do not support Millisecond timeout intervals. However, the client
        /// side keep-alive packets are sent in the interval specified.
        /// </remarks>
        public void SetKeepaliveInterval(uint milliseconds)
        {
            uint seconds = (milliseconds + 999) / 1000;

            if (keepalive_interval == milliseconds) return;

            lock (_lock)
            {
                uint timer_interval = milliseconds / 2;

                keepalive_interval = milliseconds;

                if (keepalive_timer == null)
                {
                    keepalive_msg = new Keepalive(seconds, false);
                    keepalive_timer = new Timer(keepalive_callback, this, 0, timer_interval);
                }
                else
                {
                    keepalive_msg.Seconds = seconds;
                    keepalive_timer.Change(0, timer_interval);
                }
            }
        }
    }

    /// <summary>
    /// Connection base class for <see cref='System.IO.Stream' />
    /// objects.
    /// </summary>
    public abstract class StreamConnection : Connection
    {

        /// <summary>
        /// The stream.
        /// </summary>
        protected System.IO.Stream stream;

        /// <summary>
        /// Create a StreamConnection for the given stream.
        /// </summary>
        public StreamConnection(System.IO.Stream stream)
        {
            this.stream = stream;
        }
    }

    /// <summary>
    /// Class representing a OCP.1 TCP connection.
    /// </summary>
    public class TCPConnection : StreamConnection, IDisposable
    {
        TcpClient client;

        /// <summary>
        /// Creates a TCPConnection for the given <c>TcpClient</c>.
        /// </summary>
        public TCPConnection(TcpClient client) : base(client.GetStream())
        {
            this.client = client;
            this.packet_size_limit = 1400; // one MTU
            this.message_size_limit = 1400; // one MTU
            client.NoDelay = true;
        }

        /// <summary>
        /// Asynchronously connect to a device.
        /// </summary>
        /// <param name="address">The IP address.</param>
        /// <param name="port">The port.</param>
        /// <param name="timeout">Time in milliseconds until the connection attempt should
        /// time out. This value is also used as the initial keep alive interval of the connection.
        /// Defaults to 1000.</param>
        /// <returns>The established connection.</returns>
        public static async Task<TCPConnection> Connect(System.Net.IPAddress address, int port, uint timeout = 1000)
        {
            var client = new TcpClient();

            var connect_t = client.ConnectAsync(address, port);

            if (await Task.WhenAny(connect_t, Task.Delay((int)timeout)) != connect_t)
            {
                client.Close();
                client.Dispose();
                throw new TimeoutException();
            }

            try
            {
                await connect_t;
            }
            catch (Exception e)
            {
                client.Close();
                client.Dispose();
                throw e;
            }

            var connection = new TCPConnection(client);

            connection.SetKeepaliveInterval(timeout);

            return connection;
        }

        protected override async Task<byte[]> ReceiveData()
        {
            // read 32k chunks
            byte[] buffer = new byte[32 * 1024];
            int bytes = await stream.ReadAsync(buffer, 0, 32 * 1024);

            if (bytes == 0) return null;

            Array.Resize<byte>(ref buffer, bytes);

            return buffer;
        }

        protected override async Task SendData(byte[] data)
        {
            await stream.WriteAsync(data, 0, data.Length);
        }

        /// <summary>
        /// Close the connection.
        /// </summary>
        public override void Close()
        {
            client.Close();
        }

        /// <summary>
        /// Release all resources.
        /// </summary>
        public void Dispose()
        {
            Close();
        }
    }

    public class UDPConnection : Connection, IDisposable
    {
        UdpClient client;
        System.Net.IPEndPoint dst;

        /// <summary>
        /// Creates a TCPConnection for the given <c>TcpClient</c>.
        /// </summary>
        public UDPConnection(UdpClient client, System.Net.IPEndPoint dst, uint delay, uint size_limit)
        {
            this.client = client;
            this.dst = dst;
            this.send_delay = delay;
            this.packet_size_limit = size_limit;
            this.message_size_limit = size_limit;
            this.is_reliable = false;
            client.Connect(dst);
        }

        /// <summary>
        /// Asynchronously connect to a device.
        /// </summary>
        /// <param name="address">The IP address.</param>
        /// <param name="port">The port.</param>
        /// <param name="delay">The delay between packets in ms. This can be used to
        /// reduce packet loss when communicating with devices that have a known
        /// maximum packet rate. Defaults to 5.</param>
        /// <param name="size_limit">The size limit of UDP packets sent. Defaults to 256.
        /// Individual messages are combined into until this limit is reached.</param>
        /// <param name="timeout">Time in milliseconds until the connection attempt should
        /// time out. This value is also used as the initial keep alive interval of the connection.
        /// Defaults to 1000.</param>
        /// <returns>The established connection.</returns>
        public static async Task<UDPConnection> Connect(System.Net.IPAddress address, int port, uint delay = 5, uint size_limit = 256, uint timeout = 1000)
        {
            var client = new UdpClient();

            UDPConnection connection = new UDPConnection(client, new System.Net.IPEndPoint(address, port), delay, size_limit);

            await connection.WaitForKeepalive(timeout);

            connection.SetKeepaliveInterval(timeout);

            return connection;
        }

        private async Task WaitForKeepalive(uint timeout)
        {
            byte[] data = null;
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();

            var keepalive_msg = new Keepalive((timeout + 999) / 1000, false);
            PDUType[] msg = { keepalive_msg };

            // start receiving data
            var receive_t = ReceiveData();

            for (int i = 0; i < 4; i++)
            {
                SendMessage(msg);

                long elapsed = timer.ElapsedMilliseconds;

                if (elapsed > timeout)
                {
                    Close();
                    throw new TimeoutException();
                }

                int t = Math.Min((int)(timeout - elapsed), (int)(timeout / 4));

                if (await Task.WhenAny(receive_t, Task.Delay(t)) == receive_t)
                {
                    data = await receive_t;
                }
                else
                {
                    continue;
                }
            }

            if (data == null)
                throw new TimeoutException();

            PDUType[] packets = parser.Parse(data);

            if (packets.Length != 1 || !(packets[0] is Keepalive))
            {
                throw new ProtocolError("Expected Keepalive packet.");
            }

            if (parser.GetLength() != 0)
                throw new ProtocolError("Data left in buffer.");
        }

        protected override async Task<byte[]> ReceiveData()
        {
            byte[] data;

            while (true)
            {
                var res = await client.ReceiveAsync();

                if (res.RemoteEndPoint.Equals(dst))
                {
                    data = res.Buffer;
                    break;
                }
            }

            return data;
        }

        protected override async Task SendData(byte[] data)
        {
            await client.SendAsync(data, data.Length);
        }

        /// <summary>
        /// Close the connection.
        /// </summary>
        public override void Close()
        {
            client.Close();
        }

        /// <summary>
        /// Release all resources.
        /// </summary>
        public void Dispose()
        {
            Close();
        }
    }
}
