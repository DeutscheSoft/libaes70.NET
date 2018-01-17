/*
 * This file has been generated. Please do not modify
 * it directly.
 *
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
  public class ObjectBase : INotifyPropertyChanged {
    public uint ObjectNumber;
    public Device device;
  
    public ObjectBase(Device device, uint ObjectNumber) {
      this.device = device;
      this.ObjectNumber = ObjectNumber;
    }
  
    public virtual string GetOcaPropertyName(OcaPropertyID id) {
      return null;
    }
  
    /// When using property setters to change a OCA properties the setter will
    /// return immediately. If the corresponding asynchronous task generates
    /// an exception, it will be emitted by this event.
    public event EventHandler<Exception> AsyncError;
  
    protected void OnAsyncError(Exception e) {
      var handler = AsyncError;
      if (handler != null) handler(this, e);
    }
  
    private static void OcaPropertyChangedHandler(object sender, Tuple<OcaPropertyID, System.Byte[], OcaPropertyChangeType> data) {
      // Warn here?
      (sender as ObjectBase).SynchronizeAllPropertiesHandler(data.Item1, data.Item2, data.Item3);
    }
  
    public virtual void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
  
    }
  
    public virtual List<Task> FetchAllProperties() {
      return new List<Task>();
    }
  
    public virtual List<Task> SynchronizeAllProperties() {
      if (this is OcaRoot) {
        ((OcaRoot)this).OcaPropertyChanged += OcaPropertyChangedHandler;
      }
      return FetchAllProperties();
    }
  
    public event PropertyChangedEventHandler PropertyChanged;
  
    protected void OnPropertyChanged(string propertyName = null) {
      PropertyChangedEventHandler handler = PropertyChanged;
      if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
    }
  }
  
  public delegate ObjectBase FactoryFunc(ushort[] ClassID, Device device, uint ObjectNumber);
  /// The abstract root class of which all OCA classes derive. It offers
  /// basic OCA functionality such as locking an object and generalized data
  /// access.
  public class OcaRoot : ObjectBase
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property will be
    /// overridden by each descendant class, in order to specify that class's
    /// ClassID.
    public static readonly System.UInt16[] ClassID = { 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property will be
    /// overridden by each descendant class, in order to specify that class's
    /// ClassVersion.
    public static readonly System.UInt16 ClassVersion = 2;
  
    private System.Boolean? _Lockable;
  
    public async Task FetchLockable() {
      try {
        var tmp = await GetLockable();
  
        _Lockable = tmp;
        OnPropertyChanged("Lockable");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that indicates whether the object is lockable or
    /// non-lockable. The property value must be set during construction of
    /// the object.
    public System.Boolean? Lockable {
      get {
        return _Lockable;
      }
    }
  
    private System.String _Role;
  
    public async Task FetchRole() {
      try {
        var tmp = await GetRole();
  
        _Role = tmp;
        OnPropertyChanged("Role");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only text property that describes object's role in the device.
    /// Particularly useful for workers, e.g. "Input 1 Gain".
    public System.String Role {
      get {
        return _Role;
      }
    }
  
  
  
    public OcaRoot(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the class identification, a structure that contains the ClassID
    /// and ClassVersion. The return value indicates whether the property was
    /// successfully retrieved.
    public async Task<OcaClassIdentification> GetClassIdentification()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(1, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaClassIdentification ClassIdentification;
      OcaClassIdentification.OCP1Decode(response.parameters.data, 0, out ClassIdentification);
      return ClassIdentification;
    }
    
    /// Gets the value of the Lockable property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetLockable()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(1, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean lockable;
      OCP1.DecodeBoolean(response.parameters.data, 0, out lockable);
      return lockable;
    }
    
    /// Locks the object totally, so that it can only be accessed for reading
    /// or writing by the lockholder. If the device is read-only locked (by a
    /// prior call to LockReadonly()) when Lock() is called by the same
    /// lockholder, the lock state is upgraded to total. If the call is from a
    /// session other than the lockholder's, the call fails. The return value
    /// indicates whether the operation succeeded.
    public async Task Lock()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(1, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Unlocks the object so that it can be freely accessed again. This
    /// method can only succeed if it is called by the lockholder. The return
    /// value indicates whether the operation succeeded.
    public async Task Unlock()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(1, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns value of Role property. The return value indicates whether the
    /// operation succeeded.
    public async Task<System.String> GetRole()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(1, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Role;
      OCP1.DecodeString(response.parameters.data, 0, out Role);
      return Role;
    }
    
    /// Locks the object so that its objects only be modified by the
    /// lockholder, but others can still retrieve property values. If the
    /// device is locked (by a prior call to Lock() or LockReadonly()) when
    /// LockReadonly() is called by the same lockholder, the lock state is set
    /// to read-only. If the call is from a session other than the
    /// lockholder's, the call fails. The return value indicates whether the
    /// operation succeeded.
    public async Task LockReadonly()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(1, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    private readonly object OcaPropertyChangedLock = new object();
    private event EventHandler<Tuple<OcaPropertyID, System.Byte[], OcaPropertyChangeType>> _OcaPropertyChanged;
    
    private void _OcaPropertyChangedHandler(object sender, Parameters p) {
      var handler = _OcaPropertyChanged;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      OcaPropertyID PropertyID;
      System.Byte[] PropertyValue;
      OcaPropertyChangeType ChangeType;
      pos = OcaPropertyID.OCP1Decode(p.data, pos, out PropertyID);
      int len = p.data.Length - (int)pos - 1;
      PropertyValue = new byte[len];
      Buffer.BlockCopy(p.data, (int)pos, PropertyValue, 0, len);
      pos += (uint)len;
      pos = OCP1.DecoderEnum8<OcaPropertyChangeType>(p.data, pos, out ChangeType);
    
      handler(this, new Tuple<OcaPropertyID, System.Byte[], OcaPropertyChangeType>(PropertyID, PropertyValue, ChangeType));
    }
    
    /// General event that is emitted when a property changes. In each setter
    /// method (of derived classes) this event must be raised with the proper
    /// derived event data structure.
    public event EventHandler<Tuple<OcaPropertyID, System.Byte[], OcaPropertyChangeType>> OcaPropertyChanged
    {
      add {
        lock (OcaPropertyChangedLock) {
          if (_OcaPropertyChanged == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(1, 1)), this._OcaPropertyChangedHandler);
          }
          _OcaPropertyChanged += value;
        }
      }
      remove {
        lock (OcaPropertyChangedLock) {
          _OcaPropertyChanged -= value;
          if (_OcaPropertyChanged == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(1, 1)), this._OcaPropertyChangedHandler);
          }
        }
      }
    }
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 1) return null;
      if (id.DefLevel < 1) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ClassID";
      if (id.PropertyIndex == 2)
        return "ClassVersion";
      if (id.PropertyIndex == 3)
        return "ObjectNumber";
      if (id.PropertyIndex == 4)
        return "Lockable";
      if (id.PropertyIndex == 5)
        return "Role";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Lockable = tmp;
          OnPropertyChanged("Lockable");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Role = tmp;
          OnPropertyChanged("Role");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchLockable());
      ret.Add(FetchRole());
  
      return ret;
    }
  
  }
  
  /// Abstract base class for classes that represent the device's
  /// application and support functions.
  public class OcaWorker : OcaRoot
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Boolean? _Enabled;
  
    public async Task FetchEnabled() {
      try {
        var tmp = await GetEnabled();
  
        _Enabled = tmp;
        OnPropertyChanged("Enabled");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read/write property that indicates whether the worker object is
    /// enabled in the device. If an object is disabled it cannot be used by
    /// the application. Note that the behavior of a disabled object depends
    /// on the object itself (e.g. a disabled chime generator is silent, a
    /// disabled equalizer is flat, etc.).
    public System.Boolean? Enabled {
      get {
        return _Enabled;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetEnabled(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaPort[] _Ports;
  
    public async Task FetchPorts() {
      try {
        var tmp = await GetPorts();
  
        _Ports = tmp;
        OnPropertyChanged("Ports");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The list of (input and output) OCA ports the worker object has. Note
    /// that a worker object can have no ports (in which case the list is
    /// empty).
    public OcaPort[] Ports {
      get {
        return _Ports;
      }
    }
  
    private System.String _Label;
  
    public async Task FetchLabel() {
      try {
        var tmp = await GetLabel();
  
        _Label = tmp;
        OnPropertyChanged("Label");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Specific label of the worker. Can be used to provide human readable
    /// information about the worker. The label can be get and set over the
    /// network.
    public System.String Label {
      get {
        return _Label;
      }
      set {
        SetLabel(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _Owner;
  
    public async Task FetchOwner() {
      try {
        var tmp = await GetOwner();
  
        _Owner = tmp;
        OnPropertyChanged("Owner");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object number of block that contains this worker.
    public System.UInt32? Owner {
      get {
        return _Owner;
      }
    }
  
    private System.Single? _Latency;
  
    public async Task FetchLatency() {
      try {
        var tmp = await GetLatency();
  
        _Latency = tmp;
        OnPropertyChanged("Latency");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Processing latency of this object. Optional. Readonly or readwrite,
    /// depending on implementation.
    public System.Single? Latency {
      get {
        return _Latency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetLatency(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaWorker(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Enabled property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetEnabled()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean enabled;
      OCP1.DecodeBoolean(response.parameters.data, 0, out enabled);
      return enabled;
    }
    
    /// Sets the value of the Enabled property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetEnabled(System.Boolean enabled)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, enabled);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Adds an input or output port.. The return value indicates whether the
    /// port was successfully added.
    public async Task<OcaPortID> AddPort(System.String Label, OcaPortMode Mode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Label);
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Label);
        pos = OCP1.EncoderEnum8<OcaPortMode>(buffer, pos, Mode);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPortID ID;
      OcaPortID.OCP1Decode(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Deletes an input or output port.. The return value indicates whether
    /// the port was successfully deleted.
    public async Task DeletePort(OcaPortID ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 3;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaPortID>()(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of ports owned by the Worker object. The return value
    /// indicates whether the list was successfully retrieved.
    public async Task<OcaPort[]> GetPorts()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPort[] OcaPorts;
      OCP1.DecoderArray<OcaPort>(OcaPort.OCP1Decode)(response.parameters.data, 0, out OcaPorts);
      return OcaPorts;
    }
    
    /// Gets the name of the designated port. The return value indicates
    /// whether the name was successfully retrieved.
    public async Task<System.String> GetPortName(OcaPortID PortID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 3;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaPortID>()(buffer, pos, PortID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Name;
      OCP1.DecodeString(response.parameters.data, 0, out Name);
      return Name;
    }
    
    /// Sets the name of the designated port. The return value indicates
    /// whether the name was successfully set.
    public async Task SetPortName(OcaPortID PortID, System.String Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 3;
        bytes += OCP1.EncodedLengthString(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaPortID>()(buffer, pos, PortID);
        pos = OCP1.EncodeString(buffer, pos, Name);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Label property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.String> GetLabel()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String label;
      OCP1.DecodeString(response.parameters.data, 0, out label);
      return label;
    }
    
    /// Sets the value of the Label property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetLabel(System.String label)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(label);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, label);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Owner property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.UInt32> GetOwner()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 owner;
      OCP1.DecodeUInt32(response.parameters.data, 0, out owner);
      return owner;
    }
    
    /// Gets the value of the Latency property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Single> GetLatency()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Single latency;
      OCP1.DecodeSingle(response.parameters.data, 0, out latency);
      return latency;
    }
    
    /// Sets the value of the Latency property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetLatency(System.Single latency)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, latency);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns path from the given object down to root. The return value
    /// indicates whether the operation succeeded. Added in version 2.
    public async Task<Arguments<System.String[], System.UInt32[]>> GetPath()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.String[] NamePath = default(System.String[]);
        System.UInt32[] ONoPath = default(System.UInt32[]);
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OCP1.DecoderArray<System.String>(OCP1.DecodeString)(p.data, pos, out NamePath);
          if (count == 1) break;
          pos = OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(p.data, pos, out ONoPath);
        } while (false);
    
        return new Arguments<System.String[], System.UInt32[]>(count, NamePath, ONoPath);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 2) return null;
      if (id.DefLevel < 2) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Enabled";
      if (id.PropertyIndex == 2)
        return "Ports";
      if (id.PropertyIndex == 3)
        return "Label";
      if (id.PropertyIndex == 4)
        return "Owner";
      if (id.PropertyIndex == 5)
        return "Latency";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Enabled = tmp;
          OnPropertyChanged("Enabled");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaPort[] tmp;
        OCP1.DecoderArray<OcaPort>(OcaPort.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Ports = tmp;
          OnPropertyChanged("Ports");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Label = tmp;
          OnPropertyChanged("Label");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Owner = tmp;
          OnPropertyChanged("Owner");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Latency = tmp;
          OnPropertyChanged("Latency");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchEnabled());
      ret.Add(FetchPorts());
      ret.Add(FetchLabel());
      ret.Add(FetchOwner());
      ret.Add(FetchLatency());
  
      return ret;
    }
  
  }
  
  /// Abstract base class for all actuators (i.e. devices that affect the
  /// routing and/or content of the audio signal, or provide ancillary
  /// functions such as power).
  public class OcaActuator : OcaWorker
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// Signal mute.
  public class OcaMute : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaMuteState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Current state of the mute.
    public OcaMuteState State {
      get {
        return _State;
      }
      set {
        SetState(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaMute(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the current mute state. The return value indicates whether the
    /// state was successfully retrieved.
    public async Task<OcaMuteState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMuteState state;
      OCP1.DecoderEnum8<OcaMuteState>(response.parameters.data, 0, out state);
      return state;
    }
    
    /// Sets the mute state (i.e. value of the State property). The return
    /// value indicates whether the state was successfully set.
    public async Task SetState(OcaMuteState state)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaMuteState>(buffer, pos, state);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaMuteState tmp;
        OCP1.DecoderEnum8<OcaMuteState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchState());
  
      return ret;
    }
  
  }
  
  /// Signal inverter
  public class OcaPolarity : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 3 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaPolarityState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Current state of the inverter - {noninverted, inverted].
    public OcaPolarityState State {
      get {
        return _State;
      }
      set {
        SetState(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaPolarity(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the current inverter state. The return value indicates whether
    /// the state was successfully retrieved.
    public async Task<OcaPolarityState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPolarityState state;
      OCP1.DecoderEnum8<OcaPolarityState>(response.parameters.data, 0, out state);
      return state;
    }
    
    /// Sets the inversion state (i.e. value of the State property). The
    /// return value indicates whether the state was successfully set.
    public async Task SetState(OcaPolarityState state)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaPolarityState>(buffer, pos, state);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaPolarityState tmp;
        OCP1.DecoderEnum8<OcaPolarityState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchState());
  
      return ret;
    }
  
  }
  
  /// (n)-position single-pole switch.
  public class OcaSwitch : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 4 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt16? _Position;
    public System.UInt16? MinPosition;
    public System.UInt16? MaxPosition;
  
    public async Task FetchPosition() {
      try {
        var tmp = await GetPosition();
  
        _Position = tmp.Item1;
        if (tmp.Count > 1)
          MinPosition = tmp.Item2;
        if (tmp.Count > 2)
          MaxPosition = tmp.Item3;
        OnPropertyChanged("Position");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The current position of the switch. Positions shall be numbered from 1
    /// to n.
    public System.UInt16? Position {
      get {
        return _Position;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetPosition(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.String[] _PositionNames;
  
    public async Task FetchPositionNames() {
      try {
        var tmp = await GetPositionNames();
  
        _PositionNames = tmp;
        OnPropertyChanged("PositionNames");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Vector of switch position names. Supplied by controller.
    public System.String[] PositionNames {
      get {
        return _PositionNames;
      }
    }
  
  
  
  
    public OcaSwitch(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Position property and, optionally, its
    /// implementation min and max. The return value indicates whether the
    /// data was successfully retrieved.
    public async Task<Arguments<System.UInt16, System.UInt16, System.UInt16>> GetPosition()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt16 position = default(System.UInt16);
        System.UInt16 minPosition = default(System.UInt16);
        System.UInt16 maxPosition = default(System.UInt16);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out position);
          if (count == 1) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out minPosition);
          if (count == 2) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out maxPosition);
        } while (false);
    
        return new Arguments<System.UInt16, System.UInt16, System.UInt16>(count, position, minPosition, maxPosition);
      }
    }
    
    /// Sets the value of the Position property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetPosition(System.UInt16 position)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, position);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the name assigned to a given switch position. The return value
    /// indicates whether the name was successfully retrieved.
    public async Task<System.String> GetPositionName(System.UInt16 Index)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Name;
      OCP1.DecodeString(response.parameters.data, 0, out Name);
      return Name;
    }
    
    /// Assigns a name to a given switch position. The return value indicates
    /// whether the name was successfully assigned.
    public async Task SetPositionName(System.UInt16 Index, System.String Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += OCP1.EncodedLengthString(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
        pos = OCP1.EncodeString(buffer, pos, Name);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets list of names assigned to the switch's positions. The return
    /// value indicates whether the names were successfully retrieved.
    public async Task<System.String[]> GetPositionNames()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String[] Names;
      OCP1.DecoderArray<System.String>(OCP1.DecodeString)(response.parameters.data, 0, out Names);
      return Names;
    }
    
    /// Assigns names to the switch's positions. The return value indicates
    /// whether the names were successfully assigned.
    public async Task SetPositionNames(System.String[] Names)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthArray<System.String>(OCP1.EncodedLengthString)(Names);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.String>(OCP1.EncodeString)(buffer, pos, Names);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the Enabled flag assigned to a given switch position. The return
    /// value indicates whether the flag was successfully retrieved.
    public async Task<System.Boolean> GetPositionEnabled(System.UInt16 Index)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean enabled;
      OCP1.DecodeBoolean(response.parameters.data, 0, out enabled);
      return enabled;
    }
    
    /// Sets the Enabled flag assigned to a given switch position. The return
    /// value indicates whether the flag was successfully set.
    public async Task SetPositionEnabled(System.UInt16 Index, System.Boolean enabled)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
        pos = OCP1.EncodeBoolean(buffer, pos, enabled);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets list of Enabled flags assigned to the switch's positions. The
    /// return value indicates whether the flags were successfully retrieved.
    public async Task<System.Boolean[]> GetPositionEnableds()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean[] enableds;
      OCP1.DecoderArray<System.Boolean>(OCP1.DecodeBoolean)(response.parameters.data, 0, out enableds);
      return enableds;
    }
    
    /// Sets list of Enabled flags for the switch's positions. The return
    /// value indicates whether the flags were successfully set.
    public async Task SetPositionEnableds(System.Boolean[] enableds)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)enableds.Length * 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.Boolean>(OCP1.EncodeBoolean)(buffer, pos, enableds);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Position";
      if (id.PropertyIndex == 2)
        return "PositionNames";
      if (id.PropertyIndex == 3)
        return "PositionEnable";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Position = tmp;
          OnPropertyChanged("Position");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinPosition = tmp;
          OnPropertyChanged("MinPosition");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxPosition = tmp;
          OnPropertyChanged("MaxPosition");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.String[] tmp;
        OCP1.DecoderArray<System.String>(OCP1.DecodeString)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _PositionNames = tmp;
          OnPropertyChanged("PositionNames");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchPosition());
      ret.Add(FetchPositionNames());
  
      return ret;
    }
  
  }
  
  /// Gain (or attenuation) element.
  public class OcaGain : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 5 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Gain;
    public System.Single? MinGain;
    public System.Single? MaxGain;
  
    public async Task FetchGain() {
      try {
        var tmp = await GetGain();
  
        _Gain = tmp.Item1;
        if (tmp.Count > 1)
          MinGain = tmp.Item2;
        if (tmp.Count > 2)
          MaxGain = tmp.Item3;
        OnPropertyChanged("Gain");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Gain in dB.
    public System.Single? Gain {
      get {
        return _Gain;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetGain(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaGain(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Gain property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetGain()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Gain = default(System.Single);
        System.Single minGain = default(System.Single);
        System.Single maxGain = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Gain);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minGain);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxGain);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Gain, minGain, maxGain);
      }
    }
    
    /// Sets the value of the Gain property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetGain(System.Single Gain)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Gain);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Gain";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Gain = tmp;
          OnPropertyChanged("Gain");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinGain = tmp;
          OnPropertyChanged("MinGain");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxGain = tmp;
          OnPropertyChanged("MaxGain");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchGain());
  
      return ret;
    }
  
  }
  
  /// Pan or Balance control.
  public class OcaPanBalance : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 6 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Position;
    public System.Single? MinPosition;
    public System.Single? MaxPosition;
  
    public async Task FetchPosition() {
      try {
        var tmp = await GetPosition();
  
        _Position = tmp.Item1;
        if (tmp.Count > 1)
          MinPosition = tmp.Item2;
        if (tmp.Count > 2)
          MaxPosition = tmp.Item3;
        OnPropertyChanged("Position");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Pan position. Range = -1.0 to +1.0. -1.0 is 100% left, +1.0 is 100%
    /// right.
    public System.Single? Position {
      get {
        return _Position;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetPosition(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _MidpointGain;
    public System.Single? MinMidpointGain;
    public System.Single? MaxMidpointGain;
  
    public async Task FetchMidpointGain() {
      try {
        var tmp = await GetMidpointGain();
  
        _MidpointGain = tmp.Item1;
        if (tmp.Count > 1)
          MinMidpointGain = tmp.Item2;
        if (tmp.Count > 2)
          MaxMidpointGain = tmp.Item3;
        OnPropertyChanged("MidpointGain");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Midpoint gain. Normally, max=0dB, min=-6dB. May be readonly for
    /// pan/balance objects with fixed midpoint gains.
    public System.Single? MidpointGain {
      get {
        return _MidpointGain;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetMidpointGain(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaPanBalance(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Position property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetPosition()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Position = default(System.Single);
        System.Single minPosition = default(System.Single);
        System.Single maxPosition = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Position);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minPosition);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxPosition);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Position, minPosition, maxPosition);
      }
    }
    
    /// Sets the value of the Position property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetPosition(System.Single Position)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Position);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value and limits of the MidpointGain property. The return
    /// value indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetMidpointGain()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Gain = default(System.Single);
        System.Single minGain = default(System.Single);
        System.Single maxGain = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Gain);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minGain);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxGain);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Gain, minGain, maxGain);
      }
    }
    
    /// Sets the value of the MidpointGain property. The return value
    /// indicates whether the property was successfully set.
    public async Task SetMidpointGain(System.Single Gain)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Gain);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Position";
      if (id.PropertyIndex == 2)
        return "MidpointGain";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Position = tmp;
          OnPropertyChanged("Position");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinPosition = tmp;
          OnPropertyChanged("MinPosition");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxPosition = tmp;
          OnPropertyChanged("MaxPosition");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MidpointGain = tmp;
          OnPropertyChanged("MidpointGain");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinMidpointGain = tmp;
          OnPropertyChanged("MinMidpointGain");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxMidpointGain = tmp;
          OnPropertyChanged("MaxMidpointGain");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchPosition());
      ret.Add(FetchMidpointGain());
  
      return ret;
    }
  
  }
  
  /// Signal delay - basic version.
  public class OcaDelay : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 7 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _DelayTime;
    public System.Single? MinDelayTime;
    public System.Single? MaxDelayTime;
  
    public async Task FetchDelayTime() {
      try {
        var tmp = await GetDelayTime();
  
        _DelayTime = tmp.Item1;
        if (tmp.Count > 1)
          MinDelayTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxDelayTime = tmp.Item3;
        OnPropertyChanged("DelayTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Delay in seconds.
    public System.Single? DelayTime {
      get {
        return _DelayTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDelayTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaDelay(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the DelayTime property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDelayTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Time = default(System.Single);
        System.Single minTime = default(System.Single);
        System.Single maxTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Time);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Time, minTime, maxTime);
      }
    }
    
    /// Sets the value of the DelayTime property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetDelayTime(System.Single delayTime)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, delayTime);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "DelayTime";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _DelayTime = tmp;
          OnPropertyChanged("DelayTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDelayTime = tmp;
          OnPropertyChanged("MinDelayTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDelayTime = tmp;
          OnPropertyChanged("MaxDelayTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchDelayTime());
  
      return ret;
    }
  
  }
  
  /// Signal delay - extended version. Allows setting delay value in various
  /// units. Note that the inherited property 04p01 DelayTime is also
  /// supported by this class and reflects actual achieved delay in seconds.
  public class OcaDelayExtended : OcaDelay
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 7, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaDelayValue _DelayValue;
    public OcaDelayValue MinDelayValue;
    public OcaDelayValue MaxDelayValue;
  
    public async Task FetchDelayValue() {
      try {
        var tmp = await GetDelayValue();
  
        _DelayValue = tmp.Item1;
        if (tmp.Count > 1)
          MinDelayValue = tmp.Item2;
        if (tmp.Count > 2)
          MaxDelayValue = tmp.Item3;
        OnPropertyChanged("DelayValue");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Delay value.
    public OcaDelayValue DelayValue {
      get {
        return _DelayValue;
      }
      set {
        SetDelayValue(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaDelayExtended(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the DelayValue property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<OcaDelayValue, OcaDelayValue, OcaDelayValue>> GetDelayValue()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        OcaDelayValue Value = default(OcaDelayValue);
        OcaDelayValue minValue = default(OcaDelayValue);
        OcaDelayValue maxValue = default(OcaDelayValue);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OcaDelayValue.OCP1Decode(p.data, pos, out Value);
          if (count == 1) break;
          pos = OcaDelayValue.OCP1Decode(p.data, pos, out minValue);
          if (count == 2) break;
          pos = OcaDelayValue.OCP1Decode(p.data, pos, out maxValue);
        } while (false);
    
        return new Arguments<OcaDelayValue, OcaDelayValue, OcaDelayValue>(count, Value, minValue, maxValue);
      }
    }
    
    /// Sets the value of the DelayValue property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetDelayValue(OcaDelayValue Value)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 5;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaDelayValue>()(buffer, pos, Value);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Return current delay setting, converted to given units. The return
    /// value indicates whether the method has succeeded.
    public async Task<OcaDelayValue> GetDelayValueConverted(OcaDelayUnit UoM)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaDelayUnit>(buffer, pos, UoM);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaDelayValue Value;
      OcaDelayValue.OCP1Decode(response.parameters.data, 0, out Value);
      return Value;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "DelayValue";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _DelayValue = tmp;
          OnPropertyChanged("DelayValue");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDelayValue = tmp;
          OnPropertyChanged("MinDelayValue");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDelayValue = tmp;
          OnPropertyChanged("MaxDelayValue");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchDelayValue());
  
      return ret;
    }
  
  }
  
  /// Simple frequency actuator.
  public class OcaFrequencyActuator : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 8 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Frequency;
    public System.Single? MinFrequency;
    public System.Single? MaxFrequency;
  
    public async Task FetchFrequency() {
      try {
        var tmp = await GetFrequency();
  
        _Frequency = tmp.Item1;
        if (tmp.Count > 1)
          MinFrequency = tmp.Item2;
        if (tmp.Count > 2)
          MaxFrequency = tmp.Item3;
        OnPropertyChanged("Frequency");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Frequency in Hertz.
    public System.Single? Frequency {
      get {
        return _Frequency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetFrequency(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaFrequencyActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Frequency property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetFrequency()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Frequency = default(System.Single);
        System.Single minFrequency = default(System.Single);
        System.Single maxFrequency = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Frequency);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minFrequency);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxFrequency);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Frequency, minFrequency, maxFrequency);
      }
    }
    
    /// Sets the value of the Frequency property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetFrequency(System.Single Frequency)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Frequency);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Frequency";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Frequency = tmp;
          OnPropertyChanged("Frequency");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinFrequency = tmp;
          OnPropertyChanged("MinFrequency");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxFrequency = tmp;
          OnPropertyChanged("MaxFrequency");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchFrequency());
  
      return ret;
    }
  
  }
  
  /// A classical analog-style filter - highpass, lowpass, bandpass, etc.,
  /// with shape characteristics such as Butterworth, Chebyshev, Bessel, and
  /// Linkwitz-Riley. Frequently used in loudspeaker crossover networks.
  public class OcaFilterClassical : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 9 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Frequency;
    public System.Single? MinFrequency;
    public System.Single? MaxFrequency;
  
    public async Task FetchFrequency() {
      try {
        var tmp = await GetFrequency();
  
        _Frequency = tmp.Item1;
        if (tmp.Count > 1)
          MinFrequency = tmp.Item2;
        if (tmp.Count > 2)
          MaxFrequency = tmp.Item3;
        OnPropertyChanged("Frequency");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The frequency of the filter.
    public System.Single? Frequency {
      get {
        return _Frequency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetFrequency(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaFilterPassband _Passband;
  
    public async Task FetchPassband() {
      try {
        var tmp = await GetPassband();
  
        _Passband = tmp;
        OnPropertyChanged("Passband");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Lowpass, highpass, bandpass, bandreject
    public OcaFilterPassband Passband {
      get {
        return _Passband;
      }
      set {
        SetPassband(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaClassicalFilterShape _Shape;
  
    public async Task FetchShape() {
      try {
        var tmp = await GetShape();
  
        _Shape = tmp;
        OnPropertyChanged("Shape");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Shape family - Butterworth, Bessell, etc.
    public OcaClassicalFilterShape Shape {
      get {
        return _Shape;
      }
      set {
        SetShape(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt16? _Order;
    public System.UInt16? MinOrder;
    public System.UInt16? MaxOrder;
  
    public async Task FetchOrder() {
      try {
        var tmp = await GetOrder();
  
        _Order = tmp.Item1;
        if (tmp.Count > 1)
          MinOrder = tmp.Item2;
        if (tmp.Count > 2)
          MaxOrder = tmp.Item3;
        OnPropertyChanged("Order");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Filter order
    public System.UInt16? Order {
      get {
        return _Order;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetOrder(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Parameter;
    public System.Single? MinParameter;
    public System.Single? MaxParameter;
  
    public async Task FetchParameter() {
      try {
        var tmp = await GetParameter();
  
        _Parameter = tmp.Item1;
        if (tmp.Count > 1)
          MinParameter = tmp.Item2;
        if (tmp.Count > 2)
          MaxParameter = tmp.Item3;
        OnPropertyChanged("Parameter");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Ripple or other filter parameter, depending on shape. Not used by some
    /// shapes.
    public System.Single? Parameter {
      get {
        return _Parameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetParameter(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaFilterClassical(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Frequency property. The return value indicates
    /// if the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetFrequency()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Frequency = default(System.Single);
        System.Single minFrequency = default(System.Single);
        System.Single maxFrequency = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Frequency);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minFrequency);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxFrequency);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Frequency, minFrequency, maxFrequency);
      }
    }
    
    /// Sets the value of the Frequency property. The return value indicates
    /// if the property was successfully set.
    public async Task SetFrequency(System.Single frequency)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, frequency);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the passband specification of the filter object. The return
    /// value indicates if the specification was successfully retrieved.
    public async Task<OcaFilterPassband> GetPassband()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaFilterPassband Passband;
      OCP1.DecoderEnum8<OcaFilterPassband>(response.parameters.data, 0, out Passband);
      return Passband;
    }
    
    /// Sets the passband specification of the filter object. The return value
    /// indicates if the specification was successfully set.
    public async Task SetPassband(OcaFilterPassband Passband)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaFilterPassband>(buffer, pos, Passband);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the Shape property of the filter. The return value indicates
    /// if the property was successfully retrieved.
    public async Task<OcaClassicalFilterShape> GetShape()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaClassicalFilterShape Shape;
      OCP1.DecoderEnum8<OcaClassicalFilterShape>(response.parameters.data, 0, out Shape);
      return Shape;
    }
    
    /// Sets the Shape property of the filter. The return value indicates if
    /// the property was successfully set.
    public async Task SetShape(OcaClassicalFilterShape Shape)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaClassicalFilterShape>(buffer, pos, Shape);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the order of the filter. The return value indicates if the
    /// property was successfully retrieved.
    public async Task<Arguments<System.UInt16, System.UInt16, System.UInt16>> GetOrder()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt16 Order = default(System.UInt16);
        System.UInt16 minOrder = default(System.UInt16);
        System.UInt16 maxOrder = default(System.UInt16);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out Order);
          if (count == 1) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out minOrder);
          if (count == 2) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out maxOrder);
        } while (false);
    
        return new Arguments<System.UInt16, System.UInt16, System.UInt16>(count, Order, minOrder, maxOrder);
      }
    }
    
    /// Sets the order of the filter. The return value indicates if the
    /// property was successfully set.
    public async Task SetOrder(System.UInt16 Order)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Order);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the filter parameter. The return value indicates if the
    /// property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetParameter()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Parameter = default(System.Single);
        System.Single minParameter = default(System.Single);
        System.Single maxParameter = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Parameter);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minParameter);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxParameter);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Parameter, minParameter, maxParameter);
      }
    }
    
    /// Sets the filter parameter. The return value indicates if the parameter
    /// was successfully set.
    public async Task SetParameter(System.Single Parameter)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Parameter);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Frequency";
      if (id.PropertyIndex == 2)
        return "Passband";
      if (id.PropertyIndex == 3)
        return "Shape";
      if (id.PropertyIndex == 4)
        return "Order";
      if (id.PropertyIndex == 5)
        return "Parameter";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Frequency = tmp;
          OnPropertyChanged("Frequency");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinFrequency = tmp;
          OnPropertyChanged("MinFrequency");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxFrequency = tmp;
          OnPropertyChanged("MaxFrequency");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaFilterPassband tmp;
        OCP1.DecoderEnum8<OcaFilterPassband>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Passband = tmp;
          OnPropertyChanged("Passband");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaClassicalFilterShape tmp;
        OCP1.DecoderEnum8<OcaClassicalFilterShape>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Shape = tmp;
          OnPropertyChanged("Shape");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Order = tmp;
          OnPropertyChanged("Order");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinOrder = tmp;
          OnPropertyChanged("MinOrder");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxOrder = tmp;
          OnPropertyChanged("MaxOrder");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Parameter = tmp;
          OnPropertyChanged("Parameter");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinParameter = tmp;
          OnPropertyChanged("MinParameter");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxParameter = tmp;
          OnPropertyChanged("MaxParameter");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchFrequency());
      ret.Add(FetchPassband());
      ret.Add(FetchShape());
      ret.Add(FetchOrder());
      ret.Add(FetchParameter());
  
      return ret;
    }
  
  }
  
  /// A parametric equalizer section with various shape options.
  public class OcaFilterParametric : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 10 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Frequency;
    public System.Single? MinFrequency;
    public System.Single? MaxFrequency;
  
    public async Task FetchFrequency() {
      try {
        var tmp = await GetFrequency();
  
        _Frequency = tmp.Item1;
        if (tmp.Count > 1)
          MinFrequency = tmp.Item2;
        if (tmp.Count > 2)
          MaxFrequency = tmp.Item3;
        OnPropertyChanged("Frequency");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The frequency setpoint of the parametric filter.
    public System.Single? Frequency {
      get {
        return _Frequency;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetFrequency(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaParametricEQShape _Shape;
  
    public async Task FetchShape() {
      try {
        var tmp = await GetShape();
  
        _Shape = tmp;
        OnPropertyChanged("Shape");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The shape of the parametric filter - peak, shelf, etc.
    public OcaParametricEQShape Shape {
      get {
        return _Shape;
      }
      set {
        SetShape(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _WidthParameter;
    public System.Single? MinWidthParameter;
    public System.Single? MaxWidthParameter;
  
    public async Task FetchWidthParameter() {
      try {
        var tmp = await GetWidthParameter();
  
        _WidthParameter = tmp.Item1;
        if (tmp.Count > 1)
          MinWidthParameter = tmp.Item2;
        if (tmp.Count > 2)
          MaxWidthParameter = tmp.Item3;
        OnPropertyChanged("WidthParameter");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Width parameter. For normal parametric implementations, this is the Q
    /// of the filter.
    public System.Single? WidthParameter {
      get {
        return _WidthParameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetWidthParameter(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _InBandGain;
    public System.Single? MinInBandGain;
    public System.Single? MaxInBandGain;
  
    public async Task FetchInBandGain() {
      try {
        var tmp = await GetInbandGain();
  
        _InBandGain = tmp.Item1;
        if (tmp.Count > 1)
          MinInBandGain = tmp.Item2;
        if (tmp.Count > 2)
          MaxInBandGain = tmp.Item3;
        OnPropertyChanged("InBandGain");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// In-band gain of the parametric filter.
    public System.Single? InBandGain {
      get {
        return _InBandGain;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetInbandgain(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _ShapeParameter;
    public System.Single? MinShapeParameter;
    public System.Single? MaxShapeParameter;
  
    public async Task FetchShapeParameter() {
      try {
        var tmp = await GetShapeParameter();
  
        _ShapeParameter = tmp.Item1;
        if (tmp.Count > 1)
          MinShapeParameter = tmp.Item2;
        if (tmp.Count > 2)
          MaxShapeParameter = tmp.Item3;
        OnPropertyChanged("ShapeParameter");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Width parameter. For certain filter types, this parameter may be used
    /// to represent extra information about the shape of the transfer
    /// function.
    public System.Single? ShapeParameter {
      get {
        return _ShapeParameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetShapeParameter(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaFilterParametric(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the equalizer frequency setpoint. The return value indicates
    /// whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetFrequency()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Frequency = default(System.Single);
        System.Single minFrequency = default(System.Single);
        System.Single maxFrequency = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Frequency);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minFrequency);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxFrequency);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Frequency, minFrequency, maxFrequency);
      }
    }
    
    /// Sets the equalizer frequency. The return value indicates whether the
    /// value was successfully set.
    public async Task SetFrequency(System.Single Frequency)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Frequency);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the curve shape of the equalizer. The return value indicates
    /// whether the data was successfully retrieved.
    public async Task<OcaParametricEQShape> GetShape()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaParametricEQShape type;
      OCP1.DecoderEnum8<OcaParametricEQShape>(response.parameters.data, 0, out type);
      return type;
    }
    
    /// Sets the curve shape shape of the equalizer. The return value
    /// indicates whether the shape was successfully set.
    public async Task SetShape(OcaParametricEQShape type)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaParametricEQShape>(buffer, pos, type);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the width parameter property of the equalizer. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetWidthParameter()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Width = default(System.Single);
        System.Single minWidth = default(System.Single);
        System.Single maxWidth = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Width);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minWidth);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxWidth);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Width, minWidth, maxWidth);
      }
    }
    
    /// Sets the width parameter property of the equalizer. The return value
    /// indicates whether the Q was successfully set.
    public async Task SetWidthParameter(System.Single Width)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Width);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the in-band gain of the equalizer. The return value indicates
    /// whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetInbandGain()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single gain = default(System.Single);
        System.Single minGain = default(System.Single);
        System.Single maxGain = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out gain);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minGain);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxGain);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, gain, minGain, maxGain);
      }
    }
    
    /// Sets the in-band gain of the equalizer. The return value indicates
    /// whether the gain was successfully set.
    public async Task SetInbandgain(System.Single gain)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, gain);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the shape parameter of the equalizer. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetShapeParameter()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single shape = default(System.Single);
        System.Single minShape = default(System.Single);
        System.Single maxShape = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out shape);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minShape);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxShape);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, shape, minShape, maxShape);
      }
    }
    
    /// Sets the shape parameter of the equalizer. The return value indicates
    /// whether the parameter was successfully set.
    public async Task SetShapeParameter(System.Single shape)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, shape);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Frequency";
      if (id.PropertyIndex == 2)
        return "Shape";
      if (id.PropertyIndex == 3)
        return "WidthParameter";
      if (id.PropertyIndex == 4)
        return "InBandGain";
      if (id.PropertyIndex == 5)
        return "ShapeParameter";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Frequency = tmp;
          OnPropertyChanged("Frequency");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinFrequency = tmp;
          OnPropertyChanged("MinFrequency");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxFrequency = tmp;
          OnPropertyChanged("MaxFrequency");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaParametricEQShape tmp;
        OCP1.DecoderEnum8<OcaParametricEQShape>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Shape = tmp;
          OnPropertyChanged("Shape");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _WidthParameter = tmp;
          OnPropertyChanged("WidthParameter");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinWidthParameter = tmp;
          OnPropertyChanged("MinWidthParameter");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxWidthParameter = tmp;
          OnPropertyChanged("MaxWidthParameter");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _InBandGain = tmp;
          OnPropertyChanged("InBandGain");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinInBandGain = tmp;
          OnPropertyChanged("MinInBandGain");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxInBandGain = tmp;
          OnPropertyChanged("MaxInBandGain");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ShapeParameter = tmp;
          OnPropertyChanged("ShapeParameter");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinShapeParameter = tmp;
          OnPropertyChanged("MinShapeParameter");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxShapeParameter = tmp;
          OnPropertyChanged("MaxShapeParameter");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchFrequency());
      ret.Add(FetchShape());
      ret.Add(FetchWidthParameter());
      ret.Add(FetchInBandGain());
      ret.Add(FetchShapeParameter());
  
      return ret;
    }
  
  }
  
  /// A generic Z-domain rational polynomial filter section: A(0) + A(1)z +
  /// A(2)z^2 + A(3)z^3 + ... B(0) + B(1)z + B(2)z^2 + B(3)z^3 + ...
  public class OcaFilterPolynomial : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 11 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    private System.Single? _SampleRate;
    public System.Single? MinSampleRate;
    public System.Single? MaxSampleRate;
  
    public async Task FetchSampleRate() {
      try {
        var tmp = await GetSampleRate();
  
        _SampleRate = tmp.Item1;
        if (tmp.Count > 1)
          MinSampleRate = tmp.Item2;
        if (tmp.Count > 2)
          MaxSampleRate = tmp.Item3;
        OnPropertyChanged("SampleRate");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Sample rate inside the filter. We can't assume it's the same as the
    /// device input or output rate.
    public System.Single? SampleRate {
      get {
        return _SampleRate;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSampleRate(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Byte? _MaxOrder;
  
    public async Task FetchMaxOrder() {
      try {
        var tmp = await GetMaxOrder();
  
        _MaxOrder = tmp;
        OnPropertyChanged("MaxOrder");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Maximum order of A[] and B[], i.e. the maximum size of the A[] and B[]
    /// arrays. Readonly.
    public System.Byte? MaxOrder {
      get {
        return _MaxOrder;
      }
    }
  
  
  
    public OcaFilterPolynomial(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Returns the polynomial coefficients used.
    public async Task<Arguments<System.Single[], System.Single[]>> GetCoefficients()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single[] A = default(System.Single[]);
        System.Single[] B = default(System.Single[]);
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out A);
          if (count == 1) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out B);
        } while (false);
    
        return new Arguments<System.Single[], System.Single[]>(count, A, B);
      }
    }
    
    /// Sets the polynomial coefficients.
    public async Task SetCoefficients(System.Single[] A, System.Single[] B)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)A.Length * 4;
        bytes += 2 + (uint)B.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, A);
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, B);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the filter sampling rate.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetSampleRate()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Rate = default(System.Single);
        System.Single minRate = default(System.Single);
        System.Single maxRate = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Rate);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minRate);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxRate);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Rate, minRate, maxRate);
      }
    }
    
    /// Sets the filter sampling rate.
    public async Task SetSampleRate(System.Single Rate)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Rate);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the maximum allowable order (= max number of array elements in
    /// numerator and for denominator arrays)
    public async Task<System.Byte> GetMaxOrder()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte Order;
      OCP1.DecodeUInt8(response.parameters.data, 0, out Order);
      return Order;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "A";
      if (id.PropertyIndex == 2)
        return "B";
      if (id.PropertyIndex == 3)
        return "SampleRate";
      if (id.PropertyIndex == 4)
        return "MaxOrder";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _SampleRate = tmp;
          OnPropertyChanged("SampleRate");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSampleRate = tmp;
          OnPropertyChanged("MinSampleRate");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSampleRate = tmp;
          OnPropertyChanged("MaxSampleRate");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MaxOrder = tmp;
          OnPropertyChanged("MaxOrder");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSampleRate());
      ret.Add(FetchMaxOrder());
  
      return ret;
    }
  
  }
  
  /// A finite impulse response (FIR) filter.
  public class OcaFilterFIR : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 12 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt32? _Length;
    public System.UInt32? MinLength;
    public System.UInt32? MaxLength;
  
    public async Task FetchLength() {
      try {
        var tmp = await GetLength();
  
        _Length = tmp.Item1;
        if (tmp.Count > 1)
          MinLength = tmp.Item2;
        if (tmp.Count > 2)
          MaxLength = tmp.Item3;
        OnPropertyChanged("Length");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Length of the filter, in samples. Readonly. Value is set when
    /// SetCoefficients(...) method executes.
    public System.UInt32? Length {
      get {
        return _Length;
      }
    }
  
    private System.Single[] _Coefficients;
  
    public async Task FetchCoefficients() {
      try {
        var tmp = await GetCoefficients();
  
        _Coefficients = tmp;
        OnPropertyChanged("Coefficients");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Array of FIR Coefficients. The size of the array (number of entries)
    /// is equal to the Order property plus 1.
    public System.Single[] Coefficients {
      get {
        return _Coefficients;
      }
    }
  
    private System.Single? _SampleRate;
    public System.Single? MinSampleRate;
    public System.Single? MaxSampleRate;
  
    public async Task FetchSampleRate() {
      try {
        var tmp = await GetSampleRate();
  
        _SampleRate = tmp.Item1;
        if (tmp.Count > 1)
          MinSampleRate = tmp.Item2;
        if (tmp.Count > 2)
          MaxSampleRate = tmp.Item3;
        OnPropertyChanged("SampleRate");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Sample rate inside the filter. We can't assume it's the same as the
    /// device input or output rate.
    public System.Single? SampleRate {
      get {
        return _SampleRate;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSampleRate(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaFilterFIR(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the length of the FIR filter. The return value indicates whether
    /// the value was successfully retrieved.
    public async Task<Arguments<System.UInt32, System.UInt32, System.UInt32>> GetLength()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt32 Length = default(System.UInt32);
        System.UInt32 minLength = default(System.UInt32);
        System.UInt32 maxLength = default(System.UInt32);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out Length);
          if (count == 1) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out minLength);
          if (count == 2) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out maxLength);
        } while (false);
    
        return new Arguments<System.UInt32, System.UInt32, System.UInt32>(count, Length, minLength, maxLength);
      }
    }
    
    /// Gets the coefficients of the FIR filter. The return value indicates
    /// whether the coefficients were successfully retrieved.
    public async Task<System.Single[]> GetCoefficients()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Single[] Coefficients;
      OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(response.parameters.data, 0, out Coefficients);
      return Coefficients;
    }
    
    /// Sets the value of the properties of the FIR filter. The return value
    /// indicates whether the properties were successfully set.
    public async Task SetCoefficients(System.Single[] Coefficients)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)Coefficients.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, Coefficients);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the sample rate of the FIR filter. The return value indicates
    /// whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetSampleRate()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Rate = default(System.Single);
        System.Single minRate = default(System.Single);
        System.Single maxRate = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Rate);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minRate);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxRate);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Rate, minRate, maxRate);
      }
    }
    
    /// Sets the sample rate of the FIR filter. The return value indicates
    /// whether the rate was successfully set.
    public async Task SetSampleRate(System.Single Rate)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Rate);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Length";
      if (id.PropertyIndex == 2)
        return "Coefficients";
      if (id.PropertyIndex == 3)
        return "SampleRate";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Length = tmp;
          OnPropertyChanged("Length");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinLength = tmp;
          OnPropertyChanged("MinLength");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxLength = tmp;
          OnPropertyChanged("MaxLength");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Single[] tmp;
        OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Coefficients = tmp;
          OnPropertyChanged("Coefficients");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SampleRate = tmp;
          OnPropertyChanged("SampleRate");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSampleRate = tmp;
          OnPropertyChanged("MinSampleRate");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSampleRate = tmp;
          OnPropertyChanged("MaxSampleRate");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchLength());
      ret.Add(FetchCoefficients());
      ret.Add(FetchSampleRate());
  
      return ret;
    }
  
  }
  
  /// An arbitrary-curve filter, with transfer function specified as
  /// amplitude and phase versus frequency.
  public class OcaFilterArbitraryCurve : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 13 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaTransferFunction _TransferFunction;
  
    public async Task FetchTransferFunction() {
      try {
        var tmp = await GetTransferFunction();
  
        _TransferFunction = tmp;
        OnPropertyChanged("TransferFunction");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Transfer function of the filter.
    public OcaTransferFunction TransferFunction {
      get {
        return _TransferFunction;
      }
      set {
        SetTransferFunction(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _SampleRate;
    public System.Single? MinSampleRate;
    public System.Single? MaxSampleRate;
  
    public async Task FetchSampleRate() {
      try {
        var tmp = await GetSampleRate();
  
        _SampleRate = tmp.Item1;
        if (tmp.Count > 1)
          MinSampleRate = tmp.Item2;
        if (tmp.Count > 2)
          MaxSampleRate = tmp.Item3;
        OnPropertyChanged("SampleRate");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Sample rate inside the filter. We can't assume it's the same as the
    /// device input or output rate.
    public System.Single? SampleRate {
      get {
        return _SampleRate;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSampleRate(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _TFMinLength;
  
    public async Task FetchTFMinLength() {
      try {
        var tmp = await GetTFMinLength();
  
        _TFMinLength = tmp;
        OnPropertyChanged("TFMinLength");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Minimum number of points that transfer function must specify
    public System.UInt32? TFMinLength {
      get {
        return _TFMinLength;
      }
    }
  
    private System.UInt32? _TFMaxLength;
  
    public async Task FetchTFMaxLength() {
      try {
        var tmp = await GetTFMaxLength();
  
        _TFMaxLength = tmp;
        OnPropertyChanged("TFMaxLength");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Maximum number of points that transfer function may specify
    public System.UInt32? TFMaxLength {
      get {
        return _TFMaxLength;
      }
    }
  
  
  
    public OcaFilterArbitraryCurve(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Returns the complex transfer function.
    public async Task<OcaTransferFunction> GetTransferFunction()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTransferFunction TransferFunction;
      OcaTransferFunction.OCP1Decode(response.parameters.data, 0, out TransferFunction);
      return TransferFunction;
    }
    
    /// Sets the complex transfer function.
    public async Task SetTransferFunction(OcaTransferFunction TransferFunction)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += TransferFunction.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaTransferFunction>()(buffer, pos, TransferFunction);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the filter sampling rate.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetSampleRate()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Rate = default(System.Single);
        System.Single minRate = default(System.Single);
        System.Single maxRate = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Rate);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minRate);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxRate);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Rate, minRate, maxRate);
      }
    }
    
    /// Sets the filter sampling rate.
    public async Task SetSampleRate(System.Single Rate)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Rate);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the minimum number of required points in the specified
    /// transfer function.
    public async Task<System.UInt32> GetTFMaxLength()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 Min;
      OCP1.DecodeUInt32(response.parameters.data, 0, out Min);
      return Min;
    }
    
    /// Returns the maximum number of allowed points in the specified transfer
    /// function.
    public async Task<System.UInt32> GetTFMinLength()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 Max;
      OCP1.DecodeUInt32(response.parameters.data, 0, out Max);
      return Max;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "TransferFunction";
      if (id.PropertyIndex == 2)
        return "SampleRate";
      if (id.PropertyIndex == 3)
        return "TFMinLength";
      if (id.PropertyIndex == 4)
        return "TFMaxLength";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _TransferFunction = tmp;
          OnPropertyChanged("TransferFunction");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SampleRate = tmp;
          OnPropertyChanged("SampleRate");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSampleRate = tmp;
          OnPropertyChanged("MinSampleRate");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSampleRate = tmp;
          OnPropertyChanged("MaxSampleRate");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TFMinLength = tmp;
          OnPropertyChanged("TFMinLength");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TFMaxLength = tmp;
          OnPropertyChanged("TFMaxLength");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchTransferFunction());
      ret.Add(FetchSampleRate());
      ret.Add(FetchTFMinLength());
      ret.Add(FetchTFMaxLength());
  
      return ret;
    }
  
  }
  
  /// A multipurpose dynamics processor. Can be configured as compressor,
  /// limiter, expander, or gate. This class is expected to handle the
  /// majority of the basic cases. More complex devices may be described in
  /// a different manner, using one or more OcaDynamicsDetector and
  /// OcaDynamicsCurve objects, in conjunction with other Worker objects as
  /// needed.
  public class OcaDynamics : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 14 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Boolean? _Triggered;
  
    public async Task FetchTriggered() {
      try {
        var tmp = await GetTriggered();
  
        _Triggered = tmp;
        OnPropertyChanged("Triggered");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that indicates whether the dynamics processor is
    /// currently triggered (i.e. the signal level is above upper threshold or
    /// below lower threshold). This property can be monitored via a periodic
    /// event subscription.
    public System.Boolean? Triggered {
      get {
        return _Triggered;
      }
    }
  
    private System.Single? _DynamicGain;
  
    public async Task FetchDynamicGain() {
      try {
        var tmp = await GetDynamicGain();
  
        _DynamicGain = tmp;
        OnPropertyChanged("DynamicGain");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Current instantaneous gain of dynamics object. Readonly.
    public System.Single? DynamicGain {
      get {
        return _DynamicGain;
      }
    }
  
    private OcaDynamicsFunction _Function;
  
    public async Task FetchFunction() {
      try {
        var tmp = await GetFunction();
  
        _Function = tmp;
        OnPropertyChanged("Function");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Dynamics element function - compressor, limiter, expander, etc.
    public OcaDynamicsFunction Function {
      get {
        return _Function;
      }
      set {
        SetFunction(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Ratio;
    public System.Single? MinRatio;
    public System.Single? MaxRatio;
  
    public async Task FetchRatio() {
      try {
        var tmp = await GetRatio();
  
        _Ratio = tmp.Item1;
        if (tmp.Count > 1)
          MinRatio = tmp.Item2;
        if (tmp.Count > 2)
          MaxRatio = tmp.Item3;
        OnPropertyChanged("Ratio");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// DEPRECATED PROPERTY - please use property Slope instead. Compression
    /// or expansion ratio. For Function = Compress or Limit, value is d(input
    /// amplitude)/d(output amplitude). For Function = Expand or Gate, value
    /// is d(output amplitude)/d(input amplitude).
    public System.Single? Ratio {
      get {
        return _Ratio;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetRatio(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaDBr _Threshold;
    public System.Single? MinThreshold;
    public System.Single? MaxThreshold;
  
    public async Task FetchThreshold() {
      try {
        var tmp = await GetThreshold();
  
        _Threshold = tmp.Item1;
        if (tmp.Count > 1)
          MinThreshold = tmp.Item2;
        if (tmp.Count > 2)
          MaxThreshold = tmp.Item3;
        OnPropertyChanged("Threshold");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Compression or expansion threshold.
    public OcaDBr Threshold {
      get {
        return _Threshold;
      }
      set {
        SetThreshold(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaPresentationUnit _ThresholdPresentationUnits;
  
    public async Task FetchThresholdPresentationUnits() {
      try {
        var tmp = await GetThresholdPresentationUnits();
  
        _ThresholdPresentationUnits = tmp;
        OnPropertyChanged("ThresholdPresentationUnits");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Compression or expansion threshold presentation units.
    public OcaPresentationUnit ThresholdPresentationUnits {
      get {
        return _ThresholdPresentationUnits;
      }
      set {
        SetThresholdPresentationUnits(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaLevelDetectionLaw _DetectorLaw;
  
    public async Task FetchDetectorLaw() {
      try {
        var tmp = await GetDetectorLaw();
  
        _DetectorLaw = tmp;
        OnPropertyChanged("DetectorLaw");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    public OcaLevelDetectionLaw DetectorLaw {
      get {
        return _DetectorLaw;
      }
      set {
        SetDetectorLaw(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _AttackTime;
    public System.Single? MinAttackTime;
    public System.Single? MaxAttackTime;
  
    public async Task FetchAttackTime() {
      try {
        var tmp = await GetAttackTime();
  
        _AttackTime = tmp.Item1;
        if (tmp.Count > 1)
          MinAttackTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxAttackTime = tmp.Item3;
        OnPropertyChanged("AttackTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Attack time in seconds.
    public System.Single? AttackTime {
      get {
        return _AttackTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetAttackTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _ReleaseTime;
    public System.Single? MinReleaseTime;
    public System.Single? MaxReleaseTime;
  
    public async Task FetchReleaseTime() {
      try {
        var tmp = await GetReleaseTime();
  
        _ReleaseTime = tmp.Item1;
        if (tmp.Count > 1)
          MinReleaseTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxReleaseTime = tmp.Item3;
        OnPropertyChanged("ReleaseTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Release time in seconds.
    public System.Single? ReleaseTime {
      get {
        return _ReleaseTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetReleaseTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _HoldTime;
    public System.Single? MinHoldTime;
    public System.Single? MaxHoldTime;
  
    public async Task FetchHoldTime() {
      try {
        var tmp = await GetHoldTime();
  
        _HoldTime = tmp.Item1;
        if (tmp.Count > 1)
          MinHoldTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxHoldTime = tmp.Item3;
        OnPropertyChanged("HoldTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Hold time in seconds.
    public System.Single? HoldTime {
      get {
        return _HoldTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetHoldTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _DynamicGainCeiling;
    public System.Single? MinDynamicGainCeiling;
    public System.Single? MaxDynamicGainCeiling;
  
    public async Task FetchDynamicGainCeiling() {
      try {
        var tmp = await GetDynamicGainCeiling();
  
        _DynamicGainCeiling = tmp.Item1;
        if (tmp.Count > 1)
          MinDynamicGainCeiling = tmp.Item2;
        if (tmp.Count > 2)
          MaxDynamicGainCeiling = tmp.Item3;
        OnPropertyChanged("DynamicGainCeiling");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Upper limit for DynamicGain
    public System.Single? DynamicGainCeiling {
      get {
        return _DynamicGainCeiling;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDynamicGainCeiling(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _DynamicGainFloor;
    public System.Single? MinDynamicGainFloor;
    public System.Single? MaxDynamicGainFloor;
  
    public async Task FetchDynamicGainFloor() {
      try {
        var tmp = await GetDynamicGainFloor();
  
        _DynamicGainFloor = tmp.Item1;
        if (tmp.Count > 1)
          MinDynamicGainFloor = tmp.Item2;
        if (tmp.Count > 2)
          MaxDynamicGainFloor = tmp.Item3;
        OnPropertyChanged("DynamicGainFloor");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Lower limit for for DynamicGain
    public System.Single? DynamicGainFloor {
      get {
        return _DynamicGainFloor;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDynamicGainFloor(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _KneeParameter;
    public System.Single? MinKneeParameter;
    public System.Single? MaxKneeParameter;
  
    public async Task FetchKneeParameter() {
      try {
        var tmp = await GetKneeParameter();
  
        _KneeParameter = tmp.Item1;
        if (tmp.Count > 1)
          MinKneeParameter = tmp.Item2;
        if (tmp.Count > 2)
          MaxKneeParameter = tmp.Item3;
        OnPropertyChanged("KneeParameter");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Soft knee parameter. Interpretation is device-dependent.
    public System.Single? KneeParameter {
      get {
        return _KneeParameter;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetKneeParameter(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Slope;
    public System.Single? MinSlope;
    public System.Single? MaxSlope;
  
    public async Task FetchSlope() {
      try {
        var tmp = await GetSlope();
  
        _Slope = tmp.Item1;
        if (tmp.Count > 1)
          MinSlope = tmp.Item2;
        if (tmp.Count > 2)
          MaxSlope = tmp.Item3;
        OnPropertyChanged("Slope");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Slope of transfer function = d(output amplitude) / d(input amplitude).
    /// See notes for class OcaDynamicsCurve for further detail. Note that the
    /// definition of this value does not depend on the value of property
    /// Function.
    public System.Single? Slope {
      get {
        return _Slope;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSlope(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaDynamics(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Triggered property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetTriggered()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean triggered;
      OCP1.DecodeBoolean(response.parameters.data, 0, out triggered);
      return triggered;
    }
    
    /// Gets the value of the DynamicGain property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Single> GetDynamicGain()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Single Gain;
      OCP1.DecodeSingle(response.parameters.data, 0, out Gain);
      return Gain;
    }
    
    /// Sets the value of the Function property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaDynamicsFunction> GetFunction()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaDynamicsFunction Func;
      OCP1.DecoderEnum8<OcaDynamicsFunction>(response.parameters.data, 0, out Func);
      return Func;
    }
    
    /// Sets the value of the Function property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetFunction(OcaDynamicsFunction Func)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaDynamicsFunction>(buffer, pos, Func);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Ratio property. The return value indicates
    /// whether the property was successfully retrieved. GetRatio() is a
    /// DEPRECATED method. Please use GetSlope() instead.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetRatio()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Ratio = default(System.Single);
        System.Single minRatio = default(System.Single);
        System.Single maxRatio = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Ratio);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minRatio);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxRatio);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Ratio, minRatio, maxRatio);
      }
    }
    
    /// Sets the value of the Ratio property. The return value indicates
    /// whether the property was successfully set. SetRatio() is a DEPRECATED
    /// method. Please use SetSlope() instead.
    public async Task SetRatio(System.Single Ratio)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Ratio);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Threshold property. The return value indicates
    /// if the value was successfully retrieved.
    public async Task<Arguments<OcaDBr, System.Single, System.Single>> GetThreshold()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        OcaDBr Threshold = default(OcaDBr);
        System.Single minThreshold = default(System.Single);
        System.Single maxThreshold = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OcaDBr.OCP1Decode(p.data, pos, out Threshold);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minThreshold);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxThreshold);
        } while (false);
    
        return new Arguments<OcaDBr, System.Single, System.Single>(count, Threshold, minThreshold, maxThreshold);
      }
    }
    
    /// Sets the value of the Threshold property. The return value indicates
    /// if the value was successfully set.
    public async Task SetThreshold(OcaDBr threshold)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaDBr>()(buffer, pos, threshold);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the ThresholdPresentationUnits property. The return
    /// value indicates if the value was successfully retrieved.
    public async Task<OcaPresentationUnit> GetThresholdPresentationUnits()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPresentationUnit Units;
      OCP1.DecoderEnum8<OcaPresentationUnit>(response.parameters.data, 0, out Units);
      return Units;
    }
    
    /// Sets the value of the ThresholdPresentationUnits property. The return
    /// value indicates if the value was successfully set.
    public async Task SetThresholdPresentationUnits(OcaPresentationUnit Units)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaPresentationUnit>(buffer, pos, Units);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the value of the DetectorLaw property. The return value indicates
    /// if the value was successfully set.
    public async Task<OcaLevelDetectionLaw> GetDetectorLaw()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaLevelDetectionLaw Law;
      OCP1.DecoderEnum8<OcaLevelDetectionLaw>(response.parameters.data, 0, out Law);
      return Law;
    }
    
    /// Sets the value of the DetectorLaw property. The return value indicates
    /// if the value was successfully set.
    public async Task SetDetectorLaw(OcaLevelDetectionLaw Law)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaLevelDetectionLaw>(buffer, pos, Law);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the AttackTime property. The return value indicates
    /// if the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetAttackTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Time = default(System.Single);
        System.Single minTime = default(System.Single);
        System.Single maxTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Time);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Time, minTime, maxTime);
      }
    }
    
    /// Sets the value of the AttackTime property. The return value indicates
    /// if the value was successfully set.
    public async Task SetAttackTime(System.Single Time)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Time);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the ReleaseTime property. The return value indicates
    /// if the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReleaseTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Time = default(System.Single);
        System.Single minTime = default(System.Single);
        System.Single maxTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Time);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Time, minTime, maxTime);
      }
    }
    
    /// Sets the value of the ReleaseTime property. The return value indicates
    /// if the value was successfully set.
    public async Task SetReleaseTime(System.Single Time)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Time);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 16), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the HoldTime property. The return value indicates if
    /// the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetHoldTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 17), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Time = default(System.Single);
        System.Single minTime = default(System.Single);
        System.Single maxTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Time);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Time, minTime, maxTime);
      }
    }
    
    /// Sets the value of the HoldTime property. The return value indicates if
    /// the value was successfully set.
    public async Task SetHoldTime(System.Single Time)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Time);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 18), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the DynamicGainFLoor property. The return value
    /// indicates if the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDynamicGainFloor()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 19), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Limit = default(System.Single);
        System.Single minLimit = default(System.Single);
        System.Single maxLimit = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Limit);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minLimit);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxLimit);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Limit, minLimit, maxLimit);
      }
    }
    
    /// Sets the value of the DynamicGainFloor property. The return value
    /// indicates if the value was successfully set.
    public async Task SetDynamicGainFloor(System.Single Limit)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Limit);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 20), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the DynamicGainCeiling property. The return value
    /// indicates if the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDynamicGainCeiling()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 21), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Limit = default(System.Single);
        System.Single minLimit = default(System.Single);
        System.Single maxLimit = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Limit);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minLimit);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxLimit);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Limit, minLimit, maxLimit);
      }
    }
    
    /// Sets the value of the DynamicGainCeiling property. The return value
    /// indicates if the value was successfully set.
    public async Task SetDynamicGainCeiling(System.Single Limit)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Limit);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 22), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the KneeParameter property. The return value
    /// indicates if the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetKneeParameter()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 23), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Parameter = default(System.Single);
        System.Single minParameter = default(System.Single);
        System.Single maxParameter = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Parameter);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minParameter);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxParameter);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Parameter, minParameter, maxParameter);
      }
    }
    
    /// Sets the value of the KneeParameter property. The return value
    /// indicates if the value was successfully set.
    public async Task SetKneeParameter(System.Single Parameter)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Parameter);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 24), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Slope property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetSlope()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 25), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Slope = default(System.Single);
        System.Single minSlope = default(System.Single);
        System.Single maxSlope = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Slope);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minSlope);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxSlope);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Slope, minSlope, maxSlope);
      }
    }
    
    /// Sets the value of the Slope property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetSlope(System.Single Slope)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Slope);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 26), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Triggered";
      if (id.PropertyIndex == 2)
        return "DynamicGain";
      if (id.PropertyIndex == 3)
        return "Function";
      if (id.PropertyIndex == 4)
        return "Ratio";
      if (id.PropertyIndex == 5)
        return "Threshold";
      if (id.PropertyIndex == 6)
        return "ThresholdPresentationUnits";
      if (id.PropertyIndex == 7)
        return "DetectorLaw";
      if (id.PropertyIndex == 8)
        return "AttackTime";
      if (id.PropertyIndex == 9)
        return "ReleaseTime";
      if (id.PropertyIndex == 10)
        return "HoldTime";
      if (id.PropertyIndex == 11)
        return "DynamicGainCeiling";
      if (id.PropertyIndex == 12)
        return "DynamicGainFloor";
      if (id.PropertyIndex == 13)
        return "KneeParameter";
      if (id.PropertyIndex == 14)
        return "Slope";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Triggered = tmp;
          OnPropertyChanged("Triggered");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DynamicGain = tmp;
          OnPropertyChanged("DynamicGain");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaDynamicsFunction tmp;
        OCP1.DecoderEnum8<OcaDynamicsFunction>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Function = tmp;
          OnPropertyChanged("Function");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Ratio = tmp;
          OnPropertyChanged("Ratio");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinRatio = tmp;
          OnPropertyChanged("MinRatio");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxRatio = tmp;
          OnPropertyChanged("MaxRatio");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaDBr tmp;
        OcaDBr.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Threshold = tmp;
          OnPropertyChanged("Threshold");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinThreshold = tmp;
          OnPropertyChanged("MinThreshold");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxThreshold = tmp;
          OnPropertyChanged("MaxThreshold");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        OcaPresentationUnit tmp;
        OCP1.DecoderEnum8<OcaPresentationUnit>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ThresholdPresentationUnits = tmp;
          OnPropertyChanged("ThresholdPresentationUnits");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        OcaLevelDetectionLaw tmp;
        OCP1.DecoderEnum8<OcaLevelDetectionLaw>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DetectorLaw = tmp;
          OnPropertyChanged("DetectorLaw");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 8) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _AttackTime = tmp;
          OnPropertyChanged("AttackTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinAttackTime = tmp;
          OnPropertyChanged("MinAttackTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxAttackTime = tmp;
          OnPropertyChanged("MaxAttackTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 9) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ReleaseTime = tmp;
          OnPropertyChanged("ReleaseTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReleaseTime = tmp;
          OnPropertyChanged("MinReleaseTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReleaseTime = tmp;
          OnPropertyChanged("MaxReleaseTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 10) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _HoldTime = tmp;
          OnPropertyChanged("HoldTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinHoldTime = tmp;
          OnPropertyChanged("MinHoldTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxHoldTime = tmp;
          OnPropertyChanged("MaxHoldTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 11) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DynamicGainCeiling = tmp;
          OnPropertyChanged("DynamicGainCeiling");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDynamicGainCeiling = tmp;
          OnPropertyChanged("MinDynamicGainCeiling");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDynamicGainCeiling = tmp;
          OnPropertyChanged("MaxDynamicGainCeiling");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 12) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DynamicGainFloor = tmp;
          OnPropertyChanged("DynamicGainFloor");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDynamicGainFloor = tmp;
          OnPropertyChanged("MinDynamicGainFloor");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDynamicGainFloor = tmp;
          OnPropertyChanged("MaxDynamicGainFloor");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 13) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _KneeParameter = tmp;
          OnPropertyChanged("KneeParameter");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinKneeParameter = tmp;
          OnPropertyChanged("MinKneeParameter");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxKneeParameter = tmp;
          OnPropertyChanged("MaxKneeParameter");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 14) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Slope = tmp;
          OnPropertyChanged("Slope");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSlope = tmp;
          OnPropertyChanged("MinSlope");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSlope = tmp;
          OnPropertyChanged("MaxSlope");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchTriggered());
      ret.Add(FetchDynamicGain());
      ret.Add(FetchFunction());
      ret.Add(FetchRatio());
      ret.Add(FetchThreshold());
      ret.Add(FetchThresholdPresentationUnits());
      ret.Add(FetchDetectorLaw());
      ret.Add(FetchAttackTime());
      ret.Add(FetchReleaseTime());
      ret.Add(FetchHoldTime());
      ret.Add(FetchDynamicGainCeiling());
      ret.Add(FetchDynamicGainFloor());
      ret.Add(FetchKneeParameter());
      ret.Add(FetchSlope());
  
      return ret;
    }
  
  }
  
  /// Dynamics element : side-chain detector.
  public class OcaDynamicsDetector : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 15 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaLevelDetectionLaw _Law;
  
    public async Task FetchLaw() {
      try {
        var tmp = await GetLaw();
  
        _Law = tmp;
        OnPropertyChanged("Law");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Level detection law: RMS, Peak, possibly others
    public OcaLevelDetectionLaw Law {
      get {
        return _Law;
      }
      set {
        SetLaw(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _AttackTime;
    public System.Single? MinAttackTime;
    public System.Single? MaxAttackTime;
  
    public async Task FetchAttackTime() {
      try {
        var tmp = await GetAttackTime();
  
        _AttackTime = tmp.Item1;
        if (tmp.Count > 1)
          MinAttackTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxAttackTime = tmp.Item3;
        OnPropertyChanged("AttackTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Detector attack time in seconds.
    public System.Single? AttackTime {
      get {
        return _AttackTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetAttackTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _ReleaseTime;
    public System.Single? MinReleaseTime;
    public System.Single? MaxReleaseTime;
  
    public async Task FetchReleaseTime() {
      try {
        var tmp = await GetReleaseTime();
  
        _ReleaseTime = tmp.Item1;
        if (tmp.Count > 1)
          MinReleaseTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxReleaseTime = tmp.Item3;
        OnPropertyChanged("ReleaseTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Detector release time in seconds.
    public System.Single? ReleaseTime {
      get {
        return _ReleaseTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetReleaseTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _HoldTime;
    public System.Single? MinHoldTime;
    public System.Single? MaxHoldTime;
  
    public async Task FetchHoldTime() {
      try {
        var tmp = await GetHoldTime();
  
        _HoldTime = tmp.Item1;
        if (tmp.Count > 1)
          MinHoldTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxHoldTime = tmp.Item3;
        OnPropertyChanged("HoldTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Detector hold time in seconds.
    public System.Single? HoldTime {
      get {
        return _HoldTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetHoldTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaDynamicsDetector(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Law property. Return status indicates whether
    /// the value was successfully retrieved.
    public async Task<OcaLevelDetectionLaw> GetLaw()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaLevelDetectionLaw Law;
      OCP1.DecoderEnum8<OcaLevelDetectionLaw>(response.parameters.data, 0, out Law);
      return Law;
    }
    
    /// Sets the value of the Law property. Return status indicates whether
    /// the value was successfully set.
    public async Task SetLaw(OcaLevelDetectionLaw Law)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaLevelDetectionLaw>(buffer, pos, Law);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the AttackTime property. The return value indicates
    /// if the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetAttackTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Time = default(System.Single);
        System.Single minTime = default(System.Single);
        System.Single maxTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Time);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Time, minTime, maxTime);
      }
    }
    
    /// Sets the value of the AttackTime property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetAttackTime(System.Single Time)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Time);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the ReleaseTime property. The return value indicates
    /// if the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReleaseTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Time = default(System.Single);
        System.Single minTime = default(System.Single);
        System.Single maxTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Time);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Time, minTime, maxTime);
      }
    }
    
    /// Sets the value of the ReleaseTime property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetReleaseTime(System.Single Time)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Time);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the HoldTime property. The return value indicates if
    /// the value was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetHoldTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Time = default(System.Single);
        System.Single minTime = default(System.Single);
        System.Single maxTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Time);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Time, minTime, maxTime);
      }
    }
    
    /// Sets the value of the HoldTime property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetHoldTime(System.Single Time)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Time);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Law";
      if (id.PropertyIndex == 2)
        return "AttackTime";
      if (id.PropertyIndex == 3)
        return "ReleaseTime";
      if (id.PropertyIndex == 4)
        return "HoldTime";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaLevelDetectionLaw tmp;
        OCP1.DecoderEnum8<OcaLevelDetectionLaw>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Law = tmp;
          OnPropertyChanged("Law");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _AttackTime = tmp;
          OnPropertyChanged("AttackTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinAttackTime = tmp;
          OnPropertyChanged("MinAttackTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxAttackTime = tmp;
          OnPropertyChanged("MaxAttackTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ReleaseTime = tmp;
          OnPropertyChanged("ReleaseTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReleaseTime = tmp;
          OnPropertyChanged("MinReleaseTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReleaseTime = tmp;
          OnPropertyChanged("MaxReleaseTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _HoldTime = tmp;
          OnPropertyChanged("HoldTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinHoldTime = tmp;
          OnPropertyChanged("MinHoldTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxHoldTime = tmp;
          OnPropertyChanged("MaxHoldTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchLaw());
      ret.Add(FetchAttackTime());
      ret.Add(FetchReleaseTime());
      ret.Add(FetchHoldTime());
  
      return ret;
    }
  
  }
  
  /// Dynamic compression / expansion curve. Curve means a function that
  /// expresses the relationship of output level to input level. The
  /// dependent variable (Y) of the curve is output level; the independent
  /// variable (X) is input level. Every curve is composed of (n+1)
  /// straight-line segments joined by (n) small fillets called knees. Each
  /// knee occurs at a particular input level value called the threshold.
  /// Each segment is characterized by its slope.   | / | S3 / | S2 / |
  /// T1-------------T2 | / | S1 / | / | /
  /// +------------------------------------ This "drawing" shows a
  /// three-segment curve. The horizontal axis is input level, vertical axis
  /// is output level. Algebraically, a curve is a function  Out = Curve(
  /// In, T[1..n-1], S[1..n], K[1..n-1] ) where n is the number of segments,
  /// and In is input level in dBr Out is output level in dBr T[1...n-1] is
  /// an array of thresholds in dBr S[1...n] is an array of slopes in dBr
  /// per dBr, i.e. unitless K[1..n] is the knee parameter, an
  /// implementation-dependant parameter that specifies the shape of the
  /// curve around the knee. Each segment has a slope that expresses its
  /// ratio of output level to input level. Note that this slope is the
  /// inverse of what dynamics processors call "ratio". For example, a ratio
  /// of 2:1 is represented by a curve segment with slope 1/2 = 0.5. This
  /// model can represent familiar audio dynamics elements (we ignore K[] in
  /// these examples): - Compressor with ratio of 2:1 and threshold of
  /// 10dBr:  n = 2  T[1] = 10  S[1] = 1  S[2] = 0.5 - Hard limiter with
  /// threshold of 18dBr:  n = 2 T[1] = 18 S[1] = 1 S[2] = 0 - Upward
  /// expander with ratio of 1.5:1 and threshold of -12dBr:  n = 2 T[1] =
  /// -12 S[1] = 1 S[2] = 1.5 - Downward expander (gate) with ratio of 50:1
  /// and threshold of -45dBr:  n = 2 T[1] = -45 S[1] = 50 S[2] = 1 This
  /// class, OcaDynamicsCurve, adds two additional parameters to the basic
  /// curve mechanism. Out = Curve( In, T[1..n-1], S[1..n], K[1..n-1] ,
  /// Floor, Ceiling) where In, T[], and S[], and K[] are as defined above.
  /// Floor is the lowest gain (in dBr) that the dynamics element is allowed
  /// to produce. Ceiling is the highest gain (in dBr) that the dynamics
  /// element is allowed to produce. To show the use of Floor and Ceiling,
  /// we revisit some of the examples above (again, K[] is ignored): -
  /// Compressor with ratio of 2:1, threshold of 10dBr, and max gain
  /// reduction of 20dB:  n = 2  T[1] = 10  S[1] = 1  S[2] = 0.5  Floor =
  /// -20  Ceiling = 0 - Upward expander with ratio of 1.5:1, threshold of
  /// -12dBr, and max gain boost of 4dB:  n = 2 T[1] = -12 S[1] = 1 S[2] =
  /// 1.5 Floor = 0 Ceiling = 4.0 More complex dynamics curves can be
  /// modeled by using more segments (n &gt; 2).
  public class OcaDynamicsCurve : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 16 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Byte? _nSegments;
    public System.Byte? MinnSegments;
    public System.Byte? MaxnSegments;
  
    public async Task FetchnSegments() {
      try {
        var tmp = await GetNSegments();
  
        _nSegments = tmp.Item1;
        if (tmp.Count > 1)
          MinnSegments = tmp.Item2;
        if (tmp.Count > 2)
          MaxnSegments = tmp.Item3;
        OnPropertyChanged("nSegments");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Number of curve segments.
    public System.Byte? nSegments {
      get {
        return _nSegments;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetNSegments(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaDBr[] _Threshold;
    public System.Single? MinThreshold;
    public System.Single? MaxThreshold;
  
    public async Task FetchThreshold() {
      try {
        var tmp = await GetThreshold();
  
        _Threshold = tmp.Item1;
        if (tmp.Count > 1)
          MinThreshold = tmp.Item2;
        if (tmp.Count > 2)
          MaxThreshold = tmp.Item3;
        OnPropertyChanged("Threshold");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// T[1..n-1]. See class description for details.
    public OcaDBr[] Threshold {
      get {
        return _Threshold;
      }
    }
  
    private System.Single[] _Slope;
    public System.Single[] MinSlope;
    public System.Single[] MaxSlope;
  
    public async Task FetchSlope() {
      try {
        var tmp = await GetSlope();
  
        _Slope = tmp.Item1;
        if (tmp.Count > 1)
          MinSlope = tmp.Item2;
        if (tmp.Count > 2)
          MaxSlope = tmp.Item3;
        OnPropertyChanged("Slope");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// S[1..n]. See class description for details.
    public System.Single[] Slope {
      get {
        return _Slope;
      }
    }
  
    private System.Single[] _KneeParameter;
    public System.Single[] MinKneeParameter;
    public System.Single[] MaxKneeParameter;
  
    public async Task FetchKneeParameter() {
      try {
        var tmp = await GetKneeParameter();
  
        _KneeParameter = tmp.Item1;
        if (tmp.Count > 1)
          MinKneeParameter = tmp.Item2;
        if (tmp.Count > 2)
          MaxKneeParameter = tmp.Item3;
        OnPropertyChanged("KneeParameter");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// K[1..n]. See class description for details.
    public System.Single[] KneeParameter {
      get {
        return _KneeParameter;
      }
      set {
        SetKneeParameter(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _DynamicGainFloor;
    public System.Single? MinDynamicGainFloor;
    public System.Single? MaxDynamicGainFloor;
  
    public async Task FetchDynamicGainFloor() {
      try {
        var tmp = await GetDynamicGainFloor();
  
        _DynamicGainFloor = tmp.Item1;
        if (tmp.Count > 1)
          MinDynamicGainFloor = tmp.Item2;
        if (tmp.Count > 2)
          MaxDynamicGainFloor = tmp.Item3;
        OnPropertyChanged("DynamicGainFloor");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Lowest allowed dynamic gain value. See class description for details.
    public System.Single? DynamicGainFloor {
      get {
        return _DynamicGainFloor;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDynamicGainFloor(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _DynamicGainCeiling;
    public System.Single? MinDynamicGainCeiling;
    public System.Single? MaxDynamicGainCeiling;
  
    public async Task FetchDynamicGainCeiling() {
      try {
        var tmp = await GetDynamicGainCeiling();
  
        _DynamicGainCeiling = tmp.Item1;
        if (tmp.Count > 1)
          MinDynamicGainCeiling = tmp.Item2;
        if (tmp.Count > 2)
          MaxDynamicGainCeiling = tmp.Item3;
        OnPropertyChanged("DynamicGainCeiling");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Highest allowed dynamic gain value. See class description for details.
    public System.Single? DynamicGainCeiling {
      get {
        return _DynamicGainCeiling;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDynamicGainCeiling(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaDynamicsCurve(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the number of curve segments. The return value indicates whether
    /// the value was successfully retrieved.
    public async Task<Arguments<System.Byte, System.Byte, System.Byte>> GetNSegments()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Byte n = default(System.Byte);
        System.Byte minN = default(System.Byte);
        System.Byte maxN = default(System.Byte);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out n);
          if (count == 1) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out minN);
          if (count == 2) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out maxN);
        } while (false);
    
        return new Arguments<System.Byte, System.Byte, System.Byte>(count, n, minN, maxN);
      }
    }
    
    /// Sets the number of curve segments. The return value indicates whether
    /// the data was successfully set. If this method increases the value of
    /// n, the data in properties Threshold, Slope, and KneeParameter of the
    /// new segment are by default set to the values of the previous segment.
    public async Task SetNSegments(System.Byte Slope)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt8(buffer, pos, Slope);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of Threshold values. The return value indicates whether
    /// the data was successfully retrieved.
    public async Task<Arguments<OcaDBr[], System.Single, System.Single>> GetThreshold()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        OcaDBr[] Threshold = default(OcaDBr[]);
        System.Single minThreshold = default(System.Single);
        System.Single maxThreshold = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecoderArray<OcaDBr>(OcaDBr.OCP1Decode)(p.data, pos, out Threshold);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minThreshold);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxThreshold);
        } while (false);
    
        return new Arguments<OcaDBr[], System.Single, System.Single>(count, Threshold, minThreshold, maxThreshold);
      }
    }
    
    /// Sets the list of Threshold values. The return value indicates whether
    /// the values were successfully set.
    public async Task SetThreshold(OcaDBr[] Threshold)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)Threshold.Length * 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<OcaDBr>(OCP1.EncodeClass<OcaDBr>())(buffer, pos, Threshold);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of Slope values. The return value indicates whether the
    /// list was successfully retrieved.
    public async Task<Arguments<System.Single[], System.Single[], System.Single[]>> GetSlope()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single[] slope = default(System.Single[]);
        System.Single[] minSlope = default(System.Single[]);
        System.Single[] maxSlope = default(System.Single[]);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out slope);
          if (count == 1) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out minSlope);
          if (count == 2) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out maxSlope);
        } while (false);
    
        return new Arguments<System.Single[], System.Single[], System.Single[]>(count, slope, minSlope, maxSlope);
      }
    }
    
    /// Sets the list of Slope values. The return value indicates whether the
    /// values were successfully set.
    public async Task SetSlope(System.Single[] slope)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)slope.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, slope);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of KneeParameter valuess. The return value indicates
    /// whether the list was successfully retrieved.
    public async Task<Arguments<System.Single[], System.Single[], System.Single[]>> GetKneeParameter()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single[] parameter = default(System.Single[]);
        System.Single[] minParameter = default(System.Single[]);
        System.Single[] maxParameter = default(System.Single[]);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out parameter);
          if (count == 1) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out minParameter);
          if (count == 2) break;
          pos = OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(p.data, pos, out maxParameter);
        } while (false);
    
        return new Arguments<System.Single[], System.Single[], System.Single[]>(count, parameter, minParameter, maxParameter);
      }
    }
    
    /// Sets the list of KneeParameter values. The return value indicates
    /// whether the values were successfully set.
    public async Task SetKneeParameter(System.Single[] parameter)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)parameter.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, parameter);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the DynamicGainCeiling property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDynamicGainCeiling()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single gain = default(System.Single);
        System.Single minGain = default(System.Single);
        System.Single maxGain = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out gain);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minGain);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxGain);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, gain, minGain, maxGain);
      }
    }
    
    /// Sets the value of the DynamicGainCeiling property. The return value
    /// indicates whether the data was successfully set.
    public async Task SetDynamicGainCeiling(System.Single gain)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, gain);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the DynamicGainFloor property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDynamicGainFloor()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Gain = default(System.Single);
        System.Single minGain = default(System.Single);
        System.Single maxGain = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Gain);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minGain);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxGain);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Gain, minGain, maxGain);
      }
    }
    
    /// Sets the value of the DynamicGainFloor property. The return value
    /// indicates whether the data was successfully set.
    public async Task SetDynamicGainFloor(System.Single Gain)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Gain);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "nSegments";
      if (id.PropertyIndex == 2)
        return "Threshold";
      if (id.PropertyIndex == 3)
        return "Slope";
      if (id.PropertyIndex == 4)
        return "KneeParameter";
      if (id.PropertyIndex == 5)
        return "DynamicGainFloor";
      if (id.PropertyIndex == 6)
        return "DynamicGainCeiling";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _nSegments = tmp;
          OnPropertyChanged("nSegments");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinnSegments = tmp;
          OnPropertyChanged("MinnSegments");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxnSegments = tmp;
          OnPropertyChanged("MaxnSegments");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaDBr[] tmp;
        OCP1.DecoderArray<OcaDBr>(OcaDBr.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Threshold = tmp;
          OnPropertyChanged("Threshold");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinThreshold = tmp;
          OnPropertyChanged("MinThreshold");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxThreshold = tmp;
          OnPropertyChanged("MaxThreshold");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Single[] tmp;
        OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Slope = tmp;
          OnPropertyChanged("Slope");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSlope = tmp;
          OnPropertyChanged("MinSlope");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSlope = tmp;
          OnPropertyChanged("MaxSlope");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Single[] tmp;
        OCP1.DecoderArray<System.Single>(OCP1.DecodeSingle)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _KneeParameter = tmp;
          OnPropertyChanged("KneeParameter");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinKneeParameter = tmp;
          OnPropertyChanged("MinKneeParameter");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxKneeParameter = tmp;
          OnPropertyChanged("MaxKneeParameter");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DynamicGainFloor = tmp;
          OnPropertyChanged("DynamicGainFloor");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDynamicGainFloor = tmp;
          OnPropertyChanged("MinDynamicGainFloor");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDynamicGainFloor = tmp;
          OnPropertyChanged("MaxDynamicGainFloor");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DynamicGainCeiling = tmp;
          OnPropertyChanged("DynamicGainCeiling");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDynamicGainCeiling = tmp;
          OnPropertyChanged("MinDynamicGainCeiling");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDynamicGainCeiling = tmp;
          OnPropertyChanged("MaxDynamicGainCeiling");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchnSegments());
      ret.Add(FetchThreshold());
      ret.Add(FetchSlope());
      ret.Add(FetchKneeParameter());
      ret.Add(FetchDynamicGainFloor());
      ret.Add(FetchDynamicGainCeiling());
  
      return ret;
    }
  
  }
  
  /// Multiwaveform signal generator with optional sweep capability.
  public class OcaSignalGenerator : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 17 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Frequency1;
    public System.Single? MinFrequency1;
    public System.Single? MaxFrequency1;
  
    public async Task FetchFrequency1() {
      try {
        var tmp = await GetFrequency1();
  
        _Frequency1 = tmp.Item1;
        if (tmp.Count > 1)
          MinFrequency1 = tmp.Item2;
        if (tmp.Count > 2)
          MaxFrequency1 = tmp.Item3;
        OnPropertyChanged("Frequency1");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Center frequency or sweep start frequency.
    public System.Single? Frequency1 {
      get {
        return _Frequency1;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetFrequency1(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Frequency2;
    public System.Single? MinFrequency2;
    public System.Single? MaxFrequency2;
  
    public async Task FetchFrequency2() {
      try {
        var tmp = await GetFrequency2();
  
        _Frequency2 = tmp.Item1;
        if (tmp.Count > 1)
          MinFrequency2 = tmp.Item2;
        if (tmp.Count > 2)
          MaxFrequency2 = tmp.Item3;
        OnPropertyChanged("Frequency2");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Sweep end frequency.
    public System.Single? Frequency2 {
      get {
        return _Frequency2;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetFrequency2(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Level;
    public System.Single? MinLevel;
    public System.Single? MaxLevel;
  
    public async Task FetchLevel() {
      try {
        var tmp = await GetLevel();
  
        _Level = tmp.Item1;
        if (tmp.Count > 1)
          MinLevel = tmp.Item2;
        if (tmp.Count > 2)
          MaxLevel = tmp.Item3;
        OnPropertyChanged("Level");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Output level in dB relative to device-defined zero level.
    public System.Single? Level {
      get {
        return _Level;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetLevel(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaWaveformType _Waveform;
  
    public async Task FetchWaveform() {
      try {
        var tmp = await GetWaveform();
  
        _Waveform = tmp;
        OnPropertyChanged("Waveform");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The waveform type this generator generates (e.g. sine, square, noise,
    /// etc.).
    public OcaWaveformType Waveform {
      get {
        return _Waveform;
      }
      set {
        SetWaveform(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaSweepType _SweepType;
  
    public async Task FetchSweepType() {
      try {
        var tmp = await GetSweepType();
  
        _SweepType = tmp;
        OnPropertyChanged("SweepType");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The sweep type of the signal generator: None for no sweep, linear or
    /// logarithmic if sweep is generated.
    public OcaSweepType SweepType {
      get {
        return _SweepType;
      }
      set {
        SetSweepType(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _SweepTime;
    public System.Single? MinSweepTime;
    public System.Single? MaxSweepTime;
  
    public async Task FetchSweepTime() {
      try {
        var tmp = await GetSweepTime();
  
        _SweepTime = tmp.Item1;
        if (tmp.Count > 1)
          MinSweepTime = tmp.Item2;
        if (tmp.Count > 2)
          MaxSweepTime = tmp.Item3;
        OnPropertyChanged("SweepTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Duration of sweep in seconds.
    public System.Single? SweepTime {
      get {
        return _SweepTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSweepTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Boolean? _SweepRepeat;
  
    public async Task FetchSweepRepeat() {
      try {
        var tmp = await GetSweepRepeat();
  
        _SweepRepeat = tmp;
        OnPropertyChanged("SweepRepeat");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Indicates whether the sweep is repeated (true) or is one-shot (false).
    public System.Boolean? SweepRepeat {
      get {
        return _SweepRepeat;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSweepRepeat(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Boolean? _Generating;
  
    public async Task FetchGenerating() {
      try {
        var tmp = await GetGenerating();
  
        _Generating = tmp;
        OnPropertyChanged("Generating");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that indicates whether the generator is producing
    /// output (true) or not (false).
    public System.Boolean? Generating {
      get {
        return _Generating;
      }
    }
  
  
  
    public OcaSignalGenerator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Frequency1 property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetFrequency1()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single frequency = default(System.Single);
        System.Single minFrequency = default(System.Single);
        System.Single maxFrequency = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out frequency);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minFrequency);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxFrequency);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, frequency, minFrequency, maxFrequency);
      }
    }
    
    /// Sets the value of the Frequency1 property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetFrequency1(System.Single frequency)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, frequency);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Frequency2 property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetFrequency2()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single frequency = default(System.Single);
        System.Single minFrequency = default(System.Single);
        System.Single maxFrequency = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out frequency);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minFrequency);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxFrequency);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, frequency, minFrequency, maxFrequency);
      }
    }
    
    /// Sets the value of the Frequency2 property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetFrequency2(System.Single frequency)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, frequency);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Level property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetLevel()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Level = default(System.Single);
        System.Single minLevel = default(System.Single);
        System.Single maxLevel = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Level);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minLevel);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxLevel);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Level, minLevel, maxLevel);
      }
    }
    
    /// Sets the value of the Level property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetLevel(System.Single Level)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Level);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Waveform property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaWaveformType> GetWaveform()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaWaveformType waveform;
      OCP1.DecoderEnum8<OcaWaveformType>(response.parameters.data, 0, out waveform);
      return waveform;
    }
    
    /// Sets the value of the Waveform property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetWaveform(OcaWaveformType waveform)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaWaveformType>(buffer, pos, waveform);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the SweepType property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaSweepType> GetSweepType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaSweepType sweepType;
      OCP1.DecoderEnum8<OcaSweepType>(response.parameters.data, 0, out sweepType);
      return sweepType;
    }
    
    /// Sets the value of the SweepType property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetSweepType(OcaSweepType sweepType)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaSweepType>(buffer, pos, sweepType);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the SweepTime property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetSweepTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single sweepTime = default(System.Single);
        System.Single minSweepTime = default(System.Single);
        System.Single maxSweepTime = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out sweepTime);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minSweepTime);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxSweepTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, sweepTime, minSweepTime, maxSweepTime);
      }
    }
    
    /// Sets the value of the SweepTime property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetSweepTime(System.Single sweepTime)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, sweepTime);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the SweepRepeat property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetSweepRepeat()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean sweepRepeat;
      OCP1.DecodeBoolean(response.parameters.data, 0, out sweepRepeat);
      return sweepRepeat;
    }
    
    /// Sets the value of the SweepRepeat property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetSweepRepeat(System.Boolean sweepRepeat)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, sweepRepeat);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Generating property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetGenerating()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean generating;
      OCP1.DecodeBoolean(response.parameters.data, 0, out generating);
      return generating;
    }
    
    /// Starts the signal generator. The return value indicates whether the
    /// signal generator was successfully started.
    public async Task Start()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 16), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Stops the signal generator. The return value indicates whether the
    /// signal generator was successfully stopped.
    public async Task Stop()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 17), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Frequency1";
      if (id.PropertyIndex == 2)
        return "Frequency2";
      if (id.PropertyIndex == 3)
        return "Level";
      if (id.PropertyIndex == 4)
        return "Waveform";
      if (id.PropertyIndex == 5)
        return "SweepType";
      if (id.PropertyIndex == 6)
        return "SweepTime";
      if (id.PropertyIndex == 7)
        return "SweepRepeat";
      if (id.PropertyIndex == 8)
        return "Generating";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Frequency1 = tmp;
          OnPropertyChanged("Frequency1");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinFrequency1 = tmp;
          OnPropertyChanged("MinFrequency1");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxFrequency1 = tmp;
          OnPropertyChanged("MaxFrequency1");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Frequency2 = tmp;
          OnPropertyChanged("Frequency2");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinFrequency2 = tmp;
          OnPropertyChanged("MinFrequency2");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxFrequency2 = tmp;
          OnPropertyChanged("MaxFrequency2");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Level = tmp;
          OnPropertyChanged("Level");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinLevel = tmp;
          OnPropertyChanged("MinLevel");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxLevel = tmp;
          OnPropertyChanged("MaxLevel");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaWaveformType tmp;
        OCP1.DecoderEnum8<OcaWaveformType>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Waveform = tmp;
          OnPropertyChanged("Waveform");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaSweepType tmp;
        OCP1.DecoderEnum8<OcaSweepType>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SweepType = tmp;
          OnPropertyChanged("SweepType");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SweepTime = tmp;
          OnPropertyChanged("SweepTime");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSweepTime = tmp;
          OnPropertyChanged("MinSweepTime");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSweepTime = tmp;
          OnPropertyChanged("MaxSweepTime");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SweepRepeat = tmp;
          OnPropertyChanged("SweepRepeat");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 8) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Generating = tmp;
          OnPropertyChanged("Generating");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchFrequency1());
      ret.Add(FetchFrequency2());
      ret.Add(FetchLevel());
      ret.Add(FetchWaveform());
      ret.Add(FetchSweepType());
      ret.Add(FetchSweepTime());
      ret.Add(FetchSweepRepeat());
      ret.Add(FetchGenerating());
  
      return ret;
    }
  
  }
  
  /// A set of one or more non-network signal inputs. Number of channels is
  /// set at construction time. This class has no native properties or
  /// methods - they are all inherited from OcaWorker and above. It is
  /// defined as a separate class as an aid to enumeration and signal flow
  /// definition.
  public class OcaSignalInput : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 18 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaSignalInput(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// A set of one or more non-network signal outputs. Number of channels is
  /// set at construction time. This class has no native properties or
  /// methods - they are all inherited from OcaWorker and above. It is
  /// defined as a separate class as an aid to enumeration and signal flow
  /// definition.
  public class OcaSignalOutput : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 19 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaSignalOutput(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// A temperature actuator. Works in Celsius.
  public class OcaTemperatureActuator : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 20 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Temperature;
    public System.Single? MinTemperature;
    public System.Single? MaxTemperature;
  
    public async Task FetchTemperature() {
      try {
        var tmp = await GetTemperature();
  
        _Temperature = tmp.Item1;
        if (tmp.Count > 1)
          MinTemperature = tmp.Item2;
        if (tmp.Count > 2)
          MaxTemperature = tmp.Item3;
        OnPropertyChanged("Temperature");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The temperature.
    public System.Single? Temperature {
      get {
        return _Temperature;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetTemperature(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaTemperatureActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Temperature property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetTemperature()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single temperature = default(System.Single);
        System.Single minTemperature = default(System.Single);
        System.Single maxTemperature = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out temperature);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTemperature);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTemperature);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, temperature, minTemperature, maxTemperature);
      }
    }
    
    /// Sets the value of the Temperature property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetTemperature(System.Single temperature)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, temperature);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Temperature";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Temperature = tmp;
          OnPropertyChanged("Temperature");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinTemperature = tmp;
          OnPropertyChanged("MinTemperature");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxTemperature = tmp;
          OnPropertyChanged("MaxTemperature");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchTemperature());
  
      return ret;
    }
  
  }
  
  /// Represents a function that turns on some kind of human-detectable
  /// indicator for purposes of device identification during network setup.
  /// Physical form of indicator is not defined by OCA, so it could be
  /// anything, e.g.  LED Foghorn Smoke emitter Little waving robot hand
  /// wearing white glove Jack-in-the-box popout et cetera 
  public class OcaIdentificationActuator : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 21 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Boolean? _active;
  
    public async Task Fetchactive() {
      try {
        var tmp = await GetActive();
  
        _active = tmp;
        OnPropertyChanged("active");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// True iff indicator is active.
    public System.Boolean? active {
      get {
        return _active;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetActive(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaIdentificationActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the current identification indicator activity state. The return
    /// value indicates whether the state was successfully retrieved.
    public async Task<System.Boolean> GetActive()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean active;
      OCP1.DecodeBoolean(response.parameters.data, 0, out active);
      return active;
    }
    
    /// Sets the Active state (i.e. value of the Active property). The return
    /// value indicates whether the state was successfully set.
    public async Task SetActive(System.Boolean active)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, active);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "active";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _active = tmp;
          OnPropertyChanged("active");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(Fetchactive());
  
      return ret;
    }
  
  }
  
  /// Actuator with no control parameters, used as a simple node to
  /// represent summations in block signal flows.
  public class OcaSummingPoint : OcaActuator
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 22 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
    public OcaSummingPoint(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// Abstract base class for weakly typed actuators.
  public class OcaBasicActuator : OcaActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaBasicActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// Basic boolean actuator.
  public class OcaBooleanActuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Boolean? _Setting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Boolean setting.
    public System.Boolean? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaBooleanActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the Setting property. The return value indicates whether the data
    /// was successfully retrieved.
    public async Task<System.Boolean> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean Setting;
      OCP1.DecodeBoolean(response.parameters.data, 0, out Setting);
      return Setting;
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.Boolean Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic int8 actuator.
  public class OcaInt8Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.SByte? _Setting;
    public System.SByte? MinSetting;
    public System.SByte? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int8 setting.
    public System.SByte? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaInt8Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.SByte, System.SByte, System.SByte>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.SByte Setting = default(System.SByte);
        System.SByte minSetting = default(System.SByte);
        System.SByte maxSetting = default(System.SByte);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt8(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeInt8(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeInt8(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.SByte, System.SByte, System.SByte>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.SByte Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeInt8(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic int16 actuator.
  public class OcaInt16Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 3 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Int16? _Setting;
    public System.Int16? MinSetting;
    public System.Int16? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int16 setting.
    public System.Int16? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaInt16Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Int16, System.Int16, System.Int16>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Int16 Setting = default(System.Int16);
        System.Int16 minSetting = default(System.Int16);
        System.Int16 maxSetting = default(System.Int16);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt16(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeInt16(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeInt16(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.Int16, System.Int16, System.Int16>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.Int16 Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeInt16(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic int32 actuator.
  public class OcaInt32Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 4 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Int32? _Setting;
    public System.Int32? MinSetting;
    public System.Int32? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int32 setting.
    public System.Int32? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaInt32Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Int32, System.Int32, System.Int32>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Int32 Setting = default(System.Int32);
        System.Int32 minSetting = default(System.Int32);
        System.Int32 maxSetting = default(System.Int32);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt32(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeInt32(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeInt32(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.Int32, System.Int32, System.Int32>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.Int32 Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeInt32(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic int64 actuator.
  public class OcaInt64Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 5 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Int64? _Setting;
    public System.Int64? MinSetting;
    public System.Int64? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int64 setting.
    public System.Int64? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaInt64Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Int64, System.Int64, System.Int64>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Int64 Setting = default(System.Int64);
        System.Int64 minSetting = default(System.Int64);
        System.Int64 maxSetting = default(System.Int64);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt64(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeInt64(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeInt64(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.Int64, System.Int64, System.Int64>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.Int64 Value)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeInt64(buffer, pos, Value);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic uint8 actuator.
  public class OcaUint8Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 6 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Byte? _Setting;
    public System.Byte? MinSetting;
    public System.Byte? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint8 setting.
    public System.Byte? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaUint8Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Byte, System.Byte, System.Byte>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Byte Setting = default(System.Byte);
        System.Byte minSetting = default(System.Byte);
        System.Byte maxSetting = default(System.Byte);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.Byte, System.Byte, System.Byte>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.Byte Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt8(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic uint16 actuator.
  public class OcaUint16Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 7 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt16? _Setting;
    public System.UInt16? MinSetting;
    public System.UInt16? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint16 setting.
    public System.UInt16? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaUint16Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.UInt16, System.UInt16, System.UInt16>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt16 Setting = default(System.UInt16);
        System.UInt16 minSetting = default(System.UInt16);
        System.UInt16 maxSetting = default(System.UInt16);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.UInt16, System.UInt16, System.UInt16>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the value of the Setting property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetSetting(System.UInt16 Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic uint32 actuator.
  public class OcaUint32Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 8 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt32? _Setting;
    public System.UInt32? MinSetting;
    public System.UInt32? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint32 setting.
    public System.UInt32? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaUint32Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.UInt32, System.UInt32, System.UInt32>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt32 Setting = default(System.UInt32);
        System.UInt32 minSetting = default(System.UInt32);
        System.UInt32 maxSetting = default(System.UInt32);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.UInt32, System.UInt32, System.UInt32>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.UInt32 Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic Uint64 actuator.
  public class OcaUint64Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 9 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt64? _Setting;
    public System.UInt64? MinSetting;
    public System.UInt64? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint64 setting.
    public System.UInt64? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaUint64Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Gain property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.UInt64, System.UInt64, System.UInt64>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt64 Setting = default(System.UInt64);
        System.UInt64 minSetting = default(System.UInt64);
        System.UInt64 maxSetting = default(System.UInt64);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt64(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeUInt64(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeUInt64(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.UInt64, System.UInt64, System.UInt64>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the value of the Level property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetSetting(System.UInt64 Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt64(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic float32 actuator.
  public class OcaFloat32Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 10 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Setting;
    public System.Single? MinSetting;
    public System.Single? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Float32 setting.
    public System.Single? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaFloat32Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Setting = default(System.Single);
        System.Single minSetting = default(System.Single);
        System.Single maxSetting = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the Setting property. The return value indicates whether the
    /// property was successfully set.
    public async Task SetSetting(System.Single Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// Basic Float64 actuator.
  public class OcaFloat64Actuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 11 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Double? _Setting;
    public System.Double? MinSetting;
    public System.Double? MaxSetting;
  
    public async Task FetchSetting() {
      try {
        var tmp = await GetSetting();
  
        _Setting = tmp.Item1;
        if (tmp.Count > 1)
          MinSetting = tmp.Item2;
        if (tmp.Count > 2)
          MaxSetting = tmp.Item3;
        OnPropertyChanged("Setting");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Float64 value.
    public System.Double? Setting {
      get {
        return _Setting;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSetting(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaFloat64Actuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Setting property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Double, System.Double, System.Double>> GetSetting()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Double Setting = default(System.Double);
        System.Double minSetting = default(System.Double);
        System.Double maxSetting = default(System.Double);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeDouble(p.data, pos, out Setting);
          if (count == 1) break;
          pos = OCP1.DecodeDouble(p.data, pos, out minSetting);
          if (count == 2) break;
          pos = OCP1.DecodeDouble(p.data, pos, out maxSetting);
        } while (false);
    
        return new Arguments<System.Double, System.Double, System.Double>(count, Setting, minSetting, maxSetting);
      }
    }
    
    /// Sets the value of the Level property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetSetting(System.Double Setting)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeDouble(buffer, pos, Setting);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Setting = tmp;
          OnPropertyChanged("Setting");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinSetting = tmp;
          OnPropertyChanged("MinSetting");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxSetting = tmp;
          OnPropertyChanged("MaxSetting");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSetting());
  
      return ret;
    }
  
  }
  
  /// String actuator.
  public class OcaStringActuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 12 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
    private System.UInt16? _MaxLen;
  
    public async Task FetchMaxLen() {
      try {
        var tmp = await GetMaxLen();
  
        _MaxLen = tmp;
        OnPropertyChanged("MaxLen");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Maximum string length that this object can accept.
    public System.UInt16? MaxLen {
      get {
        return _MaxLen;
      }
    }
  
  
  
    public OcaStringActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and max length of the Value property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<System.String> GetValue()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Value;
      OCP1.DecodeString(response.parameters.data, 0, out Value);
      return Value;
    }
    
    /// Sets the value of the Value property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetValue(System.String Value)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Value);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Value);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the maximum string length that this object can handle.
    public async Task<System.UInt16> GetMaxLen()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Len;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Len);
      return Len;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Setting";
      if (id.PropertyIndex == 2)
        return "MaxLen";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 2) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MaxLen = tmp;
          OnPropertyChanged("MaxLen");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchMaxLen());
  
      return ret;
    }
  
  }
  
  /// Bitstring actuator. Maximum bitstring length is 65,536 bits.
  public class OcaBitstringActuator : OcaBasicActuator
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 1, 1, 13 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private BitArray _Bitstring;
  
    public async Task FetchBitstring() {
      try {
        var tmp = await GetBitstring();
  
        _Bitstring = tmp;
        OnPropertyChanged("Bitstring");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The bitstring data.
    public BitArray Bitstring {
      get {
        return _Bitstring;
      }
    }
  
  
  
    public OcaBitstringActuator(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the number of bits in the string. The return value indicates
    /// whether the property was successfully gathered.
    public async Task<System.UInt16> GetNrBits()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 nrBits;
      OCP1.DecodeUInt16(response.parameters.data, 0, out nrBits);
      return nrBits;
    }
    
    /// Gets the bit value of the given bit. The return value indicates
    /// whether the property was successfully gathered.
    public async Task<System.Boolean> GetBit(System.UInt16 bitNr)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, bitNr);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean Value;
      OCP1.DecodeBoolean(response.parameters.data, 0, out Value);
      return Value;
    }
    
    /// Sets the bit value of the given bit. The return value indicates
    /// whether the property was successfully set.
    public async Task SetBit(System.UInt16 bitNr, System.Boolean Value)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, bitNr);
        pos = OCP1.EncodeBoolean(buffer, pos, Value);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the entire bitstring.The return value indicates whether the
    /// property was successfully gathered.
    public async Task<BitArray> GetBitstring()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      BitArray BitString;
      OCP1.DecodeBitstring(response.parameters.data, 0, out BitString);
      return BitString;
    }
    
    /// Sets the entire bitstring. The return value indicates whether the
    /// property was successfully set.
    public async Task SetBitstring(BitArray BitString)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 3;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBitstring(buffer, pos, BitString);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Bitstring";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Bitstring = tmp;
          OnPropertyChanged("Bitstring");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchBitstring());
  
      return ret;
    }
  
  }
  
  /// Abstract base class for all sensor classes.
  public class OcaSensor : OcaWorker
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaSensorReadingState _ReadingState;
  
    public async Task FetchReadingState() {
      try {
        var tmp = await GetReadingState();
  
        _ReadingState = tmp;
        OnPropertyChanged("ReadingState");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Enum that describes whether current reading value is valid and if not,
    /// why not. Readonly.
    public OcaSensorReadingState ReadingState {
      get {
        return _ReadingState;
      }
    }
  
  
  
    public OcaSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the current reading state of the sensor. The return value
    /// indicates whether the state was successfully retrived.
    public async Task<OcaSensorReadingState> GetReadingState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaSensorReadingState state;
      OCP1.DecoderEnum8<OcaSensorReadingState>(response.parameters.data, 0, out state);
      return state;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ReadingState";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaSensorReadingState tmp;
        OCP1.DecoderEnum8<OcaSensorReadingState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ReadingState = tmp;
          OnPropertyChanged("ReadingState");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReadingState());
  
      return ret;
    }
  
  }
  
  /// Signal level sensor.
  public class OcaLevelSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Reading;
    public System.Single? MinReading;
    public System.Single? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// dB reading.
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaLevelSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Reading = default(System.Single);
        System.Single minReading = default(System.Single);
        System.Single maxReading = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Child of OcaLevelSensor that returns an audio meter reading in dB
  /// relative to a known reference level, and whose value has been
  /// calculated by the selected averaging algorithm.
  public class OcaAudioLevelSensor : OcaLevelSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 2, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaLevelMeterLaw _Law;
  
    public async Task FetchLaw() {
      try {
        var tmp = await GetLaw();
  
        _Law = tmp;
        OnPropertyChanged("Law");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Enum that defines metering algorithm, including averaging
    /// characteristics and, in some cases, reference level. Readonly in some
    /// objects.
    public OcaLevelMeterLaw Law {
      get {
        return _Law;
      }
      set {
        SetLaw(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaAudioLevelSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Law property. The return value indicates whether
    /// the property was successfully retrieved.
    public async Task<OcaLevelMeterLaw> GetLaw()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaLevelMeterLaw law;
      OCP1.DecoderEnum8<OcaLevelMeterLaw>(response.parameters.data, 0, out law);
      return law;
    }
    
    /// Sets the value of the Law property. The return value indicates whether
    /// the property was successfully set. Only implemented for objects whose
    /// Law property is read/write.
    public async Task SetLaw(OcaLevelMeterLaw law)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaLevelMeterLaw>(buffer, pos, law);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Law";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 5) return;
      if (ID.DefLevel < 5)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaLevelMeterLaw tmp;
        OCP1.DecoderEnum8<OcaLevelMeterLaw>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Law = tmp;
          OnPropertyChanged("Law");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchLaw());
  
      return ret;
    }
  
  }
  
  /// Time interval sensor.
  public class OcaTimeIntervalSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 3 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Reading;
    public System.Single? MinReading;
    public System.Single? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Time interval reading.
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaTimeIntervalSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Reading = default(System.Single);
        System.Single minReading = default(System.Single);
        System.Single maxReading = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Frequency sensor.
  public class OcaFrequencySensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 4 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Reading;
    public System.Single? MinReading;
    public System.Single? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Frequency value.
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaFrequencySensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Reading = default(System.Single);
        System.Single minReading = default(System.Single);
        System.Single maxReading = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic temperature sensor.
  public class OcaTemperatureSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 5 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Reading;
    public System.Single? MinReading;
    public System.Single? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Temperature value (Celsius).
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaTemperatureSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Reading = default(System.Single);
        System.Single minReading = default(System.Single);
        System.Single maxReading = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Sensor for device identification mechanism. The idea of this mechanism
  /// is that there is some kind of control -- a pushbutton, for instance --
  /// that the user depresses to send a device identification event to the
  /// controller. Such mechanisms aid in the setup of networks.
  public class OcaIdentificationSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 6 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaIdentificationSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
    private readonly object IdentifyLock = new object();
    private event EventHandler _Identify;
    
    private void _IdentifyHandler(object sender, Parameters p) {
      var handler = _Identify;
    
      if (handler == null) return;
    
      handler(this, null);
    }
    
    /// Event that is emitted when someone actuates the device identification
    /// control.
    public event EventHandler Identify
    {
      add {
        lock (IdentifyLock) {
          if (_Identify == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(4, 1)), this._IdentifyHandler);
          }
          _Identify += value;
        }
      }
      remove {
        lock (IdentifyLock) {
          _Identify -= value;
          if (_Identify == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(4, 1)), this._IdentifyHandler);
          }
        }
      }
    }
  
  }
  
  /// Basic voltage sensor.
  public class OcaVoltageSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 7 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private System.Single? _Reading;
    public System.Single? MinReading;
    public System.Single? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Voltage value (volts).
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaVoltageSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Reading = default(System.Single);
        System.Single minReading = default(System.Single);
        System.Single maxReading = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic current sensor.
  public class OcaCurrentSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 8 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private System.Single? _Reading;
    public System.Single? MinReading;
    public System.Single? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Current value (amperes).
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaCurrentSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Reading = default(System.Single);
        System.Single minReading = default(System.Single);
        System.Single maxReading = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic impedance sensor. Value is complex (magnitude and phase).
  public class OcaImpedanceSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 10 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private OcaImpedance _Reading;
    public OcaImpedance MinReading;
    public OcaImpedance MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Impedance value (magnitude and phase).
    public OcaImpedance Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaImpedanceSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<OcaImpedance, OcaImpedance, OcaImpedance>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        OcaImpedance Reading = default(OcaImpedance);
        OcaImpedance minReading = default(OcaImpedance);
        OcaImpedance maxReading = default(OcaImpedance);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OcaImpedance.OCP1Decode(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OcaImpedance.OCP1Decode(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OcaImpedance.OCP1Decode(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<OcaImpedance, OcaImpedance, OcaImpedance>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Abstract base class for weakly typed sensors.
  public class OcaBasicSensor : OcaSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaBasicSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// Basic boolean sensor.
  public class OcaBooleanSensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Boolean? _Reading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Boolean reading.
    public System.Boolean? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaBooleanSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the Reading property. The return value indicates whether the data
    /// was successfully retrieved.
    public async Task<System.Boolean> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean Reading;
      OCP1.DecodeBoolean(response.parameters.data, 0, out Reading);
      return Reading;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic int8 sensor.
  public class OcaInt8Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.SByte? _Reading;
    public System.SByte? MinReading;
    public System.SByte? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int8 reading.
    public System.SByte? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaInt8Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.SByte, System.SByte, System.SByte>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.SByte Reading = default(System.SByte);
        System.SByte minReading = default(System.SByte);
        System.SByte maxReading = default(System.SByte);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt8(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeInt8(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeInt8(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.SByte, System.SByte, System.SByte>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic int16 sensor.
  public class OcaInt16Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 3 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Int16? _Reading;
    public System.Int16? MinReading;
    public System.Int16? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int16 reading.
    public System.Int16? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaInt16Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Int16, System.Int16, System.Int16>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Int16 Reading = default(System.Int16);
        System.Int16 minReading = default(System.Int16);
        System.Int16 maxReading = default(System.Int16);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt16(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeInt16(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeInt16(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Int16, System.Int16, System.Int16>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic int32 sensor.
  public class OcaInt32Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 4 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Int32? _Reading;
    public System.Int32? MinReading;
    public System.Int32? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int32 reading.
    public System.Int32? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaInt32Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Int32, System.Int32, System.Int32>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Int32 Reading = default(System.Int32);
        System.Int32 minReading = default(System.Int32);
        System.Int32 maxReading = default(System.Int32);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt32(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeInt32(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeInt32(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Int32, System.Int32, System.Int32>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic int64 sensor.
  public class OcaInt64Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 5 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Int64? _Reading;
    public System.Int64? MinReading;
    public System.Int64? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Int64 reading.
    public System.Int64? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaInt64Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Int64, System.Int64, System.Int64>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Int64 Reading = default(System.Int64);
        System.Int64 minReading = default(System.Int64);
        System.Int64 maxReading = default(System.Int64);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeInt64(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeInt64(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeInt64(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Int64, System.Int64, System.Int64>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic uint8 sensor.
  public class OcaUint8Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 6 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Byte? _Reading;
    public System.Byte? MinReading;
    public System.Byte? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint8 reading.
    public System.Byte? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaUint8Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Byte, System.Byte, System.Byte>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Byte Reading = default(System.Byte);
        System.Byte minReading = default(System.Byte);
        System.Byte maxReading = default(System.Byte);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeUInt8(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Byte, System.Byte, System.Byte>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic uint16 sensor.
  public class OcaUint16Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 7 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt16? _Reading;
    public System.UInt16? MinReading;
    public System.UInt16? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint16 reading.
    public System.UInt16? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaUint16Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.UInt16, System.UInt16, System.UInt16>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt16 Reading = default(System.UInt16);
        System.UInt16 minReading = default(System.UInt16);
        System.UInt16 maxReading = default(System.UInt16);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.UInt16, System.UInt16, System.UInt16>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic uint32 sensor.
  public class OcaUint32Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 8 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt32? _Reading;
    public System.UInt32? MinReading;
    public System.UInt32? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint32 reading.
    public System.UInt32? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaUint32Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.UInt32, System.UInt32, System.UInt32>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt32 Reading = default(System.UInt32);
        System.UInt32 minReading = default(System.UInt32);
        System.UInt32 maxReading = default(System.UInt32);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.UInt32, System.UInt32, System.UInt32>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic Uint64 sensor.
  public class OcaUint64Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 9 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt64? _Reading;
    public System.UInt64? MinReading;
    public System.UInt64? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint64 reading.
    public System.UInt64? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaUint64Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.UInt64, System.UInt64, System.UInt64>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt64 Reading = default(System.UInt64);
        System.UInt64 minReading = default(System.UInt64);
        System.UInt64 maxReading = default(System.UInt64);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt64(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeUInt64(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeUInt64(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.UInt64, System.UInt64, System.UInt64>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic float32 sensor.
  public class OcaFloat32Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 10 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Single? _Reading;
    public System.Single? MinReading;
    public System.Single? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Float32 reading.
    public System.Single? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaFloat32Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Reading = default(System.Single);
        System.Single minReading = default(System.Single);
        System.Single maxReading = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Basic Float64 sensor.
  public class OcaFloat64Sensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 11 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Double? _Reading;
    public System.Double? MinReading;
    public System.Double? MaxReading;
  
    public async Task FetchReading() {
      try {
        var tmp = await GetReading();
  
        _Reading = tmp.Item1;
        if (tmp.Count > 1)
          MinReading = tmp.Item2;
        if (tmp.Count > 2)
          MaxReading = tmp.Item3;
        OnPropertyChanged("Reading");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Uint64 reading.
    public System.Double? Reading {
      get {
        return _Reading;
      }
    }
  
  
  
    public OcaFloat64Sensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value and limits of the Reading property. The return value
    /// indicates whether the data was successfully retrieved.
    public async Task<Arguments<System.Double, System.Double, System.Double>> GetReading()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Double Reading = default(System.Double);
        System.Double minReading = default(System.Double);
        System.Double maxReading = default(System.Double);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeDouble(p.data, pos, out Reading);
          if (count == 1) break;
          pos = OCP1.DecodeDouble(p.data, pos, out minReading);
          if (count == 2) break;
          pos = OCP1.DecodeDouble(p.data, pos, out maxReading);
        } while (false);
    
        return new Arguments<System.Double, System.Double, System.Double>(count, Reading, minReading, maxReading);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Reading";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Reading = tmp;
          OnPropertyChanged("Reading");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinReading = tmp;
          OnPropertyChanged("MinReading");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxReading = tmp;
          OnPropertyChanged("MaxReading");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchReading());
  
      return ret;
    }
  
  }
  
  /// Text string sensor.
  public class OcaStringSensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 12 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.String _String;
  
    public async Task FetchString() {
      try {
        var tmp = await GetString();
  
        _String = tmp;
        OnPropertyChanged("String");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The string.
    public System.String String {
      get {
        return _String;
      }
    }
  
    private System.UInt16? _MaxLen;
  
    public async Task FetchMaxLen() {
      try {
        var tmp = await GetMaxLen();
  
        _MaxLen = tmp;
        OnPropertyChanged("MaxLen");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Maximum length of the returned string. May be readonly in some
    /// implementations.
    public System.UInt16? MaxLen {
      get {
        return _MaxLen;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetMaxLen(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaStringSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the entire string. Return status indicates success or failure of
    /// the retrieval.
    public async Task<System.String> GetString()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String String;
      OCP1.DecodeString(response.parameters.data, 0, out String);
      return String;
    }
    
    /// Gets the maximum number of bytes that may be returned. Returned status
    /// indicates success or failure of the retrieval.
    public async Task<System.UInt16> GetMaxLen()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 maxLen;
      OCP1.DecodeUInt16(response.parameters.data, 0, out maxLen);
      return maxLen;
    }
    
    /// Sets the maximum number of bytes that the object may return. Returned
    /// status indicates success or failure of the set.
    public async Task SetMaxLen(System.UInt16 maxLen)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, maxLen);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "String";
      if (id.PropertyIndex == 2)
        return "MaxLen";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _String = tmp;
          OnPropertyChanged("String");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MaxLen = tmp;
          OnPropertyChanged("MaxLen");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchString());
      ret.Add(FetchMaxLen());
  
      return ret;
    }
  
  }
  
  /// Bit string sensor.
  public class OcaBitstringSensor : OcaBasicSensor
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 2, 1, 13 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private BitArray _BitString;
  
    public async Task FetchBitString() {
      try {
        var tmp = await GetBitString();
  
        _BitString = tmp;
        OnPropertyChanged("BitString");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The bitstring.
    public BitArray BitString {
      get {
        return _BitString;
      }
    }
  
  
  
    public OcaBitstringSensor(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the number of bits of the bitmask data. Returned status indicates
    /// success or failure of the retrieval.
    public async Task<System.UInt16> GetNrBits()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 NrBits;
      OCP1.DecodeUInt16(response.parameters.data, 0, out NrBits);
      return NrBits;
    }
    
    /// Gets the value of the given bit. Return status indicates success or
    /// failure of the retrieval.
    public async Task<System.Byte> GetBit(System.UInt16 bitNr)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, bitNr);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte bit;
      OCP1.DecodeUInt8(response.parameters.data, 0, out bit);
      return bit;
    }
    
    /// Gets the entire bitstring. Return status indicates success or failure
    /// of the retrieval.
    public async Task<BitArray> GetBitString()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(5, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      BitArray BitString;
      OCP1.DecodeBitstring(response.parameters.data, 0, out BitString);
      return BitString;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 5) return null;
      if (id.DefLevel < 5) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "BitString";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _BitString = tmp;
          OnPropertyChanged("BitString");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchBitString());
  
      return ret;
    }
  
  }
  
  /// A block is an object with three aspects: - It can contain other
  /// blocks. - It can contain workers. - It can contain agents. - It can
  /// contain data networks. - It can contain application networks. - It has
  /// a signal flow topology. We refer to an object inside a block as a
  /// member of that block. We refer to the block which contains an object
  /// as the object's container.1 Normally, a block contains a set of
  /// members that together function as a processing unit -- for example, a
  /// crossover channel or mixer strip.
  public class OcaBlock : OcaWorker
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This is a
    /// class property instead of an object property. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 3 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt32? _Type;
  
    public async Task FetchType() {
      try {
        var tmp = await GetBlockType();
  
        _Type = tmp;
        OnPropertyChanged("Type");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Readonly block type. For statically-defined blocks, this value is a
    /// Uint32 with a value corresponding to the unique configuration of this
    /// block. For dynamically-defined blocks, this value is the object number
    /// of the block's factory. For the root block, the value of this property
    /// is 1.
    public System.UInt32? Type {
      get {
        return _Type;
      }
    }
  
    private OcaObjectIdentification[] _Members;
  
    public async Task FetchMembers() {
      try {
        var tmp = await GetMembers();
  
        _Members = tmp;
        OnPropertyChanged("Members");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of members in the block.
    public OcaObjectIdentification[] Members {
      get {
        return _Members;
      }
    }
  
    private Dictionary<System.UInt16, OcaSignalPath> _SignalPaths;
  
    public async Task FetchSignalPaths() {
      try {
        var tmp = await GetSignalPaths();
  
        _SignalPaths = tmp;
        OnPropertyChanged("SignalPaths");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of signal paths in the block.
    public Dictionary<System.UInt16, OcaSignalPath> SignalPaths {
      get {
        return _SignalPaths;
      }
    }
  
    private System.UInt16? _MostRecentParamSetIdentifier;
  
    public async Task FetchMostRecentParamSetIdentifier() {
      try {
        var tmp = await GetMostRecentParamSetIdentifier();
  
        _MostRecentParamSetIdentifier = tmp;
        OnPropertyChanged("MostRecentParamSetIdentifier");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Library volume identifier of the paramset most recently applied to
    /// this block.
    public System.UInt16? MostRecentParamSetIdentifier {
      get {
        return _MostRecentParamSetIdentifier;
      }
    }
  
    private OcaGlobalBlockTypeIdentifier _GlobalType;
  
    public async Task FetchGlobalType() {
      try {
        var tmp = await GetGlobalType();
  
        _GlobalType = tmp;
        OnPropertyChanged("GlobalType");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Global block type identifier for reusable blocks. Added in version 2
    /// of this class.
    public OcaGlobalBlockTypeIdentifier GlobalType {
      get {
        return _GlobalType;
      }
    }
  
    private Dictionary<System.UInt32, System.UInt32> _ONoMap;
  
    public async Task FetchONoMap() {
      try {
        var tmp = await GetONoMap();
  
        _ONoMap = tmp;
        OnPropertyChanged("ONoMap");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// For blocks constructed by factories. Map that indicates the actual
    /// ONos allocated to the constructing OcaBlockFactory's prototype ONos.
    /// Key is prototype ONo, value is actual ONo. Added in version 2 of this
    /// class.
    public Dictionary<System.UInt32, System.UInt32> ONoMap {
      get {
        return _ONoMap;
      }
    }
  
  
  
    public OcaBlock(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the block type. For statically-defined blocks, the block type is
    /// a Uint32 with a value corresponding to the unique configuration of
    /// this block. For dynamically-defined blocks, the block type is the
    /// object number of the block's factory. For the root block, the value of
    /// this property is 1.
    public async Task<System.UInt32> GetBlockType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 Type;
      OCP1.DecodeUInt32(response.parameters.data, 0, out Type);
      return Type;
    }
    
    /// Invokes a factory to construct an instance of the given class, then
    /// adds it to the block. The return value indicates whether the member
    /// was successfully created and added.
    public async Task<System.UInt32> ConstructMemberUsingFactory(System.UInt32 FactoryONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, FactoryONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 ObjectNumber;
      OCP1.DecodeUInt32(response.parameters.data, 0, out ObjectNumber);
      return ObjectNumber;
    }
    
    /// Removes a member from the block and destroys the object. . Deletes all
    /// signal paths attached to its ports. The return value indicates whether
    /// the member was successfully removed and destroyed.
    public async Task DeleteMember(System.UInt32 ObjectNumber)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ObjectNumber);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of block members. Does not recurse inner blocks. Each
    /// inner block is included in the returned list as a single object -- its
    /// contents are not enumerated. The return value indicates whether the
    /// list was successfully retrieved.
    public async Task<OcaObjectIdentification[]> GetMembers()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaObjectIdentification[] Members;
      OCP1.DecoderArray<OcaObjectIdentification>(OcaObjectIdentification.OCP1Decode)(response.parameters.data, 0, out Members);
      return Members;
    }
    
    /// Gets the list of block members. Recurses inner blocks. Each inner
    /// block is included in the returned list as a single object, amd its
    /// contents are enumerated. The return value indicates whether the list
    /// was successfully retrieved.
    public async Task<OcaBlockMember[]> GetMembersRecursive()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaBlockMember[] Members;
      OCP1.DecoderArray<OcaBlockMember>(OcaBlockMember.OCP1Decode)(response.parameters.data, 0, out Members);
      return Members;
    }
    
    /// Adds a signal path to the block. The return value indicates whether
    /// the signal path was successfully added.
    public async Task<System.UInt16> AddSignalPath(OcaSignalPath Path)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += Path.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaSignalPath>()(buffer, pos, Path);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Index;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Index);
      return Index;
    }
    
    /// Deletes a signal path from the block. The return value indicates
    /// whether the signal path was successfully added.
    public async Task DeleteSignalPath(System.UInt16 Index)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the map of signal paths in the block. Does not recurse inner
    /// blocks. The return value indicates whether the list was successfully
    /// retrieved.
    public async Task<Dictionary<System.UInt16, OcaSignalPath>> GetSignalPaths()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, OcaSignalPath> Members;
      OCP1.DecoderMap<System.UInt16, OcaSignalPath>(OCP1.DecodeUInt16, OcaSignalPath.OCP1Decode)(response.parameters.data, 0, out Members);
      return Members;
    }
    
    /// Gets the mapof signal paths in the block. Recurses inner blocks. The
    /// return value indicates whether the list was successfully retrieved.
    public async Task<Dictionary<System.UInt16, OcaSignalPath>> GetSignalPathsRecursive()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, OcaSignalPath> Members;
      OCP1.DecoderMap<System.UInt16, OcaSignalPath>(OCP1.DecodeUInt16, OcaSignalPath.OCP1Decode)(response.parameters.data, 0, out Members);
      return Members;
    }
    
    /// Gets the identifier of the paramset most recently applied to this
    /// block.
    public async Task<System.UInt16> GetMostRecentParamSetIdentifier()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Identifier;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Identifier);
      return Identifier;
    }
    
    /// Applies the referenced paramset to this block, and sets the
    /// MostRecentParamSet property. The return value indicates whether the
    /// paramset was successfully applied.
    public async Task<System.UInt16> ApplyParamSet()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Identifier;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Identifier);
      return Identifier;
    }
    
    /// Returns a paramset library volume data block which represents the
    /// current state of the block -- i.e. a "snapshot".
    public async Task<OcaLibVolData_ParamSet> GetCurrentParamSetData()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaLibVolData_ParamSet Data;
      OcaLibVolData_ParamSet.OCP1Decode(response.parameters.data, 0, out Data);
      return Data;
    }
    
    /// Stores a paramset library volume data block which represents the
    /// current state of the block ("snapshot") in the given library. Replaces
    /// the library volume at the specified LibVolIdentifier.
    public async Task StoreCurrentParamSetData(System.UInt16 LibVolIdentifier)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, LibVolIdentifier);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the global blocktype. The return value indicates whether the type
    /// was successfully retrieved. If this block has no global blocktype, the
    /// Authority field of the returned GlobalType parameter will be zero.
    /// Added in version 2 of this class.
    public async Task<OcaGlobalBlockTypeIdentifier> GetGlobalType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaGlobalBlockTypeIdentifier GlobalType;
      OcaGlobalBlockTypeIdentifier.OCP1Decode(response.parameters.data, 0, out GlobalType);
      return GlobalType;
    }
    
    /// Gets the block's ONo map. The return value indicates whether the map
    /// was successfully retrieved. Added in version 2 of this class.
    public async Task<Dictionary<System.UInt32, System.UInt32>> GetONoMap()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 16), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt32, System.UInt32> ONoMap;
      OCP1.DecoderMap<System.UInt32, System.UInt32>(OCP1.DecodeUInt32, OCP1.DecodeUInt32)(response.parameters.data, 0, out ONoMap);
      return ONoMap;
    }
    
    /// Returns object identifications of all objects in the block that match
    /// the given Role search string and Class ID. Return value indicates
    /// whether the method succeeded. Added in version 2 of this class.
    public async Task<OcaObjectSearchResult[]> FindObjectsByRole(System.String SearchName, OcaStringComparisonType NameComparisonType, System.UInt16[] SearchClassID, OcaObjectSearchResultFlags ResultFlags)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(SearchName);
        bytes += 1;
        bytes += OCP1.EncodedLengthArray<System.UInt16>(OCP1.EncodedLengthUInt16)(SearchClassID);
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, SearchName);
        pos = OCP1.EncoderEnum8<OcaStringComparisonType>(buffer, pos, NameComparisonType);
        pos = OCP1.EncoderArray<System.UInt16>(OCP1.EncodeUInt16)(buffer, pos, SearchClassID);
        pos = OCP1.EncoderEnum16<OcaObjectSearchResultFlags>(buffer, pos, ResultFlags);
      
        p = new Parameters(4, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 17), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaObjectSearchResult[] Result;
      OCP1.DecoderArray<OcaObjectSearchResult>(OcaObjectSearchResult.OCP1Decode)(response.parameters.data, 0, out Result);
      return Result;
    }
    
    /// Returns block member descriptors of all objects in the block and all
    /// contained blocks that match the given Role search string and Class ID.
    /// Added in version 2 of this class.
    public async Task<OcaObjectSearchResult[]> FindObjectsByRoleRecursive(System.String SearchName, OcaStringComparisonType NameComparisonType, System.UInt16[] SearchClassID, OcaObjectSearchResultFlags ResultFlags)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(SearchName);
        bytes += 1;
        bytes += OCP1.EncodedLengthArray<System.UInt16>(OCP1.EncodedLengthUInt16)(SearchClassID);
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, SearchName);
        pos = OCP1.EncoderEnum8<OcaStringComparisonType>(buffer, pos, NameComparisonType);
        pos = OCP1.EncoderArray<System.UInt16>(OCP1.EncodeUInt16)(buffer, pos, SearchClassID);
        pos = OCP1.EncoderEnum16<OcaObjectSearchResultFlags>(buffer, pos, ResultFlags);
      
        p = new Parameters(4, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 18), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaObjectSearchResult[] Result;
      OCP1.DecoderArray<OcaObjectSearchResult>(OcaObjectSearchResult.OCP1Decode)(response.parameters.data, 0, out Result);
      return Result;
    }
    
    /// Returns object identifications of all objects with the given name
    /// path. Added in version 2 of this class.
    public async Task<OcaObjectSearchResult[]> FindObjectsByPath(System.String[] SearchPath, OcaObjectSearchResultFlags ResultFlags)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthArray<System.String>(OCP1.EncodedLengthString)(SearchPath);
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.String>(OCP1.EncodeString)(buffer, pos, SearchPath);
        pos = OCP1.EncoderEnum16<OcaObjectSearchResultFlags>(buffer, pos, ResultFlags);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 20), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaObjectSearchResult[] Result;
      OCP1.DecoderArray<OcaObjectSearchResult>(OcaObjectSearchResult.OCP1Decode)(response.parameters.data, 0, out Result);
      return Result;
    }
    
    /// Returns block member descriptors of all objects in the block and all
    /// contained blocks that match the given Label search string and Class
    /// ID. Added in version 2 of this class.
    public async Task<OcaObjectSearchResult[]> FindObjectsByLabelRecursive(System.String SearchName, OcaStringComparisonType NameComparisonType, System.UInt16[] SearchClassID, OcaObjectSearchResultFlags ResultFlags)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(SearchName);
        bytes += 1;
        bytes += OCP1.EncodedLengthArray<System.UInt16>(OCP1.EncodedLengthUInt16)(SearchClassID);
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, SearchName);
        pos = OCP1.EncoderEnum8<OcaStringComparisonType>(buffer, pos, NameComparisonType);
        pos = OCP1.EncoderArray<System.UInt16>(OCP1.EncodeUInt16)(buffer, pos, SearchClassID);
        pos = OCP1.EncoderEnum16<OcaObjectSearchResultFlags>(buffer, pos, ResultFlags);
      
        p = new Parameters(4, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 19), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaObjectSearchResult[] Result;
      OCP1.DecoderArray<OcaObjectSearchResult>(OcaObjectSearchResult.OCP1Decode)(response.parameters.data, 0, out Result);
      return Result;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Type";
      if (id.PropertyIndex == 2)
        return "Members";
      if (id.PropertyIndex == 3)
        return "SignalPaths";
      if (id.PropertyIndex == 4)
        return "MostRecentParamSetIdentifier";
      if (id.PropertyIndex == 5)
        return "GlobalType";
      if (id.PropertyIndex == 6)
        return "ONoMap";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Type = tmp;
          OnPropertyChanged("Type");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaObjectIdentification[] tmp;
        OCP1.DecoderArray<OcaObjectIdentification>(OcaObjectIdentification.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Members = tmp;
          OnPropertyChanged("Members");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        Dictionary<System.UInt16, OcaSignalPath> tmp;
        OCP1.DecoderMap<System.UInt16, OcaSignalPath>(OCP1.DecodeUInt16, OcaSignalPath.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SignalPaths = tmp;
          OnPropertyChanged("SignalPaths");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MostRecentParamSetIdentifier = tmp;
          OnPropertyChanged("MostRecentParamSetIdentifier");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaGlobalBlockTypeIdentifier tmp;
        OcaGlobalBlockTypeIdentifier.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _GlobalType = tmp;
          OnPropertyChanged("GlobalType");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        Dictionary<System.UInt32, System.UInt32> tmp;
        OCP1.DecoderMap<System.UInt32, System.UInt32>(OCP1.DecodeUInt32, OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ONoMap = tmp;
          OnPropertyChanged("ONoMap");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchType());
      ret.Add(FetchMembers());
      ret.Add(FetchSignalPaths());
      ret.Add(FetchMostRecentParamSetIdentifier());
      ret.Add(FetchGlobalType());
      ret.Add(FetchONoMap());
  
      return ret;
    }
  
  }
  
  /// Factory to create custom block instances. Used only in reconfigurable
  /// devices. The idea is that you instantiate a factory once, populate it
  /// with proto-objects and proto-signal paths, then use it subsequently to
  /// instantiate identical blocks. In this context, proto-object means a
  /// prototype of a block member. Unbound objects are identified by
  /// proto-object numbers (PONo's) instead of actual object numbers. PONos
  /// are unique within the factory, and are converted to globally unique
  /// object numbers ONos) in all new block instances that the factory
  /// builds. Correspondingly, proto-signal path means a signal path
  /// expressed in terms of PONos rather than ONos. When the factory
  /// constructs a block, it converts all of its unbound signal paths to
  /// normal (bound) signal paths by mapping its PONos into ONos. The
  /// factory also holds a list of proto-blockports which are OcaPorts that
  /// are allocated to new blocks the factory builds. As well, the
  /// proto-objects in the factory may contain lists of their own
  /// proto-ports. Together, the factory's proto-ports and its members'
  /// proto-ports are used to define the factory's set of proto-signal
  /// paths. Factories may be predefined at time of device manufacture, or
  /// constructed "on the fly" by controllers. To create a factory, the
  /// controller calls a block's CreateMember(...) method with the ClassID
  /// of this class (OcaBlockFactory). Factories ignore which block creates
  /// them, so it makes no difference which block's CreateMember(...) method
  /// is used. It will usually make the most sense to use the Root Block's
  /// method. To add proto-objects, proto-ports, and proto-signal paths to a
  /// block factory, the controller calls the factory's
  /// DefineProtoMember(...), DefineProtoPort(...), and
  /// DefineProtoSignalPath(...) methods, respectively.
  public class OcaBlockFactory : OcaWorker
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 4 };
  
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaProtoPort[] _ProtoPorts;
  
    public async Task FetchProtoPorts() {
      try {
        var tmp = await GetProtoPorts();
  
        _ProtoPorts = tmp;
        OnPropertyChanged("ProtoPorts");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of proto-ports for built objects. The factory itself has no
    /// ports.
    public OcaProtoPort[] ProtoPorts {
      get {
        return _ProtoPorts;
      }
    }
  
    private OcaProtoObjectIdentification[] _ProtoMembers;
  
    public async Task FetchProtoMembers() {
      try {
        var tmp = await GetProtoMembers();
  
        _ProtoMembers = tmp;
        OnPropertyChanged("ProtoMembers");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of prot-object identifiers of proto-members in the block.
    public OcaProtoObjectIdentification[] ProtoMembers {
      get {
        return _ProtoMembers;
      }
    }
  
    private Dictionary<System.UInt16, OcaProtoSignalPath> _ProtoSignalPaths;
  
    public async Task FetchProtoSignalPaths() {
      try {
        var tmp = await GetProtoSignalPaths();
  
        _ProtoSignalPaths = tmp;
        OnPropertyChanged("ProtoSignalPaths");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of proto-signal paths in the block.
    public Dictionary<System.UInt16, OcaProtoSignalPath> ProtoSignalPaths {
      get {
        return _ProtoSignalPaths;
      }
    }
  
    private OcaGlobalBlockTypeIdentifier _GlobalType;
  
    public async Task FetchGlobalType() {
      try {
        var tmp = await GetGlobalType();
  
        _GlobalType = tmp;
        OnPropertyChanged("GlobalType");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Global block type identifier for reusable blocks. Added in version 2
    /// of this class.
    public OcaGlobalBlockTypeIdentifier GlobalType {
      get {
        return _GlobalType;
      }
      set {
        SetGlobalType(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaBlockFactory(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Defines a proto-port in the factory. If proto-port already exists, it
    /// is replaced with the one from this call. The return value indicates
    /// whether the proto-port was successfully added.
    public async Task<OcaProtoPortID> DefineProtoPort(System.String name, OcaPortMode portmode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(name);
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, name);
        pos = OCP1.EncoderEnum8<OcaPortMode>(buffer, pos, portmode);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaProtoPortID id;
      OcaProtoPortID.OCP1Decode(response.parameters.data, 0, out id);
      return id;
    }
    
    /// Deletes a proto-port from the factory. The return value indicates
    /// whether the proto-port was successfully deleted.
    public async Task UndefineProtoPort(OcaProtoPortID ProtoPortID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 3;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaProtoPortID>()(buffer, pos, ProtoPortID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the factory's list of proto-ports. The return value indicates
    /// whether the list was successfully retrieved.
    public async Task<OcaProtoPort[]> GetProtoPorts()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaProtoPort[] Ports;
      OCP1.DecoderArray<OcaProtoPort>(OcaProtoPort.OCP1Decode)(response.parameters.data, 0, out Ports);
      return Ports;
    }
    
    /// Defines a proto-member which will be instantiated by a specified
    /// factory when the block is built. The return value indicates whether
    /// the proto-member was successfully defined.
    public async Task<System.UInt32> DefineProtoMemberUsingFactory(System.UInt32 FactoryONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, FactoryONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 ProtoObjectNumber;
      OCP1.DecodeUInt32(response.parameters.data, 0, out ProtoObjectNumber);
      return ProtoObjectNumber;
    }
    
    /// Deletes a proto-member from the factory. Deletes all proto-signal
    /// paths attached to its ports. The return value indicates whether the
    /// member was successfully deleted.
    public async Task UndefineProtoMember(System.UInt32 ProtoObjectNumber)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ProtoObjectNumber);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the factory's list of proto-members. Does not recurse inner
    /// proto-blocks. The return value indicates whether the list was
    /// successfully retrieved.
    public async Task<OcaProtoObjectIdentification[]> GetProtoMembers()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaProtoObjectIdentification[] Members;
      OCP1.DecoderArray<OcaProtoObjectIdentification>(OcaProtoObjectIdentification.OCP1Decode)(response.parameters.data, 0, out Members);
      return Members;
    }
    
    /// Defines a proto-signal path in the factory. The return value indicates
    /// whether the proto-signal path was successfully defined.
    public async Task<System.UInt16> DefineProtoSignalPath(OcaProtoSignalPath Path)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += Path.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaProtoSignalPath>()(buffer, pos, Path);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Index;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Index);
      return Index;
    }
    
    /// Deletes a proto-signal path from the factory. The return value
    /// indicates whether the signal path was successfully added.
    public async Task<System.UInt16> UndefineProtoSignalPath()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Index;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Index);
      return Index;
    }
    
    /// Gets the factory's list of proto-signal paths. Map key is proto-signal
    /// path ID. Does not recurse inner proto-blocks. The return value
    /// indicates whether the list was successfully retrieved.
    public async Task<Dictionary<System.UInt16, OcaProtoSignalPath>> GetProtoSignalPaths()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, OcaProtoSignalPath> Members;
      OCP1.DecoderMap<System.UInt16, OcaProtoSignalPath>(OCP1.DecodeUInt16, OcaProtoSignalPath.OCP1Decode)(response.parameters.data, 0, out Members);
      return Members;
    }
    
    /// Gets the global type identifier for blocks created by this factory.
    /// The return value indicates whether the identifier was successfully
    /// retrieved. Added in version 2 of this class.
    public async Task<OcaGlobalBlockTypeIdentifier> GetGlobalType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaGlobalBlockTypeIdentifier GlobalType;
      OcaGlobalBlockTypeIdentifier.OCP1Decode(response.parameters.data, 0, out GlobalType);
      return GlobalType;
    }
    
    /// Sets the global type identifier for blocks created by this factory.
    /// The return value indicates whether the identifier was successfully
    /// set. Added in version 2 of this class.
    public async Task SetGlobalType(OcaGlobalBlockTypeIdentifier GlobalType)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += GlobalType.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaGlobalBlockTypeIdentifier>()(buffer, pos, GlobalType);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ProtoPorts";
      if (id.PropertyIndex == 2)
        return "ProtoMembers";
      if (id.PropertyIndex == 3)
        return "ProtoSignalPaths";
      if (id.PropertyIndex == 4)
        return "GlobalType";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _ProtoPorts = tmp;
          OnPropertyChanged("ProtoPorts");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaProtoObjectIdentification[] tmp;
        OCP1.DecoderArray<OcaProtoObjectIdentification>(OcaProtoObjectIdentification.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ProtoMembers = tmp;
          OnPropertyChanged("ProtoMembers");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        Dictionary<System.UInt16, OcaProtoSignalPath> tmp;
        OCP1.DecoderMap<System.UInt16, OcaProtoSignalPath>(OCP1.DecodeUInt16, OcaProtoSignalPath.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ProtoSignalPaths = tmp;
          OnPropertyChanged("ProtoSignalPaths");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaGlobalBlockTypeIdentifier tmp;
        OcaGlobalBlockTypeIdentifier.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _GlobalType = tmp;
          OnPropertyChanged("GlobalType");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchProtoPorts());
      ret.Add(FetchProtoMembers());
      ret.Add(FetchProtoSignalPaths());
      ret.Add(FetchGlobalType());
  
      return ret;
    }
  
  }
  
  /// A matrix is a rectangular array of identical objects ("members") that
  /// is coordinate addressable and has sets of common input and output
  /// ports. The matrix host does not instantiate these objects, but instead
  /// mediates the coordinate addressing, implements the common input and
  /// output ports, and provdes certain other aggregate functions. Matrix
  /// members may be workers (including blocks), or agents. All members of a
  /// matrix must be of the same class. No object may belong to more than
  /// one matrix at a time. No object may appear more than once in a given
  /// matrix. The complete model of an OCA matrix consists of: 1. One
  /// instance of OcaMatrix. 2. (N x M) members, where each member is an
  /// instance of a worker or agent class. For any given matrix, this class
  /// must be the same for all members, and is referred to as the member
  /// class. Members are sometimes referred to as cells of the matrix. 3.
  /// One additional instance of the member class, called the matrix proxy.
  /// Thus, the OcaMatrix instance is a container for the two-dimensional
  /// collection of its members. Once a matrix is set up, the controller may
  /// get and set member properties by the following procedures: Get To get
  /// a property value of member (x1, y1): 1. Controller calls
  /// OcaMatrix.SetXY(x1, y1). This action: - locks the OcaMatrix instance,
  /// and - posts x1 and y1 as coordinates of the object whose property
  /// value is to be retrieved. 2. Controller calls the matrix proxy's Get
  /// method for the property value desired. This action causes the
  /// OcaMatrix instance to: - decode the posted x1 and y1 values into a
  /// member ONo. - call the given Get method for the object identified by
  /// the decoded ONo. - aggregate the OcaResult from each Get call into a
  /// consolidated OcaResult. - unlock the OcaMatrix instance. - return the
  /// consolidated OcaResult to the controller. Set  To set a property value
  /// of member (x1, y1), or of row (0, y1) or column (x1, 0) or whole
  /// matrix (0,0) 1. Controller calls OcaMatrix.SetXY(x1, y1). This action:
  /// - locks the OcaMatrix instance, and - posts x1 and y1 as coordinates
  /// of the object whose property value is to be changed. 2. Controller
  /// calls the matrix proxy's Set method for the target property. This
  /// action causes the OcaMatrix instance to: - decode the posted x1 and y1
  /// values into a list of target member ONos, as follows: If x1 &gt; 0 and
  /// y1 &gt; 0, the list will be the single ONo of the addressed cell. If
  /// x1 = 0 and y1 &gt; 0, the list will be the list of ONos of the cells
  /// in row y1 . If x1 &gt; 0 and y1 = 0, the list will be the list of ONos
  /// of the cells in column x1. If x1 = 0 and y1 = 0, the list will be the
  /// list of ONos of all cells of the matrix. - call the given Set method
  /// for each target member in the ONo list. - aggregate the OcaResult from
  /// each Set call into a consolidated OcaResult. - unlock the OcaMatrix
  /// instance.
  public class OcaMatrix : OcaWorker
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 1, 5 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
  
  
    private System.UInt32[,] _Members;
  
    public async Task FetchMembers() {
      try {
        var tmp = await GetMembers();
  
        _Members = tmp;
        OnPropertyChanged("Members");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// 2D array of member object numbers.
    public System.UInt32[,] Members {
      get {
        return _Members;
      }
      set {
        SetMembers(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _Proxy;
  
    public async Task FetchProxy() {
      try {
        var tmp = await GetProxy();
  
        _Proxy = tmp;
        OnPropertyChanged("Proxy");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object number of the matrix proxy.
    public System.UInt32? Proxy {
      get {
        return _Proxy;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetProxy(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Byte? _PortsPerRow;
  
    public async Task FetchPortsPerRow() {
      try {
        var tmp = await GetPortsPerRow();
  
        _PortsPerRow = tmp;
        OnPropertyChanged("PortsPerRow");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Number of input ports per row- e.g. for a stereo matrix, the value
    /// would be 2.
    public System.Byte? PortsPerRow {
      get {
        return _PortsPerRow;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetPortsPerRow(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Byte? _PortsPerColumn;
  
    public async Task FetchPortsPerColumn() {
      try {
        var tmp = await GetPortsPerColumn();
  
        _PortsPerColumn = tmp;
        OnPropertyChanged("PortsPerColumn");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Number of output ports per column - e.g. for a stereo matrix, the
    /// value would be 2.
    public System.Byte? PortsPerColumn {
      get {
        return _PortsPerColumn;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetPortsPerColumn(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaMatrix(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets coordinates of the currently active area (cell, row, column, or
    /// whole matrix). The returned status indicates whether the operation was
    /// successful.
    public async Task<Arguments<System.UInt16, System.UInt16>> GetCurrentXY()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt16 x = default(System.UInt16);
        System.UInt16 y = default(System.UInt16);
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out x);
          if (count == 1) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out y);
        } while (false);
    
        return new Arguments<System.UInt16, System.UInt16>(count, x, y);
      }
    }
    
    /// Sets the currently active area (cell, row, column, or whole matrix).
    /// The returned status indicates whether the operation was successful.
    public async Task SetCurrentXY(System.UInt16 x, System.UInt16 y)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, x);
        pos = OCP1.EncodeUInt16(buffer, pos, y);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the matrix size. The returned status indicates whether the
    /// operation was successful.
    public async Task<Arguments<System.UInt16, System.UInt16, System.UInt16, System.UInt16, System.UInt16, System.UInt16>> GetSize()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt16 xSize = default(System.UInt16);
        System.UInt16 ySize = default(System.UInt16);
        System.UInt16 minXSize = default(System.UInt16);
        System.UInt16 maxXSize = default(System.UInt16);
        System.UInt16 minYSize = default(System.UInt16);
        System.UInt16 maxYSize = default(System.UInt16);
        do {
          if (count > 6)
            count = 6;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out xSize);
          if (count == 1) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out ySize);
          if (count == 2) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out minXSize);
          if (count == 3) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out maxXSize);
          if (count == 4) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out minYSize);
          if (count == 5) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out maxYSize);
        } while (false);
    
        return new Arguments<System.UInt16, System.UInt16, System.UInt16, System.UInt16, System.UInt16, System.UInt16>(count, xSize, ySize, minXSize, maxXSize, minYSize, maxYSize);
      }
    }
    
    /// Sets the matrix size. The returned status indicates whether the
    /// operation was successful. This method will not be available for
    /// fixed-size matrices.
    public async Task SetSize(System.UInt16 xSize, System.UInt16 ySize)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, xSize);
        pos = OCP1.EncodeUInt16(buffer, pos, ySize);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves the 2D array of member object numbers. Cells for which no
    /// member has been defined will return Zero as the object number.
    public async Task<System.UInt32[,]> GetMembers()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[,] members;
      OCP1.DecoderMatrix<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out members);
      return members;
    }
    
    /// Sets the entire 2D array of member object numbers. Row and column size
    /// of the members parameter must be equal to the current size of the
    /// matrix.
    public async Task SetMembers(System.UInt32[,] members)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthMatrix<System.UInt32>(OCP1.EncodedLengthUInt32)(members);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderMatrix<System.UInt32>(OCP1.EncodeUInt32)(buffer, pos, members);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves the object number of the member at position (x,y). If no
    /// member is defined at this position, returns an object number value of
    /// Zero.
    public async Task<System.UInt32> GetMember(System.UInt16 x, System.UInt16 y)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, x);
        pos = OCP1.EncodeUInt16(buffer, pos, y);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 memberONo;
      OCP1.DecodeUInt32(response.parameters.data, 0, out memberONo);
      return memberONo;
    }
    
    /// Installs a particular object as a member at position (x,y). If another
    /// object was at this position, it is removed.
    public async Task SetMember(System.UInt16 x, System.UInt16 y, System.UInt32 memberONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 2;
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, x);
        pos = OCP1.EncodeUInt16(buffer, pos, y);
        pos = OCP1.EncodeUInt32(buffer, pos, memberONo);
      
        p = new Parameters(3, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the object number of the matrix proxy.
    public async Task<System.UInt32> GetProxy()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 ONo;
      OCP1.DecodeUInt32(response.parameters.data, 0, out ONo);
      return ONo;
    }
    
    /// Sets the object number of the matrix proxy.
    public async Task SetProxy(System.UInt32 ONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the number of ports per row. These are input ports.
    public async Task<System.Byte> GetPortsPerRow()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte Ports;
      OCP1.DecodeUInt8(response.parameters.data, 0, out Ports);
      return Ports;
    }
    
    /// Sets the number of ports per row. These must be input ports.
    public async Task SetPortsPerRow(System.Byte Ports)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt8(buffer, pos, Ports);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the number of ports per output channel. These are output ports.
    public async Task<System.Byte> GetPortsPerColumn()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte Ports;
      OCP1.DecodeUInt8(response.parameters.data, 0, out Ports);
      return Ports;
    }
    
    /// Sets the number of ports per column. These must be output ports.
    public async Task SetPortsPerColumn(System.Byte Ports)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt8(buffer, pos, Ports);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the currently active area (cell, row, column, or whole matrix)
    /// and locks it. Fails if the referenced members cannot all be locked.
    /// The returned status indicates whether the operation was successful.
    public async Task SetCurrentXYLock(System.UInt16 x, System.UInt16 y)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, x);
        pos = OCP1.EncodeUInt16(buffer, pos, y);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Unlocks the currently active area of the matrix. Fails if all the
    /// members of the currently active area cannot be unlocked. Failure is
    /// not triggered if one or more members of the currently active area are
    /// already unlocked at the time Unlock() is called. The returned status
    /// indicates whether the operation was successful.
    public async Task UnlockCurrent()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 16), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "X";
      if (id.PropertyIndex == 2)
        return "Y";
      if (id.PropertyIndex == 3)
        return "xSize";
      if (id.PropertyIndex == 4)
        return "ySize";
      if (id.PropertyIndex == 5)
        return "Members";
      if (id.PropertyIndex == 6)
        return "Proxy";
      if (id.PropertyIndex == 7)
        return "PortsPerRow";
      if (id.PropertyIndex == 8)
        return "PortsPerColumn";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Members = tmp;
          OnPropertyChanged("Members");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Proxy = tmp;
          OnPropertyChanged("Proxy");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _PortsPerRow = tmp;
          OnPropertyChanged("PortsPerRow");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 8) {
        System.Byte tmp;
        OCP1.DecodeUInt8(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _PortsPerColumn = tmp;
          OnPropertyChanged("PortsPerColumn");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchMembers());
      ret.Add(FetchProxy());
      ret.Add(FetchPortsPerRow());
      ret.Add(FetchPortsPerColumn());
  
      return ret;
    }
  
  }
  
  /// Abstract base class for defining agents.
  public class OcaAgent : OcaRoot
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.String _Label;
  
    public async Task FetchLabel() {
      try {
        var tmp = await GetLabel();
  
        _Label = tmp;
        OnPropertyChanged("Label");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// User-specified label.
    public System.String Label {
      get {
        return _Label;
      }
      set {
        SetLabel(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _Owner;
  
    public async Task FetchOwner() {
      try {
        var tmp = await GetOwner();
  
        _Owner = tmp;
        OnPropertyChanged("Owner");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object number of block that contains this agent.
    public System.UInt32? Owner {
      get {
        return _Owner;
      }
    }
  
  
  
    public OcaAgent(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Label property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.String> GetLabel()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Label;
      OCP1.DecodeString(response.parameters.data, 0, out Label);
      return Label;
    }
    
    /// Sets the value of the Label property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetLabel(System.String Label)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Label);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Label);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Owner property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.UInt32> GetOwner()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 owner;
      OCP1.DecodeUInt32(response.parameters.data, 0, out owner);
      return owner;
    }
    
    /// Returns path from the given object down to root. The return value
    /// indicates whether the operation succeeded. Added in version 2.
    public async Task<Arguments<System.String[], System.UInt32[]>> GetPath()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.String[] NamePath = default(System.String[]);
        System.UInt32[] ONoPath = default(System.UInt32[]);
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OCP1.DecoderArray<System.String>(OCP1.DecodeString)(p.data, pos, out NamePath);
          if (count == 1) break;
          pos = OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(p.data, pos, out ONoPath);
        } while (false);
    
        return new Arguments<System.String[], System.UInt32[]>(count, NamePath, ONoPath);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 2) return null;
      if (id.DefLevel < 2) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Label";
      if (id.PropertyIndex == 2)
        return "Owner";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Label = tmp;
          OnPropertyChanged("Label");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Owner = tmp;
          OnPropertyChanged("Owner");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchLabel());
      ret.Add(FetchOwner());
  
      return ret;
    }
  
  }
  
  /// Concept  A grouper is an object responsible for aggregating property
  /// values. An actuator grouper allows control of many actuator objects
  /// from a single input value; a sensor grouper allows observing many
  /// sensor objects via a single output value. Actuator groupers are
  /// described below; sensor groupers are TBD. In a working media system,
  /// many actuator objects (we will call them citizens) will be members of
  /// multiple groups. For example, in a multiway stereo sound reinforcement
  /// system, the left woofer power amplifier might be controlled by a
  /// master gain group, a left-side gain group, and a woofer gain group. To
  /// manage the interactions of these multiple memberships, we need a
  /// single entity that manages all three of these groups, anticipating the
  /// interactions and taking appropriate action. An actuator grouper is
  /// such an entity. The grouper:  Registers all the groups and all the
  /// citizens. Remembers which citizens belong to which groups. Computes
  /// new property values when group settings change. Manages overrange and
  /// underrange conditions proactively, so that citizens are never asked to
  /// assume out of range values.  For any given grouper instance, all of
  /// its citizens will all be of the same class. Applications may have a
  /// number of grouper instances, one for each citizen class -- an OcaGain
  /// grouper, an <see cref="DeusO.AES70.OcaFrequency" /> grouper, etc. For
  /// controlling each group, the grouper creates a proxy object of the same
  /// class as its citizens, so that the same controller logic can be used
  /// for either a group or an individual worker. It may be helpful to
  /// visualize a grouper as a matrix whose rows are groups, columns are
  /// citizens, and each cell contains information relating to the
  /// membership of the citizen in the group. This information is called the
  /// citizen's enrollment in the group. Mechanism Each Grouper is an
  /// instance of this class (OcaGrouper). A group is a collection of
  /// citizens. A citizen that belongs to a group is called a member of that
  /// group. There is a many-to-many relationship between groups and
  /// citizens -- any citizen can be a member of any number of groups. The
  /// purpose of the Grouper is to contain the set of groups and the set of
  /// citizens, to remember which citizens belong to which groups, and to
  /// compute new aggregate values when settings or readings change. The
  /// Grouper itself does not provide direct access to parameter data
  /// values. That access is provided by group proxies or by peer to peer
  /// mastering -- see below. It is useful to think of a Grouper as a matrix
  /// in which groups are rows and citizens are columns. A cell of the
  /// matrix is nonempty whenever its column (=citizen) belongs to its row
  /// (=group). Such a cell is called an enrollment. Classes of Grouped
  /// Objects Group members can be actuator or sensor objects. A group whose
  /// members are actuators is called an actuator group. A group whose
  /// members are sensors is called a sensor group. All the citizens of a
  /// given Grouper must be of the same worker class (sounds communistic,
  /// doesn't it :) called the citizen class. Typically an application will
  /// have multiple Groupers, each one supporting a different citizen class.
  /// Adding Groups New groups can be added to the Grouper at any time,
  /// using OcaGrouper's AddGroup method. Group Proxies; Peer to Peer
  /// Mastering Depending on the setting of its mode property, a grouper may
  /// be in master-slave mode or peer to peer mode.  In master-slave mode,
  /// each time a caller adds a group to a Grouper instance, the Grouper
  /// instance creates an object known as a group proxy. Thus, there is one
  /// group proxy instance per group. The class of the group proxy is the
  /// same as the Grouper's citizen class. For example, for a group of
  /// OcaGain actuators, the group proxy is an OcaGain object. The purpose
  /// of the group proxy is to allow controllers to access the group's
  /// setpoint (for actuator groups) or reading (for sensor groups) in the
  /// same way as they would access individual workers of the citizen class.
  /// In peer-to-peer mode, no group proxy is created. Instead, the group
  /// setpoint is changed whenever any member's setpoint is changed. In
  /// effect, all the group's members behave as though they were group
  /// proxies. Adding Citizens New citizens may be added to a Grouper
  /// instance at any time, using OcaGrouper's AddCitizen method.
  /// Newly-added citizens are by default not members of any group. Citizens
  /// may be enrolled in groups at any time using OcaGrouper's SetEnrollment
  /// method. Deleting The Grouper allows deletion of groups and citizens at
  /// any time, although excessive deletion may lead to sparse memory use,
  /// depending on Grouper implementation.Setpoints, Readings, and
  /// Aggregation Setpoints and Rules Each group has a setpoint (for
  /// actuator groups) or reading (for sensor groups) whose value is related
  /// to its members' setpoints or readings by the combination of two rules:
  ///  The group's saturation rules, which control handling of overrange
  /// conditions; and  Each member's aggregation rules, which determine the
  /// algorithms by which aggregate values are computed.    Scope of the
  /// OcaGrouper Class Many aspects of groupers will vary from product to
  /// product. OcaGrouper is an abstract class that defines common concepts
  /// and terms for groupers, a canonical control interface, and most
  /// aspects of membership management . However it but stops short of
  /// specifying actual semantics. Implementations will need to define (at
  /// least):  Saturation rules Aggregation rules Error-handling mechanisms
  /// (e.g. what happens when a grouper loses its connection to a citizen,
  /// and what happens when it later re-attaches) 
  public class OcaGrouper : OcaAgent
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Boolean? _ActuatorOrSensor;
  
    public async Task FetchActuatorOrSensor() {
      try {
        var tmp = await GetActuatorOrSensor();
  
        _ActuatorOrSensor = tmp;
        OnPropertyChanged("ActuatorOrSensor");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// True if Grouper is actuator grouper, false if sensor grouper.
    public System.Boolean? ActuatorOrSensor {
      get {
        return _ActuatorOrSensor;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetActuatorOrSensor(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
  
    private OcaGrouperMode _Mode;
  
    public async Task FetchMode() {
      try {
        var tmp = await GetMode();
  
        _Mode = tmp;
        OnPropertyChanged("Mode");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Switch that determines whether grouper is in master-slave mode or
    /// peer-to-peer mode.
    public OcaGrouperMode Mode {
      get {
        return _Mode;
      }
      set {
        SetMode(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaGrouper(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Adds a group to the grouper and returns its object number. (The
    /// group's network address will be the same as the grouper's). The return
    /// value indicates whether the group was successfully added.
    public async Task<Arguments<System.UInt16, System.UInt32>> AddGroup(System.String Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Name);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.UInt16 Index = default(System.UInt16);
        System.UInt32 ProxyONo = default(System.UInt32);
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OCP1.DecodeUInt16(p.data, pos, out Index);
          if (count == 1) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out ProxyONo);
        } while (false);
    
        return new Arguments<System.UInt16, System.UInt32>(count, Index, ProxyONo);
      }
    }
    
    /// Deletes a group from the grouper. The return value indicates whether
    /// the group was successfully deleted. Note: index values of deleted
    /// groups are not reused during the lifetime of the grouper instance.
    public async Task DeleteGroup(System.UInt16 Index)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the count of groups owned by this grouper. The return value
    /// indicates whether the count was successfully retrieved.
    public async Task<System.UInt16> GetGroupCount()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Count;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Count);
      return Count;
    }
    
    /// Gets the list of groups owned by this grouper. The return value
    /// indicates whether the list was successfully retrieved.
    public async Task<OcaGrouperGroup[]> GetGroupList()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaGrouperGroup[] GroupList;
      OCP1.DecoderArray<OcaGrouperGroup>(OcaGrouperGroup.OCP1Decode)(response.parameters.data, 0, out GroupList);
      return GroupList;
    }
    
    /// Adds a target to the group. The return value indicates whether the
    /// target was successfully added. This method does not enroll the new
    /// target in any of the grouper's groups -- it merely makes the target
    /// available for enrollment. Group membership is controlled by the
    /// SetEnrollment method, q.v.
    public async Task<System.UInt16> AddCitizen(OcaGrouperCitizen Citizen)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += Citizen.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaGrouperCitizen>()(buffer, pos, Citizen);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 CitizenIndex;
      OCP1.DecodeUInt16(response.parameters.data, 0, out CitizenIndex);
      return CitizenIndex;
    }
    
    /// Delete a citizen from the grouper (and therefore from all of its
    /// groups). The return value indicates whether the citizen was
    /// successfully deleted. Note: index values of deleted citizens are not
    /// reused during the lifetime of the grouper instance.
    public async Task DeleteCitizen(System.UInt16 Index)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the count of citizens registered in this grouper. The return
    /// value indicates whether the count was successfully retrieved.
    public async Task<System.UInt16> GetCitizenCount()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Count;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Count);
      return Count;
    }
    
    /// Gets the list of citizens registered in this grouper. The return value
    /// indicates whether the list was successfully retrieved.
    public async Task<OcaGrouperCitizen[]> GetCitizenList()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaGrouperCitizen[] List;
      OCP1.DecoderArray<OcaGrouperCitizen>(OcaGrouperCitizen.OCP1Decode)(response.parameters.data, 0, out List);
      return List;
    }
    
    /// Gets membership status for given target in given group. The return
    /// value indicates whether the status was successfully retrieved.
    public async Task<System.Boolean> GetEnrollment(OcaGrouperEnrollment Enrollment)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaGrouperEnrollment>()(buffer, pos, Enrollment);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean IsMember;
      OCP1.DecodeBoolean(response.parameters.data, 0, out IsMember);
      return IsMember;
    }
    
    /// Sets membership status for given target in given group. The return
    /// value indicates whether the status was successfully set.
    public async Task SetEnrollment(OcaGrouperEnrollment Enrollment, System.Boolean IsMember)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaGrouperEnrollment>()(buffer, pos, Enrollment);
        pos = OCP1.EncodeBoolean(buffer, pos, IsMember);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of members of the given group. The return value
    /// indicates whether the list was successfully retrieved.
    public async Task<OcaGrouperCitizen[]> GetGroupMemberList(System.UInt16 Index)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaGrouperCitizen[] Members;
      OCP1.DecoderArray<OcaGrouperCitizen>(OcaGrouperCitizen.OCP1Decode)(response.parameters.data, 0, out Members);
      return Members;
    }
    
    /// Gets the value of the ActuatorOrSensor property. The return value
    /// indicates whether the value was successfully retrieved.
    public async Task<System.Boolean> GetActuatorOrSensor()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean ActuatorOrSensor;
      OCP1.DecodeBoolean(response.parameters.data, 0, out ActuatorOrSensor);
      return ActuatorOrSensor;
    }
    
    /// Sets the value of the ActuatorOrSensor property. The return value
    /// indicates whether the value was successfully set.
    public async Task SetActuatorOrSensor(System.Boolean ActuatorOrSensor)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, ActuatorOrSensor);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Mode property. The return value indicates
    /// whether the value was successfully retrieved.
    public async Task<OcaGrouperMode> GetMode()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaGrouperMode Mode;
      OCP1.DecoderEnum8<OcaGrouperMode>(response.parameters.data, 0, out Mode);
      return Mode;
    }
    
    /// Sets the value of the Mode property. The return value indicates
    /// whether the value was successfully set.
    public async Task SetMode(OcaGrouperMode Mode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaGrouperMode>(buffer, pos, Mode);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    private readonly object StatusChangeLock = new object();
    private event EventHandler<Tuple<System.UInt16, System.UInt16, OcaGrouperStatusChangeType>> _StatusChange;
    
    private void _StatusChangeHandler(object sender, Parameters p) {
      var handler = _StatusChange;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      System.UInt16 groupIndex;
      System.UInt16 citizenIndex;
      OcaGrouperStatusChangeType changeType;
      pos = OCP1.DecodeUInt16(p.data, pos, out groupIndex);
      pos = OCP1.DecodeUInt16(p.data, pos, out citizenIndex);
      pos = OCP1.DecoderEnum8<OcaGrouperStatusChangeType>(p.data, pos, out changeType);
    
      handler(this, new Tuple<System.UInt16, System.UInt16, OcaGrouperStatusChangeType>(groupIndex, citizenIndex, changeType));
    }
    
    /// Event that is emitted whenever key aspects of a group's status change.
    /// Status events include:  Citizen joins grouper Citizen leaves grouper
    /// Citizen fails to execute grouper value change request Connection to
    /// online citizen is lost Connection to offline citizen is reestablished
    /// Citizen enrolls in group Citizen de-enrolls from group 
    public event EventHandler<Tuple<System.UInt16, System.UInt16, OcaGrouperStatusChangeType>> StatusChange
    {
      add {
        lock (StatusChangeLock) {
          if (_StatusChange == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._StatusChangeHandler);
          }
          _StatusChange += value;
        }
      }
      remove {
        lock (StatusChangeLock) {
          _StatusChange -= value;
          if (_StatusChange == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._StatusChangeHandler);
          }
        }
      }
    }
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ActuatorOrSensor";
      if (id.PropertyIndex == 2)
        return "Groups";
      if (id.PropertyIndex == 3)
        return "Citizens";
      if (id.PropertyIndex == 4)
        return "Enrollments";
      if (id.PropertyIndex == 5)
        return "Mode";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _ActuatorOrSensor = tmp;
          OnPropertyChanged("ActuatorOrSensor");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaGrouperMode tmp;
        OCP1.DecoderEnum8<OcaGrouperMode>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Mode = tmp;
          OnPropertyChanged("Mode");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchActuatorOrSensor());
      ret.Add(FetchMode());
  
      return ret;
    }
  
  }
  
  /// Observer of a scalar numeric or boolean property ("target property")
  /// of a specified object. Does not work for array, list, map, struct, or
  /// string properties. OcaNumericObserver emits an Observation event under
  /// certain conditions. There are three kinds of conditions:  Numeric
  /// comparison. The target property value meets a certain comparison
  /// condition. A selection of comparison operators is available. Such
  /// observations are called "asynchronous observations".  Timer expiry.
  /// The value of the Period property, if nonzero, is a the time interval
  /// for the recurrent timed emission of Observation events. Such events
  /// ("periodic observations") are emitted regardless of the target
  /// property's value.  Combination of (1) and (2). If a numeric comparison
  /// and a nonzero period are both specified, then the Observation event is
  /// emitted when the timer expires and the numeric comparison is true.
  /// Such observations are called "conditional-periodic observations". 
  /// This is a weakly typed class. Its threshold is specified as an
  /// <see cref="DeusO.AES70.OcaFloat64" /> number.  For unsigned integer
  /// targets, the threshold and target are both coerced to
  /// <see cref="DeusO.AES70.OcaUint64" /> before comparing.  For signed
  /// integer targets, the threshold and target are both coerced to
  /// <see cref="DeusO.AES70.OcaInt64" /> before comparing.  For boolean
  /// values, the threshold hreshold and target are both coerced to
  /// OcaUint8, True is assigned the value One, False is assigned the value
  /// Zero.  Note that this coercion may result in rounding errors if the
  /// observed datatype is of type <see cref="DeusO.AES70.OcaUint64" /> or
  /// OcaUint64. An OcaNumericObserver instance and the property it observes
  /// are bound at the time the OcaNumericObserver instance is constructed.
  /// For static devices, construction will occur during manufacture, or
  /// possibly during a subsequent hardware configuration step. For
  /// reconfigurable devices, construction might be done by online
  /// controllers as part of device configuration sessions. This class is
  /// normally used for monitoring readings of sensor readings, but may be
  /// used equally well for watching workers' parameter settings.
  public class OcaNumericObserver : OcaAgent
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 4 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaObserverState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// State: triggered, not triggered
    public OcaObserverState State {
      get {
        return _State;
      }
    }
  
    private OcaProperty _ObservedProperty;
  
    public async Task FetchObservedProperty() {
      try {
        var tmp = await GetObservedProperty();
  
        _ObservedProperty = tmp;
        OnPropertyChanged("ObservedProperty");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Identification of the property being observed.
    public OcaProperty ObservedProperty {
      get {
        return _ObservedProperty;
      }
      set {
        SetObservedProperty(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Double? _Threshold;
  
    public async Task FetchThreshold() {
      try {
        var tmp = await GetThreshold();
  
        _Threshold = tmp;
        OnPropertyChanged("Threshold");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Comparison value for raising the Triggered event.
    public System.Double? Threshold {
      get {
        return _Threshold;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetThreshold(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaRelationalOperator _Operator;
  
    public async Task FetchOperator() {
      try {
        var tmp = await GetOperator();
  
        _Operator = tmp;
        OnPropertyChanged("Operator");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Relational operator used when comparing the value of the observed
    /// property to the threshold value.
    public OcaRelationalOperator Operator {
      get {
        return _Operator;
      }
      set {
        SetOperator(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Boolean? _TwoWay;
  
    public async Task FetchTwoWay() {
      try {
        var tmp = await GetTwoWay();
  
        _TwoWay = tmp;
        OnPropertyChanged("TwoWay");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// True to emit a Triggered event upon crossing the threshold in either
    /// direction; false to emit only upon crossing in the primary direction
    /// (i.e. rising when Operator is set to GreaterThan or
    /// GreaterThanOrEqual; falling when Operator is set to LessThan or
    /// LessThanOrEqual; equality when Operator is set to Equality; inequality
    /// when Operator is set to Inequality).
    public System.Boolean? TwoWay {
      get {
        return _TwoWay;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetTwoWay(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Double? _Hysteresis;
  
    public async Task FetchHysteresis() {
      try {
        var tmp = await GetHysteresis();
  
        _Hysteresis = tmp;
        OnPropertyChanged("Hysteresis");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Hysteresis that is used when observing the property value. This
    /// indicates which amount must be added/subtracted from the Threshold
    /// value to raise or re-enable the Triggered event of this OcaObserver
    /// object. The rules for hysteresis handling depend upon the configured
    /// Operator and TwoWay properties. The Hysteresis property is ignored if
    /// the Operator property is 'Inequality'.
    public System.Double? Hysteresis {
      get {
        return _Hysteresis;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetHysteresis(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Period;
  
    public async Task FetchPeriod() {
      try {
        var tmp = await GetPeriod();
  
        _Period = tmp;
        OnPropertyChanged("Period");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Repetition period or zero. If nonzero, the observer will retrieve the
    /// value and emit
    public System.Single? Period {
      get {
        return _Period;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetPeriod(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaNumericObserver(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the observed property that was reported by the most
    /// recently emitted Observation event. If the numeric observer has never
    /// emitted an Observation event, returns the IEEE not-a-number value. The
    /// return status indicates whether the value has been successfully
    /// returned.
    public async Task<System.Double> GetLastObservation()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double Observation;
      OCP1.DecodeDouble(response.parameters.data, 0, out Observation);
      return Observation;
    }
    
    /// Gets the observer's state. The return value indicates whether the
    /// state was successfully retrieved.
    public async Task<OcaObserverState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaObserverState state;
      OCP1.DecoderEnum8<OcaObserverState>(response.parameters.data, 0, out state);
      return state;
    }
    
    /// Gets the identification of the property that the observer observes.
    /// The return value indicates whether the identification was successfully
    /// retrieved.
    public async Task<OcaProperty> GetObservedProperty()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaProperty property;
      OcaProperty.OCP1Decode(response.parameters.data, 0, out property);
      return property;
    }
    
    /// Sets the identification of the property that the observer observes.
    /// The return value indicates whether the identification was successfully
    /// set.
    public async Task SetObservedProperty(OcaProperty property)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 17;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaProperty>()(buffer, pos, property);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Threshold property. The return value indicates
    /// whether the threshold value was successfully retrieved.
    public async Task<System.Double> GetThreshold()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double Threshold;
      OCP1.DecodeDouble(response.parameters.data, 0, out Threshold);
      return Threshold;
    }
    
    /// Sets the value of the Threshold property. The return value indicates
    /// whether the threshold value was successfully set.
    public async Task SetThreshold(System.Double Threshold)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeDouble(buffer, pos, Threshold);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Operator property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaRelationalOperator> GetOperator()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaRelationalOperator operator_;
      OCP1.DecoderEnum8<OcaRelationalOperator>(response.parameters.data, 0, out operator_);
      return operator_;
    }
    
    /// Sets the value of the Operator property. The return value indicates
    /// whether the operator was successfully set.
    public async Task SetOperator(OcaRelationalOperator operator_)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaRelationalOperator>(buffer, pos, operator_);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the TwoWay property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetTwoWay()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean twoWay;
      OCP1.DecodeBoolean(response.parameters.data, 0, out twoWay);
      return twoWay;
    }
    
    /// Sets the value of the TwoWay property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetTwoWay(System.Boolean twoWay)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, twoWay);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Hysteresis property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Double> GetHysteresis()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double hysteresis;
      OCP1.DecodeDouble(response.parameters.data, 0, out hysteresis);
      return hysteresis;
    }
    
    /// Sets the value of the Hysteresis property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetHysteresis(System.Double hysteresis)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeDouble(buffer, pos, hysteresis);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Period property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Single> GetPeriod()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Single period;
      OCP1.DecodeSingle(response.parameters.data, 0, out period);
      return period;
    }
    
    /// Sets the value of the Period property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetPeriod(System.Single period)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, period);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    private readonly object ObservationLock = new object();
    private event EventHandler<Tuple<OcaEvent, System.Double>> _Observation;
    
    private void _ObservationHandler(object sender, Parameters p) {
      var handler = _Observation;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      OcaEvent Event;
      System.Double Reading;
      pos = OcaEvent.OCP1Decode(p.data, pos, out Event);
      pos = OCP1.DecodeDouble(p.data, pos, out Reading);
    
      handler(this, new Tuple<OcaEvent, System.Double>(Event, Reading));
    }
    
    /// Event emitted to signal an asynchronous, periodic, or
    /// conditional-periodic observation.
    public event EventHandler<Tuple<OcaEvent, System.Double>> Observation
    {
      add {
        lock (ObservationLock) {
          if (_Observation == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._ObservationHandler);
          }
          _Observation += value;
        }
      }
      remove {
        lock (ObservationLock) {
          _Observation -= value;
          if (_Observation == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._ObservationHandler);
          }
        }
      }
    }
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
      if (id.PropertyIndex == 2)
        return "ObservedProperty";
      if (id.PropertyIndex == 3)
        return "Threshold";
      if (id.PropertyIndex == 4)
        return "Operator";
      if (id.PropertyIndex == 5)
        return "TwoWay";
      if (id.PropertyIndex == 6)
        return "Hysteresis";
      if (id.PropertyIndex == 7)
        return "Period";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaObserverState tmp;
        OCP1.DecoderEnum8<OcaObserverState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaProperty tmp;
        OcaProperty.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ObservedProperty = tmp;
          OnPropertyChanged("ObservedProperty");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Threshold = tmp;
          OnPropertyChanged("Threshold");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaRelationalOperator tmp;
        OCP1.DecoderEnum8<OcaRelationalOperator>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Operator = tmp;
          OnPropertyChanged("Operator");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TwoWay = tmp;
          OnPropertyChanged("TwoWay");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Hysteresis = tmp;
          OnPropertyChanged("Hysteresis");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Period = tmp;
          OnPropertyChanged("Period");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchState());
      ret.Add(FetchObservedProperty());
      ret.Add(FetchThreshold());
      ret.Add(FetchOperator());
      ret.Add(FetchTwoWay());
      ret.Add(FetchHysteresis());
      ret.Add(FetchPeriod());
  
      return ret;
    }
  
  }
  
  /// A library is an agent that holds a collection of datasets. We refer to
  /// each dataset as a Volume. There are two kinds of volumes: ParamSet
  /// (parameter set). A ParamSet is a collection of operating parameter
  /// settings that can be applied to a block. Each ParamSet is associated
  /// with a specific block type, but not with a specific instance of that
  /// type. A ParamSet may be applied to any block instance of the
  /// associated type. A block's type is a the object number of its factory
  /// or, for factory-defined blocks, a unique identifier set at time of
  /// manufacture. Patch. A Patch a collection of ParamSet assignments. A
  /// ParamSet assigment is the description of a binding of a ParamSet to a
  /// block instance. To "apply" a Patch is to apply all of its assignments.
  /// To apply an assignment is to set all of its ParamSet's parameter
  /// values into its block. A given library instance can only hold one
  /// class of volume. A device that supports libraries can have any number
  /// of Patch and ParamSet libraries. If a device implements a Patch
  /// library, it must also implement at least one ParamSet library.
  /// However, the reverse is not true: a device may implement one or more
  /// ParamSet libraries without a Patch library.  
  public class OcaLibrary : OcaAgent
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 5 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
    private OcaLibAccess _Access;
  
    public async Task FetchAccess() {
      try {
        var tmp = await GetAccess();
  
        _Access = tmp;
        OnPropertyChanged("Access");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Readonly, read-expand, or full.
    public OcaLibAccess Access {
      get {
        return _Access;
      }
      set {
        SetAccess(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private Dictionary<System.UInt32, OcaLibVol> _Volumes;
  
    public async Task FetchVolumes() {
      try {
        var tmp = await GetVolumes();
  
        _Volumes = tmp;
        OnPropertyChanged("Volumes");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Map of volumes held in the Library.
    public Dictionary<System.UInt32, OcaLibVol> Volumes {
      get {
        return _Volumes;
      }
    }
  
  
  
    public OcaLibrary(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Adds a volume to the library and returns its volume ID. The return
    /// value indicates whether the volume was successfully added.
    public async Task<System.UInt32> AddVolume(OcaLibVol Volume)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += Volume.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaLibVol>()(buffer, pos, Volume);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 ID;
      OCP1.DecodeUInt32(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Replaces a volume in the library at the given volume ID. The return
    /// value indicates whether the volume was successfully replaced.
    public async Task ReplaceVolume(System.UInt32 ID, OcaLibVol Volume)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
        bytes += Volume.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ID);
        pos = OCP1.EncodeClass<OcaLibVol>()(buffer, pos, Volume);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Deletes a volume from the library. The return value indicates whether
    /// the group was successfully deleted.
    public async Task DeleteVolume(System.UInt32 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves a library volume. The return value indicates whether the
    /// volume was successfully retrieved.
    public async Task<OcaLibVol> GetVolume()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaLibVol Volume;
      OcaLibVol.OCP1Decode(response.parameters.data, 0, out Volume);
      return Volume;
    }
    
    /// Gets the count of volumes in this library. The return value indicates
    /// whether the count was successfully retrieved.
    public async Task<System.UInt16> GetVolumeCount()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Count;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Count);
      return Count;
    }
    
    /// Gets the list of volumes held in this library. The return value
    /// indicates whether the list was successfully retrieved.
    public async Task<Dictionary<System.UInt32, OcaLibVol>> GetVolumes()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt32, OcaLibVol> Volumes;
      OCP1.DecoderMap<System.UInt32, OcaLibVol>(OCP1.DecodeUInt32, OcaLibVol.OCP1Decode)(response.parameters.data, 0, out Volumes);
      return Volumes;
    }
    
    /// Gets allowed access mode for this library. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaLibAccess> GetAccess()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaLibAccess Access;
      OCP1.DecoderEnum8<OcaLibAccess>(response.parameters.data, 0, out Access);
      return Access;
    }
    
    /// Sets allowed access mode for this library. The return value indicates
    /// whether the property was successfully set. Not implemented for static,
    /// manufacturer-supplied libraries.
    public async Task SetAccess(OcaLibAccess Access)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaLibAccess>(buffer, pos, Access);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "DataType";
      if (id.PropertyIndex == 2)
        return "Access";
      if (id.PropertyIndex == 3)
        return "Volumes";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 2) {
        OcaLibAccess tmp;
        OCP1.DecoderEnum8<OcaLibAccess>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Access = tmp;
          OnPropertyChanged("Access");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        Dictionary<System.UInt32, OcaLibVol> tmp;
        OCP1.DecoderMap<System.UInt32, OcaLibVol>(OCP1.DecodeUInt32, OcaLibVol.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Volumes = tmp;
          OnPropertyChanged("Volumes");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchAccess());
      ret.Add(FetchVolumes());
  
      return ret;
    }
  
  }
  
  /// A power supply.
  public class OcaPowerSupply : OcaAgent
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 7 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 3;
  
    private OcaPowerSupplyType _Type;
  
    public async Task FetchType() {
      try {
        var tmp = await GetPowerSupplyType();
  
        _Type = tmp;
        OnPropertyChanged("Type");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Type of power supply.
    public OcaPowerSupplyType Type {
      get {
        return _Type;
      }
    }
  
    private System.String _ModelInfo;
  
    public async Task FetchModelInfo() {
      try {
        var tmp = await GetModelInfo();
  
        _ModelInfo = tmp;
        OnPropertyChanged("ModelInfo");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Model information for power supply. Text; content is
    /// implementation-dependent.
    public System.String ModelInfo {
      get {
        return _ModelInfo;
      }
    }
  
    private OcaPowerSupplyState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// State of power supply: off, unavailable, available, active.
    public OcaPowerSupplyState State {
      get {
        return _State;
      }
      set {
        SetState(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Boolean? _Charging;
  
    public async Task FetchCharging() {
      try {
        var tmp = await GetCharging();
  
        _Charging = tmp;
        OnPropertyChanged("Charging");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// True iff charging. For rechargable supplies (obviously).
    public System.Boolean? Charging {
      get {
        return _Charging;
      }
    }
  
    private System.Single? _LoadFractionAvailable;
  
    public async Task FetchLoadFractionAvailable() {
      try {
        var tmp = await GetLoadFractionAvailable();
  
        _LoadFractionAvailable = tmp;
        OnPropertyChanged("LoadFractionAvailable");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Fraction of power supply's load capacity that is currently not being
    /// used. Readonly. Normal value range 0...1. A negative value indicates
    /// this data is not available.
    public System.Single? LoadFractionAvailable {
      get {
        return _LoadFractionAvailable;
      }
    }
  
    private System.Single? _StorageFractionAvailable;
  
    public async Task FetchStorageFractionAvailable() {
      try {
        var tmp = await GetStorageFractionAvailable();
  
        _StorageFractionAvailable = tmp;
        OnPropertyChanged("StorageFractionAvailable");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Fraction of power supply's energy storage that remains available. For
    /// battery supplies. Readonly. Normal value range 0...1. A negative value
    /// indicates this data is not available.
    public System.Single? StorageFractionAvailable {
      get {
        return _StorageFractionAvailable;
      }
    }
  
    private OcaPowerSupplyLocation _Location;
  
    public async Task FetchLocation() {
      try {
        var tmp = await GetLocation();
  
        _Location = tmp;
        OnPropertyChanged("Location");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Physical location of power supply - internal or external.
    public OcaPowerSupplyLocation Location {
      get {
        return _Location;
      }
    }
  
  
  
    public OcaPowerSupply(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the type of the power supply. Return value indicates whether the
    /// data was successfully retrieved.
    public async Task<OcaPowerSupplyType> GetPowerSupplyType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPowerSupplyType type;
      OCP1.DecoderEnum8<OcaPowerSupplyType>(response.parameters.data, 0, out type);
      return type;
    }
    
    /// Gets the power supply's model information text. Return value indicates
    /// whether the data was successfully retrieved.
    public async Task<System.String> GetModelInfo()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String info;
      OCP1.DecodeString(response.parameters.data, 0, out info);
      return info;
    }
    
    /// Gets the state of the power supply. Return value indicates whether the
    /// data was successfully retrieved.
    public async Task<OcaPowerSupplyState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPowerSupplyState state;
      OCP1.DecoderEnum8<OcaPowerSupplyState>(response.parameters.data, 0, out state);
      return state;
    }
    
    /// Changes the power supply's state. Return value indicates whether the
    /// state was successfully changed.
    public async Task SetState(OcaPowerSupplyState state)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaPowerSupplyState>(buffer, pos, state);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of property Charging. Return value indicates whether
    /// the value was successfully retrieved.
    public async Task<System.Boolean> GetCharging()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean charging;
      OCP1.DecodeBoolean(response.parameters.data, 0, out charging);
      return charging;
    }
    
    /// Gets the available load fraction. Return value indicates whether the
    /// data was successfully retrieved.
    public async Task<System.Single> GetLoadFractionAvailable()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Single fraction;
      OCP1.DecodeSingle(response.parameters.data, 0, out fraction);
      return fraction;
    }
    
    /// Gets the available storage fraction. Return value indicates whether
    /// the data was successfully retrieved.
    public async Task<System.Single> GetStorageFractionAvailable()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Single fraction;
      OCP1.DecodeSingle(response.parameters.data, 0, out fraction);
      return fraction;
    }
    
    /// Gets the power supply physical location. Return value indicates
    /// whether the data was successfully retrieved.
    public async Task<OcaPowerSupplyLocation> GetLocation()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPowerSupplyLocation Location;
      OCP1.DecoderEnum8<OcaPowerSupplyLocation>(response.parameters.data, 0, out Location);
      return Location;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Type";
      if (id.PropertyIndex == 2)
        return "ModelInfo";
      if (id.PropertyIndex == 3)
        return "State";
      if (id.PropertyIndex == 4)
        return "Charging";
      if (id.PropertyIndex == 5)
        return "LoadFractionAvailable";
      if (id.PropertyIndex == 6)
        return "StorageFractionAvailable";
      if (id.PropertyIndex == 7)
        return "Location";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaPowerSupplyType tmp;
        OCP1.DecoderEnum8<OcaPowerSupplyType>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Type = tmp;
          OnPropertyChanged("Type");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ModelInfo = tmp;
          OnPropertyChanged("ModelInfo");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaPowerSupplyState tmp;
        OCP1.DecoderEnum8<OcaPowerSupplyState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Charging = tmp;
          OnPropertyChanged("Charging");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _LoadFractionAvailable = tmp;
          OnPropertyChanged("LoadFractionAvailable");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _StorageFractionAvailable = tmp;
          OnPropertyChanged("StorageFractionAvailable");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        OcaPowerSupplyLocation tmp;
        OCP1.DecoderEnum8<OcaPowerSupplyLocation>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Location = tmp;
          OnPropertyChanged("Location");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchType());
      ret.Add(FetchModelInfo());
      ret.Add(FetchState());
      ret.Add(FetchCharging());
      ret.Add(FetchLoadFractionAvailable());
      ret.Add(FetchStorageFractionAvailable());
      ret.Add(FetchLocation());
  
      return ret;
    }
  
  }
  
  /// Base class for event handler objects. Application developers can
  /// derive from this class and add specific callback methods that perform
  /// processing and/or have specific event data structures.
  public class OcaEventHandler : OcaAgent
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 8 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaEventHandler(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Generic empty callback method for events. Application developers can
    /// override this method in a derived class to add behavior.
    public async Task OnEvent(System.Byte[] Context, OcaEvent eventData)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(Context);
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, Context);
        pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, eventData);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
  }
  
  /// Observer of a scalar numeric or boolean property ("target property")
  /// of a set of specified objects. This class is a subclass of
  /// OcaNumericObserver, and differs from that class only in that it
  /// observes a set of properties rather than a single property. Does not
  /// work for array, list, map, struct, or string properties.
  /// OcaNumericObserverList emits an Observation event under certain
  /// conditions. There are three kinds of conditions:  Numeric comparison.
  /// A target property value meets a certain comparison condition. A
  /// selection of comparison operators is available. Such observations are
  /// called "asynchronous observations".  Timer expiry. The value of the
  /// Period property, if nonzero, is a the time interval for the recurrent
  /// timed emission of Observation events. Such events ("periodic
  /// observations") are emitted regardless of the target property's value. 
  /// Combination of (1) and (2). If a numeric comparison and a nonzero
  /// period are both specified, then the Observation event is emitted when
  /// the timer expires and the numeric comparison is true for at least one
  /// of the observed properties. Such observations are called
  /// "conditional-periodic observations".  This is a weakly typed class.
  /// Its threshold is specified as an <see cref="DeusO.AES70.OcaFloat64" />
  /// number.  For unsigned integer targets, the threshold and target are
  /// both coerced to <see cref="DeusO.AES70.OcaUint64" /> before comparing.
  ///  For signed integer targets, the threshold and target are both coerced
  /// to <see cref="DeusO.AES70.OcaInt64" /> before comparing.  For boolean
  /// values, the threshold hreshold and target are both coerced to
  /// OcaUint8, True is assigned the value One, False is assigned the value
  /// Zero.  Note that this coercion may result in rounding errors if the
  /// observed datatype is of type <see cref="DeusO.AES70.OcaUint64" /> or
  /// OcaUint64. An OcaNumericObserver instance and the property it observes
  /// are bound at the time the OcaNumericObserver instance is constructed.
  /// For static devices, construction will occur during manufacture, or
  /// possibly during a subsequent hardware configuration step. For
  /// reconfigurable devices, construction might be done by online
  /// controllers as part of device configuration sessions. This class is
  /// normally used for monitoring readings of sensor readings, but may be
  /// used equally well for watching workers' parameter settings.
  public class OcaNumericObserverList : OcaAgent
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 9 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaObserverState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// State: triggered, not triggered
    public OcaObserverState State {
      get {
        return _State;
      }
    }
  
    private OcaProperty[] _ObservedProperties;
  
    public async Task FetchObservedProperties() {
      try {
        var tmp = await GetObservedProperties();
  
        _ObservedProperties = tmp;
        OnPropertyChanged("ObservedProperties");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of identifiers of the properties are being observed.
    public OcaProperty[] ObservedProperties {
      get {
        return _ObservedProperties;
      }
      set {
        SetObservedProperties(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Double? _Threshold;
  
    public async Task FetchThreshold() {
      try {
        var tmp = await GetThreshold();
  
        _Threshold = tmp;
        OnPropertyChanged("Threshold");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Comparison value for raising the Triggered event.
    public System.Double? Threshold {
      get {
        return _Threshold;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetThreshold(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaRelationalOperator _Operator;
  
    public async Task FetchOperator() {
      try {
        var tmp = await GetOperator();
  
        _Operator = tmp;
        OnPropertyChanged("Operator");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Relational operator used when comparing the value of the observed
    /// property to the threshold value.
    public OcaRelationalOperator Operator {
      get {
        return _Operator;
      }
      set {
        SetOperator(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Boolean? _TwoWay;
  
    public async Task FetchTwoWay() {
      try {
        var tmp = await GetTwoWay();
  
        _TwoWay = tmp;
        OnPropertyChanged("TwoWay");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// True to emit a Triggered event upon crossing the threshold in either
    /// direction; false to emit only upon crossing in the primary direction
    /// (i.e. rising when Operator is set to GreaterThan or
    /// GreaterThanOrEqual; falling when Operator is set to LessThan or
    /// LessThanOrEqual; equality when Operator is set to Equality; inequality
    /// when Operator is set to Inequality).
    public System.Boolean? TwoWay {
      get {
        return _TwoWay;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetTwoWay(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Double? _Hysteresis;
  
    public async Task FetchHysteresis() {
      try {
        var tmp = await GetHysteresis();
  
        _Hysteresis = tmp;
        OnPropertyChanged("Hysteresis");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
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
    public System.Double? Hysteresis {
      get {
        return _Hysteresis;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetHysteresis(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Period;
  
    public async Task FetchPeriod() {
      try {
        var tmp = await GetPeriod();
  
        _Period = tmp;
        OnPropertyChanged("Period");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Repetition period or zero. If nonzero, the observer will retrieve the
    /// value and emit
    public System.Single? Period {
      get {
        return _Period;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetPeriod(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaNumericObserverList(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the values of the observed property that were reported by the
    /// most recently emitted Observation event. If the numeric observer has
    /// never emitted an Observation event, returns a list of IEEE
    /// not-a-number values. The order of values in the returned list is
    /// determined by the order of values set by SetObservedProperties, and is
    /// the same as the order of values returned by the Observation event, and
    /// the same as the order of object identifications returned by
    /// GetObservedProperties. The return status indicates whether the value
    /// has been successfully returned.
    public async Task<System.Double[]> GetLastObservation()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double[] Observation;
      OCP1.DecoderArray<System.Double>(OCP1.DecodeDouble)(response.parameters.data, 0, out Observation);
      return Observation;
    }
    
    /// Gets the observer's state. The return value indicates whether the
    /// state was successfully retrieved.
    public async Task<OcaObserverState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaObserverState state;
      OCP1.DecoderEnum8<OcaObserverState>(response.parameters.data, 0, out state);
      return state;
    }
    
    /// Gets the identifications of the properties that the observer observes.
    /// The order of property identifications in the returned list is
    /// determined by the order of property identifications set by
    /// SetObservedProperties, and is the same as the order of values returned
    /// by GetLastObservation and the Observation event. The return value
    /// indicates whether the identifications were successfully retrieved.
    public async Task<OcaProperty[]> GetObservedProperties()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaProperty[] property;
      OCP1.DecoderArray<OcaProperty>(OcaProperty.OCP1Decode)(response.parameters.data, 0, out property);
      return property;
    }
    
    /// Sets the identifications of the properties that the observer observes.
    /// The order of property identifications supplied determines the order of
    /// property identifications returned by GetObservedProperties and the
    /// order of values returned by GetLastObservation and the Observation
    /// event. The return value indicates whether the identifications were
    /// successfully set.
    public async Task SetObservedProperties(OcaProperty[] property)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)property.Length * 17;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<OcaProperty>(OCP1.EncodeClass<OcaProperty>())(buffer, pos, property);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Threshold property. The return value indicates
    /// whether the threshold value was successfully retrieved.
    public async Task<System.Double> GetThreshold()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double Threshold;
      OCP1.DecodeDouble(response.parameters.data, 0, out Threshold);
      return Threshold;
    }
    
    /// Sets the value of the Threshold property. The return value indicates
    /// whether the threshold value was successfully set.
    public async Task SetThreshold(System.Double Threshold)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeDouble(buffer, pos, Threshold);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Operator property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaRelationalOperator> GetOperator()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaRelationalOperator operator_;
      OCP1.DecoderEnum8<OcaRelationalOperator>(response.parameters.data, 0, out operator_);
      return operator_;
    }
    
    /// Sets the value of the Operator property. The return value indicates
    /// whether the operator was successfully set.
    public async Task SetOperator(OcaRelationalOperator operator_)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaRelationalOperator>(buffer, pos, operator_);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the TwoWay property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetTwoWay()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean twoWay;
      OCP1.DecodeBoolean(response.parameters.data, 0, out twoWay);
      return twoWay;
    }
    
    /// Sets the value of the TwoWay property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetTwoWay(System.Boolean twoWay)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, twoWay);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Hysteresis property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Double> GetHysteresis()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double hysteresis;
      OCP1.DecodeDouble(response.parameters.data, 0, out hysteresis);
      return hysteresis;
    }
    
    /// Sets the value of the Hysteresis property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetHysteresis(System.Double hysteresis)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeDouble(buffer, pos, hysteresis);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Period property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Single> GetPeriod()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Single period;
      OCP1.DecodeSingle(response.parameters.data, 0, out period);
      return period;
    }
    
    /// Sets the value of the Period property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetPeriod(System.Single period)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, period);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    private readonly object ObservationLock = new object();
    private event EventHandler<Tuple<OcaEvent, System.Double[]>> _Observation;
    
    private void _ObservationHandler(object sender, Parameters p) {
      var handler = _Observation;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      OcaEvent Event;
      System.Double[] Reading;
      pos = OcaEvent.OCP1Decode(p.data, pos, out Event);
      pos = OCP1.DecoderArray<System.Double>(OCP1.DecodeDouble)(p.data, pos, out Reading);
    
      handler(this, new Tuple<OcaEvent, System.Double[]>(Event, Reading));
    }
    
    /// Event emitted to signal an asynchronous, periodic, or
    /// conditional-periodic observation. This event returns the complete list
    /// of values being observed, regardless of which one(s) may have
    /// triggered it in the first place. The order of values in the returned
    /// list is determined by the order of values set by
    /// SetObservedProperties, and is the same as the order of values returned
    /// by GetLastObservation, and the same as the order of object
    /// identifications returned by GetObservedProperties.
    public event EventHandler<Tuple<OcaEvent, System.Double[]>> Observation
    {
      add {
        lock (ObservationLock) {
          if (_Observation == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._ObservationHandler);
          }
          _Observation += value;
        }
      }
      remove {
        lock (ObservationLock) {
          _Observation -= value;
          if (_Observation == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._ObservationHandler);
          }
        }
      }
    }
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
      if (id.PropertyIndex == 2)
        return "ObservedProperties";
      if (id.PropertyIndex == 3)
        return "Threshold";
      if (id.PropertyIndex == 4)
        return "Operator";
      if (id.PropertyIndex == 5)
        return "TwoWay";
      if (id.PropertyIndex == 6)
        return "Hysteresis";
      if (id.PropertyIndex == 7)
        return "Period";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaObserverState tmp;
        OCP1.DecoderEnum8<OcaObserverState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaProperty[] tmp;
        OCP1.DecoderArray<OcaProperty>(OcaProperty.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ObservedProperties = tmp;
          OnPropertyChanged("ObservedProperties");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Threshold = tmp;
          OnPropertyChanged("Threshold");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaRelationalOperator tmp;
        OCP1.DecoderEnum8<OcaRelationalOperator>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Operator = tmp;
          OnPropertyChanged("Operator");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TwoWay = tmp;
          OnPropertyChanged("TwoWay");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Hysteresis = tmp;
          OnPropertyChanged("Hysteresis");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Period = tmp;
          OnPropertyChanged("Period");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchState());
      ret.Add(FetchObservedProperties());
      ret.Add(FetchThreshold());
      ret.Add(FetchOperator());
      ret.Add(FetchTwoWay());
      ret.Add(FetchHysteresis());
      ret.Add(FetchPeriod());
  
      return ret;
    }
  
  }
  
  ///  Device action that starts, executes, and (normally) stops Use cases  
  /// Ramper Show control cues MIDI notes Paging system calls Cue-oriented
  /// mixer actions (maybe only rampers, maybe not)   Simple tasks   Simple
  /// tasks are relatively featureless actions that start/run/stop. OcaTask
  /// would be the root class with no features other than run parameters,
  /// status, etc. Subclasses would be defined to have specific attributes
  /// (e.g. OcaRamper has Goal value)   Complex tasks   Complex tasks are
  /// tasks with multiple control parameters of various types. For example,
  /// a MIDI note task would need pitch, volume, and other parameters.
  /// Complex tasks should not be implemented by subclassing OcaTask,
  /// because the resulting subclasses would be too complex and too
  /// numerous.  Instead, we propose to define a kind of task (OcaBlockTask)
  /// that links to a block. The block can then contain the complex features
  /// in the usual way.   Slots   Some (although not all) devices
  /// preallocate resources for task execution. We call these resources
  /// "slots". Slots are recorded in the collection Slots of OcaTaskManager.
  /// A task may be automatically or manually assigned to a slot. 
  public class OcaTask : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 12 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private OcaTaskStatus _Status;
  
    public async Task FetchStatus() {
      try {
        var tmp = await GetStatus();
  
        _Status = tmp;
        OnPropertyChanged("Status");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Status of the task = task state + task state parameter
    public OcaTaskStatus Status {
      get {
        return _Status;
      }
    }
  
    private System.UInt16? _Slot;
  
    public async Task FetchSlot() {
      try {
        var tmp = await GetSlot();
  
        _Slot = tmp;
        OnPropertyChanged("Slot");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// ID of the task slot in which this task executes, or zero if device
    /// doesn't use task slots.
    public System.UInt16? Slot {
      get {
        return _Slot;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSlot(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaTimeMode _TimeMode;
  
    public async Task FetchTimeMode() {
      try {
        var tmp = await GetTimeMode();
  
        _TimeMode = tmp;
        OnPropertyChanged("TimeMode");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Absolute or Relative time.
    public OcaTimeMode TimeMode {
      get {
        return _TimeMode;
      }
      set {
        SetTimeMode(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaTimeUnits _TimeUnits;
  
    public async Task FetchTimeUnits() {
      try {
        var tmp = await GetTimeUnits();
  
        _TimeUnits = tmp;
        OnPropertyChanged("TimeUnits");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Seconds or samples
    public OcaTimeUnits TimeUnits {
      get {
        return _TimeUnits;
      }
      set {
        SetTimeUnits(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _ClockONo;
  
    public async Task FetchClockONo() {
      try {
        var tmp = await GetClockONo();
  
        _ClockONo = tmp;
        OnPropertyChanged("ClockONo");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// ONo of relevant OcaTimeSource object, if TimeUnits=seconds, or ONo of
    /// relevant OcaMediaClock3 object, if TimeUnits=seconds, or Zero, if the
    /// device has no such objects.
    public System.UInt32? ClockONo {
      get {
        return _ClockONo;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetClockONo(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt64? _StartTime;
  
    public async Task FetchStartTime() {
      try {
        var tmp = await GetStartTime();
  
        _StartTime = tmp;
        OnPropertyChanged("StartTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Time at which to start task, or zero if task will be manually started.
    /// If TimeMode=Relative, the actual event start time equals the value of
    /// StartTime plus the absolute time that StartTime was most recently set.
    /// If TimeMode=Absolute, the actual event start time equals the value of
    /// StartTime
    public System.UInt64? StartTime {
      get {
        return _StartTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetStartTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Duration;
    public System.Single? MinDuration;
    public System.Single? MaxDuration;
  
    public async Task FetchDuration() {
      try {
        var tmp = await GetDuration();
  
        _Duration = tmp.Item1;
        if (tmp.Count > 1)
          MinDuration = tmp.Item2;
        if (tmp.Count > 2)
          MaxDuration = tmp.Item3;
        OnPropertyChanged("Duration");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Duration of task execution, or zero to run until complete or
    /// explicitly stopped.
    public System.Single? Duration {
      get {
        return _Duration;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDuration(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaTask(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Executes the given command. The return value indicates whether the
    /// command was successfully executed.
    public async Task Control(OcaTaskCommand Command, System.Byte[] StateParameter)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
        bytes += OCP1.EncodedLengthBlob(StateParameter);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTaskCommand>(buffer, pos, Command);
        pos = OCP1.EncodeBlob(buffer, pos, StateParameter);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets current status of ramper. The return value indicates whether the
    /// status was successfully retrieved.
    public async Task<OcaTaskStatus> GetStatus()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTaskStatus State;
      OcaTaskStatus.OCP1Decode(response.parameters.data, 0, out State);
      return State;
    }
    
    /// Gets task slot index. The return value indicates whether the value was
    /// successfully retrieved. Returns zero if task is not assigned to a
    /// slot. Returns NotImplemented status if device does not use slots.
    public async Task<System.UInt16> GetSlot()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 ID;
      OCP1.DecodeUInt16(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Sets task slot index. The return value indicates whether the value was
    /// successfully set. If a value of zero is provided, removes task from
    /// all slots. Returns NotImplemented status if device does not use slots.
    public async Task SetSlot(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets task time mode (absolute or relative). The return value indicates
    /// whether the time mode was successfully retrieved.
    public async Task<OcaTimeMode> GetTimeMode()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeMode TimeMode;
      OCP1.DecoderEnum8<OcaTimeMode>(response.parameters.data, 0, out TimeMode);
      return TimeMode;
    }
    
    /// Sets task time mode (absolute or relative). The return value indicates
    /// whether the time mode was successfully set.
    public async Task SetTimeMode(OcaTimeMode TimeMode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTimeMode>(buffer, pos, TimeMode);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets task time units (seconds or samples). The return value indicates
    /// whether the time mode was successfully retrieved.
    public async Task<OcaTimeUnits> GetTimeUnits()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeUnits TimeUnits;
      OCP1.DecoderEnum8<OcaTimeUnits>(response.parameters.data, 0, out TimeUnits);
      return TimeUnits;
    }
    
    /// Sets task time units (seconds or samples). The return value indicates
    /// whether the time units were successfully set.
    public async Task SetTimeUnits(OcaTimeUnits TimeUnits)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTimeUnits>(buffer, pos, TimeUnits);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets object number of clock source (OcaTimeSource if
    /// TimeUnits=seconds, or OcaMediaClock3 if TimeUnits=samples) . A zero
    /// value indicates the clock source is the device's internal time or
    /// sample clock. The return value indicates whether the object number was
    /// successfully retrieved.
    public async Task<System.UInt32> GetClockONo()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 ClockONo;
      OCP1.DecodeUInt32(response.parameters.data, 0, out ClockONo);
      return ClockONo;
    }
    
    /// Sets object number of clock source (OcaTimeSource if
    /// TimeUnits=seconds, or OcaMediaClock3 if TimeUnits=samples) . A zero
    /// value indicates the clock source is the device's internal time or
    /// sample clock. The return value indicates whether the object number was
    /// successfully set.
    public async Task SetClockONo(System.UInt32 ClockONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ClockONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets task start time. The return value indicates whether the start
    /// time was successfully retrieved.
    public async Task<System.UInt64> GetStartTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt64 StartTime;
      OCP1.DecodeUInt64(response.parameters.data, 0, out StartTime);
      return StartTime;
    }
    
    /// Sets task start time. The return value indicates whether the start
    /// time was successfully set.
    public async Task SetStartTime(System.UInt64 TimeMode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt64(buffer, pos, TimeMode);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets task duration. The return value indicates whether the duration
    /// was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDuration()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Duration = default(System.Single);
        System.Single miinDuration = default(System.Single);
        System.Single maxDuration = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Duration);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out miinDuration);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxDuration);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Duration, miinDuration, maxDuration);
      }
    }
    
    /// Sets task duration. The return value indicates whether the duration
    /// was successfully set.
    public async Task SetDuration(System.Single Duration)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Duration);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Status";
      if (id.PropertyIndex == 2)
        return "Slot";
      if (id.PropertyIndex == 3)
        return "TimeMode";
      if (id.PropertyIndex == 4)
        return "TimeUnits";
      if (id.PropertyIndex == 5)
        return "ClockONo";
      if (id.PropertyIndex == 6)
        return "StartTime";
      if (id.PropertyIndex == 7)
        return "Duration";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaTaskStatus tmp;
        OcaTaskStatus.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Status = tmp;
          OnPropertyChanged("Status");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Slot = tmp;
          OnPropertyChanged("Slot");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaTimeMode tmp;
        OCP1.DecoderEnum8<OcaTimeMode>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TimeMode = tmp;
          OnPropertyChanged("TimeMode");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaTimeUnits tmp;
        OCP1.DecoderEnum8<OcaTimeUnits>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TimeUnits = tmp;
          OnPropertyChanged("TimeUnits");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ClockONo = tmp;
          OnPropertyChanged("ClockONo");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.UInt64 tmp;
        OCP1.DecodeUInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _StartTime = tmp;
          OnPropertyChanged("StartTime");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Duration = tmp;
          OnPropertyChanged("Duration");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDuration = tmp;
          OnPropertyChanged("MinDuration");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDuration = tmp;
          OnPropertyChanged("MaxDuration");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchStatus());
      ret.Add(FetchSlot());
      ret.Add(FetchTimeMode());
      ret.Add(FetchTimeUnits());
      ret.Add(FetchClockONo());
      ret.Add(FetchStartTime());
      ret.Add(FetchDuration());
  
      return ret;
    }
  
  }
  
  /// Base class for constructors of OcaTask objects. Used by the OcaBlock
  /// method ConstructMemberUsingFactory(...) to create tasks.
  public class OcaTaskFactory : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 13 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private System.UInt16? _Slot;
  
    public async Task FetchSlot() {
      try {
        var tmp = await GetSlot();
  
        _Slot = tmp;
        OnPropertyChanged("Slot");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Index of the task slot in which this task being constructed will
    /// execute, or zero if device doesn't use task slots.
    public System.UInt16? Slot {
      get {
        return _Slot;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetSlot(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaTimeMode _TimeMode;
  
    public async Task FetchTimeMode() {
      try {
        var tmp = await GetTimeMode();
  
        _TimeMode = tmp;
        OnPropertyChanged("TimeMode");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Absolute or Relative time constructed task will use.
    public OcaTimeMode TimeMode {
      get {
        return _TimeMode;
      }
      set {
        SetTimeMode(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt64? _StartTime;
  
    public async Task FetchStartTime() {
      try {
        var tmp = await GetStartTime();
  
        _StartTime = tmp;
        OnPropertyChanged("StartTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Time at which task being constructed will start, or zero if task will
    /// be started manually. If TimeMode=Relative, the actual event start time
    /// equals the value of StartTime plus the absolute time that StartTime
    /// was most recently set. If TimeMode=Absolute, the actual event start
    /// time equals the value of StartTime
    public System.UInt64? StartTime {
      get {
        return _StartTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetStartTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Duration;
    public System.Single? MinDuration;
    public System.Single? MaxDuration;
  
    public async Task FetchDuration() {
      try {
        var tmp = await GetDuration();
  
        _Duration = tmp.Item1;
        if (tmp.Count > 1)
          MinDuration = tmp.Item2;
        if (tmp.Count > 2)
          MaxDuration = tmp.Item3;
        OnPropertyChanged("Duration");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Duration of execution of task being constructed, or zero if it will
    /// run until complete or explicitly stopped.
    public System.Single? Duration {
      get {
        return _Duration;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDuration(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaTaskFactory(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Executes the given command. The return value indicates whether the
    /// command was successfully executed.
    public async Task Control(OcaTaskCommand Command)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTaskCommand>(buffer, pos, Command);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets current state of ramper. The return value indicates whether the
    /// state was successfully retrieved.
    public async Task<OcaTaskState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTaskState State;
      OCP1.DecoderEnum8<OcaTaskState>(response.parameters.data, 0, out State);
      return State;
    }
    
    /// Gets task slot ID. The return value indicates whether the value was
    /// successfully retrieved. Returns zero if task is not assigned to a
    /// slot. Returns NotImplemented status if device does not use slots.
    public async Task<System.UInt16> GetSlot()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 ID;
      OCP1.DecodeUInt16(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Sets task slot ID. The return value indicates whether the value was
    /// successfully set. If a value of zero is provided, removes task from
    /// all slots. Returns NotImplemented status if device does not use slots.
    public async Task SetSlot(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets task time mode (absolute or relative). The return value indicates
    /// whether the time mode was successfully retrieved.
    public async Task<OcaTimeMode> GetTimeMode()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeMode TimeMode;
      OCP1.DecoderEnum8<OcaTimeMode>(response.parameters.data, 0, out TimeMode);
      return TimeMode;
    }
    
    /// Sets task time mode (absolute or relative). The return value indicates
    /// whether the time mode was successfully set.
    public async Task SetTimeMode(OcaTimeMode TimeMode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTimeMode>(buffer, pos, TimeMode);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets task start time. The return value indicates whether the start
    /// time was successfully retrieved.
    public async Task<System.UInt64> GetStartTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt64 StartTime;
      OCP1.DecodeUInt64(response.parameters.data, 0, out StartTime);
      return StartTime;
    }
    
    /// Sets task start time. The return value indicates whether the start
    /// time was successfully set.
    public async Task SetStartTime(System.UInt64 TimeMode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt64(buffer, pos, TimeMode);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets task duration. The return value indicates whether the duration
    /// was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDuration()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Duration = default(System.Single);
        System.Single miinDuration = default(System.Single);
        System.Single maxDuration = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Duration);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out miinDuration);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxDuration);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Duration, miinDuration, maxDuration);
      }
    }
    
    /// Sets task duration. The return value indicates whether the duration
    /// was successfully set.
    public async Task SetDuration(System.Single Duration)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Duration);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Slot";
      if (id.PropertyIndex == 2)
        return "TimeMode";
      if (id.PropertyIndex == 3)
        return "StartTime";
      if (id.PropertyIndex == 4)
        return "Duration";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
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
          _Slot = tmp;
          OnPropertyChanged("Slot");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaTimeMode tmp;
        OCP1.DecoderEnum8<OcaTimeMode>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TimeMode = tmp;
          OnPropertyChanged("TimeMode");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.UInt64 tmp;
        OCP1.DecodeUInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _StartTime = tmp;
          OnPropertyChanged("StartTime");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Duration = tmp;
          OnPropertyChanged("Duration");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDuration = tmp;
          OnPropertyChanged("MinDuration");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDuration = tmp;
          OnPropertyChanged("MaxDuration");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchSlot());
      ret.Add(FetchTimeMode());
      ret.Add(FetchStartTime());
      ret.Add(FetchDuration());
  
      return ret;
    }
  
  }
  
  /// A group of tasks that may be started and stopped as a unit.
  public class OcaTaskGroup : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 14 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private System.UInt16? _ID;
  
    public async Task FetchID() {
      try {
        var tmp = await GetID();
  
        _ID = tmp;
        OnPropertyChanged("ID");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Arbitrary ID of task group.
    public System.UInt16? ID {
      get {
        return _ID;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetID(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32[] _Tasks;
  
    public async Task FetchTasks() {
      try {
        var tmp = await GetTasks();
  
        _Tasks = tmp;
        OnPropertyChanged("Tasks");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of ONos of tasks in group.
    public System.UInt32[] Tasks {
      get {
        return _Tasks;
      }
    }
  
  
  
    public OcaTaskGroup(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Performs the requested command. The return value indicates whether the
    /// operation was successful.
    public async Task Control(OcaTaskCommand Command, System.Byte[] StateParameter)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
        bytes += OCP1.EncodedLengthBlob(StateParameter);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTaskCommand>(buffer, pos, Command);
        pos = OCP1.EncodeBlob(buffer, pos, StateParameter);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Adds a task to the task group. The return value indicates whether the
    /// task was successfully added. Optional method, may not be supported in
    /// all implementations.
    public async Task AddTask(System.UInt32 TaskONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, TaskONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Deletes a task from the task group. The return value indicates whether
    /// the task was successfully deleted. Optional method, may not be
    /// supported in all implementations.
    public async Task DeleteTask(System.UInt32 TaskONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, TaskONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves the list of ONos of the tasks in the task group. The return
    /// value indicates whether the list was successfully retrieved. Optional
    /// method, may not be supported in all implementations.
    public async Task<System.UInt32[]> GetTasks()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] TaskONos;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out TaskONos);
      return TaskONos;
    }
    
    /// Gets the value of the ID property. The return value indicates whether
    /// the value was successfully retrieved.
    public async Task<System.UInt16> GetID()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 ID;
      OCP1.DecodeUInt16(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Sets the value of the ID property. The return value indicates whether
    /// the value was successfully set. Optional method, may not be supported
    /// in all implementations.
    public async Task SetID(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ID";
      if (id.PropertyIndex == 2)
        return "Tasks";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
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
          _ID = tmp;
          OnPropertyChanged("ID");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Tasks = tmp;
          OnPropertyChanged("Tasks");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchID());
      ret.Add(FetchTasks());
  
      return ret;
    }
  
  }
  
  /// Agent that gradually changes a property setting from one value to
  /// another. Works on a scalar numeric or boolean property of a specified
  /// object. Does not work for array, list, map, struct, or string
  /// properties. Subclass of OcaTask, q.v. Contains timer features to allow
  /// ramps to start immediately or at any time in the future. This is a
  /// weakly typed class. All ramping parameters are specified as a
  /// <see cref="DeusO.AES70.OcaFloat64" /> numbers.  For unsigned integer
  /// targets, the ramping parameters are coerced to
  /// <see cref="DeusO.AES70.OcaUint64" /> before comparing.  For signed
  /// integer targets, the ramping parameters are coerced to
  /// <see cref="DeusO.AES70.OcaInt64" /> before comparing.  For boolean
  /// values, the the ramping parameters are coerced to OcaUint8. True is
  /// assigned the value One, False is assigned the value Zero. 
  public class OcaRamperTask : OcaTask
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 12, 1 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private OcaProperty _RampedProperty;
  
    public async Task FetchRampedProperty() {
      try {
        var tmp = await GetRampedProperty();
  
        _RampedProperty = tmp;
        OnPropertyChanged("RampedProperty");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Identification of the property being ramped.
    public OcaProperty RampedProperty {
      get {
        return _RampedProperty;
      }
      set {
        SetRampedProperty(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaRamperInterpolationLaw _InterpolationLaw;
  
    public async Task FetchInterpolationLaw() {
      try {
        var tmp = await GetInterpolationLaw();
  
        _InterpolationLaw = tmp;
        OnPropertyChanged("InterpolationLaw");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Ramper interpolation law
    public OcaRamperInterpolationLaw InterpolationLaw {
      get {
        return _InterpolationLaw;
      }
      set {
        SetInterpolationLaw(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Double? _Goal;
  
    public async Task FetchGoal() {
      try {
        var tmp = await GetGoal();
  
        _Goal = tmp;
        OnPropertyChanged("Goal");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Final value of ramp. Datatype is target property's datatype.
    public System.Double? Goal {
      get {
        return _Goal;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetGoal(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaRamperTask(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets definition of ramped property. The return value indicates whether
    /// the object number was successfully retrieved.
    public async Task<OcaProperty> GetRampedProperty()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaProperty property;
      OcaProperty.OCP1Decode(response.parameters.data, 0, out property);
      return property;
    }
    
    /// Defines property to be ramped. The return value indicates whether the
    /// definition was successful.
    public async Task SetRampedProperty(OcaProperty property)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 17;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaProperty>()(buffer, pos, property);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves interpolation law setting. The return value indicates
    /// whether the setting was successfully retrieved.
    public async Task<OcaRamperInterpolationLaw> GetInterpolationLaw()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaRamperInterpolationLaw law;
      OCP1.DecoderEnum8<OcaRamperInterpolationLaw>(response.parameters.data, 0, out law);
      return law;
    }
    
    /// Sets ramp interpolation law. The return value indicates whether the
    /// law was successfully set.
    public async Task SetInterpolationLaw(OcaRamperInterpolationLaw law)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaRamperInterpolationLaw>(buffer, pos, law);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves ramp goal value. The return value indicates whether the
    /// duration was successfully retrieved.
    public async Task<System.Double> GetGoal()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double goal;
      OCP1.DecodeDouble(response.parameters.data, 0, out goal);
      return goal;
    }
    
    /// Sets ramp goal value. The return value indicates whether the duration
    /// was successfully set.
    public async Task SetGoal(System.Double goal)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeDouble(buffer, pos, goal);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 4) return null;
      if (id.DefLevel < 4) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "RampedProperty";
      if (id.PropertyIndex == 2)
        return "InterpolationLaw";
      if (id.PropertyIndex == 3)
        return "Goal";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 4) return;
      if (ID.DefLevel < 4)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaProperty tmp;
        OcaProperty.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _RampedProperty = tmp;
          OnPropertyChanged("RampedProperty");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaRamperInterpolationLaw tmp;
        OCP1.DecoderEnum8<OcaRamperInterpolationLaw>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _InterpolationLaw = tmp;
          OnPropertyChanged("InterpolationLaw");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Goal = tmp;
          OnPropertyChanged("Goal");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchRampedProperty());
      ret.Add(FetchInterpolationLaw());
      ret.Add(FetchGoal());
  
      return ret;
    }
  
  }
  
  /// A media clock, internal or external. OCA Connection Management 3
  /// (OCA-CM3) version.
  public class OcaMediaClock3 : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 15 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private OcaMediaClockAvailability _Availability;
  
    public async Task FetchAvailability() {
      try {
        var tmp = await GetAvailability();
  
        _Availability = tmp;
        OnPropertyChanged("Availability");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Availability of media clock.
    public OcaMediaClockAvailability Availability {
      get {
        return _Availability;
      }
      set {
        SetAvailability(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
    private System.UInt64? _Offset;
  
    public async Task FetchOffset() {
      try {
        var tmp = await GetOffset();
  
        _Offset = tmp;
        OnPropertyChanged("Offset");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Offset of media clock time from reference time. MediaClockTime =
    /// ReferenceTime + Offset .
    public System.UInt64? Offset {
      get {
        return _Offset;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetOffset(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaMediaClockRate _CurrentRate;
  
    public async Task FetchCurrentRate() {
      try {
        var tmp = await GetCurrentRate();
  
        _CurrentRate = tmp;
        OnPropertyChanged("CurrentRate");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Current clock rate
    public OcaMediaClockRate CurrentRate {
      get {
        return _CurrentRate;
      }
    }
  
    private Dictionary<System.UInt32, OcaMediaClockRate[]> _SupportedRates;
  
    public async Task FetchSupportedRates() {
      try {
        var tmp = await GetSupportedRates();
  
        _SupportedRates = tmp;
        OnPropertyChanged("SupportedRates");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Map of supported rates for each supported time source. Key of map is
    /// ONo of supported time source; value is list of supported clock rates
    /// for the given time source. Private parameter, does not generate
    /// property-change events.
    public Dictionary<System.UInt32, OcaMediaClockRate[]> SupportedRates {
      get {
        return _SupportedRates;
      }
    }
  
  
  
    public OcaMediaClock3(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Availability property. The return value
    /// indicates whether the value was successfully retrieved.
    public async Task<OcaMediaClockAvailability> GetAvailability()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaClockAvailability Availability;
      OCP1.DecoderEnum8<OcaMediaClockAvailability>(response.parameters.data, 0, out Availability);
      return Availability;
    }
    
    /// Sets the value of the Availability property. The return value
    /// indicates whether the value was successfully set. Optional method, may
    /// not be supported in all implementations.
    public async Task SetAvailability(OcaMediaClockAvailability Availability)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaMediaClockAvailability>(buffer, pos, Availability);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the current clock rate and the ONo of the associated
    /// OcaTimeSource object. The return value indicates whether the value was
    /// successfully retrieved.
    public async Task<Arguments<OcaMediaClockRate, System.UInt32>> GetCurrentRate()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        OcaMediaClockRate Rate = default(OcaMediaClockRate);
        System.UInt32 TimeSourceONo = default(System.UInt32);
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OcaMediaClockRate.OCP1Decode(p.data, pos, out Rate);
          if (count == 1) break;
          pos = OCP1.DecodeUInt32(p.data, pos, out TimeSourceONo);
        } while (false);
    
        return new Arguments<OcaMediaClockRate, System.UInt32>(count, Rate, TimeSourceONo);
      }
    }
    
    /// Sets the clock rate and the ONo of the associated OcaTimeSource
    /// object. The return value indicates whether the value was successfully
    /// set. Optional method, may not be supported in all implementations.
    public async Task SetCurrentRate(OcaMediaClockRate Rate, System.UInt32 TimeSourceONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 16;
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaMediaClockRate>()(buffer, pos, Rate);
        pos = OCP1.EncodeUInt32(buffer, pos, TimeSourceONo);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the offset of this media clock's time from that of the associated
    /// OcaTimeSource object. The return value indicates whether the value was
    /// successfully retrieved.
    public async Task<System.UInt64> GetOffset()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt64 Offset;
      OCP1.DecodeUInt64(response.parameters.data, 0, out Offset);
      return Offset;
    }
    
    /// Sets the offset of this media clock's time from that of the associated
    /// OcaTimeSource object. The return value indicates whether the value was
    /// successfully set. Optional method, may not be supported in all
    /// implementations.
    public async Task SetOffset(System.UInt64 Offset)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt64(buffer, pos, Offset);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of supported media clock rates for the given time
    /// source. The return value indicates whether the list was successfully
    /// retrieved.
    public async Task<Dictionary<System.UInt32, OcaMediaClockRate[]>> GetSupportedRates()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt32, OcaMediaClockRate[]> Rates;
      OCP1.DecoderMap<System.UInt32, OcaMediaClockRate[]>(OCP1.DecodeUInt32, OCP1.DecoderArray<OcaMediaClockRate>(OcaMediaClockRate.OCP1Decode))(response.parameters.data, 0, out Rates);
      return Rates;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Availability";
      if (id.PropertyIndex == 2)
        return "TimeSourceONo";
      if (id.PropertyIndex == 3)
        return "Offset";
      if (id.PropertyIndex == 4)
        return "CurrentRate";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaMediaClockAvailability tmp;
        OCP1.DecoderEnum8<OcaMediaClockAvailability>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Availability = tmp;
          OnPropertyChanged("Availability");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.UInt64 tmp;
        OCP1.DecodeUInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Offset = tmp;
          OnPropertyChanged("Offset");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaMediaClockRate tmp;
        OcaMediaClockRate.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _CurrentRate = tmp;
          OnPropertyChanged("CurrentRate");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchAvailability());
      ret.Add(FetchOffset());
      ret.Add(FetchCurrentRate());
      ret.Add(FetchSupportedRates());
  
      return ret;
    }
  
  }
  
  /// A time source, internal or external. See RFC 7273 for a detailed
  /// discussion of time sources.
  public class OcaTimeSource : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 16 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private OcaTimeSourceAvailability _Availability;
  
    public async Task FetchAvailability() {
      try {
        var tmp = await GetAvailability();
  
        _Availability = tmp;
        OnPropertyChanged("Availability");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Availability of this time source.
    public OcaTimeSourceAvailability Availability {
      get {
        return _Availability;
      }
    }
  
    private OcaTimeProtocol _Protocol;
  
    public async Task FetchProtocol() {
      try {
        var tmp = await GetProtocol();
  
        _Protocol = tmp;
        OnPropertyChanged("Protocol");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Time transport protocol used by this time source
    public OcaTimeProtocol Protocol {
      get {
        return _Protocol;
      }
      set {
        SetProtocol(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.String _Parameters;
  
    public async Task FetchParameters() {
      try {
        var tmp = await GetParameters();
  
        _Parameters = tmp;
        OnPropertyChanged("Parameters");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Parameters (identifiers, modifiers, etc.) for this time source .
    /// Content is an SDP timestamp reference specification as defined in
    /// RFC7273, section 4.8.
    public System.String Parameters {
      get {
        return _Parameters;
      }
      set {
        SetParameters(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaTimeReferenceType _ReferenceType;
  
    public async Task FetchReferenceType() {
      try {
        var tmp = await GetReferenceType();
  
        _ReferenceType = tmp;
        OnPropertyChanged("ReferenceType");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Type of time reference to which this time source is synced, if any.
    public OcaTimeReferenceType ReferenceType {
      get {
        return _ReferenceType;
      }
      set {
        SetReferenceType(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.String _ReferenceID;
  
    public async Task FetchReferenceID() {
      try {
        var tmp = await GetReferenceID();
  
        _ReferenceID = tmp;
        OnPropertyChanged("ReferenceID");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Identifier of reference to which this time source is synced, if any.
    /// Not needed for all reference types.
    public System.String ReferenceID {
      get {
        return _ReferenceID;
      }
      set {
        SetReferenceID(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaTimeSourceSyncStatus _SyncStatus;
  
    public async Task FetchSyncStatus() {
      try {
        var tmp = await GetSyncStatus();
  
        _SyncStatus = tmp;
        OnPropertyChanged("SyncStatus");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Synchronization status of this time source.
    public OcaTimeSourceSyncStatus SyncStatus {
      get {
        return _SyncStatus;
      }
    }
  
  
  
    public OcaTimeSource(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Availability property. The return value
    /// indicates whether the value was successfully retrieved.
    public async Task<OcaTimeSourceAvailability> GetAvailability()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeSourceAvailability Availability;
      OCP1.DecoderEnum8<OcaTimeSourceAvailability>(response.parameters.data, 0, out Availability);
      return Availability;
    }
    
    /// Gets the value of the Protocol property. The return value indicates
    /// whether the value was successfully retrieved.
    public async Task<OcaTimeProtocol> GetProtocol()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeProtocol Protocol;
      OCP1.DecoderEnum8<OcaTimeProtocol>(response.parameters.data, 0, out Protocol);
      return Protocol;
    }
    
    /// Sets the value of the Protocol property. The return value indicates
    /// whether the value was successfully set.
    public async Task SetProtocol(OcaTimeProtocol Protocol)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTimeProtocol>(buffer, pos, Protocol);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Parameters property. The return value indicates
    /// whether the value was successfully retrieved.
    public async Task<System.String> GetParameters()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Parameters;
      OCP1.DecodeString(response.parameters.data, 0, out Parameters);
      return Parameters;
    }
    
    /// Sets the value of the Parameters property. The return value indicates
    /// whether the value was successfully set. Optional method, may not be
    /// supported in all implementations.
    public async Task SetParameters(System.String Parameters)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Parameters);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Parameters);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the time reference type. The return value indicates whether the
    /// value was successfully retrieved.
    public async Task<OcaTimeReferenceType> GetReferenceType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeReferenceType ReferenceType;
      OCP1.DecoderEnum8<OcaTimeReferenceType>(response.parameters.data, 0, out ReferenceType);
      return ReferenceType;
    }
    
    /// Sets the time reference type. The return value indicates whether the
    /// value was successfully set. Optional method, may not be supported in
    /// all implementations.
    public async Task SetReferenceType(OcaTimeReferenceType ReferenceType)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTimeReferenceType>(buffer, pos, ReferenceType);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the timing source ID. The return value indicates whether the
    /// value was successfully retrieved. Optional method, not required for
    /// all time reference types.
    public async Task<System.String> GetReferenceID()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String ID;
      OCP1.DecodeString(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Sets the time reference ID. The return value indicates whether the ID
    /// was successfully set. Optional method, not required for all time
    /// reference types.
    public async Task SetReferenceID(System.String ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(ID);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the synchronization status of this time source. The return value
    /// indicates whether the value was successfully retrieved.
    public async Task<OcaTimeSourceSyncStatus> GetSyncStatus()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeSourceSyncStatus SyncStatus;
      OCP1.DecoderEnum8<OcaTimeSourceSyncStatus>(response.parameters.data, 0, out SyncStatus);
      return SyncStatus;
    }
    
    /// Resets this time source. Changes Availability to Unavailable, then
    /// initiates a new synchronization sequence. The return value indicates
    /// whether the reset was successful.
    public async Task Reset()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Availability";
      if (id.PropertyIndex == 2)
        return "Protocol";
      if (id.PropertyIndex == 3)
        return "Parameters";
      if (id.PropertyIndex == 4)
        return "ReferenceType";
      if (id.PropertyIndex == 5)
        return "ReferenceID";
      if (id.PropertyIndex == 6)
        return "SyncStatus";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaTimeSourceAvailability tmp;
        OCP1.DecoderEnum8<OcaTimeSourceAvailability>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Availability = tmp;
          OnPropertyChanged("Availability");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaTimeProtocol tmp;
        OCP1.DecoderEnum8<OcaTimeProtocol>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Protocol = tmp;
          OnPropertyChanged("Protocol");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Parameters = tmp;
          OnPropertyChanged("Parameters");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaTimeReferenceType tmp;
        OCP1.DecoderEnum8<OcaTimeReferenceType>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ReferenceType = tmp;
          OnPropertyChanged("ReferenceType");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ReferenceID = tmp;
          OnPropertyChanged("ReferenceID");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        OcaTimeSourceSyncStatus tmp;
        OCP1.DecoderEnum8<OcaTimeSourceSyncStatus>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SyncStatus = tmp;
          OnPropertyChanged("SyncStatus");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchAvailability());
      ret.Add(FetchProtocol());
      ret.Add(FetchParameters());
      ret.Add(FetchReferenceType());
      ret.Add(FetchReferenceID());
      ret.Add(FetchSyncStatus());
  
      return ret;
    }
  
  }
  
  /// Physical position of device or an element of it. Three position
  /// coordinates, three rotation coordinates.
  public class OcaPhysicalPosition : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 17 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private System.Single[] _PositionAndRotation;
    public System.Single[] MinPositionAndRotation;
    public System.Single[] MaxPositionAndRotation;
  
    public async Task FetchPositionAndRotation() {
      try {
        var tmp = await GetPositionAndRotation();
  
        _PositionAndRotation = tmp.Item1;
        if (tmp.Count > 1)
          MinPositionAndRotation = tmp.Item2;
        if (tmp.Count > 2)
          MaxPositionAndRotation = tmp.Item3;
        OnPropertyChanged("PositionAndRotation");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// X, Y, Z rX, rY, rZ. See datatype definition for more definitions.
    public System.Single[] PositionAndRotation {
      get {
        return _PositionAndRotation;
      }
      set {
        SetPositionAndRotation(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaPositionAndRotationFlags _PositionAndRotationFlags;
  
    public async Task FetchPositionAndRotationFlags() {
      try {
        var tmp = await GetPositionAndRotationFlags();
  
        _PositionAndRotationFlags = tmp;
        OnPropertyChanged("PositionAndRotationFlags");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Flags indicating which of the six coordinates are used.
    public OcaPositionAndRotationFlags PositionAndRotationFlags {
      get {
        return _PositionAndRotationFlags;
      }
      set {
        SetPositionAndRotationFlags(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaPhysicalPosition(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Retrieves value of property PositionAndRotation. Result indicates
    /// whether retrieval was successful.
    public async Task<Arguments<System.Single[], System.Single[], System.Single[]>> GetPositionAndRotation()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single[] PositionAndRotation = default(System.Single[]);
        System.Single[] minPositionAndRotation = default(System.Single[]);
        System.Single[] maxPositionAndRotation = default(System.Single[]);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecoderArrayFixedLen<System.Single>(6, OCP1.DecodeSingle)(p.data, pos, out PositionAndRotation);
          if (count == 1) break;
          pos = OCP1.DecoderArrayFixedLen<System.Single>(6, OCP1.DecodeSingle)(p.data, pos, out minPositionAndRotation);
          if (count == 2) break;
          pos = OCP1.DecoderArrayFixedLen<System.Single>(6, OCP1.DecodeSingle)(p.data, pos, out maxPositionAndRotation);
        } while (false);
    
        return new Arguments<System.Single[], System.Single[], System.Single[]>(count, PositionAndRotation, minPositionAndRotation, maxPositionAndRotation);
      }
    }
    
    /// Sets value of property PositionAndRotation. Result indicates whether
    /// setting was successful. This is an optional method, not implemented
    /// for read-only position objects.
    public async Task SetPositionAndRotation(System.Single[] PositionAndRotation)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 24;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArrayFixedLen<System.Single>(6, OCP1.EncodeSingle)(buffer, pos, PositionAndRotation);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves value of property PositionAndRotationFlags. Result indicates
    /// whether retrieval was successful.
    public async Task<OcaPositionAndRotationFlags> GetPositionAndRotationFlags()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPositionAndRotationFlags Flags;
      OCP1.DecoderEnum16<OcaPositionAndRotationFlags>(response.parameters.data, 0, out Flags);
      return Flags;
    }
    
    /// Sets value of property PositionAndRotationFlags. Result indicates
    /// whether setting was successful. This is an optional method, only
    /// implemented for configurable position objects.
    public async Task SetPositionAndRotationFlags(OcaPositionAndRotationFlags Flags)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum16<OcaPositionAndRotationFlags>(buffer, pos, Flags);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "PositionAndRotation";
      if (id.PropertyIndex == 2)
        return "PositionAndRotationFlags";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        System.Single[] tmp;
        OCP1.DecoderArrayFixedLen<System.Single>(6, OCP1.DecodeSingle)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _PositionAndRotation = tmp;
          OnPropertyChanged("PositionAndRotation");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinPositionAndRotation = tmp;
          OnPropertyChanged("MinPositionAndRotation");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxPositionAndRotation = tmp;
          OnPropertyChanged("MaxPositionAndRotation");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaPositionAndRotationFlags tmp;
        OCP1.DecoderEnum16<OcaPositionAndRotationFlags>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _PositionAndRotationFlags = tmp;
          OnPropertyChanged("PositionAndRotationFlags");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchPositionAndRotation());
      ret.Add(FetchPositionAndRotationFlags());
  
      return ret;
    }
  
  }
  
  /// Abstract base class from which the application network classes
  /// inherit.
  public class OcaApplicationNetwork : OcaRoot
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 4 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private System.String _Label;
  
    public async Task FetchLabel() {
      try {
        var tmp = await GetLabel();
  
        _Label = tmp;
        OnPropertyChanged("Label");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Specific label of the network. Can be used to provide human readable
    /// information about the network. The label can be get and set over any
    /// network.
    public System.String Label {
      get {
        return _Label;
      }
      set {
        SetLabel(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _Owner;
  
    public async Task FetchOwner() {
      try {
        var tmp = await GetOwner();
  
        _Owner = tmp;
        OnPropertyChanged("Owner");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object number of block that contains this network.
    public System.UInt32? Owner {
      get {
        return _Owner;
      }
    }
  
    private System.Byte[] _ServiceID;
  
    public async Task FetchServiceID() {
      try {
        var tmp = await GetServiceID();
  
        _ServiceID = tmp;
        OnPropertyChanged("ServiceID");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Name or GUID that this device publishes in the network's
    /// directory/discovery system to designate the services offered via this
    /// application network object. This may or may not be the same as the
    /// device's host name, if any. For data network types that have host
    /// names (e.g. IP networks), the authoritative copy of the host name is
    /// in the system interface ID.
    public System.Byte[] ServiceID {
      get {
        return _ServiceID;
      }
      set {
        SetServiceID(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaNetworkSystemInterfaceDescriptor[] _SystemInterfaces;
  
    public async Task FetchSystemInterfaces() {
      try {
        var tmp = await GetSystemInterfaces();
  
        _SystemInterfaces = tmp;
        OnPropertyChanged("SystemInterfaces");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Collection of identifiers of system interface descriptor(s) used by
    /// the network. A "system interface" is the system service through which
    /// network traffic passes into and out of the device -- e.g. a socket.
    /// The descriptor format is system and network dependent; for OCA
    /// purposes, it is maintained as a variable-length blob which the
    /// protocol does not inspect.
    public OcaNetworkSystemInterfaceDescriptor[] SystemInterfaces {
      get {
        return _SystemInterfaces;
      }
    }
  
    private OcaApplicationNetworkState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Operational state of the network.
    public OcaApplicationNetworkState State {
      get {
        return _State;
      }
    }
  
    private System.UInt16? _ErrorCode;
  
    public async Task FetchErrorCode() {
      try {
        var tmp = await GetErrorCode();
  
        _ErrorCode = tmp;
        OnPropertyChanged("ErrorCode");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Most recent error code. 0=no error.
    public System.UInt16? ErrorCode {
      get {
        return _ErrorCode;
      }
    }
  
  
  
    public OcaApplicationNetwork(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the network's user-specified label. Return status indicates
    /// whether the operation was successful.
    public async Task<System.String> GetLabel()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Label;
      OCP1.DecodeString(response.parameters.data, 0, out Label);
      return Label;
    }
    
    /// Sets the network's user-specified label. Return status indicates
    /// whether the operation was successful.
    public async Task SetLabel(System.String Label)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Label);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Label);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the ONo of this network's containing block. Return status
    /// indicates whether the operation was successful.
    public async Task<System.UInt32> GetOwner()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 Owner;
      OCP1.DecodeUInt32(response.parameters.data, 0, out Owner);
      return Owner;
    }
    
    /// Gets the network's IDAdvertised. Return status indicates whether the
    /// operation was successful.
    public async Task<System.Byte[]> GetServiceID()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte[] Name;
      OCP1.DecodeBlob(response.parameters.data, 0, out Name);
      return Name;
    }
    
    /// Sets the network's IDAdvertised. Return status indicates whether the
    /// operation was successful.
    public async Task SetServiceID(System.Byte[] Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, Name);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves the list of this network's system interface descriptor.
    /// Return status indicates whether the list was successfully retrieved.
    public async Task<OcaNetworkSystemInterfaceDescriptor[]> GetSystemInterfaces()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkSystemInterfaceDescriptor[] SystemInterfaces;
      OCP1.DecoderArray<OcaNetworkSystemInterfaceDescriptor>(OcaNetworkSystemInterfaceDescriptor.OCP1Decode)(response.parameters.data, 0, out SystemInterfaces);
      return SystemInterfaces;
    }
    
    /// Retrieves the network's state. Return status indicates whether the
    /// status was successfully retrieved.
    public async Task<OcaApplicationNetworkState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaApplicationNetworkState State;
      OCP1.DecoderEnum8<OcaApplicationNetworkState>(response.parameters.data, 0, out State);
      return State;
    }
    
    /// Retrieves the most recent error code. Return status indicates whether
    /// the operation was successful. Note that a second parameter 'Reset'
    /// isremoved in v02 of this class.
    public async Task<System.UInt16> GetErrorCode()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 ErrorCode;
      OCP1.DecodeUInt16(response.parameters.data, 0, out ErrorCode);
      return ErrorCode;
    }
    
    /// Control the application network. Return value indicates success of
    /// command execution.
    public async Task Control(OcaApplicationNetworkCommand Command)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaApplicationNetworkCommand>(buffer, pos, Command);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns path from given object down to root. The return value
    /// indicates whether the operation succeeded.
    public async Task<Arguments<System.String[], System.UInt32[]>> GetPath()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(2, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.String[] NamePath = default(System.String[]);
        System.UInt32[] ONoPath = default(System.UInt32[]);
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OCP1.DecoderArray<System.String>(OCP1.DecodeString)(p.data, pos, out NamePath);
          if (count == 1) break;
          pos = OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(p.data, pos, out ONoPath);
        } while (false);
    
        return new Arguments<System.String[], System.UInt32[]>(count, NamePath, ONoPath);
      }
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 2) return null;
      if (id.DefLevel < 2) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Label";
      if (id.PropertyIndex == 2)
        return "Owner";
      if (id.PropertyIndex == 3)
        return "ServiceID";
      if (id.PropertyIndex == 4)
        return "SystemInterfaces";
      if (id.PropertyIndex == 5)
        return "State";
      if (id.PropertyIndex == 6)
        return "ErrorCode";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Label = tmp;
          OnPropertyChanged("Label");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Owner = tmp;
          OnPropertyChanged("Owner");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ServiceID = tmp;
          OnPropertyChanged("ServiceID");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaNetworkSystemInterfaceDescriptor[] tmp;
        OCP1.DecoderArray<OcaNetworkSystemInterfaceDescriptor>(OcaNetworkSystemInterfaceDescriptor.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SystemInterfaces = tmp;
          OnPropertyChanged("SystemInterfaces");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaApplicationNetworkState tmp;
        OCP1.DecoderEnum8<OcaApplicationNetworkState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ErrorCode = tmp;
          OnPropertyChanged("ErrorCode");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchLabel());
      ret.Add(FetchOwner());
      ret.Add(FetchServiceID());
      ret.Add(FetchSystemInterfaces());
      ret.Add(FetchState());
      ret.Add(FetchErrorCode());
  
      return ret;
    }
  
  }
  
  public class OcaControlNetwork : OcaApplicationNetwork
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 4, 1 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
  
    public OcaControlNetwork(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the network's Protocol property. Return status indicates whether
    /// the operation was successful.
    public async Task<OcaNetworkControlProtocol> GetControlProtocol()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkControlProtocol Protocol;
      OCP1.DecoderEnum8<OcaNetworkControlProtocol>(response.parameters.data, 0, out Protocol);
      return Protocol;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Protocol";
  
      return null;
    }
  
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
  
      return ret;
    }
  
  }
  
  public class OcaMediaTransportNetwork : OcaApplicationNetwork
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 4, 2 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
    private OcaPort[] _Ports;
  
    public async Task FetchPorts() {
      try {
        var tmp = await GetPorts();
  
        _Ports = tmp;
        OnPropertyChanged("Ports");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The list of ports this network has. Note that these represent network
    /// channels of the media transport network. Each input port represents a
    /// source (transmit) network channel, each output port represents a sink
    /// (receive) network channel. Such network channels are directly linked
    /// to the ports, so the first input port represents the first source
    /// network channel, etc.
    public OcaPort[] Ports {
      get {
        return _Ports;
      }
    }
  
    private System.UInt16? _MaxSourceConnectors;
  
    public async Task FetchMaxSourceConnectors() {
      try {
        var tmp = await GetMaxSourceConnectors();
  
        _MaxSourceConnectors = tmp;
        OnPropertyChanged("MaxSourceConnectors");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The maximum number of source connectors this media transport network
    /// can have (read-only property).
    public System.UInt16? MaxSourceConnectors {
      get {
        return _MaxSourceConnectors;
      }
    }
  
    private System.UInt16? _MaxSinkConnectors;
  
    public async Task FetchMaxSinkConnectors() {
      try {
        var tmp = await GetMaxSinkConnectors();
  
        _MaxSinkConnectors = tmp;
        OnPropertyChanged("MaxSinkConnectors");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The maximum number of sink connectors this media transport network can
    /// have (read-only property).
    public System.UInt16? MaxSinkConnectors {
      get {
        return _MaxSinkConnectors;
      }
    }
  
    private System.UInt16? _MaxPinsPerConnector;
  
    public async Task FetchMaxPinsPerConnector() {
      try {
        var tmp = await GetMaxPinsPerConnector();
  
        _MaxPinsPerConnector = tmp;
        OnPropertyChanged("MaxPinsPerConnector");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The maximum number of pins (channels) in a connector that this network
    /// will support.
    public System.UInt16? MaxPinsPerConnector {
      get {
        return _MaxPinsPerConnector;
      }
    }
  
    private System.UInt16? _MaxPortsPerPin;
  
    public async Task FetchMaxPortsPerPin() {
      try {
        var tmp = await GetMaxPortsPerPin();
  
        _MaxPortsPerPin = tmp;
        OnPropertyChanged("MaxPortsPerPin");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The maximum number of ports per pin that this network will support.
    /// Value of zero indicates there is no specific limit.
    public System.UInt16? MaxPortsPerPin {
      get {
        return _MaxPortsPerPin;
      }
    }
  
    private System.Single? _AlignmentLevel;
    public System.Single? MinAlignmentLevel;
    public System.Single? MaxAlignmentLevel;
  
    public async Task FetchAlignmentLevel() {
      try {
        var tmp = await GetAlignmentLevel();
  
        _AlignmentLevel = tmp.Item1;
        if (tmp.Count > 1)
          MinAlignmentLevel = tmp.Item2;
        if (tmp.Count > 2)
          MaxAlignmentLevel = tmp.Item3;
        OnPropertyChanged("AlignmentLevel");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Default alignment level value for newly-created
    /// OcaMedia{Source|Sink}Connector elements. The min and max values of
    /// this property define respectively the lowest and highest alignment
    /// level values that may be specified when adding connectors to this
    /// network.
    public System.Single? AlignmentLevel {
      get {
        return _AlignmentLevel;
      }
    }
  
    private System.Single? _AlignmentGain;
    public System.Single? MinAlignmentGain;
    public System.Single? MaxAlignmentGain;
  
    public async Task FetchAlignmentGain() {
      try {
        var tmp = await GetAlignmentGain();
  
        _AlignmentGain = tmp.Item1;
        if (tmp.Count > 1)
          MinAlignmentGain = tmp.Item2;
        if (tmp.Count > 2)
          MaxAlignmentGain = tmp.Item3;
        OnPropertyChanged("AlignmentGain");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Default value of AlignmentGain for newly-created
    /// OcaMediaSinkConnectors attached to this network. The min and max
    /// values of this property define respectively the lowest and highest
    /// alignment level values that may be specified when adding sink
    /// connectors to this network.
    public System.Single? AlignmentGain {
      get {
        return _AlignmentGain;
      }
    }
  
    private OcaMediaSinkConnector[] _SinkConnectors;
  
    public async Task FetchSinkConnectors() {
      try {
        var tmp = await GetSinkConnectors();
  
        _SinkConnectors = tmp;
        OnPropertyChanged("SinkConnectors");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The list of sink connectors this network has. This is a private
    /// property, so it does not generate property-change events. It may be
    /// accessed by the relevant methods.
    public OcaMediaSinkConnector[] SinkConnectors {
      get {
        return _SinkConnectors;
      }
    }
  
    private OcaMediaSourceConnector[] _SourceConnectors;
  
    public async Task FetchSourceConnectors() {
      try {
        var tmp = await GetSourceConnectors();
  
        _SourceConnectors = tmp;
        OnPropertyChanged("SourceConnectors");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The list of source connectors this network has. This is a private
    /// property, so it does not generate property-change events. It may be
    /// accessed by the relevant methods.
    public OcaMediaSourceConnector[] SourceConnectors {
      get {
        return _SourceConnectors;
      }
    }
  
  
  
    public OcaMediaTransportNetwork(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the network's Protocol property. Return status indicates whether
    /// the operation was successful.
    public async Task<OcaNetworkMediaProtocol> GetMediaProtocol()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkMediaProtocol Protocol;
      OCP1.DecoderEnum8<OcaNetworkMediaProtocol>(response.parameters.data, 0, out Protocol);
      return Protocol;
    }
    
    /// Gets the list of ports owned by the MediaTransportNetwork object
    /// (representing the source and sink network channels). The return value
    /// indicates whether the list was successfully retrieved.
    public async Task<OcaPort[]> GetPorts()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPort[] OcaPorts;
      OCP1.DecoderArray<OcaPort>(OcaPort.OCP1Decode)(response.parameters.data, 0, out OcaPorts);
      return OcaPorts;
    }
    
    /// Gets the name of the designated port. The return value indicates
    /// whether the name was successfully retrieved.
    public async Task<System.String> GetPortName(OcaPortID PortID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 3;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaPortID>()(buffer, pos, PortID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Name;
      OCP1.DecodeString(response.parameters.data, 0, out Name);
      return Name;
    }
    
    /// Sets the name of the designated port. The return value indicates
    /// whether the name was successfully set.
    public async Task SetPortName(OcaPortID PortID, System.String Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 3;
        bytes += OCP1.EncodedLengthString(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaPortID>()(buffer, pos, PortID);
        pos = OCP1.EncodeString(buffer, pos, Name);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the maximum number of source connectors this media transport
    /// network supports.
    public async Task<System.UInt16> GetMaxSourceConnectors()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 MaxSourceConnectors;
      OCP1.DecodeUInt16(response.parameters.data, 0, out MaxSourceConnectors);
      return MaxSourceConnectors;
    }
    
    /// Gets the maximum number of source connectors this media transport
    /// network supports.
    public async Task<System.UInt16> GetMaxSinkConnectors()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 MaxSinkConnectors;
      OCP1.DecodeUInt16(response.parameters.data, 0, out MaxSinkConnectors);
      return MaxSinkConnectors;
    }
    
    /// Gets the maximum number of ports per pin this media transport network
    /// supports.
    public async Task<System.UInt16> GetMaxPinsPerConnector()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 MaxPins;
      OCP1.DecodeUInt16(response.parameters.data, 0, out MaxPins);
      return MaxPins;
    }
    
    /// Gets the maximum number of pins (channels) per connector this media
    /// transport network supports.
    public async Task<System.UInt16> GetMaxPortsPerPin()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 MaxPins;
      OCP1.DecodeUInt16(response.parameters.data, 0, out MaxPins);
      return MaxPins;
    }
    
    /// Gets the descriptors of all the source (output) connectors collected
    /// by this network object. Return status indicates success of the
    /// operation.
    public async Task<OcaMediaSourceConnector[]> GetSourceConnectors()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaSourceConnector[] Connectors;
      OCP1.DecoderArray<OcaMediaSourceConnector>(OcaMediaSourceConnector.OCP1Decode)(response.parameters.data, 0, out Connectors);
      return Connectors;
    }
    
    /// Retrieves the descriptor of a given source connector. Return status
    /// indicates the success of the operation.
    public async Task<OcaMediaSourceConnector> GetSourceConnector(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaSourceConnector Connector;
      OcaMediaSourceConnector.OCP1Decode(response.parameters.data, 0, out Connector);
      return Connector;
    }
    
    /// Gets the descriptors of all the sink (output) connectors collected by
    /// this network object. Return status indicates success of the operation.
    public async Task<OcaMediaSinkConnector[]> GetSinkConnectors()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaSinkConnector[] Connectors;
      OCP1.DecoderArray<OcaMediaSinkConnector>(OcaMediaSinkConnector.OCP1Decode)(response.parameters.data, 0, out Connectors);
      return Connectors;
    }
    
    /// Retrieves the descriptor of a given sink connector. Return status
    /// indicates the success of the operation.
    public async Task<OcaMediaSinkConnector> GetSinkConnector(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaSinkConnector Connector;
      OcaMediaSinkConnector.OCP1Decode(response.parameters.data, 0, out Connector);
      return Connector;
    }
    
    /// Gets the status of all the source and sink connectors collected by
    /// this network object. Return status indicates success of the operation.
    public async Task<OcaMediaConnectorStatus[]> GetConnectorsStatuses()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaConnectorStatus[] Statuses;
      OCP1.DecoderArray<OcaMediaConnectorStatus>(OcaMediaConnectorStatus.OCP1Decode)(response.parameters.data, 0, out Statuses);
      return Statuses;
    }
    
    /// Gets the status of a single connector. Return status indicates success
    /// of the operation.
    public async Task<OcaMediaConnectorStatus> GetConnectorStatus(System.UInt16 ConnectorID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaConnectorStatus Status;
      OcaMediaConnectorStatus.OCP1Decode(response.parameters.data, 0, out Status);
      return Status;
    }
    
    /// Adds a source connector to this network. Parameters of the new
    /// connector are given in the Connector parameter; device returns the
    /// same parameter with the new connector ID filled in. If the new
    /// connector's AlignmentLevel property value is given as NaN, the value
    /// of this network's AlignmentLevel property will be used. Return status
    /// indicates the success of the operation.
    public async Task<OcaMediaSourceConnector> AddSourceConnector(OcaMediaSourceConnector Connector, OcaMediaConnectorState InitialStatus)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += Connector.OCP1EncodedLength();
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaMediaSourceConnector>()(buffer, pos, Connector);
        pos = OCP1.EncoderEnum8<OcaMediaConnectorState>(buffer, pos, InitialStatus);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaSourceConnector Connector_;
      OcaMediaSourceConnector.OCP1Decode(response.parameters.data, 0, out Connector_);
      return Connector_;
    }
    
    /// Adds a sinkconnector to this network. Parameters of the new connector
    /// are given in the Connector parameter; device returns the same
    /// parameter with the new connector ID filled in. If the new connector's
    /// AlignmentLevel property value is given as NaN, the value of this
    /// network's AlignmentLevel property will be used. If the new connector's
    /// AlignmentGain property value is given as NaN, the value of this
    /// network's AlignmentGain property will be used. Return status indicates
    /// the success of the operation.
    public async Task<OcaMediaSinkConnector> AddSinkConnector(OcaMediaConnectorStatus InitialStatus, OcaMediaSinkConnector Connector)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 5;
        bytes += Connector.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaMediaConnectorStatus>()(buffer, pos, InitialStatus);
        pos = OCP1.EncodeClass<OcaMediaSinkConnector>()(buffer, pos, Connector);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 16), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaSinkConnector Connector_;
      OcaMediaSinkConnector.OCP1Decode(response.parameters.data, 0, out Connector_);
      return Connector_;
    }
    
    /// Change the state of a given connector. Return status indicates the
    /// success of the operation.
    public async Task ControlConnector(System.UInt16 ConnectorID, OcaMediaConnectorCommand Command)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
        pos = OCP1.EncoderEnum8<OcaMediaConnectorCommand>(buffer, pos, Command);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 17), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets a source connector's channel pin map. Return status indicates the
    /// success of the operation.
    public async Task SetSourceConnectorPinMap(System.UInt16 ConnectorID, Dictionary<System.UInt16, OcaPortID> ChannelPinMap)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += 2 + (uint)ChannelPinMap.Count * 5;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
        pos = OCP1.EncoderMap<System.UInt16, OcaPortID>(OCP1.EncodeUInt16, OCP1.EncodeClass<OcaPortID>())(buffer, pos, ChannelPinMap);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 18), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets a sink connector's channel pin map. Return status indicates the
    /// success of the operation.
    public async Task SetSinkConnectorPinMap(System.UInt16 ConnectorID, Dictionary<System.UInt16, List<OcaPortID>> ChannelPinMap)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += OCP1.EncodedLengthMultiMap<System.UInt16, OcaPortID>(OCP1.EncodedLengthUInt16, OCP1.EncodedLengthClass<OcaPortID>())(ChannelPinMap);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
        pos = OCP1.EncoderMultiMap<System.UInt16, OcaPortID>(OCP1.EncodeUInt16, OCP1.EncodeClass<OcaPortID>())(buffer, pos, ChannelPinMap);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 19), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets a connector's Connection property. Return status indicates the
    /// success of the operation.
    public async Task SetConnectorConnection(System.UInt16 ConnectorID, OcaMediaConnection Connection)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += Connection.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
        pos = OCP1.EncodeClass<OcaMediaConnection>()(buffer, pos, Connection);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 20), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the Coding field of the connection descriptor of the referenced
    /// connector. Return status indicates the success of the operation.
    public async Task SetConnectorCoding(System.UInt16 ConnectorID, OcaMediaCoding Coding)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += Coding.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ConnectorID);
        pos = OCP1.EncodeClass<OcaMediaCoding>()(buffer, pos, Coding);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 21), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Deletes a connector from this network. Return status indicates the
    /// success of the operation.
    public async Task DeleteConnector(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 22), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the default, min, and max alignment levels for
    /// OcaMedia{Source|Sink}Connectors attached to this network. Return
    /// status indicates success of the operation.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetAlignmentLevel()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 23), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Level = default(System.Single);
        System.Single MinLevel = default(System.Single);
        System.Single MaxLevel = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Level);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out MinLevel);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out MaxLevel);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Level, MinLevel, MaxLevel);
      }
    }
    
    /// Gets the default, min, and max alignment gains for
    /// OcaMediaSinkConnectors attached to this network. Return status
    /// indicates success of the operation.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetAlignmentGain()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 24), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Gain = default(System.Single);
        System.Single minGain = default(System.Single);
        System.Single maxGain = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Gain);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minGain);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxGain);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Gain, minGain, maxGain);
      }
    }
    
  
    private readonly object SourceConnectorChangedLock = new object();
    private event EventHandler<Tuple<OcaMediaSourceConnector, OcaPropertyChangeType, OcaMediaConnectorElement>> _SourceConnectorChanged;
    
    private void _SourceConnectorChangedHandler(object sender, Parameters p) {
      var handler = _SourceConnectorChanged;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      OcaMediaSourceConnector SourceConnector;
      OcaPropertyChangeType ChangeType;
      OcaMediaConnectorElement ChangedElement;
      pos = OcaMediaSourceConnector.OCP1Decode(p.data, pos, out SourceConnector);
      pos = OCP1.DecoderEnum8<OcaPropertyChangeType>(p.data, pos, out ChangeType);
      pos = OCP1.DecoderEnum16<OcaMediaConnectorElement>(p.data, pos, out ChangedElement);
    
      handler(this, new Tuple<OcaMediaSourceConnector, OcaPropertyChangeType, OcaMediaConnectorElement>(SourceConnector, ChangeType, ChangedElement));
    }
    
    /// Event indicating that a media source connector has changed. The change
    /// type indicates if the connector was added, deleted or changed.
    public event EventHandler<Tuple<OcaMediaSourceConnector, OcaPropertyChangeType, OcaMediaConnectorElement>> SourceConnectorChanged
    {
      add {
        lock (SourceConnectorChangedLock) {
          if (_SourceConnectorChanged == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._SourceConnectorChangedHandler);
          }
          _SourceConnectorChanged += value;
        }
      }
      remove {
        lock (SourceConnectorChangedLock) {
          _SourceConnectorChanged -= value;
          if (_SourceConnectorChanged == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._SourceConnectorChangedHandler);
          }
        }
      }
    }
  
    private readonly object SinkConnectorChangedLock = new object();
    private event EventHandler<Tuple<OcaMediaSinkConnector, OcaPropertyChangeType, OcaMediaConnectorElement>> _SinkConnectorChanged;
    
    private void _SinkConnectorChangedHandler(object sender, Parameters p) {
      var handler = _SinkConnectorChanged;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      OcaMediaSinkConnector SinkConnector;
      OcaPropertyChangeType ChangeType;
      OcaMediaConnectorElement ChangedElement;
      pos = OcaMediaSinkConnector.OCP1Decode(p.data, pos, out SinkConnector);
      pos = OCP1.DecoderEnum8<OcaPropertyChangeType>(p.data, pos, out ChangeType);
      pos = OCP1.DecoderEnum16<OcaMediaConnectorElement>(p.data, pos, out ChangedElement);
    
      handler(this, new Tuple<OcaMediaSinkConnector, OcaPropertyChangeType, OcaMediaConnectorElement>(SinkConnector, ChangeType, ChangedElement));
    }
    
    /// Event indicating that a media sink connector has changed. The change
    /// type indicates if the connector was added, deleted or changed.
    public event EventHandler<Tuple<OcaMediaSinkConnector, OcaPropertyChangeType, OcaMediaConnectorElement>> SinkConnectorChanged
    {
      add {
        lock (SinkConnectorChangedLock) {
          if (_SinkConnectorChanged == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 2)), this._SinkConnectorChangedHandler);
          }
          _SinkConnectorChanged += value;
        }
      }
      remove {
        lock (SinkConnectorChangedLock) {
          _SinkConnectorChanged -= value;
          if (_SinkConnectorChanged == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 2)), this._SinkConnectorChangedHandler);
          }
        }
      }
    }
  
    private readonly object ConnectorStatusChangedLock = new object();
    private event EventHandler<Tuple<OcaMediaConnectorStatus>> _ConnectorStatusChanged;
    
    private void _ConnectorStatusChangedHandler(object sender, Parameters p) {
      var handler = _ConnectorStatusChanged;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      OcaMediaConnectorStatus ConnectorStatus;
      pos = OcaMediaConnectorStatus.OCP1Decode(p.data, pos, out ConnectorStatus);
    
      handler(this, new Tuple<OcaMediaConnectorStatus>(ConnectorStatus));
    }
    
    /// Event indicating that the status of a source or sink connector has
    /// changed.
    public event EventHandler<Tuple<OcaMediaConnectorStatus>> ConnectorStatusChanged
    {
      add {
        lock (ConnectorStatusChangedLock) {
          if (_ConnectorStatusChanged == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 3)), this._ConnectorStatusChangedHandler);
          }
          _ConnectorStatusChanged += value;
        }
      }
      remove {
        lock (ConnectorStatusChangedLock) {
          _ConnectorStatusChanged -= value;
          if (_ConnectorStatusChanged == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 3)), this._ConnectorStatusChangedHandler);
          }
        }
      }
    }
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Protocol";
      if (id.PropertyIndex == 2)
        return "Ports";
      if (id.PropertyIndex == 3)
        return "MaxSourceConnectors";
      if (id.PropertyIndex == 4)
        return "MaxSinkConnectors";
      if (id.PropertyIndex == 5)
        return "MaxPinsPerConnector";
      if (id.PropertyIndex == 6)
        return "MaxPortsPerPin";
      if (id.PropertyIndex == 7)
        return "AlignmentLevel";
      if (id.PropertyIndex == 8)
        return "AlignmentGain";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 2) {
        OcaPort[] tmp;
        OCP1.DecoderArray<OcaPort>(OcaPort.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Ports = tmp;
          OnPropertyChanged("Ports");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MaxSourceConnectors = tmp;
          OnPropertyChanged("MaxSourceConnectors");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MaxSinkConnectors = tmp;
          OnPropertyChanged("MaxSinkConnectors");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MaxPinsPerConnector = tmp;
          OnPropertyChanged("MaxPinsPerConnector");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MaxPortsPerPin = tmp;
          OnPropertyChanged("MaxPortsPerPin");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _AlignmentLevel = tmp;
          OnPropertyChanged("AlignmentLevel");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinAlignmentLevel = tmp;
          OnPropertyChanged("MinAlignmentLevel");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxAlignmentLevel = tmp;
          OnPropertyChanged("MaxAlignmentLevel");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 8) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _AlignmentGain = tmp;
          OnPropertyChanged("AlignmentGain");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinAlignmentGain = tmp;
          OnPropertyChanged("MinAlignmentGain");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxAlignmentGain = tmp;
          OnPropertyChanged("MaxAlignmentGain");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchPorts());
      ret.Add(FetchMaxSourceConnectors());
      ret.Add(FetchMaxSinkConnectors());
      ret.Add(FetchMaxPinsPerConnector());
      ret.Add(FetchMaxPortsPerPin());
      ret.Add(FetchAlignmentLevel());
      ret.Add(FetchAlignmentGain());
      ret.Add(FetchSinkConnectors());
      ret.Add(FetchSourceConnectors());
  
      return ret;
    }
  
  }
  
  /// Abstract base class for classes that represent non-audio (i.e. control
  /// and monitoring) functions. All concrete manager objects are lockable
  /// (the constructor of this class initializes the Root object with
  /// property Lockable true).
  public class OcaManager : OcaRoot
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// Mandatory manager that contains information relevant to the whole
  /// device.  Must be instantiated once in every device.  Must have object
  /// number 1. 
  public class OcaDeviceManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 1 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaModelGUID _ModelGUID;
  
    public async Task FetchModelGUID() {
      try {
        var tmp = await GetModelGUID();
  
        _ModelGUID = tmp;
        OnPropertyChanged("ModelGUID");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that identifies the model of the device. Note this
    /// property is not equivalent to a MAC address, because (a) MAC addresses
    /// identify individual devices, not models, and (b) MAC addresses are
    /// Ethernet-specific, but an OCA device need not have an Ethernet port.
    public OcaModelGUID ModelGUID {
      get {
        return _ModelGUID;
      }
    }
  
    private System.String _SerialNumber;
  
    public async Task FetchSerialNumber() {
      try {
        var tmp = await GetSerialNumber();
  
        _SerialNumber = tmp;
        OnPropertyChanged("SerialNumber");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that identifies the serial number of the CAP
    /// device.
    public System.String SerialNumber {
      get {
        return _SerialNumber;
      }
    }
  
    private OcaModelDescription _ModelDescription;
  
    public async Task FetchModelDescription() {
      try {
        var tmp = await GetModelDescription();
  
        _ModelDescription = tmp;
        OnPropertyChanged("ModelDescription");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that contains text names for this model, its
    /// manufacturer, and its version.
    public OcaModelDescription ModelDescription {
      get {
        return _ModelDescription;
      }
    }
  
    private System.String _DeviceName;
  
    public async Task FetchDeviceName() {
      try {
        var tmp = await GetDeviceName();
  
        _DeviceName = tmp;
        OnPropertyChanged("DeviceName");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Name of the device. Should be unique manufacturer-qualified
    /// identifier.
    public System.String DeviceName {
      get {
        return _DeviceName;
      }
      set {
        SetDeviceName(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt16? _OcaVersion;
  
    public async Task FetchOcaVersion() {
      try {
        var tmp = await GetOcaVersion();
  
        _OcaVersion = tmp;
        OnPropertyChanged("OcaVersion");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that indicates the AES70 version number used by the
    /// device.
    public System.UInt16? OcaVersion {
      get {
        return _OcaVersion;
      }
    }
  
  
    private System.String _UserInventoryCode;
  
    public async Task FetchUserInventoryCode() {
      try {
        var tmp = await GetUserInventoryCode();
  
        _UserInventoryCode = tmp;
        OnPropertyChanged("UserInventoryCode");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Code used for equipment tracking.
    public System.String UserInventoryCode {
      get {
        return _UserInventoryCode;
      }
      set {
        SetUserInventoryCode(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Boolean? _Enabled;
  
    public async Task FetchEnabled() {
      try {
        var tmp = await GetEnabled();
  
        _Enabled = tmp;
        OnPropertyChanged("Enabled");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Indicates whether the device is enabled (and therefore operational).
    public System.Boolean? Enabled {
      get {
        return _Enabled;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetEnabled(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaDeviceState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only property that indicates the current state of the device.
    public OcaDeviceState State {
      get {
        return _State;
      }
    }
  
  
    private OcaResetCause _ResetCause;
  
    public async Task FetchResetCause() {
      try {
        var tmp = await GetResetCause();
  
        _ResetCause = tmp;
        OnPropertyChanged("ResetCause");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Read-only attribute that indicates the reset cause of the last reset.
    public OcaResetCause ResetCause {
      get {
        return _ResetCause;
      }
    }
  
    private System.String _Message;
  
    public async Task FetchMessage() {
      try {
        var tmp = await GetMessage();
  
        _Message = tmp;
        OnPropertyChanged("Message");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Arbitrary text message provided by controller. Display and handling of
    /// the text is device-dependent and not defined by OCA.
    public System.String Message {
      get {
        return _Message;
      }
      set {
        SetMessage(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaManagerDescriptor[] _Managers;
  
    public async Task FetchManagers() {
      try {
        var tmp = await GetManagers();
  
        _Managers = tmp;
        OnPropertyChanged("Managers");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of all manager objects instantiated in this device.
    public OcaManagerDescriptor[] Managers {
      get {
        return _Managers;
      }
    }
  
    private System.String _DeviceRevisionID;
  
    public async Task FetchDeviceRevisionID() {
      try {
        var tmp = await GetDeviceRevisionID();
  
        _DeviceRevisionID = tmp;
        OnPropertyChanged("DeviceRevisionID");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Overall device revision identifier. Format of string is
    /// manufacturer-specific. Readonly. May be changed by proprietery
    /// functions of firmware upload processes.
    public System.String DeviceRevisionID {
      get {
        return _DeviceRevisionID;
      }
    }
  
  
  
    public OcaDeviceManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the <see cref="DeusO.AES70.OcaVersion" /> property.
    /// The return value indicates whether the property was successfully
    /// retrieved.
    public async Task<System.UInt16> GetOcaVersion()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 OcaVersion;
      OCP1.DecodeUInt16(response.parameters.data, 0, out OcaVersion);
      return OcaVersion;
    }
    
    /// Gets the model GUID. The return value indicates whether the GUID was
    /// successfully retrieved.
    public async Task<OcaModelGUID> GetModelGUID()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaModelGUID GUID;
      OcaModelGUID.OCP1Decode(response.parameters.data, 0, out GUID);
      return GUID;
    }
    
    /// Gets the value of the SerialNumber property. The return value
    /// indicates whether the property was successfully retrieved.
    public async Task<System.String> GetSerialNumber()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String serialNumber;
      OCP1.DecodeString(response.parameters.data, 0, out serialNumber);
      return serialNumber;
    }
    
    /// Gets the device name. The return value indicates whether the property
    /// was successfully retrieved.
    public async Task<System.String> GetDeviceName()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Name;
      OCP1.DecodeString(response.parameters.data, 0, out Name);
      return Name;
    }
    
    /// Sets the device name. The return value indicates whether the property
    /// was successfully set.
    public async Task SetDeviceName(System.String Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Name);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the model description. The return value indicates whether the
    /// description was successfully retrieved.
    public async Task<OcaModelDescription> GetModelDescription()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaModelDescription Description;
      OcaModelDescription.OCP1Decode(response.parameters.data, 0, out Description);
      return Description;
    }
    
    /// Gets the value of the Role property. The return value indicates
    /// whether the property was successfully retrieved.
    public async new Task<System.String> GetRole()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String role;
      OCP1.DecodeString(response.parameters.data, 0, out role);
      return role;
    }
    
    /// Sets the value of the Role property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetRole(System.String role)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(role);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, role);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the UserInventoryCode property. The return value
    /// indicates whether the property was successfully retrieved.
    public async Task<System.String> GetUserInventoryCode()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Code;
      OCP1.DecodeString(response.parameters.data, 0, out Code);
      return Code;
    }
    
    /// Sets the value of the UserInventoryCode property. The return value
    /// indicates whether the property was successfully set.
    public async Task SetUserInventoryCode(System.String Code)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Code);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Code);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the Enabled property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<System.Boolean> GetEnabled()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean enabled;
      OCP1.DecodeBoolean(response.parameters.data, 0, out enabled);
      return enabled;
    }
    
    /// Sets the value of the Enabled property. The return value indicates
    /// whether the property was successfully set.
    public async Task SetEnabled(System.Boolean enabled)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBoolean(buffer, pos, enabled);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the State property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaDeviceState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaDeviceState state;
      OCP1.DecoderEnum16<OcaDeviceState>(response.parameters.data, 0, out state);
      return state;
    }
    
    /// Sets the value of the reset key of the device. The return value
    /// indicates whether the property was successfully set. Note that the
    /// device manager must inform the CAP gateway of this key (via the host
    /// interface), since the CAP gateway will check for and handle the
    /// special reset message.
    public async Task SetResetKey(byte[/* 16 */] Key, System.Byte[] Address)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlobFixedLen(16)(Key);
        bytes += OCP1.EncodedLengthBlob(Address);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderBlobFixedLen(16)(buffer, pos, Key);
        pos = OCP1.EncodeBlob(buffer, pos, Address);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the ResetCause property. The return value indicates
    /// whether the property was successfully retrieved.
    public async Task<OcaResetCause> GetResetCause()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaResetCause resetCause;
      OCP1.DecoderEnum8<OcaResetCause>(response.parameters.data, 0, out resetCause);
      return resetCause;
    }
    
    /// Clears the ResetCause property, i.e. resets it to the default value
    /// 'PowerOn'. Must be used after the reset cause has been read out to
    /// ensure differentation between reconnects due to network loss and
    /// reconnects due to external or internal reset. Offered as a separate
    /// method (instead of implicitly clearing the cause after it has been
    /// read out) to accomodate systems that have multiple controllers. The
    /// return value indicates whether the property was successfully
    /// retrieved.
    public async Task ClearResetCause()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 16), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of property Message. Return value indicates whether
    /// value was successfully retrieved.
    public async Task<System.String> GetMessage()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 17), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String Message;
      OCP1.DecodeString(response.parameters.data, 0, out Message);
      return Message;
    }
    
    /// Set arbitrary text message into Message property. The return value
    /// indicates whether the value was successfully set.
    public async Task SetMessage(System.String Text)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(Text);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, Text);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 18), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrive the list of descriptors of managers instantiated in this
    /// device. The return value indicates whether the retrieval was
    /// successful.
    public async Task<OcaManagerDescriptor[]> GetManagers()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 19), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaManagerDescriptor[] Managers;
      OCP1.DecoderArray<OcaManagerDescriptor>(OcaManagerDescriptor.OCP1Decode)(response.parameters.data, 0, out Managers);
      return Managers;
    }
    
    /// Gets the value of property DeviceRevisionID. Return value indicates
    /// whether value was successfully retrieved.
    public async Task<System.String> GetDeviceRevisionID()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 20), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String ID;
      OCP1.DecodeString(response.parameters.data, 0, out ID);
      return ID;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ModelGUID";
      if (id.PropertyIndex == 2)
        return "SerialNumber";
      if (id.PropertyIndex == 3)
        return "ModelDescription";
      if (id.PropertyIndex == 4)
        return "DeviceName";
      if (id.PropertyIndex == 5)
        return "OcaVersion";
      if (id.PropertyIndex == 6)
        return "DeviceRole";
      if (id.PropertyIndex == 7)
        return "UserInventoryCode";
      if (id.PropertyIndex == 8)
        return "Enabled";
      if (id.PropertyIndex == 9)
        return "State";
      if (id.PropertyIndex == 10)
        return "Busy";
      if (id.PropertyIndex == 11)
        return "ResetCause";
      if (id.PropertyIndex == 12)
        return "Message";
      if (id.PropertyIndex == 13)
        return "Managers";
      if (id.PropertyIndex == 14)
        return "DeviceRevisionID";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _ModelGUID = tmp;
          OnPropertyChanged("ModelGUID");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SerialNumber = tmp;
          OnPropertyChanged("SerialNumber");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaModelDescription tmp;
        OcaModelDescription.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ModelDescription = tmp;
          OnPropertyChanged("ModelDescription");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DeviceName = tmp;
          OnPropertyChanged("DeviceName");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _OcaVersion = tmp;
          OnPropertyChanged("OcaVersion");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _UserInventoryCode = tmp;
          OnPropertyChanged("UserInventoryCode");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 8) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Enabled = tmp;
          OnPropertyChanged("Enabled");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 9) {
        OcaDeviceState tmp;
        OCP1.DecoderEnum16<OcaDeviceState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 11) {
        OcaResetCause tmp;
        OCP1.DecoderEnum8<OcaResetCause>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ResetCause = tmp;
          OnPropertyChanged("ResetCause");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 12) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Message = tmp;
          OnPropertyChanged("Message");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 13) {
        OcaManagerDescriptor[] tmp;
        OCP1.DecoderArray<OcaManagerDescriptor>(OcaManagerDescriptor.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Managers = tmp;
          OnPropertyChanged("Managers");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 14) {
        System.String tmp;
        OCP1.DecodeString(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DeviceRevisionID = tmp;
          OnPropertyChanged("DeviceRevisionID");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchModelGUID());
      ret.Add(FetchSerialNumber());
      ret.Add(FetchModelDescription());
      ret.Add(FetchDeviceName());
      ret.Add(FetchOcaVersion());
      ret.Add(FetchUserInventoryCode());
      ret.Add(FetchEnabled());
      ret.Add(FetchState());
      ret.Add(FetchResetCause());
      ret.Add(FetchMessage());
      ret.Add(FetchManagers());
      ret.Add(FetchDeviceRevisionID());
  
      return ret;
    }
  
  }
  
  /// Manager that collects and controls security settings (including
  /// security keys).  Must be instantiated in every device that supports
  /// secure control and monitoring; otherwise, is optional.  May be
  /// instantiated at most once in any device.  If instantiated, object
  /// number must be 2. 
  public class OcaSecurityManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 2 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
  
    public OcaSecurityManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Adds a pre-shared key (identified by the passed identity) to the
    /// device. By having multiple PSKs the device is able to participate in
    /// multiple secure systems. Note that adding a PSK over the network will
    /// only work if the controller has a secure connection to the device and
    /// control security has been turned on. If this is not the case the
    /// method will return DeviceError.
    public async Task AddPreSharedKey(System.String identity, System.Byte[] key)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(identity);
        bytes += OCP1.EncodedLengthBlob(key);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, identity);
        pos = OCP1.EncodeBlob(buffer, pos, key);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Changes the pre-shared key identified by the passed identity. Note
    /// that changing a PSK over the network will only work if the controller
    /// has a secure connection to the device and control security has been
    /// turned on. If this is not the case the method will return DeviceError.
    public async Task ChangePreSharedKey(System.String identity, System.Byte[] newKey)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(identity);
        bytes += OCP1.EncodedLengthBlob(newKey);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, identity);
        pos = OCP1.EncodeBlob(buffer, pos, newKey);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Deletes a pre-shared key (identified by the passed identity) on the
    /// device. After deleting the pre-shared key the device will no longer be
    /// able to participate in the secure system that uses the PSK. Note that
    /// deleting a PSK over the network will only work if the controller has a
    /// secure connection to the device and control security has been turned
    /// on. If this is not the case the method will return DeviceError.
    public async Task DeletePreSharedKey(System.String identity)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthString(identity);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeString(buffer, pos, identity);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Disables security of control data (OCA messages). After calling this
    /// method all OCA messages can be sent and received both on insecure and
    /// secure connections. The return value indicates whether the operation
    /// succeeded. If the operation fails security is not disabled.
    public async Task DisableControlSecurity()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Enables security of control data (OCA messages). After calling this
    /// method all OCA messages are sent and received using a secure
    /// connection. The return value indicates whether the operation
    /// succeeded. If the operation fails security is not enabled.
    public async Task EnableControlSecurity()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "secureControlData";
  
      return null;
    }
  
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
  
      return ret;
    }
  
  }
  
  /// Optional manager that manages versions of the different firmware and
  /// software images of the device.  May be instantiated at most once in
  /// any device.  If instantiated, must have object number 3.   A device
  /// that does not support firmware updating may support the subset of this
  /// class's functions needed to report firmware version numbers to
  /// inquiring controllers. This firmware manager offers a generic
  /// interface for updating OCA devices. The actual robustness of the
  /// update process is left up to the implementer. The interface allows for
  /// any of: - Fully transactional based uploads (i.e. only committing to
  /// the newly uploaded images after all component uploads have succeeded,
  /// and reverting back to the old images if any step fails) - Partly
  /// transactional based uploads (i.e. committing to a newly uploaded image
  /// after each individual component upload succeeds, possibly leading to a
  /// device containing a mix of old and new images) - Non-transactional
  /// based uploads guarded by golden images (i.e. accepting a 'weak' spot
  /// in the upload process where interruption may lead to a corrupt regular
  /// image, which is solved by loading a read-only failsafe ("golden")
  /// image in such cases that will allow recovery of the regular image) -
  /// Non-transactional based uploads that may lead to bricked devices
  public class OcaFirmwareManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 3 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaVersion[] _ComponentVersions;
  
    public async Task FetchComponentVersions() {
      try {
        var tmp = await GetComponentVersions();
  
        _ComponentVersions = tmp;
        OnPropertyChanged("ComponentVersions");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of the versions of the components of the device. As of version 2
    /// of this class, component numbers are of datatype OcaEnum, rather than
    /// the previous OcaUint16.
    public OcaVersion[] ComponentVersions {
      get {
        return _ComponentVersions;
      }
    }
  
  
  
    public OcaFirmwareManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the ComponentVersions property. The return value
    /// indicates whether the property was successfully retrieved.
    public async Task<OcaVersion[]> GetComponentVersions()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaVersion[] componentVersions;
      OCP1.DecoderArray<OcaVersion>(OcaVersion.OCP1Decode)(response.parameters.data, 0, out componentVersions);
      return componentVersions;
    }
    
    /// Marks the start of the update process of an OCA device, meaning one or
    /// more components will be updated. If the method succeeds the device
    /// will be in state 'Updating'. One or more active or passive updates can
    /// then follow, after which the update process is ended by calling the
    /// '03m08 EndUpdateProcess' method. The return value indicates if
    /// starting the update process succeeded.
    public async Task StartUpdateProcess()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Starts an active update of a software/firmware image on the device.
    /// This generic interface can be used to update any component which can
    /// be updated actively, i.e. where the upload tool actively pushes the
    /// software/firmware image to the firmware manager. The actual firmware
    /// manager implementation may implement separate processes for different
    /// components, but in each case the interface is the same. The active
    /// interface consists of this method and the methods 03m03 AddImageData,
    /// 03m04 VerifyImage and 03m05 EndActiveImageUpdate. The return value
    /// indicates if starting the active update succeeded.
    public async Task BeginActiveImageUpdate(OcaComponent component)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum16<OcaComponent>(buffer, pos, component);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Adds a new part of the software/firmware image to the upgrade memory
    /// as part of the active update. Where this data is stored, is up to the
    /// implementation of the manager. It can either be stored in RAM to be
    /// written to Flash later, or directly to Flash, dependent on the chosen
    /// architecture and requirements. The return value indicates whether the
    /// data is correctly received and the data is not out of order.
    public async Task AddImageData(System.UInt32 id, System.Byte[] imageData)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
        bytes += OCP1.EncodedLengthBlob(imageData);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, id);
        pos = OCP1.EncodeBlob(buffer, pos, imageData);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Verifies the entire host processor image using the passed verification
    /// data.
    public async Task VerifyImage(System.Byte[] verifyData)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(verifyData);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, verifyData);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Ends the active software/firmware image update. This is needed to let
    /// the device know that the current active component has finished, and
    /// therefore a new active or passive update can be started (or the upload
    /// process can be ended by invoking the '03m08 EndUpdateProcess' method).
    /// The return value indicates if ending the active update succeeded.
    public async Task EndActiveImageUpdate()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Begin a passive software/firmware component update. This generic
    /// interface can be used for any component that can be passively updated,
    /// i.e. where the device requests the actual software/firmware image from
    /// an external server. In the function the component type, details of the
    /// server and the filename of the file containing the component
    /// software/firmware image needs to be passed. The device will try to
    /// retrieve the new software/firmware image from the server and update
    /// its component using this image. The actual method for retrieving the
    /// image (e.g. TFTP) and the underlying update technique (e.g. netflash)
    /// depend on the implementation and may differ between components. Just
    /// the interface is standardized.
    public async Task BeginPassiveComponentUpdate(OcaComponent component, System.Byte[] serverAddress, System.String updateFileName)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
        bytes += OCP1.EncodedLengthBlob(serverAddress);
        bytes += OCP1.EncodedLengthString(updateFileName);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum16<OcaComponent>(buffer, pos, component);
        pos = OCP1.EncodeBlob(buffer, pos, serverAddress);
        pos = OCP1.EncodeString(buffer, pos, updateFileName);
      
        p = new Parameters(3, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Ends the current update process in which one or more components haven
    /// been updated (actively or passively). This action will trigger the
    /// device to start using the new images. This should bring the device
    /// back into standard operational mode (e.g. rebooting the device, this
    /// however depends on the implementation of the upgrade process). As it
    /// will usually trigger a reset of the device in some cases no response
    /// parameter is used for this method.
    public async Task EndUpdateProcess()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ComponentVersions";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _ComponentVersions = tmp;
          OnPropertyChanged("ComponentVersions");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchComponentVersions());
  
      return ret;
    }
  
  }
  
  /// Manager that collects and controls the event subscriptions of the
  /// device.  Must be instantiated once in every device that supports
  /// subscriptions.  May be instantiated at most once in any device.  If
  /// instantiated, must have object number 4.  Absence of an
  /// OcaSubscriptionManager object signifies that the device does not
  /// support event subscriptions.
  public class OcaSubscriptionManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 4 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
  
    public OcaSubscriptionManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Removes all subscriptions to the given event with the given OcaMethod.
    /// The return value indicates whether the subscription(s) was (were)
    /// successfully removed.
    public async Task RemoveSubscription(OcaEvent Event, OcaMethod Subscriber)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, Event);
        pos = OCP1.EncodeClass<OcaMethod>()(buffer, pos, Subscriber);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Adds a subscription to an event. The subscription is added for the
    /// session on which the command came in. If a subscription identical to
    /// the one being requested already exists, an additional one shall not be
    /// added. Two subscriptions are identical if the Event, Subscriber,
    /// NotificationDeliveryMode, and DestinationInformation parameters are
    /// all identical. The return value indicates whether the subscription
    /// succeeded.
    public async Task AddSubscription(OcaEvent Event, OcaMethod Subscriber, System.Byte[] SubscriberContext, OcaNotificationDeliveryMode NotificationDeliveryMode, System.Byte[] DestinationInformation)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
        bytes += 8;
        bytes += OCP1.EncodedLengthBlob(SubscriberContext);
        bytes += 1;
        bytes += OCP1.EncodedLengthBlob(DestinationInformation);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaEvent>()(buffer, pos, Event);
        pos = OCP1.EncodeClass<OcaMethod>()(buffer, pos, Subscriber);
        pos = OCP1.EncodeBlob(buffer, pos, SubscriberContext);
        pos = OCP1.EncoderEnum8<OcaNotificationDeliveryMode>(buffer, pos, NotificationDeliveryMode);
        pos = OCP1.EncodeBlob(buffer, pos, DestinationInformation);
      
        p = new Parameters(5, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Temporarily disables emitting of event notifications (to all
    /// subscribers, not just to the subscriber calling this method). Events
    /// from the Subscription Manager itself are not disabled. This method can
    /// be used if either a controller or the local device knows that it is
    /// going to change the state of the device significantly, which could
    /// lead to a notification storm of events. Invoking this method will
    /// prevent the notification storm. The event '03e01 EventsDisabled' will
    /// be raised to notify all controllers of the fact that events are
    /// temporarily disabled. The subscription manager will start collecting
    /// the object numbers of the objects that raise events, so that it can
    /// pass a list of changed objects once the events are re-enabled. The
    /// return value indicates if disabling events succeeded.
    public async Task DisableNotifications()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Re-enables the sending of event notifications to all subscribers. When
    /// events are re-enabled, the subscription manager will raise the
    /// SynchronizeState event, passing the list of objects that have changed
    /// state. Subsequently, the subscription manager will transmit all
    /// notifications as normal. If the connection to the controller that
    /// invoked the DisableEvents() is lost, this method will be called
    /// automatically to prevent the situation in which the raising of events
    /// would never be re-enabled. The return value indicates if re-enabling
    /// the event-based events succeeded.
    public async Task ReEnableNotifications()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Adds a subscription to the PropertyChanged event in the object Emitter
    /// for changes of the property Property. If the NotificationDeliveryMode
    /// is Fast, the subscription is added for the session on which the
    /// command came in. If a subscription identical to the one being
    /// requested already exists, an additional one shall not be added. Two
    /// subscriptions are identical if the Emitter, Property, Subscriber,
    /// SubsciberContext, NotificationDeliveryMode, and DestinationInformation
    /// parameters are all identical. The return value indicates whether the
    /// subscription succeeded. Added in v2 of this class, in AES70-2017.
    public async Task AddPropertyChangeSubscription(System.UInt32 Emitter, OcaPropertyID Property, OcaMethod Subscriber, System.Byte[] SubscriberContext, OcaNotificationDeliveryMode NotificationDeliveryMode, System.Byte[] DestinationInformation)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
        bytes += 4;
        bytes += 8;
        bytes += OCP1.EncodedLengthBlob(SubscriberContext);
        bytes += 1;
        bytes += OCP1.EncodedLengthBlob(DestinationInformation);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, Emitter);
        pos = OCP1.EncodeClass<OcaPropertyID>()(buffer, pos, Property);
        pos = OCP1.EncodeClass<OcaMethod>()(buffer, pos, Subscriber);
        pos = OCP1.EncodeBlob(buffer, pos, SubscriberContext);
        pos = OCP1.EncoderEnum8<OcaNotificationDeliveryMode>(buffer, pos, NotificationDeliveryMode);
        pos = OCP1.EncodeBlob(buffer, pos, DestinationInformation);
      
        p = new Parameters(6, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Removes any subscription to a PropertyChanged event with the given
    /// Emitter, Property, Subscriber, SubscriberContext,
    /// NotificationDeliveryMode, and DestinationInformation. The return value
    /// indicates whether the subscription(s) was (were) successfully removed.
    /// Added in v2 of this class, in AES70-2017.
    public async Task RemovePropertyChangeSubscription(System.UInt32 Emitter, OcaPropertyID Property, OcaMethod Subscriber)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
        bytes += 4;
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, Emitter);
        pos = OCP1.EncodeClass<OcaPropertyID>()(buffer, pos, Property);
        pos = OCP1.EncodeClass<OcaMethod>()(buffer, pos, Subscriber);
      
        p = new Parameters(3, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns maximum byte length of payload of subscriber context parameter
    /// that this device supports. This returned value shall be either zero or
    /// four. If the returned payload length is not zero, it shall be four. No
    /// other values shall be allowed, and the returned value shall not change
    /// once the device has initialized. NOTE: In AES70-2015, arbitrary
    /// subscriber context lengths were allowed; this is no longer true.
    public async Task<System.UInt16> GetMaximumSubscriberContextLength()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Max;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Max);
      return Max;
    }
    
  
    private readonly object NotificationsDisabledLock = new object();
    private event EventHandler _NotificationsDisabled;
    
    private void _NotificationsDisabledHandler(object sender, Parameters p) {
      var handler = _NotificationsDisabled;
    
      if (handler == null) return;
    
      handler(this, null);
    }
    
    /// Event that is raised when the value of the State property changes from
    /// Normal to EventsDisabled.
    public event EventHandler NotificationsDisabled
    {
      add {
        lock (NotificationsDisabledLock) {
          if (_NotificationsDisabled == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._NotificationsDisabledHandler);
          }
          _NotificationsDisabled += value;
        }
      }
      remove {
        lock (NotificationsDisabledLock) {
          _NotificationsDisabled -= value;
          if (_NotificationsDisabled == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 1)), this._NotificationsDisabledHandler);
          }
        }
      }
    }
  
    private readonly object SynchronizeStateLock = new object();
    private event EventHandler<Tuple<System.UInt32[]>> _SynchronizeState;
    
    private void _SynchronizeStateHandler(object sender, Parameters p) {
      var handler = _SynchronizeState;
    
      if (handler == null) return;
    
      uint pos = 0;
    
      System.UInt32[] objectList;
      pos = OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(p.data, pos, out objectList);
    
      handler(this, new Tuple<System.UInt32[]>(objectList));
    }
    
    /// Event that is raised when the value of the State property changes from
    /// EventsDisabled to Normal. Event data includes a lists of which objects
    /// changed state during the period that notifications were disabled.
    public event EventHandler<Tuple<System.UInt32[]>> SynchronizeState
    {
      add {
        lock (SynchronizeStateLock) {
          if (_SynchronizeState == null) {
            // subscribe
            device.Subscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 2)), this._SynchronizeStateHandler);
          }
          _SynchronizeState += value;
        }
      }
      remove {
        lock (SynchronizeStateLock) {
          _SynchronizeState -= value;
          if (_SynchronizeState == null) {
            device.Unsubscribe(new OcaEvent(ObjectNumber, new OcaEventID(3, 2)), this._SynchronizeStateHandler);
          }
        }
      }
    }
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
  
      return null;
    }
  
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
  
      return ret;
    }
  
  }
  
  /// Optional manager that manages power settings and state.  May be
  /// instantiated once in any device.  If instantiated, object number must
  /// be 5. 
  public class OcaPowerManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 5 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaPowerState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Current power state of device. Readonly.
    public OcaPowerState State {
      get {
        return _State;
      }
      set {
        SetState(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32[] _PowerSupplies;
  
    public async Task FetchPowerSupplies() {
      try {
        var tmp = await GetPowerSupplies();
  
        _PowerSupplies = tmp;
        OnPropertyChanged("PowerSupplies");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of object numbers of available power supplies.
    public System.UInt32[] PowerSupplies {
      get {
        return _PowerSupplies;
      }
    }
  
    private System.UInt32[] _ActivePowerSupplies;
  
    public async Task FetchActivePowerSupplies() {
      try {
        var tmp = await GetActivePowerSupplies();
  
        _ActivePowerSupplies = tmp;
        OnPropertyChanged("ActivePowerSupplies");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object number(s) of power suppl(ies) currently in use.
    public System.UInt32[] ActivePowerSupplies {
      get {
        return _ActivePowerSupplies;
      }
    }
  
    private System.Boolean? _AutoState;
  
    public async Task FetchAutoState() {
      try {
        var tmp = await GetAutoState();
  
        _AutoState = tmp;
        OnPropertyChanged("AutoState");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// True if current state was invoked automatically, not by a controller
    /// action.
    public System.Boolean? AutoState {
      get {
        return _AutoState;
      }
    }
  
  
  
  
    public OcaPowerManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Retrieve the value of property 03p01 State, the current power state of
    /// the device. Return value indicates whether the value was successfully
    /// retrieved.
    public async Task<OcaPowerState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaPowerState State;
      OCP1.DecoderEnum8<OcaPowerState>(response.parameters.data, 0, out State);
      return State;
    }
    
    /// Change the device power state. The return value indicates whether the
    /// requested change has been successfully made.
    public async Task SetState(OcaPowerState State)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaPowerState>(buffer, pos, State);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves list of object number(s) of all power supply(ies). Return
    /// value indicates whether the data was successfully retrieved.
    public async Task<System.UInt32[]> GetPowerSupplies()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] psuList;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out psuList);
      return psuList;
    }
    
    /// Retrieves list of object number(s) of active power supply(ies). Return
    /// value indicates whether the data was successfully retrieved.
    public async Task<System.UInt32[]> GetActivePowerSupplies()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] psuList;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out psuList);
      return psuList;
    }
    
    /// Deactivate one power supply and activate another. An option switch
    /// indicates whether the previously active power supply is to be turned
    /// off. If it is not turned off, it will be placed in the Unavailable
    /// state. The return value indicates whether the requested exchange has
    /// been successfully made.
    public async Task ExchangePowerSupply(System.UInt32 oldPsu, System.UInt32 newPsu, System.Boolean powerOffOld)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
        bytes += 4;
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, oldPsu);
        pos = OCP1.EncodeUInt32(buffer, pos, newPsu);
        pos = OCP1.EncodeBoolean(buffer, pos, powerOffOld);
      
        p = new Parameters(3, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the AutoState property. The return value indicates
    /// whether the value was successfully retrieved.
    public async Task<System.Boolean> GetAutoState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Boolean state;
      OCP1.DecodeBoolean(response.parameters.data, 0, out state);
      return state;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
      if (id.PropertyIndex == 2)
        return "PowerSupplies";
      if (id.PropertyIndex == 3)
        return "ActivePowerSupplies";
      if (id.PropertyIndex == 4)
        return "AutoState";
      if (id.PropertyIndex == 5)
        return "TargetState";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaPowerState tmp;
        OCP1.DecoderEnum8<OcaPowerState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _PowerSupplies = tmp;
          OnPropertyChanged("PowerSupplies");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ActivePowerSupplies = tmp;
          OnPropertyChanged("ActivePowerSupplies");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Boolean tmp;
        OCP1.DecodeBoolean(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _AutoState = tmp;
          OnPropertyChanged("AutoState");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchState());
      ret.Add(FetchPowerSupplies());
      ret.Add(FetchActivePowerSupplies());
      ret.Add(FetchAutoState());
  
      return ret;
    }
  
  }
  
  /// Optional manager that collects all media transport and control
  /// networks to which the device belongs.  Must be instantiated once in
  /// every device that has more than one network object. In this context,
  /// "network object" shall mean an instance of OcaNetwork,
  /// OcaStreamNetwork, OcaApplicationNetwork, or any subclass of these
  /// classes.   If instantiated, must have object number 6. 
  public class OcaNetworkManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 6 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property. Version 2 adds the control and media
    /// transport network properties and methods.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt32[] _Networks;
  
    public async Task FetchNetworks() {
      try {
        var tmp = await GetNetworks();
  
        _Networks = tmp;
        OnPropertyChanged("Networks");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object numbers of OcaNetwork objects, one for each network to which
    /// this device belongs. Deprecated as of OCA 1.2.
    public System.UInt32[] Networks {
      get {
        return _Networks;
      }
    }
  
    private System.UInt32[] _StreamNetworks;
  
    public async Task FetchStreamNetworks() {
      try {
        var tmp = await GetStreamNetworks();
  
        _StreamNetworks = tmp;
        OnPropertyChanged("StreamNetworks");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object numbers of OcaStreamNetwork objects, one for each network to
    /// which this device belongs. Deprecated as of OCA 1.4.
    public System.UInt32[] StreamNetworks {
      get {
        return _StreamNetworks;
      }
    }
  
    private System.UInt32[] _ControlNetworks;
  
    public async Task FetchControlNetworks() {
      try {
        var tmp = await GetControlNetworks();
  
        _ControlNetworks = tmp;
        OnPropertyChanged("ControlNetworks");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object numbers of OcaControlNetwork objects, one for each control
    /// network to which this device belongs. Added in version 2.
    public System.UInt32[] ControlNetworks {
      get {
        return _ControlNetworks;
      }
    }
  
    private System.UInt32[] _MediaTransportNetworks;
  
    public async Task FetchMediaTransportNetworks() {
      try {
        var tmp = await GetMediaTransportNetworks();
  
        _MediaTransportNetworks = tmp;
        OnPropertyChanged("MediaTransportNetworks");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object numbers of OcaMediaTransportNetwork objects, one for each media
    /// transport network to which this device belongs. Added in version 2.
    public System.UInt32[] MediaTransportNetworks {
      get {
        return _MediaTransportNetworks;
      }
    }
  
  
  
    public OcaNetworkManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the list of object numbers of OcaNetwork instances in this
    /// device. Return value indicates whether the list was successfully
    /// retrieved. Deprecated as of OCA 1.2
    public async Task<System.UInt32[]> GetNetworks()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] Networks;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out Networks);
      return Networks;
    }
    
    /// Gets the list of object numbers of OcaStreamNetwork instances in this
    /// device. Return value indicates whether list was successfully
    /// retrieved. Deprecated as of OCA 1.4.
    public async Task<System.UInt32[]> GetStreamNetworks()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] StreamNetworks;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out StreamNetworks);
      return StreamNetworks;
    }
    
    /// Gets the list of object numbers of OcaControlNetwork instances in this
    /// device. Return value indicates whether list was successfully
    /// retrieved. Introduced in version 1.4.
    public async Task<System.UInt32[]> GetControlNetworks()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] ControlNetworks;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out ControlNetworks);
      return ControlNetworks;
    }
    
    /// Gets the list of object numbers of OcaMediaTransportNetwork instances
    /// in this device. Return value indicates whether list was successfully
    /// retrieved. Introduced in version 1.4.
    public async Task<System.UInt32[]> GetMediaTransportNetworks()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] MediaTransportNetworks;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out MediaTransportNetworks);
      return MediaTransportNetworks;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Networks";
      if (id.PropertyIndex == 2)
        return "StreamNetworks";
      if (id.PropertyIndex == 3)
        return "ControlNetworks";
      if (id.PropertyIndex == 4)
        return "MediaTransportNetworks";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _Networks = tmp;
          OnPropertyChanged("Networks");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _StreamNetworks = tmp;
          OnPropertyChanged("StreamNetworks");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ControlNetworks = tmp;
          OnPropertyChanged("ControlNetworks");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MediaTransportNetworks = tmp;
          OnPropertyChanged("MediaTransportNetworks");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchNetworks());
      ret.Add(FetchStreamNetworks());
      ret.Add(FetchControlNetworks());
      ret.Add(FetchMediaTransportNetworks());
  
      return ret;
    }
  
  }
  
  /// Optional manager that collects all media clocks the device uses.  Must
  /// be instantiated once for every device that has more than one media
  /// clock object. In this context, "media clock" means an instance of
  /// OcaMediaClock, OcaMediaClock3, or any subclass of these classes.    If
  /// instantiated, object number must be 7. 
  public class OcaMediaClockManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 7 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
    private System.UInt32[] _Clocks;
  
    public async Task FetchClocks() {
      try {
        var tmp = await GetClocks();
  
        _Clocks = tmp;
        OnPropertyChanged("Clocks");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object numbers of OcaMediaClock objects, one for each clock which this
    /// device uses and/or sources. Note: In AES70-2017, this property is
    /// deprecated.
    public System.UInt32[] Clocks {
      get {
        return _Clocks;
      }
    }
  
    private System.UInt32[] _Clock3s;
  
    public async Task FetchClock3s() {
      try {
        var tmp = await GetClock3s();
  
        _Clock3s = tmp;
        OnPropertyChanged("Clock3s");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object numbers of OcaMediaClock3 objects, one for each clock which
    /// this device uses and/or sources.
    public System.UInt32[] Clock3s {
      get {
        return _Clock3s;
      }
    }
  
  
  
    public OcaMediaClockManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the list of object numbers of OcaMediaClock instances in this
    /// device. Return value indicates whether list was successfully
    /// retrieved. Note: In AES70-2017, this method is deprecated.
    public async Task<System.UInt32[]> GetClocks()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] Clocks;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out Clocks);
      return Clocks;
    }
    
    /// Gets the list of media clock types supported by OcaMediaClock objects
    /// in the device. Return value indicates whether the list was
    /// successfully retrieved. Note : In AES70-2017, this method is
    /// deprecated.
    public async Task<OcaMediaClockType[]> GetMediaClockTypesSupported()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaClockType[] MediaClockTypes;
      OCP1.DecoderArray<OcaMediaClockType>(OCP1.DecoderEnum8<OcaMediaClockType>)(response.parameters.data, 0, out MediaClockTypes);
      return MediaClockTypes;
    }
    
    /// Gets the list of object numbers of OcaMediaClock3 instances in this
    /// device. Return value indicates whether list was successfully
    /// retrieved.
    public async Task<System.UInt32[]> GetClock3s()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] Clocks;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out Clocks);
      return Clocks;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "ClockSourceTypesSupported";
      if (id.PropertyIndex == 2)
        return "Clocks";
      if (id.PropertyIndex == 3)
        return "Clock3s";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 2) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Clocks = tmp;
          OnPropertyChanged("Clocks");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Clock3s = tmp;
          OnPropertyChanged("Clock3s");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchClocks());
      ret.Add(FetchClock3s());
  
      return ret;
    }
  
  }
  
  /// Optional manager for handling device presets -- patch and parset
  /// libraries.  May be instantiated once in any device.    If
  /// instantiated, object number must be 8. 
  public class OcaLibraryManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 8 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    private System.UInt16? _CurrentPatch;
  
    public async Task FetchCurrentPatch() {
      try {
        var tmp = await GetCurrentPatch();
  
        _CurrentPatch = tmp;
        OnPropertyChanged("CurrentPatch");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Library volume identifier of the most-recently applied patch in this
    /// device. Changing the value of this property applies the patch
    /// represented by the new value.
    public System.UInt16? CurrentPatch {
      get {
        return _CurrentPatch;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetCurrentPatch(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaLibraryManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Adds a library to the device. Return value indicates whether the
    /// library was successfully added.
    public async Task<System.UInt32> AddLibrary(OcaLibVolType Type)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaLibVolType>(buffer, pos, Type);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 ID;
      OCP1.DecodeUInt32(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Deletes a library from the device.
    public async Task DeleteLibrary(System.UInt32 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns the number of libraries of the given type that are
    /// instantiated in the device..
    public async Task<System.UInt16> GetLibraryCount(OcaLibVolType Type)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaLibVolType>(buffer, pos, Type);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Count;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Count);
      return Count;
    }
    
    /// Returns the list of object numbers of libraries of libraries of the
    /// given type that are instantiated in the device.
    public async Task<System.UInt32[]> GetLibraryList(OcaLibVolType Type)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaLibVolType>(buffer, pos, Type);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] Libraries;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out Libraries);
      return Libraries;
    }
    
    /// Return the identifier of the most recently applied patch. The return
    /// value indicates whether the method succeeded.
    public async Task<System.UInt16> GetCurrentPatch()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 ID;
      OCP1.DecodeUInt16(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Apply a patch to the device.
    public async Task SetCurrentPatch(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "PatchLibraries";
      if (id.PropertyIndex == 2)
        return "ParsetLibraries";
      if (id.PropertyIndex == 3)
        return "CurrentPatch";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 3) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _CurrentPatch = tmp;
          OnPropertyChanged("CurrentPatch");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchCurrentPatch());
  
      return ret;
    }
  
  }
  
  /// Placeholder for optional manager that in future versions of the
  /// standard will hold various global audio processing parameters.  May be
  /// instantiated once in any device.    If instantiated, object number
  /// must be 9. 
  public class OcaAudioProcessingManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 9 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaAudioProcessingManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
  
  }
  
  /// Manager that allows controlling and monitoring a device's time-of-day
  /// clock, and that collects the device's time source objects.  Must be
  /// instantiated once in every device that has more than one time source
  /// object. In this context, a "time source object" is an instance of
  /// OcaTimeSource or a subclass of it.    If instantiated, object number
  /// must be 10.  Note: The clock value is accessible via Get and Set
  /// methods, but has not been defined as a public property because its
  /// value is volatile and should not cause property-change events. The
  /// property TimeSources was added in version 2 of this class.
  public class OcaDeviceTimeManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 10 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.UInt32[] _TimeSources;
  
    public async Task FetchTimeSources() {
      try {
        var tmp = await GetTimeSources();
  
        _TimeSources = tmp;
        OnPropertyChanged("TimeSources");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The list of ONos of OcaTimeSource objects in this device
    public System.UInt32[] TimeSources {
      get {
        return _TimeSources;
      }
    }
  
    private System.UInt32? _CurrentDeviceTimeSource;
  
    public async Task FetchCurrentDeviceTimeSource() {
      try {
        var tmp = await GetCurrentDeviceTimeSource();
  
        _CurrentDeviceTimeSource = tmp;
        OnPropertyChanged("CurrentDeviceTimeSource");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The current time source for this device's device time, or zero if
    /// none.
    public System.UInt32? CurrentDeviceTimeSource {
      get {
        return _CurrentDeviceTimeSource;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetCurrentDeviceTimeSource(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaDeviceTimeManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Get current value of device time-of-day clock. Return value indicates
    /// whether value was successfully retrieved.
    public async Task<System.UInt64> GetDeviceTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt64 DeviceTime;
      OCP1.DecodeUInt64(response.parameters.data, 0, out DeviceTime);
      return DeviceTime;
    }
    
    /// Set device time-of-day clock. Return value indicates whether value was
    /// successfully set. Not available if a time source is identified in
    /// property CurrentDeviceTimeSource.
    public async Task SetDeviceTime(System.UInt64 DeviceTime)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt64(buffer, pos, DeviceTime);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Returns list of object numbers of OcaTimeSource instances in this
    /// device. Return value indicates whether list was successfully
    /// retrieved.
    public async Task<System.UInt32[]> GetTimeSources()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] TimeSourceONos;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out TimeSourceONos);
      return TimeSourceONos;
    }
    
    /// Retrieves ONo of current time source object, or zero if none. Return
    /// value indicates whether value was successfully retrieved.
    public async Task<System.UInt32> GetCurrentDeviceTimeSource()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 TimeSourceONo;
      OCP1.DecodeUInt32(response.parameters.data, 0, out TimeSourceONo);
      return TimeSourceONo;
    }
    
    /// Sets ONo of current time source object, or zero if none. Return value
    /// indicates whether value was successfully retrieved.
    public async Task SetCurrentDeviceTimeSource(System.UInt32 TimeSourceONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, TimeSourceONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "TimeSources";
      if (id.PropertyIndex == 1)
        return "CurrentDeviceTimeSource";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _TimeSources = tmp;
          OnPropertyChanged("TimeSources");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 1) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _CurrentDeviceTimeSource = tmp;
          OnPropertyChanged("CurrentDeviceTimeSource");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchTimeSources());
      ret.Add(FetchCurrentDeviceTimeSource());
  
      return ret;
    }
  
  }
  
  /// Optional manager that collects OcaTask and OcaTaskGroup objects. Tasks
  /// are device actions that start, execute, and (normally) stop.  May be
  /// instantiated once in any device.    If instantiated, object number
  /// must be 11.  OcaTaskManager offers global control over tasks in the
  /// device.  Device task processing state is Enabled by default. In
  /// Enabled state, tasks may be running.   Device task processing state
  /// may be Disabled by the OcaTaskManager Disable command.  The Disable
  /// command will succeed only if no tasks are running.   Tasks may be
  /// stopped by:  passing the OcaTaskManager a Stop or Abort command, which
  /// will stop all tasks in the device; or passing a Stop or Abort command
  /// to each OcaTaskGroup agent, which will stop all the tasks in the given
  /// task groups; or  passing a Stop or Abort command to each task
  /// individually.  Locking the OcaTaskManager object blocks all task
  /// starting and stopping commands from controllers other than the one
  /// that owns the lock, and prevents automatic activation of prescheduled
  /// tasks. Locking does not affect execution of running tasks.
  public class OcaTaskManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 11 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
    private OcaTaskManagerState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Current state of task processing. State is Disabled after a Disable
    /// command has been received, Enabled otherwise.
    public OcaTaskManagerState State {
      get {
        return _State;
      }
    }
  
    private Dictionary<System.UInt32, System.UInt32> _Tasks;
  
    public async Task FetchTasks() {
      try {
        var tmp = await GetTasks();
  
        _Tasks = tmp;
        OnPropertyChanged("Tasks");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Map of OcaTask object numbers to OcaTaskGroup object numbers. If a
    /// task does not belong to a group, its object number is zero.
    public Dictionary<System.UInt32, System.UInt32> Tasks {
      get {
        return _Tasks;
      }
    }
  
    private Dictionary<System.UInt16, System.UInt32> _TaskGroups;
  
    public async Task FetchTaskGroups() {
      try {
        var tmp = await GetTaskGroups();
  
        _TaskGroups = tmp;
        OnPropertyChanged("TaskGroups");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Map of OcaTaskGroup IDs to OcaTaskGroup object numbers.
    public Dictionary<System.UInt16, System.UInt32> TaskGroups {
      get {
        return _TaskGroups;
      }
    }
  
    private Dictionary<System.UInt16, System.UInt16> _Slots;
  
    public async Task FetchSlots() {
      try {
        var tmp = await GetSlots();
  
        _Slots = tmp;
        OnPropertyChanged("Slots");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Map of OcaSlot IDs to count of tasks defined in each slot.
    public Dictionary<System.UInt16, System.UInt16> Slots {
      get {
        return _Slots;
      }
    }
  
  
  
    public OcaTaskManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Controls all tasks in device. Return value indicates whether tasks
    /// were successfully controlled.
    public async Task Control(OcaTaskCommand Command)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTaskCommand>(buffer, pos, Command);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets value of property State. Return value indicates whether value was
    /// successfully retrieved.
    public async Task<OcaTaskManagerState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTaskManagerState State;
      OCP1.DecoderEnum8<OcaTaskManagerState>(response.parameters.data, 0, out State);
      return State;
    }
    
    /// Gets list of ONos of tasks in device. Return value indicates whether
    /// list was successfully retrieved.
    public async Task<Dictionary<System.UInt32, System.UInt32>> GetTasks()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt32, System.UInt32> Tasks;
      OCP1.DecoderMap<System.UInt32, System.UInt32>(OCP1.DecodeUInt32, OCP1.DecodeUInt32)(response.parameters.data, 0, out Tasks);
      return Tasks;
    }
    
    /// Gets list of ONos of tasks in device. Return value indicates whether
    /// list was successfully retrieved.
    public async Task<Dictionary<System.UInt16, System.UInt32>> GetTaskGroups()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, System.UInt32> Groups;
      OCP1.DecoderMap<System.UInt16, System.UInt32>(OCP1.DecodeUInt16, OCP1.DecodeUInt32)(response.parameters.data, 0, out Groups);
      return Groups;
    }
    
    /// Adds task slot to device. Return value indicates whether slot was
    /// successfully added. Not implemented if device does not use slots.
    public async Task AddSlot(System.UInt16 SlotID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, SlotID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Deletes task slot from device. Return value indicates whether slot was
    /// successfully deleted. Not implemented if device does not use slots.
    public async Task DeleteSlot(System.UInt16 SlotID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, SlotID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets value of property Slots. Return value indicates whether the value
    /// was successfully retrieved. Not implemented if device does not use
    /// slots.
    public async Task<Dictionary<System.UInt16, System.UInt16>> GetSlots()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, System.UInt16> Slots;
      OCP1.DecoderMap<System.UInt16, System.UInt16>(OCP1.DecodeUInt16, OCP1.DecodeUInt16)(response.parameters.data, 0, out Slots);
      return Slots;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
      if (id.PropertyIndex == 2)
        return "Tasks";
      if (id.PropertyIndex == 3)
        return "TaskGroups";
      if (id.PropertyIndex == 4)
        return "Slots";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaTaskManagerState tmp;
        OCP1.DecoderEnum8<OcaTaskManagerState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        Dictionary<System.UInt32, System.UInt32> tmp;
        OCP1.DecoderMap<System.UInt32, System.UInt32>(OCP1.DecodeUInt32, OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Tasks = tmp;
          OnPropertyChanged("Tasks");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        Dictionary<System.UInt16, System.UInt32> tmp;
        OCP1.DecoderMap<System.UInt16, System.UInt32>(OCP1.DecodeUInt16, OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TaskGroups = tmp;
          OnPropertyChanged("TaskGroups");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        Dictionary<System.UInt16, System.UInt16> tmp;
        OCP1.DecoderMap<System.UInt16, System.UInt16>(OCP1.DecodeUInt16, OCP1.DecodeUInt16)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Slots = tmp;
          OnPropertyChanged("Slots");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchState());
      ret.Add(FetchTasks());
      ret.Add(FetchTaskGroups());
      ret.Add(FetchSlots());
  
      return ret;
    }
  
  }
  
  /// Optional manager that collects all media decoders/encoders (Codecs)
  /// which the device owns.  Must be instantiated in every device that
  /// implements more than one media encoding scheme and/or more than one
  /// media decoding scheme.    If instantiated, object number must be 12. 
  public class OcaCodingManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 12 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
  
  
    public OcaCodingManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Retrieves the map of available encoding schemes, indexed by scheme ID.
    /// Return value indicates success of the retrieval.
    public async Task<Dictionary<System.UInt16, System.String>> GetAvailableEncodingSchemes ()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, System.String> Schemes;
      OCP1.DecoderMap<System.UInt16, System.String>(OCP1.DecodeUInt16, OCP1.DecodeString)(response.parameters.data, 0, out Schemes);
      return Schemes;
    }
    
    /// Retrieves the map of available decoding schemes, indexed by scheme ID.
    /// Return value indicates success of the retrieval.
    public async Task<Dictionary<System.UInt16, System.String>> GetAvailableDecodingSchemes ()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, System.String> Schemes;
      OCP1.DecoderMap<System.UInt16, System.String>(OCP1.DecodeUInt16, OCP1.DecodeString)(response.parameters.data, 0, out Schemes);
      return Schemes;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "AvailableEncodingSchemes";
      if (id.PropertyIndex == 2)
        return "AvailableDecodingSchemes";
  
      return null;
    }
  
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
  
      return ret;
    }
  
  }
  
  /// Optional manager that provides application diagnostic aids. Unlike
  /// other manager classes, OcaDiagnosticManager may be subclassed to
  /// provide proprietary application diagnostic enhancements.  May be
  /// instantiated once in any device.  If instantiated, object number must
  /// be 13. 
  public class OcaDiagnosticManager : OcaManager
  {
    /// Number that uniquely identifies the class. Note that this differs from
    /// the object number, which identifies the instantiated object. This
    /// property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 3, 13 };
  
    /// Identifies the interface version of the class. Any change to the class
    /// definition leads to a higher class version. This property is an
    /// override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
    public OcaDiagnosticManager(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Retrieves a text description of the given object's lock status. Return
    /// value indicates success of the retrieval.
    public async Task<System.String> GetLockStatus(System.UInt32 ONo)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, ONo);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.String StatusDescription;
      OCP1.DecodeString(response.parameters.data, 0, out StatusDescription);
      return StatusDescription;
    }
    
  
  }
  
  /// DEPRECATED CLASS Replaced by features of the
  /// <see cref="DeusO.AES70.OcaMediaSinkConnector" /> and
  /// <see cref="DeusO.AES70.OcaMediaSourceConnector" /> datatypes in
  /// version 3 of Connection Management (CM3) Worker that allows connection
  /// of one or more internal signal paths to a network signal channel.  For
  /// stream-oriented media connection management such as used by AVB, this
  /// worker will be linked to an OcaStreamConnector object and to the
  /// appropriate OcaStreamNetwork object.  For channel-oriented media
  /// connection management, such as the Dante name-based routing mechanism,
  /// this worker will be linked only to the OcaStreamNetwork object. 
  public class OcaNetworkSignalChannel : OcaWorker
  {
    /// ID of this class
    public static readonly new System.UInt16[] ClassID = { 1, 1, 6 };
  
    /// Version number of this class
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private Dictionary<System.UInt32, System.UInt16> _ConnectorPins;
  
    public async Task FetchConnectorPins() {
      try {
        var tmp = await GetConnectorPins();
  
        _ConnectorPins = tmp;
        OnPropertyChanged("ConnectorPins");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Map of object numbers of OcaStreamConnector objects to
    /// <see cref="DeusO.AES70.OcaStreamConnectorPinIndex" /> of these
    /// connectors. This map identifies which OcaStreamConnector objects
    /// contain this network signal channel, and indicates at what pin of the
    /// connector this channel is found. If the OcaNetworkSignalChannel object
    /// is not part of any OcaStreamConnector this map is empty. Note that
    /// OcaNetworkSignalChannel objects of type Sink cannot have more than one
    /// entry in the map, else it would implicitly perform mixing.
    /// OcaNetworkSignalChannel objects of type Source can have multiple
    /// entries in the map.
    public Dictionary<System.UInt32, System.UInt16> ConnectorPins {
      get {
        return _ConnectorPins;
      }
    }
  
    private System.Byte[] _IDAdvertised;
  
    public async Task FetchIDAdvertised() {
      try {
        var tmp = await GetIDAdvertised();
  
        _IDAdvertised = tmp;
        OnPropertyChanged("IDAdvertised");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Character name or binary identifier of the port that is advertised on
    /// the network to be found by other devices' discovery processes.
    /// Depending on the media transport architecture being used, this ID may
    /// be globally unique throughout the network, or only unique within the
    /// scope of the specific Network instance to which the port is attached.
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        SetIDAdvertised(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _Network;
  
    public async Task FetchNetwork() {
      try {
        var tmp = await GetNetwork();
  
        _Network = tmp;
        OnPropertyChanged("Network");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object number of stream network object (OcaStreamNetwork or one of its
    /// subclasses) to which this signal channel belongs.
    public System.UInt32? Network {
      get {
        return _Network;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetNetwork(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Byte[] _RemoteChannelID;
  
    public async Task FetchRemoteChannelID() {
      try {
        var tmp = await GetRemoteChannelID();
  
        _RemoteChannelID = tmp;
        OnPropertyChanged("RemoteChannelID");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// External ID of ultimate source or destination of signal.
    public System.Byte[] RemoteChannelID {
      get {
        return _RemoteChannelID;
      }
      set {
        SetRemoteChannelID(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaNetworkMediaSourceOrSink _SourceOrSink;
  
    public async Task FetchSourceOrSink() {
      try {
        var tmp = await GetSourceOrSink();
  
        _SourceOrSink = tmp;
        OnPropertyChanged("SourceOrSink");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Describes whether this signal channel is source (emits signals into
    /// the network) or sink (receives signals from the network). Sources are
    /// sometimes called "talkers", and sinks are sometimes called
    /// "listeners".
    public OcaNetworkMediaSourceOrSink SourceOrSink {
      get {
        return _SourceOrSink;
      }
    }
  
    private OcaNetworkSignalChannelStatus _Status;
  
    public async Task FetchStatus() {
      try {
        var tmp = await GetStatus();
  
        _Status = tmp;
        OnPropertyChanged("Status");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Status of the port
    public OcaNetworkSignalChannelStatus Status {
      get {
        return _Status;
      }
    }
  
  
  
    public OcaNetworkSignalChannel(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Adds the object number of the stream connector object to which this
    /// media port belongs, and specifies on what index of the stream
    /// connector this channel can be found. Return status indicates success
    /// of operation.
    public async Task AddToConnector(System.UInt32 Connector, System.UInt16 Index)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, Connector);
        pos = OCP1.EncodeUInt16(buffer, pos, Index);
      
        p = new Parameters(2, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the object number of the stream connector object to which this
    /// media port belongs, if any. If port does not belong to a stream
    /// connector, returns zero. Return status indicates success of operation.
    public async Task<Dictionary<System.UInt32, System.UInt16>> GetConnectorPins()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt32, System.UInt16> ConnectorPins;
      OCP1.DecoderMap<System.UInt32, System.UInt16>(OCP1.DecodeUInt32, OCP1.DecodeUInt16)(response.parameters.data, 0, out ConnectorPins);
      return ConnectorPins;
    }
    
    /// Gets the value of the IDAdvertised property. Return status indicates
    /// success of operation.
    public async Task<System.Byte[]> GetIDAdvertised()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte[] IDAdvertised;
      OCP1.DecodeBlob(response.parameters.data, 0, out IDAdvertised);
      return IDAdvertised;
    }
    
    /// Gets the object number of the stream network object to which this
    /// media port belongs. Return status indicates success of operation.
    public async Task<System.UInt32> GetNetwork()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 Network;
      OCP1.DecodeUInt32(response.parameters.data, 0, out Network);
      return Network;
    }
    
    /// Gets the remote channel ID to which this channel is connected. Empty
    /// if the channel is not connected (at least not directly to another
    /// channel). For stream-oriented connection management this functionality
    /// is not used (i.e. the remote channel ID will always be empty).
    public async Task<System.Byte[]> GetRemoteChannelID()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte[] RemoteChannelID;
      OCP1.DecodeBlob(response.parameters.data, 0, out RemoteChannelID);
      return RemoteChannelID;
    }
    
    /// Gets the value of the SourceOrSink property. Return status indicates
    /// success of operation.
    public async Task<OcaNetworkMediaSourceOrSink> GetSourceOrSink()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkMediaSourceOrSink SourceOrSink;
      OCP1.DecoderEnum8<OcaNetworkMediaSourceOrSink>(response.parameters.data, 0, out SourceOrSink);
      return SourceOrSink;
    }
    
    /// Gets the value of the Status property. Return status indicates success
    /// of operation.
    public async Task<OcaNetworkSignalChannelStatus> GetStatus()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkSignalChannelStatus Status;
      OCP1.DecoderEnum8<OcaNetworkSignalChannelStatus>(response.parameters.data, 0, out Status);
      return Status;
    }
    
    /// Removes this channel from the passed stream connector. Return status
    /// indicates success of operation.
    public async Task RemoveFromConnector(System.UInt32 Connector)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, Connector);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the value of the IDAdvertised property. Return status indicates
    /// success of operation.
    public async Task SetIDAdvertised(System.Byte[] IDAdvertised)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(IDAdvertised);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, IDAdvertised);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the object number of the stream network object to which this
    /// media port belongs. Return status indicates success of operation. Only
    /// implemented for reconfigurable devices.
    public async Task SetNetwork(System.UInt32 Network)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, Network);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the remote channel ID to which this channel must be connected.
    /// Only used for channel-oriented connection management. For
    /// stream-oriented connection management this method is not used.
    /// Clearing the remote channel ID (i.e. tearing down the connection) can
    /// be done by passing an empty remote channel ID as parameter.
    public async Task SetRemoteChannelID(System.Byte[] RemoteChannelID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(RemoteChannelID);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, RemoteChannelID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 3)
        return "ConnectorPins";
      if (id.PropertyIndex == 1)
        return "IDAdvertised";
      if (id.PropertyIndex == 2)
        return "Network";
      if (id.PropertyIndex == 4)
        return "RemoteChannelID";
      if (id.PropertyIndex == 5)
        return "SourceOrSink";
      if (id.PropertyIndex == 6)
        return "Status";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _ConnectorPins = tmp;
          OnPropertyChanged("ConnectorPins");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 1) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _IDAdvertised = tmp;
          OnPropertyChanged("IDAdvertised");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Network = tmp;
          OnPropertyChanged("Network");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _RemoteChannelID = tmp;
          OnPropertyChanged("RemoteChannelID");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaNetworkMediaSourceOrSink tmp;
        OCP1.DecoderEnum8<OcaNetworkMediaSourceOrSink>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SourceOrSink = tmp;
          OnPropertyChanged("SourceOrSink");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        OcaNetworkSignalChannelStatus tmp;
        OCP1.DecoderEnum8<OcaNetworkSignalChannelStatus>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Status = tmp;
          OnPropertyChanged("Status");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchConnectorPins());
      ret.Add(FetchIDAdvertised());
      ret.Add(FetchNetwork());
      ret.Add(FetchRemoteChannelID());
      ret.Add(FetchSourceOrSink());
      ret.Add(FetchStatus());
  
      return ret;
    }
  
  }
  
  /// DEPRECATED CLASS Replaced by class OcaControlNetwork in version 3 of
  /// Connection Management (CM3) Abstract base class for defining network
  /// classes to which this device belongs. This class is to be used for
  /// control and monitoring networks only. For media transport networks,
  /// and for networks that combine media transport and control, the
  /// OcaStreamNetwork class should be used instead.
  public class OcaNetwork : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 1 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaNetworkLinkType _LinkType;
  
    public async Task FetchLinkType() {
      try {
        var tmp = await GetLinkType();
  
        _LinkType = tmp;
        OnPropertyChanged("LinkType");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Network link type - e.g. wired Ethernet, USB, ... See the
    /// OcaNetworkType enum for details. This is a read-only property whose
    /// value is fixed to the class that is inherited from OcaNetwork to
    /// implement each specific type of network.
    public OcaNetworkLinkType LinkType {
      get {
        return _LinkType;
      }
    }
  
    private System.Byte[] _IDAdvertised;
  
    public async Task FetchIDAdvertised() {
      try {
        var tmp = await GetIDAdvertised();
  
        _IDAdvertised = tmp;
        OnPropertyChanged("IDAdvertised");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// ID by which this network object is known on the network, i.e. the name
    /// or GUID that this network object publishes in the network's
    /// directory/discovery system. As of OCA 1.4, this description has been
    /// clarified to indicate this property is the registered service name,
    /// which may or may not be the same as the device's host name, if any.
    /// For data network types that have host names (e.g. IP networks), the
    /// authoritative copy of the host name is in the system interface ID.
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        SetIDAdvertised(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaNetworkControlProtocol _ControlProtocol;
  
    public async Task FetchControlProtocol() {
      try {
        var tmp = await GetControlProtocol();
  
        _ControlProtocol = tmp;
        OnPropertyChanged("ControlProtocol");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Type of control protocol used by the network (OCAnn) or NONE if this
    /// network is not used for control.
    public OcaNetworkControlProtocol ControlProtocol {
      get {
        return _ControlProtocol;
      }
    }
  
    private OcaNetworkMediaProtocol _MediaProtocol;
  
    public async Task FetchMediaProtocol() {
      try {
        var tmp = await GetMediaProtocol();
  
        _MediaProtocol = tmp;
        OnPropertyChanged("MediaProtocol");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Deprecated property. Always has value NONE. Media transport is managed
    /// by the OcaStreamNetwork class.
    public OcaNetworkMediaProtocol MediaProtocol {
      get {
        return _MediaProtocol;
      }
    }
  
    private OcaNetworkStatus _Status;
  
    public async Task FetchStatus() {
      try {
        var tmp = await GetStatus();
  
        _Status = tmp;
        OnPropertyChanged("Status");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Operational status of the network.
    public OcaNetworkStatus Status {
      get {
        return _Status;
      }
    }
  
    private OcaNetworkSystemInterfaceID[] _SystemInterfaces;
  
    public async Task FetchSystemInterfaces() {
      try {
        var tmp = await GetSystemInterfaces();
  
        _SystemInterfaces = tmp;
        OnPropertyChanged("SystemInterfaces");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Collection of identifiers of system interface(s) used by the network.
    /// A "system interface" is the system service through which network
    /// traffic passes into and out of the device -- e.g. a socket. The
    /// identifier format is system and network dependent; for OCA purposes,
    /// it is maintained as a variable-length blob which the protocol does not
    /// inspect.
    public OcaNetworkSystemInterfaceID[] SystemInterfaces {
      get {
        return _SystemInterfaces;
      }
      set {
        SetSystemInterfaces(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32[] _MediaPorts;
  
    public async Task FetchMediaPorts() {
      try {
        var tmp = await GetMediaPorts();
  
        _MediaPorts = tmp;
        OnPropertyChanged("MediaPorts");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Deprecated property. Always is empty. Media transport is now managed
    /// by the class OcaStreamNetwork.
    public System.UInt32[] MediaPorts {
      get {
        return _MediaPorts;
      }
    }
  
    private OcaNetworkStatistics _Statistics;
  
    public async Task FetchStatistics() {
      try {
        var tmp = await GetStatistics();
  
        _Statistics = tmp;
        OnPropertyChanged("Statistics");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Error statistics for this network
    public OcaNetworkStatistics Statistics {
      get {
        return _Statistics;
      }
    }
  
  
  
    public OcaNetwork(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the network's link type (wired Ethernet, USB, etc.). Return
    /// status indicates whether the operation was successful.
    public async Task<OcaNetworkLinkType> GetLinkType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkLinkType Type;
      OCP1.DecoderEnum8<OcaNetworkLinkType>(response.parameters.data, 0, out Type);
      return Type;
    }
    
    /// Gets the network's IDAdvertised. Return status indicates whether the
    /// operation was successful.
    public async Task<System.Byte[]> GetIDAdvertised()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte[] Name;
      OCP1.DecodeBlob(response.parameters.data, 0, out Name);
      return Name;
    }
    
    /// Sets the network's IDAdvertised. Return status indicates whether the
    /// operation was successful.
    public async Task SetIDAdvertised(System.Byte[] Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, Name);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the network's ControlProtocol property. Return status indicates
    /// whether the operation was successful.
    public async Task<OcaNetworkControlProtocol> GetControlProtocol()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkControlProtocol Protocol;
      OCP1.DecoderEnum8<OcaNetworkControlProtocol>(response.parameters.data, 0, out Protocol);
      return Protocol;
    }
    
    /// Gets the network's MediaProtocol property. This is a deprecated method
    /// that always returns the value NONE.
    public async Task<OcaNetworkMediaProtocol> GetMediaProtocol()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkMediaProtocol Protocol;
      OCP1.DecoderEnum8<OcaNetworkMediaProtocol>(response.parameters.data, 0, out Protocol);
      return Protocol;
    }
    
    /// Retrieves the network's status. Return status indicates whether the
    /// status was successfully retrieved.
    public async Task<OcaNetworkStatus> GetStatus()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkStatus Status;
      OCP1.DecoderEnum8<OcaNetworkStatus>(response.parameters.data, 0, out Status);
      return Status;
    }
    
    /// Retrieves network error statistics counter values. Return status
    /// indicates whether the values were successfully retrieved.
    public async Task<OcaNetworkStatistics> GetStatistics()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkStatistics Status;
      OcaNetworkStatistics.OCP1Decode(response.parameters.data, 0, out Status);
      return Status;
    }
    
    /// Resets network error statistics counters. Return status indicates
    /// whether the counters were successfully reset.
    public async Task ResetStatistics()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of system interface IDs that this network is using.
    /// Return status indicates success of the operation.
    public async Task<OcaNetworkSystemInterfaceID[]> GetSystemInterfaces()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkSystemInterfaceID[] Interfaces;
      OCP1.DecoderArray<OcaNetworkSystemInterfaceID>(OcaNetworkSystemInterfaceID.OCP1Decode)(response.parameters.data, 0, out Interfaces);
      return Interfaces;
    }
    
    /// Sets the list of system interface IDs that this network will use.
    /// Return status indicates success of the operation. This method is not
    /// implemented by all network implementations.
    public async Task SetSystemInterfaces(OcaNetworkSystemInterfaceID[] Interfaces)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthArray<OcaNetworkSystemInterfaceID>(OCP1.EncodedLengthClass<OcaNetworkSystemInterfaceID>())(Interfaces);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<OcaNetworkSystemInterfaceID>(OCP1.EncodeClass<OcaNetworkSystemInterfaceID>())(buffer, pos, Interfaces);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Deprecated method. Always returns status INVALID_REQUEST. Media
    /// transport is now managed by the class OcaStreamNetwork.
    public async Task<System.UInt32[]> GetMediaPorts()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] Ports;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out Ports);
      return Ports;
    }
    
    /// Start up this network.
    public async Task Startup()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Shut down this network.
    public async Task Shutdown()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "LinkType";
      if (id.PropertyIndex == 2)
        return "IDAdvertised";
      if (id.PropertyIndex == 3)
        return "ControlProtocol";
      if (id.PropertyIndex == 4)
        return "MediaProtocol";
      if (id.PropertyIndex == 5)
        return "Status";
      if (id.PropertyIndex == 6)
        return "SystemInterfaces";
      if (id.PropertyIndex == 7)
        return "MediaPorts";
      if (id.PropertyIndex == 8)
        return "Statistics";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaNetworkLinkType tmp;
        OCP1.DecoderEnum8<OcaNetworkLinkType>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _LinkType = tmp;
          OnPropertyChanged("LinkType");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _IDAdvertised = tmp;
          OnPropertyChanged("IDAdvertised");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaNetworkControlProtocol tmp;
        OCP1.DecoderEnum8<OcaNetworkControlProtocol>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ControlProtocol = tmp;
          OnPropertyChanged("ControlProtocol");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaNetworkMediaProtocol tmp;
        OCP1.DecoderEnum8<OcaNetworkMediaProtocol>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MediaProtocol = tmp;
          OnPropertyChanged("MediaProtocol");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaNetworkStatus tmp;
        OCP1.DecoderEnum8<OcaNetworkStatus>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Status = tmp;
          OnPropertyChanged("Status");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        OcaNetworkSystemInterfaceID[] tmp;
        OCP1.DecoderArray<OcaNetworkSystemInterfaceID>(OcaNetworkSystemInterfaceID.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SystemInterfaces = tmp;
          OnPropertyChanged("SystemInterfaces");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MediaPorts = tmp;
          OnPropertyChanged("MediaPorts");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 8) {
        OcaNetworkStatistics tmp;
        OcaNetworkStatistics.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Statistics = tmp;
          OnPropertyChanged("Statistics");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchLinkType());
      ret.Add(FetchIDAdvertised());
      ret.Add(FetchControlProtocol());
      ret.Add(FetchMediaProtocol());
      ret.Add(FetchStatus());
      ret.Add(FetchSystemInterfaces());
      ret.Add(FetchMediaPorts());
      ret.Add(FetchStatistics());
  
      return ret;
    }
  
  }
  
  /// DEPRECATED CLASS Replaced by OcaRamperTask Agent that gradually
  /// changes a property setting from one value to another. Works on a
  /// scalar numeric or boolean property of a specified object. Does not
  /// work for array, list, map, struct, or string properties. Contains
  /// timer features to allow ramps to start immediately or at any time in
  /// the future. This is a weakly typed class. All ramping parameters are
  /// specified as a <see cref="DeusO.AES70.OcaFloat64" /> numbers.  For
  /// unsigned integer targets, the ramping parameters are coerced to
  /// <see cref="DeusO.AES70.OcaUint64" /> before comparing.  For signed
  /// integer targets, the ramping parameters are coerced to
  /// <see cref="DeusO.AES70.OcaInt64" /> before comparing.  For boolean
  /// values, the the ramping parameters are coerced to OcaUint8. True is
  /// assigned the value One, False is assigned the value Zero. 
  public class OcaRamper : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 3 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaRamperState _State;
  
    public async Task FetchState() {
      try {
        var tmp = await GetState();
  
        _State = tmp;
        OnPropertyChanged("State");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// {Ready, Ramping, Paused, Completed, Disabled} Readonly.
    public OcaRamperState State {
      get {
        return _State;
      }
    }
  
    private OcaProperty _RampedProperty;
  
    public async Task FetchRampedProperty() {
      try {
        var tmp = await GetRampedProperty();
  
        _RampedProperty = tmp;
        OnPropertyChanged("RampedProperty");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Identification of the property being ramped.
    public OcaProperty RampedProperty {
      get {
        return _RampedProperty;
      }
      set {
        SetRampedProperty(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaTimeMode _TimeMode;
  
    public async Task FetchTimeMode() {
      try {
        var tmp = await GetTimeMode();
  
        _TimeMode = tmp;
        OnPropertyChanged("TimeMode");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Absolute or Relative time.
    public OcaTimeMode TimeMode {
      get {
        return _TimeMode;
      }
      set {
        SetTimeMode(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt64? _StartTime;
  
    public async Task FetchStartTime() {
      try {
        var tmp = await GetStartTime();
  
        _StartTime = tmp;
        OnPropertyChanged("StartTime");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Time at which to start ramp. If TimeMode=Relative, the actual event
    /// start time equals the value of StartTime plus the absolute time that
    /// StartTime was most recently set. If TimeMode=Absolute, the actual
    /// event start time equals the value of StartTime
    public System.UInt64? StartTime {
      get {
        return _StartTime;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetStartTime(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Single? _Duration;
    public System.Single? MinDuration;
    public System.Single? MaxDuration;
  
    public async Task FetchDuration() {
      try {
        var tmp = await GetDuration();
  
        _Duration = tmp.Item1;
        if (tmp.Count > 1)
          MinDuration = tmp.Item2;
        if (tmp.Count > 2)
          MaxDuration = tmp.Item3;
        OnPropertyChanged("Duration");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Duration of ramp period.
    public System.Single? Duration {
      get {
        return _Duration;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDuration(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaRamperInterpolationLaw _InterpolationLaw;
  
    public async Task FetchInterpolationLaw() {
      try {
        var tmp = await GetInterpolationLaw();
  
        _InterpolationLaw = tmp;
        OnPropertyChanged("InterpolationLaw");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Ramper interpolation law
    public OcaRamperInterpolationLaw InterpolationLaw {
      get {
        return _InterpolationLaw;
      }
      set {
        SetInterpolationLaw(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.Double? _Goal;
  
    public async Task FetchGoal() {
      try {
        var tmp = await GetGoal();
  
        _Goal = tmp;
        OnPropertyChanged("Goal");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Final value of ramp. Datatype is target property's datatype.
    public System.Double? Goal {
      get {
        return _Goal;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetGoal(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaRamper(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Executes the given ramper command. The return value indicates whether
    /// the command was successfully executed.
    public async Task Control(OcaRamperCommand Command)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaRamperCommand>(buffer, pos, Command);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets current state of ramper. The return value indicates whether the
    /// state was successfully retrieved.
    public async Task<OcaRamperState> GetState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaRamperState State;
      OCP1.DecoderEnum8<OcaRamperState>(response.parameters.data, 0, out State);
      return State;
    }
    
    /// Gets definition of ramped property. The return value indicates whether
    /// the object number was successfully retrieved.
    public async Task<OcaProperty> GetRampedProperty()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaProperty property;
      OcaProperty.OCP1Decode(response.parameters.data, 0, out property);
      return property;
    }
    
    /// Defines property to be ramped. The return value indicates whether the
    /// definition was successful.
    public async Task SetRampedProperty(OcaProperty property)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 17;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaProperty>()(buffer, pos, property);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets ramper time mode (absolute or relative). The return value
    /// indicates whether the time mode was successfully retrieved.
    public async Task<OcaTimeMode> GetTimeMode()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaTimeMode TimeMode;
      OCP1.DecoderEnum8<OcaTimeMode>(response.parameters.data, 0, out TimeMode);
      return TimeMode;
    }
    
    /// Sets ramper time mode (absolute or relative). The return value
    /// indicates whether the time mode was successfully set.
    public async Task SetTimeMode(OcaTimeMode TimeMode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaTimeMode>(buffer, pos, TimeMode);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets ramp start time. The return value indicates whether the start
    /// time was successfully retrieved.
    public async Task<System.UInt64> GetStartTime()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt64 StartTime;
      OCP1.DecodeUInt64(response.parameters.data, 0, out StartTime);
      return StartTime;
    }
    
    /// Sets ramper start time. The return value indicates whether the start
    /// time was successfully set.
    public async Task SetStartTime(System.UInt64 TimeMode)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt64(buffer, pos, TimeMode);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets ramp duration. The return value indicates whether the duration
    /// was successfully retrieved.
    public async Task<Arguments<System.Single, System.Single, System.Single>> GetDuration()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single Duration = default(System.Single);
        System.Single miinDuration = default(System.Single);
        System.Single maxDuration = default(System.Single);
        do {
          if (count > 3)
            count = 3;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out Duration);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out miinDuration);
          if (count == 2) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxDuration);
        } while (false);
    
        return new Arguments<System.Single, System.Single, System.Single>(count, Duration, miinDuration, maxDuration);
      }
    }
    
    /// Sets ramp duration. The return value indicates whether the duration
    /// was successfully set.
    public async Task SetDuration(System.Single Duration)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeSingle(buffer, pos, Duration);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves interpolation law setting. The return value indicates
    /// whether the setting was successfully retrieved.
    public async Task<OcaRamperInterpolationLaw> GetInterpolationLaw()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaRamperInterpolationLaw law;
      OCP1.DecoderEnum8<OcaRamperInterpolationLaw>(response.parameters.data, 0, out law);
      return law;
    }
    
    /// Sets ramp interpolation law. The return value indicates whether the
    /// law was successfully set.
    public async Task SetInterpolationLaw(OcaRamperInterpolationLaw law)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaRamperInterpolationLaw>(buffer, pos, law);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Retrieves ramp goal value. The return value indicates whether the
    /// duration was successfully retrieved.
    public async Task<System.Double> GetGoal()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Double goal;
      OCP1.DecodeDouble(response.parameters.data, 0, out goal);
      return goal;
    }
    
    /// Sets ramp goal value. The return value indicates whether the duration
    /// was successfully set.
    public async Task SetGoal(System.Double goal)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 8;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeDouble(buffer, pos, goal);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "State";
      if (id.PropertyIndex == 2)
        return "RampedProperty";
      if (id.PropertyIndex == 3)
        return "TimeMode";
      if (id.PropertyIndex == 4)
        return "StartTime";
      if (id.PropertyIndex == 5)
        return "Duration";
      if (id.PropertyIndex == 6)
        return "InterpolationLaw";
      if (id.PropertyIndex == 7)
        return "Goal";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaRamperState tmp;
        OCP1.DecoderEnum8<OcaRamperState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _State = tmp;
          OnPropertyChanged("State");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        OcaProperty tmp;
        OcaProperty.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _RampedProperty = tmp;
          OnPropertyChanged("RampedProperty");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaTimeMode tmp;
        OCP1.DecoderEnum8<OcaTimeMode>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _TimeMode = tmp;
          OnPropertyChanged("TimeMode");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        System.UInt64 tmp;
        OCP1.DecodeUInt64(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _StartTime = tmp;
          OnPropertyChanged("StartTime");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        System.Single tmp;
        OCP1.DecodeSingle(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Duration = tmp;
          OnPropertyChanged("Duration");
        }
        /*
        else if (type == OcaPropertyChangeType.MinChanged)
        {
          MinDuration = tmp;
          OnPropertyChanged("MinDuration");
        }
        else if (type == OcaPropertyChangeType.MaxChanged)
        {
          MaxDuration = tmp;
          OnPropertyChanged("MaxDuration");
        }
        */
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        OcaRamperInterpolationLaw tmp;
        OCP1.DecoderEnum8<OcaRamperInterpolationLaw>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _InterpolationLaw = tmp;
          OnPropertyChanged("InterpolationLaw");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.Double tmp;
        OCP1.DecodeDouble(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Goal = tmp;
          OnPropertyChanged("Goal");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchState());
      ret.Add(FetchRampedProperty());
      ret.Add(FetchTimeMode());
      ret.Add(FetchStartTime());
      ret.Add(FetchDuration());
      ret.Add(FetchInterpolationLaw());
      ret.Add(FetchGoal());
  
      return ret;
    }
  
  }
  
  /// DEPRECATED CLASS Replaced by OcaMediaClock3 A media clock, internal or
  /// external.
  public class OcaMediaClock : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 6 };
  
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaMediaClockType _Type;
  
    public async Task FetchType() {
      try {
        var tmp = await GetMediaClockType();
  
        _Type = tmp;
        OnPropertyChanged("Type");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Type of clock.
    public OcaMediaClockType Type {
      get {
        return _Type;
      }
      set {
        SetType(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt16? _DomainID;
  
    public async Task FetchDomainID() {
      try {
        var tmp = await GetDomainID();
  
        _DomainID = tmp;
        OnPropertyChanged("DomainID");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Clock domain ID. Arbitrary value.
    public System.UInt16? DomainID {
      get {
        return _DomainID;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetDomainID(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    private OcaMediaClockLockState _LockState;
  
    public async Task FetchLockState() {
      try {
        var tmp = await GetLockState();
  
        _LockState = tmp;
        OnPropertyChanged("LockState");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Lock state of clock.
    public OcaMediaClockLockState LockState {
      get {
        return _LockState;
      }
    }
  
  
  
    public OcaMediaClock(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the value of the Type property. The return value indicates
    /// whether the value was successfully retrieved.
    public async Task<OcaMediaClockType> GetMediaClockType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaClockType Type;
      OCP1.DecoderEnum8<OcaMediaClockType>(response.parameters.data, 0, out Type);
      return Type;
    }
    
    /// Sets the value of the Type property. The return value indicates
    /// whether the value was successfully set. Optional method, may not be
    /// supported in all implementations.
    public async Task SetType(OcaMediaClockType Type)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaMediaClockType>(buffer, pos, Type);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the DomainID property. The return value indicates
    /// whether the value was successfully retrieved.
    public async Task<System.UInt16> GetDomainID()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 ID;
      OCP1.DecodeUInt16(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Sets the value of the DomainID property. The return value indicates
    /// whether the value was successfully set. Optional method, may not be
    /// supported in all implementations.
    public async Task SetDomainID(System.UInt16 ID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, ID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of supported sampling rates. The return value indicates
    /// whether the list was successfully retrieved.
    public async Task<OcaMediaClockRate[]> GetSupportedRates()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaClockRate[] ID;
      OCP1.DecoderArray<OcaMediaClockRate>(OcaMediaClockRate.OCP1Decode)(response.parameters.data, 0, out ID);
      return ID;
    }
    
    /// Gets the current sampling rate. The return value indicates whether the
    /// value was successfully retrieved.
    public async Task<OcaMediaClockRate> GetRate()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaClockRate rate;
      OcaMediaClockRate.OCP1Decode(response.parameters.data, 0, out rate);
      return rate;
    }
    
    /// Sets the sampling rate. The return value indicates whether the rate
    /// was successfully set.
    public async Task SetRate(OcaMediaClockRate rate)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 16;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaMediaClockRate>()(buffer, pos, rate);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the current media clock lock state. The return value indicates
    /// whether the value was successfully retrieved.
    public async Task<OcaMediaClockLockState> GetLockState()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaMediaClockLockState state;
      OCP1.DecoderEnum8<OcaMediaClockLockState>(response.parameters.data, 0, out state);
      return state;
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 1)
        return "Type";
      if (id.PropertyIndex == 2)
        return "DomainID";
      if (id.PropertyIndex == 3)
        return "RatesSupported";
      if (id.PropertyIndex == 4)
        return "CurrentRate";
      if (id.PropertyIndex == 5)
        return "LockState";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 1) {
        OcaMediaClockType tmp;
        OCP1.DecoderEnum8<OcaMediaClockType>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Type = tmp;
          OnPropertyChanged("Type");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.UInt16 tmp;
        OCP1.DecodeUInt16(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _DomainID = tmp;
          OnPropertyChanged("DomainID");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaMediaClockLockState tmp;
        OCP1.DecoderEnum8<OcaMediaClockLockState>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _LockState = tmp;
          OnPropertyChanged("LockState");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchType());
      ret.Add(FetchDomainID());
      ret.Add(FetchLockState());
  
      return ret;
    }
  
  }
  
  /// DEPRECATED CLASS Replaced by class OcaMediaTransportNetwork in version
  /// 3 of Connection Management (CM3) Abstract base class for defining
  /// network classes to which this device belongs. May be a media transport
  /// network, a control and monitoring network, or a network that does
  /// both. There shall be one OcaStreamNetwork instance for each network to
  /// which the device belongs. This class may be subclassed to support
  /// networks of various types.
  public class OcaStreamNetwork : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 10 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private OcaNetworkControlProtocol _ControlProtocol;
  
    public async Task FetchControlProtocol() {
      try {
        var tmp = await GetControlProtocol();
  
        _ControlProtocol = tmp;
        OnPropertyChanged("ControlProtocol");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Type of control protocol used by the network (OCAnn) or NONE if this
    /// network is not used for control.
    public OcaNetworkControlProtocol ControlProtocol {
      get {
        return _ControlProtocol;
      }
    }
  
    private System.Byte[] _IDAdvertised;
  
    public async Task FetchIDAdvertised() {
      try {
        var tmp = await GetIDAdvertised();
  
        _IDAdvertised = tmp;
        OnPropertyChanged("IDAdvertised");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// ID by which this device is known on the network, i.e. the host name or
    /// GUID that this device publishes in the network's directory/discovery
    /// system.
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        SetIDAdvertised(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaNetworkLinkType _LinkType;
  
    public async Task FetchLinkType() {
      try {
        var tmp = await GetLinkType();
  
        _LinkType = tmp;
        OnPropertyChanged("LinkType");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Network link type - e.g. wired Ethernet, USB, ... See the
    /// OcaNetworkType enum for details. This is a read-only property whose
    /// value is fixed to the class that is inherited from OcaNetwork to
    /// implement each specific type of network.
    public OcaNetworkLinkType LinkType {
      get {
        return _LinkType;
      }
    }
  
    private OcaNetworkMediaProtocol _MediaProtocol;
  
    public async Task FetchMediaProtocol() {
      try {
        var tmp = await GetMediaProtocol();
  
        _MediaProtocol = tmp;
        OnPropertyChanged("MediaProtocol");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Type of media transport protocol used by the network, or NONE if this
    /// network is not used for media transport.
    public OcaNetworkMediaProtocol MediaProtocol {
      get {
        return _MediaProtocol;
      }
    }
  
    private System.UInt32[] _SignalChannelsSink;
  
    public async Task FetchSignalChannelsSink() {
      try {
        var tmp = await GetSignalChannelsSink();
  
        _SignalChannelsSink = tmp;
        OnPropertyChanged("SignalChannelsSink");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of object numbers of sink OcaNetworkSignalChannel objects
    /// collected by this network.
    public System.UInt32[] SignalChannelsSink {
      get {
        return _SignalChannelsSink;
      }
      set {
        SetSignalChannelsSink(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32[] _SignalChannelsSource;
  
    public async Task FetchSignalChannelsSource() {
      try {
        var tmp = await GetSignalChannelsSource();
  
        _SignalChannelsSource = tmp;
        OnPropertyChanged("SignalChannelsSource");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of object numbers of source OcaNetworkSignalChannel objects
    /// collected by this network.
    public System.UInt32[] SignalChannelsSource {
      get {
        return _SignalChannelsSource;
      }
      set {
        SetSignalChannelsSource(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaNetworkStatistics _Statistics;
  
    public async Task FetchStatistics() {
      try {
        var tmp = await GetStatistics();
  
        _Statistics = tmp;
        OnPropertyChanged("Statistics");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Error statistics for this network
    public OcaNetworkStatistics Statistics {
      get {
        return _Statistics;
      }
    }
  
    private OcaNetworkStatus _Status;
  
    public async Task FetchStatus() {
      try {
        var tmp = await GetStatus();
  
        _Status = tmp;
        OnPropertyChanged("Status");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Operational status of the network.
    public OcaNetworkStatus Status {
      get {
        return _Status;
      }
    }
  
    private System.UInt32[] _StreamConnectorsSink;
  
    public async Task FetchStreamConnectorsSink() {
      try {
        var tmp = await GetStreamConnectorsSink();
  
        _StreamConnectorsSink = tmp;
        OnPropertyChanged("StreamConnectorsSink");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of object numbers of sink OcaStreamConnector objects collected by
    /// this network.
    public System.UInt32[] StreamConnectorsSink {
      get {
        return _StreamConnectorsSink;
      }
      set {
        SetStreamConnectorsSink(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32[] _StreamConnectorsSource;
  
    public async Task FetchStreamConnectorsSource() {
      try {
        var tmp = await GetStreamConnectorsSource();
  
        _StreamConnectorsSource = tmp;
        OnPropertyChanged("StreamConnectorsSource");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// List of object numbers of source OcaStreamConnector objects collected
    /// by this network.
    public System.UInt32[] StreamConnectorsSource {
      get {
        return _StreamConnectorsSource;
      }
      set {
        SetStreamConnectorsSource(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaNetworkSystemInterfaceID[] _SystemInterfaces;
  
    public async Task FetchSystemInterfaces() {
      try {
        var tmp = await GetSystemInterfaces();
  
        _SystemInterfaces = tmp;
        OnPropertyChanged("SystemInterfaces");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Collection of identifiers of system interface(s) used by the network.
    /// A "system interface" is the system service through which network
    /// traffic passes into and out of the device -- e.g. a socket. The
    /// identifier format is system and network dependent; for OCA purposes,
    /// it is maintained as a variable-length blob which the protocol does not
    /// inspect.
    public OcaNetworkSystemInterfaceID[] SystemInterfaces {
      get {
        return _SystemInterfaces;
      }
      set {
        SetSystemInterfaces(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
  
  
    public OcaStreamNetwork(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Gets the network's link type (wired Ethernet, USB, etc.). Return
    /// status indicates whether the operation was successful.
    public async Task<OcaNetworkLinkType> GetLinkType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkLinkType Type;
      OCP1.DecoderEnum8<OcaNetworkLinkType>(response.parameters.data, 0, out Type);
      return Type;
    }
    
    /// Gets the network's IDAdvertised. Return status indicates whether the
    /// operation was successful.
    public async Task<System.Byte[]> GetIDAdvertised()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte[] Name;
      OCP1.DecodeBlob(response.parameters.data, 0, out Name);
      return Name;
    }
    
    /// Sets the network's IDAdvertised. Return status indicates whether the
    /// operation was successful.
    public async Task SetIDAdvertised(System.Byte[] Name)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(Name);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, Name);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the network's ControlProtocol property. Return status indicates
    /// whether the operation was successful.
    public async Task<OcaNetworkControlProtocol> GetControlProtocol()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkControlProtocol Protocol;
      OCP1.DecoderEnum8<OcaNetworkControlProtocol>(response.parameters.data, 0, out Protocol);
      return Protocol;
    }
    
    /// Gets the network's MediaProtocol property. Return status indicates
    /// whether the operation was successful.
    public async Task<OcaNetworkMediaProtocol> GetMediaProtocol()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkMediaProtocol Protocol;
      OCP1.DecoderEnum8<OcaNetworkMediaProtocol>(response.parameters.data, 0, out Protocol);
      return Protocol;
    }
    
    /// Retrieves the network's status. Return status indicates whether the
    /// status was successfully retrieved.
    public async Task<OcaNetworkStatus> GetStatus()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkStatus Status;
      OCP1.DecoderEnum8<OcaNetworkStatus>(response.parameters.data, 0, out Status);
      return Status;
    }
    
    /// Retrieves network error statistics counter values. Return status
    /// indicates whether the values were successfully retrieved.
    public async Task<OcaNetworkStatistics> GetStatistics()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkStatistics Status;
      OcaNetworkStatistics.OCP1Decode(response.parameters.data, 0, out Status);
      return Status;
    }
    
    /// Resets network error statistics counters. Return status indicates
    /// whether the counters were successfully reset.
    public async Task ResetStatistics()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of system interface IDs that this network is using.
    /// Return status indicates success of the operation.
    public async Task<OcaNetworkSystemInterfaceID[]> GetSystemInterfaces()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkSystemInterfaceID[] Interfaces;
      OCP1.DecoderArray<OcaNetworkSystemInterfaceID>(OcaNetworkSystemInterfaceID.OCP1Decode)(response.parameters.data, 0, out Interfaces);
      return Interfaces;
    }
    
    /// Sets the list of system interface IDs that this network will use.
    /// Return status indicates success of the operation. This method is not
    /// implemented by all network implementations.
    public async Task SetSystemInterfaces(OcaNetworkSystemInterfaceID[] Interfaces)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthArray<OcaNetworkSystemInterfaceID>(OCP1.EncodedLengthClass<OcaNetworkSystemInterfaceID>())(Interfaces);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<OcaNetworkSystemInterfaceID>(OCP1.EncodeClass<OcaNetworkSystemInterfaceID>())(buffer, pos, Interfaces);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of object numbers of Source OcaStreamConnector objects
    /// owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaStreamConnector
    /// objects' Owner properties are updated, or when OcaStreamConnector
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task<System.UInt32[]> GetStreamConnectorsSource()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] StreamConnectors;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out StreamConnectors);
      return StreamConnectors;
    }
    
    /// Sets the list of object numbers of Source OcaStreamConnector objects
    /// owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaStreamConnector
    /// objects' Owner properties are updated, or when OcaStreamConnector
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task SetStreamConnectorsSource(System.UInt32[] StreamConnectors)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)StreamConnectors.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.UInt32>(OCP1.EncodeUInt32)(buffer, pos, StreamConnectors);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 12), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of object numbers of Sink OcaStreamConnector objects
    /// owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaStreamConnector
    /// objects' Owner properties are updated, or when OcaStreamConnector
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task<System.UInt32[]> GetStreamConnectorsSink()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 13), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] StreamConnectors;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out StreamConnectors);
      return StreamConnectors;
    }
    
    /// Sets the list of object numbers of Sink OcaStreamConnector objects
    /// owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaStreamConnector
    /// objects' Owner properties are updated, or when OcaStreamConnector
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task SetStreamConnectorsSink(System.UInt32[] StreamConnectors)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)StreamConnectors.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.UInt32>(OCP1.EncodeUInt32)(buffer, pos, StreamConnectors);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 14), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of object numbers of Source OcaNetworkSignalChannel
    /// objects owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaNetworkSignalChannel
    /// objects' Owner properties are updated, or when OcaNetworkSignalChannel
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task<System.UInt32[]> GetSignalChannelsSource()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 15), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] SignalChannels;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out SignalChannels);
      return SignalChannels;
    }
    
    /// Sets the list of object numbers of Source OcaNetworkSignalChannel
    /// objects owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaNetworkSignalChannel
    /// objects' Owner properties are updated, or when OcaNetworkSignalChannel
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task SetSignalChannelsSource(System.UInt32[] SignalChannels)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)SignalChannels.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.UInt32>(OCP1.EncodeUInt32)(buffer, pos, SignalChannels);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 16), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the list of object numbers of Sink OcaNetworkSignalChannel
    /// objects owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaNetworkSignalChannel
    /// objects' Owner properties are updated, or when OcaNetworkSignalChannel
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task<System.UInt32[]> GetSignalChannelsSink()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 17), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32[] SignalChannels;
      OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(response.parameters.data, 0, out SignalChannels);
      return SignalChannels;
    }
    
    /// Sets the list of object numbers of Sink OcaNetworkSignalChannel
    /// objects owned by this network. Return status indicates success of the
    /// operation. If the value of the network's MediaProtocol property is
    /// NONE, this method will return the status value InvalidRequest. Members
    /// are added to and deleted from this list when OcaNetworkSignalChannel
    /// objects' Owner properties are updated, or when OcaNetworkSignalChannel
    /// objects are deleted. For reconfigurable devices, such changes may be
    /// initiated by controllers during device operation.
    public async Task SetSignalChannelsSink(System.UInt32[] SignalChannels)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)SignalChannels.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.UInt32>(OCP1.EncodeUInt32)(buffer, pos, SignalChannels);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 18), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Start up this network.
    public async Task Startup()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 19), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Shut down this network.
    public async Task Shutdown()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 20), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 3)
        return "ControlProtocol";
      if (id.PropertyIndex == 2)
        return "IDAdvertised";
      if (id.PropertyIndex == 1)
        return "LinkType";
      if (id.PropertyIndex == 4)
        return "MediaProtocol";
      if (id.PropertyIndex == 10)
        return "SignalChannelsSink";
      if (id.PropertyIndex == 9)
        return "SignalChannelsSource";
      if (id.PropertyIndex == 11)
        return "Statistics";
      if (id.PropertyIndex == 5)
        return "Status";
      if (id.PropertyIndex == 8)
        return "StreamConnectorsSink";
      if (id.PropertyIndex == 7)
        return "StreamConnectorsSource";
      if (id.PropertyIndex == 6)
        return "SystemInterfaces";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
      if (ID.DefLevel > 3) return;
      if (ID.DefLevel < 3)
      {
        base.SynchronizeAllPropertiesHandler(ID, data, type);
        return;
      }
  
      ushort index = ID.PropertyIndex;
  
      if (index == 3) {
        OcaNetworkControlProtocol tmp;
        OCP1.DecoderEnum8<OcaNetworkControlProtocol>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _ControlProtocol = tmp;
          OnPropertyChanged("ControlProtocol");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 2) {
        System.Byte[] tmp;
        OCP1.DecodeBlob(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _IDAdvertised = tmp;
          OnPropertyChanged("IDAdvertised");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 1) {
        OcaNetworkLinkType tmp;
        OCP1.DecoderEnum8<OcaNetworkLinkType>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _LinkType = tmp;
          OnPropertyChanged("LinkType");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        OcaNetworkMediaProtocol tmp;
        OCP1.DecoderEnum8<OcaNetworkMediaProtocol>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _MediaProtocol = tmp;
          OnPropertyChanged("MediaProtocol");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 10) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SignalChannelsSink = tmp;
          OnPropertyChanged("SignalChannelsSink");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 9) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SignalChannelsSource = tmp;
          OnPropertyChanged("SignalChannelsSource");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 11) {
        OcaNetworkStatistics tmp;
        OcaNetworkStatistics.OCP1Decode(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Statistics = tmp;
          OnPropertyChanged("Statistics");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        OcaNetworkStatus tmp;
        OCP1.DecoderEnum8<OcaNetworkStatus>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Status = tmp;
          OnPropertyChanged("Status");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 8) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _StreamConnectorsSink = tmp;
          OnPropertyChanged("StreamConnectorsSink");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 7) {
        System.UInt32[] tmp;
        OCP1.DecoderArray<System.UInt32>(OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _StreamConnectorsSource = tmp;
          OnPropertyChanged("StreamConnectorsSource");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        OcaNetworkSystemInterfaceID[] tmp;
        OCP1.DecoderArray<OcaNetworkSystemInterfaceID>(OcaNetworkSystemInterfaceID.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SystemInterfaces = tmp;
          OnPropertyChanged("SystemInterfaces");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchControlProtocol());
      ret.Add(FetchIDAdvertised());
      ret.Add(FetchLinkType());
      ret.Add(FetchMediaProtocol());
      ret.Add(FetchSignalChannelsSink());
      ret.Add(FetchSignalChannelsSource());
      ret.Add(FetchStatistics());
      ret.Add(FetchStatus());
      ret.Add(FetchStreamConnectorsSink());
      ret.Add(FetchStreamConnectorsSource());
      ret.Add(FetchSystemInterfaces());
  
      return ret;
    }
  
  }
  
  /// DEPRECATED CLASS Replaced by the
  /// <see cref="DeusO.AES70.OcaMediaSinkConnector" /> and
  /// <see cref="DeusO.AES70.OcaMediaSourceConnector" /> datatypes in
  /// version 3 of Connection Management (CM3) Agent class for objects
  /// ("connectors") that allow connection of streams to the device. Streams
  /// may be single channels or multichannel groups. A connector is either a
  /// source or a sink.  Sources are sometimes called "talkers". Sinks are
  /// sometimes called "listeners". Each connector links to zero or more
  /// <see cref="DeusO.AES70.OcaStream" /> data objects. Each
  /// <see cref="DeusO.AES70.OcaStream" /> object represents a signal flow
  /// to or from a local connector to a remote connector. The remote
  /// connector is usually, but not necessarily, in a different node. Each
  /// connector collects zero or more signal channels. A signal channel is
  /// an instance of OcaNetworkSignalChannel. Each signal channel exposes
  /// one media channel of the stream to the interior of the device. A
  /// signal channel therefore is a Worker that contains exactly one
  /// <see cref="DeusO.AES70.OcaPort" /> data object. Each
  /// OcaStreamConnector object belongs to a particular instance of
  /// OcaStreamNetwork or a subclass of OcaStreamNetwork . Each
  /// OcaStreamConnector is linked to its network through the Owner
  /// property.  When a controller creates an OcaStreamConnector object
  /// dynamically, the controller must store the Object Number of the
  /// corresponding OcaStreamNetwork object in the Owner property.  Upon
  /// receiving the Owner property change, the OcaStreamConnector object
  /// must register itself with the given stream network object via some
  /// internal means.  This class may be subclassed to support various
  /// network types.  
  public class OcaStreamConnector : OcaAgent
  {
    /// ID of this class
    public static readonly new System.UInt16[] ClassID = { 1, 2, 11 };
  
    /// Version number of this class
    public static readonly new System.UInt16 ClassVersion = 2;
  
    private System.Byte[] _IDAdvertised;
  
    public async Task FetchIDAdvertised() {
      try {
        var tmp = await GetIDAdvertised();
  
        _IDAdvertised = tmp;
        OnPropertyChanged("IDAdvertised");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Character name or binary identifier of this connector. This ID is
    /// advertised on the network to be found by other devices' discovery
    /// processes.
    public System.Byte[] IDAdvertised {
      get {
        return _IDAdvertised;
      }
      set {
        SetIDAdvertised(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private System.UInt32? _OwnerNetwork;
  
    public async Task FetchOwnerNetwork() {
      try {
        var tmp = await GetOwnerNetwork();
  
        _OwnerNetwork = tmp;
        OnPropertyChanged("OwnerNetwork");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Object number of stream network object (OcaStreamNetwork or one of its
    /// subclasses) to which this connector belongs. In reconfigurable
    /// devices, a controller that creates an OcaStreamConnector object must
    /// store the appropriate stream network object number into this property.
    /// It is assumed that, upon receiving a value into its Owner property,
    /// the terminus object will by internal means register itself with the
    /// identified stream network.
    public System.UInt32? OwnerNetwork {
      get {
        return _OwnerNetwork;
      }
      set {
        if (!value.HasValue)
          throw new ArgumentException("Argument cannot be null.");
        SetOwnerNetwork(value.Value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private Dictionary<System.UInt16, System.UInt32> _Pins;
  
    public async Task FetchPins() {
      try {
        var tmp = await GetPins();
  
        _Pins = tmp;
        OnPropertyChanged("Pins");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The map of connector pin indexes to
    /// OcaNetworkSignalChannel[Source|Sink] objects collected by this
    /// connector. The pin indexes are fixed indexes 1 to n, where n is the
    /// number of channels the connector accommodates (determined when the
    /// connector is created). If a certain pin in the connector is currently
    /// not attached the <see cref="DeusO.AES70.OcaONo" /> of that index is 0.
    public Dictionary<System.UInt16, System.UInt32> Pins {
      get {
        return _Pins;
      }
    }
  
    private OcaNetworkMediaSourceOrSink _SourceOrSink;
  
    public async Task FetchSourceOrSink() {
      try {
        var tmp = await GetSourceOrSink();
  
        _SourceOrSink = tmp;
        OnPropertyChanged("SourceOrSink");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Specifies whether this connector is for output (source) or input
    /// (sink) signal channels.
    public OcaNetworkMediaSourceOrSink SourceOrSink {
      get {
        return _SourceOrSink;
      }
      set {
        SetSourceOrSink(value)
          .ContinueWith(
            t => OnAsyncError(t.Exception),
            TaskContinuationOptions.OnlyOnFaulted);
      }
    }
  
    private OcaStreamConnectorStatus _Status;
  
    public async Task FetchStatus() {
      try {
        var tmp = await GetStatus();
  
        _Status = tmp;
        OnPropertyChanged("Status");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// Status of this terminus.
    public OcaStreamConnectorStatus Status {
      get {
        return _Status;
      }
    }
  
    private Dictionary<System.UInt16, OcaStream> _Streams;
  
    public async Task FetchStreams() {
      try {
        var tmp = await GetStreams();
  
        _Streams = tmp;
        OnPropertyChanged("Streams");
      } catch (CommandError e) {
        if (e.Status == OcaStatus.NotImplemented) {
          return;
        }
        throw;
      }
    }
  
    /// The list of <see cref="DeusO.AES70.OcaStream" /> data objects
    /// contained in (i.e. connected to) this connector.
    public Dictionary<System.UInt16, OcaStream> Streams {
      get {
        return _Streams;
      }
    }
  
  
  
    public OcaStreamConnector(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// Connects a stream to this connector. Return status indicates success
    /// of operation.
    public async Task<System.UInt16> ConnectStream(OcaStream Stream)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += Stream.OCP1EncodedLength();
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeClass<OcaStream>()(buffer, pos, Stream);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 7), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt16 Index;
      OCP1.DecodeUInt16(response.parameters.data, 0, out Index);
      return Index;
    }
    
    /// Disconnects a stream from this connector. Return status indicates
    /// success of operation.
    public async Task DisconnectStream(System.UInt16 StreamID)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt16(buffer, pos, StreamID);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 8), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Gets the value of the IDAdvertised property. Return status indicates
    /// success of operation.
    public async Task<System.Byte[]> GetIDAdvertised()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 3), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.Byte[] IDAdvertised;
      OCP1.DecodeBlob(response.parameters.data, 0, out IDAdvertised);
      return IDAdvertised;
    }
    
    /// Gets the object number of the OcaStreamNetwork object to which this
    /// connector belongs. Return status indicates success of operation.
    public async Task<System.UInt32> GetOwnerNetwork()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 1), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      System.UInt32 Network;
      OCP1.DecodeUInt32(response.parameters.data, 0, out Network);
      return Network;
    }
    
    /// Gets the list of object numbers of OcaNetworkSignalChannel objects
    /// connected to this connector. Return status indicates success of
    /// operation.
    public async Task<Dictionary<System.UInt16, System.UInt32>> GetPins()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 10), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, System.UInt32> Pins;
      OCP1.DecoderMap<System.UInt16, System.UInt32>(OCP1.DecodeUInt16, OCP1.DecodeUInt32)(response.parameters.data, 0, out Pins);
      return Pins;
    }
    
    /// Gets the value of the SourceOrSink property. Return status indicates
    /// success of operation.
    public async Task<OcaNetworkMediaSourceOrSink> GetSourceOrSink()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaNetworkMediaSourceOrSink SourceOrSink;
      OCP1.DecoderEnum8<OcaNetworkMediaSourceOrSink>(response.parameters.data, 0, out SourceOrSink);
      return SourceOrSink;
    }
    
    /// Gets the value of the Status property. Return status indicates success
    /// of operation.
    public async Task<OcaStreamConnectorStatus> GetStatus()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 11), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      OcaStreamConnectorStatus Status;
      OCP1.DecoderEnum8<OcaStreamConnectorStatus>(response.parameters.data, 0, out Status);
      return Status;
    }
    
    /// Gets the map of <see cref="DeusO.AES70.OcaStream" /> items connected
    /// to this connector. Return status indicates success of operation.
    public async Task<Dictionary<System.UInt16, OcaStream>> GetStreams()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 9), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      Dictionary<System.UInt16, OcaStream> Streams;
      OCP1.DecoderMap<System.UInt16, OcaStream>(OCP1.DecodeUInt16, OcaStream.OCP1Decode)(response.parameters.data, 0, out Streams);
      return Streams;
    }
    
    /// Sets the value of the IDAdvertised property. Return status indicates
    /// success of operation.
    public async Task SetIDAdvertised(System.Byte[] IDAdvertised)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += OCP1.EncodedLengthBlob(IDAdvertised);
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeBlob(buffer, pos, IDAdvertised);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 4), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the object number of the OcaStreamNetwork object to which this
    /// connector belongs. Return status indicates success of operation. Only
    /// implemented for reconfigurable devices.
    public async Task SetOwnerNetwork(System.UInt32 Network)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncodeUInt32(buffer, pos, Network);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 2), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
    /// Sets the value of the SourceOrSink property. Return status indicates
    /// success of operation. Only implemented for reconfigurable devices.
    /// Note that this method can only be called when the SignalChannels
    /// property is empty, i.e. does not contain any actual channels.
    public async Task SetSourceOrSink(OcaNetworkMediaSourceOrSink SourceOrSink)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 1;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderEnum8<OcaNetworkMediaSourceOrSink>(buffer, pos, SourceOrSink);
      
        p = new Parameters(1, buffer);
      }
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(3, 6), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
    }
    
  
    public override string GetOcaPropertyName(OcaPropertyID id) {
      if (id.DefLevel > 3) return null;
      if (id.DefLevel < 3) return base.GetOcaPropertyName(id);
  
      if (id.PropertyIndex == 2)
        return "IDAdvertised";
      if (id.PropertyIndex == 1)
        return "OwnerNetwork";
      if (id.PropertyIndex == 5)
        return "Pins";
      if (id.PropertyIndex == 3)
        return "SourceOrSink";
      if (id.PropertyIndex == 6)
        return "Status";
      if (id.PropertyIndex == 4)
        return "Streams";
  
      return null;
    }
  
    public override void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {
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
          _IDAdvertised = tmp;
          OnPropertyChanged("IDAdvertised");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 1) {
        System.UInt32 tmp;
        OCP1.DecodeUInt32(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _OwnerNetwork = tmp;
          OnPropertyChanged("OwnerNetwork");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 5) {
        Dictionary<System.UInt16, System.UInt32> tmp;
        OCP1.DecoderMap<System.UInt16, System.UInt32>(OCP1.DecodeUInt16, OCP1.DecodeUInt32)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Pins = tmp;
          OnPropertyChanged("Pins");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 3) {
        OcaNetworkMediaSourceOrSink tmp;
        OCP1.DecoderEnum8<OcaNetworkMediaSourceOrSink>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _SourceOrSink = tmp;
          OnPropertyChanged("SourceOrSink");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 6) {
        OcaStreamConnectorStatus tmp;
        OCP1.DecoderEnum8<OcaStreamConnectorStatus>(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Status = tmp;
          OnPropertyChanged("Status");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
      if (index == 4) {
        Dictionary<System.UInt16, OcaStream> tmp;
        OCP1.DecoderMap<System.UInt16, OcaStream>(OCP1.DecodeUInt16, OcaStream.OCP1Decode)(data, 0, out tmp);
        if (type == OcaPropertyChangeType.CurrentChanged)
        {
          _Streams = tmp;
          OnPropertyChanged("Streams");
        }
        else
        {
          /// Warning
        }
  
        return;
      }
  
    }
  
    public override List<Task> FetchAllProperties() {
      List<Task> ret = base.FetchAllProperties();
  
      ret.Add(FetchIDAdvertised());
      ret.Add(FetchOwnerNetwork());
      ret.Add(FetchPins());
      ret.Add(FetchSourceOrSink());
      ret.Add(FetchStatus());
      ret.Add(FetchStreams());
  
      return ret;
    }
  
  }
  
  public class OCC {
    public static ObjectBase CreateObject(ushort[] ClassID, Device device, uint ObjectNumber) {
      int length = ClassID.Length;
      switch ((int)ClassID[0]) {
        case 1:
          if (length == 1)
            return new OcaRoot(device, ObjectNumber);
          switch ((int)ClassID[1]) {
            case 1:
              if (length == 2)
                return new OcaWorker(device, ObjectNumber);
              switch ((int)ClassID[2]) {
                case 1:
                  if (length == 3)
                    return new OcaActuator(device, ObjectNumber);
                  switch ((int)ClassID[3]) {
                    case 1:
                      if (length == 4)
                        return new OcaBasicActuator(device, ObjectNumber);
                      switch ((int)ClassID[4]) {
                        case 1:
                          if (length == 5)
                            return new OcaBooleanActuator(device, ObjectNumber);
                          break;
                        case 2:
                          if (length == 5)
                            return new OcaInt8Actuator(device, ObjectNumber);
                          break;
                        case 3:
                          if (length == 5)
                            return new OcaInt16Actuator(device, ObjectNumber);
                          break;
                        case 4:
                          if (length == 5)
                            return new OcaInt32Actuator(device, ObjectNumber);
                          break;
                        case 5:
                          if (length == 5)
                            return new OcaInt64Actuator(device, ObjectNumber);
                          break;
                        case 6:
                          if (length == 5)
                            return new OcaUint8Actuator(device, ObjectNumber);
                          break;
                        case 7:
                          if (length == 5)
                            return new OcaUint16Actuator(device, ObjectNumber);
                          break;
                        case 8:
                          if (length == 5)
                            return new OcaUint32Actuator(device, ObjectNumber);
                          break;
                        case 9:
                          if (length == 5)
                            return new OcaUint64Actuator(device, ObjectNumber);
                          break;
                        case 10:
                          if (length == 5)
                            return new OcaFloat32Actuator(device, ObjectNumber);
                          break;
                        case 11:
                          if (length == 5)
                            return new OcaFloat64Actuator(device, ObjectNumber);
                          break;
                        case 12:
                          if (length == 5)
                            return new OcaStringActuator(device, ObjectNumber);
                          break;
                        case 13:
                          if (length == 5)
                            return new OcaBitstringActuator(device, ObjectNumber);
                          break;
                      }
                      break;
                    case 2:
                      if (length == 4)
                        return new OcaMute(device, ObjectNumber);
                      break;
                    case 3:
                      if (length == 4)
                        return new OcaPolarity(device, ObjectNumber);
                      break;
                    case 4:
                      if (length == 4)
                        return new OcaSwitch(device, ObjectNumber);
                      break;
                    case 5:
                      if (length == 4)
                        return new OcaGain(device, ObjectNumber);
                      break;
                    case 6:
                      if (length == 4)
                        return new OcaPanBalance(device, ObjectNumber);
                      break;
                    case 7:
                      if (length == 4)
                        return new OcaDelay(device, ObjectNumber);
                      switch ((int)ClassID[4]) {
                        case 1:
                          if (length == 5)
                            return new OcaDelayExtended(device, ObjectNumber);
                          break;
                      }
                      break;
                    case 8:
                      if (length == 4)
                        return new OcaFrequencyActuator(device, ObjectNumber);
                      break;
                    case 9:
                      if (length == 4)
                        return new OcaFilterClassical(device, ObjectNumber);
                      break;
                    case 10:
                      if (length == 4)
                        return new OcaFilterParametric(device, ObjectNumber);
                      break;
                    case 11:
                      if (length == 4)
                        return new OcaFilterPolynomial(device, ObjectNumber);
                      break;
                    case 12:
                      if (length == 4)
                        return new OcaFilterFIR(device, ObjectNumber);
                      break;
                    case 13:
                      if (length == 4)
                        return new OcaFilterArbitraryCurve(device, ObjectNumber);
                      break;
                    case 14:
                      if (length == 4)
                        return new OcaDynamics(device, ObjectNumber);
                      break;
                    case 15:
                      if (length == 4)
                        return new OcaDynamicsDetector(device, ObjectNumber);
                      break;
                    case 16:
                      if (length == 4)
                        return new OcaDynamicsCurve(device, ObjectNumber);
                      break;
                    case 17:
                      if (length == 4)
                        return new OcaSignalGenerator(device, ObjectNumber);
                      break;
                    case 18:
                      if (length == 4)
                        return new OcaSignalInput(device, ObjectNumber);
                      break;
                    case 19:
                      if (length == 4)
                        return new OcaSignalOutput(device, ObjectNumber);
                      break;
                    case 20:
                      if (length == 4)
                        return new OcaTemperatureActuator(device, ObjectNumber);
                      break;
                    case 21:
                      if (length == 4)
                        return new OcaIdentificationActuator(device, ObjectNumber);
                      break;
                    case 22:
                      if (length == 4)
                        return new OcaSummingPoint(device, ObjectNumber);
                      break;
                  }
                  break;
                case 2:
                  if (length == 3)
                    return new OcaSensor(device, ObjectNumber);
                  switch ((int)ClassID[3]) {
                    case 1:
                      if (length == 4)
                        return new OcaBasicSensor(device, ObjectNumber);
                      switch ((int)ClassID[4]) {
                        case 1:
                          if (length == 5)
                            return new OcaBooleanSensor(device, ObjectNumber);
                          break;
                        case 2:
                          if (length == 5)
                            return new OcaInt8Sensor(device, ObjectNumber);
                          break;
                        case 3:
                          if (length == 5)
                            return new OcaInt16Sensor(device, ObjectNumber);
                          break;
                        case 4:
                          if (length == 5)
                            return new OcaInt32Sensor(device, ObjectNumber);
                          break;
                        case 5:
                          if (length == 5)
                            return new OcaInt64Sensor(device, ObjectNumber);
                          break;
                        case 6:
                          if (length == 5)
                            return new OcaUint8Sensor(device, ObjectNumber);
                          break;
                        case 7:
                          if (length == 5)
                            return new OcaUint16Sensor(device, ObjectNumber);
                          break;
                        case 8:
                          if (length == 5)
                            return new OcaUint32Sensor(device, ObjectNumber);
                          break;
                        case 9:
                          if (length == 5)
                            return new OcaUint64Sensor(device, ObjectNumber);
                          break;
                        case 10:
                          if (length == 5)
                            return new OcaFloat32Sensor(device, ObjectNumber);
                          break;
                        case 11:
                          if (length == 5)
                            return new OcaFloat64Sensor(device, ObjectNumber);
                          break;
                        case 12:
                          if (length == 5)
                            return new OcaStringSensor(device, ObjectNumber);
                          break;
                        case 13:
                          if (length == 5)
                            return new OcaBitstringSensor(device, ObjectNumber);
                          break;
                      }
                      break;
                    case 2:
                      if (length == 4)
                        return new OcaLevelSensor(device, ObjectNumber);
                      switch ((int)ClassID[4]) {
                        case 1:
                          if (length == 5)
                            return new OcaAudioLevelSensor(device, ObjectNumber);
                          break;
                      }
                      break;
                    case 3:
                      if (length == 4)
                        return new OcaTimeIntervalSensor(device, ObjectNumber);
                      break;
                    case 4:
                      if (length == 4)
                        return new OcaFrequencySensor(device, ObjectNumber);
                      break;
                    case 5:
                      if (length == 4)
                        return new OcaTemperatureSensor(device, ObjectNumber);
                      break;
                    case 6:
                      if (length == 4)
                        return new OcaIdentificationSensor(device, ObjectNumber);
                      break;
                    case 7:
                      if (length == 4)
                        return new OcaVoltageSensor(device, ObjectNumber);
                      break;
                    case 8:
                      if (length == 4)
                        return new OcaCurrentSensor(device, ObjectNumber);
                      break;
                    case 10:
                      if (length == 4)
                        return new OcaImpedanceSensor(device, ObjectNumber);
                      break;
                  }
                  break;
                case 3:
                  if (length == 3)
                    return new OcaBlock(device, ObjectNumber);
                  break;
                case 4:
                  if (length == 3)
                    return new OcaBlockFactory(device, ObjectNumber);
                  break;
                case 5:
                  if (length == 3)
                    return new OcaMatrix(device, ObjectNumber);
                  break;
                case 6:
                  if (length == 3)
                    return new OcaNetworkSignalChannel(device, ObjectNumber);
                  break;
              }
              break;
            case 2:
              if (length == 2)
                return new OcaAgent(device, ObjectNumber);
              switch ((int)ClassID[2]) {
                case 1:
                  if (length == 3)
                    return new OcaNetwork(device, ObjectNumber);
                  break;
                case 2:
                  if (length == 3)
                    return new OcaGrouper(device, ObjectNumber);
                  break;
                case 3:
                  if (length == 3)
                    return new OcaRamper(device, ObjectNumber);
                  break;
                case 4:
                  if (length == 3)
                    return new OcaNumericObserver(device, ObjectNumber);
                  break;
                case 5:
                  if (length == 3)
                    return new OcaLibrary(device, ObjectNumber);
                  break;
                case 6:
                  if (length == 3)
                    return new OcaMediaClock(device, ObjectNumber);
                  break;
                case 7:
                  if (length == 3)
                    return new OcaPowerSupply(device, ObjectNumber);
                  break;
                case 8:
                  if (length == 3)
                    return new OcaEventHandler(device, ObjectNumber);
                  break;
                case 9:
                  if (length == 3)
                    return new OcaNumericObserverList(device, ObjectNumber);
                  break;
                case 10:
                  if (length == 3)
                    return new OcaStreamNetwork(device, ObjectNumber);
                  break;
                case 11:
                  if (length == 3)
                    return new OcaStreamConnector(device, ObjectNumber);
                  break;
                case 12:
                  if (length == 3)
                    return new OcaTask(device, ObjectNumber);
                  switch ((int)ClassID[3]) {
                    case 1:
                      if (length == 4)
                        return new OcaRamperTask(device, ObjectNumber);
                      break;
                  }
                  break;
                case 13:
                  if (length == 3)
                    return new OcaTaskFactory(device, ObjectNumber);
                  break;
                case 14:
                  if (length == 3)
                    return new OcaTaskGroup(device, ObjectNumber);
                  break;
                case 15:
                  if (length == 3)
                    return new OcaMediaClock3(device, ObjectNumber);
                  break;
                case 16:
                  if (length == 3)
                    return new OcaTimeSource(device, ObjectNumber);
                  break;
                case 17:
                  if (length == 3)
                    return new OcaPhysicalPosition(device, ObjectNumber);
                  break;
              }
              break;
            case 3:
              if (length == 2)
                return new OcaManager(device, ObjectNumber);
              switch ((int)ClassID[2]) {
                case 1:
                  if (length == 3)
                    return new OcaDeviceManager(device, ObjectNumber);
                  break;
                case 2:
                  if (length == 3)
                    return new OcaSecurityManager(device, ObjectNumber);
                  break;
                case 3:
                  if (length == 3)
                    return new OcaFirmwareManager(device, ObjectNumber);
                  break;
                case 4:
                  if (length == 3)
                    return new OcaSubscriptionManager(device, ObjectNumber);
                  break;
                case 5:
                  if (length == 3)
                    return new OcaPowerManager(device, ObjectNumber);
                  break;
                case 6:
                  if (length == 3)
                    return new OcaNetworkManager(device, ObjectNumber);
                  break;
                case 7:
                  if (length == 3)
                    return new OcaMediaClockManager(device, ObjectNumber);
                  break;
                case 8:
                  if (length == 3)
                    return new OcaLibraryManager(device, ObjectNumber);
                  break;
                case 9:
                  if (length == 3)
                    return new OcaAudioProcessingManager(device, ObjectNumber);
                  break;
                case 10:
                  if (length == 3)
                    return new OcaDeviceTimeManager(device, ObjectNumber);
                  break;
                case 11:
                  if (length == 3)
                    return new OcaTaskManager(device, ObjectNumber);
                  break;
                case 12:
                  if (length == 3)
                    return new OcaCodingManager(device, ObjectNumber);
                  break;
                case 13:
                  if (length == 3)
                    return new OcaDiagnosticManager(device, ObjectNumber);
                  break;
              }
              break;
            case 4:
              if (length == 2)
                return new OcaApplicationNetwork(device, ObjectNumber);
              switch ((int)ClassID[2]) {
                case 1:
                  if (length == 3)
                    return new OcaControlNetwork(device, ObjectNumber);
                  break;
                case 2:
                  if (length == 3)
                    return new OcaMediaTransportNetwork(device, ObjectNumber);
                  break;
              }
              break;
          }
          break;
      }
      return null;
    }
  }
}