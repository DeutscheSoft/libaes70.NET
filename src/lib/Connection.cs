using System;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;

namespace DeusO.AES70 {

  public struct ConnectionStatistics
  {
    public long TxBytes;
    public long TxMessages;
    public long TxPDUs;

    public long RxBytes;
    public long RxMessages;
    public long RxPDUs;

    public void Reset()
    {
      TxBytes = 0;
      TxMessages = 0;
      TxPDUs = 0;

      RxBytes = 0;
      RxMessages = 0;
      RxPDUs = 0;
    }

    public void Add(ConnectionStatistics other)
    {
      Interlocked.Add(ref TxBytes, other.TxBytes);
      Interlocked.Add(ref TxMessages, other.TxMessages);
      Interlocked.Add(ref TxPDUs, other.TxPDUs);
      Interlocked.Add(ref RxBytes, other.RxBytes);
      Interlocked.Add(ref RxMessages, other.RxMessages);
      Interlocked.Add(ref RxPDUs, other.RxPDUs);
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

    public string Format()
    {
      return String.Format("Rx: {0} bytes, {1} messages, {2} pdus; Tx: {3} bytes, {4} messages, {5} pdus",
                           RxBytes, RxMessages, RxPDUs,
                           TxBytes, TxMessages, TxPDUs);
    }
  }

  /// <summary>
  /// Base class for representing all connection types.
  /// </summary>
  public abstract class Connection {

    /// <summary>
    /// The message parser of this connection.
    /// </summary>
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

    public ConnectionStatistics stats;

    public ConnectionStatistics GetStats()
    {
      return stats;
    }

    protected object CallbackState;
    protected MessageCallback OnMessage;
    protected CloseCallback OnClose;

    protected readonly object closeLock = new object();

    protected void OnClosed(Exception e) {
      CloseCallback cb;
      lock (closeLock)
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
      stats.Reset();

      if (OnMessage != null) {
        throw new Exception("Connection is already in non-blocking mode.");
      }

      if (state == null) state = this;

      OnMessage = onmessage;
      OnClose = onclose;
      CallbackState = state;

      BeginReceive();
    }

    protected abstract void BeginReceive();

    protected bool sending = false;
    protected readonly object senderLock = new object();

    protected abstract void Sender();

    protected void TriggerSend()
    {
      if (sending) return;

      lock (senderLock)
      {
        if (sending)
          return;

        sending = true;
      }
      Task.Run((Action)Sender);
    }

    /// <summary>
    /// Send a message.
    /// </summary>
    /// <param name="message"></param>
    public abstract void SendMessage(PDUType[] message);

    /// <summary>
    /// Send a message.
    /// </summary>
    /// <param name="message"></param>
    public void SendMessage(PDUType message) {
      PDUType[] a = { message };
      SendMessage(a);
    }

    /*
     * Keepalive handling
     */
    private Timer keepalive_timer;
    private Timer keepalive_timer_timeout;
    private Keepalive keepalive_msg;
    private long keepalive_send_interval;
    private long keepalive_timeout_interval;

    private static void keepalive_send(object state) {
      Connection con = (Connection)state;

      con.SendKeepalive();
    }

    private static void keepalive_timeout(object state) {
      Connection con = (Connection)state;

      con.KeepaliveTimeout();
    }

    /// <summary>
    /// Send a keepalive message.
    /// </summary>
    public void SendKeepalive() {
      SendMessage(keepalive_msg);
    }

    internal void KeepaliveTimeout() {
      OnClosed(new Exception("Connection timed out, no packet received during keepalive interval."));
      Close();
    }

    // this is called when a package has been received. we reset the keepalive
    // timeout
    protected void ResetKeepaliveTimeout() {
      Timer timer = keepalive_timer_timeout;

      if (timer == null) return;

      long interval;

      interval = keepalive_timeout_interval;

      timer.Change(interval, interval);
    }

    // this is called when a package has been sent. we reset the keepalive
    // timer
    protected void ResetKeepalive() {
      Timer timer = keepalive_timer;

      if (timer == null) return;

      long interval = keepalive_send_interval;

      timer.Change(interval, interval);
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
    public void SetKeepaliveInterval(uint time) {
      uint seconds = (time + 999) / 1000;
      uint milliseconds = time;

      time = seconds * 1000 * 3;

      if (keepalive_send_interval == milliseconds) return;

      if (keepalive_timer == null) {
        lock (this) {
          keepalive_send_interval = milliseconds;
          keepalive_timeout_interval = time;

          if (keepalive_timer == null) {
            keepalive_msg = new Keepalive(seconds, false);
            keepalive_timer = new Timer(keepalive_send, this, 0, keepalive_send_interval);
            keepalive_timer_timeout = new Timer(keepalive_timeout, this,
                                                keepalive_timeout_interval, keepalive_timeout_interval);
          } else {
            keepalive_msg.Seconds = seconds;
            keepalive_timer.Change(0, keepalive_send_interval);
            ResetKeepaliveTimeout();
          }
        }
      }
    }
  }

  /// <summary>
  /// Connection base class for <see cref='System.IO.Stream' />
  /// objects.
  /// </summary>
  public abstract class StreamConnection : Connection {

    /// <summary>
    /// The stream.
    /// </summary>
    protected System.IO.Stream stream;

    /// <summary>
    /// Create a StreamConnection for the given stream.
    /// </summary>
    public StreamConnection(System.IO.Stream stream) {
      this.stream = stream;
    }
  }

  /// <summary>
  /// Class representing a OCP.1 TCP connection.
  /// </summary>
  public class TCPConnection : StreamConnection, IDisposable {
    TcpClient client;

    /// <summary>
    /// The message writer of this connection.
    /// </summary>
    protected MessageWriter writer = new MessageWriter();

    /// <summary>
    /// Creates a TCPConnection for the given <c>TcpClient</c>.
    /// </summary>
    public TCPConnection(TcpClient client) : base(client.GetStream()) {
      this.client = client;
      client.NoDelay = true;
    }

    /// <summary>
    /// Asynchronously connect to a device.
    /// </summary>
    /// <param name="address">The IP address.</param>
    /// <param name="port">The port.</param>
    /// <returns>The established connection.</returns>
    public static async Task<TCPConnection> Connect(System.Net.IPAddress address, int port) {
      var client = new TcpClient();

      await client.ConnectAsync(address, port);

      return new TCPConnection(client);
    }

    protected override void BeginReceive() {
      try {
        parser.BeginReceive(client.Client, SocketFlags.None,
                            new AsyncCallback(BeginReceiveCallback),
                            this);
      } catch (Exception e) {
        // connection was closed
        OnClosed(e);
        return;
      }
    }

    static private void BeginReceiveCallback(IAsyncResult result) {
      TCPConnection con = (TCPConnection)result.AsyncState;

      con.EndReceive(result);
    }

    public void EndReceive(IAsyncResult result) {
      SocketError err;
      PDUType[] message;

      ResetKeepaliveTimeout();

      try {
        int bytes = parser.EndReceive(client.Client, result, out err);

        // the other side has closed the connection.
        if (bytes == 0)
        {
          Close();
        }
        else
        {
          stats.AddRxBytes(bytes);

          message = parser.Parse();

          while (message != null) {
            stats.AddRxMessages(1);
            stats.AddRxPDUs(message.Length);

            OnMessage(message, CallbackState);
            message = parser.Parse();
          }
        }
      } catch (Exception e) {
        // connection was closed
        OnClosed(e);
        Close();
        return;
      }

      BeginReceive();
    }

    public override void SendMessage(PDUType[] message) {
      writer.CreateMessage(message);

      stats.AddTxMessages(1);
      stats.AddTxPDUs(message.Length);

      TriggerSend();
    }

    protected override async void Sender() {
      uint written = 0;

      try {
        do {
          await Task.Delay(2);

          lock (senderLock)
          {
            if (writer.GetLength() == 0) {
              sending = false;
              break;
            }
          }
          written += await writer.WriteAsync(stream);
          ResetKeepalive();
        } while (true);
      } catch (Exception e) {
        OnClosed(e);
        return;
      }

      stats.AddTxBytes(written);
    }

    /// <summary>
    /// Close the connection.
    /// </summary>
    public override void Close() {
      client.Close();
    }

    /// <summary>
    /// Release all resources.
    /// </summary>
    public void Dispose() {
      Close();
    }
  }

  public class UDPConnection : Connection, IDisposable {
    UdpClient client;
    System.Net.IPEndPoint dst;
    uint packet_delay;
    uint packet_size_limit;

    Queue<PDUType> packets = new Queue<PDUType>();

    /// <summary>
    /// Creates a TCPConnection for the given <c>TcpClient</c>.
    /// </summary>
    public UDPConnection(UdpClient client, System.Net.IPEndPoint dst, uint delay, uint size_limit) {
      this.client = client;
      this.dst = dst;
      this.packet_delay = delay;
      this.packet_size_limit = size_limit;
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
    public static async Task<UDPConnection> Connect(System.Net.IPAddress address, int port, uint delay = 5, uint size_limit = 256, uint timeout = 1000) {
      var client = new UdpClient();

      UDPConnection connection = new UDPConnection(client, new System.Net.IPEndPoint(address, port), delay, size_limit);

      await connection.WaitForKeepalive(timeout);

      connection.SetKeepaliveInterval(timeout);

      return connection;
    }

    private async Task<byte[]> ReceiveFrom()
    {
      System.Net.Sockets.UdpReceiveResult res;
      do
      {
        res = await client.ReceiveAsync();
      }
      while (!res.RemoteEndPoint.Equals(dst));

      return res.Buffer;
    }

    private async Task WaitForKeepalive(uint timeout)
    {
      byte[] data = null;
      var timer = new System.Diagnostics.Stopwatch();
      timer.Start();

      var keepalive_msg = new Keepalive((timeout + 999) / 1000, false);
      PDUType[] msg = { keepalive_msg };

      // start receiving data
      var receive_t = ReceiveFrom();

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

    protected override void BeginReceive() {
      try {
        client.BeginReceive(new AsyncCallback(BeginReceiveCallback),
                            this);
      } catch (Exception e) {
        // connection was closed
        OnClosed(e);
        return;
      }
    }

    static private void BeginReceiveCallback(IAsyncResult result) {
      UDPConnection con = (UDPConnection)result.AsyncState;

      con.EndReceive(result);
    }

    public void EndReceive(IAsyncResult result) {
      List<PDUType[]> messages = new List<PDUType[]>();

      ResetKeepaliveTimeout();

      try {
        System.Net.IPEndPoint src = new System.Net.IPEndPoint(dst.Address, dst.Port);
        byte[] data = client.EndReceive(result, ref src);

        stats.AddRxBytes(data.Length);

        var tmp = parser.Parse(data);

        while (tmp != null) {
          stats.AddRxPDUs(tmp.Length);
          messages.Add(tmp);
          tmp = parser.Parse();
        }

        if (parser.GetLength() != 0)
          throw new ProtocolError("Garbage at end of UDP packet.");
      } catch (Exception e) {
        // connection was closed
        OnClosed(e);
        return;
      }

      BeginReceive();

      stats.AddRxMessages(messages.Count);

      foreach (var message in messages)
        OnMessage(message, CallbackState);
    }

    public override void SendMessage(PDUType[] message) {

      lock (senderLock)
      {
        for (var i = 0; i < message.Length; i++)
          packets.Enqueue(message[i]);
      }

      TriggerSend();
    }

    protected override async void Sender() {
      try {
        do {
          List<PDUType> message = new List<PDUType>();
          // use packet limit but remove message header size
          int length = (int)this.packet_size_limit - 10;

          lock (senderLock)
          {
            if (packets.Count == 0)
            {
              sending = false;
              break;
            }

            byte type;
            {
              PDUType pdu = packets.Dequeue();
              message.Add(pdu);
              type = pdu.GetPDUType();
              length -= (int)pdu.OCP1EncodedLength();
            }

            while (packets.Count > 0)
            {
              PDUType pdu = packets.Peek();
              if (pdu.GetPDUType() != type || type == PDU.KEEPALIVE) break;
              uint len = pdu.OCP1EncodedLength();

              if (len > length) break;

              length -= (int)len;
              message.Add(pdu);
              packets.Dequeue();
            }
          }

          byte[] packet = MessageWriter.EncodeMessage(message.ToArray());

          ResetKeepalive();
          await client.SendAsync(packet, packet.Length);

          stats.AddTxPDUs(message.Count);
          stats.AddTxMessages(1);
          stats.AddTxBytes(packet.Length);

          if (this.packet_delay > 0)
            await Task.Delay((int)this.packet_delay);
        } while (true);
      } catch (Exception e) {
        OnClosed(e);
        Close();
        return;
      }
    }

    /// <summary>
    /// Close the connection.
    /// </summary>
    public override void Close() {
      client.Close();
    }

    /// <summary>
    /// Release all resources.
    /// </summary>
    public void Dispose() {
      Close();
    }
  }
}
