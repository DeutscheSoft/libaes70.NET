using System;
using System.Threading.Tasks;
using System.Net.Sockets;

namespace DeusO.AES70 {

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

  public class TCPConnection : StreamConnection,IDisposable {
    TcpClient client;

    public TCPConnection(TcpClient client) : base(client.GetStream()) {
      this.client = client;
    }
    
    public static async Task<TCPConnection> Connect(System.Net.IPAddress address, int port) {
      var client = new TcpClient();

      await client.ConnectAsync(address, port);

      return new TCPConnection(client);
    }

    public void Dispose() {
      client.Dispose();
    }

    public delegate void MessageCallback(PDUType[] message, object state);
    public delegate void CloseCallback(object state);

    private object CallbackState;
    private MessageCallback OnMessage;
    private CloseCallback OnClose;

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
      Console.WriteLine("BeginReceive started");
      parser.BeginReceive(client.Client, SocketFlags.None,
                          new AsyncCallback(BeginReceiveCallback),
                          this);
    }

    static private void BeginReceiveCallback(IAsyncResult result) {
      TCPConnection con = (TCPConnection)result.AsyncState;

      Console.WriteLine("BeginReceive done");

      con.EndReceive(result);
    }

    private void EndReceive(IAsyncResult result) {
      SocketError err;
      PDUType[] message = parser.EndReceive(client.Client, result, out err);

      while (message != null) {
        Console.WriteLine("Received message {0}", message);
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
      } catch (ObjectDisposedException e) {
        OnClose(CallbackState);
        throw;
      }

      Console.WriteLine("Sender done. {0} data in buffer.", writer.GetLength());
    }

    public void SendMessage(PDUType[] message) {
      writer.CreateMessage(message);

      lock (senderLock)
      {
        if (sending)
          return;

        sending = true;
      }
      Console.WriteLine("Starting sender.");
      Task.Run(Sender);
    }

    public void SendMessage(PDUType message) {
      PDUType[] a = { message };
      SendMessage(a);
    }

  }
}
