using System;
using System.Threading.Tasks;
using System.Net.Sockets;

namespace DeusO.AES70 {

  /// <summary>
  /// Base class for representing all connection types.
  /// </summary>
  public abstract class Connection {
    protected MessageParser parser = new MessageParser();
    protected MessageWriter writer = new MessageWriter();

    public abstract Task<PDUType[]> ReadAsync();
    public abstract void WriteMessage(PDUType[] a);
    public abstract Task<uint> FlushAsync();

    public Task WriteAsync(PDUType[] a) {
      WriteMessage(a);
      return FlushAsync();
    }

    public Task WriteAsync(PDUType pdu) {
      PDUType[] message = { pdu };

      return WriteAsync(message);
    }
  }

  public class StreamConnection : Connection {
    protected System.IO.Stream stream;

    public StreamConnection(System.IO.Stream stream) {
      this.stream = stream;
    }

    public override Task<PDUType[]> ReadAsync() {
      return parser.ReadAsync(stream);
    }

    public override void WriteMessage(PDUType[] a) {
      writer.CreateMessage(a);
    }

    public override Task<uint> FlushAsync() {
      return writer.WriteAsync(stream);
    }
  }

  /// <summary>
  /// Class representing a OCP.1 TCP connection.
  /// </summary>
  public class TCPConnection : StreamConnection {
    TcpClient client;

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

    public delegate void MessageCallback(PDUType[] message, object state);
    public delegate void CloseCallback(object state);

    private object CallbackState;
    private MessageCallback OnMessage;
    private CloseCallback OnClose;

    /// <summary>
    /// Starts handling incoming messages on this connection asynchronously.
    /// </summary>
    /// <param name="onmessage">The function to be called for each incoming message.</param>
    /// <param name="onclose">The function to be called when the connection is closed.</param>
    /// <param name="state"></param>
    public void SetNonblocking(MessageCallback onmessage,
                               CloseCallback onclose,
                               object state)
    {
      if (OnMessage != null) {
        throw new Exception("Connection is already in non-blocking mode.");
      }

      OnMessage = onmessage;
      OnClose = onclose;
      CallbackState = state;

      BeginReceive();
    }

    private void BeginReceive() {
      parser.BeginReceive(client.Client, SocketFlags.None,
                          new AsyncCallback(BeginReceiveCallback),
                          this);
    }

    static private void BeginReceiveCallback(IAsyncResult result) {
      TCPConnection con = (TCPConnection)result.AsyncState;

      con.EndReceive(result);
    }

    private void EndReceive(IAsyncResult result) {
      SocketError err;
      PDUType[] message = parser.EndReceive(client.Client, result, out err);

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
          written += await writer.WriteAsync(client.GetStream());
        } while (true);
      } catch (ObjectDisposedException) {
        OnClose(CallbackState);
        return;
      }
    }

    /// <summary>
    /// Send a message.
    /// </summary>
    /// <param name="message"></param>
    public void SendMessage(PDUType[] message) {
      writer.CreateMessage(message);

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

  }
}
