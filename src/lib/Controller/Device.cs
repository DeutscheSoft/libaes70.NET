using DeusO.AES70;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace DeusO.AES70.Controller {
  public class Device {
    public TCPConnection connection;

    private static Random random = new Random();

    private Dictionary<uint,TaskCompletionSource<Response>>
      pending_calls = new Dictionary<uint,TaskCompletionSource<Response>>();

    private uint GetHandle(out TaskCompletionSource<Response> source) {
      uint handle;
      source = new TaskCompletionSource<Response>();

      do {
        handle = (uint)random.Next();
      } while (pending_calls.ContainsKey(handle));

      pending_calls.Add(handle, source);

      return handle;
    }

    private List<FactoryFunc> factories = new List<FactoryFunc>();

    public ObjectBase CreateObject(ushort[] ClassID, uint ObjectNumber) {

      if (ClassID != null)
        while (ClassID.Length > 0) {
          foreach (FactoryFunc factory in factories) {
            ObjectBase o = factory(ClassID, this, ObjectNumber);

            if (o != null) return o;
          }
          Array.Resize<ushort>(ref ClassID, ClassID.Length - 1);
        }

      return new ObjectBase(this, ObjectNumber);
    }

    public ObjectBase CreateObject(OcaClassIdentification id, uint ObjectNumber) {
      return CreateObject(id.ClassID, ObjectNumber);
    }

    public ObjectBase CreateObject(OcaObjectIdentification id) {
      return CreateObject(id.ClassIdentification, id.ONo);
    }

    public OcaDeviceManager DeviceManager;
    public OcaSecurityManager SecurityManager;
    public OcaFirmwareManager FirmwareManager;
    public OcaSubscriptionManager SubscriptionManager;
    public OcaPowerManager PowerManager;
    public OcaNetworkManager NetworkManager;
    public OcaMediaClockManager MediaClockManager;
    public OcaLibraryManager LibraryManager;
    public OcaAudioProcessingManager AudioProcessingManager;
    public OcaDeviceTimeManager DeviceTimeManager;
    public OcaTaskManager TaskManager;
    public OcaCodingManager CodingManager;
    public OcaDiagnosticManager DiagnosticManager;
    public OcaBlock Root;

    public Device(TCPConnection connection) {
      factories.Add(OCC.CreateObject);
      this.connection = connection;
      DeviceManager = new OcaDeviceManager(this, (uint)OcaManagerDefaultObjectNumbers.DeviceManager);
      SecurityManager = new OcaSecurityManager(this, (uint)OcaManagerDefaultObjectNumbers.SecurityManager);
      FirmwareManager = new OcaFirmwareManager(this, (uint)OcaManagerDefaultObjectNumbers.FirmwareManager);
      SubscriptionManager = new OcaSubscriptionManager(this, (uint)OcaManagerDefaultObjectNumbers.SubscriptionManager);
      PowerManager = new OcaPowerManager(this, (uint)OcaManagerDefaultObjectNumbers.PowerManager);
      NetworkManager = new OcaNetworkManager(this, (uint)OcaManagerDefaultObjectNumbers.NetworkManager);
      MediaClockManager = new OcaMediaClockManager(this, (uint)OcaManagerDefaultObjectNumbers.MediaClockManager);
      LibraryManager = new OcaLibraryManager(this, (uint)OcaManagerDefaultObjectNumbers.LibraryManager);
      AudioProcessingManager = new OcaAudioProcessingManager(this, (uint)OcaManagerDefaultObjectNumbers.AudioProcessingManager);
      DeviceTimeManager = new OcaDeviceTimeManager(this, (uint)OcaManagerDefaultObjectNumbers.DeviceTimeManager);
      TaskManager = new OcaTaskManager(this, (uint)OcaManagerDefaultObjectNumbers.TaskManager);
      CodingManager = new OcaCodingManager(this, (uint)OcaManagerDefaultObjectNumbers.CodingManager);
      DiagnosticManager = new OcaDiagnosticManager(this, (uint)OcaManagerDefaultObjectNumbers.DiagnosticManager);
      Root = new OcaBlock(this, 100);

      connection.SetNonblocking(LowHandleMessage, LowHandleClose, this);
    }

    protected static void LowHandleClose(object state) {
      Device me = (Device)state;

      me.HandleClose();
    }

    protected void HandleClose() {
      // TODO: do something.
    }

    protected static void LowHandleMessage(PDUType[] message, object state) {
      Device me = (Device)state;

      me.HandleMessage(message);
    }

    protected void HandleMessage(PDUType[] message) {
      byte type = message[0].GetPDUType();

      switch (message[0].GetPDUType()) {
      case PDU.RSP:
        {
          for (int i = 0; i < message.Length; i++) {
            Response rsp = (Response)message[i];
            TaskCompletionSource<Response> source;

            if (pending_calls.TryGetValue(rsp.handle, out source)) {
              pending_calls.Remove(rsp.handle);
              source.SetResult(rsp);
            }
          }
        }
        break;
      default:
        Console.WriteLine("Unhandled message type: {0}", type);
        break;
      }
    }

    public Task<Response> SendCommandRrq(uint target, OcaMethodID method,
                                         Parameters parameters)
    {
      TaskCompletionSource<Response> source;

      CommandRrq cmd = new CommandRrq(GetHandle(out source), target, method, parameters);

      connection.SendMessage(cmd);
      
      return source.Task;
    }

    public int NumberOfPendingCalls() {
      return pending_calls.Count;
    }

    public static async Task<Device> Connect(System.Net.IPAddress address,
                                             int port)
    {
      TCPConnection connection = await TCPConnection.Connect(address, port);

      return new Device(connection);
    }
  }
}
