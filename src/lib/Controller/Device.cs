using DeusO.AES70;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;

namespace DeusO.AES70.Controller
{

    internal class PendingCommand
    {
        public CommandRrq cmd;
        public TaskCompletionSource<Response> source = new TaskCompletionSource<Response>();
        public Stopwatch time = new Stopwatch();
        public uint retries = 0;

        public PendingCommand(CommandRrq cmd)
        {
            this.cmd = cmd;
        }
    };

    /// <summary>
    /// A remote OCA Device.
    /// </summary>
    public class Device
    {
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

        // access to both containers is protected by lock (pending_calls)
        private Dictionary<uint, PendingCommand>
          pending_calls = new Dictionary<uint, PendingCommand>();
        private Queue<PendingCommand> queued_commands = new Queue<PendingCommand>();

        private Timer retry_timer = null;
        private uint retry_interval = 0;
        private uint command_limit = 0;
        private uint retry_limit = 0;

        private void SendMoreCommands()
        {
            lock (pending_calls)
            {
                // there is no command limit, which means there is nothing
                // queued
                if (command_limit == 0) return;

                while (pending_calls.Count < command_limit && queued_commands.Count > 0)
                {
                    uint handle;
                    PendingCommand entry = queued_commands.Dequeue();

                    do
                    {
                        handle = last_id++;
                    } while (pending_calls.ContainsKey(handle));

                    entry.cmd.handle = handle;
                    entry.time.Start();
                    pending_calls.Add(handle, entry);
                    connection.SendMessage(entry.cmd);
                }
            }
        }

        private static void OnRetryCommands(object state)
        {
            Device dev = (Device)state;
            dev.RetryCommands();
        }

        private void RetryCommands()
        {
            bool send_more;
            var to_delete = new List<PendingCommand>();

            lock (pending_calls)
            {
                foreach (var k in pending_calls)
                {
                    PendingCommand entry = k.Value;

                    if (entry.time.ElapsedMilliseconds > retry_interval)
                    {
                        if (retry_limit > 0 && entry.retries >= retry_limit)
                        {
                            // timeout
                            to_delete.Add(entry);
                            connection.stats.AddTimeouts(1);
                        }
                        else
                        {
                            entry.retries++;
                            connection.stats.AddRetries(1);
                            connection.SendMessage(entry.cmd);
                            entry.time.Restart();
                        }
                    }
                }

                send_more = to_delete.Count > 0;

                foreach (PendingCommand entry in to_delete)
                {
                    pending_calls.Remove(entry.cmd.handle);
                }
            }

            foreach (PendingCommand entry in to_delete)
            {
                entry.source.SetException(new TimeoutException());
            }

            if (send_more) SendMoreCommands();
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
        public void AddFactory(FactoryFunc factory)
        {
            factories.Add(factory);
        }

        /// <summary>
        /// Remove a factory from this device.
        /// </summary>
        /// <param name="factory"></param>
        public void RemoveFactory(FactoryFunc factory)
        {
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
        public IRemoteObject CreateObject(ushort[] ClassID, uint ObjectNumber)
        {

            if (ClassID != null)
                while (ClassID.Length > 0)
                {
                    foreach (FactoryFunc factory in factories)
                    {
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
        public IRemoteObject CreateObject(OcaClassIdentification id, uint ObjectNumber)
        {
            return CreateObject(id.ClassID, ObjectNumber);
        }

        /// <summary>
        /// Create a local representation of an existing remote OCA object with given object identification.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IRemoteObject CreateObject(OcaObjectIdentification id)
        {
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
        public Device(Connection connection)
        {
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
        public Task Subscribe(OcaEvent ev, EventHandler<Parameters> handler)
        {
            ulong handle = ((ulong)ev.EventID.DefLevel << 16) |
                           ((ulong)ev.EventID.EventIndex) |
                           ((ulong)ev.EmitterONo << 32);
            bool do_subscribe = false;
            lock (_event_handlers)
            {
                EventHandler<Parameters> tmp;

                if (_event_handlers.TryGetValue(handle, out tmp))
                {
                    _event_handlers[handle] = tmp + handler;
                }
                else
                {
                    do_subscribe = true;
                    _event_handlers[handle] = handler;
                }
            }

            if (do_subscribe)
            {
                // NOTE: setting the full method to zero
                // should be legal, but some devices do not like
                // that.
                return SubscriptionManager.AddSubscription(
                    ev,
                    new OcaMethod(1, new OcaMethodID(2, 3)),
                    null,
                    OcaNotificationDeliveryMode.Reliable,
                    null);
            }
            else
            {
                return Task.Run(() => { });
            }
        }

        /// <summary>
        /// Unsubscribe from an event.
        /// </summary>
        /// <param name="ev"></param>
        /// <param name="handler"></param>
        public Task Unsubscribe(OcaEvent ev, EventHandler<Parameters> handler)
        {
            ulong handle = ((ulong)ev.EventID.DefLevel << 16) |
                           ((ulong)ev.EventID.EventIndex) |
                           ((ulong)ev.EmitterONo << 32);
            bool do_unsubscribe = false;
            lock (_event_handlers)
            {
                EventHandler<Parameters> tmp;

                if (_event_handlers.TryGetValue(handle, out tmp))
                {
                    tmp -= handler;
                    if (tmp == null)
                    {
                        do_unsubscribe = true;
                        _event_handlers.Remove(handle);
                    }
                    else
                    {
                        _event_handlers[handle] = tmp;
                    }
                }
            }

            if (do_unsubscribe)
            {
                return SubscriptionManager.RemoveSubscription(
                    ev,
                    new OcaMethod(1, new OcaMethodID(2, 3)));
            }
            else
            {
                return Task.Run(() => { });
            }
        }

        /// <summary>internal method</summary>
        protected static void LowHandleClose(object state, Exception e)
        {
            Device me = (Device)state;

            me.HandleClose(e);
        }

        /// <summary>internal method</summary>
        protected void HandleClose(Exception e)
        {
            var handler = OnClose;

            if (handler != null)
                handler(this, e);

            List<PendingCommand> tmp;

            lock (pending_calls)
            {
                // fail both the commands which are awaiting a response and
                // those which have not been sent, yet.
                tmp = new List<PendingCommand>(pending_calls.Values);
                tmp.AddRange(queued_commands);
                pending_calls.Clear();
                queued_commands.Clear();
                if (retry_timer != null)
                {
                    retry_timer.Dispose();
                    retry_timer = null;
                }
            }

            foreach (PendingCommand entry in tmp)
            {
                entry.source.SetException(e);
            }
        }

        /// <summary>internal method</summary>
        protected static void LowHandleMessage(PDUType[] message, object state)
        {
            if (message.Length == 0) return;

            Device me = (Device)state;

            me.HandleMessage(message);
        }

        /// <summary>internal method</summary>
        protected void HandleMessage(PDUType[] message)
        {
            byte type = message[0].GetPDUType();

            switch (type)
            {
                case PDU.RSP:
                    {
                        for (int i = 0; i < message.Length; i++)
                        {
                            Response rsp = (Response)message[i];
                            PendingCommand entry = null;

                            lock (pending_calls)
                            {
                                if (pending_calls.TryGetValue(rsp.handle, out entry))
                                {
                                    pending_calls.Remove(rsp.handle);
                                }
                            }

                            if (entry != null)
                                entry.source.SetResult(rsp);
                        }

                        SendMoreCommands();
                    }
                    break;
                case PDU.NTF:
                    {
                        for (int i = 0; i < message.Length; i++)
                        {
                            Notification ntf = (Notification)message[i];
                            OcaEvent ev = ntf.Event;
                            ulong handle = ((ulong)ev.EventID.DefLevel << 16) |
                                           ((ulong)ev.EventID.EventIndex) |
                                           ((ulong)ev.EmitterONo << 32);

                            EventHandler<Parameters> handler = null;

                            lock (_event_handlers)
                            {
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
            PendingCommand entry = new PendingCommand(new CommandRrq(0, target, method, parameters));

            lock (pending_calls)
            {
                if (command_limit > 0 && pending_calls.Count >= command_limit)
                {
                    queued_commands.Enqueue(entry);
                    return entry.source.Task;
                }
                else
                {
                    uint handle;
                    do
                    {
                        handle = last_id++;
                    } while (pending_calls.ContainsKey(handle));
                    entry.cmd.handle = handle;
                    pending_calls.Add(handle, entry);
                }
            }

            entry.time.Start();
            connection.SendMessage(entry.cmd);

            return entry.source.Task;
        }

        /// <summary>
        /// Number of OCA method calls which are still waiting for a response.
        /// </summary>
        /// <returns></returns>
        public int NumberOfPendingCalls()
        {
            return pending_calls.Count;
        }

        /// <summary>
        /// The tree of all control objects. This tree starts at the <see cref="Root" /> block and does
        /// not contain any of the manager objects.
        /// </summary>
        public Task<ObjectTree> GetAllObjects()
        {
            return Root.GetAllChildren();
        }

        /// <summary>
        /// Connect to a remote device using TCP.
        /// </summary>
        /// <param name="address">The IP address.</param>
        /// <param name="port">The port.</param>
        /// <param name="timeout">Time in milliseconds until the connection attempt should
        /// time out. This value is also used as the initial keep alive interval of the connection.
        /// Defaults to 1000.</param>
        /// <returns></returns>
        public static Task<Device> Connect(System.Net.IPAddress address, int port, uint timeout = 1000)
        {
            return ConnectTCP(address, port, timeout);
        }

        /// <summary>
        /// Connect to a remote device using TCP.
        /// </summary>
        /// <param name="address">The IP address.</param>
        /// <param name="port">The port.</param>
        /// <param name="timeout">Time in milliseconds until the connection attempt should
        /// time out. This value is also used as the initial keep alive interval of the connection.
        /// Defaults to 1000.</param>
        /// <returns></returns>
        public static async Task<Device> ConnectTCP(System.Net.IPAddress address,
                                                 int port, uint timeout = 1000)
        {
            TCPConnection connection = await TCPConnection.Connect(address, port, timeout);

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
        /// <param name="size_limit">The size limit of UDP packets sent. Defaults to 256.
        /// Individual messages are combined into until this limit is reached.</param>
        /// <param name="timeout">Time in milliseconds until the connection attempt should
        /// time out. This value is also used as the initial keep alive interval of the connection.
        /// Defaults to 1000.</param>
        /// <returns></returns>
        public static async Task<Device> ConnectUDP(System.Net.IPAddress address, int port, uint delay = 5,
                                                    uint size_limit = 256, uint timeout = 1000)
        {
            UDPConnection connection = await UDPConnection.Connect(address, port, delay, size_limit, timeout);

            return new Device(connection);
        }


        /// <summary>
        /// Sets the keepalive interval in milliseconds.
        /// </summary>
        public void SetKeepaliveInterval(uint time)
        {
            connection.SetKeepaliveInterval(time);
        }

        /// <summary>
        /// Closes the connection to this device.
        /// </summary>
        public void Close()
        {
            connection.Close();
        }

        /// Number of commands which are currently awaiting responses from the
        /// remote device.
        public int PendingCommands
        {
            get
            {
                return pending_calls.Count;
            }
        }

        /// Number of commands which are currently waiting to be sent to the remote
        /// device.
        public int QueuedCommands
        {
            get
            {
                return queued_commands.Count;
            }
        }

        /// <summary>
        /// Enable all commands to be automatically retried after a given amount of
        /// time. This also necessarily requires a maximum number of commands the be
        /// in flight in parallel.
        /// If automatic retry is active, all command will fail with a
        /// TimoutException after retry_limit * retry_interval unless a Response
        /// has been received.
        /// <param name="retry_interval">Number of milliseconds after which a
        /// command should be retried.</param>
        /// <param name="command_limit">Maximum number of commands which may be
        /// pending a response at the same time.</param>
        /// <param name="retry_limit">Maximum number of retries per command.</param>
        /// </summary>
        public void EnableRetry(uint retry_interval = 200, uint command_limit = 10, uint retry_limit = 3)
        {
            if (retry_interval == 0)
                throw new ArgumentException("retry_interval must be positive.");

            if (command_limit == 0)
                throw new ArgumentException("command_limit must be positive.");

            lock (pending_calls)
            {
                this.retry_interval = retry_interval;
                this.command_limit = command_limit;
                this.retry_limit = retry_limit;

                if (this.retry_timer != null)
                    this.retry_timer.Dispose();

                // check twice per interval, but never use a period of zero
                // since that would disable periodic signaling
                this.retry_timer = new Timer(OnRetryCommands, this, 0, Math.Max(1, retry_interval / 2));
            }
        }
    }
}
