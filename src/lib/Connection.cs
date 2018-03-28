using System;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Threading;

namespace DeusO.AES70 {

  /// <summary>
  /// Base class for representing all connection types.
  /// </summary>
  public abstract class Connection {

    /// <summary>
    /// The message parser of this connection.
    /// </summary>
    protected MessageParser parser = new MessageParser();

    /// <summary>
    /// The message writer of this connection.
    /// </summary>
    protected MessageWriter writer = new MessageWriter();

    /// <summary>
    /// Read a message.
    /// </summary>
    public abstract Task<PDUType[]> ReadAsync();

    /// <summary>
    /// Write a message. Does not write it to the
    /// stream until <see cref='FlushAsync' /> is called.
    /// </summary>
    public abstract void WriteMessage(PDUType[] a);

    /// <summary>
    /// Write data to the stream.
    /// </summary>
    public abstract Task<uint> FlushAsync();

    /// <summary>
    /// Write a message.
    /// </summary>
    public Task WriteAsync(PDUType[] a) {
      WriteMessage(a);
      return FlushAsync();
    }

    /// <summary>
    /// Write a message.
    /// </summary>
    public Task WriteAsync(PDUType pdu) {
      PDUType[] message = { pdu };

      return WriteAsync(message);
    }
  }

  /// <summary>
  /// Connection base class for <see cref='System.IO.Stream' />
  /// objects.
  /// </summary>
  public class StreamConnection : Connection {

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

    /// <summary>
    /// Read a message.
    /// </summary>
    public override Task<PDUType[]> ReadAsync() {
      return parser.ReadAsync(stream);
    }

    /// <summary>
    /// Write a message. Does not write it to the
    /// stream until <see cref='FlushAsync' /> is called.
    /// </summary>
    public override void WriteMessage(PDUType[] a) {
      writer.CreateMessage(a);
    }

    /// <summary>
    /// Write data to the stream.
    /// </summary>
    public override Task<uint> FlushAsync() {
      return writer.WriteAsync(stream);
    }
  }

  /// <summary>
  /// Class representing a OCP.1 TCP connection.
  /// </summary>
  public class TCPConnection : StreamConnection, IDisposable {
    TcpClient client;

    /// <summary>
    /// Creates a TCPConnection for the given <c>TcpClient</c>.
    /// </summary>
    public TCPConnection(TcpClient client) : base(client.GetStream()) {
      this.client = client;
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

    /// <summary>
    /// Message callback will be called when a message arrives on this connection.
    /// </summary>
    public delegate void MessageCallback(PDUType[] message, object state);

    /// <summary>
    /// Close callback will be called when the connection was closed.
    /// </summary>
    public delegate void CloseCallback(object state, Exception e);

    private object CallbackState;
    private MessageCallback OnMessage;
    private CloseCallback OnClose;

    private readonly object closeLock = new object();

    private void OnClosed(Exception e) {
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
      if (OnMessage != null) {
        throw new Exception("Connection is already in non-blocking mode.");
      }

      if (state == null) state = this;

      OnMessage = onmessage;
      OnClose = onclose;
      CallbackState = state;

      BeginReceive();
    }

    // keepalive timers and other stuff.
    private Timer keepalive_timer;
    private Timer keepalive_timer_timeout;
    private Keepalive keepalive_msg;
    private long keepalive_send_interval;
    private long keepalive_timeout_interval;

    private static void keepalive_send(object state) {
      TCPConnection con = (TCPConnection)state;

      con.SendKeepalive();
    }

    private static void keepalive_timeout(object state) {
      TCPConnection con = (TCPConnection)state;

      con.KeepaliveTimeout();
    }

    /// <summary>
    /// Send a keepalive message.
    /// </summary>
    public void SendKeepalive() {
      SendMessage(keepalive_msg);
    }

    internal void KeepaliveTimeout() {
      OnClosed(new Exception("Timeout."));
      Close();
    }

    // this is called when a package has been received. we reset the keepalive
    // timeout
    private void ResetKeepaliveTimeout() {
      Timer timer = keepalive_timer_timeout;

      if (timer == null) return;

      long interval;

      interval = keepalive_timeout_interval;

      timer.Change(interval, interval);
    }

    // this is called when a package has been sent. we reset the keepalive
    // timer
    private void ResetKeepalive() {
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

    private void BeginReceive() {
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

    private void EndReceive(IAsyncResult result) {
      SocketError err;
      PDUType[] message;

      try {
        message = parser.EndReceive(client.Client, result, out err);
      } catch (Exception e) {
        // connection was closed
        OnClosed(e);
        return;
      }

      ResetKeepaliveTimeout();

      while (message != null) {
        OnMessage(message, CallbackState);
        message = parser.Parse();
      }

      // FIXME: handle err, maybe we are closed.

      BeginReceive();
    }

    private bool sending = false;
    private readonly object senderLock = new object();

    private async void Sender() {
      uint written = 0;

      try {
        do {
          lock (senderLock)
          {
            if (writer.GetLength() == 0) {
              sending = false;
              break;
            }
          }
          written += await writer.WriteAsync(stream);
        } while (true);
      } catch (Exception e) {
        OnClosed(e);
        return;
      }
    }

    /// <summary>
    /// Send a message.
    /// </summary>
    /// <param name="message"></param>
    public void SendMessage(PDUType[] message) {
      writer.CreateMessage(message);

      ResetKeepalive();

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
    public void SendMessage(PDUType message) {
      PDUType[] a = { message };
      SendMessage(a);
    }

    /// <summary>
    /// Close the connection.
    /// </summary>
    public void Close() {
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
