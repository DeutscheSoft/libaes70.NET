using DeusO.AES70;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace DeusO.AES70.Controller {
  /// <summary>
  /// A remote OCA Device.
  /// </summary>
  public class Device {
    /// <summary>
    ///  The Connection.
    /// </summary>
    public Connection connection;

    /// <summary>
    /// This flag is internally used to disable the use of
    /// GetMembersRecursive on devices which do not support
    /// it.
    /// </summary>
    public bool supports_get_members_recursive = true;

    private uint last_id = 0;

    private Dictionary<uint,TaskCompletionSource<Response>>
      pending_calls = new Dictionary<uint,TaskCompletionSource<Response>>();

    /// <summary>internal method</summary>
    private uint GetHandle(out TaskCompletionSource<Response> source) {
      uint handle;
      source = new TaskCompletionSource<Response>();

      lock (pending_calls) {
        do {
          handle = last_id++;
        } while (pending_calls.ContainsKey(handle));

        pending_calls.Add(handle, source);
      }

      return handle;
    }

    /// <summary>
    /// This event triggers when the connection to the remote device has been closed.
    /// </summary>
    public event EventHandler<Exception> OnClose;

    private List<FactoryFunc> factories = new List<FactoryFunc>();
    
    /// <summary>
    /// Add a factory for this device. This allows adding support for custom OCA classes.
    /// </summary>
    /// <param name="factory"></param>
    public void AddFactory(FactoryFunc factory) {
      factories.Add(factory);
    }

    /// <summary>
    /// Remove a factory from this device.
    /// </summary>
    /// <param name="factory"></param>
    public void RemoveFactory(FactoryFunc factory) {
      factories.Remove(factory);
    }

    /// <summary>
    ///  Create a local representation of an existing remote OCA object with given object number.
    /// </summary>
    /// <remarks>
    /// If no perfect match for the class id can be found by any of the registered object factories,
    /// an instance of the best matching sub class will be returned.
    /// By default the standard <see cref="OCC.CreateObject(ushort[], Device, uint)">OCC factory</see> is added using <see cref="AddFactory(FactoryFunc)"/>. 
    /// </remarks>
    /// <param name="ClassID">The class id of the object.</param>
    /// <param name="ObjectNumber">The object number.</param>
    /// <returns></returns>
    public IRemoteObject CreateObject(ushort[] ClassID, uint ObjectNumber) {

      if (ClassID != null)
        while (ClassID.Length > 0) {
          foreach (FactoryFunc factory in factories) {
            IRemoteObject o = factory(ClassID, this, ObjectNumber);

            if (o != null) return o;
          }
          Array.Resize<ushort>(ref ClassID, ClassID.Length - 1);
        }

      return null;
    }

    /// <summary>
    /// Create a local representation of an existing remote OCA object with given object number.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ObjectNumber"></param>
    /// <returns></returns>
    public IRemoteObject CreateObject(OcaClassIdentification id, uint ObjectNumber) {
      return CreateObject(id.ClassID, ObjectNumber);
    }

    /// <summary>
    /// Create a local representation of an existing remote OCA object with given object identification.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public IRemoteObject CreateObject(OcaObjectIdentification id) {
      return CreateObject(id.ClassIdentification, id.ONo);
    }

    /// <summary>
    /// The device manager.
    /// </summary>
    public OcaDeviceManager DeviceManager;

    /// <summary>
    /// The security manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaSecurityManager SecurityManager;

    /// <summary>
    /// The firmware manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaFirmwareManager FirmwareManager;

    /// <summary>
    /// The subscription manager. The methods in this manager are called internally when
    /// adding event handlers to objects in this device.
    /// </summary>
    public OcaSubscriptionManager SubscriptionManager;

    /// <summary>
    /// The power manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaPowerManager PowerManager;

    /// <summary>
    /// The network manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaNetworkManager NetworkManager;

    /// <summary>
    /// The media clock manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaMediaClockManager MediaClockManager;

    /// <summary>
    /// The library manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaLibraryManager LibraryManager;
    
    /// <summary>
    /// The audio processing manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaAudioProcessingManager AudioProcessingManager;

    /// <summary>
    /// The device time manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaDeviceTimeManager DeviceTimeManager;

    /// <summary>
    /// The task manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaTaskManager TaskManager;

    /// <summary>
    /// The coding manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaCodingManager CodingManager;

    /// <summary>
    /// The diagnostics manager.
    /// This object may not exist in the device.
    /// To test if it is, call <see cref='OcaRootBase.Exists' />
    /// </summary>
    public OcaDiagnosticManager DiagnosticManager;
    
    /// <summary>
    /// The device root block. All control objects inside of a device are contained
    /// inside of this object.
    /// </summary>
    public OcaBlock Root;
    
    /// <summary>
    /// Creates from a given tcp connection object.
    /// </summary>
    /// <param name="connection"></param>
    public Device(Connection connection) {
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

    private readonly Dictionary<ulong, EventHandler<Parameters>> _event_handlers = new Dictionary<ulong, EventHandler<Parameters>>();

    /// <summary>
    /// Subscribe to an event.
    /// </summary>
    /// <param name="ev"></param>
    /// <param name="handler"></param>
    public Task Subscribe(OcaEvent ev, EventHandler<Parameters> handler) {
      ulong handle = ((ulong)ev.EventID.DefLevel << 16) | 
                     ((ulong)ev.EventID.EventIndex) |
                     ((ulong)ev.EmitterONo << 32);
      bool do_subscribe = false;
      lock(_event_handlers)
      {
        EventHandler<Parameters> tmp;

        if (_event_handlers.TryGetValue(handle, out tmp)) {
          _event_handlers[handle] = tmp + handler;
        } else {
          do_subscribe = true;
          _event_handlers[handle] = handler;
        }
      }

      if (do_subscribe) {
        // NOTE: setting the full method to zero
        // should be legal, but some devices do not like
        // that.
        return SubscriptionManager.AddSubscription(
            ev,
            new OcaMethod(1, new OcaMethodID(2, 3)),
            null,
            OcaNotificationDeliveryMode.Reliable,
            null);
      } else {
        return Task.Run(() => { });
      }
    }
    
    /// <summary>
    /// Unsubscribe from an event.
    /// </summary>
    /// <param name="ev"></param>
    /// <param name="handler"></param>
    public Task Unsubscribe(OcaEvent ev, EventHandler<Parameters> handler) {
      ulong handle = ((ulong)ev.EventID.DefLevel << 16) | 
                     ((ulong)ev.EventID.EventIndex) |
                     ((ulong)ev.EmitterONo << 32);
      bool do_unsubscribe = false;
      lock(_event_handlers)
      {
        EventHandler<Parameters> tmp;

        if (_event_handlers.TryGetValue(handle, out tmp)) {
          tmp -= handler;
          if (tmp == null) {
            do_unsubscribe = true;
            _event_handlers.Remove(handle);
          } else {
            _event_handlers[handle] = tmp;
          }
        }
      }

      if (do_unsubscribe) {
        return SubscriptionManager.RemoveSubscription(
            ev,
            new OcaMethod(1, new OcaMethodID(2, 3)));
      } else {
        return Task.Run(() => { });
      }
    }

    /// <summary>internal method</summary>
    protected static void LowHandleClose(object state, Exception e) {
      Device me = (Device)state;

      me.HandleClose(e);
    }

    /// <summary>internal method</summary>
    protected void HandleClose(Exception e) {
      var handler = OnClose;

      if (handler != null)
        handler(this, e);

      Dictionary<uint,TaskCompletionSource<Response>> tmp;

      lock (pending_calls) {
        tmp = new Dictionary<uint,TaskCompletionSource<Response>>(pending_calls);
        pending_calls.Clear();
      }

      foreach (var k in tmp) {
        k.Value.SetException(e);
      }
    }

    /// <summary>internal method</summary>
    protected static void LowHandleMessage(PDUType[] message, object state) {
      if (message.Length == 0) return;

      Device me = (Device)state;

      me.HandleMessage(message);
    }

    /// <summary>internal method</summary>
    protected void HandleMessage(PDUType[] message) {
      byte type = message[0].GetPDUType();

      switch (type) {
      case PDU.RSP:
        {
          for (int i = 0; i < message.Length; i++) {
            Response rsp = (Response)message[i];
            TaskCompletionSource<Response> source = null;

            lock (pending_calls)
            {
              if (pending_calls.TryGetValue(rsp.handle, out source)) {
                pending_calls.Remove(rsp.handle);
              }
            }

            if (source != null)
              source.SetResult(rsp);
          }
        }
        break;
      case PDU.NTF:
        {
          for (int i = 0; i < message.Length; i++) {
            Notification ntf = (Notification)message[i];
            OcaEvent ev = ntf.Event;
            ulong handle = ((ulong)ev.EventID.DefLevel << 16) | 
                           ((ulong)ev.EventID.EventIndex) |
                           ((ulong)ev.EmitterONo << 32);

            EventHandler<Parameters> handler = null;

            lock (_event_handlers) {
              _event_handlers.TryGetValue(handle, out handler);
            }
            if (handler != null)
              handler(this, ntf.parameters);
          }
        }
        break;
      case PDU.KEEPALIVE:
        break;
      default:
        //Console.WriteLine("Unexpected message type: {0}", type);
        break;
      }
    }
    
    /// <summary>
    /// Send a command with response required. In most cases this should not be used directly,
    /// but instead the corresponding method call inside of the control classes.
    /// </summary>
    /// <param name="target">The target object.</param>
    /// <param name="method">The method to call.</param>
    /// <param name="parameters">The encoded parameters.</param>
    /// <returns>The response.</returns>
    public Task<Response> SendCommandRrq(uint target, OcaMethodID method,
                                         Parameters parameters)
    {
      TaskCompletionSource<Response> source;

      CommandRrq cmd = new CommandRrq(GetHandle(out source), target, method, parameters);

      connection.SendMessage(cmd);
      
      return source.Task;
    }
    
    /// <summary>
    /// Number of OCA method calls which are still waiting for a response.
    /// </summary>
    /// <returns></returns>
    public int NumberOfPendingCalls() {
      return pending_calls.Count;
    }

    /// <summary>
    /// The tree of all control objects. This tree starts at the <see cref="Root" /> block and does
    /// not contain any of the manager objects.
    /// </summary>
    public Task<ObjectTree> GetAllObjects() {
      return Root.GetAllChildren();
    }

    /// <summary>
    /// Connect to a remote device using TCP.
    /// </summary>
    /// <param name="address">The IP address.</param>
    /// <param name="port">The port.</param>
    /// <returns></returns>
    public static Task<Device> Connect(System.Net.IPAddress address, int port)
    {
      return ConnectTCP(address, port);
    }

    /// <summary>
    /// Connect to a remote device using TCP.
    /// </summary>
    /// <param name="address">The IP address.</param>
    /// <param name="port">The port.</param>
    /// <returns></returns>
    public static async Task<Device> ConnectTCP(System.Net.IPAddress address,
                                             int port)
    {
      TCPConnection connection = await TCPConnection.Connect(address, port);

      return new Device(connection);
    }

    /// <summary>
    /// Connect to a remote device using UDP.
    /// </summary>
    /// <param name="address">The IP address.</param>
    /// <param name="port">The port.</param>
    /// <param name="delay">The delay between packets in ms. This can be used to
    /// reduce packet loss when communicating with devices that have a known
    /// maximum packet rate. Defaults to 5.</param>
    /// <returns></returns>
    public static async Task<Device> ConnectUDP(System.Net.IPAddress address, int port, uint delay = 5)
    {
      UDPConnection connection = await UDPConnection.Connect(address, port, delay);

      return new Device(connection);
    }


    /// <summary>
    /// Sets the keepalive interval in milliseconds.
    /// </summary>
    public void SetKeepaliveInterval(uint time) {
      connection.SetKeepaliveInterval(time);
    }

    /// <summary>
    /// Closes the connection to this device.
    /// </summary>
    public void Close() {
      connection.Close();
    }
  }
}
