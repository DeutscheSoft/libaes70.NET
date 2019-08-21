/*
 * This file has been generated. Please do not modify
 * it directly.
 *
 * Copyright 2017-2018 DeusO GmbH
 */

using System;
using System.ComponentModel;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using DeusO.AES70;

namespace DeusO.AES70.Controller {
  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaRoot" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaRootProperties" />.
  /// </summary>
  public class OcaRootPropertiesBase : ObjectPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property will be
    /// overridden by each descendant class, in order to specify that class's
    /// ClassID.
    /// </summary>
    public static readonly System.UInt16[] ClassID = { 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property will be
    /// overridden by each descendant class, in order to specify that class's
    /// ClassVersion.
    /// </summary>
    public static readonly System.UInt16 ClassVersion = 2;

    private System.Boolean? _Lockable;

    private event EventHandler<System.Boolean> _LockableChanged;
    private void OnLockableChanged(System.Boolean v) {
      _Lockable = v;
      OnPropertyChanged("Lockable");
      var handler = _LockableChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Lockable changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLockable" /> to update
    /// the value of Lockable once.
    /// </remarks>
    public event EventHandler<System.Boolean> LockableChanged
    {
      add {
        lock (EventLock) {
          _LockableChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LockableChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Lockable" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLockableChanged" />.
    /// </remarks>
    public async Task FetchLockable() {
      object tmp = await ((OcaRootBase)o).TryGetLockable();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnLockableChanged(ret);
    }

    /// <summary>
    /// Read-only property that indicates whether the object is lockable or
    /// non-lockable. The property value must be set during construction of
    /// the object.
    /// </summary>
    public System.Boolean? Lockable {
      get {
        return _Lockable;
      }
    }

    private System.String _Role;

    private event EventHandler<System.String> _RoleChanged;
    private void OnRoleChanged(System.String v) {
      _Role = v;
      OnPropertyChanged("Role");
      var handler = _RoleChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Role changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchRole" /> to update
    /// the value of Role once.
    /// </remarks>
    public event EventHandler<System.String> RoleChanged
    {
      add {
        lock (EventLock) {
          _RoleChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _RoleChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Role" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnRoleChanged" />.
    /// </remarks>
    public async Task FetchRole() {
      object tmp = await ((OcaRootBase)o).TryGetRole();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnRoleChanged(ret);
    }

    /// <summary>
    /// Read-only text property that describes object's role in the device.
    /// Particularly useful for workers, e.g. "Input 1 Gain".
    /// </summary>
    public System.String Role {
      get {
        return _Role;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 1) return;
      if (ID.DefLevel < 1)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 4) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLockableChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnRoleChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Lockable" />, <see cref="Role" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Lockable"))
        ret.Add(FetchLockable());
      if (blacklist == null || !blacklist.Contains("Role"))
        ret.Add(FetchRole());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Lockable", Lockable);
      ret.Add("Role", Role);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaRootPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaRoot" /> object. This
  /// is usually created by calling <see cref="OcaRoot.FetchProperties" />.
  /// </summary>
  public class OcaRootProperties : OcaRootPropertiesBase, IRemoteProperties<OcaRoot>
  {
    /// <summary>
    /// Returns the <see cref="OcaRoot" /> object this properties object represents.
    /// </summary>
    public OcaRoot GetObject() {
      return (OcaRoot)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaRootProperties(OcaRoot o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaWorker" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaWorkerProperties" />.
  /// </summary>
  public class OcaWorkerPropertiesBase : OcaRootPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Boolean? _Enabled;

    private event EventHandler<System.Boolean> _EnabledChanged;
    private void OnEnabledChanged(System.Boolean v) {
      _Enabled = v;
      OnPropertyChanged("Enabled");
      var handler = _EnabledChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Enabled changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchEnabled" /> to update
    /// the value of Enabled once.
    /// </remarks>
    public event EventHandler<System.Boolean> EnabledChanged
    {
      add {
        lock (EventLock) {
          _EnabledChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _EnabledChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Enabled" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnEnabledChanged" />.
    /// </remarks>
    public async Task FetchEnabled() {
      object tmp = await ((OcaWorkerBase)o).TryGetEnabled();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnEnabledChanged(ret);
    }

    /// <summary>
    /// Read/write property that indicates whether the worker object is
    /// enabled in the device. If an object is disabled it cannot be used by
    /// the application. Note that the behavior of a disabled object depends
    /// on the object itself (e.g. a disabled chime generator is silent, a
    /// disabled equalizer is flat, etc.).
    /// </summary>
    public System.Boolean? Enabled {
      get {
        return _Enabled;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaWorkerBase)o).SetEnabled(value.Value));
      }
    }

    private OcaPort[] _Ports;

    private event EventHandler<OcaPort[]> _PortsChanged;
    private void OnPortsChanged(OcaPort[] v) {
      _Ports = v;
      OnPropertyChanged("Ports");
      var handler = _PortsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Ports changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPorts" /> to update
    /// the value of Ports once.
    /// </remarks>
    public event EventHandler<OcaPort[]> PortsChanged
    {
      add {
        lock (EventLock) {
          _PortsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PortsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Ports" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPortsChanged" />.
    /// </remarks>
    public async Task FetchPorts() {
      object tmp = await ((OcaWorkerBase)o).TryGetPorts();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPort[])tmp;
      OnPortsChanged(ret);
    }

    /// <summary>
    /// The list of (input and output) OCA ports the worker object has. Note
    /// that a worker object can have no ports (in which case the list is
    /// empty).
    /// </summary>
    public OcaPort[] Ports {
      get {
        return _Ports;
      }
    }

    private System.String _Label;

    private event EventHandler<System.String> _LabelChanged;
    private void OnLabelChanged(System.String v) {
      _Label = v;
      OnPropertyChanged("Label");
      var handler = _LabelChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Label changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLabel" /> to update
    /// the value of Label once.
    /// </remarks>
    public event EventHandler<System.String> LabelChanged
    {
      add {
        lock (EventLock) {
          _LabelChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LabelChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Label" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLabelChanged" />.
    /// </remarks>
    public async Task FetchLabel() {
      object tmp = await ((OcaWorkerBase)o).TryGetLabel();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnLabelChanged(ret);
    }

    /// <summary>
    /// Specific label of the worker. Can be used to provide human readable
    /// information about the worker. The label can be get and set over the
    /// network.
    /// </summary>
    public System.String Label {
      get {
        return _Label;
      }
      set {
        HandleAsyncError(((OcaWorkerBase)o).SetLabel(value));
      }
    }

    private System.UInt32? _Owner;

    private event EventHandler<System.UInt32> _OwnerChanged;
    private void OnOwnerChanged(System.UInt32 v) {
      _Owner = v;
      OnPropertyChanged("Owner");
      var handler = _OwnerChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Owner changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOwner" /> to update
    /// the value of Owner once.
    /// </remarks>
    public event EventHandler<System.UInt32> OwnerChanged
    {
      add {
        lock (EventLock) {
          _OwnerChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OwnerChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Owner" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOwnerChanged" />.
    /// </remarks>
    public async Task FetchOwner() {
      object tmp = await ((OcaWorkerBase)o).TryGetOwner();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnOwnerChanged(ret);
    }

    /// <summary>
    /// Object number of block that contains this worker.
    /// </summary>
    public System.UInt32? Owner {
      get {
        return _Owner;
      }
    }

    private System.Single? _Latency;

    private event EventHandler<System.Single> _LatencyChanged;
    private void OnLatencyChanged(System.Single v) {
      _Latency = v;
      OnPropertyChanged("Latency");
      var handler = _LatencyChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Latency changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLatency" /> to update
    /// the value of Latency once.
    /// </remarks>
    public event EventHandler<System.Single> LatencyChanged
    {
      add {
        lock (EventLock) {
          _LatencyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LatencyChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Latency" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLatencyChanged" />.
    /// </remarks>
    public async Task FetchLatency() {
      object tmp = await ((OcaWorkerBase)o).TryGetLatency();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Single)tmp;
      OnLatencyChanged(ret);
    }

    /// <summary>
    /// Processing latency of this object. Optional. Readonly or readwrite,
    /// depending on implementation.
    /// </summary>
    public System.Single? Latency {
      get {
        return _Latency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaWorkerBase)o).SetLatency(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 2) return;
      if (ID.DefLevel < 2)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnEnabledChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaPort[] tmp;
        OCP1.DecoderArray<OcaPort>(OcaPort.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPortsChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLabelChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOwnerChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLatencyChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Enabled" />, <see cref="Ports" />, <see cref="Label" />, <see cref="Owner" />, <see cref="Latency" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Enabled"))
        ret.Add(FetchEnabled());
      if (blacklist == null || !blacklist.Contains("Ports"))
        ret.Add(FetchPorts());
      if (blacklist == null || !blacklist.Contains("Label"))
        ret.Add(FetchLabel());
      if (blacklist == null || !blacklist.Contains("Owner"))
        ret.Add(FetchOwner());
      if (blacklist == null || !blacklist.Contains("Latency"))
        ret.Add(FetchLatency());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Enabled", Enabled);
      ret.Add("Ports", Ports);
      ret.Add("Label", Label);
      ret.Add("Owner", Owner);
      ret.Add("Latency", Latency);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaWorkerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaWorker" /> object. This
  /// is usually created by calling <see cref="OcaWorker.FetchProperties" />.
  /// </summary>
  public class OcaWorkerProperties : OcaWorkerPropertiesBase, IRemoteProperties<OcaWorker>
  {
    /// <summary>
    /// Returns the <see cref="OcaWorker" /> object this properties object represents.
    /// </summary>
    public OcaWorker GetObject() {
      return (OcaWorker)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaWorkerProperties(OcaWorker o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaMute" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaMuteProperties" />.
  /// </summary>
  public class OcaMutePropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaMuteState? _State;

    private event EventHandler<OcaMuteState> _StateChanged;
    private void OnStateChanged(OcaMuteState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaMuteState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaMuteBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMuteState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// Current state of the mute.
    /// </summary>
    public OcaMuteState? State {
      get {
        return _State;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMuteBase)o).SetState(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaMuteState tmp;
        EncodersOcaMuteState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="State" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("State", State);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMutePropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaMute" /> object. This
  /// is usually created by calling <see cref="OcaMute.FetchProperties" />.
  /// </summary>
  public class OcaMuteProperties : OcaMutePropertiesBase, IRemoteProperties<OcaMute>
  {
    /// <summary>
    /// Returns the <see cref="OcaMute" /> object this properties object represents.
    /// </summary>
    public OcaMute GetObject() {
      return (OcaMute)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMuteProperties(OcaMute o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaPolarity" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaPolarityProperties" />.
  /// </summary>
  public class OcaPolarityPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 3 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaPolarityState? _State;

    private event EventHandler<OcaPolarityState> _StateChanged;
    private void OnStateChanged(OcaPolarityState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaPolarityState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaPolarityBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPolarityState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// Current state of the inverter - {noninverted, inverted].
    /// </summary>
    public OcaPolarityState? State {
      get {
        return _State;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaPolarityBase)o).SetState(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaPolarityState tmp;
        EncodersOcaPolarityState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="State" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("State", State);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPolarityPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaPolarity" /> object. This
  /// is usually created by calling <see cref="OcaPolarity.FetchProperties" />.
  /// </summary>
  public class OcaPolarityProperties : OcaPolarityPropertiesBase, IRemoteProperties<OcaPolarity>
  {
    /// <summary>
    /// Returns the <see cref="OcaPolarity" /> object this properties object represents.
    /// </summary>
    public OcaPolarity GetObject() {
      return (OcaPolarity)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPolarityProperties(OcaPolarity o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSwitch" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSwitchProperties" />.
  /// </summary>
  public class OcaSwitchPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 4 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt16? _Position;

    /// <summary>Minimum value of <see cref="Position" /></summary>
    public System.UInt16? MinPosition;

    /// <summary>Maximum value of <see cref="Position" /></summary>
    public System.UInt16? MaxPosition;

    private event EventHandler<System.UInt16> _PositionChanged;
    private void OnPositionChanged(System.UInt16 v) {
      _Position = v;
      OnPropertyChanged("Position");
      var handler = _PositionChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Position changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPosition" /> to update
    /// the value of Position once.
    /// </remarks>
    public event EventHandler<System.UInt16> PositionChanged
    {
      add {
        lock (EventLock) {
          _PositionChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PositionChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Position" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPositionChanged" />.
    /// </remarks>
    public async Task FetchPosition() {
      object tmp = await ((OcaSwitchBase)o).TryGetPosition();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt16, System.UInt16, System.UInt16>)tmp;

      OnPositionChanged(ret.Item1);
      if (ret.Count > 1)
        MinPosition = ret.Item2;
      if (ret.Count > 2)
        MaxPosition = ret.Item3;
    }

    /// <summary>
    /// The current position of the switch. Positions shall be numbered from
    /// minPosition to (including) maxPosition. If the object does not return
    /// the optional parameters minPosition and maxPosition in its GetPosition
    /// method the positions shall be numbered from 1 to n.
    /// </summary>
    public System.UInt16? Position {
      get {
        return _Position;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSwitchBase)o).SetPosition(value.Value));
      }
    }

    private System.String[] _PositionNames;

    private event EventHandler<System.String[]> _PositionNamesChanged;
    private void OnPositionNamesChanged(System.String[] v) {
      _PositionNames = v;
      OnPropertyChanged("PositionNames");
      var handler = _PositionNamesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when PositionNames changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPositionNames" /> to update
    /// the value of PositionNames once.
    /// </remarks>
    public event EventHandler<System.String[]> PositionNamesChanged
    {
      add {
        lock (EventLock) {
          _PositionNamesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PositionNamesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="PositionNames" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPositionNamesChanged" />.
    /// </remarks>
    public async Task FetchPositionNames() {
      object tmp = await ((OcaSwitchBase)o).TryGetPositionNames();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String[])tmp;
      OnPositionNamesChanged(ret);
    }

    /// <summary>
    /// Vector of switch position names. Supplied by controller.
    /// </summary>
    public System.String[] PositionNames {
      get {
        return _PositionNames;
      }
      set {
        HandleAsyncError(((OcaSwitchBase)o).SetPositionNames(value));
      }
    }

    private System.Boolean[] _PositionEnableds;

    private event EventHandler<System.Boolean[]> _PositionEnabledsChanged;
    private void OnPositionEnabledsChanged(System.Boolean[] v) {
      _PositionEnableds = v;
      OnPropertyChanged("PositionEnableds");
      var handler = _PositionEnabledsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when PositionEnableds changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPositionEnableds" /> to update
    /// the value of PositionEnableds once.
    /// </remarks>
    public event EventHandler<System.Boolean[]> PositionEnabledsChanged
    {
      add {
        lock (EventLock) {
          _PositionEnabledsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PositionEnabledsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="PositionEnableds" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPositionEnabledsChanged" />.
    /// </remarks>
    public async Task FetchPositionEnableds() {
      object tmp = await ((OcaSwitchBase)o).TryGetPositionEnableds();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean[])tmp;
      OnPositionEnabledsChanged(ret);
    }

    /// <summary>
    /// Vector of booleans which enable or disable corresponding switch
    /// positions. Default values are a construction parameter. The usual
    /// default value is True.
    /// </summary>
    public System.Boolean[] PositionEnableds {
      get {
        return _PositionEnableds;
      }
      set {
        HandleAsyncError(((OcaSwitchBase)o).SetPositionEnableds(value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPositionChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.String[] tmp;
        OCP1.DecoderArray<System.String>(OCP1.DecodeString)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPositionNamesChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Boolean[] tmp;
        OCP1.DecoderArray<System.Boolean>(OCP1.DecodeBoolean)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPositionEnabledsChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Position" />, <see cref="PositionNames" />, <see cref="PositionEnableds" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Position"))
        ret.Add(FetchPosition());
      if (blacklist == null || !blacklist.Contains("PositionNames"))
        ret.Add(FetchPositionNames());
      if (blacklist == null || !blacklist.Contains("PositionEnableds"))
        ret.Add(FetchPositionEnableds());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Position", Position);
      ret.Add("PositionNames", PositionNames);
      ret.Add("PositionEnableds", PositionEnableds);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSwitchPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSwitch" /> object. This
  /// is usually created by calling <see cref="OcaSwitch.FetchProperties" />.
  /// </summary>
  public class OcaSwitchProperties : OcaSwitchPropertiesBase, IRemoteProperties<OcaSwitch>
  {
    /// <summary>
    /// Returns the <see cref="OcaSwitch" /> object this properties object represents.
    /// </summary>
    public OcaSwitch GetObject() {
      return (OcaSwitch)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSwitchProperties(OcaSwitch o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaGain" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaGainProperties" />.
  /// </summary>
  public class OcaGainPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 5 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Gain;

    /// <summary>Minimum value of <see cref="Gain" /></summary>
    public System.Single? MinGain;

    /// <summary>Maximum value of <see cref="Gain" /></summary>
    public System.Single? MaxGain;

    private event EventHandler<System.Single> _GainChanged;
    private void OnGainChanged(System.Single v) {
      _Gain = v;
      OnPropertyChanged("Gain");
      var handler = _GainChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Gain changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchGain" /> to update
    /// the value of Gain once.
    /// </remarks>
    public event EventHandler<System.Single> GainChanged
    {
      add {
        lock (EventLock) {
          _GainChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _GainChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Gain" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnGainChanged" />.
    /// </remarks>
    public async Task FetchGain() {
      object tmp = await ((OcaGainBase)o).TryGetGain();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnGainChanged(ret.Item1);
      if (ret.Count > 1)
        MinGain = ret.Item2;
      if (ret.Count > 2)
        MaxGain = ret.Item3;
    }

    /// <summary>
    /// Gain in dB.
    /// </summary>
    public System.Single? Gain {
      get {
        return _Gain;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaGainBase)o).SetGain(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnGainChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Gain" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Gain"))
        ret.Add(FetchGain());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Gain", Gain);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaGainPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaGain" /> object. This
  /// is usually created by calling <see cref="OcaGain.FetchProperties" />.
  /// </summary>
  public class OcaGainProperties : OcaGainPropertiesBase, IRemoteProperties<OcaGain>
  {
    /// <summary>
    /// Returns the <see cref="OcaGain" /> object this properties object represents.
    /// </summary>
    public OcaGain GetObject() {
      return (OcaGain)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaGainProperties(OcaGain o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaPanBalance" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaPanBalanceProperties" />.
  /// </summary>
  public class OcaPanBalancePropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 6 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Position;

    /// <summary>Minimum value of <see cref="Position" /></summary>
    public System.Single? MinPosition;

    /// <summary>Maximum value of <see cref="Position" /></summary>
    public System.Single? MaxPosition;

    private event EventHandler<System.Single> _PositionChanged;
    private void OnPositionChanged(System.Single v) {
      _Position = v;
      OnPropertyChanged("Position");
      var handler = _PositionChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Position changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPosition" /> to update
    /// the value of Position once.
    /// </remarks>
    public event EventHandler<System.Single> PositionChanged
    {
      add {
        lock (EventLock) {
          _PositionChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PositionChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Position" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPositionChanged" />.
    /// </remarks>
    public async Task FetchPosition() {
      object tmp = await ((OcaPanBalanceBase)o).TryGetPosition();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnPositionChanged(ret.Item1);
      if (ret.Count > 1)
        MinPosition = ret.Item2;
      if (ret.Count > 2)
        MaxPosition = ret.Item3;
    }

    /// <summary>
    /// Pan position. Range = -1.0 to +1.0. -1.0 is 100% left, +1.0 is 100%
    /// right.
    /// </summary>
    public System.Single? Position {
      get {
        return _Position;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaPanBalanceBase)o).SetPosition(value.Value));
      }
    }

    private System.Single? _MidpointGain;

    /// <summary>Minimum value of <see cref="MidpointGain" /></summary>
    public System.Single? MinMidpointGain;

    /// <summary>Maximum value of <see cref="MidpointGain" /></summary>
    public System.Single? MaxMidpointGain;

    private event EventHandler<System.Single> _MidpointGainChanged;
    private void OnMidpointGainChanged(System.Single v) {
      _MidpointGain = v;
      OnPropertyChanged("MidpointGain");
      var handler = _MidpointGainChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MidpointGain changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMidpointGain" /> to update
    /// the value of MidpointGain once.
    /// </remarks>
    public event EventHandler<System.Single> MidpointGainChanged
    {
      add {
        lock (EventLock) {
          _MidpointGainChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MidpointGainChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MidpointGain" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMidpointGainChanged" />.
    /// </remarks>
    public async Task FetchMidpointGain() {
      object tmp = await ((OcaPanBalanceBase)o).TryGetMidpointGain();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnMidpointGainChanged(ret.Item1);
      if (ret.Count > 1)
        MinMidpointGain = ret.Item2;
      if (ret.Count > 2)
        MaxMidpointGain = ret.Item3;
    }

    /// <summary>
    /// Midpoint gain. Normally, max=0dB, min=-6dB. May be readonly for
    /// pan/balance objects with fixed midpoint gains.
    /// </summary>
    public System.Single? MidpointGain {
      get {
        return _MidpointGain;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaPanBalanceBase)o).SetMidpointGain(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPositionChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMidpointGainChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Position" />, <see cref="MidpointGain" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Position"))
        ret.Add(FetchPosition());
      if (blacklist == null || !blacklist.Contains("MidpointGain"))
        ret.Add(FetchMidpointGain());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Position", Position);
      ret.Add("MidpointGain", MidpointGain);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPanBalancePropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaPanBalance" /> object. This
  /// is usually created by calling <see cref="OcaPanBalance.FetchProperties" />.
  /// </summary>
  public class OcaPanBalanceProperties : OcaPanBalancePropertiesBase, IRemoteProperties<OcaPanBalance>
  {
    /// <summary>
    /// Returns the <see cref="OcaPanBalance" /> object this properties object represents.
    /// </summary>
    public OcaPanBalance GetObject() {
      return (OcaPanBalance)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPanBalanceProperties(OcaPanBalance o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDelay" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDelayProperties" />.
  /// </summary>
  public class OcaDelayPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 7 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _DelayTime;

    /// <summary>Minimum value of <see cref="DelayTime" /></summary>
    public System.Single? MinDelayTime;

    /// <summary>Maximum value of <see cref="DelayTime" /></summary>
    public System.Single? MaxDelayTime;

    private event EventHandler<System.Single> _DelayTimeChanged;
    private void OnDelayTimeChanged(System.Single v) {
      _DelayTime = v;
      OnPropertyChanged("DelayTime");
      var handler = _DelayTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DelayTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDelayTime" /> to update
    /// the value of DelayTime once.
    /// </remarks>
    public event EventHandler<System.Single> DelayTimeChanged
    {
      add {
        lock (EventLock) {
          _DelayTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DelayTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DelayTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDelayTimeChanged" />.
    /// </remarks>
    public async Task FetchDelayTime() {
      object tmp = await ((OcaDelayBase)o).TryGetDelayTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnDelayTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinDelayTime = ret.Item2;
      if (ret.Count > 2)
        MaxDelayTime = ret.Item3;
    }

    /// <summary>
    /// Delay in seconds.
    /// </summary>
    public System.Single? DelayTime {
      get {
        return _DelayTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDelayBase)o).SetDelayTime(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDelayTimeChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="DelayTime" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("DelayTime"))
        ret.Add(FetchDelayTime());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("DelayTime", DelayTime);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDelayPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDelay" /> object. This
  /// is usually created by calling <see cref="OcaDelay.FetchProperties" />.
  /// </summary>
  public class OcaDelayProperties : OcaDelayPropertiesBase, IRemoteProperties<OcaDelay>
  {
    /// <summary>
    /// Returns the <see cref="OcaDelay" /> object this properties object represents.
    /// </summary>
    public OcaDelay GetObject() {
      return (OcaDelay)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDelayProperties(OcaDelay o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDelayExtended" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDelayExtendedProperties" />.
  /// </summary>
  public class OcaDelayExtendedPropertiesBase : OcaDelayPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 7, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaDelayValue? _DelayValue;

    /// <summary>Minimum value of <see cref="DelayValue" /></summary>
    public OcaDelayValue? MinDelayValue;

    /// <summary>Maximum value of <see cref="DelayValue" /></summary>
    public OcaDelayValue? MaxDelayValue;

    private event EventHandler<OcaDelayValue> _DelayValueChanged;
    private void OnDelayValueChanged(OcaDelayValue v) {
      _DelayValue = v;
      OnPropertyChanged("DelayValue");
      var handler = _DelayValueChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DelayValue changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDelayValue" /> to update
    /// the value of DelayValue once.
    /// </remarks>
    public event EventHandler<OcaDelayValue> DelayValueChanged
    {
      add {
        lock (EventLock) {
          _DelayValueChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DelayValueChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DelayValue" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDelayValueChanged" />.
    /// </remarks>
    public async Task FetchDelayValue() {
      object tmp = await ((OcaDelayExtendedBase)o).TryGetDelayValue();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<OcaDelayValue, OcaDelayValue, OcaDelayValue>)tmp;

      OnDelayValueChanged(ret.Item1);
      if (ret.Count > 1)
        MinDelayValue = ret.Item2;
      if (ret.Count > 2)
        MaxDelayValue = ret.Item3;
    }

    /// <summary>
    /// Delay value.
    /// </summary>
    public OcaDelayValue? DelayValue {
      get {
        return _DelayValue;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDelayExtendedBase)o).SetDelayValue(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaDelayValue tmp;
        OcaDelayValue.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDelayValueChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="DelayValue" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("DelayValue"))
        ret.Add(FetchDelayValue());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("DelayValue", DelayValue);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDelayExtendedPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDelayExtended" /> object. This
  /// is usually created by calling <see cref="OcaDelayExtended.FetchProperties" />.
  /// </summary>
  public class OcaDelayExtendedProperties : OcaDelayExtendedPropertiesBase, IRemoteProperties<OcaDelayExtended>
  {
    /// <summary>
    /// Returns the <see cref="OcaDelayExtended" /> object this properties object represents.
    /// </summary>
    public OcaDelayExtended GetObject() {
      return (OcaDelayExtended)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDelayExtendedProperties(OcaDelayExtended o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFrequencyActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFrequencyActuatorProperties" />.
  /// </summary>
  public class OcaFrequencyActuatorPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 8 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Frequency;

    /// <summary>Minimum value of <see cref="Frequency" /></summary>
    public System.Single? MinFrequency;

    /// <summary>Maximum value of <see cref="Frequency" /></summary>
    public System.Single? MaxFrequency;

    private event EventHandler<System.Single> _FrequencyChanged;
    private void OnFrequencyChanged(System.Single v) {
      _Frequency = v;
      OnPropertyChanged("Frequency");
      var handler = _FrequencyChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Frequency changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchFrequency" /> to update
    /// the value of Frequency once.
    /// </remarks>
    public event EventHandler<System.Single> FrequencyChanged
    {
      add {
        lock (EventLock) {
          _FrequencyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _FrequencyChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Frequency" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnFrequencyChanged" />.
    /// </remarks>
    public async Task FetchFrequency() {
      object tmp = await ((OcaFrequencyActuatorBase)o).TryGetFrequency();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnFrequencyChanged(ret.Item1);
      if (ret.Count > 1)
        MinFrequency = ret.Item2;
      if (ret.Count > 2)
        MaxFrequency = ret.Item3;
    }

    /// <summary>
    /// Frequency in Hertz.
    /// </summary>
    public System.Single? Frequency {
      get {
        return _Frequency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFrequencyActuatorBase)o).SetFrequency(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnFrequencyChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Frequency" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Frequency"))
        ret.Add(FetchFrequency());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Frequency", Frequency);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFrequencyActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFrequencyActuator" /> object. This
  /// is usually created by calling <see cref="OcaFrequencyActuator.FetchProperties" />.
  /// </summary>
  public class OcaFrequencyActuatorProperties : OcaFrequencyActuatorPropertiesBase, IRemoteProperties<OcaFrequencyActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaFrequencyActuator" /> object this properties object represents.
    /// </summary>
    public OcaFrequencyActuator GetObject() {
      return (OcaFrequencyActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFrequencyActuatorProperties(OcaFrequencyActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFilterClassical" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFilterClassicalProperties" />.
  /// </summary>
  public class OcaFilterClassicalPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 9 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Frequency;

    /// <summary>Minimum value of <see cref="Frequency" /></summary>
    public System.Single? MinFrequency;

    /// <summary>Maximum value of <see cref="Frequency" /></summary>
    public System.Single? MaxFrequency;

    private event EventHandler<System.Single> _FrequencyChanged;
    private void OnFrequencyChanged(System.Single v) {
      _Frequency = v;
      OnPropertyChanged("Frequency");
      var handler = _FrequencyChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Frequency changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchFrequency" /> to update
    /// the value of Frequency once.
    /// </remarks>
    public event EventHandler<System.Single> FrequencyChanged
    {
      add {
        lock (EventLock) {
          _FrequencyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _FrequencyChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Frequency" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnFrequencyChanged" />.
    /// </remarks>
    public async Task FetchFrequency() {
      object tmp = await ((OcaFilterClassicalBase)o).TryGetFrequency();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnFrequencyChanged(ret.Item1);
      if (ret.Count > 1)
        MinFrequency = ret.Item2;
      if (ret.Count > 2)
        MaxFrequency = ret.Item3;
    }

    /// <summary>
    /// The frequency of the filter.
    /// </summary>
    public System.Single? Frequency {
      get {
        return _Frequency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterClassicalBase)o).SetFrequency(value.Value));
      }
    }

    private OcaFilterPassband? _Passband;

    private event EventHandler<OcaFilterPassband> _PassbandChanged;
    private void OnPassbandChanged(OcaFilterPassband v) {
      _Passband = v;
      OnPropertyChanged("Passband");
      var handler = _PassbandChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Passband changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPassband" /> to update
    /// the value of Passband once.
    /// </remarks>
    public event EventHandler<OcaFilterPassband> PassbandChanged
    {
      add {
        lock (EventLock) {
          _PassbandChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PassbandChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Passband" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPassbandChanged" />.
    /// </remarks>
    public async Task FetchPassband() {
      object tmp = await ((OcaFilterClassicalBase)o).TryGetPassband();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaFilterPassband)tmp;
      OnPassbandChanged(ret);
    }

    /// <summary>
    /// Lowpass, highpass, bandpass, bandreject
    /// </summary>
    public OcaFilterPassband? Passband {
      get {
        return _Passband;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterClassicalBase)o).SetPassband(value.Value));
      }
    }

    private OcaClassicalFilterShape? _Shape;

    private event EventHandler<OcaClassicalFilterShape> _ShapeChanged;
    private void OnShapeChanged(OcaClassicalFilterShape v) {
      _Shape = v;
      OnPropertyChanged("Shape");
      var handler = _ShapeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Shape changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchShape" /> to update
    /// the value of Shape once.
    /// </remarks>
    public event EventHandler<OcaClassicalFilterShape> ShapeChanged
    {
      add {
        lock (EventLock) {
          _ShapeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ShapeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Shape" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnShapeChanged" />.
    /// </remarks>
    public async Task FetchShape() {
      object tmp = await ((OcaFilterClassicalBase)o).TryGetShape();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaClassicalFilterShape)tmp;
      OnShapeChanged(ret);
    }

    /// <summary>
    /// Shape family - Butterworth, Bessell, etc.
    /// </summary>
    public OcaClassicalFilterShape? Shape {
      get {
        return _Shape;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterClassicalBase)o).SetShape(value.Value));
      }
    }

    private System.UInt16? _Order;

    /// <summary>Minimum value of <see cref="Order" /></summary>
    public System.UInt16? MinOrder;

    /// <summary>Maximum value of <see cref="Order" /></summary>
    public System.UInt16? MaxOrder;

    private event EventHandler<System.UInt16> _OrderChanged;
    private void OnOrderChanged(System.UInt16 v) {
      _Order = v;
      OnPropertyChanged("Order");
      var handler = _OrderChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Order changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOrder" /> to update
    /// the value of Order once.
    /// </remarks>
    public event EventHandler<System.UInt16> OrderChanged
    {
      add {
        lock (EventLock) {
          _OrderChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OrderChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Order" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOrderChanged" />.
    /// </remarks>
    public async Task FetchOrder() {
      object tmp = await ((OcaFilterClassicalBase)o).TryGetOrder();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt16, System.UInt16, System.UInt16>)tmp;

      OnOrderChanged(ret.Item1);
      if (ret.Count > 1)
        MinOrder = ret.Item2;
      if (ret.Count > 2)
        MaxOrder = ret.Item3;
    }

    /// <summary>
    /// Filter order
    /// </summary>
    public System.UInt16? Order {
      get {
        return _Order;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterClassicalBase)o).SetOrder(value.Value));
      }
    }

    private System.Single? _Parameter;

    /// <summary>Minimum value of <see cref="Parameter" /></summary>
    public System.Single? MinParameter;

    /// <summary>Maximum value of <see cref="Parameter" /></summary>
    public System.Single? MaxParameter;

    private event EventHandler<System.Single> _ParameterChanged;
    private void OnParameterChanged(System.Single v) {
      _Parameter = v;
      OnPropertyChanged("Parameter");
      var handler = _ParameterChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Parameter changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchParameter" /> to update
    /// the value of Parameter once.
    /// </remarks>
    public event EventHandler<System.Single> ParameterChanged
    {
      add {
        lock (EventLock) {
          _ParameterChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ParameterChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Parameter" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnParameterChanged" />.
    /// </remarks>
    public async Task FetchParameter() {
      object tmp = await ((OcaFilterClassicalBase)o).TryGetParameter();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnParameterChanged(ret.Item1);
      if (ret.Count > 1)
        MinParameter = ret.Item2;
      if (ret.Count > 2)
        MaxParameter = ret.Item3;
    }

    /// <summary>
    /// Ripple or other filter parameter, depending on shape. Not used by some
    /// shapes.
    /// </summary>
    public System.Single? Parameter {
      get {
        return _Parameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterClassicalBase)o).SetParameter(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnFrequencyChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaFilterPassband tmp;
        EncodersOcaFilterPassband.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPassbandChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaClassicalFilterShape tmp;
        EncodersOcaClassicalFilterShape.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnShapeChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOrderChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnParameterChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Frequency" />, <see cref="Passband" />, <see cref="Shape" />, <see cref="Order" />, <see cref="Parameter" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Frequency"))
        ret.Add(FetchFrequency());
      if (blacklist == null || !blacklist.Contains("Passband"))
        ret.Add(FetchPassband());
      if (blacklist == null || !blacklist.Contains("Shape"))
        ret.Add(FetchShape());
      if (blacklist == null || !blacklist.Contains("Order"))
        ret.Add(FetchOrder());
      if (blacklist == null || !blacklist.Contains("Parameter"))
        ret.Add(FetchParameter());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Frequency", Frequency);
      ret.Add("Passband", Passband);
      ret.Add("Shape", Shape);
      ret.Add("Order", Order);
      ret.Add("Parameter", Parameter);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterClassicalPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFilterClassical" /> object. This
  /// is usually created by calling <see cref="OcaFilterClassical.FetchProperties" />.
  /// </summary>
  public class OcaFilterClassicalProperties : OcaFilterClassicalPropertiesBase, IRemoteProperties<OcaFilterClassical>
  {
    /// <summary>
    /// Returns the <see cref="OcaFilterClassical" /> object this properties object represents.
    /// </summary>
    public OcaFilterClassical GetObject() {
      return (OcaFilterClassical)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterClassicalProperties(OcaFilterClassical o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFilterParametric" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFilterParametricProperties" />.
  /// </summary>
  public class OcaFilterParametricPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 10 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Frequency;

    /// <summary>Minimum value of <see cref="Frequency" /></summary>
    public System.Single? MinFrequency;

    /// <summary>Maximum value of <see cref="Frequency" /></summary>
    public System.Single? MaxFrequency;

    private event EventHandler<System.Single> _FrequencyChanged;
    private void OnFrequencyChanged(System.Single v) {
      _Frequency = v;
      OnPropertyChanged("Frequency");
      var handler = _FrequencyChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Frequency changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchFrequency" /> to update
    /// the value of Frequency once.
    /// </remarks>
    public event EventHandler<System.Single> FrequencyChanged
    {
      add {
        lock (EventLock) {
          _FrequencyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _FrequencyChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Frequency" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnFrequencyChanged" />.
    /// </remarks>
    public async Task FetchFrequency() {
      object tmp = await ((OcaFilterParametricBase)o).TryGetFrequency();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnFrequencyChanged(ret.Item1);
      if (ret.Count > 1)
        MinFrequency = ret.Item2;
      if (ret.Count > 2)
        MaxFrequency = ret.Item3;
    }

    /// <summary>
    /// The frequency setpoint of the parametric filter.
    /// </summary>
    public System.Single? Frequency {
      get {
        return _Frequency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterParametricBase)o).SetFrequency(value.Value));
      }
    }

    private OcaParametricEQShape? _Shape;

    private event EventHandler<OcaParametricEQShape> _ShapeChanged;
    private void OnShapeChanged(OcaParametricEQShape v) {
      _Shape = v;
      OnPropertyChanged("Shape");
      var handler = _ShapeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Shape changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchShape" /> to update
    /// the value of Shape once.
    /// </remarks>
    public event EventHandler<OcaParametricEQShape> ShapeChanged
    {
      add {
        lock (EventLock) {
          _ShapeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ShapeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Shape" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnShapeChanged" />.
    /// </remarks>
    public async Task FetchShape() {
      object tmp = await ((OcaFilterParametricBase)o).TryGetShape();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaParametricEQShape)tmp;
      OnShapeChanged(ret);
    }

    /// <summary>
    /// The shape of the parametric filter - peak, shelf, etc.
    /// </summary>
    public OcaParametricEQShape? Shape {
      get {
        return _Shape;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterParametricBase)o).SetShape(value.Value));
      }
    }

    private System.Single? _WidthParameter;

    /// <summary>Minimum value of <see cref="WidthParameter" /></summary>
    public System.Single? MinWidthParameter;

    /// <summary>Maximum value of <see cref="WidthParameter" /></summary>
    public System.Single? MaxWidthParameter;

    private event EventHandler<System.Single> _WidthParameterChanged;
    private void OnWidthParameterChanged(System.Single v) {
      _WidthParameter = v;
      OnPropertyChanged("WidthParameter");
      var handler = _WidthParameterChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when WidthParameter changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchWidthParameter" /> to update
    /// the value of WidthParameter once.
    /// </remarks>
    public event EventHandler<System.Single> WidthParameterChanged
    {
      add {
        lock (EventLock) {
          _WidthParameterChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _WidthParameterChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="WidthParameter" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnWidthParameterChanged" />.
    /// </remarks>
    public async Task FetchWidthParameter() {
      object tmp = await ((OcaFilterParametricBase)o).TryGetWidthParameter();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnWidthParameterChanged(ret.Item1);
      if (ret.Count > 1)
        MinWidthParameter = ret.Item2;
      if (ret.Count > 2)
        MaxWidthParameter = ret.Item3;
    }

    /// <summary>
    /// Width parameter. For normal parametric implementations, this is the Q
    /// of the filter.
    /// </summary>
    public System.Single? WidthParameter {
      get {
        return _WidthParameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterParametricBase)o).SetWidthParameter(value.Value));
      }
    }

    private System.Single? _InbandGain;

    /// <summary>Minimum value of <see cref="InbandGain" /></summary>
    public System.Single? MinInbandGain;

    /// <summary>Maximum value of <see cref="InbandGain" /></summary>
    public System.Single? MaxInbandGain;

    private event EventHandler<System.Single> _InbandGainChanged;
    private void OnInbandGainChanged(System.Single v) {
      _InbandGain = v;
      OnPropertyChanged("InbandGain");
      var handler = _InbandGainChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when InbandGain changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchInbandGain" /> to update
    /// the value of InbandGain once.
    /// </remarks>
    public event EventHandler<System.Single> InbandGainChanged
    {
      add {
        lock (EventLock) {
          _InbandGainChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _InbandGainChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="InbandGain" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnInbandGainChanged" />.
    /// </remarks>
    public async Task FetchInbandGain() {
      object tmp = await ((OcaFilterParametricBase)o).TryGetInbandGain();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnInbandGainChanged(ret.Item1);
      if (ret.Count > 1)
        MinInbandGain = ret.Item2;
      if (ret.Count > 2)
        MaxInbandGain = ret.Item3;
    }

    /// <summary>
    /// In-band gain of the parametric filter.
    /// </summary>
    public System.Single? InbandGain {
      get {
        return _InbandGain;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterParametricBase)o).SetInbandGain(value.Value));
      }
    }

    private System.Single? _ShapeParameter;

    /// <summary>Minimum value of <see cref="ShapeParameter" /></summary>
    public System.Single? MinShapeParameter;

    /// <summary>Maximum value of <see cref="ShapeParameter" /></summary>
    public System.Single? MaxShapeParameter;

    private event EventHandler<System.Single> _ShapeParameterChanged;
    private void OnShapeParameterChanged(System.Single v) {
      _ShapeParameter = v;
      OnPropertyChanged("ShapeParameter");
      var handler = _ShapeParameterChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ShapeParameter changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchShapeParameter" /> to update
    /// the value of ShapeParameter once.
    /// </remarks>
    public event EventHandler<System.Single> ShapeParameterChanged
    {
      add {
        lock (EventLock) {
          _ShapeParameterChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ShapeParameterChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ShapeParameter" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnShapeParameterChanged" />.
    /// </remarks>
    public async Task FetchShapeParameter() {
      object tmp = await ((OcaFilterParametricBase)o).TryGetShapeParameter();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnShapeParameterChanged(ret.Item1);
      if (ret.Count > 1)
        MinShapeParameter = ret.Item2;
      if (ret.Count > 2)
        MaxShapeParameter = ret.Item3;
    }

    /// <summary>
    /// Width parameter. For certain filter types, this parameter may be used
    /// to represent extra information about the shape of the transfer
    /// function.
    /// </summary>
    public System.Single? ShapeParameter {
      get {
        return _ShapeParameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterParametricBase)o).SetShapeParameter(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnFrequencyChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaParametricEQShape tmp;
        EncodersOcaParametricEQShape.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnShapeChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnWidthParameterChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnInbandGainChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnShapeParameterChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Frequency" />, <see cref="Shape" />, <see cref="WidthParameter" />, <see cref="InbandGain" />, <see cref="ShapeParameter" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Frequency"))
        ret.Add(FetchFrequency());
      if (blacklist == null || !blacklist.Contains("Shape"))
        ret.Add(FetchShape());
      if (blacklist == null || !blacklist.Contains("WidthParameter"))
        ret.Add(FetchWidthParameter());
      if (blacklist == null || !blacklist.Contains("InbandGain"))
        ret.Add(FetchInbandGain());
      if (blacklist == null || !blacklist.Contains("ShapeParameter"))
        ret.Add(FetchShapeParameter());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Frequency", Frequency);
      ret.Add("Shape", Shape);
      ret.Add("WidthParameter", WidthParameter);
      ret.Add("InbandGain", InbandGain);
      ret.Add("ShapeParameter", ShapeParameter);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterParametricPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFilterParametric" /> object. This
  /// is usually created by calling <see cref="OcaFilterParametric.FetchProperties" />.
  /// </summary>
  public class OcaFilterParametricProperties : OcaFilterParametricPropertiesBase, IRemoteProperties<OcaFilterParametric>
  {
    /// <summary>
    /// Returns the <see cref="OcaFilterParametric" /> object this properties object represents.
    /// </summary>
    public OcaFilterParametric GetObject() {
      return (OcaFilterParametric)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterParametricProperties(OcaFilterParametric o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFilterPolynomial" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFilterPolynomialProperties" />.
  /// </summary>
  public class OcaFilterPolynomialPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 11 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    // private System.Single[] _A;

    // private System.Single[] _B;

    private System.Single? _SampleRate;

    /// <summary>Minimum value of <see cref="SampleRate" /></summary>
    public System.Single? MinSampleRate;

    /// <summary>Maximum value of <see cref="SampleRate" /></summary>
    public System.Single? MaxSampleRate;

    private event EventHandler<System.Single> _SampleRateChanged;
    private void OnSampleRateChanged(System.Single v) {
      _SampleRate = v;
      OnPropertyChanged("SampleRate");
      var handler = _SampleRateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SampleRate changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSampleRate" /> to update
    /// the value of SampleRate once.
    /// </remarks>
    public event EventHandler<System.Single> SampleRateChanged
    {
      add {
        lock (EventLock) {
          _SampleRateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SampleRateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SampleRate" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSampleRateChanged" />.
    /// </remarks>
    public async Task FetchSampleRate() {
      object tmp = await ((OcaFilterPolynomialBase)o).TryGetSampleRate();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnSampleRateChanged(ret.Item1);
      if (ret.Count > 1)
        MinSampleRate = ret.Item2;
      if (ret.Count > 2)
        MaxSampleRate = ret.Item3;
    }

    /// <summary>
    /// Sample rate inside the filter. We can't assume it's the same as the
    /// device input or output rate.
    /// </summary>
    public System.Single? SampleRate {
      get {
        return _SampleRate;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterPolynomialBase)o).SetSampleRate(value.Value));
      }
    }

    private System.Byte? _MaxOrder;

    private event EventHandler<System.Byte> _MaxOrderChanged;
    private void OnMaxOrderChanged(System.Byte v) {
      _MaxOrder = v;
      OnPropertyChanged("MaxOrder");
      var handler = _MaxOrderChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MaxOrder changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMaxOrder" /> to update
    /// the value of MaxOrder once.
    /// </remarks>
    public event EventHandler<System.Byte> MaxOrderChanged
    {
      add {
        lock (EventLock) {
          _MaxOrderChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MaxOrderChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MaxOrder" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMaxOrderChanged" />.
    /// </remarks>
    public async Task FetchMaxOrder() {
      object tmp = await ((OcaFilterPolynomialBase)o).TryGetMaxOrder();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte)tmp;
      OnMaxOrderChanged(ret);
    }

    /// <summary>
    /// Maximum order of A[] and B[], i.e. the maximum size of the A[] and B[]
    /// arrays. Readonly.
    /// </summary>
    public System.Byte? MaxOrder {
      get {
        return _MaxOrder;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSampleRateChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMaxOrderChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="SampleRate" />, <see cref="MaxOrder" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("SampleRate"))
        ret.Add(FetchSampleRate());
      if (blacklist == null || !blacklist.Contains("MaxOrder"))
        ret.Add(FetchMaxOrder());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("SampleRate", SampleRate);
      ret.Add("MaxOrder", MaxOrder);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterPolynomialPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFilterPolynomial" /> object. This
  /// is usually created by calling <see cref="OcaFilterPolynomial.FetchProperties" />.
  /// </summary>
  public class OcaFilterPolynomialProperties : OcaFilterPolynomialPropertiesBase, IRemoteProperties<OcaFilterPolynomial>
  {
    /// <summary>
    /// Returns the <see cref="OcaFilterPolynomial" /> object this properties object represents.
    /// </summary>
    public OcaFilterPolynomial GetObject() {
      return (OcaFilterPolynomial)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterPolynomialProperties(OcaFilterPolynomial o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFilterFIR" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFilterFIRProperties" />.
  /// </summary>
  public class OcaFilterFIRPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 12 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt32? _Length;

    /// <summary>Minimum value of <see cref="Length" /></summary>
    public System.UInt32? MinLength;

    /// <summary>Maximum value of <see cref="Length" /></summary>
    public System.UInt32? MaxLength;

    private event EventHandler<System.UInt32> _LengthChanged;
    private void OnLengthChanged(System.UInt32 v) {
      _Length = v;
      OnPropertyChanged("Length");
      var handler = _LengthChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Length changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLength" /> to update
    /// the value of Length once.
    /// </remarks>
    public event EventHandler<System.UInt32> LengthChanged
    {
      add {
        lock (EventLock) {
          _LengthChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LengthChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Length" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLengthChanged" />.
    /// </remarks>
    public async Task FetchLength() {
      object tmp = await ((OcaFilterFIRBase)o).TryGetLength();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt32, System.UInt32, System.UInt32>)tmp;

      OnLengthChanged(ret.Item1);
      if (ret.Count > 1)
        MinLength = ret.Item2;
      if (ret.Count > 2)
        MaxLength = ret.Item3;
    }

    /// <summary>
    /// Length of the filter, in samples. Readonly. Value is set when
    /// SetCoefficients(...) method executes.
    /// </summary>
    public System.UInt32? Length {
      get {
        return _Length;
      }
    }

    private System.Single[] _Coefficients;

    private event EventHandler<System.Single[]> _CoefficientsChanged;
    private void OnCoefficientsChanged(System.Single[] v) {
      _Coefficients = v;
      OnPropertyChanged("Coefficients");
      var handler = _CoefficientsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Coefficients changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCoefficients" /> to update
    /// the value of Coefficients once.
    /// </remarks>
    public event EventHandler<System.Single[]> CoefficientsChanged
    {
      add {
        lock (EventLock) {
          _CoefficientsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _CoefficientsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Coefficients" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnCoefficientsChanged" />.
    /// </remarks>
    public async Task FetchCoefficients() {
      object tmp = await ((OcaFilterFIRBase)o).TryGetCoefficients();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Single[])tmp;
      OnCoefficientsChanged(ret);
    }

    /// <summary>
    /// Array of FIR Coefficients. The size of the array (number of entries)
    /// is equal to the Order property plus 1.
    /// </summary>
    public System.Single[] Coefficients {
      get {
        return _Coefficients;
      }
      set {
        HandleAsyncError(((OcaFilterFIRBase)o).SetCoefficients(value));
      }
    }

    private System.Single? _SampleRate;

    /// <summary>Minimum value of <see cref="SampleRate" /></summary>
    public System.Single? MinSampleRate;

    /// <summary>Maximum value of <see cref="SampleRate" /></summary>
    public System.Single? MaxSampleRate;

    private event EventHandler<System.Single> _SampleRateChanged;
    private void OnSampleRateChanged(System.Single v) {
      _SampleRate = v;
      OnPropertyChanged("SampleRate");
      var handler = _SampleRateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SampleRate changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSampleRate" /> to update
    /// the value of SampleRate once.
    /// </remarks>
    public event EventHandler<System.Single> SampleRateChanged
    {
      add {
        lock (EventLock) {
          _SampleRateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SampleRateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SampleRate" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSampleRateChanged" />.
    /// </remarks>
    public async Task FetchSampleRate() {
      object tmp = await ((OcaFilterFIRBase)o).TryGetSampleRate();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnSampleRateChanged(ret.Item1);
      if (ret.Count > 1)
        MinSampleRate = ret.Item2;
      if (ret.Count > 2)
        MaxSampleRate = ret.Item3;
    }

    /// <summary>
    /// Sample rate inside the filter. We can't assume it's the same as the
    /// device input or output rate.
    /// </summary>
    public System.Single? SampleRate {
      get {
        return _SampleRate;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterFIRBase)o).SetSampleRate(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLengthChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Single[] tmp;
        OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnCoefficientsChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSampleRateChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Length" />, <see cref="Coefficients" />, <see cref="SampleRate" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Length"))
        ret.Add(FetchLength());
      if (blacklist == null || !blacklist.Contains("Coefficients"))
        ret.Add(FetchCoefficients());
      if (blacklist == null || !blacklist.Contains("SampleRate"))
        ret.Add(FetchSampleRate());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Length", Length);
      ret.Add("Coefficients", Coefficients);
      ret.Add("SampleRate", SampleRate);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterFIRPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFilterFIR" /> object. This
  /// is usually created by calling <see cref="OcaFilterFIR.FetchProperties" />.
  /// </summary>
  public class OcaFilterFIRProperties : OcaFilterFIRPropertiesBase, IRemoteProperties<OcaFilterFIR>
  {
    /// <summary>
    /// Returns the <see cref="OcaFilterFIR" /> object this properties object represents.
    /// </summary>
    public OcaFilterFIR GetObject() {
      return (OcaFilterFIR)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterFIRProperties(OcaFilterFIR o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFilterArbitraryCurve" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFilterArbitraryCurveProperties" />.
  /// </summary>
  public class OcaFilterArbitraryCurvePropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 13 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaTransferFunction _TransferFunction;

    private event EventHandler<OcaTransferFunction> _TransferFunctionChanged;
    private void OnTransferFunctionChanged(OcaTransferFunction v) {
      _TransferFunction = v;
      OnPropertyChanged("TransferFunction");
      var handler = _TransferFunctionChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when TransferFunction changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTransferFunction" /> to update
    /// the value of TransferFunction once.
    /// </remarks>
    public event EventHandler<OcaTransferFunction> TransferFunctionChanged
    {
      add {
        lock (EventLock) {
          _TransferFunctionChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TransferFunctionChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="TransferFunction" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTransferFunctionChanged" />.
    /// </remarks>
    public async Task FetchTransferFunction() {
      object tmp = await ((OcaFilterArbitraryCurveBase)o).TryGetTransferFunction();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTransferFunction)tmp;
      OnTransferFunctionChanged(ret);
    }

    /// <summary>
    /// Transfer function of the filter.
    /// </summary>
    public OcaTransferFunction TransferFunction {
      get {
        return _TransferFunction;
      }
      set {
        HandleAsyncError(((OcaFilterArbitraryCurveBase)o).SetTransferFunction(value));
      }
    }

    private System.Single? _SampleRate;

    /// <summary>Minimum value of <see cref="SampleRate" /></summary>
    public System.Single? MinSampleRate;

    /// <summary>Maximum value of <see cref="SampleRate" /></summary>
    public System.Single? MaxSampleRate;

    private event EventHandler<System.Single> _SampleRateChanged;
    private void OnSampleRateChanged(System.Single v) {
      _SampleRate = v;
      OnPropertyChanged("SampleRate");
      var handler = _SampleRateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SampleRate changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSampleRate" /> to update
    /// the value of SampleRate once.
    /// </remarks>
    public event EventHandler<System.Single> SampleRateChanged
    {
      add {
        lock (EventLock) {
          _SampleRateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SampleRateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SampleRate" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSampleRateChanged" />.
    /// </remarks>
    public async Task FetchSampleRate() {
      object tmp = await ((OcaFilterArbitraryCurveBase)o).TryGetSampleRate();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnSampleRateChanged(ret.Item1);
      if (ret.Count > 1)
        MinSampleRate = ret.Item2;
      if (ret.Count > 2)
        MaxSampleRate = ret.Item3;
    }

    /// <summary>
    /// Sample rate inside the filter. We can't assume it's the same as the
    /// device input or output rate.
    /// </summary>
    public System.Single? SampleRate {
      get {
        return _SampleRate;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFilterArbitraryCurveBase)o).SetSampleRate(value.Value));
      }
    }

    private System.UInt16? _TFMinLength;

    private event EventHandler<System.UInt16> _TFMinLengthChanged;
    private void OnTFMinLengthChanged(System.UInt16 v) {
      _TFMinLength = v;
      OnPropertyChanged("TFMinLength");
      var handler = _TFMinLengthChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when TFMinLength changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTFMinLength" /> to update
    /// the value of TFMinLength once.
    /// </remarks>
    public event EventHandler<System.UInt16> TFMinLengthChanged
    {
      add {
        lock (EventLock) {
          _TFMinLengthChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TFMinLengthChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="TFMinLength" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTFMinLengthChanged" />.
    /// </remarks>
    public async Task FetchTFMinLength() {
      object tmp = await ((OcaFilterArbitraryCurveBase)o).TryGetTFMinLength();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnTFMinLengthChanged(ret);
    }

    /// <summary>
    /// Minimum number of points that transfer function must specify
    /// </summary>
    public System.UInt16? TFMinLength {
      get {
        return _TFMinLength;
      }
    }

    private System.UInt16? _TFMaxLength;

    private event EventHandler<System.UInt16> _TFMaxLengthChanged;
    private void OnTFMaxLengthChanged(System.UInt16 v) {
      _TFMaxLength = v;
      OnPropertyChanged("TFMaxLength");
      var handler = _TFMaxLengthChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when TFMaxLength changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTFMaxLength" /> to update
    /// the value of TFMaxLength once.
    /// </remarks>
    public event EventHandler<System.UInt16> TFMaxLengthChanged
    {
      add {
        lock (EventLock) {
          _TFMaxLengthChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TFMaxLengthChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="TFMaxLength" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTFMaxLengthChanged" />.
    /// </remarks>
    public async Task FetchTFMaxLength() {
      object tmp = await ((OcaFilterArbitraryCurveBase)o).TryGetTFMaxLength();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnTFMaxLengthChanged(ret);
    }

    /// <summary>
    /// Maximum number of points that transfer function may specify
    /// </summary>
    public System.UInt16? TFMaxLength {
      get {
        return _TFMaxLength;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaTransferFunction tmp;
        OcaTransferFunction.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTransferFunctionChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSampleRateChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTFMinLengthChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTFMaxLengthChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="TransferFunction" />, <see cref="SampleRate" />, <see cref="TFMinLength" />, <see cref="TFMaxLength" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("TransferFunction"))
        ret.Add(FetchTransferFunction());
      if (blacklist == null || !blacklist.Contains("SampleRate"))
        ret.Add(FetchSampleRate());
      if (blacklist == null || !blacklist.Contains("TFMinLength"))
        ret.Add(FetchTFMinLength());
      if (blacklist == null || !blacklist.Contains("TFMaxLength"))
        ret.Add(FetchTFMaxLength());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("TransferFunction", TransferFunction);
      ret.Add("SampleRate", SampleRate);
      ret.Add("TFMinLength", TFMinLength);
      ret.Add("TFMaxLength", TFMaxLength);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterArbitraryCurvePropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFilterArbitraryCurve" /> object. This
  /// is usually created by calling <see cref="OcaFilterArbitraryCurve.FetchProperties" />.
  /// </summary>
  public class OcaFilterArbitraryCurveProperties : OcaFilterArbitraryCurvePropertiesBase, IRemoteProperties<OcaFilterArbitraryCurve>
  {
    /// <summary>
    /// Returns the <see cref="OcaFilterArbitraryCurve" /> object this properties object represents.
    /// </summary>
    public OcaFilterArbitraryCurve GetObject() {
      return (OcaFilterArbitraryCurve)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFilterArbitraryCurveProperties(OcaFilterArbitraryCurve o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDynamics" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDynamicsProperties" />.
  /// </summary>
  public class OcaDynamicsPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 14 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Boolean? _Triggered;

    private event EventHandler<System.Boolean> _TriggeredChanged;
    private void OnTriggeredChanged(System.Boolean v) {
      _Triggered = v;
      OnPropertyChanged("Triggered");
      var handler = _TriggeredChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Triggered changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTriggered" /> to update
    /// the value of Triggered once.
    /// </remarks>
    public event EventHandler<System.Boolean> TriggeredChanged
    {
      add {
        lock (EventLock) {
          _TriggeredChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TriggeredChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Triggered" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTriggeredChanged" />.
    /// </remarks>
    public async Task FetchTriggered() {
      object tmp = await ((OcaDynamicsBase)o).TryGetTriggered();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnTriggeredChanged(ret);
    }

    /// <summary>
    /// Read-only property that indicates whether the dynamics processor is
    /// currently triggered (i.e. the signal level is above upper threshold or
    /// below lower threshold). This property can be monitored via a periodic
    /// event subscription.
    /// </summary>
    public System.Boolean? Triggered {
      get {
        return _Triggered;
      }
    }

    private System.Single? _DynamicGain;

    private event EventHandler<System.Single> _DynamicGainChanged;
    private void OnDynamicGainChanged(System.Single v) {
      _DynamicGain = v;
      OnPropertyChanged("DynamicGain");
      var handler = _DynamicGainChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DynamicGain changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDynamicGain" /> to update
    /// the value of DynamicGain once.
    /// </remarks>
    public event EventHandler<System.Single> DynamicGainChanged
    {
      add {
        lock (EventLock) {
          _DynamicGainChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DynamicGainChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DynamicGain" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDynamicGainChanged" />.
    /// </remarks>
    public async Task FetchDynamicGain() {
      object tmp = await ((OcaDynamicsBase)o).TryGetDynamicGain();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Single)tmp;
      OnDynamicGainChanged(ret);
    }

    /// <summary>
    /// Current instantaneous gain of dynamics object. Readonly.
    /// </summary>
    public System.Single? DynamicGain {
      get {
        return _DynamicGain;
      }
    }

    private OcaDynamicsFunction? _Function;

    private event EventHandler<OcaDynamicsFunction> _FunctionChanged;
    private void OnFunctionChanged(OcaDynamicsFunction v) {
      _Function = v;
      OnPropertyChanged("Function");
      var handler = _FunctionChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Function changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchFunction" /> to update
    /// the value of Function once.
    /// </remarks>
    public event EventHandler<OcaDynamicsFunction> FunctionChanged
    {
      add {
        lock (EventLock) {
          _FunctionChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _FunctionChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Function" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnFunctionChanged" />.
    /// </remarks>
    public async Task FetchFunction() {
      object tmp = await ((OcaDynamicsBase)o).TryGetFunction();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaDynamicsFunction)tmp;
      OnFunctionChanged(ret);
    }

    /// <summary>
    /// Dynamics element function - compressor, limiter, expander, etc.
    /// </summary>
    public OcaDynamicsFunction? Function {
      get {
        return _Function;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetFunction(value.Value));
      }
    }

    private System.Single? _Ratio;

    /// <summary>Minimum value of <see cref="Ratio" /></summary>
    public System.Single? MinRatio;

    /// <summary>Maximum value of <see cref="Ratio" /></summary>
    public System.Single? MaxRatio;

    private event EventHandler<System.Single> _RatioChanged;
    private void OnRatioChanged(System.Single v) {
      _Ratio = v;
      OnPropertyChanged("Ratio");
      var handler = _RatioChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Ratio changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchRatio" /> to update
    /// the value of Ratio once.
    /// </remarks>
    public event EventHandler<System.Single> RatioChanged
    {
      add {
        lock (EventLock) {
          _RatioChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _RatioChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Ratio" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnRatioChanged" />.
    /// </remarks>
    public async Task FetchRatio() {
      object tmp = await ((OcaDynamicsBase)o).TryGetRatio();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnRatioChanged(ret.Item1);
      if (ret.Count > 1)
        MinRatio = ret.Item2;
      if (ret.Count > 2)
        MaxRatio = ret.Item3;
    }

    /// <summary>
    /// DEPRECATED PROPERTY - please use property Slope instead. Compression
    /// or expansion ratio. For Function = Compress or Limit, value is d(input
    /// amplitude)/d(output amplitude). For Function = Expand or Gate, value
    /// is d(output amplitude)/d(input amplitude).
    /// </summary>
    public System.Single? Ratio {
      get {
        return _Ratio;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetRatio(value.Value));
      }
    }

    private OcaDBr? _Threshold;

    /// <summary>Minimum value of <see cref="Threshold" /></summary>
    public System.Single? MinThreshold;

    /// <summary>Maximum value of <see cref="Threshold" /></summary>
    public System.Single? MaxThreshold;

    private event EventHandler<OcaDBr> _ThresholdChanged;
    private void OnThresholdChanged(OcaDBr v) {
      _Threshold = v;
      OnPropertyChanged("Threshold");
      var handler = _ThresholdChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Threshold changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchThreshold" /> to update
    /// the value of Threshold once.
    /// </remarks>
    public event EventHandler<OcaDBr> ThresholdChanged
    {
      add {
        lock (EventLock) {
          _ThresholdChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ThresholdChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Threshold" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnThresholdChanged" />.
    /// </remarks>
    public async Task FetchThreshold() {
      object tmp = await ((OcaDynamicsBase)o).TryGetThreshold();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<OcaDBr, System.Single, System.Single>)tmp;

      OnThresholdChanged(ret.Item1);
      if (ret.Count > 1)
        MinThreshold = ret.Item2;
      if (ret.Count > 2)
        MaxThreshold = ret.Item3;
    }

    /// <summary>
    /// Compression or expansion threshold.
    /// </summary>
    public OcaDBr? Threshold {
      get {
        return _Threshold;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetThreshold(value.Value));
      }
    }

    private OcaPresentationUnit? _ThresholdPresentationUnits;

    private event EventHandler<OcaPresentationUnit> _ThresholdPresentationUnitsChanged;
    private void OnThresholdPresentationUnitsChanged(OcaPresentationUnit v) {
      _ThresholdPresentationUnits = v;
      OnPropertyChanged("ThresholdPresentationUnits");
      var handler = _ThresholdPresentationUnitsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ThresholdPresentationUnits changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchThresholdPresentationUnits" /> to update
    /// the value of ThresholdPresentationUnits once.
    /// </remarks>
    public event EventHandler<OcaPresentationUnit> ThresholdPresentationUnitsChanged
    {
      add {
        lock (EventLock) {
          _ThresholdPresentationUnitsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ThresholdPresentationUnitsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ThresholdPresentationUnits" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnThresholdPresentationUnitsChanged" />.
    /// </remarks>
    public async Task FetchThresholdPresentationUnits() {
      object tmp = await ((OcaDynamicsBase)o).TryGetThresholdPresentationUnits();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPresentationUnit)tmp;
      OnThresholdPresentationUnitsChanged(ret);
    }

    /// <summary>
    /// Compression or expansion threshold presentation units.
    /// </summary>
    public OcaPresentationUnit? ThresholdPresentationUnits {
      get {
        return _ThresholdPresentationUnits;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetThresholdPresentationUnits(value.Value));
      }
    }

    private OcaLevelDetectionLaw? _DetectorLaw;

    private event EventHandler<OcaLevelDetectionLaw> _DetectorLawChanged;
    private void OnDetectorLawChanged(OcaLevelDetectionLaw v) {
      _DetectorLaw = v;
      OnPropertyChanged("DetectorLaw");
      var handler = _DetectorLawChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DetectorLaw changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDetectorLaw" /> to update
    /// the value of DetectorLaw once.
    /// </remarks>
    public event EventHandler<OcaLevelDetectionLaw> DetectorLawChanged
    {
      add {
        lock (EventLock) {
          _DetectorLawChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DetectorLawChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DetectorLaw" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDetectorLawChanged" />.
    /// </remarks>
    public async Task FetchDetectorLaw() {
      object tmp = await ((OcaDynamicsBase)o).TryGetDetectorLaw();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaLevelDetectionLaw)tmp;
      OnDetectorLawChanged(ret);
    }

    /// <summary>
    /// This was not documented in the OCA standard.
    /// </summary>
    public OcaLevelDetectionLaw? DetectorLaw {
      get {
        return _DetectorLaw;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetDetectorLaw(value.Value));
      }
    }

    private System.Single? _AttackTime;

    /// <summary>Minimum value of <see cref="AttackTime" /></summary>
    public System.Single? MinAttackTime;

    /// <summary>Maximum value of <see cref="AttackTime" /></summary>
    public System.Single? MaxAttackTime;

    private event EventHandler<System.Single> _AttackTimeChanged;
    private void OnAttackTimeChanged(System.Single v) {
      _AttackTime = v;
      OnPropertyChanged("AttackTime");
      var handler = _AttackTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when AttackTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAttackTime" /> to update
    /// the value of AttackTime once.
    /// </remarks>
    public event EventHandler<System.Single> AttackTimeChanged
    {
      add {
        lock (EventLock) {
          _AttackTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AttackTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="AttackTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAttackTimeChanged" />.
    /// </remarks>
    public async Task FetchAttackTime() {
      object tmp = await ((OcaDynamicsBase)o).TryGetAttackTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnAttackTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinAttackTime = ret.Item2;
      if (ret.Count > 2)
        MaxAttackTime = ret.Item3;
    }

    /// <summary>
    /// Attack time in seconds.
    /// </summary>
    public System.Single? AttackTime {
      get {
        return _AttackTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetAttackTime(value.Value));
      }
    }

    private System.Single? _ReleaseTime;

    /// <summary>Minimum value of <see cref="ReleaseTime" /></summary>
    public System.Single? MinReleaseTime;

    /// <summary>Maximum value of <see cref="ReleaseTime" /></summary>
    public System.Single? MaxReleaseTime;

    private event EventHandler<System.Single> _ReleaseTimeChanged;
    private void OnReleaseTimeChanged(System.Single v) {
      _ReleaseTime = v;
      OnPropertyChanged("ReleaseTime");
      var handler = _ReleaseTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ReleaseTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReleaseTime" /> to update
    /// the value of ReleaseTime once.
    /// </remarks>
    public event EventHandler<System.Single> ReleaseTimeChanged
    {
      add {
        lock (EventLock) {
          _ReleaseTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReleaseTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ReleaseTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReleaseTimeChanged" />.
    /// </remarks>
    public async Task FetchReleaseTime() {
      object tmp = await ((OcaDynamicsBase)o).TryGetReleaseTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReleaseTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinReleaseTime = ret.Item2;
      if (ret.Count > 2)
        MaxReleaseTime = ret.Item3;
    }

    /// <summary>
    /// Release time in seconds.
    /// </summary>
    public System.Single? ReleaseTime {
      get {
        return _ReleaseTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetReleaseTime(value.Value));
      }
    }

    private System.Single? _HoldTime;

    /// <summary>Minimum value of <see cref="HoldTime" /></summary>
    public System.Single? MinHoldTime;

    /// <summary>Maximum value of <see cref="HoldTime" /></summary>
    public System.Single? MaxHoldTime;

    private event EventHandler<System.Single> _HoldTimeChanged;
    private void OnHoldTimeChanged(System.Single v) {
      _HoldTime = v;
      OnPropertyChanged("HoldTime");
      var handler = _HoldTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when HoldTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchHoldTime" /> to update
    /// the value of HoldTime once.
    /// </remarks>
    public event EventHandler<System.Single> HoldTimeChanged
    {
      add {
        lock (EventLock) {
          _HoldTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _HoldTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="HoldTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnHoldTimeChanged" />.
    /// </remarks>
    public async Task FetchHoldTime() {
      object tmp = await ((OcaDynamicsBase)o).TryGetHoldTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnHoldTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinHoldTime = ret.Item2;
      if (ret.Count > 2)
        MaxHoldTime = ret.Item3;
    }

    /// <summary>
    /// Hold time in seconds.
    /// </summary>
    public System.Single? HoldTime {
      get {
        return _HoldTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetHoldTime(value.Value));
      }
    }

    private System.Single? _DynamicGainCeiling;

    /// <summary>Minimum value of <see cref="DynamicGainCeiling" /></summary>
    public System.Single? MinDynamicGainCeiling;

    /// <summary>Maximum value of <see cref="DynamicGainCeiling" /></summary>
    public System.Single? MaxDynamicGainCeiling;

    private event EventHandler<System.Single> _DynamicGainCeilingChanged;
    private void OnDynamicGainCeilingChanged(System.Single v) {
      _DynamicGainCeiling = v;
      OnPropertyChanged("DynamicGainCeiling");
      var handler = _DynamicGainCeilingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DynamicGainCeiling changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDynamicGainCeiling" /> to update
    /// the value of DynamicGainCeiling once.
    /// </remarks>
    public event EventHandler<System.Single> DynamicGainCeilingChanged
    {
      add {
        lock (EventLock) {
          _DynamicGainCeilingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DynamicGainCeilingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DynamicGainCeiling" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDynamicGainCeilingChanged" />.
    /// </remarks>
    public async Task FetchDynamicGainCeiling() {
      object tmp = await ((OcaDynamicsBase)o).TryGetDynamicGainCeiling();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnDynamicGainCeilingChanged(ret.Item1);
      if (ret.Count > 1)
        MinDynamicGainCeiling = ret.Item2;
      if (ret.Count > 2)
        MaxDynamicGainCeiling = ret.Item3;
    }

    /// <summary>
    /// Upper limit for DynamicGain
    /// </summary>
    public System.Single? DynamicGainCeiling {
      get {
        return _DynamicGainCeiling;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetDynamicGainCeiling(value.Value));
      }
    }

    private System.Single? _DynamicGainFloor;

    /// <summary>Minimum value of <see cref="DynamicGainFloor" /></summary>
    public System.Single? MinDynamicGainFloor;

    /// <summary>Maximum value of <see cref="DynamicGainFloor" /></summary>
    public System.Single? MaxDynamicGainFloor;

    private event EventHandler<System.Single> _DynamicGainFloorChanged;
    private void OnDynamicGainFloorChanged(System.Single v) {
      _DynamicGainFloor = v;
      OnPropertyChanged("DynamicGainFloor");
      var handler = _DynamicGainFloorChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DynamicGainFloor changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDynamicGainFloor" /> to update
    /// the value of DynamicGainFloor once.
    /// </remarks>
    public event EventHandler<System.Single> DynamicGainFloorChanged
    {
      add {
        lock (EventLock) {
          _DynamicGainFloorChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DynamicGainFloorChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DynamicGainFloor" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDynamicGainFloorChanged" />.
    /// </remarks>
    public async Task FetchDynamicGainFloor() {
      object tmp = await ((OcaDynamicsBase)o).TryGetDynamicGainFloor();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnDynamicGainFloorChanged(ret.Item1);
      if (ret.Count > 1)
        MinDynamicGainFloor = ret.Item2;
      if (ret.Count > 2)
        MaxDynamicGainFloor = ret.Item3;
    }

    /// <summary>
    /// Lower limit for for DynamicGain
    /// </summary>
    public System.Single? DynamicGainFloor {
      get {
        return _DynamicGainFloor;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetDynamicGainFloor(value.Value));
      }
    }

    private System.Single? _KneeParameter;

    /// <summary>Minimum value of <see cref="KneeParameter" /></summary>
    public System.Single? MinKneeParameter;

    /// <summary>Maximum value of <see cref="KneeParameter" /></summary>
    public System.Single? MaxKneeParameter;

    private event EventHandler<System.Single> _KneeParameterChanged;
    private void OnKneeParameterChanged(System.Single v) {
      _KneeParameter = v;
      OnPropertyChanged("KneeParameter");
      var handler = _KneeParameterChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when KneeParameter changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchKneeParameter" /> to update
    /// the value of KneeParameter once.
    /// </remarks>
    public event EventHandler<System.Single> KneeParameterChanged
    {
      add {
        lock (EventLock) {
          _KneeParameterChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _KneeParameterChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="KneeParameter" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnKneeParameterChanged" />.
    /// </remarks>
    public async Task FetchKneeParameter() {
      object tmp = await ((OcaDynamicsBase)o).TryGetKneeParameter();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnKneeParameterChanged(ret.Item1);
      if (ret.Count > 1)
        MinKneeParameter = ret.Item2;
      if (ret.Count > 2)
        MaxKneeParameter = ret.Item3;
    }

    /// <summary>
    /// Soft knee parameter. Interpretation is device-dependent.
    /// </summary>
    public System.Single? KneeParameter {
      get {
        return _KneeParameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetKneeParameter(value.Value));
      }
    }

    private System.Single? _Slope;

    /// <summary>Minimum value of <see cref="Slope" /></summary>
    public System.Single? MinSlope;

    /// <summary>Maximum value of <see cref="Slope" /></summary>
    public System.Single? MaxSlope;

    private event EventHandler<System.Single> _SlopeChanged;
    private void OnSlopeChanged(System.Single v) {
      _Slope = v;
      OnPropertyChanged("Slope");
      var handler = _SlopeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Slope changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSlope" /> to update
    /// the value of Slope once.
    /// </remarks>
    public event EventHandler<System.Single> SlopeChanged
    {
      add {
        lock (EventLock) {
          _SlopeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SlopeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Slope" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSlopeChanged" />.
    /// </remarks>
    public async Task FetchSlope() {
      object tmp = await ((OcaDynamicsBase)o).TryGetSlope();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnSlopeChanged(ret.Item1);
      if (ret.Count > 1)
        MinSlope = ret.Item2;
      if (ret.Count > 2)
        MaxSlope = ret.Item3;
    }

    /// <summary>
    /// Slope of transfer function = d(output amplitude) / d(input amplitude).
    /// See notes for class
    /// <see cref="DeusO.AES70.Controller.OcaDynamicsCurve" /> for further
    /// detail. Note that the definition of this value does not depend on the
    /// value of property Function.
    /// </summary>
    public System.Single? Slope {
      get {
        return _Slope;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsBase)o).SetSlope(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTriggeredChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDynamicGainChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaDynamicsFunction tmp;
        EncodersOcaDynamicsFunction.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnFunctionChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnRatioChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaDBr tmp;
        OcaDBr.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnThresholdChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        OcaPresentationUnit tmp;
        EncodersOcaPresentationUnit.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnThresholdPresentationUnitsChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        OcaLevelDetectionLaw tmp;
        EncodersOcaLevelDetectionLaw.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDetectorLawChanged(tmp);
        }

        return;
      }

      if (index == 8) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAttackTimeChanged(tmp);
        }

        return;
      }

      if (index == 9) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReleaseTimeChanged(tmp);
        }

        return;
      }

      if (index == 10) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnHoldTimeChanged(tmp);
        }

        return;
      }

      if (index == 11) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDynamicGainCeilingChanged(tmp);
        }

        return;
      }

      if (index == 12) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDynamicGainFloorChanged(tmp);
        }

        return;
      }

      if (index == 13) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnKneeParameterChanged(tmp);
        }

        return;
      }

      if (index == 14) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSlopeChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Triggered" />, <see cref="DynamicGain" />, <see cref="Function" />, <see cref="Ratio" />, <see cref="Threshold" />, <see cref="ThresholdPresentationUnits" />, <see cref="DetectorLaw" />, <see cref="AttackTime" />, <see cref="ReleaseTime" />, <see cref="HoldTime" />, <see cref="DynamicGainCeiling" />, <see cref="DynamicGainFloor" />, <see cref="KneeParameter" />, <see cref="Slope" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Triggered"))
        ret.Add(FetchTriggered());
      if (blacklist == null || !blacklist.Contains("DynamicGain"))
        ret.Add(FetchDynamicGain());
      if (blacklist == null || !blacklist.Contains("Function"))
        ret.Add(FetchFunction());
      if (blacklist == null || !blacklist.Contains("Ratio"))
        ret.Add(FetchRatio());
      if (blacklist == null || !blacklist.Contains("Threshold"))
        ret.Add(FetchThreshold());
      if (blacklist == null || !blacklist.Contains("ThresholdPresentationUnits"))
        ret.Add(FetchThresholdPresentationUnits());
      if (blacklist == null || !blacklist.Contains("DetectorLaw"))
        ret.Add(FetchDetectorLaw());
      if (blacklist == null || !blacklist.Contains("AttackTime"))
        ret.Add(FetchAttackTime());
      if (blacklist == null || !blacklist.Contains("ReleaseTime"))
        ret.Add(FetchReleaseTime());
      if (blacklist == null || !blacklist.Contains("HoldTime"))
        ret.Add(FetchHoldTime());
      if (blacklist == null || !blacklist.Contains("DynamicGainCeiling"))
        ret.Add(FetchDynamicGainCeiling());
      if (blacklist == null || !blacklist.Contains("DynamicGainFloor"))
        ret.Add(FetchDynamicGainFloor());
      if (blacklist == null || !blacklist.Contains("KneeParameter"))
        ret.Add(FetchKneeParameter());
      if (blacklist == null || !blacklist.Contains("Slope"))
        ret.Add(FetchSlope());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Triggered", Triggered);
      ret.Add("DynamicGain", DynamicGain);
      ret.Add("Function", Function);
      ret.Add("Ratio", Ratio);
      ret.Add("Threshold", Threshold);
      ret.Add("ThresholdPresentationUnits", ThresholdPresentationUnits);
      ret.Add("DetectorLaw", DetectorLaw);
      ret.Add("AttackTime", AttackTime);
      ret.Add("ReleaseTime", ReleaseTime);
      ret.Add("HoldTime", HoldTime);
      ret.Add("DynamicGainCeiling", DynamicGainCeiling);
      ret.Add("DynamicGainFloor", DynamicGainFloor);
      ret.Add("KneeParameter", KneeParameter);
      ret.Add("Slope", Slope);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDynamicsPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDynamics" /> object. This
  /// is usually created by calling <see cref="OcaDynamics.FetchProperties" />.
  /// </summary>
  public class OcaDynamicsProperties : OcaDynamicsPropertiesBase, IRemoteProperties<OcaDynamics>
  {
    /// <summary>
    /// Returns the <see cref="OcaDynamics" /> object this properties object represents.
    /// </summary>
    public OcaDynamics GetObject() {
      return (OcaDynamics)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDynamicsProperties(OcaDynamics o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDynamicsDetector" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDynamicsDetectorProperties" />.
  /// </summary>
  public class OcaDynamicsDetectorPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 15 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaLevelDetectionLaw? _Law;

    private event EventHandler<OcaLevelDetectionLaw> _LawChanged;
    private void OnLawChanged(OcaLevelDetectionLaw v) {
      _Law = v;
      OnPropertyChanged("Law");
      var handler = _LawChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Law changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLaw" /> to update
    /// the value of Law once.
    /// </remarks>
    public event EventHandler<OcaLevelDetectionLaw> LawChanged
    {
      add {
        lock (EventLock) {
          _LawChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LawChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Law" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLawChanged" />.
    /// </remarks>
    public async Task FetchLaw() {
      object tmp = await ((OcaDynamicsDetectorBase)o).TryGetLaw();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaLevelDetectionLaw)tmp;
      OnLawChanged(ret);
    }

    /// <summary>
    /// Level detection law: RMS, Peak, possibly others
    /// </summary>
    public OcaLevelDetectionLaw? Law {
      get {
        return _Law;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsDetectorBase)o).SetLaw(value.Value));
      }
    }

    private System.Single? _AttackTime;

    /// <summary>Minimum value of <see cref="AttackTime" /></summary>
    public System.Single? MinAttackTime;

    /// <summary>Maximum value of <see cref="AttackTime" /></summary>
    public System.Single? MaxAttackTime;

    private event EventHandler<System.Single> _AttackTimeChanged;
    private void OnAttackTimeChanged(System.Single v) {
      _AttackTime = v;
      OnPropertyChanged("AttackTime");
      var handler = _AttackTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when AttackTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAttackTime" /> to update
    /// the value of AttackTime once.
    /// </remarks>
    public event EventHandler<System.Single> AttackTimeChanged
    {
      add {
        lock (EventLock) {
          _AttackTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AttackTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="AttackTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAttackTimeChanged" />.
    /// </remarks>
    public async Task FetchAttackTime() {
      object tmp = await ((OcaDynamicsDetectorBase)o).TryGetAttackTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnAttackTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinAttackTime = ret.Item2;
      if (ret.Count > 2)
        MaxAttackTime = ret.Item3;
    }

    /// <summary>
    /// Detector attack time in seconds.
    /// </summary>
    public System.Single? AttackTime {
      get {
        return _AttackTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsDetectorBase)o).SetAttackTime(value.Value));
      }
    }

    private System.Single? _ReleaseTime;

    /// <summary>Minimum value of <see cref="ReleaseTime" /></summary>
    public System.Single? MinReleaseTime;

    /// <summary>Maximum value of <see cref="ReleaseTime" /></summary>
    public System.Single? MaxReleaseTime;

    private event EventHandler<System.Single> _ReleaseTimeChanged;
    private void OnReleaseTimeChanged(System.Single v) {
      _ReleaseTime = v;
      OnPropertyChanged("ReleaseTime");
      var handler = _ReleaseTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ReleaseTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReleaseTime" /> to update
    /// the value of ReleaseTime once.
    /// </remarks>
    public event EventHandler<System.Single> ReleaseTimeChanged
    {
      add {
        lock (EventLock) {
          _ReleaseTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReleaseTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ReleaseTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReleaseTimeChanged" />.
    /// </remarks>
    public async Task FetchReleaseTime() {
      object tmp = await ((OcaDynamicsDetectorBase)o).TryGetReleaseTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReleaseTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinReleaseTime = ret.Item2;
      if (ret.Count > 2)
        MaxReleaseTime = ret.Item3;
    }

    /// <summary>
    /// Detector release time in seconds.
    /// </summary>
    public System.Single? ReleaseTime {
      get {
        return _ReleaseTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsDetectorBase)o).SetReleaseTime(value.Value));
      }
    }

    private System.Single? _HoldTime;

    /// <summary>Minimum value of <see cref="HoldTime" /></summary>
    public System.Single? MinHoldTime;

    /// <summary>Maximum value of <see cref="HoldTime" /></summary>
    public System.Single? MaxHoldTime;

    private event EventHandler<System.Single> _HoldTimeChanged;
    private void OnHoldTimeChanged(System.Single v) {
      _HoldTime = v;
      OnPropertyChanged("HoldTime");
      var handler = _HoldTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when HoldTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchHoldTime" /> to update
    /// the value of HoldTime once.
    /// </remarks>
    public event EventHandler<System.Single> HoldTimeChanged
    {
      add {
        lock (EventLock) {
          _HoldTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _HoldTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="HoldTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnHoldTimeChanged" />.
    /// </remarks>
    public async Task FetchHoldTime() {
      object tmp = await ((OcaDynamicsDetectorBase)o).TryGetHoldTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnHoldTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinHoldTime = ret.Item2;
      if (ret.Count > 2)
        MaxHoldTime = ret.Item3;
    }

    /// <summary>
    /// Detector hold time in seconds.
    /// </summary>
    public System.Single? HoldTime {
      get {
        return _HoldTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsDetectorBase)o).SetHoldTime(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaLevelDetectionLaw tmp;
        EncodersOcaLevelDetectionLaw.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLawChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAttackTimeChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReleaseTimeChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnHoldTimeChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Law" />, <see cref="AttackTime" />, <see cref="ReleaseTime" />, <see cref="HoldTime" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Law"))
        ret.Add(FetchLaw());
      if (blacklist == null || !blacklist.Contains("AttackTime"))
        ret.Add(FetchAttackTime());
      if (blacklist == null || !blacklist.Contains("ReleaseTime"))
        ret.Add(FetchReleaseTime());
      if (blacklist == null || !blacklist.Contains("HoldTime"))
        ret.Add(FetchHoldTime());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Law", Law);
      ret.Add("AttackTime", AttackTime);
      ret.Add("ReleaseTime", ReleaseTime);
      ret.Add("HoldTime", HoldTime);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDynamicsDetectorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDynamicsDetector" /> object. This
  /// is usually created by calling <see cref="OcaDynamicsDetector.FetchProperties" />.
  /// </summary>
  public class OcaDynamicsDetectorProperties : OcaDynamicsDetectorPropertiesBase, IRemoteProperties<OcaDynamicsDetector>
  {
    /// <summary>
    /// Returns the <see cref="OcaDynamicsDetector" /> object this properties object represents.
    /// </summary>
    public OcaDynamicsDetector GetObject() {
      return (OcaDynamicsDetector)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDynamicsDetectorProperties(OcaDynamicsDetector o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDynamicsCurve" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDynamicsCurveProperties" />.
  /// </summary>
  public class OcaDynamicsCurvePropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 16 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Byte? _NSegments;

    /// <summary>Minimum value of <see cref="NSegments" /></summary>
    public System.Byte? MinNSegments;

    /// <summary>Maximum value of <see cref="NSegments" /></summary>
    public System.Byte? MaxNSegments;

    private event EventHandler<System.Byte> _NSegmentsChanged;
    private void OnNSegmentsChanged(System.Byte v) {
      _NSegments = v;
      OnPropertyChanged("NSegments");
      var handler = _NSegmentsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when NSegments changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchNSegments" /> to update
    /// the value of NSegments once.
    /// </remarks>
    public event EventHandler<System.Byte> NSegmentsChanged
    {
      add {
        lock (EventLock) {
          _NSegmentsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _NSegmentsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="NSegments" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnNSegmentsChanged" />.
    /// </remarks>
    public async Task FetchNSegments() {
      object tmp = await ((OcaDynamicsCurveBase)o).TryGetNSegments();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Byte, System.Byte, System.Byte>)tmp;

      OnNSegmentsChanged(ret.Item1);
      if (ret.Count > 1)
        MinNSegments = ret.Item2;
      if (ret.Count > 2)
        MaxNSegments = ret.Item3;
    }

    /// <summary>
    /// Number of curve segments.
    /// </summary>
    public System.Byte? NSegments {
      get {
        return _NSegments;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsCurveBase)o).SetNSegments(value.Value));
      }
    }

    private OcaDBr[] _Threshold;

    /// <summary>Minimum value of <see cref="Threshold" /></summary>
    public System.Single? MinThreshold;

    /// <summary>Maximum value of <see cref="Threshold" /></summary>
    public System.Single? MaxThreshold;

    private event EventHandler<OcaDBr[]> _ThresholdChanged;
    private void OnThresholdChanged(OcaDBr[] v) {
      _Threshold = v;
      OnPropertyChanged("Threshold");
      var handler = _ThresholdChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Threshold changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchThreshold" /> to update
    /// the value of Threshold once.
    /// </remarks>
    public event EventHandler<OcaDBr[]> ThresholdChanged
    {
      add {
        lock (EventLock) {
          _ThresholdChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ThresholdChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Threshold" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnThresholdChanged" />.
    /// </remarks>
    public async Task FetchThreshold() {
      object tmp = await ((OcaDynamicsCurveBase)o).TryGetThreshold();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<OcaDBr[], System.Single, System.Single>)tmp;

      OnThresholdChanged(ret.Item1);
      if (ret.Count > 1)
        MinThreshold = ret.Item2;
      if (ret.Count > 2)
        MaxThreshold = ret.Item3;
    }

    /// <summary>
    /// T[1..n-1]. See class description for details.
    /// </summary>
    public OcaDBr[] Threshold {
      get {
        return _Threshold;
      }
      set {
        HandleAsyncError(((OcaDynamicsCurveBase)o).SetThreshold(value));
      }
    }

    private System.Single[] _Slope;

    /// <summary>Minimum value of <see cref="Slope" /></summary>
    public System.Single[] MinSlope;

    /// <summary>Maximum value of <see cref="Slope" /></summary>
    public System.Single[] MaxSlope;

    private event EventHandler<System.Single[]> _SlopeChanged;
    private void OnSlopeChanged(System.Single[] v) {
      _Slope = v;
      OnPropertyChanged("Slope");
      var handler = _SlopeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Slope changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSlope" /> to update
    /// the value of Slope once.
    /// </remarks>
    public event EventHandler<System.Single[]> SlopeChanged
    {
      add {
        lock (EventLock) {
          _SlopeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SlopeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Slope" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSlopeChanged" />.
    /// </remarks>
    public async Task FetchSlope() {
      object tmp = await ((OcaDynamicsCurveBase)o).TryGetSlope();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single[], System.Single[], System.Single[]>)tmp;

      OnSlopeChanged(ret.Item1);
      if (ret.Count > 1)
        MinSlope = ret.Item2;
      if (ret.Count > 2)
        MaxSlope = ret.Item3;
    }

    /// <summary>
    /// S[1..n]. See class description for details.
    /// </summary>
    public System.Single[] Slope {
      get {
        return _Slope;
      }
      set {
        HandleAsyncError(((OcaDynamicsCurveBase)o).SetSlope(value));
      }
    }

    private System.Single[] _KneeParameter;

    /// <summary>Minimum value of <see cref="KneeParameter" /></summary>
    public System.Single[] MinKneeParameter;

    /// <summary>Maximum value of <see cref="KneeParameter" /></summary>
    public System.Single[] MaxKneeParameter;

    private event EventHandler<System.Single[]> _KneeParameterChanged;
    private void OnKneeParameterChanged(System.Single[] v) {
      _KneeParameter = v;
      OnPropertyChanged("KneeParameter");
      var handler = _KneeParameterChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when KneeParameter changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchKneeParameter" /> to update
    /// the value of KneeParameter once.
    /// </remarks>
    public event EventHandler<System.Single[]> KneeParameterChanged
    {
      add {
        lock (EventLock) {
          _KneeParameterChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _KneeParameterChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="KneeParameter" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnKneeParameterChanged" />.
    /// </remarks>
    public async Task FetchKneeParameter() {
      object tmp = await ((OcaDynamicsCurveBase)o).TryGetKneeParameter();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single[], System.Single[], System.Single[]>)tmp;

      OnKneeParameterChanged(ret.Item1);
      if (ret.Count > 1)
        MinKneeParameter = ret.Item2;
      if (ret.Count > 2)
        MaxKneeParameter = ret.Item3;
    }

    /// <summary>
    /// K[1..n]. See class description for details.
    /// </summary>
    public System.Single[] KneeParameter {
      get {
        return _KneeParameter;
      }
      set {
        HandleAsyncError(((OcaDynamicsCurveBase)o).SetKneeParameter(value));
      }
    }

    private System.Single? _DynamicGainFloor;

    /// <summary>Minimum value of <see cref="DynamicGainFloor" /></summary>
    public System.Single? MinDynamicGainFloor;

    /// <summary>Maximum value of <see cref="DynamicGainFloor" /></summary>
    public System.Single? MaxDynamicGainFloor;

    private event EventHandler<System.Single> _DynamicGainFloorChanged;
    private void OnDynamicGainFloorChanged(System.Single v) {
      _DynamicGainFloor = v;
      OnPropertyChanged("DynamicGainFloor");
      var handler = _DynamicGainFloorChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DynamicGainFloor changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDynamicGainFloor" /> to update
    /// the value of DynamicGainFloor once.
    /// </remarks>
    public event EventHandler<System.Single> DynamicGainFloorChanged
    {
      add {
        lock (EventLock) {
          _DynamicGainFloorChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DynamicGainFloorChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DynamicGainFloor" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDynamicGainFloorChanged" />.
    /// </remarks>
    public async Task FetchDynamicGainFloor() {
      object tmp = await ((OcaDynamicsCurveBase)o).TryGetDynamicGainFloor();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnDynamicGainFloorChanged(ret.Item1);
      if (ret.Count > 1)
        MinDynamicGainFloor = ret.Item2;
      if (ret.Count > 2)
        MaxDynamicGainFloor = ret.Item3;
    }

    /// <summary>
    /// Lowest allowed dynamic gain value. See class description for details.
    /// </summary>
    public System.Single? DynamicGainFloor {
      get {
        return _DynamicGainFloor;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsCurveBase)o).SetDynamicGainFloor(value.Value));
      }
    }

    private System.Single? _DynamicGainCeiling;

    /// <summary>Minimum value of <see cref="DynamicGainCeiling" /></summary>
    public System.Single? MinDynamicGainCeiling;

    /// <summary>Maximum value of <see cref="DynamicGainCeiling" /></summary>
    public System.Single? MaxDynamicGainCeiling;

    private event EventHandler<System.Single> _DynamicGainCeilingChanged;
    private void OnDynamicGainCeilingChanged(System.Single v) {
      _DynamicGainCeiling = v;
      OnPropertyChanged("DynamicGainCeiling");
      var handler = _DynamicGainCeilingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DynamicGainCeiling changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDynamicGainCeiling" /> to update
    /// the value of DynamicGainCeiling once.
    /// </remarks>
    public event EventHandler<System.Single> DynamicGainCeilingChanged
    {
      add {
        lock (EventLock) {
          _DynamicGainCeilingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DynamicGainCeilingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DynamicGainCeiling" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDynamicGainCeilingChanged" />.
    /// </remarks>
    public async Task FetchDynamicGainCeiling() {
      object tmp = await ((OcaDynamicsCurveBase)o).TryGetDynamicGainCeiling();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnDynamicGainCeilingChanged(ret.Item1);
      if (ret.Count > 1)
        MinDynamicGainCeiling = ret.Item2;
      if (ret.Count > 2)
        MaxDynamicGainCeiling = ret.Item3;
    }

    /// <summary>
    /// Highest allowed dynamic gain value. See class description for details.
    /// </summary>
    public System.Single? DynamicGainCeiling {
      get {
        return _DynamicGainCeiling;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDynamicsCurveBase)o).SetDynamicGainCeiling(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnNSegmentsChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaDBr[] tmp;
        OCP1.DecoderArray<OcaDBr>(OcaDBr.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnThresholdChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Single[] tmp;
        OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSlopeChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Single[] tmp;
        OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnKneeParameterChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDynamicGainFloorChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDynamicGainCeilingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="NSegments" />, <see cref="Threshold" />, <see cref="Slope" />, <see cref="KneeParameter" />, <see cref="DynamicGainFloor" />, <see cref="DynamicGainCeiling" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("NSegments"))
        ret.Add(FetchNSegments());
      if (blacklist == null || !blacklist.Contains("Threshold"))
        ret.Add(FetchThreshold());
      if (blacklist == null || !blacklist.Contains("Slope"))
        ret.Add(FetchSlope());
      if (blacklist == null || !blacklist.Contains("KneeParameter"))
        ret.Add(FetchKneeParameter());
      if (blacklist == null || !blacklist.Contains("DynamicGainFloor"))
        ret.Add(FetchDynamicGainFloor());
      if (blacklist == null || !blacklist.Contains("DynamicGainCeiling"))
        ret.Add(FetchDynamicGainCeiling());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("NSegments", NSegments);
      ret.Add("Threshold", Threshold);
      ret.Add("Slope", Slope);
      ret.Add("KneeParameter", KneeParameter);
      ret.Add("DynamicGainFloor", DynamicGainFloor);
      ret.Add("DynamicGainCeiling", DynamicGainCeiling);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDynamicsCurvePropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDynamicsCurve" /> object. This
  /// is usually created by calling <see cref="OcaDynamicsCurve.FetchProperties" />.
  /// </summary>
  public class OcaDynamicsCurveProperties : OcaDynamicsCurvePropertiesBase, IRemoteProperties<OcaDynamicsCurve>
  {
    /// <summary>
    /// Returns the <see cref="OcaDynamicsCurve" /> object this properties object represents.
    /// </summary>
    public OcaDynamicsCurve GetObject() {
      return (OcaDynamicsCurve)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDynamicsCurveProperties(OcaDynamicsCurve o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSignalGenerator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSignalGeneratorProperties" />.
  /// </summary>
  public class OcaSignalGeneratorPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 17 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Frequency1;

    /// <summary>Minimum value of <see cref="Frequency1" /></summary>
    public System.Single? MinFrequency1;

    /// <summary>Maximum value of <see cref="Frequency1" /></summary>
    public System.Single? MaxFrequency1;

    private event EventHandler<System.Single> _Frequency1Changed;
    private void OnFrequency1Changed(System.Single v) {
      _Frequency1 = v;
      OnPropertyChanged("Frequency1");
      var handler = _Frequency1Changed;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Frequency1 changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchFrequency1" /> to update
    /// the value of Frequency1 once.
    /// </remarks>
    public event EventHandler<System.Single> Frequency1Changed
    {
      add {
        lock (EventLock) {
          _Frequency1Changed += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _Frequency1Changed -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Frequency1" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnFrequency1Changed" />.
    /// </remarks>
    public async Task FetchFrequency1() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetFrequency1();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnFrequency1Changed(ret.Item1);
      if (ret.Count > 1)
        MinFrequency1 = ret.Item2;
      if (ret.Count > 2)
        MaxFrequency1 = ret.Item3;
    }

    /// <summary>
    /// Center frequency or sweep start frequency.
    /// </summary>
    public System.Single? Frequency1 {
      get {
        return _Frequency1;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSignalGeneratorBase)o).SetFrequency1(value.Value));
      }
    }

    private System.Single? _Frequency2;

    /// <summary>Minimum value of <see cref="Frequency2" /></summary>
    public System.Single? MinFrequency2;

    /// <summary>Maximum value of <see cref="Frequency2" /></summary>
    public System.Single? MaxFrequency2;

    private event EventHandler<System.Single> _Frequency2Changed;
    private void OnFrequency2Changed(System.Single v) {
      _Frequency2 = v;
      OnPropertyChanged("Frequency2");
      var handler = _Frequency2Changed;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Frequency2 changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchFrequency2" /> to update
    /// the value of Frequency2 once.
    /// </remarks>
    public event EventHandler<System.Single> Frequency2Changed
    {
      add {
        lock (EventLock) {
          _Frequency2Changed += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _Frequency2Changed -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Frequency2" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnFrequency2Changed" />.
    /// </remarks>
    public async Task FetchFrequency2() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetFrequency2();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnFrequency2Changed(ret.Item1);
      if (ret.Count > 1)
        MinFrequency2 = ret.Item2;
      if (ret.Count > 2)
        MaxFrequency2 = ret.Item3;
    }

    /// <summary>
    /// Sweep end frequency.
    /// </summary>
    public System.Single? Frequency2 {
      get {
        return _Frequency2;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSignalGeneratorBase)o).SetFrequency2(value.Value));
      }
    }

    private System.Single? _Level;

    /// <summary>Minimum value of <see cref="Level" /></summary>
    public System.Single? MinLevel;

    /// <summary>Maximum value of <see cref="Level" /></summary>
    public System.Single? MaxLevel;

    private event EventHandler<System.Single> _LevelChanged;
    private void OnLevelChanged(System.Single v) {
      _Level = v;
      OnPropertyChanged("Level");
      var handler = _LevelChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Level changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLevel" /> to update
    /// the value of Level once.
    /// </remarks>
    public event EventHandler<System.Single> LevelChanged
    {
      add {
        lock (EventLock) {
          _LevelChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LevelChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Level" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLevelChanged" />.
    /// </remarks>
    public async Task FetchLevel() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetLevel();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnLevelChanged(ret.Item1);
      if (ret.Count > 1)
        MinLevel = ret.Item2;
      if (ret.Count > 2)
        MaxLevel = ret.Item3;
    }

    /// <summary>
    /// Output level in dB relative to device-defined zero level.
    /// </summary>
    public System.Single? Level {
      get {
        return _Level;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSignalGeneratorBase)o).SetLevel(value.Value));
      }
    }

    private OcaWaveformType? _Waveform;

    private event EventHandler<OcaWaveformType> _WaveformChanged;
    private void OnWaveformChanged(OcaWaveformType v) {
      _Waveform = v;
      OnPropertyChanged("Waveform");
      var handler = _WaveformChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Waveform changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchWaveform" /> to update
    /// the value of Waveform once.
    /// </remarks>
    public event EventHandler<OcaWaveformType> WaveformChanged
    {
      add {
        lock (EventLock) {
          _WaveformChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _WaveformChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Waveform" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnWaveformChanged" />.
    /// </remarks>
    public async Task FetchWaveform() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetWaveform();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaWaveformType)tmp;
      OnWaveformChanged(ret);
    }

    /// <summary>
    /// The waveform type this generator generates (e.g. sine, square, noise,
    /// etc.).
    /// </summary>
    public OcaWaveformType? Waveform {
      get {
        return _Waveform;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSignalGeneratorBase)o).SetWaveform(value.Value));
      }
    }

    private OcaSweepType? _SweepType;

    private event EventHandler<OcaSweepType> _SweepTypeChanged;
    private void OnSweepTypeChanged(OcaSweepType v) {
      _SweepType = v;
      OnPropertyChanged("SweepType");
      var handler = _SweepTypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SweepType changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSweepType" /> to update
    /// the value of SweepType once.
    /// </remarks>
    public event EventHandler<OcaSweepType> SweepTypeChanged
    {
      add {
        lock (EventLock) {
          _SweepTypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SweepTypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SweepType" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSweepTypeChanged" />.
    /// </remarks>
    public async Task FetchSweepType() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetSweepType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaSweepType)tmp;
      OnSweepTypeChanged(ret);
    }

    /// <summary>
    /// The sweep type of the signal generator: None for no sweep, linear or
    /// logarithmic if sweep is generated.
    /// </summary>
    public OcaSweepType? SweepType {
      get {
        return _SweepType;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSignalGeneratorBase)o).SetSweepType(value.Value));
      }
    }

    private System.Single? _SweepTime;

    /// <summary>Minimum value of <see cref="SweepTime" /></summary>
    public System.Single? MinSweepTime;

    /// <summary>Maximum value of <see cref="SweepTime" /></summary>
    public System.Single? MaxSweepTime;

    private event EventHandler<System.Single> _SweepTimeChanged;
    private void OnSweepTimeChanged(System.Single v) {
      _SweepTime = v;
      OnPropertyChanged("SweepTime");
      var handler = _SweepTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SweepTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSweepTime" /> to update
    /// the value of SweepTime once.
    /// </remarks>
    public event EventHandler<System.Single> SweepTimeChanged
    {
      add {
        lock (EventLock) {
          _SweepTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SweepTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SweepTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSweepTimeChanged" />.
    /// </remarks>
    public async Task FetchSweepTime() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetSweepTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnSweepTimeChanged(ret.Item1);
      if (ret.Count > 1)
        MinSweepTime = ret.Item2;
      if (ret.Count > 2)
        MaxSweepTime = ret.Item3;
    }

    /// <summary>
    /// Duration of sweep in seconds.
    /// </summary>
    public System.Single? SweepTime {
      get {
        return _SweepTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSignalGeneratorBase)o).SetSweepTime(value.Value));
      }
    }

    private System.Boolean? _SweepRepeat;

    private event EventHandler<System.Boolean> _SweepRepeatChanged;
    private void OnSweepRepeatChanged(System.Boolean v) {
      _SweepRepeat = v;
      OnPropertyChanged("SweepRepeat");
      var handler = _SweepRepeatChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SweepRepeat changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSweepRepeat" /> to update
    /// the value of SweepRepeat once.
    /// </remarks>
    public event EventHandler<System.Boolean> SweepRepeatChanged
    {
      add {
        lock (EventLock) {
          _SweepRepeatChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SweepRepeatChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SweepRepeat" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSweepRepeatChanged" />.
    /// </remarks>
    public async Task FetchSweepRepeat() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetSweepRepeat();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnSweepRepeatChanged(ret);
    }

    /// <summary>
    /// Indicates whether the sweep is repeated (true) or is one-shot (false).
    /// </summary>
    public System.Boolean? SweepRepeat {
      get {
        return _SweepRepeat;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaSignalGeneratorBase)o).SetSweepRepeat(value.Value));
      }
    }

    private System.Boolean? _Generating;

    private event EventHandler<System.Boolean> _GeneratingChanged;
    private void OnGeneratingChanged(System.Boolean v) {
      _Generating = v;
      OnPropertyChanged("Generating");
      var handler = _GeneratingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Generating changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchGenerating" /> to update
    /// the value of Generating once.
    /// </remarks>
    public event EventHandler<System.Boolean> GeneratingChanged
    {
      add {
        lock (EventLock) {
          _GeneratingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _GeneratingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Generating" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnGeneratingChanged" />.
    /// </remarks>
    public async Task FetchGenerating() {
      object tmp = await ((OcaSignalGeneratorBase)o).TryGetGenerating();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnGeneratingChanged(ret);
    }

    /// <summary>
    /// Read-only property that indicates whether the generator is producing
    /// output (true) or not (false).
    /// </summary>
    public System.Boolean? Generating {
      get {
        return _Generating;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnFrequency1Changed(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnFrequency2Changed(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLevelChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaWaveformType tmp;
        EncodersOcaWaveformType.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnWaveformChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaSweepType tmp;
        EncodersOcaSweepType.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSweepTypeChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSweepTimeChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSweepRepeatChanged(tmp);
        }

        return;
      }

      if (index == 8) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnGeneratingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Frequency1" />, <see cref="Frequency2" />, <see cref="Level" />, <see cref="Waveform" />, <see cref="SweepType" />, <see cref="SweepTime" />, <see cref="SweepRepeat" />, <see cref="Generating" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Frequency1"))
        ret.Add(FetchFrequency1());
      if (blacklist == null || !blacklist.Contains("Frequency2"))
        ret.Add(FetchFrequency2());
      if (blacklist == null || !blacklist.Contains("Level"))
        ret.Add(FetchLevel());
      if (blacklist == null || !blacklist.Contains("Waveform"))
        ret.Add(FetchWaveform());
      if (blacklist == null || !blacklist.Contains("SweepType"))
        ret.Add(FetchSweepType());
      if (blacklist == null || !blacklist.Contains("SweepTime"))
        ret.Add(FetchSweepTime());
      if (blacklist == null || !blacklist.Contains("SweepRepeat"))
        ret.Add(FetchSweepRepeat());
      if (blacklist == null || !blacklist.Contains("Generating"))
        ret.Add(FetchGenerating());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Frequency1", Frequency1);
      ret.Add("Frequency2", Frequency2);
      ret.Add("Level", Level);
      ret.Add("Waveform", Waveform);
      ret.Add("SweepType", SweepType);
      ret.Add("SweepTime", SweepTime);
      ret.Add("SweepRepeat", SweepRepeat);
      ret.Add("Generating", Generating);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSignalGeneratorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSignalGenerator" /> object. This
  /// is usually created by calling <see cref="OcaSignalGenerator.FetchProperties" />.
  /// </summary>
  public class OcaSignalGeneratorProperties : OcaSignalGeneratorPropertiesBase, IRemoteProperties<OcaSignalGenerator>
  {
    /// <summary>
    /// Returns the <see cref="OcaSignalGenerator" /> object this properties object represents.
    /// </summary>
    public OcaSignalGenerator GetObject() {
      return (OcaSignalGenerator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSignalGeneratorProperties(OcaSignalGenerator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSignalInput" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSignalInputProperties" />.
  /// </summary>
  public class OcaSignalInputPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 18 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSignalInputPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSignalInput" /> object. This
  /// is usually created by calling <see cref="OcaSignalInput.FetchProperties" />.
  /// </summary>
  public class OcaSignalInputProperties : OcaSignalInputPropertiesBase, IRemoteProperties<OcaSignalInput>
  {
    /// <summary>
    /// Returns the <see cref="OcaSignalInput" /> object this properties object represents.
    /// </summary>
    public OcaSignalInput GetObject() {
      return (OcaSignalInput)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSignalInputProperties(OcaSignalInput o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSignalOutput" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSignalOutputProperties" />.
  /// </summary>
  public class OcaSignalOutputPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 19 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSignalOutputPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSignalOutput" /> object. This
  /// is usually created by calling <see cref="OcaSignalOutput.FetchProperties" />.
  /// </summary>
  public class OcaSignalOutputProperties : OcaSignalOutputPropertiesBase, IRemoteProperties<OcaSignalOutput>
  {
    /// <summary>
    /// Returns the <see cref="OcaSignalOutput" /> object this properties object represents.
    /// </summary>
    public OcaSignalOutput GetObject() {
      return (OcaSignalOutput)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSignalOutputProperties(OcaSignalOutput o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaTemperatureActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaTemperatureActuatorProperties" />.
  /// </summary>
  public class OcaTemperatureActuatorPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 20 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Temperature;

    /// <summary>Minimum value of <see cref="Temperature" /></summary>
    public System.Single? MinTemperature;

    /// <summary>Maximum value of <see cref="Temperature" /></summary>
    public System.Single? MaxTemperature;

    private event EventHandler<System.Single> _TemperatureChanged;
    private void OnTemperatureChanged(System.Single v) {
      _Temperature = v;
      OnPropertyChanged("Temperature");
      var handler = _TemperatureChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Temperature changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTemperature" /> to update
    /// the value of Temperature once.
    /// </remarks>
    public event EventHandler<System.Single> TemperatureChanged
    {
      add {
        lock (EventLock) {
          _TemperatureChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TemperatureChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Temperature" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTemperatureChanged" />.
    /// </remarks>
    public async Task FetchTemperature() {
      object tmp = await ((OcaTemperatureActuatorBase)o).TryGetTemperature();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnTemperatureChanged(ret.Item1);
      if (ret.Count > 1)
        MinTemperature = ret.Item2;
      if (ret.Count > 2)
        MaxTemperature = ret.Item3;
    }

    /// <summary>
    /// The temperature.
    /// </summary>
    public System.Single? Temperature {
      get {
        return _Temperature;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaTemperatureActuatorBase)o).SetTemperature(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTemperatureChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Temperature" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Temperature"))
        ret.Add(FetchTemperature());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Temperature", Temperature);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTemperatureActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaTemperatureActuator" /> object. This
  /// is usually created by calling <see cref="OcaTemperatureActuator.FetchProperties" />.
  /// </summary>
  public class OcaTemperatureActuatorProperties : OcaTemperatureActuatorPropertiesBase, IRemoteProperties<OcaTemperatureActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaTemperatureActuator" /> object this properties object represents.
    /// </summary>
    public OcaTemperatureActuator GetObject() {
      return (OcaTemperatureActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTemperatureActuatorProperties(OcaTemperatureActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaIdentificationActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaIdentificationActuatorProperties" />.
  /// </summary>
  public class OcaIdentificationActuatorPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 21 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Boolean? _Active;

    private event EventHandler<System.Boolean> _ActiveChanged;
    private void OnActiveChanged(System.Boolean v) {
      _Active = v;
      OnPropertyChanged("Active");
      var handler = _ActiveChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Active changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchActive" /> to update
    /// the value of Active once.
    /// </remarks>
    public event EventHandler<System.Boolean> ActiveChanged
    {
      add {
        lock (EventLock) {
          _ActiveChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ActiveChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Active" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnActiveChanged" />.
    /// </remarks>
    public async Task FetchActive() {
      object tmp = await ((OcaIdentificationActuatorBase)o).TryGetActive();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnActiveChanged(ret);
    }

    /// <summary>
    /// True iff indicator is active.
    /// </summary>
    public System.Boolean? Active {
      get {
        return _Active;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaIdentificationActuatorBase)o).SetActive(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnActiveChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Active" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Active"))
        ret.Add(FetchActive());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Active", Active);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaIdentificationActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaIdentificationActuator" /> object. This
  /// is usually created by calling <see cref="OcaIdentificationActuator.FetchProperties" />.
  /// </summary>
  public class OcaIdentificationActuatorProperties : OcaIdentificationActuatorPropertiesBase, IRemoteProperties<OcaIdentificationActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaIdentificationActuator" /> object this properties object represents.
    /// </summary>
    public OcaIdentificationActuator GetObject() {
      return (OcaIdentificationActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaIdentificationActuatorProperties(OcaIdentificationActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSummingPoint" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSummingPointProperties" />.
  /// </summary>
  public class OcaSummingPointPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 22 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSummingPointPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSummingPoint" /> object. This
  /// is usually created by calling <see cref="OcaSummingPoint.FetchProperties" />.
  /// </summary>
  public class OcaSummingPointProperties : OcaSummingPointPropertiesBase, IRemoteProperties<OcaSummingPoint>
  {
    /// <summary>
    /// Returns the <see cref="OcaSummingPoint" /> object this properties object represents.
    /// </summary>
    public OcaSummingPoint GetObject() {
      return (OcaSummingPoint)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSummingPointProperties(OcaSummingPoint o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaActuatorProperties" />.
  /// </summary>
  public class OcaActuatorPropertiesBase : OcaWorkerPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaActuator" /> object. This
  /// is usually created by calling <see cref="OcaActuator.FetchProperties" />.
  /// </summary>
  public class OcaActuatorProperties : OcaActuatorPropertiesBase, IRemoteProperties<OcaActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaActuator" /> object this properties object represents.
    /// </summary>
    public OcaActuator GetObject() {
      return (OcaActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaActuatorProperties(OcaActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBooleanActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBooleanActuatorProperties" />.
  /// </summary>
  public class OcaBooleanActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Boolean? _Setting;

    private event EventHandler<System.Boolean> _SettingChanged;
    private void OnSettingChanged(System.Boolean v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.Boolean> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaBooleanActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnSettingChanged(ret);
    }

    /// <summary>
    /// Boolean setting.
    /// </summary>
    public System.Boolean? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaBooleanActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBooleanActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBooleanActuator" /> object. This
  /// is usually created by calling <see cref="OcaBooleanActuator.FetchProperties" />.
  /// </summary>
  public class OcaBooleanActuatorProperties : OcaBooleanActuatorPropertiesBase, IRemoteProperties<OcaBooleanActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaBooleanActuator" /> object this properties object represents.
    /// </summary>
    public OcaBooleanActuator GetObject() {
      return (OcaBooleanActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBooleanActuatorProperties(OcaBooleanActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt8Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt8ActuatorProperties" />.
  /// </summary>
  public class OcaInt8ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.SByte? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.SByte? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.SByte? MaxSetting;

    private event EventHandler<System.SByte> _SettingChanged;
    private void OnSettingChanged(System.SByte v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.SByte> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaInt8ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.SByte, System.SByte, System.SByte>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Int8 setting.
    /// </summary>
    public System.SByte? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaInt8ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.SByte tmp;
        OCP1.DecodeInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt8ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt8Actuator" /> object. This
  /// is usually created by calling <see cref="OcaInt8Actuator.FetchProperties" />.
  /// </summary>
  public class OcaInt8ActuatorProperties : OcaInt8ActuatorPropertiesBase, IRemoteProperties<OcaInt8Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt8Actuator" /> object this properties object represents.
    /// </summary>
    public OcaInt8Actuator GetObject() {
      return (OcaInt8Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt8ActuatorProperties(OcaInt8Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt16Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt16ActuatorProperties" />.
  /// </summary>
  public class OcaInt16ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 3 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Int16? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.Int16? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.Int16? MaxSetting;

    private event EventHandler<System.Int16> _SettingChanged;
    private void OnSettingChanged(System.Int16 v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.Int16> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaInt16ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Int16, System.Int16, System.Int16>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Int16 setting.
    /// </summary>
    public System.Int16? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaInt16ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Int16 tmp;
        OCP1.DecodeInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt16ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt16Actuator" /> object. This
  /// is usually created by calling <see cref="OcaInt16Actuator.FetchProperties" />.
  /// </summary>
  public class OcaInt16ActuatorProperties : OcaInt16ActuatorPropertiesBase, IRemoteProperties<OcaInt16Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt16Actuator" /> object this properties object represents.
    /// </summary>
    public OcaInt16Actuator GetObject() {
      return (OcaInt16Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt16ActuatorProperties(OcaInt16Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt32Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt32ActuatorProperties" />.
  /// </summary>
  public class OcaInt32ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 4 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Int32? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.Int32? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.Int32? MaxSetting;

    private event EventHandler<System.Int32> _SettingChanged;
    private void OnSettingChanged(System.Int32 v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.Int32> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaInt32ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Int32, System.Int32, System.Int32>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Int32 setting.
    /// </summary>
    public System.Int32? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaInt32ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Int32 tmp;
        OCP1.DecodeInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt32ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt32Actuator" /> object. This
  /// is usually created by calling <see cref="OcaInt32Actuator.FetchProperties" />.
  /// </summary>
  public class OcaInt32ActuatorProperties : OcaInt32ActuatorPropertiesBase, IRemoteProperties<OcaInt32Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt32Actuator" /> object this properties object represents.
    /// </summary>
    public OcaInt32Actuator GetObject() {
      return (OcaInt32Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt32ActuatorProperties(OcaInt32Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt64Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt64ActuatorProperties" />.
  /// </summary>
  public class OcaInt64ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 5 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Int64? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.Int64? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.Int64? MaxSetting;

    private event EventHandler<System.Int64> _SettingChanged;
    private void OnSettingChanged(System.Int64 v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.Int64> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaInt64ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Int64, System.Int64, System.Int64>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Int64 setting.
    /// </summary>
    public System.Int64? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaInt64ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Int64 tmp;
        OCP1.DecodeInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt64ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt64Actuator" /> object. This
  /// is usually created by calling <see cref="OcaInt64Actuator.FetchProperties" />.
  /// </summary>
  public class OcaInt64ActuatorProperties : OcaInt64ActuatorPropertiesBase, IRemoteProperties<OcaInt64Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt64Actuator" /> object this properties object represents.
    /// </summary>
    public OcaInt64Actuator GetObject() {
      return (OcaInt64Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt64ActuatorProperties(OcaInt64Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaUint8Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaUint8ActuatorProperties" />.
  /// </summary>
  public class OcaUint8ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 6 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Byte? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.Byte? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.Byte? MaxSetting;

    private event EventHandler<System.Byte> _SettingChanged;
    private void OnSettingChanged(System.Byte v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.Byte> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaUint8ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Byte, System.Byte, System.Byte>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Uint8 setting.
    /// </summary>
    public System.Byte? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaUint8ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint8ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaUint8Actuator" /> object. This
  /// is usually created by calling <see cref="OcaUint8Actuator.FetchProperties" />.
  /// </summary>
  public class OcaUint8ActuatorProperties : OcaUint8ActuatorPropertiesBase, IRemoteProperties<OcaUint8Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaUint8Actuator" /> object this properties object represents.
    /// </summary>
    public OcaUint8Actuator GetObject() {
      return (OcaUint8Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint8ActuatorProperties(OcaUint8Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaUint16Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaUint16ActuatorProperties" />.
  /// </summary>
  public class OcaUint16ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 7 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt16? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.UInt16? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.UInt16? MaxSetting;

    private event EventHandler<System.UInt16> _SettingChanged;
    private void OnSettingChanged(System.UInt16 v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.UInt16> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaUint16ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt16, System.UInt16, System.UInt16>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Uint16 setting.
    /// </summary>
    public System.UInt16? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaUint16ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint16ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaUint16Actuator" /> object. This
  /// is usually created by calling <see cref="OcaUint16Actuator.FetchProperties" />.
  /// </summary>
  public class OcaUint16ActuatorProperties : OcaUint16ActuatorPropertiesBase, IRemoteProperties<OcaUint16Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaUint16Actuator" /> object this properties object represents.
    /// </summary>
    public OcaUint16Actuator GetObject() {
      return (OcaUint16Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint16ActuatorProperties(OcaUint16Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaUint32Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaUint32ActuatorProperties" />.
  /// </summary>
  public class OcaUint32ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 8 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt32? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.UInt32? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.UInt32? MaxSetting;

    private event EventHandler<System.UInt32> _SettingChanged;
    private void OnSettingChanged(System.UInt32 v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.UInt32> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaUint32ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt32, System.UInt32, System.UInt32>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Uint32 setting.
    /// </summary>
    public System.UInt32? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaUint32ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint32ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaUint32Actuator" /> object. This
  /// is usually created by calling <see cref="OcaUint32Actuator.FetchProperties" />.
  /// </summary>
  public class OcaUint32ActuatorProperties : OcaUint32ActuatorPropertiesBase, IRemoteProperties<OcaUint32Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaUint32Actuator" /> object this properties object represents.
    /// </summary>
    public OcaUint32Actuator GetObject() {
      return (OcaUint32Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint32ActuatorProperties(OcaUint32Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaUint64Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaUint64ActuatorProperties" />.
  /// </summary>
  public class OcaUint64ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 9 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt64? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.UInt64? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.UInt64? MaxSetting;

    private event EventHandler<System.UInt64> _SettingChanged;
    private void OnSettingChanged(System.UInt64 v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.UInt64> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaUint64ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt64, System.UInt64, System.UInt64>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Uint64 setting.
    /// </summary>
    public System.UInt64? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaUint64ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt64 tmp;
        OCP1.DecodeUInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint64ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaUint64Actuator" /> object. This
  /// is usually created by calling <see cref="OcaUint64Actuator.FetchProperties" />.
  /// </summary>
  public class OcaUint64ActuatorProperties : OcaUint64ActuatorPropertiesBase, IRemoteProperties<OcaUint64Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaUint64Actuator" /> object this properties object represents.
    /// </summary>
    public OcaUint64Actuator GetObject() {
      return (OcaUint64Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint64ActuatorProperties(OcaUint64Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFloat32Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFloat32ActuatorProperties" />.
  /// </summary>
  public class OcaFloat32ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 10 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.Single? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.Single? MaxSetting;

    private event EventHandler<System.Single> _SettingChanged;
    private void OnSettingChanged(System.Single v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.Single> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaFloat32ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Float32 setting.
    /// </summary>
    public System.Single? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFloat32ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat32ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFloat32Actuator" /> object. This
  /// is usually created by calling <see cref="OcaFloat32Actuator.FetchProperties" />.
  /// </summary>
  public class OcaFloat32ActuatorProperties : OcaFloat32ActuatorPropertiesBase, IRemoteProperties<OcaFloat32Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaFloat32Actuator" /> object this properties object represents.
    /// </summary>
    public OcaFloat32Actuator GetObject() {
      return (OcaFloat32Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat32ActuatorProperties(OcaFloat32Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFloat64Actuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFloat64ActuatorProperties" />.
  /// </summary>
  public class OcaFloat64ActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 11 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Double? _Setting;

    /// <summary>Minimum value of <see cref="Setting" /></summary>
    public System.Double? MinSetting;

    /// <summary>Maximum value of <see cref="Setting" /></summary>
    public System.Double? MaxSetting;

    private event EventHandler<System.Double> _SettingChanged;
    private void OnSettingChanged(System.Double v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.Double> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaFloat64ActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Double, System.Double, System.Double>)tmp;

      OnSettingChanged(ret.Item1);
      if (ret.Count > 1)
        MinSetting = ret.Item2;
      if (ret.Count > 2)
        MaxSetting = ret.Item3;
    }

    /// <summary>
    /// Float64 value.
    /// </summary>
    public System.Double? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaFloat64ActuatorBase)o).SetSetting(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat64ActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFloat64Actuator" /> object. This
  /// is usually created by calling <see cref="OcaFloat64Actuator.FetchProperties" />.
  /// </summary>
  public class OcaFloat64ActuatorProperties : OcaFloat64ActuatorPropertiesBase, IRemoteProperties<OcaFloat64Actuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaFloat64Actuator" /> object this properties object represents.
    /// </summary>
    public OcaFloat64Actuator GetObject() {
      return (OcaFloat64Actuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat64ActuatorProperties(OcaFloat64Actuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaStringActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaStringActuatorProperties" />.
  /// </summary>
  public class OcaStringActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 12 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.String _Setting;

    private event EventHandler<System.String> _SettingChanged;
    private void OnSettingChanged(System.String v) {
      _Setting = v;
      OnPropertyChanged("Setting");
      var handler = _SettingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Setting changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSetting" /> to update
    /// the value of Setting once.
    /// </remarks>
    public event EventHandler<System.String> SettingChanged
    {
      add {
        lock (EventLock) {
          _SettingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SettingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Setting" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSettingChanged" />.
    /// </remarks>
    public async Task FetchSetting() {
      object tmp = await ((OcaStringActuatorBase)o).TryGetSetting();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnSettingChanged(ret);
    }

    /// <summary>
    /// Value.
    /// </summary>
    public System.String Setting {
      get {
        return _Setting;
      }
      set {
        HandleAsyncError(((OcaStringActuatorBase)o).SetSetting(value));
      }
    }

    private System.UInt16? _MaxLen;

    private event EventHandler<System.UInt16> _MaxLenChanged;
    private void OnMaxLenChanged(System.UInt16 v) {
      _MaxLen = v;
      OnPropertyChanged("MaxLen");
      var handler = _MaxLenChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MaxLen changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMaxLen" /> to update
    /// the value of MaxLen once.
    /// </remarks>
    public event EventHandler<System.UInt16> MaxLenChanged
    {
      add {
        lock (EventLock) {
          _MaxLenChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MaxLenChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MaxLen" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMaxLenChanged" />.
    /// </remarks>
    public async Task FetchMaxLen() {
      object tmp = await ((OcaStringActuatorBase)o).TryGetMaxLen();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnMaxLenChanged(ret);
    }

    /// <summary>
    /// Maximum string length that this object can accept.
    /// </summary>
    public System.UInt16? MaxLen {
      get {
        return _MaxLen;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSettingChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMaxLenChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Setting" />, <see cref="MaxLen" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Setting"))
        ret.Add(FetchSetting());
      if (blacklist == null || !blacklist.Contains("MaxLen"))
        ret.Add(FetchMaxLen());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Setting", Setting);
      ret.Add("MaxLen", MaxLen);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStringActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaStringActuator" /> object. This
  /// is usually created by calling <see cref="OcaStringActuator.FetchProperties" />.
  /// </summary>
  public class OcaStringActuatorProperties : OcaStringActuatorPropertiesBase, IRemoteProperties<OcaStringActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaStringActuator" /> object this properties object represents.
    /// </summary>
    public OcaStringActuator GetObject() {
      return (OcaStringActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStringActuatorProperties(OcaStringActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBitstringActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBitstringActuatorProperties" />.
  /// </summary>
  public class OcaBitstringActuatorPropertiesBase : OcaBasicActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 13 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private BitArray _Bitstring;

    private event EventHandler<BitArray> _BitstringChanged;
    private void OnBitstringChanged(BitArray v) {
      _Bitstring = v;
      OnPropertyChanged("Bitstring");
      var handler = _BitstringChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Bitstring changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchBitstring" /> to update
    /// the value of Bitstring once.
    /// </remarks>
    public event EventHandler<BitArray> BitstringChanged
    {
      add {
        lock (EventLock) {
          _BitstringChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _BitstringChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Bitstring" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnBitstringChanged" />.
    /// </remarks>
    public async Task FetchBitstring() {
      object tmp = await ((OcaBitstringActuatorBase)o).TryGetBitstring();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (BitArray)tmp;
      OnBitstringChanged(ret);
    }

    /// <summary>
    /// The bitstring data.
    /// </summary>
    public BitArray Bitstring {
      get {
        return _Bitstring;
      }
      set {
        HandleAsyncError(((OcaBitstringActuatorBase)o).SetBitstring(value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        BitArray tmp;
        OCP1.DecodeBitstring(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnBitstringChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Bitstring" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Bitstring"))
        ret.Add(FetchBitstring());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Bitstring", Bitstring);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBitstringActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBitstringActuator" /> object. This
  /// is usually created by calling <see cref="OcaBitstringActuator.FetchProperties" />.
  /// </summary>
  public class OcaBitstringActuatorProperties : OcaBitstringActuatorPropertiesBase, IRemoteProperties<OcaBitstringActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaBitstringActuator" /> object this properties object represents.
    /// </summary>
    public OcaBitstringActuator GetObject() {
      return (OcaBitstringActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBitstringActuatorProperties(OcaBitstringActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBasicActuator" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBasicActuatorProperties" />.
  /// </summary>
  public class OcaBasicActuatorPropertiesBase : OcaActuatorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBasicActuatorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBasicActuator" /> object. This
  /// is usually created by calling <see cref="OcaBasicActuator.FetchProperties" />.
  /// </summary>
  public class OcaBasicActuatorProperties : OcaBasicActuatorPropertiesBase, IRemoteProperties<OcaBasicActuator>
  {
    /// <summary>
    /// Returns the <see cref="OcaBasicActuator" /> object this properties object represents.
    /// </summary>
    public OcaBasicActuator GetObject() {
      return (OcaBasicActuator)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBasicActuatorProperties(OcaBasicActuator o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaAudioLevelSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaAudioLevelSensorProperties" />.
  /// </summary>
  public class OcaAudioLevelSensorPropertiesBase : OcaLevelSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 2, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaLevelMeterLaw? _Law;

    private event EventHandler<OcaLevelMeterLaw> _LawChanged;
    private void OnLawChanged(OcaLevelMeterLaw v) {
      _Law = v;
      OnPropertyChanged("Law");
      var handler = _LawChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Law changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLaw" /> to update
    /// the value of Law once.
    /// </remarks>
    public event EventHandler<OcaLevelMeterLaw> LawChanged
    {
      add {
        lock (EventLock) {
          _LawChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LawChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Law" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLawChanged" />.
    /// </remarks>
    public async Task FetchLaw() {
      object tmp = await ((OcaAudioLevelSensorBase)o).TryGetLaw();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaLevelMeterLaw)tmp;
      OnLawChanged(ret);
    }

    /// <summary>
    /// Enum that defines metering algorithm, including averaging
    /// characteristics and, in some cases, reference level. Readonly in some
    /// objects.
    /// </summary>
    public OcaLevelMeterLaw? Law {
      get {
        return _Law;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaAudioLevelSensorBase)o).SetLaw(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaLevelMeterLaw tmp;
        EncodersOcaLevelMeterLaw.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLawChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Law" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Law"))
        ret.Add(FetchLaw());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Law", Law);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaAudioLevelSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaAudioLevelSensor" /> object. This
  /// is usually created by calling <see cref="OcaAudioLevelSensor.FetchProperties" />.
  /// </summary>
  public class OcaAudioLevelSensorProperties : OcaAudioLevelSensorPropertiesBase, IRemoteProperties<OcaAudioLevelSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaAudioLevelSensor" /> object this properties object represents.
    /// </summary>
    public OcaAudioLevelSensor GetObject() {
      return (OcaAudioLevelSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaAudioLevelSensorProperties(OcaAudioLevelSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaLevelSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaLevelSensorProperties" />.
  /// </summary>
  public class OcaLevelSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaLevelSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// dB reading.
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaLevelSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaLevelSensor" /> object. This
  /// is usually created by calling <see cref="OcaLevelSensor.FetchProperties" />.
  /// </summary>
  public class OcaLevelSensorProperties : OcaLevelSensorPropertiesBase, IRemoteProperties<OcaLevelSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaLevelSensor" /> object this properties object represents.
    /// </summary>
    public OcaLevelSensor GetObject() {
      return (OcaLevelSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaLevelSensorProperties(OcaLevelSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaTimeIntervalSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaTimeIntervalSensorProperties" />.
  /// </summary>
  public class OcaTimeIntervalSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 3 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaTimeIntervalSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Time interval reading.
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTimeIntervalSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaTimeIntervalSensor" /> object. This
  /// is usually created by calling <see cref="OcaTimeIntervalSensor.FetchProperties" />.
  /// </summary>
  public class OcaTimeIntervalSensorProperties : OcaTimeIntervalSensorPropertiesBase, IRemoteProperties<OcaTimeIntervalSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaTimeIntervalSensor" /> object this properties object represents.
    /// </summary>
    public OcaTimeIntervalSensor GetObject() {
      return (OcaTimeIntervalSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTimeIntervalSensorProperties(OcaTimeIntervalSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFrequencySensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFrequencySensorProperties" />.
  /// </summary>
  public class OcaFrequencySensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 4 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaFrequencySensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Frequency value.
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFrequencySensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFrequencySensor" /> object. This
  /// is usually created by calling <see cref="OcaFrequencySensor.FetchProperties" />.
  /// </summary>
  public class OcaFrequencySensorProperties : OcaFrequencySensorPropertiesBase, IRemoteProperties<OcaFrequencySensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaFrequencySensor" /> object this properties object represents.
    /// </summary>
    public OcaFrequencySensor GetObject() {
      return (OcaFrequencySensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFrequencySensorProperties(OcaFrequencySensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaTemperatureSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaTemperatureSensorProperties" />.
  /// </summary>
  public class OcaTemperatureSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 5 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaTemperatureSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Temperature value (Celsius).
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTemperatureSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaTemperatureSensor" /> object. This
  /// is usually created by calling <see cref="OcaTemperatureSensor.FetchProperties" />.
  /// </summary>
  public class OcaTemperatureSensorProperties : OcaTemperatureSensorPropertiesBase, IRemoteProperties<OcaTemperatureSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaTemperatureSensor" /> object this properties object represents.
    /// </summary>
    public OcaTemperatureSensor GetObject() {
      return (OcaTemperatureSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTemperatureSensorProperties(OcaTemperatureSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaIdentificationSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaIdentificationSensorProperties" />.
  /// </summary>
  public class OcaIdentificationSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 6 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaIdentificationSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaIdentificationSensor" /> object. This
  /// is usually created by calling <see cref="OcaIdentificationSensor.FetchProperties" />.
  /// </summary>
  public class OcaIdentificationSensorProperties : OcaIdentificationSensorPropertiesBase, IRemoteProperties<OcaIdentificationSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaIdentificationSensor" /> object this properties object represents.
    /// </summary>
    public OcaIdentificationSensor GetObject() {
      return (OcaIdentificationSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaIdentificationSensorProperties(OcaIdentificationSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaVoltageSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaVoltageSensorProperties" />.
  /// </summary>
  public class OcaVoltageSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 7 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaVoltageSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Voltage value (volts).
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaVoltageSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaVoltageSensor" /> object. This
  /// is usually created by calling <see cref="OcaVoltageSensor.FetchProperties" />.
  /// </summary>
  public class OcaVoltageSensorProperties : OcaVoltageSensorPropertiesBase, IRemoteProperties<OcaVoltageSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaVoltageSensor" /> object this properties object represents.
    /// </summary>
    public OcaVoltageSensor GetObject() {
      return (OcaVoltageSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaVoltageSensorProperties(OcaVoltageSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaCurrentSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaCurrentSensorProperties" />.
  /// </summary>
  public class OcaCurrentSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 8 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaCurrentSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Current value (amperes).
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaCurrentSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaCurrentSensor" /> object. This
  /// is usually created by calling <see cref="OcaCurrentSensor.FetchProperties" />.
  /// </summary>
  public class OcaCurrentSensorProperties : OcaCurrentSensorPropertiesBase, IRemoteProperties<OcaCurrentSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaCurrentSensor" /> object this properties object represents.
    /// </summary>
    public OcaCurrentSensor GetObject() {
      return (OcaCurrentSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaCurrentSensorProperties(OcaCurrentSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaImpedanceSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaImpedanceSensorProperties" />.
  /// </summary>
  public class OcaImpedanceSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 9 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private OcaImpedance? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public OcaImpedance? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public OcaImpedance? MaxReading;

    private event EventHandler<OcaImpedance> _ReadingChanged;
    private void OnReadingChanged(OcaImpedance v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<OcaImpedance> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaImpedanceSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<OcaImpedance, OcaImpedance, OcaImpedance>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Impedance value (magnitude and phase).
    /// </summary>
    public OcaImpedance? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaImpedance tmp;
        OcaImpedance.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaImpedanceSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaImpedanceSensor" /> object. This
  /// is usually created by calling <see cref="OcaImpedanceSensor.FetchProperties" />.
  /// </summary>
  public class OcaImpedanceSensorProperties : OcaImpedanceSensorPropertiesBase, IRemoteProperties<OcaImpedanceSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaImpedanceSensor" /> object this properties object represents.
    /// </summary>
    public OcaImpedanceSensor GetObject() {
      return (OcaImpedanceSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaImpedanceSensorProperties(OcaImpedanceSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaGainSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaGainSensorProperties" />.
  /// </summary>
  public class OcaGainSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 10 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property. This is a new class in AES70-2018,
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaGainSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Gain in dB
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaGainSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaGainSensor" /> object. This
  /// is usually created by calling <see cref="OcaGainSensor.FetchProperties" />.
  /// </summary>
  public class OcaGainSensorProperties : OcaGainSensorPropertiesBase, IRemoteProperties<OcaGainSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaGainSensor" /> object this properties object represents.
    /// </summary>
    public OcaGainSensor GetObject() {
      return (OcaGainSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaGainSensorProperties(OcaGainSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSensorProperties" />.
  /// </summary>
  public class OcaSensorPropertiesBase : OcaWorkerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaSensorReadingState? _ReadingState;

    private event EventHandler<OcaSensorReadingState> _ReadingStateChanged;
    private void OnReadingStateChanged(OcaSensorReadingState v) {
      _ReadingState = v;
      OnPropertyChanged("ReadingState");
      var handler = _ReadingStateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ReadingState changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReadingState" /> to update
    /// the value of ReadingState once.
    /// </remarks>
    public event EventHandler<OcaSensorReadingState> ReadingStateChanged
    {
      add {
        lock (EventLock) {
          _ReadingStateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingStateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ReadingState" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingStateChanged" />.
    /// </remarks>
    public async Task FetchReadingState() {
      object tmp = await ((OcaSensorBase)o).TryGetReadingState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaSensorReadingState)tmp;
      OnReadingStateChanged(ret);
    }

    /// <summary>
    /// Enum that describes whether current reading value is valid and if not,
    /// why not. Readonly.
    /// </summary>
    public OcaSensorReadingState? ReadingState {
      get {
        return _ReadingState;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaSensorReadingState tmp;
        EncodersOcaSensorReadingState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingStateChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ReadingState" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ReadingState"))
        ret.Add(FetchReadingState());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ReadingState", ReadingState);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSensor" /> object. This
  /// is usually created by calling <see cref="OcaSensor.FetchProperties" />.
  /// </summary>
  public class OcaSensorProperties : OcaSensorPropertiesBase, IRemoteProperties<OcaSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaSensor" /> object this properties object represents.
    /// </summary>
    public OcaSensor GetObject() {
      return (OcaSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSensorProperties(OcaSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBooleanSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBooleanSensorProperties" />.
  /// </summary>
  public class OcaBooleanSensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Boolean? _Reading;

    private event EventHandler<System.Boolean> _ReadingChanged;
    private void OnReadingChanged(System.Boolean v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Boolean> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaBooleanSensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnReadingChanged(ret);
    }

    /// <summary>
    /// Boolean reading.
    /// </summary>
    public System.Boolean? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBooleanSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBooleanSensor" /> object. This
  /// is usually created by calling <see cref="OcaBooleanSensor.FetchProperties" />.
  /// </summary>
  public class OcaBooleanSensorProperties : OcaBooleanSensorPropertiesBase, IRemoteProperties<OcaBooleanSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaBooleanSensor" /> object this properties object represents.
    /// </summary>
    public OcaBooleanSensor GetObject() {
      return (OcaBooleanSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBooleanSensorProperties(OcaBooleanSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt8Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt8SensorProperties" />.
  /// </summary>
  public class OcaInt8SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.SByte? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.SByte? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.SByte? MaxReading;

    private event EventHandler<System.SByte> _ReadingChanged;
    private void OnReadingChanged(System.SByte v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.SByte> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaInt8SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.SByte, System.SByte, System.SByte>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Int8 reading.
    /// </summary>
    public System.SByte? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.SByte tmp;
        OCP1.DecodeInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt8SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt8Sensor" /> object. This
  /// is usually created by calling <see cref="OcaInt8Sensor.FetchProperties" />.
  /// </summary>
  public class OcaInt8SensorProperties : OcaInt8SensorPropertiesBase, IRemoteProperties<OcaInt8Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt8Sensor" /> object this properties object represents.
    /// </summary>
    public OcaInt8Sensor GetObject() {
      return (OcaInt8Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt8SensorProperties(OcaInt8Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt16Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt16SensorProperties" />.
  /// </summary>
  public class OcaInt16SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 3 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Int16? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Int16? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Int16? MaxReading;

    private event EventHandler<System.Int16> _ReadingChanged;
    private void OnReadingChanged(System.Int16 v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Int16> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaInt16SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Int16, System.Int16, System.Int16>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Int16 reading.
    /// </summary>
    public System.Int16? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Int16 tmp;
        OCP1.DecodeInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt16SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt16Sensor" /> object. This
  /// is usually created by calling <see cref="OcaInt16Sensor.FetchProperties" />.
  /// </summary>
  public class OcaInt16SensorProperties : OcaInt16SensorPropertiesBase, IRemoteProperties<OcaInt16Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt16Sensor" /> object this properties object represents.
    /// </summary>
    public OcaInt16Sensor GetObject() {
      return (OcaInt16Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt16SensorProperties(OcaInt16Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt32Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt32SensorProperties" />.
  /// </summary>
  public class OcaInt32SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 4 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Int32? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Int32? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Int32? MaxReading;

    private event EventHandler<System.Int32> _ReadingChanged;
    private void OnReadingChanged(System.Int32 v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Int32> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaInt32SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Int32, System.Int32, System.Int32>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Int32 reading.
    /// </summary>
    public System.Int32? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Int32 tmp;
        OCP1.DecodeInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt32SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt32Sensor" /> object. This
  /// is usually created by calling <see cref="OcaInt32Sensor.FetchProperties" />.
  /// </summary>
  public class OcaInt32SensorProperties : OcaInt32SensorPropertiesBase, IRemoteProperties<OcaInt32Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt32Sensor" /> object this properties object represents.
    /// </summary>
    public OcaInt32Sensor GetObject() {
      return (OcaInt32Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt32SensorProperties(OcaInt32Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaInt64Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaInt64SensorProperties" />.
  /// </summary>
  public class OcaInt64SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 5 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Int64? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Int64? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Int64? MaxReading;

    private event EventHandler<System.Int64> _ReadingChanged;
    private void OnReadingChanged(System.Int64 v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Int64> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaInt64SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Int64, System.Int64, System.Int64>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Int64 reading.
    /// </summary>
    public System.Int64? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Int64 tmp;
        OCP1.DecodeInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt64SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaInt64Sensor" /> object. This
  /// is usually created by calling <see cref="OcaInt64Sensor.FetchProperties" />.
  /// </summary>
  public class OcaInt64SensorProperties : OcaInt64SensorPropertiesBase, IRemoteProperties<OcaInt64Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaInt64Sensor" /> object this properties object represents.
    /// </summary>
    public OcaInt64Sensor GetObject() {
      return (OcaInt64Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaInt64SensorProperties(OcaInt64Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaUint8Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaUint8SensorProperties" />.
  /// </summary>
  public class OcaUint8SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 6 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Byte? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Byte? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Byte? MaxReading;

    private event EventHandler<System.Byte> _ReadingChanged;
    private void OnReadingChanged(System.Byte v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Byte> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaUint8SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Byte, System.Byte, System.Byte>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Uint8 reading.
    /// </summary>
    public System.Byte? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint8SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaUint8Sensor" /> object. This
  /// is usually created by calling <see cref="OcaUint8Sensor.FetchProperties" />.
  /// </summary>
  public class OcaUint8SensorProperties : OcaUint8SensorPropertiesBase, IRemoteProperties<OcaUint8Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaUint8Sensor" /> object this properties object represents.
    /// </summary>
    public OcaUint8Sensor GetObject() {
      return (OcaUint8Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint8SensorProperties(OcaUint8Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaUint16Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaUint16SensorProperties" />.
  /// </summary>
  public class OcaUint16SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 7 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt16? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.UInt16? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.UInt16? MaxReading;

    private event EventHandler<System.UInt16> _ReadingChanged;
    private void OnReadingChanged(System.UInt16 v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.UInt16> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaUint16SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt16, System.UInt16, System.UInt16>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Uint16 reading.
    /// </summary>
    public System.UInt16? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint16SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaUint16Sensor" /> object. This
  /// is usually created by calling <see cref="OcaUint16Sensor.FetchProperties" />.
  /// </summary>
  public class OcaUint16SensorProperties : OcaUint16SensorPropertiesBase, IRemoteProperties<OcaUint16Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaUint16Sensor" /> object this properties object represents.
    /// </summary>
    public OcaUint16Sensor GetObject() {
      return (OcaUint16Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint16SensorProperties(OcaUint16Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaUint32Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaUint32SensorProperties" />.
  /// </summary>
  public class OcaUint32SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 8 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt32? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.UInt32? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.UInt32? MaxReading;

    private event EventHandler<System.UInt32> _ReadingChanged;
    private void OnReadingChanged(System.UInt32 v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.UInt32> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaUint32SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.UInt32, System.UInt32, System.UInt32>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Uint32 reading.
    /// </summary>
    public System.UInt32? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint32SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaUint32Sensor" /> object. This
  /// is usually created by calling <see cref="OcaUint32Sensor.FetchProperties" />.
  /// </summary>
  public class OcaUint32SensorProperties : OcaUint32SensorPropertiesBase, IRemoteProperties<OcaUint32Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaUint32Sensor" /> object this properties object represents.
    /// </summary>
    public OcaUint32Sensor GetObject() {
      return (OcaUint32Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaUint32SensorProperties(OcaUint32Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFloat32Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFloat32SensorProperties" />.
  /// </summary>
  public class OcaFloat32SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 10 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Single? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Single? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Single? MaxReading;

    private event EventHandler<System.Single> _ReadingChanged;
    private void OnReadingChanged(System.Single v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Single> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaFloat32SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Float32 reading.
    /// </summary>
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat32SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFloat32Sensor" /> object. This
  /// is usually created by calling <see cref="OcaFloat32Sensor.FetchProperties" />.
  /// </summary>
  public class OcaFloat32SensorProperties : OcaFloat32SensorPropertiesBase, IRemoteProperties<OcaFloat32Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaFloat32Sensor" /> object this properties object represents.
    /// </summary>
    public OcaFloat32Sensor GetObject() {
      return (OcaFloat32Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat32SensorProperties(OcaFloat32Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFloat64Sensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFloat64SensorProperties" />.
  /// </summary>
  public class OcaFloat64SensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 11 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Double? _Reading;

    /// <summary>Minimum value of <see cref="Reading" /></summary>
    public System.Double? MinReading;

    /// <summary>Maximum value of <see cref="Reading" /></summary>
    public System.Double? MaxReading;

    private event EventHandler<System.Double> _ReadingChanged;
    private void OnReadingChanged(System.Double v) {
      _Reading = v;
      OnPropertyChanged("Reading");
      var handler = _ReadingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Reading changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReading" /> to update
    /// the value of Reading once.
    /// </remarks>
    public event EventHandler<System.Double> ReadingChanged
    {
      add {
        lock (EventLock) {
          _ReadingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReadingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Reading" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReadingChanged" />.
    /// </remarks>
    public async Task FetchReading() {
      object tmp = await ((OcaFloat64SensorBase)o).TryGetReading();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Double, System.Double, System.Double>)tmp;

      OnReadingChanged(ret.Item1);
      if (ret.Count > 1)
        MinReading = ret.Item2;
      if (ret.Count > 2)
        MaxReading = ret.Item3;
    }

    /// <summary>
    /// Uint64 reading.
    /// </summary>
    public System.Double? Reading {
      get {
        return _Reading;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReadingChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Reading" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Reading"))
        ret.Add(FetchReading());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Reading", Reading);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat64SensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFloat64Sensor" /> object. This
  /// is usually created by calling <see cref="OcaFloat64Sensor.FetchProperties" />.
  /// </summary>
  public class OcaFloat64SensorProperties : OcaFloat64SensorPropertiesBase, IRemoteProperties<OcaFloat64Sensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaFloat64Sensor" /> object this properties object represents.
    /// </summary>
    public OcaFloat64Sensor GetObject() {
      return (OcaFloat64Sensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFloat64SensorProperties(OcaFloat64Sensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaStringSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaStringSensorProperties" />.
  /// </summary>
  public class OcaStringSensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 12 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.String _String;

    private event EventHandler<System.String> _StringChanged;
    private void OnStringChanged(System.String v) {
      _String = v;
      OnPropertyChanged("String");
      var handler = _StringChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when String changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchString" /> to update
    /// the value of String once.
    /// </remarks>
    public event EventHandler<System.String> StringChanged
    {
      add {
        lock (EventLock) {
          _StringChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StringChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="String" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStringChanged" />.
    /// </remarks>
    public async Task FetchString() {
      object tmp = await ((OcaStringSensorBase)o).TryGetString();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnStringChanged(ret);
    }

    /// <summary>
    /// The string.
    /// </summary>
    public System.String String {
      get {
        return _String;
      }
    }

    private System.UInt16? _MaxLen;

    private event EventHandler<System.UInt16> _MaxLenChanged;
    private void OnMaxLenChanged(System.UInt16 v) {
      _MaxLen = v;
      OnPropertyChanged("MaxLen");
      var handler = _MaxLenChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MaxLen changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMaxLen" /> to update
    /// the value of MaxLen once.
    /// </remarks>
    public event EventHandler<System.UInt16> MaxLenChanged
    {
      add {
        lock (EventLock) {
          _MaxLenChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MaxLenChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MaxLen" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMaxLenChanged" />.
    /// </remarks>
    public async Task FetchMaxLen() {
      object tmp = await ((OcaStringSensorBase)o).TryGetMaxLen();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnMaxLenChanged(ret);
    }

    /// <summary>
    /// Maximum length of the returned string. May be readonly in some
    /// implementations.
    /// </summary>
    public System.UInt16? MaxLen {
      get {
        return _MaxLen;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaStringSensorBase)o).SetMaxLen(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStringChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMaxLenChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="String" />, <see cref="MaxLen" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("String"))
        ret.Add(FetchString());
      if (blacklist == null || !blacklist.Contains("MaxLen"))
        ret.Add(FetchMaxLen());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("String", String);
      ret.Add("MaxLen", MaxLen);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStringSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaStringSensor" /> object. This
  /// is usually created by calling <see cref="OcaStringSensor.FetchProperties" />.
  /// </summary>
  public class OcaStringSensorProperties : OcaStringSensorPropertiesBase, IRemoteProperties<OcaStringSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaStringSensor" /> object this properties object represents.
    /// </summary>
    public OcaStringSensor GetObject() {
      return (OcaStringSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStringSensorProperties(OcaStringSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBitstringSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBitstringSensorProperties" />.
  /// </summary>
  public class OcaBitstringSensorPropertiesBase : OcaBasicSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 13 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private BitArray _BitString;

    private event EventHandler<BitArray> _BitStringChanged;
    private void OnBitStringChanged(BitArray v) {
      _BitString = v;
      OnPropertyChanged("BitString");
      var handler = _BitStringChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when BitString changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchBitString" /> to update
    /// the value of BitString once.
    /// </remarks>
    public event EventHandler<BitArray> BitStringChanged
    {
      add {
        lock (EventLock) {
          _BitStringChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _BitStringChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="BitString" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnBitStringChanged" />.
    /// </remarks>
    public async Task FetchBitString() {
      object tmp = await ((OcaBitstringSensorBase)o).TryGetBitString();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (BitArray)tmp;
      OnBitStringChanged(ret);
    }

    /// <summary>
    /// The bitstring.
    /// </summary>
    public BitArray BitString {
      get {
        return _BitString;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        BitArray tmp;
        OCP1.DecodeBitstring(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnBitStringChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="BitString" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("BitString"))
        ret.Add(FetchBitString());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("BitString", BitString);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBitstringSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBitstringSensor" /> object. This
  /// is usually created by calling <see cref="OcaBitstringSensor.FetchProperties" />.
  /// </summary>
  public class OcaBitstringSensorProperties : OcaBitstringSensorPropertiesBase, IRemoteProperties<OcaBitstringSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaBitstringSensor" /> object this properties object represents.
    /// </summary>
    public OcaBitstringSensor GetObject() {
      return (OcaBitstringSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBitstringSensorProperties(OcaBitstringSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBasicSensor" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBasicSensorProperties" />.
  /// </summary>
  public class OcaBasicSensorPropertiesBase : OcaSensorPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBasicSensorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBasicSensor" /> object. This
  /// is usually created by calling <see cref="OcaBasicSensor.FetchProperties" />.
  /// </summary>
  public class OcaBasicSensorProperties : OcaBasicSensorPropertiesBase, IRemoteProperties<OcaBasicSensor>
  {
    /// <summary>
    /// Returns the <see cref="OcaBasicSensor" /> object this properties object represents.
    /// </summary>
    public OcaBasicSensor GetObject() {
      return (OcaBasicSensor)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBasicSensorProperties(OcaBasicSensor o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBlock" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBlockProperties" />.
  /// </summary>
  public class OcaBlockPropertiesBase : OcaWorkerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 3 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt32? _Type;

    private event EventHandler<System.UInt32> _TypeChanged;
    private void OnTypeChanged(System.UInt32 v) {
      _Type = v;
      OnPropertyChanged("Type");
      var handler = _TypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Type changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchType" /> to update
    /// the value of Type once.
    /// </remarks>
    public event EventHandler<System.UInt32> TypeChanged
    {
      add {
        lock (EventLock) {
          _TypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Type" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTypeChanged" />.
    /// </remarks>
    public async Task FetchType() {
      object tmp = await ((OcaBlockBase)o).TryGetBlockType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnTypeChanged(ret);
    }

    /// <summary>
    /// Readonly block type. For statically-defined blocks, this value is a
    /// Uint32 with a value corresponding to the unique configuration of this
    /// block. For dynamically-defined blocks, this value is the object number
    /// of the block's factory. For the root block, the value of this property
    /// is 1.
    /// </summary>
    public System.UInt32? Type {
      get {
        return _Type;
      }
    }

    private OcaObjectIdentification[] _Members;

    private event EventHandler<OcaObjectIdentification[]> _MembersChanged;
    private void OnMembersChanged(OcaObjectIdentification[] v) {
      _Members = v;
      OnPropertyChanged("Members");
      var handler = _MembersChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Members changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMembers" /> to update
    /// the value of Members once.
    /// </remarks>
    public event EventHandler<OcaObjectIdentification[]> MembersChanged
    {
      add {
        lock (EventLock) {
          _MembersChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MembersChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Members" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMembersChanged" />.
    /// </remarks>
    public async Task FetchMembers() {
      object tmp = await ((OcaBlockBase)o).TryGetMembers();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaObjectIdentification[])tmp;
      OnMembersChanged(ret);
    }

    /// <summary>
    /// List of members in the block.
    /// </summary>
    public OcaObjectIdentification[] Members {
      get {
        return _Members;
      }
    }

    private Dictionary<System.UInt16, OcaSignalPath> _SignalPaths;

    private event EventHandler<Dictionary<System.UInt16, OcaSignalPath>> _SignalPathsChanged;
    private void OnSignalPathsChanged(Dictionary<System.UInt16, OcaSignalPath> v) {
      _SignalPaths = v;
      OnPropertyChanged("SignalPaths");
      var handler = _SignalPathsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SignalPaths changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSignalPaths" /> to update
    /// the value of SignalPaths once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt16, OcaSignalPath>> SignalPathsChanged
    {
      add {
        lock (EventLock) {
          _SignalPathsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SignalPathsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SignalPaths" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSignalPathsChanged" />.
    /// </remarks>
    public async Task FetchSignalPaths() {
      object tmp = await ((OcaBlockBase)o).TryGetSignalPaths();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt16, OcaSignalPath>)tmp;
      OnSignalPathsChanged(ret);
    }

    /// <summary>
    /// List of signal paths in the block.
    /// </summary>
    public Dictionary<System.UInt16, OcaSignalPath> SignalPaths {
      get {
        return _SignalPaths;
      }
    }

    private OcaLibVolIdentifier? _MostRecentParamSetIdentifier;

    private event EventHandler<OcaLibVolIdentifier> _MostRecentParamSetIdentifierChanged;
    private void OnMostRecentParamSetIdentifierChanged(OcaLibVolIdentifier v) {
      _MostRecentParamSetIdentifier = v;
      OnPropertyChanged("MostRecentParamSetIdentifier");
      var handler = _MostRecentParamSetIdentifierChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MostRecentParamSetIdentifier changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMostRecentParamSetIdentifier" /> to update
    /// the value of MostRecentParamSetIdentifier once.
    /// </remarks>
    public event EventHandler<OcaLibVolIdentifier> MostRecentParamSetIdentifierChanged
    {
      add {
        lock (EventLock) {
          _MostRecentParamSetIdentifierChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MostRecentParamSetIdentifierChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MostRecentParamSetIdentifier" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMostRecentParamSetIdentifierChanged" />.
    /// </remarks>
    public async Task FetchMostRecentParamSetIdentifier() {
      object tmp = await ((OcaBlockBase)o).TryGetMostRecentParamSetIdentifier();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaLibVolIdentifier)tmp;
      OnMostRecentParamSetIdentifierChanged(ret);
    }

    /// <summary>
    /// Library volume identifier of the paramset most recently applied to
    /// this block.
    /// </summary>
    public OcaLibVolIdentifier? MostRecentParamSetIdentifier {
      get {
        return _MostRecentParamSetIdentifier;
      }
    }

    private OcaGlobalTypeIdentifier _GlobalType;

    private event EventHandler<OcaGlobalTypeIdentifier> _GlobalTypeChanged;
    private void OnGlobalTypeChanged(OcaGlobalTypeIdentifier v) {
      _GlobalType = v;
      OnPropertyChanged("GlobalType");
      var handler = _GlobalTypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when GlobalType changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchGlobalType" /> to update
    /// the value of GlobalType once.
    /// </remarks>
    public event EventHandler<OcaGlobalTypeIdentifier> GlobalTypeChanged
    {
      add {
        lock (EventLock) {
          _GlobalTypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _GlobalTypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="GlobalType" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnGlobalTypeChanged" />.
    /// </remarks>
    public async Task FetchGlobalType() {
      object tmp = await ((OcaBlockBase)o).TryGetGlobalType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaGlobalTypeIdentifier)tmp;
      OnGlobalTypeChanged(ret);
    }

    /// <summary>
    /// Global block type identifier for reusable blocks. Added in version 2
    /// of this class.
    /// </summary>
    public OcaGlobalTypeIdentifier GlobalType {
      get {
        return _GlobalType;
      }
    }

    private Dictionary<System.UInt32, System.UInt32> _ONoMap;

    private event EventHandler<Dictionary<System.UInt32, System.UInt32>> _ONoMapChanged;
    private void OnONoMapChanged(Dictionary<System.UInt32, System.UInt32> v) {
      _ONoMap = v;
      OnPropertyChanged("ONoMap");
      var handler = _ONoMapChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ONoMap changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchONoMap" /> to update
    /// the value of ONoMap once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt32, System.UInt32>> ONoMapChanged
    {
      add {
        lock (EventLock) {
          _ONoMapChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ONoMapChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ONoMap" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnONoMapChanged" />.
    /// </remarks>
    public async Task FetchONoMap() {
      object tmp = await ((OcaBlockBase)o).TryGetONoMap();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt32, System.UInt32>)tmp;
      OnONoMapChanged(ret);
    }

    /// <summary>
    /// For blocks constructed by factories. Map that indicates the actual
    /// ONos allocated to the constructing OcaBlockFactory's prototype ONos.
    /// Key is prototype ONo, value is actual ONo. Added in version 2 of this
    /// class.
    /// </summary>
    public Dictionary<System.UInt32, System.UInt32> ONoMap {
      get {
        return _ONoMap;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTypeChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaObjectIdentification[] tmp;
        OCP1.DecoderArray<OcaObjectIdentification>(OcaObjectIdentification.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMembersChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        Dictionary<System.UInt16, OcaSignalPath> tmp;
        OCP1.DecoderMap<System.UInt16, OcaSignalPath>(OCP1.DecodeUInt16, OcaSignalPath.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSignalPathsChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaLibVolIdentifier tmp;
        OcaLibVolIdentifier.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMostRecentParamSetIdentifierChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaGlobalTypeIdentifier tmp;
        OcaGlobalTypeIdentifier.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnGlobalTypeChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        Dictionary<System.UInt32, System.UInt32> tmp;
        OCP1.DecoderMap<System.UInt32, System.UInt32>(OCP1.DecodeUInt32, OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnONoMapChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Type" />, <see cref="Members" />, <see cref="SignalPaths" />, <see cref="MostRecentParamSetIdentifier" />, <see cref="GlobalType" />, <see cref="ONoMap" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Type"))
        ret.Add(FetchType());
      if (blacklist == null || !blacklist.Contains("Members"))
        ret.Add(FetchMembers());
      if (blacklist == null || !blacklist.Contains("SignalPaths"))
        ret.Add(FetchSignalPaths());
      if (blacklist == null || !blacklist.Contains("MostRecentParamSetIdentifier"))
        ret.Add(FetchMostRecentParamSetIdentifier());
      if (blacklist == null || !blacklist.Contains("GlobalType"))
        ret.Add(FetchGlobalType());
      if (blacklist == null || !blacklist.Contains("ONoMap"))
        ret.Add(FetchONoMap());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Type", Type);
      ret.Add("Members", Members);
      ret.Add("SignalPaths", SignalPaths);
      ret.Add("MostRecentParamSetIdentifier", MostRecentParamSetIdentifier);
      ret.Add("GlobalType", GlobalType);
      ret.Add("ONoMap", ONoMap);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBlockPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBlock" /> object. This
  /// is usually created by calling <see cref="OcaBlock.FetchProperties" />.
  /// </summary>
  public class OcaBlockProperties : OcaBlockPropertiesBase, IRemoteProperties<OcaBlock>
  {
    /// <summary>
    /// Returns the <see cref="OcaBlock" /> object this properties object represents.
    /// </summary>
    public OcaBlock GetObject() {
      return (OcaBlock)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBlockProperties(OcaBlock o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaBlockFactory" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaBlockFactoryProperties" />.
  /// </summary>
  public class OcaBlockFactoryPropertiesBase : OcaWorkerPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 4 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaProtoPort[] _ProtoPorts;

    private event EventHandler<OcaProtoPort[]> _ProtoPortsChanged;
    private void OnProtoPortsChanged(OcaProtoPort[] v) {
      _ProtoPorts = v;
      OnPropertyChanged("ProtoPorts");
      var handler = _ProtoPortsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ProtoPorts changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchProtoPorts" /> to update
    /// the value of ProtoPorts once.
    /// </remarks>
    public event EventHandler<OcaProtoPort[]> ProtoPortsChanged
    {
      add {
        lock (EventLock) {
          _ProtoPortsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ProtoPortsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ProtoPorts" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnProtoPortsChanged" />.
    /// </remarks>
    public async Task FetchProtoPorts() {
      object tmp = await ((OcaBlockFactoryBase)o).TryGetProtoPorts();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaProtoPort[])tmp;
      OnProtoPortsChanged(ret);
    }

    /// <summary>
    /// List of proto-ports for built objects. The factory itself has no
    /// ports.
    /// </summary>
    public OcaProtoPort[] ProtoPorts {
      get {
        return _ProtoPorts;
      }
    }

    private OcaProtoObjectIdentification[] _ProtoMembers;

    private event EventHandler<OcaProtoObjectIdentification[]> _ProtoMembersChanged;
    private void OnProtoMembersChanged(OcaProtoObjectIdentification[] v) {
      _ProtoMembers = v;
      OnPropertyChanged("ProtoMembers");
      var handler = _ProtoMembersChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ProtoMembers changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchProtoMembers" /> to update
    /// the value of ProtoMembers once.
    /// </remarks>
    public event EventHandler<OcaProtoObjectIdentification[]> ProtoMembersChanged
    {
      add {
        lock (EventLock) {
          _ProtoMembersChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ProtoMembersChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ProtoMembers" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnProtoMembersChanged" />.
    /// </remarks>
    public async Task FetchProtoMembers() {
      object tmp = await ((OcaBlockFactoryBase)o).TryGetProtoMembers();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaProtoObjectIdentification[])tmp;
      OnProtoMembersChanged(ret);
    }

    /// <summary>
    /// List of prot-object identifiers of proto-members in the block.
    /// </summary>
    public OcaProtoObjectIdentification[] ProtoMembers {
      get {
        return _ProtoMembers;
      }
    }

    private Dictionary<System.UInt16, OcaProtoSignalPath> _ProtoSignalPaths;

    private event EventHandler<Dictionary<System.UInt16, OcaProtoSignalPath>> _ProtoSignalPathsChanged;
    private void OnProtoSignalPathsChanged(Dictionary<System.UInt16, OcaProtoSignalPath> v) {
      _ProtoSignalPaths = v;
      OnPropertyChanged("ProtoSignalPaths");
      var handler = _ProtoSignalPathsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ProtoSignalPaths changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchProtoSignalPaths" /> to update
    /// the value of ProtoSignalPaths once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt16, OcaProtoSignalPath>> ProtoSignalPathsChanged
    {
      add {
        lock (EventLock) {
          _ProtoSignalPathsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ProtoSignalPathsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ProtoSignalPaths" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnProtoSignalPathsChanged" />.
    /// </remarks>
    public async Task FetchProtoSignalPaths() {
      object tmp = await ((OcaBlockFactoryBase)o).TryGetProtoSignalPaths();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt16, OcaProtoSignalPath>)tmp;
      OnProtoSignalPathsChanged(ret);
    }

    /// <summary>
    /// List of proto-signal paths in the block.
    /// </summary>
    public Dictionary<System.UInt16, OcaProtoSignalPath> ProtoSignalPaths {
      get {
        return _ProtoSignalPaths;
      }
    }

    private OcaGlobalTypeIdentifier _GlobalType;

    private event EventHandler<OcaGlobalTypeIdentifier> _GlobalTypeChanged;
    private void OnGlobalTypeChanged(OcaGlobalTypeIdentifier v) {
      _GlobalType = v;
      OnPropertyChanged("GlobalType");
      var handler = _GlobalTypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when GlobalType changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchGlobalType" /> to update
    /// the value of GlobalType once.
    /// </remarks>
    public event EventHandler<OcaGlobalTypeIdentifier> GlobalTypeChanged
    {
      add {
        lock (EventLock) {
          _GlobalTypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _GlobalTypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="GlobalType" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnGlobalTypeChanged" />.
    /// </remarks>
    public async Task FetchGlobalType() {
      object tmp = await ((OcaBlockFactoryBase)o).TryGetGlobalType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaGlobalTypeIdentifier)tmp;
      OnGlobalTypeChanged(ret);
    }

    /// <summary>
    /// Global block type identifier for reusable blocks. Added in version 2
    /// of this class.
    /// </summary>
    public OcaGlobalTypeIdentifier GlobalType {
      get {
        return _GlobalType;
      }
      set {
        HandleAsyncError(((OcaBlockFactoryBase)o).SetGlobalType(value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaProtoPort[] tmp;
        OCP1.DecoderArray<OcaProtoPort>(OcaProtoPort.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnProtoPortsChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaProtoObjectIdentification[] tmp;
        OCP1.DecoderArray<OcaProtoObjectIdentification>(OcaProtoObjectIdentification.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnProtoMembersChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        Dictionary<System.UInt16, OcaProtoSignalPath> tmp;
        OCP1.DecoderMap<System.UInt16, OcaProtoSignalPath>(OCP1.DecodeUInt16, OcaProtoSignalPath.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnProtoSignalPathsChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaGlobalTypeIdentifier tmp;
        OcaGlobalTypeIdentifier.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnGlobalTypeChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ProtoPorts" />, <see cref="ProtoMembers" />, <see cref="ProtoSignalPaths" />, <see cref="GlobalType" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ProtoPorts"))
        ret.Add(FetchProtoPorts());
      if (blacklist == null || !blacklist.Contains("ProtoMembers"))
        ret.Add(FetchProtoMembers());
      if (blacklist == null || !blacklist.Contains("ProtoSignalPaths"))
        ret.Add(FetchProtoSignalPaths());
      if (blacklist == null || !blacklist.Contains("GlobalType"))
        ret.Add(FetchGlobalType());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ProtoPorts", ProtoPorts);
      ret.Add("ProtoMembers", ProtoMembers);
      ret.Add("ProtoSignalPaths", ProtoSignalPaths);
      ret.Add("GlobalType", GlobalType);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBlockFactoryPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaBlockFactory" /> object. This
  /// is usually created by calling <see cref="OcaBlockFactory.FetchProperties" />.
  /// </summary>
  public class OcaBlockFactoryProperties : OcaBlockFactoryPropertiesBase, IRemoteProperties<OcaBlockFactory>
  {
    /// <summary>
    /// Returns the <see cref="OcaBlockFactory" /> object this properties object represents.
    /// </summary>
    public OcaBlockFactory GetObject() {
      return (OcaBlockFactory)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaBlockFactoryProperties(OcaBlockFactory o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaMatrix" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaMatrixProperties" />.
  /// </summary>
  public class OcaMatrixPropertiesBase : OcaWorkerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 5 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    // private System.UInt16? _X;

    // private System.UInt16? _Y;

    // private System.UInt16? _xSize;

    // private System.UInt16? _ySize;

    private System.UInt32[,] _Members;

    private event EventHandler<System.UInt32[,]> _MembersChanged;
    private void OnMembersChanged(System.UInt32[,] v) {
      _Members = v;
      OnPropertyChanged("Members");
      var handler = _MembersChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Members changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMembers" /> to update
    /// the value of Members once.
    /// </remarks>
    public event EventHandler<System.UInt32[,]> MembersChanged
    {
      add {
        lock (EventLock) {
          _MembersChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MembersChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Members" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMembersChanged" />.
    /// </remarks>
    public async Task FetchMembers() {
      object tmp = await ((OcaMatrixBase)o).TryGetMembers();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[,])tmp;
      OnMembersChanged(ret);
    }

    /// <summary>
    /// 2D array of member object numbers.
    /// </summary>
    public System.UInt32[,] Members {
      get {
        return _Members;
      }
      set {
        HandleAsyncError(((OcaMatrixBase)o).SetMembers(value));
      }
    }

    private System.UInt32? _Proxy;

    private event EventHandler<System.UInt32> _ProxyChanged;
    private void OnProxyChanged(System.UInt32 v) {
      _Proxy = v;
      OnPropertyChanged("Proxy");
      var handler = _ProxyChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Proxy changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchProxy" /> to update
    /// the value of Proxy once.
    /// </remarks>
    public event EventHandler<System.UInt32> ProxyChanged
    {
      add {
        lock (EventLock) {
          _ProxyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ProxyChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Proxy" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnProxyChanged" />.
    /// </remarks>
    public async Task FetchProxy() {
      object tmp = await ((OcaMatrixBase)o).TryGetProxy();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnProxyChanged(ret);
    }

    /// <summary>
    /// Object number of the matrix proxy.
    /// </summary>
    public System.UInt32? Proxy {
      get {
        return _Proxy;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMatrixBase)o).SetProxy(value.Value));
      }
    }

    private System.Byte? _PortsPerRow;

    private event EventHandler<System.Byte> _PortsPerRowChanged;
    private void OnPortsPerRowChanged(System.Byte v) {
      _PortsPerRow = v;
      OnPropertyChanged("PortsPerRow");
      var handler = _PortsPerRowChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when PortsPerRow changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPortsPerRow" /> to update
    /// the value of PortsPerRow once.
    /// </remarks>
    public event EventHandler<System.Byte> PortsPerRowChanged
    {
      add {
        lock (EventLock) {
          _PortsPerRowChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PortsPerRowChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="PortsPerRow" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPortsPerRowChanged" />.
    /// </remarks>
    public async Task FetchPortsPerRow() {
      object tmp = await ((OcaMatrixBase)o).TryGetPortsPerRow();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte)tmp;
      OnPortsPerRowChanged(ret);
    }

    /// <summary>
    /// Number of input ports per row- e.g. for a stereo matrix, the value
    /// would be 2.
    /// </summary>
    public System.Byte? PortsPerRow {
      get {
        return _PortsPerRow;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMatrixBase)o).SetPortsPerRow(value.Value));
      }
    }

    private System.Byte? _PortsPerColumn;

    private event EventHandler<System.Byte> _PortsPerColumnChanged;
    private void OnPortsPerColumnChanged(System.Byte v) {
      _PortsPerColumn = v;
      OnPropertyChanged("PortsPerColumn");
      var handler = _PortsPerColumnChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when PortsPerColumn changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPortsPerColumn" /> to update
    /// the value of PortsPerColumn once.
    /// </remarks>
    public event EventHandler<System.Byte> PortsPerColumnChanged
    {
      add {
        lock (EventLock) {
          _PortsPerColumnChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PortsPerColumnChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="PortsPerColumn" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPortsPerColumnChanged" />.
    /// </remarks>
    public async Task FetchPortsPerColumn() {
      object tmp = await ((OcaMatrixBase)o).TryGetPortsPerColumn();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte)tmp;
      OnPortsPerColumnChanged(ret);
    }

    /// <summary>
    /// Number of output ports per column - e.g. for a stereo matrix, the
    /// value would be 2.
    /// </summary>
    public System.Byte? PortsPerColumn {
      get {
        return _PortsPerColumn;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMatrixBase)o).SetPortsPerColumn(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 5) {
        System.UInt32[,] tmp;
        OCP1.DecoderMatrix<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMembersChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnProxyChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPortsPerRowChanged(tmp);
        }

        return;
      }

      if (index == 8) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPortsPerColumnChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Members" />, <see cref="Proxy" />, <see cref="PortsPerRow" />, <see cref="PortsPerColumn" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Members"))
        ret.Add(FetchMembers());
      if (blacklist == null || !blacklist.Contains("Proxy"))
        ret.Add(FetchProxy());
      if (blacklist == null || !blacklist.Contains("PortsPerRow"))
        ret.Add(FetchPortsPerRow());
      if (blacklist == null || !blacklist.Contains("PortsPerColumn"))
        ret.Add(FetchPortsPerColumn());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Members", Members);
      ret.Add("Proxy", Proxy);
      ret.Add("PortsPerRow", PortsPerRow);
      ret.Add("PortsPerColumn", PortsPerColumn);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMatrixPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaMatrix" /> object. This
  /// is usually created by calling <see cref="OcaMatrix.FetchProperties" />.
  /// </summary>
  public class OcaMatrixProperties : OcaMatrixPropertiesBase, IRemoteProperties<OcaMatrix>
  {
    /// <summary>
    /// Returns the <see cref="OcaMatrix" /> object this properties object represents.
    /// </summary>
    public OcaMatrix GetObject() {
      return (OcaMatrix)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMatrixProperties(OcaMatrix o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaGrouper" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaGrouperProperties" />.
  /// </summary>
  public class OcaGrouperPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Boolean? _ActuatorOrSensor;

    private event EventHandler<System.Boolean> _ActuatorOrSensorChanged;
    private void OnActuatorOrSensorChanged(System.Boolean v) {
      _ActuatorOrSensor = v;
      OnPropertyChanged("ActuatorOrSensor");
      var handler = _ActuatorOrSensorChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ActuatorOrSensor changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchActuatorOrSensor" /> to update
    /// the value of ActuatorOrSensor once.
    /// </remarks>
    public event EventHandler<System.Boolean> ActuatorOrSensorChanged
    {
      add {
        lock (EventLock) {
          _ActuatorOrSensorChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ActuatorOrSensorChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ActuatorOrSensor" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnActuatorOrSensorChanged" />.
    /// </remarks>
    public async Task FetchActuatorOrSensor() {
      object tmp = await ((OcaGrouperBase)o).TryGetActuatorOrSensor();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnActuatorOrSensorChanged(ret);
    }

    /// <summary>
    /// True if Grouper is actuator grouper, false if sensor grouper.
    /// </summary>
    public System.Boolean? ActuatorOrSensor {
      get {
        return _ActuatorOrSensor;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaGrouperBase)o).SetActuatorOrSensor(value.Value));
      }
    }

    private OcaGrouperGroup[] _Groups;

    private event EventHandler<OcaGrouperGroup[]> _GroupsChanged;
    private void OnGroupsChanged(OcaGrouperGroup[] v) {
      _Groups = v;
      OnPropertyChanged("Groups");
      var handler = _GroupsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Groups changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchGroups" /> to update
    /// the value of Groups once.
    /// </remarks>
    public event EventHandler<OcaGrouperGroup[]> GroupsChanged
    {
      add {
        lock (EventLock) {
          _GroupsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _GroupsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Groups" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnGroupsChanged" />.
    /// </remarks>
    public async Task FetchGroups() {
      object tmp = await ((OcaGrouperBase)o).TryGetGroupList();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaGrouperGroup[])tmp;
      OnGroupsChanged(ret);
    }

    /// <summary>
    /// List of groups in the grouper. Groups are added to and deleted from a
    /// grouper by the AdGroup and DeleteGroup methods of OcaGrouper.
    /// </summary>
    public OcaGrouperGroup[] Groups {
      get {
        return _Groups;
      }
    }

    private OcaGrouperCitizen[] _Citizens;

    private event EventHandler<OcaGrouperCitizen[]> _CitizensChanged;
    private void OnCitizensChanged(OcaGrouperCitizen[] v) {
      _Citizens = v;
      OnPropertyChanged("Citizens");
      var handler = _CitizensChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Citizens changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCitizens" /> to update
    /// the value of Citizens once.
    /// </remarks>
    public event EventHandler<OcaGrouperCitizen[]> CitizensChanged
    {
      add {
        lock (EventLock) {
          _CitizensChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _CitizensChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Citizens" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnCitizensChanged" />.
    /// </remarks>
    public async Task FetchCitizens() {
      object tmp = await ((OcaGrouperBase)o).TryGetCitizenList();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaGrouperCitizen[])tmp;
      OnCitizensChanged(ret);
    }

    /// <summary>
    /// List of citizens defined for this grouper.
    /// </summary>
    public OcaGrouperCitizen[] Citizens {
      get {
        return _Citizens;
      }
    }

    // private OcaGrouperEnrollment[] _Enrollments;

    private OcaGrouperMode? _Mode;

    private event EventHandler<OcaGrouperMode> _ModeChanged;
    private void OnModeChanged(OcaGrouperMode v) {
      _Mode = v;
      OnPropertyChanged("Mode");
      var handler = _ModeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Mode changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMode" /> to update
    /// the value of Mode once.
    /// </remarks>
    public event EventHandler<OcaGrouperMode> ModeChanged
    {
      add {
        lock (EventLock) {
          _ModeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ModeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Mode" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnModeChanged" />.
    /// </remarks>
    public async Task FetchMode() {
      object tmp = await ((OcaGrouperBase)o).TryGetMode();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaGrouperMode)tmp;
      OnModeChanged(ret);
    }

    /// <summary>
    /// Switch that determines whether grouper is in master-slave mode or
    /// peer-to-peer mode.
    /// </summary>
    public OcaGrouperMode? Mode {
      get {
        return _Mode;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaGrouperBase)o).SetMode(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnActuatorOrSensorChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaGrouperGroup[] tmp;
        OCP1.DecoderArray<OcaGrouperGroup>(OcaGrouperGroup.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnGroupsChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaGrouperCitizen[] tmp;
        OCP1.DecoderArray<OcaGrouperCitizen>(OcaGrouperCitizen.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnCitizensChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaGrouperMode tmp;
        EncodersOcaGrouperMode.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnModeChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ActuatorOrSensor" />, <see cref="Groups" />, <see cref="Citizens" />, <see cref="Mode" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ActuatorOrSensor"))
        ret.Add(FetchActuatorOrSensor());
      if (blacklist == null || !blacklist.Contains("Groups"))
        ret.Add(FetchGroups());
      if (blacklist == null || !blacklist.Contains("Citizens"))
        ret.Add(FetchCitizens());
      if (blacklist == null || !blacklist.Contains("Mode"))
        ret.Add(FetchMode());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ActuatorOrSensor", ActuatorOrSensor);
      ret.Add("Groups", Groups);
      ret.Add("Citizens", Citizens);
      ret.Add("Mode", Mode);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaGrouperPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaGrouper" /> object. This
  /// is usually created by calling <see cref="OcaGrouper.FetchProperties" />.
  /// </summary>
  public class OcaGrouperProperties : OcaGrouperPropertiesBase, IRemoteProperties<OcaGrouper>
  {
    /// <summary>
    /// Returns the <see cref="OcaGrouper" /> object this properties object represents.
    /// </summary>
    public OcaGrouper GetObject() {
      return (OcaGrouper)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaGrouperProperties(OcaGrouper o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaRamper" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaRamperProperties" />.
  /// </summary>
  public class OcaRamperPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 3 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaRamperState? _State;

    private event EventHandler<OcaRamperState> _StateChanged;
    private void OnStateChanged(OcaRamperState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaRamperState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaRamperBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaRamperState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// {Ready, Ramping, Paused, Completed, Disabled} Readonly.
    /// </summary>
    public OcaRamperState? State {
      get {
        return _State;
      }
    }

    private OcaProperty _RampedProperty;

    private event EventHandler<OcaProperty> _RampedPropertyChanged;
    private void OnRampedPropertyChanged(OcaProperty v) {
      _RampedProperty = v;
      OnPropertyChanged("RampedProperty");
      var handler = _RampedPropertyChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when RampedProperty changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchRampedProperty" /> to update
    /// the value of RampedProperty once.
    /// </remarks>
    public event EventHandler<OcaProperty> RampedPropertyChanged
    {
      add {
        lock (EventLock) {
          _RampedPropertyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _RampedPropertyChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="RampedProperty" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnRampedPropertyChanged" />.
    /// </remarks>
    public async Task FetchRampedProperty() {
      object tmp = await ((OcaRamperBase)o).TryGetRampedProperty();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaProperty)tmp;
      OnRampedPropertyChanged(ret);
    }

    /// <summary>
    /// Identification of the property being ramped.
    /// </summary>
    public OcaProperty RampedProperty {
      get {
        return _RampedProperty;
      }
      set {
        HandleAsyncError(((OcaRamperBase)o).SetRampedProperty(value));
      }
    }

    private OcaTimeMode? _TimeMode;

    private event EventHandler<OcaTimeMode> _TimeModeChanged;
    private void OnTimeModeChanged(OcaTimeMode v) {
      _TimeMode = v;
      OnPropertyChanged("TimeMode");
      var handler = _TimeModeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when TimeMode changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTimeMode" /> to update
    /// the value of TimeMode once.
    /// </remarks>
    public event EventHandler<OcaTimeMode> TimeModeChanged
    {
      add {
        lock (EventLock) {
          _TimeModeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TimeModeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="TimeMode" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTimeModeChanged" />.
    /// </remarks>
    public async Task FetchTimeMode() {
      object tmp = await ((OcaRamperBase)o).TryGetTimeMode();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTimeMode)tmp;
      OnTimeModeChanged(ret);
    }

    /// <summary>
    /// Absolute or Relative time.
    /// </summary>
    public OcaTimeMode? TimeMode {
      get {
        return _TimeMode;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaRamperBase)o).SetTimeMode(value.Value));
      }
    }

    private System.UInt64? _StartTime;

    private event EventHandler<System.UInt64> _StartTimeChanged;
    private void OnStartTimeChanged(System.UInt64 v) {
      _StartTime = v;
      OnPropertyChanged("StartTime");
      var handler = _StartTimeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when StartTime changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStartTime" /> to update
    /// the value of StartTime once.
    /// </remarks>
    public event EventHandler<System.UInt64> StartTimeChanged
    {
      add {
        lock (EventLock) {
          _StartTimeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StartTimeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="StartTime" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStartTimeChanged" />.
    /// </remarks>
    public async Task FetchStartTime() {
      object tmp = await ((OcaRamperBase)o).TryGetStartTime();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt64)tmp;
      OnStartTimeChanged(ret);
    }

    /// <summary>
    /// Time at which to start ramp. If TimeMode=Relative, the actual event
    /// start time equals the value of StartTime plus the absolute time that
    /// StartTime was most recently set. If TimeMode=Absolute, the actual
    /// event start time equals the value of StartTime
    /// </summary>
    public System.UInt64? StartTime {
      get {
        return _StartTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaRamperBase)o).SetStartTime(value.Value));
      }
    }

    private System.Single? _Duration;

    /// <summary>Minimum value of <see cref="Duration" /></summary>
    public System.Single? MinDuration;

    /// <summary>Maximum value of <see cref="Duration" /></summary>
    public System.Single? MaxDuration;

    private event EventHandler<System.Single> _DurationChanged;
    private void OnDurationChanged(System.Single v) {
      _Duration = v;
      OnPropertyChanged("Duration");
      var handler = _DurationChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Duration changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDuration" /> to update
    /// the value of Duration once.
    /// </remarks>
    public event EventHandler<System.Single> DurationChanged
    {
      add {
        lock (EventLock) {
          _DurationChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DurationChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Duration" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDurationChanged" />.
    /// </remarks>
    public async Task FetchDuration() {
      object tmp = await ((OcaRamperBase)o).TryGetDuration();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnDurationChanged(ret.Item1);
      if (ret.Count > 1)
        MinDuration = ret.Item2;
      if (ret.Count > 2)
        MaxDuration = ret.Item3;
    }

    /// <summary>
    /// Duration of ramp period.
    /// </summary>
    public System.Single? Duration {
      get {
        return _Duration;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaRamperBase)o).SetDuration(value.Value));
      }
    }

    private OcaRamperInterpolationLaw? _InterpolationLaw;

    private event EventHandler<OcaRamperInterpolationLaw> _InterpolationLawChanged;
    private void OnInterpolationLawChanged(OcaRamperInterpolationLaw v) {
      _InterpolationLaw = v;
      OnPropertyChanged("InterpolationLaw");
      var handler = _InterpolationLawChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when InterpolationLaw changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchInterpolationLaw" /> to update
    /// the value of InterpolationLaw once.
    /// </remarks>
    public event EventHandler<OcaRamperInterpolationLaw> InterpolationLawChanged
    {
      add {
        lock (EventLock) {
          _InterpolationLawChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _InterpolationLawChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="InterpolationLaw" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnInterpolationLawChanged" />.
    /// </remarks>
    public async Task FetchInterpolationLaw() {
      object tmp = await ((OcaRamperBase)o).TryGetInterpolationLaw();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaRamperInterpolationLaw)tmp;
      OnInterpolationLawChanged(ret);
    }

    /// <summary>
    /// Ramper interpolation law
    /// </summary>
    public OcaRamperInterpolationLaw? InterpolationLaw {
      get {
        return _InterpolationLaw;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaRamperBase)o).SetInterpolationLaw(value.Value));
      }
    }

    private System.Double? _Goal;

    private event EventHandler<System.Double> _GoalChanged;
    private void OnGoalChanged(System.Double v) {
      _Goal = v;
      OnPropertyChanged("Goal");
      var handler = _GoalChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Goal changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchGoal" /> to update
    /// the value of Goal once.
    /// </remarks>
    public event EventHandler<System.Double> GoalChanged
    {
      add {
        lock (EventLock) {
          _GoalChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _GoalChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Goal" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnGoalChanged" />.
    /// </remarks>
    public async Task FetchGoal() {
      object tmp = await ((OcaRamperBase)o).TryGetGoal();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Double)tmp;
      OnGoalChanged(ret);
    }

    /// <summary>
    /// Final value of ramp. Datatype is target property's datatype.
    /// </summary>
    public System.Double? Goal {
      get {
        return _Goal;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaRamperBase)o).SetGoal(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaRamperState tmp;
        EncodersOcaRamperState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaProperty tmp;
        OcaProperty.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnRampedPropertyChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaTimeMode tmp;
        EncodersOcaTimeMode.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTimeModeChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.UInt64 tmp;
        OCP1.DecodeUInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStartTimeChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDurationChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        OcaRamperInterpolationLaw tmp;
        EncodersOcaRamperInterpolationLaw.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnInterpolationLawChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnGoalChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="State" />, <see cref="RampedProperty" />, <see cref="TimeMode" />, <see cref="StartTime" />, <see cref="Duration" />, <see cref="InterpolationLaw" />, <see cref="Goal" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("RampedProperty"))
        ret.Add(FetchRampedProperty());
      if (blacklist == null || !blacklist.Contains("TimeMode"))
        ret.Add(FetchTimeMode());
      if (blacklist == null || !blacklist.Contains("StartTime"))
        ret.Add(FetchStartTime());
      if (blacklist == null || !blacklist.Contains("Duration"))
        ret.Add(FetchDuration());
      if (blacklist == null || !blacklist.Contains("InterpolationLaw"))
        ret.Add(FetchInterpolationLaw());
      if (blacklist == null || !blacklist.Contains("Goal"))
        ret.Add(FetchGoal());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("State", State);
      ret.Add("RampedProperty", RampedProperty);
      ret.Add("TimeMode", TimeMode);
      ret.Add("StartTime", StartTime);
      ret.Add("Duration", Duration);
      ret.Add("InterpolationLaw", InterpolationLaw);
      ret.Add("Goal", Goal);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaRamperPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaRamper" /> object. This
  /// is usually created by calling <see cref="OcaRamper.FetchProperties" />.
  /// </summary>
  public class OcaRamperProperties : OcaRamperPropertiesBase, IRemoteProperties<OcaRamper>
  {
    /// <summary>
    /// Returns the <see cref="OcaRamper" /> object this properties object represents.
    /// </summary>
    public OcaRamper GetObject() {
      return (OcaRamper)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaRamperProperties(OcaRamper o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaNumericObserver" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaNumericObserverProperties" />.
  /// </summary>
  public class OcaNumericObserverPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 4 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaObserverState? _State;

    private event EventHandler<OcaObserverState> _StateChanged;
    private void OnStateChanged(OcaObserverState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaObserverState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaNumericObserverBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaObserverState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// State: triggered, not triggered
    /// </summary>
    public OcaObserverState? State {
      get {
        return _State;
      }
    }

    private OcaProperty _ObservedProperty;

    private event EventHandler<OcaProperty> _ObservedPropertyChanged;
    private void OnObservedPropertyChanged(OcaProperty v) {
      _ObservedProperty = v;
      OnPropertyChanged("ObservedProperty");
      var handler = _ObservedPropertyChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ObservedProperty changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchObservedProperty" /> to update
    /// the value of ObservedProperty once.
    /// </remarks>
    public event EventHandler<OcaProperty> ObservedPropertyChanged
    {
      add {
        lock (EventLock) {
          _ObservedPropertyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ObservedPropertyChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ObservedProperty" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnObservedPropertyChanged" />.
    /// </remarks>
    public async Task FetchObservedProperty() {
      object tmp = await ((OcaNumericObserverBase)o).TryGetObservedProperty();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaProperty)tmp;
      OnObservedPropertyChanged(ret);
    }

    /// <summary>
    /// Identification of the property being observed.
    /// </summary>
    public OcaProperty ObservedProperty {
      get {
        return _ObservedProperty;
      }
      set {
        HandleAsyncError(((OcaNumericObserverBase)o).SetObservedProperty(value));
      }
    }

    private System.Double? _Threshold;

    private event EventHandler<System.Double> _ThresholdChanged;
    private void OnThresholdChanged(System.Double v) {
      _Threshold = v;
      OnPropertyChanged("Threshold");
      var handler = _ThresholdChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Threshold changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchThreshold" /> to update
    /// the value of Threshold once.
    /// </remarks>
    public event EventHandler<System.Double> ThresholdChanged
    {
      add {
        lock (EventLock) {
          _ThresholdChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ThresholdChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Threshold" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnThresholdChanged" />.
    /// </remarks>
    public async Task FetchThreshold() {
      object tmp = await ((OcaNumericObserverBase)o).TryGetThreshold();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Double)tmp;
      OnThresholdChanged(ret);
    }

    /// <summary>
    /// Comparison value for raising the Triggered event.
    /// </summary>
    public System.Double? Threshold {
      get {
        return _Threshold;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverBase)o).SetThreshold(value.Value));
      }
    }

    private OcaRelationalOperator? _Operator;

    private event EventHandler<OcaRelationalOperator> _OperatorChanged;
    private void OnOperatorChanged(OcaRelationalOperator v) {
      _Operator = v;
      OnPropertyChanged("Operator");
      var handler = _OperatorChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Operator changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOperator" /> to update
    /// the value of Operator once.
    /// </remarks>
    public event EventHandler<OcaRelationalOperator> OperatorChanged
    {
      add {
        lock (EventLock) {
          _OperatorChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OperatorChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Operator" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOperatorChanged" />.
    /// </remarks>
    public async Task FetchOperator() {
      object tmp = await ((OcaNumericObserverBase)o).TryGetOperator();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaRelationalOperator)tmp;
      OnOperatorChanged(ret);
    }

    /// <summary>
    /// Relational operator used when comparing the value of the observed
    /// property to the threshold value.
    /// </summary>
    public OcaRelationalOperator? Operator {
      get {
        return _Operator;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverBase)o).SetOperator(value.Value));
      }
    }

    private System.Boolean? _TwoWay;

    private event EventHandler<System.Boolean> _TwoWayChanged;
    private void OnTwoWayChanged(System.Boolean v) {
      _TwoWay = v;
      OnPropertyChanged("TwoWay");
      var handler = _TwoWayChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when TwoWay changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTwoWay" /> to update
    /// the value of TwoWay once.
    /// </remarks>
    public event EventHandler<System.Boolean> TwoWayChanged
    {
      add {
        lock (EventLock) {
          _TwoWayChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TwoWayChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="TwoWay" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTwoWayChanged" />.
    /// </remarks>
    public async Task FetchTwoWay() {
      object tmp = await ((OcaNumericObserverBase)o).TryGetTwoWay();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnTwoWayChanged(ret);
    }

    /// <summary>
    /// True to emit a Triggered event upon crossing the threshold in either
    /// direction; false to emit only upon crossing in the primary direction
    /// (i.e. rising when Operator is set to GreaterThan or
    /// GreaterThanOrEqual; falling when Operator is set to LessThan or
    /// LessThanOrEqual; equality when Operator is set to Equality; inequality
    /// when Operator is set to Inequality).
    /// </summary>
    public System.Boolean? TwoWay {
      get {
        return _TwoWay;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverBase)o).SetTwoWay(value.Value));
      }
    }

    private System.Double? _Hysteresis;

    private event EventHandler<System.Double> _HysteresisChanged;
    private void OnHysteresisChanged(System.Double v) {
      _Hysteresis = v;
      OnPropertyChanged("Hysteresis");
      var handler = _HysteresisChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Hysteresis changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchHysteresis" /> to update
    /// the value of Hysteresis once.
    /// </remarks>
    public event EventHandler<System.Double> HysteresisChanged
    {
      add {
        lock (EventLock) {
          _HysteresisChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _HysteresisChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Hysteresis" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnHysteresisChanged" />.
    /// </remarks>
    public async Task FetchHysteresis() {
      object tmp = await ((OcaNumericObserverBase)o).TryGetHysteresis();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Double)tmp;
      OnHysteresisChanged(ret);
    }

    /// <summary>
    /// Hysteresis that is used when observing the property value. This
    /// indicates which amount must be added/subtracted from the Threshold
    /// value to raise or re-enable the Triggered event of this OcaObserver
    /// object. The rules for hysteresis handling depend upon the configured
    /// Operator and TwoWay properties. The Hysteresis property is ignored if
    /// the Operator property is 'Inequality'.
    /// </summary>
    public System.Double? Hysteresis {
      get {
        return _Hysteresis;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverBase)o).SetHysteresis(value.Value));
      }
    }

    private System.Single? _Period;

    private event EventHandler<System.Single> _PeriodChanged;
    private void OnPeriodChanged(System.Single v) {
      _Period = v;
      OnPropertyChanged("Period");
      var handler = _PeriodChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Period changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPeriod" /> to update
    /// the value of Period once.
    /// </remarks>
    public event EventHandler<System.Single> PeriodChanged
    {
      add {
        lock (EventLock) {
          _PeriodChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PeriodChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Period" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPeriodChanged" />.
    /// </remarks>
    public async Task FetchPeriod() {
      object tmp = await ((OcaNumericObserverBase)o).TryGetPeriod();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Single)tmp;
      OnPeriodChanged(ret);
    }

    /// <summary>
    /// Repetition period or zero. If nonzero, the observer will retrieve the
    /// value and emit
    /// </summary>
    public System.Single? Period {
      get {
        return _Period;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverBase)o).SetPeriod(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaObserverState tmp;
        EncodersOcaObserverState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaProperty tmp;
        OcaProperty.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnObservedPropertyChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnThresholdChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaRelationalOperator tmp;
        EncodersOcaRelationalOperator.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOperatorChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTwoWayChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnHysteresisChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPeriodChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="State" />, <see cref="ObservedProperty" />, <see cref="Threshold" />, <see cref="Operator" />, <see cref="TwoWay" />, <see cref="Hysteresis" />, <see cref="Period" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("ObservedProperty"))
        ret.Add(FetchObservedProperty());
      if (blacklist == null || !blacklist.Contains("Threshold"))
        ret.Add(FetchThreshold());
      if (blacklist == null || !blacklist.Contains("Operator"))
        ret.Add(FetchOperator());
      if (blacklist == null || !blacklist.Contains("TwoWay"))
        ret.Add(FetchTwoWay());
      if (blacklist == null || !blacklist.Contains("Hysteresis"))
        ret.Add(FetchHysteresis());
      if (blacklist == null || !blacklist.Contains("Period"))
        ret.Add(FetchPeriod());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("State", State);
      ret.Add("ObservedProperty", ObservedProperty);
      ret.Add("Threshold", Threshold);
      ret.Add("Operator", Operator);
      ret.Add("TwoWay", TwoWay);
      ret.Add("Hysteresis", Hysteresis);
      ret.Add("Period", Period);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNumericObserverPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaNumericObserver" /> object. This
  /// is usually created by calling <see cref="OcaNumericObserver.FetchProperties" />.
  /// </summary>
  public class OcaNumericObserverProperties : OcaNumericObserverPropertiesBase, IRemoteProperties<OcaNumericObserver>
  {
    /// <summary>
    /// Returns the <see cref="OcaNumericObserver" /> object this properties object represents.
    /// </summary>
    public OcaNumericObserver GetObject() {
      return (OcaNumericObserver)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNumericObserverProperties(OcaNumericObserver o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaLibrary" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaLibraryProperties" />.
  /// </summary>
  public class OcaLibraryPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 5 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    // private OcaLibVolType _VolumeType;

    private OcaLibAccess? _Access;

    private event EventHandler<OcaLibAccess> _AccessChanged;
    private void OnAccessChanged(OcaLibAccess v) {
      _Access = v;
      OnPropertyChanged("Access");
      var handler = _AccessChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Access changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAccess" /> to update
    /// the value of Access once.
    /// </remarks>
    public event EventHandler<OcaLibAccess> AccessChanged
    {
      add {
        lock (EventLock) {
          _AccessChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AccessChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Access" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAccessChanged" />.
    /// </remarks>
    public async Task FetchAccess() {
      object tmp = await ((OcaLibraryBase)o).TryGetAccess();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaLibAccess)tmp;
      OnAccessChanged(ret);
    }

    /// <summary>
    /// Readonly, read-expand, or full.
    /// </summary>
    public OcaLibAccess? Access {
      get {
        return _Access;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaLibraryBase)o).SetAccess(value.Value));
      }
    }

    private Dictionary<System.UInt32, OcaLibVol> _Volumes;

    private event EventHandler<Dictionary<System.UInt32, OcaLibVol>> _VolumesChanged;
    private void OnVolumesChanged(Dictionary<System.UInt32, OcaLibVol> v) {
      _Volumes = v;
      OnPropertyChanged("Volumes");
      var handler = _VolumesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Volumes changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchVolumes" /> to update
    /// the value of Volumes once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt32, OcaLibVol>> VolumesChanged
    {
      add {
        lock (EventLock) {
          _VolumesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _VolumesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Volumes" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnVolumesChanged" />.
    /// </remarks>
    public async Task FetchVolumes() {
      object tmp = await ((OcaLibraryBase)o).TryGetVolumes();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt32, OcaLibVol>)tmp;
      OnVolumesChanged(ret);
    }

    /// <summary>
    /// Map of volumes held in the Library. Changed in version 2 because the
    /// definition of OcaLibVolMetaData, which is part of OcaLibVol, has
    /// changed, and because it is now a private property whose changes are
    /// signaled by the OcaLibVolChanged event.
    /// </summary>
    public Dictionary<System.UInt32, OcaLibVol> Volumes {
      get {
        return _Volumes;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 2) {
        OcaLibAccess tmp;
        EncodersOcaLibAccess.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAccessChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        Dictionary<System.UInt32, OcaLibVol> tmp;
        OCP1.DecoderMap<System.UInt32, OcaLibVol>(OCP1.DecodeUInt32, OcaLibVol.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnVolumesChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Access" />, <see cref="Volumes" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Access"))
        ret.Add(FetchAccess());
      if (blacklist == null || !blacklist.Contains("Volumes"))
        ret.Add(FetchVolumes());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Access", Access);
      ret.Add("Volumes", Volumes);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaLibraryPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaLibrary" /> object. This
  /// is usually created by calling <see cref="OcaLibrary.FetchProperties" />.
  /// </summary>
  public class OcaLibraryProperties : OcaLibraryPropertiesBase, IRemoteProperties<OcaLibrary>
  {
    /// <summary>
    /// Returns the <see cref="OcaLibrary" /> object this properties object represents.
    /// </summary>
    public OcaLibrary GetObject() {
      return (OcaLibrary)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaLibraryProperties(OcaLibrary o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaPowerSupply" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaPowerSupplyProperties" />.
  /// </summary>
  public class OcaPowerSupplyPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 7 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 3;

    private OcaPowerSupplyType? _Type;

    private event EventHandler<OcaPowerSupplyType> _TypeChanged;
    private void OnTypeChanged(OcaPowerSupplyType v) {
      _Type = v;
      OnPropertyChanged("Type");
      var handler = _TypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Type changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchType" /> to update
    /// the value of Type once.
    /// </remarks>
    public event EventHandler<OcaPowerSupplyType> TypeChanged
    {
      add {
        lock (EventLock) {
          _TypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Type" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTypeChanged" />.
    /// </remarks>
    public async Task FetchType() {
      object tmp = await ((OcaPowerSupplyBase)o).TryGetPowerSupplyType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPowerSupplyType)tmp;
      OnTypeChanged(ret);
    }

    /// <summary>
    /// Type of power supply.
    /// </summary>
    public OcaPowerSupplyType? Type {
      get {
        return _Type;
      }
    }

    private System.String _ModelInfo;

    private event EventHandler<System.String> _ModelInfoChanged;
    private void OnModelInfoChanged(System.String v) {
      _ModelInfo = v;
      OnPropertyChanged("ModelInfo");
      var handler = _ModelInfoChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ModelInfo changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchModelInfo" /> to update
    /// the value of ModelInfo once.
    /// </remarks>
    public event EventHandler<System.String> ModelInfoChanged
    {
      add {
        lock (EventLock) {
          _ModelInfoChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ModelInfoChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ModelInfo" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnModelInfoChanged" />.
    /// </remarks>
    public async Task FetchModelInfo() {
      object tmp = await ((OcaPowerSupplyBase)o).TryGetModelInfo();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnModelInfoChanged(ret);
    }

    /// <summary>
    /// Model information for power supply. Text; content is
    /// implementation-dependent.
    /// </summary>
    public System.String ModelInfo {
      get {
        return _ModelInfo;
      }
    }

    private OcaPowerSupplyState? _State;

    private event EventHandler<OcaPowerSupplyState> _StateChanged;
    private void OnStateChanged(OcaPowerSupplyState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaPowerSupplyState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaPowerSupplyBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPowerSupplyState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// State of power supply: off, unavailable, available, active.
    /// </summary>
    public OcaPowerSupplyState? State {
      get {
        return _State;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaPowerSupplyBase)o).SetState(value.Value));
      }
    }

    private System.Boolean? _Charging;

    private event EventHandler<System.Boolean> _ChargingChanged;
    private void OnChargingChanged(System.Boolean v) {
      _Charging = v;
      OnPropertyChanged("Charging");
      var handler = _ChargingChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Charging changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCharging" /> to update
    /// the value of Charging once.
    /// </remarks>
    public event EventHandler<System.Boolean> ChargingChanged
    {
      add {
        lock (EventLock) {
          _ChargingChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ChargingChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Charging" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnChargingChanged" />.
    /// </remarks>
    public async Task FetchCharging() {
      object tmp = await ((OcaPowerSupplyBase)o).TryGetCharging();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnChargingChanged(ret);
    }

    /// <summary>
    /// True iff charging. For rechargable supplies (obviously).
    /// </summary>
    public System.Boolean? Charging {
      get {
        return _Charging;
      }
    }

    private System.Single? _LoadFractionAvailable;

    private event EventHandler<System.Single> _LoadFractionAvailableChanged;
    private void OnLoadFractionAvailableChanged(System.Single v) {
      _LoadFractionAvailable = v;
      OnPropertyChanged("LoadFractionAvailable");
      var handler = _LoadFractionAvailableChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when LoadFractionAvailable changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLoadFractionAvailable" /> to update
    /// the value of LoadFractionAvailable once.
    /// </remarks>
    public event EventHandler<System.Single> LoadFractionAvailableChanged
    {
      add {
        lock (EventLock) {
          _LoadFractionAvailableChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LoadFractionAvailableChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="LoadFractionAvailable" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLoadFractionAvailableChanged" />.
    /// </remarks>
    public async Task FetchLoadFractionAvailable() {
      object tmp = await ((OcaPowerSupplyBase)o).TryGetLoadFractionAvailable();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Single)tmp;
      OnLoadFractionAvailableChanged(ret);
    }

    /// <summary>
    /// Fraction of power supply's load capacity that is currently not being
    /// used. Readonly. Normal value range 0...1. A negative value indicates
    /// this data is not available.
    /// </summary>
    public System.Single? LoadFractionAvailable {
      get {
        return _LoadFractionAvailable;
      }
    }

    private System.Single? _StorageFractionAvailable;

    private event EventHandler<System.Single> _StorageFractionAvailableChanged;
    private void OnStorageFractionAvailableChanged(System.Single v) {
      _StorageFractionAvailable = v;
      OnPropertyChanged("StorageFractionAvailable");
      var handler = _StorageFractionAvailableChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when StorageFractionAvailable changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStorageFractionAvailable" /> to update
    /// the value of StorageFractionAvailable once.
    /// </remarks>
    public event EventHandler<System.Single> StorageFractionAvailableChanged
    {
      add {
        lock (EventLock) {
          _StorageFractionAvailableChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StorageFractionAvailableChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="StorageFractionAvailable" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStorageFractionAvailableChanged" />.
    /// </remarks>
    public async Task FetchStorageFractionAvailable() {
      object tmp = await ((OcaPowerSupplyBase)o).TryGetStorageFractionAvailable();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Single)tmp;
      OnStorageFractionAvailableChanged(ret);
    }

    /// <summary>
    /// Fraction of power supply's energy storage that remains available. For
    /// battery supplies. Readonly. Normal value range 0...1. A negative value
    /// indicates this data is not available.
    /// </summary>
    public System.Single? StorageFractionAvailable {
      get {
        return _StorageFractionAvailable;
      }
    }

    private OcaPowerSupplyLocation? _Location;

    private event EventHandler<OcaPowerSupplyLocation> _LocationChanged;
    private void OnLocationChanged(OcaPowerSupplyLocation v) {
      _Location = v;
      OnPropertyChanged("Location");
      var handler = _LocationChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Location changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLocation" /> to update
    /// the value of Location once.
    /// </remarks>
    public event EventHandler<OcaPowerSupplyLocation> LocationChanged
    {
      add {
        lock (EventLock) {
          _LocationChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LocationChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Location" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLocationChanged" />.
    /// </remarks>
    public async Task FetchLocation() {
      object tmp = await ((OcaPowerSupplyBase)o).TryGetLocation();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPowerSupplyLocation)tmp;
      OnLocationChanged(ret);
    }

    /// <summary>
    /// Physical location of power supply - internal or external.
    /// </summary>
    public OcaPowerSupplyLocation? Location {
      get {
        return _Location;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaPowerSupplyType tmp;
        EncodersOcaPowerSupplyType.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTypeChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnModelInfoChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaPowerSupplyState tmp;
        EncodersOcaPowerSupplyState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnChargingChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLoadFractionAvailableChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStorageFractionAvailableChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        OcaPowerSupplyLocation tmp;
        EncodersOcaPowerSupplyLocation.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLocationChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Type" />, <see cref="ModelInfo" />, <see cref="State" />, <see cref="Charging" />, <see cref="LoadFractionAvailable" />, <see cref="StorageFractionAvailable" />, <see cref="Location" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Type"))
        ret.Add(FetchType());
      if (blacklist == null || !blacklist.Contains("ModelInfo"))
        ret.Add(FetchModelInfo());
      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("Charging"))
        ret.Add(FetchCharging());
      if (blacklist == null || !blacklist.Contains("LoadFractionAvailable"))
        ret.Add(FetchLoadFractionAvailable());
      if (blacklist == null || !blacklist.Contains("StorageFractionAvailable"))
        ret.Add(FetchStorageFractionAvailable());
      if (blacklist == null || !blacklist.Contains("Location"))
        ret.Add(FetchLocation());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Type", Type);
      ret.Add("ModelInfo", ModelInfo);
      ret.Add("State", State);
      ret.Add("Charging", Charging);
      ret.Add("LoadFractionAvailable", LoadFractionAvailable);
      ret.Add("StorageFractionAvailable", StorageFractionAvailable);
      ret.Add("Location", Location);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPowerSupplyPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaPowerSupply" /> object. This
  /// is usually created by calling <see cref="OcaPowerSupply.FetchProperties" />.
  /// </summary>
  public class OcaPowerSupplyProperties : OcaPowerSupplyPropertiesBase, IRemoteProperties<OcaPowerSupply>
  {
    /// <summary>
    /// Returns the <see cref="OcaPowerSupply" /> object this properties object represents.
    /// </summary>
    public OcaPowerSupply GetObject() {
      return (OcaPowerSupply)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPowerSupplyProperties(OcaPowerSupply o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaEventHandler" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaEventHandlerProperties" />.
  /// </summary>
  public class OcaEventHandlerPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 8 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaEventHandlerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaEventHandler" /> object. This
  /// is usually created by calling <see cref="OcaEventHandler.FetchProperties" />.
  /// </summary>
  public class OcaEventHandlerProperties : OcaEventHandlerPropertiesBase, IRemoteProperties<OcaEventHandler>
  {
    /// <summary>
    /// Returns the <see cref="OcaEventHandler" /> object this properties object represents.
    /// </summary>
    public OcaEventHandler GetObject() {
      return (OcaEventHandler)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaEventHandlerProperties(OcaEventHandler o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaNumericObserverList" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaNumericObserverListProperties" />.
  /// </summary>
  public class OcaNumericObserverListPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 9 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaObserverState? _State;

    private event EventHandler<OcaObserverState> _StateChanged;
    private void OnStateChanged(OcaObserverState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaObserverState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaNumericObserverListBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaObserverState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// State: triggered, not triggered
    /// </summary>
    public OcaObserverState? State {
      get {
        return _State;
      }
    }

    private OcaProperty[] _ObservedProperties;

    private event EventHandler<OcaProperty[]> _ObservedPropertiesChanged;
    private void OnObservedPropertiesChanged(OcaProperty[] v) {
      _ObservedProperties = v;
      OnPropertyChanged("ObservedProperties");
      var handler = _ObservedPropertiesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ObservedProperties changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchObservedProperties" /> to update
    /// the value of ObservedProperties once.
    /// </remarks>
    public event EventHandler<OcaProperty[]> ObservedPropertiesChanged
    {
      add {
        lock (EventLock) {
          _ObservedPropertiesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ObservedPropertiesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ObservedProperties" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnObservedPropertiesChanged" />.
    /// </remarks>
    public async Task FetchObservedProperties() {
      object tmp = await ((OcaNumericObserverListBase)o).TryGetObservedProperties();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaProperty[])tmp;
      OnObservedPropertiesChanged(ret);
    }

    /// <summary>
    /// List of identifiers of the properties are being observed.
    /// </summary>
    public OcaProperty[] ObservedProperties {
      get {
        return _ObservedProperties;
      }
      set {
        HandleAsyncError(((OcaNumericObserverListBase)o).SetObservedProperties(value));
      }
    }

    private System.Double? _Threshold;

    private event EventHandler<System.Double> _ThresholdChanged;
    private void OnThresholdChanged(System.Double v) {
      _Threshold = v;
      OnPropertyChanged("Threshold");
      var handler = _ThresholdChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Threshold changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchThreshold" /> to update
    /// the value of Threshold once.
    /// </remarks>
    public event EventHandler<System.Double> ThresholdChanged
    {
      add {
        lock (EventLock) {
          _ThresholdChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ThresholdChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Threshold" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnThresholdChanged" />.
    /// </remarks>
    public async Task FetchThreshold() {
      object tmp = await ((OcaNumericObserverListBase)o).TryGetThreshold();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Double)tmp;
      OnThresholdChanged(ret);
    }

    /// <summary>
    /// Comparison value for raising the Triggered event.
    /// </summary>
    public System.Double? Threshold {
      get {
        return _Threshold;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverListBase)o).SetThreshold(value.Value));
      }
    }

    private OcaRelationalOperator? _Operator;

    private event EventHandler<OcaRelationalOperator> _OperatorChanged;
    private void OnOperatorChanged(OcaRelationalOperator v) {
      _Operator = v;
      OnPropertyChanged("Operator");
      var handler = _OperatorChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Operator changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOperator" /> to update
    /// the value of Operator once.
    /// </remarks>
    public event EventHandler<OcaRelationalOperator> OperatorChanged
    {
      add {
        lock (EventLock) {
          _OperatorChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OperatorChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Operator" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOperatorChanged" />.
    /// </remarks>
    public async Task FetchOperator() {
      object tmp = await ((OcaNumericObserverListBase)o).TryGetOperator();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaRelationalOperator)tmp;
      OnOperatorChanged(ret);
    }

    /// <summary>
    /// Relational operator used when comparing the value of the observed
    /// property to the threshold value.
    /// </summary>
    public OcaRelationalOperator? Operator {
      get {
        return _Operator;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverListBase)o).SetOperator(value.Value));
      }
    }

    private System.Boolean? _TwoWay;

    private event EventHandler<System.Boolean> _TwoWayChanged;
    private void OnTwoWayChanged(System.Boolean v) {
      _TwoWay = v;
      OnPropertyChanged("TwoWay");
      var handler = _TwoWayChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when TwoWay changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTwoWay" /> to update
    /// the value of TwoWay once.
    /// </remarks>
    public event EventHandler<System.Boolean> TwoWayChanged
    {
      add {
        lock (EventLock) {
          _TwoWayChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TwoWayChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="TwoWay" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTwoWayChanged" />.
    /// </remarks>
    public async Task FetchTwoWay() {
      object tmp = await ((OcaNumericObserverListBase)o).TryGetTwoWay();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnTwoWayChanged(ret);
    }

    /// <summary>
    /// True to emit a Triggered event upon crossing the threshold in either
    /// direction; false to emit only upon crossing in the primary direction
    /// (i.e. rising when Operator is set to GreaterThan or
    /// GreaterThanOrEqual; falling when Operator is set to LessThan or
    /// LessThanOrEqual; equality when Operator is set to Equality; inequality
    /// when Operator is set to Inequality).
    /// </summary>
    public System.Boolean? TwoWay {
      get {
        return _TwoWay;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverListBase)o).SetTwoWay(value.Value));
      }
    }

    private System.Double? _Hysteresis;

    private event EventHandler<System.Double> _HysteresisChanged;
    private void OnHysteresisChanged(System.Double v) {
      _Hysteresis = v;
      OnPropertyChanged("Hysteresis");
      var handler = _HysteresisChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Hysteresis changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchHysteresis" /> to update
    /// the value of Hysteresis once.
    /// </remarks>
    public event EventHandler<System.Double> HysteresisChanged
    {
      add {
        lock (EventLock) {
          _HysteresisChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _HysteresisChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Hysteresis" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnHysteresisChanged" />.
    /// </remarks>
    public async Task FetchHysteresis() {
      object tmp = await ((OcaNumericObserverListBase)o).TryGetHysteresis();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Double)tmp;
      OnHysteresisChanged(ret);
    }

    /// <summary>
    /// Hysteresis that is used when observing the property value. This
    /// indicates which amount must be added/subtracted from the Threshold
    /// value to raise or re-enable the Triggered event of this OcaObserver
    /// object. The rules for hysteresis handling depend upon the configured
    /// Operator and TwoWay properties. The Hysteresis property is ignored if
    /// the Operator property is 'Inequality'. If the State is Not Triggered
    /// it changes to Triggered if any of the ObservedProperties reaches the
    /// Threshold. If the State is Triggered it changes to Not Triggered only
    /// if all of the ObservedProperties no longer meet the ‘Threshold
    /// including Hysteresis’ .
    /// </summary>
    public System.Double? Hysteresis {
      get {
        return _Hysteresis;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverListBase)o).SetHysteresis(value.Value));
      }
    }

    private System.Single? _Period;

    private event EventHandler<System.Single> _PeriodChanged;
    private void OnPeriodChanged(System.Single v) {
      _Period = v;
      OnPropertyChanged("Period");
      var handler = _PeriodChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Period changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPeriod" /> to update
    /// the value of Period once.
    /// </remarks>
    public event EventHandler<System.Single> PeriodChanged
    {
      add {
        lock (EventLock) {
          _PeriodChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PeriodChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Period" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPeriodChanged" />.
    /// </remarks>
    public async Task FetchPeriod() {
      object tmp = await ((OcaNumericObserverListBase)o).TryGetPeriod();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Single)tmp;
      OnPeriodChanged(ret);
    }

    /// <summary>
    /// Repetition period or zero. If nonzero, the observer will retrieve the
    /// value and emit
    /// </summary>
    public System.Single? Period {
      get {
        return _Period;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNumericObserverListBase)o).SetPeriod(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaObserverState tmp;
        EncodersOcaObserverState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaProperty[] tmp;
        OCP1.DecoderArray<OcaProperty>(OcaProperty.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnObservedPropertiesChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnThresholdChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaRelationalOperator tmp;
        EncodersOcaRelationalOperator.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOperatorChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTwoWayChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnHysteresisChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPeriodChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="State" />, <see cref="ObservedProperties" />, <see cref="Threshold" />, <see cref="Operator" />, <see cref="TwoWay" />, <see cref="Hysteresis" />, <see cref="Period" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("ObservedProperties"))
        ret.Add(FetchObservedProperties());
      if (blacklist == null || !blacklist.Contains("Threshold"))
        ret.Add(FetchThreshold());
      if (blacklist == null || !blacklist.Contains("Operator"))
        ret.Add(FetchOperator());
      if (blacklist == null || !blacklist.Contains("TwoWay"))
        ret.Add(FetchTwoWay());
      if (blacklist == null || !blacklist.Contains("Hysteresis"))
        ret.Add(FetchHysteresis());
      if (blacklist == null || !blacklist.Contains("Period"))
        ret.Add(FetchPeriod());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("State", State);
      ret.Add("ObservedProperties", ObservedProperties);
      ret.Add("Threshold", Threshold);
      ret.Add("Operator", Operator);
      ret.Add("TwoWay", TwoWay);
      ret.Add("Hysteresis", Hysteresis);
      ret.Add("Period", Period);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNumericObserverListPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaNumericObserverList" /> object. This
  /// is usually created by calling <see cref="OcaNumericObserverList.FetchProperties" />.
  /// </summary>
  public class OcaNumericObserverListProperties : OcaNumericObserverListPropertiesBase, IRemoteProperties<OcaNumericObserverList>
  {
    /// <summary>
    /// Returns the <see cref="OcaNumericObserverList" /> object this properties object represents.
    /// </summary>
    public OcaNumericObserverList GetObject() {
      return (OcaNumericObserverList)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNumericObserverListProperties(OcaNumericObserverList o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaMediaClock3" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaMediaClock3Properties" />.
  /// </summary>
  public class OcaMediaClock3PropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 15 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private OcaMediaClockAvailability? _Availability;

    private event EventHandler<OcaMediaClockAvailability> _AvailabilityChanged;
    private void OnAvailabilityChanged(OcaMediaClockAvailability v) {
      _Availability = v;
      OnPropertyChanged("Availability");
      var handler = _AvailabilityChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Availability changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAvailability" /> to update
    /// the value of Availability once.
    /// </remarks>
    public event EventHandler<OcaMediaClockAvailability> AvailabilityChanged
    {
      add {
        lock (EventLock) {
          _AvailabilityChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AvailabilityChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Availability" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAvailabilityChanged" />.
    /// </remarks>
    public async Task FetchAvailability() {
      object tmp = await ((OcaMediaClock3Base)o).TryGetAvailability();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMediaClockAvailability)tmp;
      OnAvailabilityChanged(ret);
    }

    /// <summary>
    /// Availability of media clock.
    /// </summary>
    public OcaMediaClockAvailability? Availability {
      get {
        return _Availability;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMediaClock3Base)o).SetAvailability(value.Value));
      }
    }

    // private System.UInt32? _TimeSourceONo;

    private OcaTimePTP? _Offset;

    private event EventHandler<OcaTimePTP> _OffsetChanged;
    private void OnOffsetChanged(OcaTimePTP v) {
      _Offset = v;
      OnPropertyChanged("Offset");
      var handler = _OffsetChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Offset changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOffset" /> to update
    /// the value of Offset once.
    /// </remarks>
    public event EventHandler<OcaTimePTP> OffsetChanged
    {
      add {
        lock (EventLock) {
          _OffsetChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OffsetChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Offset" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOffsetChanged" />.
    /// </remarks>
    public async Task FetchOffset() {
      object tmp = await ((OcaMediaClock3Base)o).TryGetOffset();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTimePTP)tmp;
      OnOffsetChanged(ret);
    }

    /// <summary>
    /// Offset of media clock time from reference time. Note: For RTP-based
    /// media transport networks, this value is NOT the RTP time offset. RTP
    /// time offset is an implementation detail that is out of AES70's scope.
    /// </summary>
    public OcaTimePTP? Offset {
      get {
        return _Offset;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMediaClock3Base)o).SetOffset(value.Value));
      }
    }

    private OcaMediaClockRate _CurrentRate;

    private event EventHandler<OcaMediaClockRate> _CurrentRateChanged;
    private void OnCurrentRateChanged(OcaMediaClockRate v) {
      _CurrentRate = v;
      OnPropertyChanged("CurrentRate");
      var handler = _CurrentRateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when CurrentRate changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCurrentRate" /> to update
    /// the value of CurrentRate once.
    /// </remarks>
    public event EventHandler<OcaMediaClockRate> CurrentRateChanged
    {
      add {
        lock (EventLock) {
          _CurrentRateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _CurrentRateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="CurrentRate" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnCurrentRateChanged" />.
    /// </remarks>
    public async Task FetchCurrentRate() {
      object tmp = await ((OcaMediaClock3Base)o).TryGetCurrentRate();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<OcaMediaClockRate, System.UInt32>)tmp;
      OnCurrentRateChanged(ret);
    }

    /// <summary>
    /// Current clock rate
    /// </summary>
    public OcaMediaClockRate CurrentRate {
      get {
        return _CurrentRate;
      }
    }

    private Dictionary<System.UInt32, OcaMediaClockRate[]> _SupportedRates;

    private event EventHandler<Dictionary<System.UInt32, OcaMediaClockRate[]>> _SupportedRatesChanged;
    private void OnSupportedRatesChanged(Dictionary<System.UInt32, OcaMediaClockRate[]> v) {
      _SupportedRates = v;
      OnPropertyChanged("SupportedRates");
      var handler = _SupportedRatesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SupportedRates changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSupportedRates" /> to update
    /// the value of SupportedRates once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt32, OcaMediaClockRate[]>> SupportedRatesChanged
    {
      add {
        lock (EventLock) {
          _SupportedRatesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SupportedRatesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SupportedRates" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSupportedRatesChanged" />.
    /// </remarks>
    public async Task FetchSupportedRates() {
      object tmp = await ((OcaMediaClock3Base)o).TryGetSupportedRates();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt32, OcaMediaClockRate[]>)tmp;
      OnSupportedRatesChanged(ret);
    }

    /// <summary>
    /// Map of supported rates for each supported time source. Key of map is
    /// ONo of supported time source; value is list of supported clock rates
    /// for the given time source. Private parameter, does not generate
    /// property-change events.
    /// </summary>
    public Dictionary<System.UInt32, OcaMediaClockRate[]> SupportedRates {
      get {
        return _SupportedRates;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaMediaClockAvailability tmp;
        EncodersOcaMediaClockAvailability.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAvailabilityChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaTimePTP tmp;
        OcaTimePTP.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOffsetChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaMediaClockRate tmp;
        OcaMediaClockRate.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnCurrentRateChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        Dictionary<System.UInt32, OcaMediaClockRate[]> tmp;
        OCP1.DecoderMap<System.UInt32, OcaMediaClockRate[]>(OCP1.DecodeUInt32, OCP1.DecoderArray<OcaMediaClockRate>(OcaMediaClockRate.OCP1Decode))(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSupportedRatesChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Availability" />, <see cref="Offset" />, <see cref="CurrentRate" />, <see cref="SupportedRates" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Availability"))
        ret.Add(FetchAvailability());
      if (blacklist == null || !blacklist.Contains("Offset"))
        ret.Add(FetchOffset());
      if (blacklist == null || !blacklist.Contains("CurrentRate"))
        ret.Add(FetchCurrentRate());
      if (blacklist == null || !blacklist.Contains("SupportedRates"))
        ret.Add(FetchSupportedRates());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Availability", Availability);
      ret.Add("Offset", Offset);
      ret.Add("CurrentRate", CurrentRate);
      ret.Add("SupportedRates", SupportedRates);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaClock3PropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaMediaClock3" /> object. This
  /// is usually created by calling <see cref="OcaMediaClock3.FetchProperties" />.
  /// </summary>
  public class OcaMediaClock3Properties : OcaMediaClock3PropertiesBase, IRemoteProperties<OcaMediaClock3>
  {
    /// <summary>
    /// Returns the <see cref="OcaMediaClock3" /> object this properties object represents.
    /// </summary>
    public OcaMediaClock3 GetObject() {
      return (OcaMediaClock3)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaClock3Properties(OcaMediaClock3 o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaTimeSource" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaTimeSourceProperties" />.
  /// </summary>
  public class OcaTimeSourcePropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 16 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private OcaTimeSourceAvailability? _Availability;

    private event EventHandler<OcaTimeSourceAvailability> _AvailabilityChanged;
    private void OnAvailabilityChanged(OcaTimeSourceAvailability v) {
      _Availability = v;
      OnPropertyChanged("Availability");
      var handler = _AvailabilityChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Availability changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAvailability" /> to update
    /// the value of Availability once.
    /// </remarks>
    public event EventHandler<OcaTimeSourceAvailability> AvailabilityChanged
    {
      add {
        lock (EventLock) {
          _AvailabilityChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AvailabilityChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Availability" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAvailabilityChanged" />.
    /// </remarks>
    public async Task FetchAvailability() {
      object tmp = await ((OcaTimeSourceBase)o).TryGetAvailability();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTimeSourceAvailability)tmp;
      OnAvailabilityChanged(ret);
    }

    /// <summary>
    /// Availability of this time source.
    /// </summary>
    public OcaTimeSourceAvailability? Availability {
      get {
        return _Availability;
      }
    }

    private OcaTimeProtocol? _Protocol;

    private event EventHandler<OcaTimeProtocol> _ProtocolChanged;
    private void OnProtocolChanged(OcaTimeProtocol v) {
      _Protocol = v;
      OnPropertyChanged("Protocol");
      var handler = _ProtocolChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Protocol changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchProtocol" /> to update
    /// the value of Protocol once.
    /// </remarks>
    public event EventHandler<OcaTimeProtocol> ProtocolChanged
    {
      add {
        lock (EventLock) {
          _ProtocolChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ProtocolChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Protocol" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnProtocolChanged" />.
    /// </remarks>
    public async Task FetchProtocol() {
      object tmp = await ((OcaTimeSourceBase)o).TryGetProtocol();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTimeProtocol)tmp;
      OnProtocolChanged(ret);
    }

    /// <summary>
    /// Time transport protocol used by this time source
    /// </summary>
    public OcaTimeProtocol? Protocol {
      get {
        return _Protocol;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaTimeSourceBase)o).SetProtocol(value.Value));
      }
    }

    private System.String _Parameters;

    private event EventHandler<System.String> _ParametersChanged;
    private void OnParametersChanged(System.String v) {
      _Parameters = v;
      OnPropertyChanged("Parameters");
      var handler = _ParametersChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Parameters changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchParameters" /> to update
    /// the value of Parameters once.
    /// </remarks>
    public event EventHandler<System.String> ParametersChanged
    {
      add {
        lock (EventLock) {
          _ParametersChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ParametersChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Parameters" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnParametersChanged" />.
    /// </remarks>
    public async Task FetchParameters() {
      object tmp = await ((OcaTimeSourceBase)o).TryGetParameters();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnParametersChanged(ret);
    }

    /// <summary>
    /// Parameters (identifiers, modifiers, etc.) for this time source .
    /// Content is an SDP timestamp reference specification as defined in
    /// RFC7273, section 4.8.
    /// </summary>
    public System.String Parameters {
      get {
        return _Parameters;
      }
      set {
        HandleAsyncError(((OcaTimeSourceBase)o).SetParameters(value));
      }
    }

    private OcaTimeReferenceType? _ReferenceType;

    private event EventHandler<OcaTimeReferenceType> _ReferenceTypeChanged;
    private void OnReferenceTypeChanged(OcaTimeReferenceType v) {
      _ReferenceType = v;
      OnPropertyChanged("ReferenceType");
      var handler = _ReferenceTypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ReferenceType changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReferenceType" /> to update
    /// the value of ReferenceType once.
    /// </remarks>
    public event EventHandler<OcaTimeReferenceType> ReferenceTypeChanged
    {
      add {
        lock (EventLock) {
          _ReferenceTypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReferenceTypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ReferenceType" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReferenceTypeChanged" />.
    /// </remarks>
    public async Task FetchReferenceType() {
      object tmp = await ((OcaTimeSourceBase)o).TryGetReferenceType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTimeReferenceType)tmp;
      OnReferenceTypeChanged(ret);
    }

    /// <summary>
    /// Type of time reference to which this time source is synced, if any.
    /// </summary>
    public OcaTimeReferenceType? ReferenceType {
      get {
        return _ReferenceType;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaTimeSourceBase)o).SetReferenceType(value.Value));
      }
    }

    private System.String _ReferenceID;

    private event EventHandler<System.String> _ReferenceIDChanged;
    private void OnReferenceIDChanged(System.String v) {
      _ReferenceID = v;
      OnPropertyChanged("ReferenceID");
      var handler = _ReferenceIDChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ReferenceID changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchReferenceID" /> to update
    /// the value of ReferenceID once.
    /// </remarks>
    public event EventHandler<System.String> ReferenceIDChanged
    {
      add {
        lock (EventLock) {
          _ReferenceIDChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ReferenceIDChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ReferenceID" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnReferenceIDChanged" />.
    /// </remarks>
    public async Task FetchReferenceID() {
      object tmp = await ((OcaTimeSourceBase)o).TryGetReferenceID();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnReferenceIDChanged(ret);
    }

    /// <summary>
    /// Identifier of reference to which this time source is synced, if any.
    /// Not needed for all reference types.
    /// </summary>
    public System.String ReferenceID {
      get {
        return _ReferenceID;
      }
      set {
        HandleAsyncError(((OcaTimeSourceBase)o).SetReferenceID(value));
      }
    }

    private OcaTimeSourceSyncStatus? _SyncStatus;

    private event EventHandler<OcaTimeSourceSyncStatus> _SyncStatusChanged;
    private void OnSyncStatusChanged(OcaTimeSourceSyncStatus v) {
      _SyncStatus = v;
      OnPropertyChanged("SyncStatus");
      var handler = _SyncStatusChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SyncStatus changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSyncStatus" /> to update
    /// the value of SyncStatus once.
    /// </remarks>
    public event EventHandler<OcaTimeSourceSyncStatus> SyncStatusChanged
    {
      add {
        lock (EventLock) {
          _SyncStatusChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SyncStatusChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SyncStatus" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSyncStatusChanged" />.
    /// </remarks>
    public async Task FetchSyncStatus() {
      object tmp = await ((OcaTimeSourceBase)o).TryGetSyncStatus();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTimeSourceSyncStatus)tmp;
      OnSyncStatusChanged(ret);
    }

    /// <summary>
    /// Synchronization status of this time source.
    /// </summary>
    public OcaTimeSourceSyncStatus? SyncStatus {
      get {
        return _SyncStatus;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaTimeSourceAvailability tmp;
        EncodersOcaTimeSourceAvailability.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAvailabilityChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaTimeProtocol tmp;
        EncodersOcaTimeProtocol.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnProtocolChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnParametersChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaTimeReferenceType tmp;
        EncodersOcaTimeReferenceType.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReferenceTypeChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnReferenceIDChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        OcaTimeSourceSyncStatus tmp;
        EncodersOcaTimeSourceSyncStatus.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSyncStatusChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Availability" />, <see cref="Protocol" />, <see cref="Parameters" />, <see cref="ReferenceType" />, <see cref="ReferenceID" />, <see cref="SyncStatus" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Availability"))
        ret.Add(FetchAvailability());
      if (blacklist == null || !blacklist.Contains("Protocol"))
        ret.Add(FetchProtocol());
      if (blacklist == null || !blacklist.Contains("Parameters"))
        ret.Add(FetchParameters());
      if (blacklist == null || !blacklist.Contains("ReferenceType"))
        ret.Add(FetchReferenceType());
      if (blacklist == null || !blacklist.Contains("ReferenceID"))
        ret.Add(FetchReferenceID());
      if (blacklist == null || !blacklist.Contains("SyncStatus"))
        ret.Add(FetchSyncStatus());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Availability", Availability);
      ret.Add("Protocol", Protocol);
      ret.Add("Parameters", Parameters);
      ret.Add("ReferenceType", ReferenceType);
      ret.Add("ReferenceID", ReferenceID);
      ret.Add("SyncStatus", SyncStatus);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTimeSourcePropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaTimeSource" /> object. This
  /// is usually created by calling <see cref="OcaTimeSource.FetchProperties" />.
  /// </summary>
  public class OcaTimeSourceProperties : OcaTimeSourcePropertiesBase, IRemoteProperties<OcaTimeSource>
  {
    /// <summary>
    /// Returns the <see cref="OcaTimeSource" /> object this properties object represents.
    /// </summary>
    public OcaTimeSource GetObject() {
      return (OcaTimeSource)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTimeSourceProperties(OcaTimeSource o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaPhysicalPosition" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaPhysicalPositionProperties" />.
  /// </summary>
  public class OcaPhysicalPositionPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 17 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private OcaPositionCoordinateSystem? _CoordinateSystem;

    private event EventHandler<OcaPositionCoordinateSystem> _CoordinateSystemChanged;
    private void OnCoordinateSystemChanged(OcaPositionCoordinateSystem v) {
      _CoordinateSystem = v;
      OnPropertyChanged("CoordinateSystem");
      var handler = _CoordinateSystemChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when CoordinateSystem changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCoordinateSystem" /> to update
    /// the value of CoordinateSystem once.
    /// </remarks>
    public event EventHandler<OcaPositionCoordinateSystem> CoordinateSystemChanged
    {
      add {
        lock (EventLock) {
          _CoordinateSystemChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _CoordinateSystemChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="CoordinateSystem" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnCoordinateSystemChanged" />.
    /// </remarks>
    public async Task FetchCoordinateSystem() {
      object tmp = await ((OcaPhysicalPositionBase)o).TryGetCoordinateSystem();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPositionCoordinateSystem)tmp;
      OnCoordinateSystemChanged(ret);
    }

    /// <summary>
    /// Type of physical coordinate system this object uses. Read-only, set at
    /// object construction time.
    /// </summary>
    public OcaPositionCoordinateSystem? CoordinateSystem {
      get {
        return _CoordinateSystem;
      }
    }

    private OcaBitSet16 _PositionDescriptorFieldFlags;

    private event EventHandler<OcaBitSet16> _PositionDescriptorFieldFlagsChanged;
    private void OnPositionDescriptorFieldFlagsChanged(OcaBitSet16 v) {
      _PositionDescriptorFieldFlags = v;
      OnPropertyChanged("PositionDescriptorFieldFlags");
      var handler = _PositionDescriptorFieldFlagsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when PositionDescriptorFieldFlags changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPositionDescriptorFieldFlags" /> to update
    /// the value of PositionDescriptorFieldFlags once.
    /// </remarks>
    public event EventHandler<OcaBitSet16> PositionDescriptorFieldFlagsChanged
    {
      add {
        lock (EventLock) {
          _PositionDescriptorFieldFlagsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PositionDescriptorFieldFlagsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="PositionDescriptorFieldFlags" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPositionDescriptorFieldFlagsChanged" />.
    /// </remarks>
    public async Task FetchPositionDescriptorFieldFlags() {
      object tmp = await ((OcaPhysicalPositionBase)o).TryGetPositionDescriptorFieldFlags();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaBitSet16)tmp;
      OnPositionDescriptorFieldFlagsChanged(ret);
    }

    /// <summary>
    /// Position descriptor field flags. Describe which position descriptor
    /// fields are used by this object. Read-only, set at object construction
    /// time.
    /// </summary>
    public OcaBitSet16 PositionDescriptorFieldFlags {
      get {
        return _PositionDescriptorFieldFlags;
      }
    }

    private OcaPositionDescriptor _PositionDescriptor;

    /// <summary>Minimum value of <see cref="PositionDescriptor" /></summary>
    public OcaPositionDescriptor MinPositionDescriptor;

    /// <summary>Maximum value of <see cref="PositionDescriptor" /></summary>
    public OcaPositionDescriptor MaxPositionDescriptor;

    private event EventHandler<OcaPositionDescriptor> _PositionDescriptorChanged;
    private void OnPositionDescriptorChanged(OcaPositionDescriptor v) {
      _PositionDescriptor = v;
      OnPropertyChanged("PositionDescriptor");
      var handler = _PositionDescriptorChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when PositionDescriptor changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPositionDescriptor" /> to update
    /// the value of PositionDescriptor once.
    /// </remarks>
    public event EventHandler<OcaPositionDescriptor> PositionDescriptorChanged
    {
      add {
        lock (EventLock) {
          _PositionDescriptorChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PositionDescriptorChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="PositionDescriptor" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPositionDescriptorChanged" />.
    /// </remarks>
    public async Task FetchPositionDescriptor() {
      object tmp = await ((OcaPhysicalPositionBase)o).TryGetPositionDescriptor();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<OcaPositionDescriptor, OcaPositionDescriptor, OcaPositionDescriptor>)tmp;

      OnPositionDescriptorChanged(ret.Item1);
      if (ret.Count > 1)
        MinPositionDescriptor = ret.Item2;
      if (ret.Count > 2)
        MaxPositionDescriptor = ret.Item3;
    }

    /// <summary>
    /// Position coordinates. For details, see AES70-1, section 5.5.9 and the
    /// <see cref="DeusO.AES70.OcaPositionDescriptor" /> datatype definition.
    /// </summary>
    public OcaPositionDescriptor PositionDescriptor {
      get {
        return _PositionDescriptor;
      }
      set {
        HandleAsyncError(((OcaPhysicalPositionBase)o).SetPositionDescriptor(value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaPositionCoordinateSystem tmp;
        EncodersOcaPositionCoordinateSystem.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnCoordinateSystemChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaBitSet16 tmp;
        OCP1.DecoderBitSet16<OcaBitSet16>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPositionDescriptorFieldFlagsChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaPositionDescriptor tmp;
        OcaPositionDescriptor.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPositionDescriptorChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="CoordinateSystem" />, <see cref="PositionDescriptorFieldFlags" />, <see cref="PositionDescriptor" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("CoordinateSystem"))
        ret.Add(FetchCoordinateSystem());
      if (blacklist == null || !blacklist.Contains("PositionDescriptorFieldFlags"))
        ret.Add(FetchPositionDescriptorFieldFlags());
      if (blacklist == null || !blacklist.Contains("PositionDescriptor"))
        ret.Add(FetchPositionDescriptor());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("CoordinateSystem", CoordinateSystem);
      ret.Add("PositionDescriptorFieldFlags", PositionDescriptorFieldFlags);
      ret.Add("PositionDescriptor", PositionDescriptor);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPhysicalPositionPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaPhysicalPosition" /> object. This
  /// is usually created by calling <see cref="OcaPhysicalPosition.FetchProperties" />.
  /// </summary>
  public class OcaPhysicalPositionProperties : OcaPhysicalPositionPropertiesBase, IRemoteProperties<OcaPhysicalPosition>
  {
    /// <summary>
    /// Returns the <see cref="OcaPhysicalPosition" /> object this properties object represents.
    /// </summary>
    public OcaPhysicalPosition GetObject() {
      return (OcaPhysicalPosition)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPhysicalPositionProperties(OcaPhysicalPosition o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaAgent" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaAgentProperties" />.
  /// </summary>
  public class OcaAgentPropertiesBase : OcaRootPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.String _Label;

    private event EventHandler<System.String> _LabelChanged;
    private void OnLabelChanged(System.String v) {
      _Label = v;
      OnPropertyChanged("Label");
      var handler = _LabelChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Label changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLabel" /> to update
    /// the value of Label once.
    /// </remarks>
    public event EventHandler<System.String> LabelChanged
    {
      add {
        lock (EventLock) {
          _LabelChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LabelChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Label" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLabelChanged" />.
    /// </remarks>
    public async Task FetchLabel() {
      object tmp = await ((OcaAgentBase)o).TryGetLabel();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnLabelChanged(ret);
    }

    /// <summary>
    /// User-specified label.
    /// </summary>
    public System.String Label {
      get {
        return _Label;
      }
      set {
        HandleAsyncError(((OcaAgentBase)o).SetLabel(value));
      }
    }

    private System.UInt32? _Owner;

    private event EventHandler<System.UInt32> _OwnerChanged;
    private void OnOwnerChanged(System.UInt32 v) {
      _Owner = v;
      OnPropertyChanged("Owner");
      var handler = _OwnerChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Owner changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOwner" /> to update
    /// the value of Owner once.
    /// </remarks>
    public event EventHandler<System.UInt32> OwnerChanged
    {
      add {
        lock (EventLock) {
          _OwnerChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OwnerChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Owner" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOwnerChanged" />.
    /// </remarks>
    public async Task FetchOwner() {
      object tmp = await ((OcaAgentBase)o).TryGetOwner();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnOwnerChanged(ret);
    }

    /// <summary>
    /// Object number of block that contains this agent.
    /// </summary>
    public System.UInt32? Owner {
      get {
        return _Owner;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 2) return;
      if (ID.DefLevel < 2)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLabelChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOwnerChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Label" />, <see cref="Owner" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Label"))
        ret.Add(FetchLabel());
      if (blacklist == null || !blacklist.Contains("Owner"))
        ret.Add(FetchOwner());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Label", Label);
      ret.Add("Owner", Owner);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaAgentPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaAgent" /> object. This
  /// is usually created by calling <see cref="OcaAgent.FetchProperties" />.
  /// </summary>
  public class OcaAgentProperties : OcaAgentPropertiesBase, IRemoteProperties<OcaAgent>
  {
    /// <summary>
    /// Returns the <see cref="OcaAgent" /> object this properties object represents.
    /// </summary>
    public OcaAgent GetObject() {
      return (OcaAgent)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaAgentProperties(OcaAgent o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaControlNetwork" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaControlNetworkProperties" />.
  /// </summary>
  public class OcaControlNetworkPropertiesBase : OcaApplicationNetworkPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 4, 1 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private OcaNetworkControlProtocol? _Protocol;

    private event EventHandler<OcaNetworkControlProtocol> _ProtocolChanged;
    private void OnProtocolChanged(OcaNetworkControlProtocol v) {
      _Protocol = v;
      OnPropertyChanged("Protocol");
      var handler = _ProtocolChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Protocol changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchProtocol" /> to update
    /// the value of Protocol once.
    /// </remarks>
    public event EventHandler<OcaNetworkControlProtocol> ProtocolChanged
    {
      add {
        lock (EventLock) {
          _ProtocolChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ProtocolChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Protocol" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnProtocolChanged" />.
    /// </remarks>
    public async Task FetchProtocol() {
      object tmp = await ((OcaControlNetworkBase)o).TryGetControlProtocol();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkControlProtocol)tmp;
      OnProtocolChanged(ret);
    }

    /// <summary>
    /// Type of control protocol used by the network (OCAnn). Read-only
    /// property.
    /// </summary>
    public OcaNetworkControlProtocol? Protocol {
      get {
        return _Protocol;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaNetworkControlProtocol tmp;
        EncodersOcaNetworkControlProtocol.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnProtocolChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Protocol" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Protocol"))
        ret.Add(FetchProtocol());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Protocol", Protocol);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaControlNetworkPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaControlNetwork" /> object. This
  /// is usually created by calling <see cref="OcaControlNetwork.FetchProperties" />.
  /// </summary>
  public class OcaControlNetworkProperties : OcaControlNetworkPropertiesBase, IRemoteProperties<OcaControlNetwork>
  {
    /// <summary>
    /// Returns the <see cref="OcaControlNetwork" /> object this properties object represents.
    /// </summary>
    public OcaControlNetwork GetObject() {
      return (OcaControlNetwork)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaControlNetworkProperties(OcaControlNetwork o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaMediaTransportNetwork" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaMediaTransportNetworkProperties" />.
  /// </summary>
  public class OcaMediaTransportNetworkPropertiesBase : OcaApplicationNetworkPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 4, 2 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private OcaNetworkMediaProtocol? _Protocol;

    private event EventHandler<OcaNetworkMediaProtocol> _ProtocolChanged;
    private void OnProtocolChanged(OcaNetworkMediaProtocol v) {
      _Protocol = v;
      OnPropertyChanged("Protocol");
      var handler = _ProtocolChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Protocol changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchProtocol" /> to update
    /// the value of Protocol once.
    /// </remarks>
    public event EventHandler<OcaNetworkMediaProtocol> ProtocolChanged
    {
      add {
        lock (EventLock) {
          _ProtocolChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ProtocolChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Protocol" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnProtocolChanged" />.
    /// </remarks>
    public async Task FetchProtocol() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetMediaProtocol();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkMediaProtocol)tmp;
      OnProtocolChanged(ret);
    }

    /// <summary>
    /// Type of media transport protocol used by the network.
    /// </summary>
    public OcaNetworkMediaProtocol? Protocol {
      get {
        return _Protocol;
      }
    }

    private OcaPort[] _Ports;

    private event EventHandler<OcaPort[]> _PortsChanged;
    private void OnPortsChanged(OcaPort[] v) {
      _Ports = v;
      OnPropertyChanged("Ports");
      var handler = _PortsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Ports changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPorts" /> to update
    /// the value of Ports once.
    /// </remarks>
    public event EventHandler<OcaPort[]> PortsChanged
    {
      add {
        lock (EventLock) {
          _PortsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PortsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Ports" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPortsChanged" />.
    /// </remarks>
    public async Task FetchPorts() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetPorts();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPort[])tmp;
      OnPortsChanged(ret);
    }

    /// <summary>
    /// The list of ports this network has. Note that these represent network
    /// channels of the media transport network. Each input port represents a
    /// source (transmit) network channel, each output port represents a sink
    /// (receive) network channel. Such network channels are directly linked
    /// to the ports, so the first input port represents the first source
    /// network channel, etc.
    /// </summary>
    public OcaPort[] Ports {
      get {
        return _Ports;
      }
    }

    private System.UInt16? _MaxSourceConnectors;

    private event EventHandler<System.UInt16> _MaxSourceConnectorsChanged;
    private void OnMaxSourceConnectorsChanged(System.UInt16 v) {
      _MaxSourceConnectors = v;
      OnPropertyChanged("MaxSourceConnectors");
      var handler = _MaxSourceConnectorsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MaxSourceConnectors changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMaxSourceConnectors" /> to update
    /// the value of MaxSourceConnectors once.
    /// </remarks>
    public event EventHandler<System.UInt16> MaxSourceConnectorsChanged
    {
      add {
        lock (EventLock) {
          _MaxSourceConnectorsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MaxSourceConnectorsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MaxSourceConnectors" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMaxSourceConnectorsChanged" />.
    /// </remarks>
    public async Task FetchMaxSourceConnectors() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetMaxSourceConnectors();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnMaxSourceConnectorsChanged(ret);
    }

    /// <summary>
    /// The maximum number of source connectors this media transport network
    /// can have (read-only property).
    /// </summary>
    public System.UInt16? MaxSourceConnectors {
      get {
        return _MaxSourceConnectors;
      }
    }

    private System.UInt16? _MaxSinkConnectors;

    private event EventHandler<System.UInt16> _MaxSinkConnectorsChanged;
    private void OnMaxSinkConnectorsChanged(System.UInt16 v) {
      _MaxSinkConnectors = v;
      OnPropertyChanged("MaxSinkConnectors");
      var handler = _MaxSinkConnectorsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MaxSinkConnectors changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMaxSinkConnectors" /> to update
    /// the value of MaxSinkConnectors once.
    /// </remarks>
    public event EventHandler<System.UInt16> MaxSinkConnectorsChanged
    {
      add {
        lock (EventLock) {
          _MaxSinkConnectorsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MaxSinkConnectorsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MaxSinkConnectors" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMaxSinkConnectorsChanged" />.
    /// </remarks>
    public async Task FetchMaxSinkConnectors() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetMaxSinkConnectors();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnMaxSinkConnectorsChanged(ret);
    }

    /// <summary>
    /// The maximum number of sink connectors this media transport network can
    /// have (read-only property).
    /// </summary>
    public System.UInt16? MaxSinkConnectors {
      get {
        return _MaxSinkConnectors;
      }
    }

    private System.UInt16? _MaxPinsPerConnector;

    private event EventHandler<System.UInt16> _MaxPinsPerConnectorChanged;
    private void OnMaxPinsPerConnectorChanged(System.UInt16 v) {
      _MaxPinsPerConnector = v;
      OnPropertyChanged("MaxPinsPerConnector");
      var handler = _MaxPinsPerConnectorChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MaxPinsPerConnector changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMaxPinsPerConnector" /> to update
    /// the value of MaxPinsPerConnector once.
    /// </remarks>
    public event EventHandler<System.UInt16> MaxPinsPerConnectorChanged
    {
      add {
        lock (EventLock) {
          _MaxPinsPerConnectorChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MaxPinsPerConnectorChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MaxPinsPerConnector" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMaxPinsPerConnectorChanged" />.
    /// </remarks>
    public async Task FetchMaxPinsPerConnector() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetMaxPinsPerConnector();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnMaxPinsPerConnectorChanged(ret);
    }

    /// <summary>
    /// The maximum number of pins (channels) in a connector that this network
    /// will support.
    /// </summary>
    public System.UInt16? MaxPinsPerConnector {
      get {
        return _MaxPinsPerConnector;
      }
    }

    private System.UInt16? _MaxPortsPerPin;

    private event EventHandler<System.UInt16> _MaxPortsPerPinChanged;
    private void OnMaxPortsPerPinChanged(System.UInt16 v) {
      _MaxPortsPerPin = v;
      OnPropertyChanged("MaxPortsPerPin");
      var handler = _MaxPortsPerPinChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MaxPortsPerPin changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMaxPortsPerPin" /> to update
    /// the value of MaxPortsPerPin once.
    /// </remarks>
    public event EventHandler<System.UInt16> MaxPortsPerPinChanged
    {
      add {
        lock (EventLock) {
          _MaxPortsPerPinChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MaxPortsPerPinChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MaxPortsPerPin" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMaxPortsPerPinChanged" />.
    /// </remarks>
    public async Task FetchMaxPortsPerPin() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetMaxPortsPerPin();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnMaxPortsPerPinChanged(ret);
    }

    /// <summary>
    /// The maximum number of ports per pin that this network will support.
    /// Value of zero indicates there is no specific limit.
    /// </summary>
    public System.UInt16? MaxPortsPerPin {
      get {
        return _MaxPortsPerPin;
      }
    }

    private System.Single? _AlignmentLevel;

    /// <summary>Minimum value of <see cref="AlignmentLevel" /></summary>
    public System.Single? MinAlignmentLevel;

    /// <summary>Maximum value of <see cref="AlignmentLevel" /></summary>
    public System.Single? MaxAlignmentLevel;

    private event EventHandler<System.Single> _AlignmentLevelChanged;
    private void OnAlignmentLevelChanged(System.Single v) {
      _AlignmentLevel = v;
      OnPropertyChanged("AlignmentLevel");
      var handler = _AlignmentLevelChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when AlignmentLevel changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAlignmentLevel" /> to update
    /// the value of AlignmentLevel once.
    /// </remarks>
    public event EventHandler<System.Single> AlignmentLevelChanged
    {
      add {
        lock (EventLock) {
          _AlignmentLevelChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AlignmentLevelChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="AlignmentLevel" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAlignmentLevelChanged" />.
    /// </remarks>
    public async Task FetchAlignmentLevel() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetAlignmentLevel();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnAlignmentLevelChanged(ret.Item1);
      if (ret.Count > 1)
        MinAlignmentLevel = ret.Item2;
      if (ret.Count > 2)
        MaxAlignmentLevel = ret.Item3;
    }

    /// <summary>
    /// Default alignment level value for newly-created
    /// OcaMedia{Source|Sink}Connector elements. The min and max values of
    /// this property define respectively the lowest and highest alignment
    /// level values that may be specified when adding connectors to this
    /// network.
    /// </summary>
    public System.Single? AlignmentLevel {
      get {
        return _AlignmentLevel;
      }
    }

    private System.Single? _AlignmentGain;

    /// <summary>Minimum value of <see cref="AlignmentGain" /></summary>
    public System.Single? MinAlignmentGain;

    /// <summary>Maximum value of <see cref="AlignmentGain" /></summary>
    public System.Single? MaxAlignmentGain;

    private event EventHandler<System.Single> _AlignmentGainChanged;
    private void OnAlignmentGainChanged(System.Single v) {
      _AlignmentGain = v;
      OnPropertyChanged("AlignmentGain");
      var handler = _AlignmentGainChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when AlignmentGain changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAlignmentGain" /> to update
    /// the value of AlignmentGain once.
    /// </remarks>
    public event EventHandler<System.Single> AlignmentGainChanged
    {
      add {
        lock (EventLock) {
          _AlignmentGainChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AlignmentGainChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="AlignmentGain" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAlignmentGainChanged" />.
    /// </remarks>
    public async Task FetchAlignmentGain() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetAlignmentGain();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Arguments<System.Single, System.Single, System.Single>)tmp;

      OnAlignmentGainChanged(ret.Item1);
      if (ret.Count > 1)
        MinAlignmentGain = ret.Item2;
      if (ret.Count > 2)
        MaxAlignmentGain = ret.Item3;
    }

    /// <summary>
    /// Default value of AlignmentGain for newly-created
    /// OcaMediaSinkConnectors attached to this network. The min and max
    /// values of this property define respectively the lowest and highest
    /// alignment level values that may be specified when adding sink
    /// connectors to this network.
    /// </summary>
    public System.Single? AlignmentGain {
      get {
        return _AlignmentGain;
      }
    }

    private OcaMediaSinkConnector[] _SinkConnectors;

    private event EventHandler<OcaMediaSinkConnector[]> _SinkConnectorsChanged;
    private void OnSinkConnectorsChanged(OcaMediaSinkConnector[] v) {
      _SinkConnectors = v;
      OnPropertyChanged("SinkConnectors");
      var handler = _SinkConnectorsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SinkConnectors changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSinkConnectors" /> to update
    /// the value of SinkConnectors once.
    /// </remarks>
    public event EventHandler<OcaMediaSinkConnector[]> SinkConnectorsChanged
    {
      add {
        lock (EventLock) {
          _SinkConnectorsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SinkConnectorsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SinkConnectors" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSinkConnectorsChanged" />.
    /// </remarks>
    public async Task FetchSinkConnectors() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetSinkConnectors();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMediaSinkConnector[])tmp;
      OnSinkConnectorsChanged(ret);
    }

    /// <summary>
    /// The list of sink connectors this network has. This is a private
    /// property, so it does not generate property-change events. It may be
    /// accessed by the relevant methods.
    /// </summary>
    public OcaMediaSinkConnector[] SinkConnectors {
      get {
        return _SinkConnectors;
      }
    }

    private OcaMediaSourceConnector[] _SourceConnectors;

    private event EventHandler<OcaMediaSourceConnector[]> _SourceConnectorsChanged;
    private void OnSourceConnectorsChanged(OcaMediaSourceConnector[] v) {
      _SourceConnectors = v;
      OnPropertyChanged("SourceConnectors");
      var handler = _SourceConnectorsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SourceConnectors changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSourceConnectors" /> to update
    /// the value of SourceConnectors once.
    /// </remarks>
    public event EventHandler<OcaMediaSourceConnector[]> SourceConnectorsChanged
    {
      add {
        lock (EventLock) {
          _SourceConnectorsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SourceConnectorsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SourceConnectors" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSourceConnectorsChanged" />.
    /// </remarks>
    public async Task FetchSourceConnectors() {
      object tmp = await ((OcaMediaTransportNetworkBase)o).TryGetSourceConnectors();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMediaSourceConnector[])tmp;
      OnSourceConnectorsChanged(ret);
    }

    /// <summary>
    /// The list of source connectors this network has. This is a private
    /// property, so it does not generate property-change events. It may be
    /// accessed by the relevant methods.
    /// </summary>
    public OcaMediaSourceConnector[] SourceConnectors {
      get {
        return _SourceConnectors;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaNetworkMediaProtocol tmp;
        EncodersOcaNetworkMediaProtocol.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnProtocolChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        OcaPort[] tmp;
        OCP1.DecoderArray<OcaPort>(OcaPort.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPortsChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMaxSourceConnectorsChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMaxSinkConnectorsChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMaxPinsPerConnectorChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMaxPortsPerPinChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAlignmentLevelChanged(tmp);
        }

        return;
      }

      if (index == 8) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAlignmentGainChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Protocol" />, <see cref="Ports" />, <see cref="MaxSourceConnectors" />, <see cref="MaxSinkConnectors" />, <see cref="MaxPinsPerConnector" />, <see cref="MaxPortsPerPin" />, <see cref="AlignmentLevel" />, <see cref="AlignmentGain" />, <see cref="SinkConnectors" />, <see cref="SourceConnectors" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Protocol"))
        ret.Add(FetchProtocol());
      if (blacklist == null || !blacklist.Contains("Ports"))
        ret.Add(FetchPorts());
      if (blacklist == null || !blacklist.Contains("MaxSourceConnectors"))
        ret.Add(FetchMaxSourceConnectors());
      if (blacklist == null || !blacklist.Contains("MaxSinkConnectors"))
        ret.Add(FetchMaxSinkConnectors());
      if (blacklist == null || !blacklist.Contains("MaxPinsPerConnector"))
        ret.Add(FetchMaxPinsPerConnector());
      if (blacklist == null || !blacklist.Contains("MaxPortsPerPin"))
        ret.Add(FetchMaxPortsPerPin());
      if (blacklist == null || !blacklist.Contains("AlignmentLevel"))
        ret.Add(FetchAlignmentLevel());
      if (blacklist == null || !blacklist.Contains("AlignmentGain"))
        ret.Add(FetchAlignmentGain());
      if (blacklist == null || !blacklist.Contains("SinkConnectors"))
        ret.Add(FetchSinkConnectors());
      if (blacklist == null || !blacklist.Contains("SourceConnectors"))
        ret.Add(FetchSourceConnectors());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Protocol", Protocol);
      ret.Add("Ports", Ports);
      ret.Add("MaxSourceConnectors", MaxSourceConnectors);
      ret.Add("MaxSinkConnectors", MaxSinkConnectors);
      ret.Add("MaxPinsPerConnector", MaxPinsPerConnector);
      ret.Add("MaxPortsPerPin", MaxPortsPerPin);
      ret.Add("AlignmentLevel", AlignmentLevel);
      ret.Add("AlignmentGain", AlignmentGain);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaTransportNetworkPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaMediaTransportNetwork" /> object. This
  /// is usually created by calling <see cref="OcaMediaTransportNetwork.FetchProperties" />.
  /// </summary>
  public class OcaMediaTransportNetworkProperties : OcaMediaTransportNetworkPropertiesBase, IRemoteProperties<OcaMediaTransportNetwork>
  {
    /// <summary>
    /// Returns the <see cref="OcaMediaTransportNetwork" /> object this properties object represents.
    /// </summary>
    public OcaMediaTransportNetwork GetObject() {
      return (OcaMediaTransportNetwork)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaTransportNetworkProperties(OcaMediaTransportNetwork o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaApplicationNetwork" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaApplicationNetworkProperties" />.
  /// </summary>
  public class OcaApplicationNetworkPropertiesBase : OcaRootPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 4 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private System.String _Label;

    private event EventHandler<System.String> _LabelChanged;
    private void OnLabelChanged(System.String v) {
      _Label = v;
      OnPropertyChanged("Label");
      var handler = _LabelChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Label changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLabel" /> to update
    /// the value of Label once.
    /// </remarks>
    public event EventHandler<System.String> LabelChanged
    {
      add {
        lock (EventLock) {
          _LabelChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LabelChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Label" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLabelChanged" />.
    /// </remarks>
    public async Task FetchLabel() {
      object tmp = await ((OcaApplicationNetworkBase)o).TryGetLabel();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnLabelChanged(ret);
    }

    /// <summary>
    /// Specific label of the network. Can be used to provide human readable
    /// information about the network. The label can be get and set over any
    /// network.
    /// </summary>
    public System.String Label {
      get {
        return _Label;
      }
      set {
        HandleAsyncError(((OcaApplicationNetworkBase)o).SetLabel(value));
      }
    }

    private System.UInt32? _Owner;

    private event EventHandler<System.UInt32> _OwnerChanged;
    private void OnOwnerChanged(System.UInt32 v) {
      _Owner = v;
      OnPropertyChanged("Owner");
      var handler = _OwnerChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Owner changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOwner" /> to update
    /// the value of Owner once.
    /// </remarks>
    public event EventHandler<System.UInt32> OwnerChanged
    {
      add {
        lock (EventLock) {
          _OwnerChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OwnerChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Owner" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOwnerChanged" />.
    /// </remarks>
    public async Task FetchOwner() {
      object tmp = await ((OcaApplicationNetworkBase)o).TryGetOwner();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnOwnerChanged(ret);
    }

    /// <summary>
    /// Object number of block that contains this network.
    /// </summary>
    public System.UInt32? Owner {
      get {
        return _Owner;
      }
    }

    private System.Byte[] _ServiceID;

    private event EventHandler<System.Byte[]> _ServiceIDChanged;
    private void OnServiceIDChanged(System.Byte[] v) {
      _ServiceID = v;
      OnPropertyChanged("ServiceID");
      var handler = _ServiceIDChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ServiceID changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchServiceID" /> to update
    /// the value of ServiceID once.
    /// </remarks>
    public event EventHandler<System.Byte[]> ServiceIDChanged
    {
      add {
        lock (EventLock) {
          _ServiceIDChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ServiceIDChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ServiceID" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnServiceIDChanged" />.
    /// </remarks>
    public async Task FetchServiceID() {
      object tmp = await ((OcaApplicationNetworkBase)o).TryGetServiceID();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte[])tmp;
      OnServiceIDChanged(ret);
    }

    /// <summary>
    /// Name or GUID that this device publishes in the network's
    /// directory/discovery system to designate the services offered via this
    /// application network object. This may or may not be the same as the
    /// device's host name, if any. For data network types that have host
    /// names (e.g. IP networks), the authoritative copy of the host name is
    /// in the system interface ID.
    /// </summary>
    public System.Byte[] ServiceID {
      get {
        return _ServiceID;
      }
      set {
        HandleAsyncError(((OcaApplicationNetworkBase)o).SetServiceID(value));
      }
    }

    private OcaNetworkSystemInterfaceDescriptor[] _SystemInterfaces;

    private event EventHandler<OcaNetworkSystemInterfaceDescriptor[]> _SystemInterfacesChanged;
    private void OnSystemInterfacesChanged(OcaNetworkSystemInterfaceDescriptor[] v) {
      _SystemInterfaces = v;
      OnPropertyChanged("SystemInterfaces");
      var handler = _SystemInterfacesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SystemInterfaces changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSystemInterfaces" /> to update
    /// the value of SystemInterfaces once.
    /// </remarks>
    public event EventHandler<OcaNetworkSystemInterfaceDescriptor[]> SystemInterfacesChanged
    {
      add {
        lock (EventLock) {
          _SystemInterfacesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SystemInterfacesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SystemInterfaces" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSystemInterfacesChanged" />.
    /// </remarks>
    public async Task FetchSystemInterfaces() {
      object tmp = await ((OcaApplicationNetworkBase)o).TryGetSystemInterfaces();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkSystemInterfaceDescriptor[])tmp;
      OnSystemInterfacesChanged(ret);
    }

    /// <summary>
    /// Collection of identifiers of system interface descriptor(s) used by
    /// the network. A "system interface" is the system service through which
    /// network traffic passes into and out of the device -- e.g. a socket.
    /// The descriptor format is system and network dependent; for OCA
    /// purposes, it is maintained as a variable-length blob which the
    /// protocol does not inspect.
    /// </summary>
    public OcaNetworkSystemInterfaceDescriptor[] SystemInterfaces {
      get {
        return _SystemInterfaces;
      }
      set {
        HandleAsyncError(((OcaApplicationNetworkBase)o).SetSystemInterfaces(value));
      }
    }

    private OcaApplicationNetworkState? _State;

    private event EventHandler<OcaApplicationNetworkState> _StateChanged;
    private void OnStateChanged(OcaApplicationNetworkState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaApplicationNetworkState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaApplicationNetworkBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaApplicationNetworkState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// Operational state of the network.
    /// </summary>
    public OcaApplicationNetworkState? State {
      get {
        return _State;
      }
    }

    private System.UInt16? _ErrorCode;

    private event EventHandler<System.UInt16> _ErrorCodeChanged;
    private void OnErrorCodeChanged(System.UInt16 v) {
      _ErrorCode = v;
      OnPropertyChanged("ErrorCode");
      var handler = _ErrorCodeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ErrorCode changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchErrorCode" /> to update
    /// the value of ErrorCode once.
    /// </remarks>
    public event EventHandler<System.UInt16> ErrorCodeChanged
    {
      add {
        lock (EventLock) {
          _ErrorCodeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ErrorCodeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ErrorCode" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnErrorCodeChanged" />.
    /// </remarks>
    public async Task FetchErrorCode() {
      object tmp = await ((OcaApplicationNetworkBase)o).TryGetErrorCode();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnErrorCodeChanged(ret);
    }

    /// <summary>
    /// Most recent error code. 0=no error.
    /// </summary>
    public System.UInt16? ErrorCode {
      get {
        return _ErrorCode;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 2) return;
      if (ID.DefLevel < 2)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLabelChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOwnerChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnServiceIDChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaNetworkSystemInterfaceDescriptor[] tmp;
        OCP1.DecoderArray<OcaNetworkSystemInterfaceDescriptor>(OcaNetworkSystemInterfaceDescriptor.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSystemInterfacesChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaApplicationNetworkState tmp;
        EncodersOcaApplicationNetworkState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnErrorCodeChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Label" />, <see cref="Owner" />, <see cref="ServiceID" />, <see cref="SystemInterfaces" />, <see cref="State" />, <see cref="ErrorCode" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Label"))
        ret.Add(FetchLabel());
      if (blacklist == null || !blacklist.Contains("Owner"))
        ret.Add(FetchOwner());
      if (blacklist == null || !blacklist.Contains("ServiceID"))
        ret.Add(FetchServiceID());
      if (blacklist == null || !blacklist.Contains("SystemInterfaces"))
        ret.Add(FetchSystemInterfaces());
      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("ErrorCode"))
        ret.Add(FetchErrorCode());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Label", Label);
      ret.Add("Owner", Owner);
      ret.Add("ServiceID", ServiceID);
      ret.Add("SystemInterfaces", SystemInterfaces);
      ret.Add("State", State);
      ret.Add("ErrorCode", ErrorCode);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaApplicationNetworkPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaApplicationNetwork" /> object. This
  /// is usually created by calling <see cref="OcaApplicationNetwork.FetchProperties" />.
  /// </summary>
  public class OcaApplicationNetworkProperties : OcaApplicationNetworkPropertiesBase, IRemoteProperties<OcaApplicationNetwork>
  {
    /// <summary>
    /// Returns the <see cref="OcaApplicationNetwork" /> object this properties object represents.
    /// </summary>
    public OcaApplicationNetwork GetObject() {
      return (OcaApplicationNetwork)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaApplicationNetworkProperties(OcaApplicationNetwork o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDeviceManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDeviceManagerProperties" />.
  /// </summary>
  public class OcaDeviceManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 1 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaModelGUID _ModelGUID;

    private event EventHandler<OcaModelGUID> _ModelGUIDChanged;
    private void OnModelGUIDChanged(OcaModelGUID v) {
      _ModelGUID = v;
      OnPropertyChanged("ModelGUID");
      var handler = _ModelGUIDChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ModelGUID changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchModelGUID" /> to update
    /// the value of ModelGUID once.
    /// </remarks>
    public event EventHandler<OcaModelGUID> ModelGUIDChanged
    {
      add {
        lock (EventLock) {
          _ModelGUIDChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ModelGUIDChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ModelGUID" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnModelGUIDChanged" />.
    /// </remarks>
    public async Task FetchModelGUID() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetModelGUID();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaModelGUID)tmp;
      OnModelGUIDChanged(ret);
    }

    /// <summary>
    /// Read-only property that identifies the model of the device. Note this
    /// property is not equivalent to a MAC address, because (a) MAC addresses
    /// identify individual devices, not models, and (b) MAC addresses are
    /// Ethernet-specific, but an OCA device need not have an Ethernet port.
    /// </summary>
    public OcaModelGUID ModelGUID {
      get {
        return _ModelGUID;
      }
    }

    private System.String _SerialNumber;

    private event EventHandler<System.String> _SerialNumberChanged;
    private void OnSerialNumberChanged(System.String v) {
      _SerialNumber = v;
      OnPropertyChanged("SerialNumber");
      var handler = _SerialNumberChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SerialNumber changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSerialNumber" /> to update
    /// the value of SerialNumber once.
    /// </remarks>
    public event EventHandler<System.String> SerialNumberChanged
    {
      add {
        lock (EventLock) {
          _SerialNumberChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SerialNumberChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SerialNumber" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSerialNumberChanged" />.
    /// </remarks>
    public async Task FetchSerialNumber() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetSerialNumber();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnSerialNumberChanged(ret);
    }

    /// <summary>
    /// Read-only property that identifies the serial number of the CAP
    /// device.
    /// </summary>
    public System.String SerialNumber {
      get {
        return _SerialNumber;
      }
    }

    private OcaModelDescription _ModelDescription;

    private event EventHandler<OcaModelDescription> _ModelDescriptionChanged;
    private void OnModelDescriptionChanged(OcaModelDescription v) {
      _ModelDescription = v;
      OnPropertyChanged("ModelDescription");
      var handler = _ModelDescriptionChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ModelDescription changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchModelDescription" /> to update
    /// the value of ModelDescription once.
    /// </remarks>
    public event EventHandler<OcaModelDescription> ModelDescriptionChanged
    {
      add {
        lock (EventLock) {
          _ModelDescriptionChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ModelDescriptionChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ModelDescription" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnModelDescriptionChanged" />.
    /// </remarks>
    public async Task FetchModelDescription() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetModelDescription();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaModelDescription)tmp;
      OnModelDescriptionChanged(ret);
    }

    /// <summary>
    /// Read-only property that contains text names for this model, its
    /// manufacturer, and its version.
    /// </summary>
    public OcaModelDescription ModelDescription {
      get {
        return _ModelDescription;
      }
    }

    private System.String _DeviceName;

    private event EventHandler<System.String> _DeviceNameChanged;
    private void OnDeviceNameChanged(System.String v) {
      _DeviceName = v;
      OnPropertyChanged("DeviceName");
      var handler = _DeviceNameChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DeviceName changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDeviceName" /> to update
    /// the value of DeviceName once.
    /// </remarks>
    public event EventHandler<System.String> DeviceNameChanged
    {
      add {
        lock (EventLock) {
          _DeviceNameChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DeviceNameChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DeviceName" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDeviceNameChanged" />.
    /// </remarks>
    public async Task FetchDeviceName() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetDeviceName();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnDeviceNameChanged(ret);
    }

    /// <summary>
    /// Name of the device. Should be unique manufacturer-qualified
    /// identifier.
    /// </summary>
    public System.String DeviceName {
      get {
        return _DeviceName;
      }
      set {
        HandleAsyncError(((OcaDeviceManagerBase)o).SetDeviceName(value));
      }
    }

    private System.UInt16? _OcaVersion;

    private event EventHandler<System.UInt16> _OcaVersionChanged;
    private void OnOcaVersionChanged(System.UInt16 v) {
      _OcaVersion = v;
      OnPropertyChanged("OcaVersion");
      var handler = _OcaVersionChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when OcaVersion changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOcaVersion" /> to update
    /// the value of OcaVersion once.
    /// </remarks>
    public event EventHandler<System.UInt16> OcaVersionChanged
    {
      add {
        lock (EventLock) {
          _OcaVersionChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OcaVersionChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="OcaVersion" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOcaVersionChanged" />.
    /// </remarks>
    public async Task FetchOcaVersion() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetOcaVersion();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnOcaVersionChanged(ret);
    }

    /// <summary>
    /// Read-only property that indicates the AES70 version number used by the
    /// device.
    /// </summary>
    public System.UInt16? OcaVersion {
      get {
        return _OcaVersion;
      }
    }

    private System.String _DeviceRole;

    private event EventHandler<System.String> _DeviceRoleChanged;
    private void OnDeviceRoleChanged(System.String v) {
      _DeviceRole = v;
      OnPropertyChanged("DeviceRole");
      var handler = _DeviceRoleChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DeviceRole changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDeviceRole" /> to update
    /// the value of DeviceRole once.
    /// </remarks>
    public event EventHandler<System.String> DeviceRoleChanged
    {
      add {
        lock (EventLock) {
          _DeviceRoleChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DeviceRoleChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DeviceRole" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDeviceRoleChanged" />.
    /// </remarks>
    public async Task FetchDeviceRole() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetDeviceRole();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnDeviceRoleChanged(ret);
    }

    /// <summary>
    /// Role of device in application (arbitrary).
    /// </summary>
    public System.String DeviceRole {
      get {
        return _DeviceRole;
      }
      set {
        HandleAsyncError(((OcaDeviceManagerBase)o).SetDeviceRole(value));
      }
    }

    private System.String _UserInventoryCode;

    private event EventHandler<System.String> _UserInventoryCodeChanged;
    private void OnUserInventoryCodeChanged(System.String v) {
      _UserInventoryCode = v;
      OnPropertyChanged("UserInventoryCode");
      var handler = _UserInventoryCodeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when UserInventoryCode changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchUserInventoryCode" /> to update
    /// the value of UserInventoryCode once.
    /// </remarks>
    public event EventHandler<System.String> UserInventoryCodeChanged
    {
      add {
        lock (EventLock) {
          _UserInventoryCodeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _UserInventoryCodeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="UserInventoryCode" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnUserInventoryCodeChanged" />.
    /// </remarks>
    public async Task FetchUserInventoryCode() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetUserInventoryCode();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnUserInventoryCodeChanged(ret);
    }

    /// <summary>
    /// Code used for equipment tracking.
    /// </summary>
    public System.String UserInventoryCode {
      get {
        return _UserInventoryCode;
      }
      set {
        HandleAsyncError(((OcaDeviceManagerBase)o).SetUserInventoryCode(value));
      }
    }

    private System.Boolean? _Enabled;

    private event EventHandler<System.Boolean> _EnabledChanged;
    private void OnEnabledChanged(System.Boolean v) {
      _Enabled = v;
      OnPropertyChanged("Enabled");
      var handler = _EnabledChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Enabled changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchEnabled" /> to update
    /// the value of Enabled once.
    /// </remarks>
    public event EventHandler<System.Boolean> EnabledChanged
    {
      add {
        lock (EventLock) {
          _EnabledChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _EnabledChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Enabled" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnEnabledChanged" />.
    /// </remarks>
    public async Task FetchEnabled() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetEnabled();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnEnabledChanged(ret);
    }

    /// <summary>
    /// Indicates whether the device is enabled (and therefore operational).
    /// </summary>
    public System.Boolean? Enabled {
      get {
        return _Enabled;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDeviceManagerBase)o).SetEnabled(value.Value));
      }
    }

    private OcaDeviceState _State;

    private event EventHandler<OcaDeviceState> _StateChanged;
    private void OnStateChanged(OcaDeviceState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaDeviceState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaDeviceState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// Read-only property that indicates the current state of the device.
    /// </summary>
    public OcaDeviceState State {
      get {
        return _State;
      }
    }

    // private System.Boolean? _Busy;

    private OcaResetCause? _ResetCause;

    private event EventHandler<OcaResetCause> _ResetCauseChanged;
    private void OnResetCauseChanged(OcaResetCause v) {
      _ResetCause = v;
      OnPropertyChanged("ResetCause");
      var handler = _ResetCauseChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ResetCause changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchResetCause" /> to update
    /// the value of ResetCause once.
    /// </remarks>
    public event EventHandler<OcaResetCause> ResetCauseChanged
    {
      add {
        lock (EventLock) {
          _ResetCauseChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ResetCauseChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ResetCause" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnResetCauseChanged" />.
    /// </remarks>
    public async Task FetchResetCause() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetResetCause();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaResetCause)tmp;
      OnResetCauseChanged(ret);
    }

    /// <summary>
    /// Read-only attribute that indicates the reset cause of the last reset.
    /// </summary>
    public OcaResetCause? ResetCause {
      get {
        return _ResetCause;
      }
    }

    private System.String _Message;

    private event EventHandler<System.String> _MessageChanged;
    private void OnMessageChanged(System.String v) {
      _Message = v;
      OnPropertyChanged("Message");
      var handler = _MessageChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Message changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMessage" /> to update
    /// the value of Message once.
    /// </remarks>
    public event EventHandler<System.String> MessageChanged
    {
      add {
        lock (EventLock) {
          _MessageChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MessageChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Message" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMessageChanged" />.
    /// </remarks>
    public async Task FetchMessage() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetMessage();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnMessageChanged(ret);
    }

    /// <summary>
    /// Arbitrary text message provided by controller. Display and handling of
    /// the text is device-dependent and not defined by OCA.
    /// </summary>
    public System.String Message {
      get {
        return _Message;
      }
      set {
        HandleAsyncError(((OcaDeviceManagerBase)o).SetMessage(value));
      }
    }

    private OcaManagerDescriptor[] _Managers;

    private event EventHandler<OcaManagerDescriptor[]> _ManagersChanged;
    private void OnManagersChanged(OcaManagerDescriptor[] v) {
      _Managers = v;
      OnPropertyChanged("Managers");
      var handler = _ManagersChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Managers changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchManagers" /> to update
    /// the value of Managers once.
    /// </remarks>
    public event EventHandler<OcaManagerDescriptor[]> ManagersChanged
    {
      add {
        lock (EventLock) {
          _ManagersChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ManagersChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Managers" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnManagersChanged" />.
    /// </remarks>
    public async Task FetchManagers() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetManagers();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaManagerDescriptor[])tmp;
      OnManagersChanged(ret);
    }

    /// <summary>
    /// List of all manager objects instantiated in this device.
    /// </summary>
    public OcaManagerDescriptor[] Managers {
      get {
        return _Managers;
      }
    }

    private System.String _DeviceRevisionID;

    private event EventHandler<System.String> _DeviceRevisionIDChanged;
    private void OnDeviceRevisionIDChanged(System.String v) {
      _DeviceRevisionID = v;
      OnPropertyChanged("DeviceRevisionID");
      var handler = _DeviceRevisionIDChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DeviceRevisionID changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDeviceRevisionID" /> to update
    /// the value of DeviceRevisionID once.
    /// </remarks>
    public event EventHandler<System.String> DeviceRevisionIDChanged
    {
      add {
        lock (EventLock) {
          _DeviceRevisionIDChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DeviceRevisionIDChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DeviceRevisionID" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDeviceRevisionIDChanged" />.
    /// </remarks>
    public async Task FetchDeviceRevisionID() {
      object tmp = await ((OcaDeviceManagerBase)o).TryGetDeviceRevisionID();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.String)tmp;
      OnDeviceRevisionIDChanged(ret);
    }

    /// <summary>
    /// Overall device revision identifier. Format of string is
    /// manufacturer-specific. Readonly. May be changed by proprietery
    /// functions of firmware upload processes.
    /// </summary>
    public System.String DeviceRevisionID {
      get {
        return _DeviceRevisionID;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaModelGUID tmp;
        OcaModelGUID.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnModelGUIDChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSerialNumberChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaModelDescription tmp;
        OcaModelDescription.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnModelDescriptionChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDeviceNameChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOcaVersionChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDeviceRoleChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnUserInventoryCodeChanged(tmp);
        }

        return;
      }

      if (index == 8) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnEnabledChanged(tmp);
        }

        return;
      }

      if (index == 9) {
        OcaDeviceState tmp;
        OCP1.DecoderBitSet16<OcaDeviceState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 11) {
        OcaResetCause tmp;
        EncodersOcaResetCause.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnResetCauseChanged(tmp);
        }

        return;
      }

      if (index == 12) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMessageChanged(tmp);
        }

        return;
      }

      if (index == 13) {
        OcaManagerDescriptor[] tmp;
        OCP1.DecoderArray<OcaManagerDescriptor>(OcaManagerDescriptor.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnManagersChanged(tmp);
        }

        return;
      }

      if (index == 14) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDeviceRevisionIDChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ModelGUID" />, <see cref="SerialNumber" />, <see cref="ModelDescription" />, <see cref="DeviceName" />, <see cref="OcaVersion" />, <see cref="DeviceRole" />, <see cref="UserInventoryCode" />, <see cref="Enabled" />, <see cref="State" />, <see cref="ResetCause" />, <see cref="Message" />, <see cref="Managers" />, <see cref="DeviceRevisionID" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ModelGUID"))
        ret.Add(FetchModelGUID());
      if (blacklist == null || !blacklist.Contains("SerialNumber"))
        ret.Add(FetchSerialNumber());
      if (blacklist == null || !blacklist.Contains("ModelDescription"))
        ret.Add(FetchModelDescription());
      if (blacklist == null || !blacklist.Contains("DeviceName"))
        ret.Add(FetchDeviceName());
      if (blacklist == null || !blacklist.Contains("OcaVersion"))
        ret.Add(FetchOcaVersion());
      if (blacklist == null || !blacklist.Contains("DeviceRole"))
        ret.Add(FetchDeviceRole());
      if (blacklist == null || !blacklist.Contains("UserInventoryCode"))
        ret.Add(FetchUserInventoryCode());
      if (blacklist == null || !blacklist.Contains("Enabled"))
        ret.Add(FetchEnabled());
      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("ResetCause"))
        ret.Add(FetchResetCause());
      if (blacklist == null || !blacklist.Contains("Message"))
        ret.Add(FetchMessage());
      if (blacklist == null || !blacklist.Contains("Managers"))
        ret.Add(FetchManagers());
      if (blacklist == null || !blacklist.Contains("DeviceRevisionID"))
        ret.Add(FetchDeviceRevisionID());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ModelGUID", ModelGUID);
      ret.Add("SerialNumber", SerialNumber);
      ret.Add("ModelDescription", ModelDescription);
      ret.Add("DeviceName", DeviceName);
      ret.Add("OcaVersion", OcaVersion);
      ret.Add("DeviceRole", DeviceRole);
      ret.Add("UserInventoryCode", UserInventoryCode);
      ret.Add("Enabled", Enabled);
      ret.Add("State", State);
      ret.Add("ResetCause", ResetCause);
      ret.Add("Message", Message);
      ret.Add("Managers", Managers);
      ret.Add("DeviceRevisionID", DeviceRevisionID);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDeviceManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDeviceManager" /> object. This
  /// is usually created by calling <see cref="OcaDeviceManager.FetchProperties" />.
  /// </summary>
  public class OcaDeviceManagerProperties : OcaDeviceManagerPropertiesBase, IRemoteProperties<OcaDeviceManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaDeviceManager" /> object this properties object represents.
    /// </summary>
    public OcaDeviceManager GetObject() {
      return (OcaDeviceManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDeviceManagerProperties(OcaDeviceManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSecurityManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSecurityManagerProperties" />.
  /// </summary>
  public class OcaSecurityManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 2 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    // private System.Boolean? _secureControlData;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSecurityManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSecurityManager" /> object. This
  /// is usually created by calling <see cref="OcaSecurityManager.FetchProperties" />.
  /// </summary>
  public class OcaSecurityManagerProperties : OcaSecurityManagerPropertiesBase, IRemoteProperties<OcaSecurityManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaSecurityManager" /> object this properties object represents.
    /// </summary>
    public OcaSecurityManager GetObject() {
      return (OcaSecurityManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSecurityManagerProperties(OcaSecurityManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaFirmwareManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaFirmwareManagerProperties" />.
  /// </summary>
  public class OcaFirmwareManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 3 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaVersion[] _ComponentVersions;

    private event EventHandler<OcaVersion[]> _ComponentVersionsChanged;
    private void OnComponentVersionsChanged(OcaVersion[] v) {
      _ComponentVersions = v;
      OnPropertyChanged("ComponentVersions");
      var handler = _ComponentVersionsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ComponentVersions changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchComponentVersions" /> to update
    /// the value of ComponentVersions once.
    /// </remarks>
    public event EventHandler<OcaVersion[]> ComponentVersionsChanged
    {
      add {
        lock (EventLock) {
          _ComponentVersionsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ComponentVersionsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ComponentVersions" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnComponentVersionsChanged" />.
    /// </remarks>
    public async Task FetchComponentVersions() {
      object tmp = await ((OcaFirmwareManagerBase)o).TryGetComponentVersions();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaVersion[])tmp;
      OnComponentVersionsChanged(ret);
    }

    /// <summary>
    /// List of the versions of the components of the device. As of version 2
    /// of this class, component numbers are of datatype OcaEnum, rather than
    /// the previous OcaUint16.
    /// </summary>
    public OcaVersion[] ComponentVersions {
      get {
        return _ComponentVersions;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaVersion[] tmp;
        OCP1.DecoderArray<OcaVersion>(OcaVersion.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnComponentVersionsChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ComponentVersions" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ComponentVersions"))
        ret.Add(FetchComponentVersions());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ComponentVersions", ComponentVersions);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFirmwareManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaFirmwareManager" /> object. This
  /// is usually created by calling <see cref="OcaFirmwareManager.FetchProperties" />.
  /// </summary>
  public class OcaFirmwareManagerProperties : OcaFirmwareManagerPropertiesBase, IRemoteProperties<OcaFirmwareManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaFirmwareManager" /> object this properties object represents.
    /// </summary>
    public OcaFirmwareManager GetObject() {
      return (OcaFirmwareManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaFirmwareManagerProperties(OcaFirmwareManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaSubscriptionManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaSubscriptionManagerProperties" />.
  /// </summary>
  public class OcaSubscriptionManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 4 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    // private OcaSubscriptionManagerState? _State;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSubscriptionManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaSubscriptionManager" /> object. This
  /// is usually created by calling <see cref="OcaSubscriptionManager.FetchProperties" />.
  /// </summary>
  public class OcaSubscriptionManagerProperties : OcaSubscriptionManagerPropertiesBase, IRemoteProperties<OcaSubscriptionManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaSubscriptionManager" /> object this properties object represents.
    /// </summary>
    public OcaSubscriptionManager GetObject() {
      return (OcaSubscriptionManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaSubscriptionManagerProperties(OcaSubscriptionManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaPowerManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaPowerManagerProperties" />.
  /// </summary>
  public class OcaPowerManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 5 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaPowerState? _State;

    private event EventHandler<OcaPowerState> _StateChanged;
    private void OnStateChanged(OcaPowerState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaPowerState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaPowerManagerBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaPowerState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// Current power state of device. Readonly.
    /// </summary>
    public OcaPowerState? State {
      get {
        return _State;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaPowerManagerBase)o).SetState(value.Value));
      }
    }

    private System.UInt32[] _PowerSupplies;

    private event EventHandler<System.UInt32[]> _PowerSuppliesChanged;
    private void OnPowerSuppliesChanged(System.UInt32[] v) {
      _PowerSupplies = v;
      OnPropertyChanged("PowerSupplies");
      var handler = _PowerSuppliesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when PowerSupplies changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPowerSupplies" /> to update
    /// the value of PowerSupplies once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> PowerSuppliesChanged
    {
      add {
        lock (EventLock) {
          _PowerSuppliesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PowerSuppliesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="PowerSupplies" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPowerSuppliesChanged" />.
    /// </remarks>
    public async Task FetchPowerSupplies() {
      object tmp = await ((OcaPowerManagerBase)o).TryGetPowerSupplies();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnPowerSuppliesChanged(ret);
    }

    /// <summary>
    /// List of object numbers of available power supplies.
    /// </summary>
    public System.UInt32[] PowerSupplies {
      get {
        return _PowerSupplies;
      }
    }

    private System.UInt32[] _ActivePowerSupplies;

    private event EventHandler<System.UInt32[]> _ActivePowerSuppliesChanged;
    private void OnActivePowerSuppliesChanged(System.UInt32[] v) {
      _ActivePowerSupplies = v;
      OnPropertyChanged("ActivePowerSupplies");
      var handler = _ActivePowerSuppliesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ActivePowerSupplies changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchActivePowerSupplies" /> to update
    /// the value of ActivePowerSupplies once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> ActivePowerSuppliesChanged
    {
      add {
        lock (EventLock) {
          _ActivePowerSuppliesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ActivePowerSuppliesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ActivePowerSupplies" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnActivePowerSuppliesChanged" />.
    /// </remarks>
    public async Task FetchActivePowerSupplies() {
      object tmp = await ((OcaPowerManagerBase)o).TryGetActivePowerSupplies();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnActivePowerSuppliesChanged(ret);
    }

    /// <summary>
    /// Object number(s) of power suppl(ies) currently in use.
    /// </summary>
    public System.UInt32[] ActivePowerSupplies {
      get {
        return _ActivePowerSupplies;
      }
    }

    private System.Boolean? _AutoState;

    private event EventHandler<System.Boolean> _AutoStateChanged;
    private void OnAutoStateChanged(System.Boolean v) {
      _AutoState = v;
      OnPropertyChanged("AutoState");
      var handler = _AutoStateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when AutoState changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAutoState" /> to update
    /// the value of AutoState once.
    /// </remarks>
    public event EventHandler<System.Boolean> AutoStateChanged
    {
      add {
        lock (EventLock) {
          _AutoStateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AutoStateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="AutoState" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAutoStateChanged" />.
    /// </remarks>
    public async Task FetchAutoState() {
      object tmp = await ((OcaPowerManagerBase)o).TryGetAutoState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Boolean)tmp;
      OnAutoStateChanged(ret);
    }

    /// <summary>
    /// True if current state was invoked automatically, not by a controller
    /// action.
    /// </summary>
    public System.Boolean? AutoState {
      get {
        return _AutoState;
      }
    }

    // private OcaPowerState? _TargetState;


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaPowerState tmp;
        EncodersOcaPowerState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPowerSuppliesChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnActivePowerSuppliesChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAutoStateChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="State" />, <see cref="PowerSupplies" />, <see cref="ActivePowerSupplies" />, <see cref="AutoState" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("PowerSupplies"))
        ret.Add(FetchPowerSupplies());
      if (blacklist == null || !blacklist.Contains("ActivePowerSupplies"))
        ret.Add(FetchActivePowerSupplies());
      if (blacklist == null || !blacklist.Contains("AutoState"))
        ret.Add(FetchAutoState());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("State", State);
      ret.Add("PowerSupplies", PowerSupplies);
      ret.Add("ActivePowerSupplies", ActivePowerSupplies);
      ret.Add("AutoState", AutoState);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPowerManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaPowerManager" /> object. This
  /// is usually created by calling <see cref="OcaPowerManager.FetchProperties" />.
  /// </summary>
  public class OcaPowerManagerProperties : OcaPowerManagerPropertiesBase, IRemoteProperties<OcaPowerManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaPowerManager" /> object this properties object represents.
    /// </summary>
    public OcaPowerManager GetObject() {
      return (OcaPowerManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaPowerManagerProperties(OcaPowerManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaNetworkManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaNetworkManagerProperties" />.
  /// </summary>
  public class OcaNetworkManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 6 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property. Version 2 adds the control and media transport network
    /// properties and methods.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt32[] _Networks;

    private event EventHandler<System.UInt32[]> _NetworksChanged;
    private void OnNetworksChanged(System.UInt32[] v) {
      _Networks = v;
      OnPropertyChanged("Networks");
      var handler = _NetworksChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Networks changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchNetworks" /> to update
    /// the value of Networks once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> NetworksChanged
    {
      add {
        lock (EventLock) {
          _NetworksChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _NetworksChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Networks" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnNetworksChanged" />.
    /// </remarks>
    public async Task FetchNetworks() {
      object tmp = await ((OcaNetworkManagerBase)o).TryGetNetworks();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnNetworksChanged(ret);
    }

    /// <summary>
    /// Object numbers of <see cref="DeusO.AES70.Controller.OcaNetwork" />
    /// objects, one for each network to which this device belongs. Deprecated
    /// as of OCA 1.2.
    /// </summary>
    public System.UInt32[] Networks {
      get {
        return _Networks;
      }
    }

    private System.UInt32[] _StreamNetworks;

    private event EventHandler<System.UInt32[]> _StreamNetworksChanged;
    private void OnStreamNetworksChanged(System.UInt32[] v) {
      _StreamNetworks = v;
      OnPropertyChanged("StreamNetworks");
      var handler = _StreamNetworksChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when StreamNetworks changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStreamNetworks" /> to update
    /// the value of StreamNetworks once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> StreamNetworksChanged
    {
      add {
        lock (EventLock) {
          _StreamNetworksChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StreamNetworksChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="StreamNetworks" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStreamNetworksChanged" />.
    /// </remarks>
    public async Task FetchStreamNetworks() {
      object tmp = await ((OcaNetworkManagerBase)o).TryGetStreamNetworks();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnStreamNetworksChanged(ret);
    }

    /// <summary>
    /// Object numbers of
    /// <see cref="DeusO.AES70.Controller.OcaStreamNetwork" /> objects, one
    /// for each network to which this device belongs. Deprecated as of OCA
    /// 1.4.
    /// </summary>
    public System.UInt32[] StreamNetworks {
      get {
        return _StreamNetworks;
      }
    }

    private System.UInt32[] _ControlNetworks;

    private event EventHandler<System.UInt32[]> _ControlNetworksChanged;
    private void OnControlNetworksChanged(System.UInt32[] v) {
      _ControlNetworks = v;
      OnPropertyChanged("ControlNetworks");
      var handler = _ControlNetworksChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ControlNetworks changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchControlNetworks" /> to update
    /// the value of ControlNetworks once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> ControlNetworksChanged
    {
      add {
        lock (EventLock) {
          _ControlNetworksChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ControlNetworksChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ControlNetworks" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnControlNetworksChanged" />.
    /// </remarks>
    public async Task FetchControlNetworks() {
      object tmp = await ((OcaNetworkManagerBase)o).TryGetControlNetworks();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnControlNetworksChanged(ret);
    }

    /// <summary>
    /// Object numbers of
    /// <see cref="DeusO.AES70.Controller.OcaControlNetwork" /> objects, one
    /// for each control network to which this device belongs. Added in
    /// version 2.
    /// </summary>
    public System.UInt32[] ControlNetworks {
      get {
        return _ControlNetworks;
      }
    }

    private System.UInt32[] _MediaTransportNetworks;

    private event EventHandler<System.UInt32[]> _MediaTransportNetworksChanged;
    private void OnMediaTransportNetworksChanged(System.UInt32[] v) {
      _MediaTransportNetworks = v;
      OnPropertyChanged("MediaTransportNetworks");
      var handler = _MediaTransportNetworksChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MediaTransportNetworks changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMediaTransportNetworks" /> to update
    /// the value of MediaTransportNetworks once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> MediaTransportNetworksChanged
    {
      add {
        lock (EventLock) {
          _MediaTransportNetworksChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MediaTransportNetworksChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MediaTransportNetworks" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMediaTransportNetworksChanged" />.
    /// </remarks>
    public async Task FetchMediaTransportNetworks() {
      object tmp = await ((OcaNetworkManagerBase)o).TryGetMediaTransportNetworks();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnMediaTransportNetworksChanged(ret);
    }

    /// <summary>
    /// Object numbers of
    /// <see cref="DeusO.AES70.Controller.OcaMediaTransportNetwork" />
    /// objects, one for each media transport network to which this device
    /// belongs. Added in version 2.
    /// </summary>
    public System.UInt32[] MediaTransportNetworks {
      get {
        return _MediaTransportNetworks;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnNetworksChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStreamNetworksChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnControlNetworksChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMediaTransportNetworksChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Networks" />, <see cref="StreamNetworks" />, <see cref="ControlNetworks" />, <see cref="MediaTransportNetworks" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Networks"))
        ret.Add(FetchNetworks());
      if (blacklist == null || !blacklist.Contains("StreamNetworks"))
        ret.Add(FetchStreamNetworks());
      if (blacklist == null || !blacklist.Contains("ControlNetworks"))
        ret.Add(FetchControlNetworks());
      if (blacklist == null || !blacklist.Contains("MediaTransportNetworks"))
        ret.Add(FetchMediaTransportNetworks());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Networks", Networks);
      ret.Add("StreamNetworks", StreamNetworks);
      ret.Add("ControlNetworks", ControlNetworks);
      ret.Add("MediaTransportNetworks", MediaTransportNetworks);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNetworkManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaNetworkManager" /> object. This
  /// is usually created by calling <see cref="OcaNetworkManager.FetchProperties" />.
  /// </summary>
  public class OcaNetworkManagerProperties : OcaNetworkManagerPropertiesBase, IRemoteProperties<OcaNetworkManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaNetworkManager" /> object this properties object represents.
    /// </summary>
    public OcaNetworkManager GetObject() {
      return (OcaNetworkManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNetworkManagerProperties(OcaNetworkManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaMediaClockManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaMediaClockManagerProperties" />.
  /// </summary>
  public class OcaMediaClockManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 7 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaMediaClockType[] _ClockSourceTypesSupported;

    private event EventHandler<OcaMediaClockType[]> _ClockSourceTypesSupportedChanged;
    private void OnClockSourceTypesSupportedChanged(OcaMediaClockType[] v) {
      _ClockSourceTypesSupported = v;
      OnPropertyChanged("ClockSourceTypesSupported");
      var handler = _ClockSourceTypesSupportedChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ClockSourceTypesSupported changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchClockSourceTypesSupported" /> to update
    /// the value of ClockSourceTypesSupported once.
    /// </remarks>
    public event EventHandler<OcaMediaClockType[]> ClockSourceTypesSupportedChanged
    {
      add {
        lock (EventLock) {
          _ClockSourceTypesSupportedChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ClockSourceTypesSupportedChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ClockSourceTypesSupported" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnClockSourceTypesSupportedChanged" />.
    /// </remarks>
    public async Task FetchClockSourceTypesSupported() {
      object tmp = await ((OcaMediaClockManagerBase)o).TryGetMediaClockTypesSupported();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMediaClockType[])tmp;
      OnClockSourceTypesSupportedChanged(ret);
    }

    /// <summary>
    /// List of clock source types supported by
    /// <see cref="DeusO.AES70.Controller.OcaMediaClock" /> objects in this
    /// device. Note: In AES70-2017, this method is deprecated. It only
    /// reflects the clock types of
    /// <see cref="DeusO.AES70.Controller.OcaMediaClock" /> objects, which are
    /// now deprecated. It does not apply to
    /// <see cref="DeusO.AES70.Controller.OcaMediaClock3" /> objects, since
    /// these do not have type attributes. If the number of
    /// <see cref="DeusO.AES70.Controller.OcaMediaClock" /> objects in the
    /// device is zero, this property is empty.
    /// </summary>
    public OcaMediaClockType[] ClockSourceTypesSupported {
      get {
        return _ClockSourceTypesSupported;
      }
    }

    private System.UInt32[] _Clocks;

    private event EventHandler<System.UInt32[]> _ClocksChanged;
    private void OnClocksChanged(System.UInt32[] v) {
      _Clocks = v;
      OnPropertyChanged("Clocks");
      var handler = _ClocksChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Clocks changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchClocks" /> to update
    /// the value of Clocks once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> ClocksChanged
    {
      add {
        lock (EventLock) {
          _ClocksChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ClocksChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Clocks" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnClocksChanged" />.
    /// </remarks>
    public async Task FetchClocks() {
      object tmp = await ((OcaMediaClockManagerBase)o).TryGetClocks();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnClocksChanged(ret);
    }

    /// <summary>
    /// Object numbers of <see cref="DeusO.AES70.Controller.OcaMediaClock" />
    /// objects, one for each clock which this device uses and/or sources.
    /// Note: In AES70-2017, this property is deprecated.
    /// </summary>
    public System.UInt32[] Clocks {
      get {
        return _Clocks;
      }
    }

    private System.UInt32[] _Clock3s;

    private event EventHandler<System.UInt32[]> _Clock3sChanged;
    private void OnClock3sChanged(System.UInt32[] v) {
      _Clock3s = v;
      OnPropertyChanged("Clock3s");
      var handler = _Clock3sChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Clock3s changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchClock3s" /> to update
    /// the value of Clock3s once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> Clock3sChanged
    {
      add {
        lock (EventLock) {
          _Clock3sChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _Clock3sChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Clock3s" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnClock3sChanged" />.
    /// </remarks>
    public async Task FetchClock3s() {
      object tmp = await ((OcaMediaClockManagerBase)o).TryGetClock3s();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnClock3sChanged(ret);
    }

    /// <summary>
    /// Object numbers of <see cref="DeusO.AES70.Controller.OcaMediaClock3" />
    /// objects, one for each clock which this device uses and/or sources.
    /// </summary>
    public System.UInt32[] Clock3s {
      get {
        return _Clock3s;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaMediaClockType[] tmp;
        OCP1.DecoderArray<OcaMediaClockType>(EncodersOcaMediaClockType.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnClockSourceTypesSupportedChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnClocksChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnClock3sChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ClockSourceTypesSupported" />, <see cref="Clocks" />, <see cref="Clock3s" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ClockSourceTypesSupported"))
        ret.Add(FetchClockSourceTypesSupported());
      if (blacklist == null || !blacklist.Contains("Clocks"))
        ret.Add(FetchClocks());
      if (blacklist == null || !blacklist.Contains("Clock3s"))
        ret.Add(FetchClock3s());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ClockSourceTypesSupported", ClockSourceTypesSupported);
      ret.Add("Clocks", Clocks);
      ret.Add("Clock3s", Clock3s);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaClockManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaMediaClockManager" /> object. This
  /// is usually created by calling <see cref="OcaMediaClockManager.FetchProperties" />.
  /// </summary>
  public class OcaMediaClockManagerProperties : OcaMediaClockManagerPropertiesBase, IRemoteProperties<OcaMediaClockManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaMediaClockManager" /> object this properties object represents.
    /// </summary>
    public OcaMediaClockManager GetObject() {
      return (OcaMediaClockManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaClockManagerProperties(OcaMediaClockManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaLibraryManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaLibraryManagerProperties" />.
  /// </summary>
  public class OcaLibraryManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 8 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    // private OcaLibraryIdentifier[] _Libraries;

    private OcaLibVolIdentifier? _CurrentPatch;

    private event EventHandler<OcaLibVolIdentifier> _CurrentPatchChanged;
    private void OnCurrentPatchChanged(OcaLibVolIdentifier v) {
      _CurrentPatch = v;
      OnPropertyChanged("CurrentPatch");
      var handler = _CurrentPatchChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when CurrentPatch changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCurrentPatch" /> to update
    /// the value of CurrentPatch once.
    /// </remarks>
    public event EventHandler<OcaLibVolIdentifier> CurrentPatchChanged
    {
      add {
        lock (EventLock) {
          _CurrentPatchChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _CurrentPatchChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="CurrentPatch" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnCurrentPatchChanged" />.
    /// </remarks>
    public async Task FetchCurrentPatch() {
      object tmp = await ((OcaLibraryManagerBase)o).TryGetCurrentPatch();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaLibVolIdentifier)tmp;
      OnCurrentPatchChanged(ret);
    }

    /// <summary>
    /// Library volume identifier of the most-recently applied patch in this
    /// device. Changing the value of this property applies the patch
    /// represented by the new value.
    /// </summary>
    public OcaLibVolIdentifier? CurrentPatch {
      get {
        return _CurrentPatch;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 2) {
        OcaLibVolIdentifier tmp;
        OcaLibVolIdentifier.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnCurrentPatchChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="CurrentPatch" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("CurrentPatch"))
        ret.Add(FetchCurrentPatch());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("CurrentPatch", CurrentPatch);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaLibraryManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaLibraryManager" /> object. This
  /// is usually created by calling <see cref="OcaLibraryManager.FetchProperties" />.
  /// </summary>
  public class OcaLibraryManagerProperties : OcaLibraryManagerPropertiesBase, IRemoteProperties<OcaLibraryManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaLibraryManager" /> object this properties object represents.
    /// </summary>
    public OcaLibraryManager GetObject() {
      return (OcaLibraryManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaLibraryManagerProperties(OcaLibraryManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaAudioProcessingManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaAudioProcessingManagerProperties" />.
  /// </summary>
  public class OcaAudioProcessingManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 9 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaAudioProcessingManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaAudioProcessingManager" /> object. This
  /// is usually created by calling <see cref="OcaAudioProcessingManager.FetchProperties" />.
  /// </summary>
  public class OcaAudioProcessingManagerProperties : OcaAudioProcessingManagerPropertiesBase, IRemoteProperties<OcaAudioProcessingManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaAudioProcessingManager" /> object this properties object represents.
    /// </summary>
    public OcaAudioProcessingManager GetObject() {
      return (OcaAudioProcessingManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaAudioProcessingManagerProperties(OcaAudioProcessingManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDeviceTimeManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDeviceTimeManagerProperties" />.
  /// </summary>
  public class OcaDeviceTimeManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 10 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.UInt32[] _TimeSources;

    private event EventHandler<System.UInt32[]> _TimeSourcesChanged;
    private void OnTimeSourcesChanged(System.UInt32[] v) {
      _TimeSources = v;
      OnPropertyChanged("TimeSources");
      var handler = _TimeSourcesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when TimeSources changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTimeSources" /> to update
    /// the value of TimeSources once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> TimeSourcesChanged
    {
      add {
        lock (EventLock) {
          _TimeSourcesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TimeSourcesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="TimeSources" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTimeSourcesChanged" />.
    /// </remarks>
    public async Task FetchTimeSources() {
      object tmp = await ((OcaDeviceTimeManagerBase)o).TryGetTimeSources();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnTimeSourcesChanged(ret);
    }

    /// <summary>
    /// The list of ONos of
    /// <see cref="DeusO.AES70.Controller.OcaTimeSource" /> objects in this
    /// device
    /// </summary>
    public System.UInt32[] TimeSources {
      get {
        return _TimeSources;
      }
    }

    private System.UInt32? _CurrentDeviceTimeSource;

    private event EventHandler<System.UInt32> _CurrentDeviceTimeSourceChanged;
    private void OnCurrentDeviceTimeSourceChanged(System.UInt32 v) {
      _CurrentDeviceTimeSource = v;
      OnPropertyChanged("CurrentDeviceTimeSource");
      var handler = _CurrentDeviceTimeSourceChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when CurrentDeviceTimeSource changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCurrentDeviceTimeSource" /> to update
    /// the value of CurrentDeviceTimeSource once.
    /// </remarks>
    public event EventHandler<System.UInt32> CurrentDeviceTimeSourceChanged
    {
      add {
        lock (EventLock) {
          _CurrentDeviceTimeSourceChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _CurrentDeviceTimeSourceChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="CurrentDeviceTimeSource" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnCurrentDeviceTimeSourceChanged" />.
    /// </remarks>
    public async Task FetchCurrentDeviceTimeSource() {
      object tmp = await ((OcaDeviceTimeManagerBase)o).TryGetCurrentDeviceTimeSource();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnCurrentDeviceTimeSourceChanged(ret);
    }

    /// <summary>
    /// The current time source for this device's device time, or zero if
    /// none.
    /// </summary>
    public System.UInt32? CurrentDeviceTimeSource {
      get {
        return _CurrentDeviceTimeSource;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDeviceTimeManagerBase)o).SetCurrentDeviceTimeSource(value.Value));
      }
    }

    private OcaTimePTP? _DeviceTimePTP;

    private event EventHandler<OcaTimePTP> _DeviceTimePTPChanged;
    private void OnDeviceTimePTPChanged(OcaTimePTP v) {
      _DeviceTimePTP = v;
      OnPropertyChanged("DeviceTimePTP");
      var handler = _DeviceTimePTPChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DeviceTimePTP changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDeviceTimePTP" /> to update
    /// the value of DeviceTimePTP once.
    /// </remarks>
    public event EventHandler<OcaTimePTP> DeviceTimePTPChanged
    {
      add {
        lock (EventLock) {
          _DeviceTimePTPChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DeviceTimePTPChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DeviceTimePTP" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDeviceTimePTPChanged" />.
    /// </remarks>
    public async Task FetchDeviceTimePTP() {
      object tmp = await ((OcaDeviceTimeManagerBase)o).TryGetDeviceTimePTP();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTimePTP)tmp;
      OnDeviceTimePTPChanged(ret);
    }

    /// <summary>
    /// The current device time. Defined as a private property so that clock
    /// updates don't generate property-change events.
    /// </summary>
    public OcaTimePTP? DeviceTimePTP {
      get {
        return _DeviceTimePTP;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaDeviceTimeManagerBase)o).SetDeviceTimePTP(value.Value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTimeSourcesChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnCurrentDeviceTimeSourceChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="TimeSources" />, <see cref="CurrentDeviceTimeSource" />, <see cref="DeviceTimePTP" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("TimeSources"))
        ret.Add(FetchTimeSources());
      if (blacklist == null || !blacklist.Contains("CurrentDeviceTimeSource"))
        ret.Add(FetchCurrentDeviceTimeSource());
      if (blacklist == null || !blacklist.Contains("DeviceTimePTP"))
        ret.Add(FetchDeviceTimePTP());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("TimeSources", TimeSources);
      ret.Add("CurrentDeviceTimeSource", CurrentDeviceTimeSource);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDeviceTimeManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDeviceTimeManager" /> object. This
  /// is usually created by calling <see cref="OcaDeviceTimeManager.FetchProperties" />.
  /// </summary>
  public class OcaDeviceTimeManagerProperties : OcaDeviceTimeManagerPropertiesBase, IRemoteProperties<OcaDeviceTimeManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaDeviceTimeManager" /> object this properties object represents.
    /// </summary>
    public OcaDeviceTimeManager GetObject() {
      return (OcaDeviceTimeManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDeviceTimeManagerProperties(OcaDeviceTimeManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaTaskManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaTaskManagerProperties" />.
  /// </summary>
  public class OcaTaskManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 11 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private OcaTaskManagerState? _State;

    private event EventHandler<OcaTaskManagerState> _StateChanged;
    private void OnStateChanged(OcaTaskManagerState v) {
      _State = v;
      OnPropertyChanged("State");
      var handler = _StateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when State changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchState" /> to update
    /// the value of State once.
    /// </remarks>
    public event EventHandler<OcaTaskManagerState> StateChanged
    {
      add {
        lock (EventLock) {
          _StateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="State" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStateChanged" />.
    /// </remarks>
    public async Task FetchState() {
      object tmp = await ((OcaTaskManagerBase)o).TryGetState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaTaskManagerState)tmp;
      OnStateChanged(ret);
    }

    /// <summary>
    /// Current state of task processing. State is Disabled after a Disable
    /// command has been received, Enabled otherwise.
    /// </summary>
    public OcaTaskManagerState? State {
      get {
        return _State;
      }
    }

    private Dictionary<System.UInt32, OcaTask> _Tasks;

    private event EventHandler<Dictionary<System.UInt32, OcaTask>> _TasksChanged;
    private void OnTasksChanged(Dictionary<System.UInt32, OcaTask> v) {
      _Tasks = v;
      OnPropertyChanged("Tasks");
      var handler = _TasksChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Tasks changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchTasks" /> to update
    /// the value of Tasks once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt32, OcaTask>> TasksChanged
    {
      add {
        lock (EventLock) {
          _TasksChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TasksChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Tasks" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTasksChanged" />.
    /// </remarks>
    public async Task FetchTasks() {
      object tmp = await ((OcaTaskManagerBase)o).TryGetTasks();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt32, OcaTask>)tmp;
      OnTasksChanged(ret);
    }

    /// <summary>
    /// Task collection
    /// </summary>
    public Dictionary<System.UInt32, OcaTask> Tasks {
      get {
        return _Tasks;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaTaskManagerState tmp;
        EncodersOcaTaskManagerState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStateChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        Dictionary<System.UInt32, OcaTask> tmp;
        OCP1.DecoderMap<System.UInt32, OcaTask>(OCP1.DecodeUInt32, OcaTask.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTasksChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="State" />, <see cref="Tasks" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("State"))
        ret.Add(FetchState());
      if (blacklist == null || !blacklist.Contains("Tasks"))
        ret.Add(FetchTasks());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("State", State);
      ret.Add("Tasks", Tasks);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTaskManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaTaskManager" /> object. This
  /// is usually created by calling <see cref="OcaTaskManager.FetchProperties" />.
  /// </summary>
  public class OcaTaskManagerProperties : OcaTaskManagerPropertiesBase, IRemoteProperties<OcaTaskManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaTaskManager" /> object this properties object represents.
    /// </summary>
    public OcaTaskManager GetObject() {
      return (OcaTaskManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaTaskManagerProperties(OcaTaskManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaCodingManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaCodingManagerProperties" />.
  /// </summary>
  public class OcaCodingManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 12 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;

    private Dictionary<System.UInt16, System.String> _AvailableEncodingSchemes;

    private event EventHandler<Dictionary<System.UInt16, System.String>> _AvailableEncodingSchemesChanged;
    private void OnAvailableEncodingSchemesChanged(Dictionary<System.UInt16, System.String> v) {
      _AvailableEncodingSchemes = v;
      OnPropertyChanged("AvailableEncodingSchemes");
      var handler = _AvailableEncodingSchemesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when AvailableEncodingSchemes changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAvailableEncodingSchemes" /> to update
    /// the value of AvailableEncodingSchemes once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt16, System.String>> AvailableEncodingSchemesChanged
    {
      add {
        lock (EventLock) {
          _AvailableEncodingSchemesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AvailableEncodingSchemesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="AvailableEncodingSchemes" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAvailableEncodingSchemesChanged" />.
    /// </remarks>
    public async Task FetchAvailableEncodingSchemes() {
      object tmp = await ((OcaCodingManagerBase)o).TryGetAvailableEncodingSchemes();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt16, System.String>)tmp;
      OnAvailableEncodingSchemesChanged(ret);
    }

    /// <summary>
    /// Map of names of media encoding schemes the device supports, indexed by
    /// scheme ID.
    /// </summary>
    public Dictionary<System.UInt16, System.String> AvailableEncodingSchemes {
      get {
        return _AvailableEncodingSchemes;
      }
    }

    private Dictionary<System.UInt16, System.String> _AvailableDecodingSchemes;

    private event EventHandler<Dictionary<System.UInt16, System.String>> _AvailableDecodingSchemesChanged;
    private void OnAvailableDecodingSchemesChanged(Dictionary<System.UInt16, System.String> v) {
      _AvailableDecodingSchemes = v;
      OnPropertyChanged("AvailableDecodingSchemes");
      var handler = _AvailableDecodingSchemesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when AvailableDecodingSchemes changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchAvailableDecodingSchemes" /> to update
    /// the value of AvailableDecodingSchemes once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt16, System.String>> AvailableDecodingSchemesChanged
    {
      add {
        lock (EventLock) {
          _AvailableDecodingSchemesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _AvailableDecodingSchemesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="AvailableDecodingSchemes" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnAvailableDecodingSchemesChanged" />.
    /// </remarks>
    public async Task FetchAvailableDecodingSchemes() {
      object tmp = await ((OcaCodingManagerBase)o).TryGetAvailableDecodingSchemes();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt16, System.String>)tmp;
      OnAvailableDecodingSchemesChanged(ret);
    }

    /// <summary>
    /// Map of names of media decoding schemes the device supports, indexed by
    /// scheme ID.
    /// </summary>
    public Dictionary<System.UInt16, System.String> AvailableDecodingSchemes {
      get {
        return _AvailableDecodingSchemes;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        Dictionary<System.UInt16, System.String> tmp;
        OCP1.DecoderMap<System.UInt16, System.String>(OCP1.DecodeUInt16, OCP1.DecodeString)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAvailableEncodingSchemesChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        Dictionary<System.UInt16, System.String> tmp;
        OCP1.DecoderMap<System.UInt16, System.String>(OCP1.DecodeUInt16, OCP1.DecodeString)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnAvailableDecodingSchemesChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="AvailableEncodingSchemes" />, <see cref="AvailableDecodingSchemes" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("AvailableEncodingSchemes"))
        ret.Add(FetchAvailableEncodingSchemes());
      if (blacklist == null || !blacklist.Contains("AvailableDecodingSchemes"))
        ret.Add(FetchAvailableDecodingSchemes());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("AvailableEncodingSchemes", AvailableEncodingSchemes);
      ret.Add("AvailableDecodingSchemes", AvailableDecodingSchemes);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaCodingManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaCodingManager" /> object. This
  /// is usually created by calling <see cref="OcaCodingManager.FetchProperties" />.
  /// </summary>
  public class OcaCodingManagerProperties : OcaCodingManagerPropertiesBase, IRemoteProperties<OcaCodingManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaCodingManager" /> object this properties object represents.
    /// </summary>
    public OcaCodingManager GetObject() {
      return (OcaCodingManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaCodingManagerProperties(OcaCodingManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaDiagnosticManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaDiagnosticManagerProperties" />.
  /// </summary>
  public class OcaDiagnosticManagerPropertiesBase : OcaManagerPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3, 13 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 1;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDiagnosticManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaDiagnosticManager" /> object. This
  /// is usually created by calling <see cref="OcaDiagnosticManager.FetchProperties" />.
  /// </summary>
  public class OcaDiagnosticManagerProperties : OcaDiagnosticManagerPropertiesBase, IRemoteProperties<OcaDiagnosticManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaDiagnosticManager" /> object this properties object represents.
    /// </summary>
    public OcaDiagnosticManager GetObject() {
      return (OcaDiagnosticManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaDiagnosticManagerProperties(OcaDiagnosticManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaManager" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaManagerProperties" />.
  /// </summary>
  public class OcaManagerPropertiesBase : OcaRootPropertiesBase
  {
    /// <summary>
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 3 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;



    /// <summary>
    /// Fetch all properties, i.e.
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);


      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();


      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaManagerPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaManager" /> object. This
  /// is usually created by calling <see cref="OcaManager.FetchProperties" />.
  /// </summary>
  public class OcaManagerProperties : OcaManagerPropertiesBase, IRemoteProperties<OcaManager>
  {
    /// <summary>
    /// Returns the <see cref="OcaManager" /> object this properties object represents.
    /// </summary>
    public OcaManager GetObject() {
      return (OcaManager)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaManagerProperties(OcaManager o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaNetworkSignalChannel" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaNetworkSignalChannelProperties" />.
  /// </summary>
  public class OcaNetworkSignalChannelPropertiesBase : OcaWorkerPropertiesBase
  {
    /// <summary>
    /// ID of this class
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 1, 6 };

    /// <summary>
    /// Version number of this class
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private Dictionary<System.UInt32, System.UInt16> _ConnectorPins;

    private event EventHandler<Dictionary<System.UInt32, System.UInt16>> _ConnectorPinsChanged;
    private void OnConnectorPinsChanged(Dictionary<System.UInt32, System.UInt16> v) {
      _ConnectorPins = v;
      OnPropertyChanged("ConnectorPins");
      var handler = _ConnectorPinsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ConnectorPins changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchConnectorPins" /> to update
    /// the value of ConnectorPins once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt32, System.UInt16>> ConnectorPinsChanged
    {
      add {
        lock (EventLock) {
          _ConnectorPinsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ConnectorPinsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ConnectorPins" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnConnectorPinsChanged" />.
    /// </remarks>
    public async Task FetchConnectorPins() {
      object tmp = await ((OcaNetworkSignalChannelBase)o).TryGetConnectorPins();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt32, System.UInt16>)tmp;
      OnConnectorPinsChanged(ret);
    }

    /// <summary>
    /// Map of object numbers of
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> objects to
    /// OcaStreamConnectorPinIndex of these connectors. This map identifies
    /// which <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> objects
    /// contain this network signal channel, and indicates at what pin of the
    /// connector this channel is found. If the
    /// <see cref="DeusO.AES70.Controller.OcaNetworkSignalChannel" /> object
    /// is not part of any
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> this map is
    /// empty. Note that
    /// <see cref="DeusO.AES70.Controller.OcaNetworkSignalChannel" /> objects
    /// of type Sink cannot have more than one entry in the map, else it would
    /// implicitly perform mixing.
    /// <see cref="DeusO.AES70.Controller.OcaNetworkSignalChannel" /> objects
    /// of type Source can have multiple entries in the map.
    /// </summary>
    public Dictionary<System.UInt32, System.UInt16> ConnectorPins {
      get {
        return _ConnectorPins;
      }
    }

    private System.Byte[] _IDAdvertised;

    private event EventHandler<System.Byte[]> _IDAdvertisedChanged;
    private void OnIDAdvertisedChanged(System.Byte[] v) {
      _IDAdvertised = v;
      OnPropertyChanged("IDAdvertised");
      var handler = _IDAdvertisedChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when IDAdvertised changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchIDAdvertised" /> to update
    /// the value of IDAdvertised once.
    /// </remarks>
    public event EventHandler<System.Byte[]> IDAdvertisedChanged
    {
      add {
        lock (EventLock) {
          _IDAdvertisedChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _IDAdvertisedChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="IDAdvertised" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnIDAdvertisedChanged" />.
    /// </remarks>
    public async Task FetchIDAdvertised() {
      object tmp = await ((OcaNetworkSignalChannelBase)o).TryGetIDAdvertised();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte[])tmp;
      OnIDAdvertisedChanged(ret);
    }

    /// <summary>
    /// Character name or binary identifier of the port that is advertised on
    /// the network to be found by other devices' discovery processes.
    /// Depending on the media transport architecture being used, this ID may
    /// be globally unique throughout the network, or only unique within the
    /// scope of the specific Network instance to which the port is attached.
    /// </summary>
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        HandleAsyncError(((OcaNetworkSignalChannelBase)o).SetIDAdvertised(value));
      }
    }

    private System.UInt32? _Network;

    private event EventHandler<System.UInt32> _NetworkChanged;
    private void OnNetworkChanged(System.UInt32 v) {
      _Network = v;
      OnPropertyChanged("Network");
      var handler = _NetworkChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Network changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchNetwork" /> to update
    /// the value of Network once.
    /// </remarks>
    public event EventHandler<System.UInt32> NetworkChanged
    {
      add {
        lock (EventLock) {
          _NetworkChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _NetworkChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Network" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnNetworkChanged" />.
    /// </remarks>
    public async Task FetchNetwork() {
      object tmp = await ((OcaNetworkSignalChannelBase)o).TryGetNetwork();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnNetworkChanged(ret);
    }

    /// <summary>
    /// Object number of stream network object (OcaStreamNetwork or one of its
    /// subclasses) to which this signal channel belongs.
    /// </summary>
    public System.UInt32? Network {
      get {
        return _Network;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaNetworkSignalChannelBase)o).SetNetwork(value.Value));
      }
    }

    private System.Byte[] _RemoteChannelID;

    private event EventHandler<System.Byte[]> _RemoteChannelIDChanged;
    private void OnRemoteChannelIDChanged(System.Byte[] v) {
      _RemoteChannelID = v;
      OnPropertyChanged("RemoteChannelID");
      var handler = _RemoteChannelIDChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when RemoteChannelID changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchRemoteChannelID" /> to update
    /// the value of RemoteChannelID once.
    /// </remarks>
    public event EventHandler<System.Byte[]> RemoteChannelIDChanged
    {
      add {
        lock (EventLock) {
          _RemoteChannelIDChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _RemoteChannelIDChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="RemoteChannelID" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnRemoteChannelIDChanged" />.
    /// </remarks>
    public async Task FetchRemoteChannelID() {
      object tmp = await ((OcaNetworkSignalChannelBase)o).TryGetRemoteChannelID();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte[])tmp;
      OnRemoteChannelIDChanged(ret);
    }

    /// <summary>
    /// External ID of ultimate source or destination of signal.
    /// </summary>
    public System.Byte[] RemoteChannelID {
      get {
        return _RemoteChannelID;
      }
      set {
        HandleAsyncError(((OcaNetworkSignalChannelBase)o).SetRemoteChannelID(value));
      }
    }

    private OcaNetworkMediaSourceOrSink? _SourceOrSink;

    private event EventHandler<OcaNetworkMediaSourceOrSink> _SourceOrSinkChanged;
    private void OnSourceOrSinkChanged(OcaNetworkMediaSourceOrSink v) {
      _SourceOrSink = v;
      OnPropertyChanged("SourceOrSink");
      var handler = _SourceOrSinkChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SourceOrSink changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSourceOrSink" /> to update
    /// the value of SourceOrSink once.
    /// </remarks>
    public event EventHandler<OcaNetworkMediaSourceOrSink> SourceOrSinkChanged
    {
      add {
        lock (EventLock) {
          _SourceOrSinkChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SourceOrSinkChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SourceOrSink" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSourceOrSinkChanged" />.
    /// </remarks>
    public async Task FetchSourceOrSink() {
      object tmp = await ((OcaNetworkSignalChannelBase)o).TryGetSourceOrSink();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkMediaSourceOrSink)tmp;
      OnSourceOrSinkChanged(ret);
    }

    /// <summary>
    /// Describes whether this signal channel is source (emits signals into
    /// the network) or sink (receives signals from the network). Sources are
    /// sometimes called "talkers", and sinks are sometimes called
    /// "listeners".
    /// </summary>
    public OcaNetworkMediaSourceOrSink? SourceOrSink {
      get {
        return _SourceOrSink;
      }
    }

    private OcaNetworkSignalChannelStatus? _Status;

    private event EventHandler<OcaNetworkSignalChannelStatus> _StatusChanged;
    private void OnStatusChanged(OcaNetworkSignalChannelStatus v) {
      _Status = v;
      OnPropertyChanged("Status");
      var handler = _StatusChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Status changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStatus" /> to update
    /// the value of Status once.
    /// </remarks>
    public event EventHandler<OcaNetworkSignalChannelStatus> StatusChanged
    {
      add {
        lock (EventLock) {
          _StatusChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StatusChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Status" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStatusChanged" />.
    /// </remarks>
    public async Task FetchStatus() {
      object tmp = await ((OcaNetworkSignalChannelBase)o).TryGetStatus();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkSignalChannelStatus)tmp;
      OnStatusChanged(ret);
    }

    /// <summary>
    /// Status of the port
    /// </summary>
    public OcaNetworkSignalChannelStatus? Status {
      get {
        return _Status;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 3) {
        Dictionary<System.UInt32, System.UInt16> tmp;
        OCP1.DecoderMap<System.UInt32, System.UInt16>(OCP1.DecodeUInt32, OCP1.DecodeUInt16)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnConnectorPinsChanged(tmp);
        }

        return;
      }

      if (index == 1) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnIDAdvertisedChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnNetworkChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnRemoteChannelIDChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaNetworkMediaSourceOrSink tmp;
        EncodersOcaNetworkMediaSourceOrSink.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSourceOrSinkChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        OcaNetworkSignalChannelStatus tmp;
        EncodersOcaNetworkSignalChannelStatus.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStatusChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ConnectorPins" />, <see cref="IDAdvertised" />, <see cref="Network" />, <see cref="RemoteChannelID" />, <see cref="SourceOrSink" />, <see cref="Status" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ConnectorPins"))
        ret.Add(FetchConnectorPins());
      if (blacklist == null || !blacklist.Contains("IDAdvertised"))
        ret.Add(FetchIDAdvertised());
      if (blacklist == null || !blacklist.Contains("Network"))
        ret.Add(FetchNetwork());
      if (blacklist == null || !blacklist.Contains("RemoteChannelID"))
        ret.Add(FetchRemoteChannelID());
      if (blacklist == null || !blacklist.Contains("SourceOrSink"))
        ret.Add(FetchSourceOrSink());
      if (blacklist == null || !blacklist.Contains("Status"))
        ret.Add(FetchStatus());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ConnectorPins", ConnectorPins);
      ret.Add("IDAdvertised", IDAdvertised);
      ret.Add("Network", Network);
      ret.Add("RemoteChannelID", RemoteChannelID);
      ret.Add("SourceOrSink", SourceOrSink);
      ret.Add("Status", Status);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNetworkSignalChannelPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaNetworkSignalChannel" /> object. This
  /// is usually created by calling <see cref="OcaNetworkSignalChannel.FetchProperties" />.
  /// </summary>
  public class OcaNetworkSignalChannelProperties : OcaNetworkSignalChannelPropertiesBase, IRemoteProperties<OcaNetworkSignalChannel>
  {
    /// <summary>
    /// Returns the <see cref="OcaNetworkSignalChannel" /> object this properties object represents.
    /// </summary>
    public OcaNetworkSignalChannel GetObject() {
      return (OcaNetworkSignalChannel)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNetworkSignalChannelProperties(OcaNetworkSignalChannel o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaNetwork" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaNetworkProperties" />.
  /// </summary>
  public class OcaNetworkPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 1 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaNetworkLinkType? _LinkType;

    private event EventHandler<OcaNetworkLinkType> _LinkTypeChanged;
    private void OnLinkTypeChanged(OcaNetworkLinkType v) {
      _LinkType = v;
      OnPropertyChanged("LinkType");
      var handler = _LinkTypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when LinkType changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLinkType" /> to update
    /// the value of LinkType once.
    /// </remarks>
    public event EventHandler<OcaNetworkLinkType> LinkTypeChanged
    {
      add {
        lock (EventLock) {
          _LinkTypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LinkTypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="LinkType" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLinkTypeChanged" />.
    /// </remarks>
    public async Task FetchLinkType() {
      object tmp = await ((OcaNetworkBase)o).TryGetLinkType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkLinkType)tmp;
      OnLinkTypeChanged(ret);
    }

    /// <summary>
    /// Network link type - e.g. wired Ethernet, USB, ... See the
    /// OcaNetworkType enum for details. This is a read-only property whose
    /// value is fixed to the class that is inherited from
    /// <see cref="DeusO.AES70.Controller.OcaNetwork" /> to implement each
    /// specific type of network.
    /// </summary>
    public OcaNetworkLinkType? LinkType {
      get {
        return _LinkType;
      }
    }

    private System.Byte[] _IDAdvertised;

    private event EventHandler<System.Byte[]> _IDAdvertisedChanged;
    private void OnIDAdvertisedChanged(System.Byte[] v) {
      _IDAdvertised = v;
      OnPropertyChanged("IDAdvertised");
      var handler = _IDAdvertisedChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when IDAdvertised changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchIDAdvertised" /> to update
    /// the value of IDAdvertised once.
    /// </remarks>
    public event EventHandler<System.Byte[]> IDAdvertisedChanged
    {
      add {
        lock (EventLock) {
          _IDAdvertisedChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _IDAdvertisedChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="IDAdvertised" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnIDAdvertisedChanged" />.
    /// </remarks>
    public async Task FetchIDAdvertised() {
      object tmp = await ((OcaNetworkBase)o).TryGetIDAdvertised();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte[])tmp;
      OnIDAdvertisedChanged(ret);
    }

    /// <summary>
    /// ID by which this network object is known on the network, i.e. the name
    /// or GUID that this network object publishes in the network's
    /// directory/discovery system. As of OCA 1.4, this description has been
    /// clarified to indicate this property is the registered service name,
    /// which may or may not be the same as the device's host name, if any.
    /// For data network types that have host names (e.g. IP networks), the
    /// authoritative copy of the host name is in the system interface ID.
    /// </summary>
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        HandleAsyncError(((OcaNetworkBase)o).SetIDAdvertised(value));
      }
    }

    private OcaNetworkControlProtocol? _ControlProtocol;

    private event EventHandler<OcaNetworkControlProtocol> _ControlProtocolChanged;
    private void OnControlProtocolChanged(OcaNetworkControlProtocol v) {
      _ControlProtocol = v;
      OnPropertyChanged("ControlProtocol");
      var handler = _ControlProtocolChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ControlProtocol changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchControlProtocol" /> to update
    /// the value of ControlProtocol once.
    /// </remarks>
    public event EventHandler<OcaNetworkControlProtocol> ControlProtocolChanged
    {
      add {
        lock (EventLock) {
          _ControlProtocolChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ControlProtocolChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ControlProtocol" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnControlProtocolChanged" />.
    /// </remarks>
    public async Task FetchControlProtocol() {
      object tmp = await ((OcaNetworkBase)o).TryGetControlProtocol();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkControlProtocol)tmp;
      OnControlProtocolChanged(ret);
    }

    /// <summary>
    /// Type of control protocol used by the network (OCAnn) or NONE if this
    /// network is not used for control.
    /// </summary>
    public OcaNetworkControlProtocol? ControlProtocol {
      get {
        return _ControlProtocol;
      }
    }

    private OcaNetworkMediaProtocol? _MediaProtocol;

    private event EventHandler<OcaNetworkMediaProtocol> _MediaProtocolChanged;
    private void OnMediaProtocolChanged(OcaNetworkMediaProtocol v) {
      _MediaProtocol = v;
      OnPropertyChanged("MediaProtocol");
      var handler = _MediaProtocolChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MediaProtocol changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMediaProtocol" /> to update
    /// the value of MediaProtocol once.
    /// </remarks>
    public event EventHandler<OcaNetworkMediaProtocol> MediaProtocolChanged
    {
      add {
        lock (EventLock) {
          _MediaProtocolChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MediaProtocolChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MediaProtocol" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMediaProtocolChanged" />.
    /// </remarks>
    public async Task FetchMediaProtocol() {
      object tmp = await ((OcaNetworkBase)o).TryGetMediaProtocol();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkMediaProtocol)tmp;
      OnMediaProtocolChanged(ret);
    }

    /// <summary>
    /// Deprecated property. Always has value NONE. Media transport is managed
    /// by the <see cref="DeusO.AES70.Controller.OcaStreamNetwork" /> class.
    /// </summary>
    public OcaNetworkMediaProtocol? MediaProtocol {
      get {
        return _MediaProtocol;
      }
    }

    private OcaNetworkStatus? _Status;

    private event EventHandler<OcaNetworkStatus> _StatusChanged;
    private void OnStatusChanged(OcaNetworkStatus v) {
      _Status = v;
      OnPropertyChanged("Status");
      var handler = _StatusChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Status changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStatus" /> to update
    /// the value of Status once.
    /// </remarks>
    public event EventHandler<OcaNetworkStatus> StatusChanged
    {
      add {
        lock (EventLock) {
          _StatusChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StatusChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Status" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStatusChanged" />.
    /// </remarks>
    public async Task FetchStatus() {
      object tmp = await ((OcaNetworkBase)o).TryGetStatus();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkStatus)tmp;
      OnStatusChanged(ret);
    }

    /// <summary>
    /// Operational status of the network.
    /// </summary>
    public OcaNetworkStatus? Status {
      get {
        return _Status;
      }
    }

    private OcaNetworkSystemInterfaceID[] _SystemInterfaces;

    private event EventHandler<OcaNetworkSystemInterfaceID[]> _SystemInterfacesChanged;
    private void OnSystemInterfacesChanged(OcaNetworkSystemInterfaceID[] v) {
      _SystemInterfaces = v;
      OnPropertyChanged("SystemInterfaces");
      var handler = _SystemInterfacesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SystemInterfaces changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSystemInterfaces" /> to update
    /// the value of SystemInterfaces once.
    /// </remarks>
    public event EventHandler<OcaNetworkSystemInterfaceID[]> SystemInterfacesChanged
    {
      add {
        lock (EventLock) {
          _SystemInterfacesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SystemInterfacesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SystemInterfaces" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSystemInterfacesChanged" />.
    /// </remarks>
    public async Task FetchSystemInterfaces() {
      object tmp = await ((OcaNetworkBase)o).TryGetSystemInterfaces();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkSystemInterfaceID[])tmp;
      OnSystemInterfacesChanged(ret);
    }

    /// <summary>
    /// Collection of identifiers of system interface(s) used by the network.
    /// A "system interface" is the system service through which network
    /// traffic passes into and out of the device -- e.g. a socket. The
    /// identifier format is system and network dependent; for OCA purposes,
    /// it is maintained as a variable-length blob which the protocol does not
    /// inspect.
    /// </summary>
    public OcaNetworkSystemInterfaceID[] SystemInterfaces {
      get {
        return _SystemInterfaces;
      }
      set {
        HandleAsyncError(((OcaNetworkBase)o).SetSystemInterfaces(value));
      }
    }

    private System.UInt32[] _MediaPorts;

    private event EventHandler<System.UInt32[]> _MediaPortsChanged;
    private void OnMediaPortsChanged(System.UInt32[] v) {
      _MediaPorts = v;
      OnPropertyChanged("MediaPorts");
      var handler = _MediaPortsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MediaPorts changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMediaPorts" /> to update
    /// the value of MediaPorts once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> MediaPortsChanged
    {
      add {
        lock (EventLock) {
          _MediaPortsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MediaPortsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MediaPorts" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMediaPortsChanged" />.
    /// </remarks>
    public async Task FetchMediaPorts() {
      object tmp = await ((OcaNetworkBase)o).TryGetMediaPorts();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnMediaPortsChanged(ret);
    }

    /// <summary>
    /// Deprecated property. Always is empty. Media transport is now managed
    /// by the class OcaStreamNetwork.
    /// </summary>
    public System.UInt32[] MediaPorts {
      get {
        return _MediaPorts;
      }
    }

    private OcaNetworkStatistics? _Statistics;

    private event EventHandler<OcaNetworkStatistics> _StatisticsChanged;
    private void OnStatisticsChanged(OcaNetworkStatistics v) {
      _Statistics = v;
      OnPropertyChanged("Statistics");
      var handler = _StatisticsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Statistics changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStatistics" /> to update
    /// the value of Statistics once.
    /// </remarks>
    public event EventHandler<OcaNetworkStatistics> StatisticsChanged
    {
      add {
        lock (EventLock) {
          _StatisticsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StatisticsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Statistics" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStatisticsChanged" />.
    /// </remarks>
    public async Task FetchStatistics() {
      object tmp = await ((OcaNetworkBase)o).TryGetStatistics();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkStatistics)tmp;
      OnStatisticsChanged(ret);
    }

    /// <summary>
    /// Error statistics for this network
    /// </summary>
    public OcaNetworkStatistics? Statistics {
      get {
        return _Statistics;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaNetworkLinkType tmp;
        EncodersOcaNetworkLinkType.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLinkTypeChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnIDAdvertisedChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaNetworkControlProtocol tmp;
        EncodersOcaNetworkControlProtocol.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnControlProtocolChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaNetworkMediaProtocol tmp;
        EncodersOcaNetworkMediaProtocol.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMediaProtocolChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaNetworkStatus tmp;
        EncodersOcaNetworkStatus.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStatusChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        OcaNetworkSystemInterfaceID[] tmp;
        OCP1.DecoderArray<OcaNetworkSystemInterfaceID>(OcaNetworkSystemInterfaceID.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSystemInterfacesChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMediaPortsChanged(tmp);
        }

        return;
      }

      if (index == 8) {
        OcaNetworkStatistics tmp;
        OcaNetworkStatistics.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStatisticsChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="LinkType" />, <see cref="IDAdvertised" />, <see cref="ControlProtocol" />, <see cref="MediaProtocol" />, <see cref="Status" />, <see cref="SystemInterfaces" />, <see cref="MediaPorts" />, <see cref="Statistics" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("LinkType"))
        ret.Add(FetchLinkType());
      if (blacklist == null || !blacklist.Contains("IDAdvertised"))
        ret.Add(FetchIDAdvertised());
      if (blacklist == null || !blacklist.Contains("ControlProtocol"))
        ret.Add(FetchControlProtocol());
      if (blacklist == null || !blacklist.Contains("MediaProtocol"))
        ret.Add(FetchMediaProtocol());
      if (blacklist == null || !blacklist.Contains("Status"))
        ret.Add(FetchStatus());
      if (blacklist == null || !blacklist.Contains("SystemInterfaces"))
        ret.Add(FetchSystemInterfaces());
      if (blacklist == null || !blacklist.Contains("MediaPorts"))
        ret.Add(FetchMediaPorts());
      if (blacklist == null || !blacklist.Contains("Statistics"))
        ret.Add(FetchStatistics());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("LinkType", LinkType);
      ret.Add("IDAdvertised", IDAdvertised);
      ret.Add("ControlProtocol", ControlProtocol);
      ret.Add("MediaProtocol", MediaProtocol);
      ret.Add("Status", Status);
      ret.Add("SystemInterfaces", SystemInterfaces);
      ret.Add("MediaPorts", MediaPorts);
      ret.Add("Statistics", Statistics);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNetworkPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaNetwork" /> object. This
  /// is usually created by calling <see cref="OcaNetwork.FetchProperties" />.
  /// </summary>
  public class OcaNetworkProperties : OcaNetworkPropertiesBase, IRemoteProperties<OcaNetwork>
  {
    /// <summary>
    /// Returns the <see cref="OcaNetwork" /> object this properties object represents.
    /// </summary>
    public OcaNetwork GetObject() {
      return (OcaNetwork)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaNetworkProperties(OcaNetwork o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaMediaClock" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaMediaClockProperties" />.
  /// </summary>
  public class OcaMediaClockPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 6 };

    /// <summary>
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the <see cref="DeusO.AES70.Controller.OcaRoot" />
    /// property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaMediaClockType? _Type;

    private event EventHandler<OcaMediaClockType> _TypeChanged;
    private void OnTypeChanged(OcaMediaClockType v) {
      _Type = v;
      OnPropertyChanged("Type");
      var handler = _TypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Type changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchType" /> to update
    /// the value of Type once.
    /// </remarks>
    public event EventHandler<OcaMediaClockType> TypeChanged
    {
      add {
        lock (EventLock) {
          _TypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _TypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Type" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnTypeChanged" />.
    /// </remarks>
    public async Task FetchType() {
      object tmp = await ((OcaMediaClockBase)o).TryGetMediaClockType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMediaClockType)tmp;
      OnTypeChanged(ret);
    }

    /// <summary>
    /// Type of clock.
    /// </summary>
    public OcaMediaClockType? Type {
      get {
        return _Type;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMediaClockBase)o).SetType(value.Value));
      }
    }

    private System.UInt16? _DomainID;

    private event EventHandler<System.UInt16> _DomainIDChanged;
    private void OnDomainIDChanged(System.UInt16 v) {
      _DomainID = v;
      OnPropertyChanged("DomainID");
      var handler = _DomainIDChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when DomainID changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchDomainID" /> to update
    /// the value of DomainID once.
    /// </remarks>
    public event EventHandler<System.UInt16> DomainIDChanged
    {
      add {
        lock (EventLock) {
          _DomainIDChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _DomainIDChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="DomainID" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnDomainIDChanged" />.
    /// </remarks>
    public async Task FetchDomainID() {
      object tmp = await ((OcaMediaClockBase)o).TryGetDomainID();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt16)tmp;
      OnDomainIDChanged(ret);
    }

    /// <summary>
    /// Clock domain ID. Arbitrary value.
    /// </summary>
    public System.UInt16? DomainID {
      get {
        return _DomainID;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaMediaClockBase)o).SetDomainID(value.Value));
      }
    }

    // private OcaMediaClockRate[] _RatesSupported;

    private OcaMediaClockRate _CurrentRate;

    private event EventHandler<OcaMediaClockRate> _CurrentRateChanged;
    private void OnCurrentRateChanged(OcaMediaClockRate v) {
      _CurrentRate = v;
      OnPropertyChanged("CurrentRate");
      var handler = _CurrentRateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when CurrentRate changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchCurrentRate" /> to update
    /// the value of CurrentRate once.
    /// </remarks>
    public event EventHandler<OcaMediaClockRate> CurrentRateChanged
    {
      add {
        lock (EventLock) {
          _CurrentRateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _CurrentRateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="CurrentRate" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnCurrentRateChanged" />.
    /// </remarks>
    public async Task FetchCurrentRate() {
      object tmp = await ((OcaMediaClockBase)o).TryGetCurrentRate();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMediaClockRate)tmp;
      OnCurrentRateChanged(ret);
    }

    /// <summary>
    /// Current clock rate
    /// </summary>
    public OcaMediaClockRate CurrentRate {
      get {
        return _CurrentRate;
      }
      set {
        HandleAsyncError(((OcaMediaClockBase)o).SetCurrentRate(value));
      }
    }

    private OcaMediaClockLockState? _LockState;

    private event EventHandler<OcaMediaClockLockState> _LockStateChanged;
    private void OnLockStateChanged(OcaMediaClockLockState v) {
      _LockState = v;
      OnPropertyChanged("LockState");
      var handler = _LockStateChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when LockState changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLockState" /> to update
    /// the value of LockState once.
    /// </remarks>
    public event EventHandler<OcaMediaClockLockState> LockStateChanged
    {
      add {
        lock (EventLock) {
          _LockStateChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LockStateChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="LockState" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLockStateChanged" />.
    /// </remarks>
    public async Task FetchLockState() {
      object tmp = await ((OcaMediaClockBase)o).TryGetLockState();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaMediaClockLockState)tmp;
      OnLockStateChanged(ret);
    }

    /// <summary>
    /// Lock state of clock.
    /// </summary>
    public OcaMediaClockLockState? LockState {
      get {
        return _LockState;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 1) {
        OcaMediaClockType tmp;
        EncodersOcaMediaClockType.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnTypeChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnDomainIDChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaMediaClockRate tmp;
        OcaMediaClockRate.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnCurrentRateChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaMediaClockLockState tmp;
        EncodersOcaMediaClockLockState.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLockStateChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="Type" />, <see cref="DomainID" />, <see cref="CurrentRate" />, <see cref="LockState" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("Type"))
        ret.Add(FetchType());
      if (blacklist == null || !blacklist.Contains("DomainID"))
        ret.Add(FetchDomainID());
      if (blacklist == null || !blacklist.Contains("CurrentRate"))
        ret.Add(FetchCurrentRate());
      if (blacklist == null || !blacklist.Contains("LockState"))
        ret.Add(FetchLockState());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("Type", Type);
      ret.Add("DomainID", DomainID);
      ret.Add("CurrentRate", CurrentRate);
      ret.Add("LockState", LockState);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaClockPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaMediaClock" /> object. This
  /// is usually created by calling <see cref="OcaMediaClock.FetchProperties" />.
  /// </summary>
  public class OcaMediaClockProperties : OcaMediaClockPropertiesBase, IRemoteProperties<OcaMediaClock>
  {
    /// <summary>
    /// Returns the <see cref="OcaMediaClock" /> object this properties object represents.
    /// </summary>
    public OcaMediaClock GetObject() {
      return (OcaMediaClock)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaMediaClockProperties(OcaMediaClock o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaStreamNetwork" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaStreamNetworkProperties" />.
  /// </summary>
  public class OcaStreamNetworkPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 10 };

    /// <summary>
    /// This property is an override of the
    /// <see cref="DeusO.AES70.Controller.OcaRoot" /> property.
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private OcaNetworkControlProtocol? _ControlProtocol;

    private event EventHandler<OcaNetworkControlProtocol> _ControlProtocolChanged;
    private void OnControlProtocolChanged(OcaNetworkControlProtocol v) {
      _ControlProtocol = v;
      OnPropertyChanged("ControlProtocol");
      var handler = _ControlProtocolChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when ControlProtocol changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchControlProtocol" /> to update
    /// the value of ControlProtocol once.
    /// </remarks>
    public event EventHandler<OcaNetworkControlProtocol> ControlProtocolChanged
    {
      add {
        lock (EventLock) {
          _ControlProtocolChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _ControlProtocolChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="ControlProtocol" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnControlProtocolChanged" />.
    /// </remarks>
    public async Task FetchControlProtocol() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetControlProtocol();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkControlProtocol)tmp;
      OnControlProtocolChanged(ret);
    }

    /// <summary>
    /// Type of control protocol used by the network (OCAnn) or NONE if this
    /// network is not used for control.
    /// </summary>
    public OcaNetworkControlProtocol? ControlProtocol {
      get {
        return _ControlProtocol;
      }
    }

    private System.Byte[] _IDAdvertised;

    private event EventHandler<System.Byte[]> _IDAdvertisedChanged;
    private void OnIDAdvertisedChanged(System.Byte[] v) {
      _IDAdvertised = v;
      OnPropertyChanged("IDAdvertised");
      var handler = _IDAdvertisedChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when IDAdvertised changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchIDAdvertised" /> to update
    /// the value of IDAdvertised once.
    /// </remarks>
    public event EventHandler<System.Byte[]> IDAdvertisedChanged
    {
      add {
        lock (EventLock) {
          _IDAdvertisedChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _IDAdvertisedChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="IDAdvertised" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnIDAdvertisedChanged" />.
    /// </remarks>
    public async Task FetchIDAdvertised() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetIDAdvertised();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte[])tmp;
      OnIDAdvertisedChanged(ret);
    }

    /// <summary>
    /// ID by which this device is known on the network, i.e. the host name or
    /// GUID that this device publishes in the network's directory/discovery
    /// system.
    /// </summary>
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        HandleAsyncError(((OcaStreamNetworkBase)o).SetIDAdvertised(value));
      }
    }

    private OcaNetworkLinkType? _LinkType;

    private event EventHandler<OcaNetworkLinkType> _LinkTypeChanged;
    private void OnLinkTypeChanged(OcaNetworkLinkType v) {
      _LinkType = v;
      OnPropertyChanged("LinkType");
      var handler = _LinkTypeChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when LinkType changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchLinkType" /> to update
    /// the value of LinkType once.
    /// </remarks>
    public event EventHandler<OcaNetworkLinkType> LinkTypeChanged
    {
      add {
        lock (EventLock) {
          _LinkTypeChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _LinkTypeChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="LinkType" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnLinkTypeChanged" />.
    /// </remarks>
    public async Task FetchLinkType() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetLinkType();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkLinkType)tmp;
      OnLinkTypeChanged(ret);
    }

    /// <summary>
    /// Network link type - e.g. wired Ethernet, USB, ... See the
    /// OcaNetworkType enum for details. This is a read-only property whose
    /// value is fixed to the class that is inherited from
    /// <see cref="DeusO.AES70.Controller.OcaNetwork" /> to implement each
    /// specific type of network.
    /// </summary>
    public OcaNetworkLinkType? LinkType {
      get {
        return _LinkType;
      }
    }

    private OcaNetworkMediaProtocol? _MediaProtocol;

    private event EventHandler<OcaNetworkMediaProtocol> _MediaProtocolChanged;
    private void OnMediaProtocolChanged(OcaNetworkMediaProtocol v) {
      _MediaProtocol = v;
      OnPropertyChanged("MediaProtocol");
      var handler = _MediaProtocolChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when MediaProtocol changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchMediaProtocol" /> to update
    /// the value of MediaProtocol once.
    /// </remarks>
    public event EventHandler<OcaNetworkMediaProtocol> MediaProtocolChanged
    {
      add {
        lock (EventLock) {
          _MediaProtocolChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _MediaProtocolChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="MediaProtocol" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnMediaProtocolChanged" />.
    /// </remarks>
    public async Task FetchMediaProtocol() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetMediaProtocol();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkMediaProtocol)tmp;
      OnMediaProtocolChanged(ret);
    }

    /// <summary>
    /// Type of media transport protocol used by the network, or NONE if this
    /// network is not used for media transport.
    /// </summary>
    public OcaNetworkMediaProtocol? MediaProtocol {
      get {
        return _MediaProtocol;
      }
    }

    private System.UInt32[] _SignalChannelsSink;

    private event EventHandler<System.UInt32[]> _SignalChannelsSinkChanged;
    private void OnSignalChannelsSinkChanged(System.UInt32[] v) {
      _SignalChannelsSink = v;
      OnPropertyChanged("SignalChannelsSink");
      var handler = _SignalChannelsSinkChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SignalChannelsSink changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSignalChannelsSink" /> to update
    /// the value of SignalChannelsSink once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> SignalChannelsSinkChanged
    {
      add {
        lock (EventLock) {
          _SignalChannelsSinkChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SignalChannelsSinkChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SignalChannelsSink" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSignalChannelsSinkChanged" />.
    /// </remarks>
    public async Task FetchSignalChannelsSink() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetSignalChannelsSink();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnSignalChannelsSinkChanged(ret);
    }

    /// <summary>
    /// List of object numbers of sink
    /// <see cref="DeusO.AES70.Controller.OcaNetworkSignalChannel" /> objects
    /// collected by this network.
    /// </summary>
    public System.UInt32[] SignalChannelsSink {
      get {
        return _SignalChannelsSink;
      }
      set {
        HandleAsyncError(((OcaStreamNetworkBase)o).SetSignalChannelsSink(value));
      }
    }

    private System.UInt32[] _SignalChannelsSource;

    private event EventHandler<System.UInt32[]> _SignalChannelsSourceChanged;
    private void OnSignalChannelsSourceChanged(System.UInt32[] v) {
      _SignalChannelsSource = v;
      OnPropertyChanged("SignalChannelsSource");
      var handler = _SignalChannelsSourceChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SignalChannelsSource changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSignalChannelsSource" /> to update
    /// the value of SignalChannelsSource once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> SignalChannelsSourceChanged
    {
      add {
        lock (EventLock) {
          _SignalChannelsSourceChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SignalChannelsSourceChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SignalChannelsSource" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSignalChannelsSourceChanged" />.
    /// </remarks>
    public async Task FetchSignalChannelsSource() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetSignalChannelsSource();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnSignalChannelsSourceChanged(ret);
    }

    /// <summary>
    /// List of object numbers of source
    /// <see cref="DeusO.AES70.Controller.OcaNetworkSignalChannel" /> objects
    /// collected by this network.
    /// </summary>
    public System.UInt32[] SignalChannelsSource {
      get {
        return _SignalChannelsSource;
      }
      set {
        HandleAsyncError(((OcaStreamNetworkBase)o).SetSignalChannelsSource(value));
      }
    }

    private OcaNetworkStatistics? _Statistics;

    private event EventHandler<OcaNetworkStatistics> _StatisticsChanged;
    private void OnStatisticsChanged(OcaNetworkStatistics v) {
      _Statistics = v;
      OnPropertyChanged("Statistics");
      var handler = _StatisticsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Statistics changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStatistics" /> to update
    /// the value of Statistics once.
    /// </remarks>
    public event EventHandler<OcaNetworkStatistics> StatisticsChanged
    {
      add {
        lock (EventLock) {
          _StatisticsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StatisticsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Statistics" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStatisticsChanged" />.
    /// </remarks>
    public async Task FetchStatistics() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetStatistics();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkStatistics)tmp;
      OnStatisticsChanged(ret);
    }

    /// <summary>
    /// Error statistics for this network
    /// </summary>
    public OcaNetworkStatistics? Statistics {
      get {
        return _Statistics;
      }
    }

    private OcaNetworkStatus? _Status;

    private event EventHandler<OcaNetworkStatus> _StatusChanged;
    private void OnStatusChanged(OcaNetworkStatus v) {
      _Status = v;
      OnPropertyChanged("Status");
      var handler = _StatusChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Status changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStatus" /> to update
    /// the value of Status once.
    /// </remarks>
    public event EventHandler<OcaNetworkStatus> StatusChanged
    {
      add {
        lock (EventLock) {
          _StatusChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StatusChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Status" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStatusChanged" />.
    /// </remarks>
    public async Task FetchStatus() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetStatus();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkStatus)tmp;
      OnStatusChanged(ret);
    }

    /// <summary>
    /// Operational status of the network.
    /// </summary>
    public OcaNetworkStatus? Status {
      get {
        return _Status;
      }
    }

    private System.UInt32[] _StreamConnectorsSink;

    private event EventHandler<System.UInt32[]> _StreamConnectorsSinkChanged;
    private void OnStreamConnectorsSinkChanged(System.UInt32[] v) {
      _StreamConnectorsSink = v;
      OnPropertyChanged("StreamConnectorsSink");
      var handler = _StreamConnectorsSinkChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when StreamConnectorsSink changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStreamConnectorsSink" /> to update
    /// the value of StreamConnectorsSink once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> StreamConnectorsSinkChanged
    {
      add {
        lock (EventLock) {
          _StreamConnectorsSinkChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StreamConnectorsSinkChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="StreamConnectorsSink" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStreamConnectorsSinkChanged" />.
    /// </remarks>
    public async Task FetchStreamConnectorsSink() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetStreamConnectorsSink();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnStreamConnectorsSinkChanged(ret);
    }

    /// <summary>
    /// List of object numbers of sink
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> objects
    /// collected by this network.
    /// </summary>
    public System.UInt32[] StreamConnectorsSink {
      get {
        return _StreamConnectorsSink;
      }
      set {
        HandleAsyncError(((OcaStreamNetworkBase)o).SetStreamConnectorsSink(value));
      }
    }

    private System.UInt32[] _StreamConnectorsSource;

    private event EventHandler<System.UInt32[]> _StreamConnectorsSourceChanged;
    private void OnStreamConnectorsSourceChanged(System.UInt32[] v) {
      _StreamConnectorsSource = v;
      OnPropertyChanged("StreamConnectorsSource");
      var handler = _StreamConnectorsSourceChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when StreamConnectorsSource changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStreamConnectorsSource" /> to update
    /// the value of StreamConnectorsSource once.
    /// </remarks>
    public event EventHandler<System.UInt32[]> StreamConnectorsSourceChanged
    {
      add {
        lock (EventLock) {
          _StreamConnectorsSourceChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StreamConnectorsSourceChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="StreamConnectorsSource" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStreamConnectorsSourceChanged" />.
    /// </remarks>
    public async Task FetchStreamConnectorsSource() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetStreamConnectorsSource();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32[])tmp;
      OnStreamConnectorsSourceChanged(ret);
    }

    /// <summary>
    /// List of object numbers of source
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> objects
    /// collected by this network.
    /// </summary>
    public System.UInt32[] StreamConnectorsSource {
      get {
        return _StreamConnectorsSource;
      }
      set {
        HandleAsyncError(((OcaStreamNetworkBase)o).SetStreamConnectorsSource(value));
      }
    }

    private OcaNetworkSystemInterfaceID[] _SystemInterfaces;

    private event EventHandler<OcaNetworkSystemInterfaceID[]> _SystemInterfacesChanged;
    private void OnSystemInterfacesChanged(OcaNetworkSystemInterfaceID[] v) {
      _SystemInterfaces = v;
      OnPropertyChanged("SystemInterfaces");
      var handler = _SystemInterfacesChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SystemInterfaces changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSystemInterfaces" /> to update
    /// the value of SystemInterfaces once.
    /// </remarks>
    public event EventHandler<OcaNetworkSystemInterfaceID[]> SystemInterfacesChanged
    {
      add {
        lock (EventLock) {
          _SystemInterfacesChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SystemInterfacesChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SystemInterfaces" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSystemInterfacesChanged" />.
    /// </remarks>
    public async Task FetchSystemInterfaces() {
      object tmp = await ((OcaStreamNetworkBase)o).TryGetSystemInterfaces();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkSystemInterfaceID[])tmp;
      OnSystemInterfacesChanged(ret);
    }

    /// <summary>
    /// Collection of identifiers of system interface(s) used by the network.
    /// A "system interface" is the system service through which network
    /// traffic passes into and out of the device -- e.g. a socket. The
    /// identifier format is system and network dependent; for OCA purposes,
    /// it is maintained as a variable-length blob which the protocol does not
    /// inspect.
    /// </summary>
    public OcaNetworkSystemInterfaceID[] SystemInterfaces {
      get {
        return _SystemInterfaces;
      }
      set {
        HandleAsyncError(((OcaStreamNetworkBase)o).SetSystemInterfaces(value));
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 3) {
        OcaNetworkControlProtocol tmp;
        EncodersOcaNetworkControlProtocol.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnControlProtocolChanged(tmp);
        }

        return;
      }

      if (index == 2) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnIDAdvertisedChanged(tmp);
        }

        return;
      }

      if (index == 1) {
        OcaNetworkLinkType tmp;
        EncodersOcaNetworkLinkType.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnLinkTypeChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        OcaNetworkMediaProtocol tmp;
        EncodersOcaNetworkMediaProtocol.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnMediaProtocolChanged(tmp);
        }

        return;
      }

      if (index == 10) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSignalChannelsSinkChanged(tmp);
        }

        return;
      }

      if (index == 9) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSignalChannelsSourceChanged(tmp);
        }

        return;
      }

      if (index == 11) {
        OcaNetworkStatistics tmp;
        OcaNetworkStatistics.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStatisticsChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        OcaNetworkStatus tmp;
        EncodersOcaNetworkStatus.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStatusChanged(tmp);
        }

        return;
      }

      if (index == 8) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStreamConnectorsSinkChanged(tmp);
        }

        return;
      }

      if (index == 7) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStreamConnectorsSourceChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        OcaNetworkSystemInterfaceID[] tmp;
        OCP1.DecoderArray<OcaNetworkSystemInterfaceID>(OcaNetworkSystemInterfaceID.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSystemInterfacesChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="ControlProtocol" />, <see cref="IDAdvertised" />, <see cref="LinkType" />, <see cref="MediaProtocol" />, <see cref="SignalChannelsSink" />, <see cref="SignalChannelsSource" />, <see cref="Statistics" />, <see cref="Status" />, <see cref="StreamConnectorsSink" />, <see cref="StreamConnectorsSource" />, <see cref="SystemInterfaces" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("ControlProtocol"))
        ret.Add(FetchControlProtocol());
      if (blacklist == null || !blacklist.Contains("IDAdvertised"))
        ret.Add(FetchIDAdvertised());
      if (blacklist == null || !blacklist.Contains("LinkType"))
        ret.Add(FetchLinkType());
      if (blacklist == null || !blacklist.Contains("MediaProtocol"))
        ret.Add(FetchMediaProtocol());
      if (blacklist == null || !blacklist.Contains("SignalChannelsSink"))
        ret.Add(FetchSignalChannelsSink());
      if (blacklist == null || !blacklist.Contains("SignalChannelsSource"))
        ret.Add(FetchSignalChannelsSource());
      if (blacklist == null || !blacklist.Contains("Statistics"))
        ret.Add(FetchStatistics());
      if (blacklist == null || !blacklist.Contains("Status"))
        ret.Add(FetchStatus());
      if (blacklist == null || !blacklist.Contains("StreamConnectorsSink"))
        ret.Add(FetchStreamConnectorsSink());
      if (blacklist == null || !blacklist.Contains("StreamConnectorsSource"))
        ret.Add(FetchStreamConnectorsSource());
      if (blacklist == null || !blacklist.Contains("SystemInterfaces"))
        ret.Add(FetchSystemInterfaces());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("ControlProtocol", ControlProtocol);
      ret.Add("IDAdvertised", IDAdvertised);
      ret.Add("LinkType", LinkType);
      ret.Add("MediaProtocol", MediaProtocol);
      ret.Add("SignalChannelsSink", SignalChannelsSink);
      ret.Add("SignalChannelsSource", SignalChannelsSource);
      ret.Add("Statistics", Statistics);
      ret.Add("Status", Status);
      ret.Add("StreamConnectorsSink", StreamConnectorsSink);
      ret.Add("StreamConnectorsSource", StreamConnectorsSource);
      ret.Add("SystemInterfaces", SystemInterfaces);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStreamNetworkPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaStreamNetwork" /> object. This
  /// is usually created by calling <see cref="OcaStreamNetwork.FetchProperties" />.
  /// </summary>
  public class OcaStreamNetworkProperties : OcaStreamNetworkPropertiesBase, IRemoteProperties<OcaStreamNetwork>
  {
    /// <summary>
    /// Returns the <see cref="OcaStreamNetwork" /> object this properties object represents.
    /// </summary>
    public OcaStreamNetwork GetObject() {
      return (OcaStreamNetwork)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStreamNetworkProperties(OcaStreamNetwork o) : base((ObjectBase)o) { }
  }

  /// <summary>
  /// Internal class which defines OCA properties for <see cref="OcaStreamConnector" />.
  /// This class will not be used directly, but rather it sub-class
  /// <see cref="OcaStreamConnectorProperties" />.
  /// </summary>
  public class OcaStreamConnectorPropertiesBase : OcaAgentPropertiesBase
  {
    /// <summary>
    /// ID of this class
    /// </summary>
    public static readonly new System.UInt16[] ClassID = { 1, 2, 11 };

    /// <summary>
    /// Version number of this class
    /// </summary>
    public static readonly new System.UInt16 ClassVersion = 2;

    private System.Byte[] _IDAdvertised;

    private event EventHandler<System.Byte[]> _IDAdvertisedChanged;
    private void OnIDAdvertisedChanged(System.Byte[] v) {
      _IDAdvertised = v;
      OnPropertyChanged("IDAdvertised");
      var handler = _IDAdvertisedChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when IDAdvertised changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchIDAdvertised" /> to update
    /// the value of IDAdvertised once.
    /// </remarks>
    public event EventHandler<System.Byte[]> IDAdvertisedChanged
    {
      add {
        lock (EventLock) {
          _IDAdvertisedChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _IDAdvertisedChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="IDAdvertised" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnIDAdvertisedChanged" />.
    /// </remarks>
    public async Task FetchIDAdvertised() {
      object tmp = await ((OcaStreamConnectorBase)o).TryGetIDAdvertised();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.Byte[])tmp;
      OnIDAdvertisedChanged(ret);
    }

    /// <summary>
    /// Character name or binary identifier of this connector. This ID is
    /// advertised on the network to be found by other devices' discovery
    /// processes.
    /// </summary>
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        HandleAsyncError(((OcaStreamConnectorBase)o).SetIDAdvertised(value));
      }
    }

    private System.UInt32? _OwnerNetwork;

    private event EventHandler<System.UInt32> _OwnerNetworkChanged;
    private void OnOwnerNetworkChanged(System.UInt32 v) {
      _OwnerNetwork = v;
      OnPropertyChanged("OwnerNetwork");
      var handler = _OwnerNetworkChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when OwnerNetwork changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchOwnerNetwork" /> to update
    /// the value of OwnerNetwork once.
    /// </remarks>
    public event EventHandler<System.UInt32> OwnerNetworkChanged
    {
      add {
        lock (EventLock) {
          _OwnerNetworkChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _OwnerNetworkChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="OwnerNetwork" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnOwnerNetworkChanged" />.
    /// </remarks>
    public async Task FetchOwnerNetwork() {
      object tmp = await ((OcaStreamConnectorBase)o).TryGetOwnerNetwork();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (System.UInt32)tmp;
      OnOwnerNetworkChanged(ret);
    }

    /// <summary>
    /// Object number of stream network object (OcaStreamNetwork or one of its
    /// subclasses) to which this connector belongs. In reconfigurable
    /// devices, a controller that creates an
    /// <see cref="DeusO.AES70.Controller.OcaStreamConnector" /> object must
    /// store the appropriate stream network object number into this property.
    /// It is assumed that, upon receiving a value into its Owner property,
    /// the terminus object will by internal means register itself with the
    /// identified stream network.
    /// </summary>
    public System.UInt32? OwnerNetwork {
      get {
        return _OwnerNetwork;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaStreamConnectorBase)o).SetOwnerNetwork(value.Value));
      }
    }

    private Dictionary<System.UInt16, System.UInt32> _Pins;

    private event EventHandler<Dictionary<System.UInt16, System.UInt32>> _PinsChanged;
    private void OnPinsChanged(Dictionary<System.UInt16, System.UInt32> v) {
      _Pins = v;
      OnPropertyChanged("Pins");
      var handler = _PinsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Pins changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchPins" /> to update
    /// the value of Pins once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt16, System.UInt32>> PinsChanged
    {
      add {
        lock (EventLock) {
          _PinsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PinsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Pins" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnPinsChanged" />.
    /// </remarks>
    public async Task FetchPins() {
      object tmp = await ((OcaStreamConnectorBase)o).TryGetPins();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt16, System.UInt32>)tmp;
      OnPinsChanged(ret);
    }

    /// <summary>
    /// The map of connector pin indexes to
    /// OcaNetworkSignalChannel[Source|Sink] objects collected by this
    /// connector. The pin indexes are fixed indexes 1 to n, where n is the
    /// number of channels the connector accommodates (determined when the
    /// connector is created). If a certain pin in the connector is currently
    /// not attached the OcaONo of that index is 0.
    /// </summary>
    public Dictionary<System.UInt16, System.UInt32> Pins {
      get {
        return _Pins;
      }
    }

    private OcaNetworkMediaSourceOrSink? _SourceOrSink;

    private event EventHandler<OcaNetworkMediaSourceOrSink> _SourceOrSinkChanged;
    private void OnSourceOrSinkChanged(OcaNetworkMediaSourceOrSink v) {
      _SourceOrSink = v;
      OnPropertyChanged("SourceOrSink");
      var handler = _SourceOrSinkChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when SourceOrSink changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchSourceOrSink" /> to update
    /// the value of SourceOrSink once.
    /// </remarks>
    public event EventHandler<OcaNetworkMediaSourceOrSink> SourceOrSinkChanged
    {
      add {
        lock (EventLock) {
          _SourceOrSinkChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _SourceOrSinkChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="SourceOrSink" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnSourceOrSinkChanged" />.
    /// </remarks>
    public async Task FetchSourceOrSink() {
      object tmp = await ((OcaStreamConnectorBase)o).TryGetSourceOrSink();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaNetworkMediaSourceOrSink)tmp;
      OnSourceOrSinkChanged(ret);
    }

    /// <summary>
    /// Specifies whether this connector is for output (source) or input
    /// (sink) signal channels.
    /// </summary>
    public OcaNetworkMediaSourceOrSink? SourceOrSink {
      get {
        return _SourceOrSink;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        HandleAsyncError(((OcaStreamConnectorBase)o).SetSourceOrSink(value.Value));
      }
    }

    private OcaStreamConnectorStatus? _Status;

    private event EventHandler<OcaStreamConnectorStatus> _StatusChanged;
    private void OnStatusChanged(OcaStreamConnectorStatus v) {
      _Status = v;
      OnPropertyChanged("Status");
      var handler = _StatusChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Status changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStatus" /> to update
    /// the value of Status once.
    /// </remarks>
    public event EventHandler<OcaStreamConnectorStatus> StatusChanged
    {
      add {
        lock (EventLock) {
          _StatusChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StatusChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Status" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStatusChanged" />.
    /// </remarks>
    public async Task FetchStatus() {
      object tmp = await ((OcaStreamConnectorBase)o).TryGetStatus();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (OcaStreamConnectorStatus)tmp;
      OnStatusChanged(ret);
    }

    /// <summary>
    /// Status of this terminus.
    /// </summary>
    public OcaStreamConnectorStatus? Status {
      get {
        return _Status;
      }
    }

    private Dictionary<System.UInt16, OcaStream> _Streams;

    private event EventHandler<Dictionary<System.UInt16, OcaStream>> _StreamsChanged;
    private void OnStreamsChanged(Dictionary<System.UInt16, OcaStream> v) {
      _Streams = v;
      OnPropertyChanged("Streams");
      var handler = _StreamsChanged;

      if (handler != null)
        handler(this, v);
    }

    /// <summary>
    /// Property specific event which is raised when Streams changes.
    /// </summary>
    /// <remarks>
    /// Adding an event handler here will automatically subscribe to property
    /// changes in the remote device. Use <see cref="FetchStreams" /> to update
    /// the value of Streams once.
    /// </remarks>
    public event EventHandler<Dictionary<System.UInt16, OcaStream>> StreamsChanged
    {
      add {
        lock (EventLock) {
          _StreamsChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _StreamsChanged -= value;
        }
        UnregisterPropertyChanged();
      }
    }

    /// <summary>
    /// Fetches <see cref="Streams" /> from the remote device.
    /// </summary>
    /// <remarks>
    /// This method will raise <see cref="OnStreamsChanged" />.
    /// </remarks>
    public async Task FetchStreams() {
      object tmp = await ((OcaStreamConnectorBase)o).TryGetStreams();

      if (tmp is OcaStatus)
      {
        OcaStatus status = (OcaStatus)tmp;
        if (status == OcaStatus.NotImplemented) return;

        throw new CommandError(status);
      }

      var ret = (Dictionary<System.UInt16, OcaStream>)tmp;
      OnStreamsChanged(ret);
    }

    /// <summary>
    /// The list of <see cref="DeusO.AES70.OcaStream" /> data objects
    /// contained in (i.e. connected to) this connector.
    /// </summary>
    public Dictionary<System.UInt16, OcaStream> Streams {
      get {
        return _Streams;
      }
    }


    /// <summary>
    /// Internal method used to handle incoming <c>PropertyChangedEvents</c>.
    /// </summary>
    protected override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }

      ushort index = ID.PropertyIndex;

      if (index == 2) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnIDAdvertisedChanged(tmp);
        }

        return;
      }

      if (index == 1) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnOwnerNetworkChanged(tmp);
        }

        return;
      }

      if (index == 5) {
        Dictionary<System.UInt16, System.UInt32> tmp;
        OCP1.DecoderMap<System.UInt16, System.UInt32>(OCP1.DecodeUInt16, OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnPinsChanged(tmp);
        }

        return;
      }

      if (index == 3) {
        OcaNetworkMediaSourceOrSink tmp;
        EncodersOcaNetworkMediaSourceOrSink.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnSourceOrSinkChanged(tmp);
        }

        return;
      }

      if (index == 6) {
        OcaStreamConnectorStatus tmp;
        EncodersOcaStreamConnectorStatus.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStatusChanged(tmp);
        }

        return;
      }

      if (index == 4) {
        Dictionary<System.UInt16, OcaStream> tmp;
        OCP1.DecoderMap<System.UInt16, OcaStream>(OCP1.DecodeUInt16, OcaStream.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          OnStreamsChanged(tmp);
        }

        return;
      }

    }

    /// <summary>
    /// Fetch all properties, i.e. <see cref="IDAdvertised" />, <see cref="OwnerNetwork" />, <see cref="Pins" />, <see cref="SourceOrSink" />, <see cref="Status" />, <see cref="Streams" />
    /// and those defined in the base class.
    /// </summary>
    public override List<Task> FetchAllProperties(HashSet<string> blacklist = null) {
      List<Task> ret = base.FetchAllProperties(blacklist);

      if (blacklist == null || !blacklist.Contains("IDAdvertised"))
        ret.Add(FetchIDAdvertised());
      if (blacklist == null || !blacklist.Contains("OwnerNetwork"))
        ret.Add(FetchOwnerNetwork());
      if (blacklist == null || !blacklist.Contains("Pins"))
        ret.Add(FetchPins());
      if (blacklist == null || !blacklist.Contains("SourceOrSink"))
        ret.Add(FetchSourceOrSink());
      if (blacklist == null || !blacklist.Contains("Status"))
        ret.Add(FetchStatus());
      if (blacklist == null || !blacklist.Contains("Streams"))
        ret.Add(FetchStreams());

      return ret;
    }

    /// <summary>
    /// Returns a dictionary containing all OCA properties and their values.
    /// Properties for which the remote device does not implement the corresponding
    /// getter are set to null.
    /// </summary>
    public override Dictionary<string,object> GetAllOcaPropertyValues() {
      Dictionary<string,object> ret = base.GetAllOcaPropertyValues();

      ret.Add("IDAdvertised", IDAdvertised);
      ret.Add("OwnerNetwork", OwnerNetwork);
      ret.Add("Pins", Pins);
      ret.Add("SourceOrSink", SourceOrSink);
      ret.Add("Status", Status);
      ret.Add("Streams", Streams);

      return ret;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStreamConnectorPropertiesBase(ObjectBase o) : base(o) { }
  }

  /// <summary>
  /// The properties class which represents a remote <see cref="OcaStreamConnector" /> object. This
  /// is usually created by calling <see cref="OcaStreamConnector.FetchProperties" />.
  /// </summary>
  public class OcaStreamConnectorProperties : OcaStreamConnectorPropertiesBase, IRemoteProperties<OcaStreamConnector>
  {
    /// <summary>
    /// Returns the <see cref="OcaStreamConnector" /> object this properties object represents.
    /// </summary>
    public OcaStreamConnector GetObject() {
      return (OcaStreamConnector)o;
    }

    /// <summary>
    /// Creates a Properties object for the given remote object.
    /// </summary>
    public OcaStreamConnectorProperties(OcaStreamConnector o) : base((ObjectBase)o) { }
  }

}