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
  public class ObjectBase {
    public uint ObjectNumber;
    public Device device;
  
    public ObjectBase(Device device, uint ObjectNumber) {
      this.device = device;
      this.ObjectNumber = ObjectNumber;
    }
  
    public virtual string GetOcaPropertyName(OcaPropertyID id) {
      return null;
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
    // hello
    public event PropertyChangedEventHandler PropertyChanged;
    private void OnPropertyChanged(string propertyName = null) {
      PropertyChangedEventHandler handler = PropertyChanged;
      if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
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
    
        System.String[] NamePath;
        System.UInt32[] ONoPath;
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
    
        System.UInt16 position;
        System.UInt16 minPosition;
        System.UInt16 maxPosition;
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
    
        System.Single Gain;
        System.Single minGain;
        System.Single maxGain;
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
    
        System.Single Position;
        System.Single minPosition;
        System.Single maxPosition;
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
    
        System.Single Gain;
        System.Single minGain;
        System.Single maxGain;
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
    
        System.Single Time;
        System.Single minTime;
        System.Single maxTime;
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
    
        OcaDelayValue Value;
        OcaDelayValue minValue;
        OcaDelayValue maxValue;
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
    
        System.Single Frequency;
        System.Single minFrequency;
        System.Single maxFrequency;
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
    
        System.Single Frequency;
        System.Single minFrequency;
        System.Single maxFrequency;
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
    
        System.UInt16 Order;
        System.UInt16 minOrder;
        System.UInt16 maxOrder;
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
    
        System.Single Parameter;
        System.Single minParameter;
        System.Single maxParameter;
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
    
        System.Single Frequency;
        System.Single minFrequency;
        System.Single maxFrequency;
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
    
        System.Single Width;
        System.Single minWidth;
        System.Single maxWidth;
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
    
        System.Single gain;
        System.Single minGain;
        System.Single maxGain;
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
    
        System.Single shape;
        System.Single minShape;
        System.Single maxShape;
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
    
        System.Single[] A;
        System.Single[] B;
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
    
        System.Single Rate;
        System.Single minRate;
        System.Single maxRate;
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
    
        System.UInt32 Length;
        System.UInt32 minLength;
        System.UInt32 maxLength;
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
    
        System.Single Rate;
        System.Single minRate;
        System.Single maxRate;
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
    public async Task SetTransferFunction(System.Single[] Frequency, System.Single[] Amplitude, System.Single[] Phase)
    {
      Parameters p;
      {
        uint bytes = 0;
    
        bytes += 2 + (uint)Frequency.Length * 4;
        bytes += 2 + (uint)Amplitude.Length * 4;
        bytes += 2 + (uint)Phase.Length * 4;
    
        byte[] buffer = new byte[bytes];
        uint pos = 0;
    
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, Frequency);
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, Amplitude);
        pos = OCP1.EncoderArray<System.Single>(OCP1.EncodeSingle)(buffer, pos, Phase);
      
        p = new Parameters(3, buffer);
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
    
        System.Single Rate;
        System.Single minRate;
        System.Single maxRate;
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
    
        System.Single Ratio;
        System.Single minRatio;
        System.Single maxRatio;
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
    
        OcaDBr Threshold;
        System.Single minThreshold;
        System.Single maxThreshold;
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
    
        System.Single Time;
        System.Single minTime;
        System.Single maxTime;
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
    
        System.Single Time;
        System.Single minTime;
        System.Single maxTime;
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
    
        System.Single Time;
        System.Single minTime;
        System.Single maxTime;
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
    
        System.Single Limit;
        System.Single minLimit;
        System.Single maxLimit;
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
    
        System.Single Limit;
        System.Single minLimit;
        System.Single maxLimit;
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
    
        System.Single Parameter;
        System.Single minParameter;
        System.Single maxParameter;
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
    
        System.Single Slope;
        System.Single minSlope;
        System.Single maxSlope;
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
    
        System.Single Time;
        System.Single minTime;
        System.Single maxTime;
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
    public async Task<Arguments<System.Single, System.Single>> GetReleaseTime(System.Single Time)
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
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(4, 5), p);
    
      if (response.status != OcaStatus.OK) {
        throw new CommandError(response.status);
      }
    
      {
        p = response.parameters;
        uint pos = 0;
        byte count = p.count;
    
        System.Single minTime;
        System.Single maxTime;
        do {
          if (count > 2)
            count = 2;
    
          if (count == 0) break;
          pos = OCP1.DecodeSingle(p.data, pos, out minTime);
          if (count == 1) break;
          pos = OCP1.DecodeSingle(p.data, pos, out maxTime);
        } while (false);
    
        return new Arguments<System.Single, System.Single>(count, minTime, maxTime);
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
    
        System.Single Time;
        System.Single minTime;
        System.Single maxTime;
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
    
        System.Byte n;
        System.Byte minN;
        System.Byte maxN;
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
    public async Task<Arguments<OcaDBr, System.Single, System.Single>> GetThreshold()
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
    
        OcaDBr Threshold;
        System.Single minThreshold;
        System.Single maxThreshold;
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
    
        System.Single[] slope;
        System.Single[] minSlope;
        System.Single[] maxSlope;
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
    
        System.Single[] parameter;
        System.Single[] minParameter;
        System.Single[] maxParameter;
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
    
        System.Single gain;
        System.Single minGain;
        System.Single maxGain;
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
    
        System.Single Gain;
        System.Single minGain;
        System.Single maxGain;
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
    
        System.Single frequency;
        System.Single minFrequency;
        System.Single maxFrequency;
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
    
        System.Single frequency;
        System.Single minFrequency;
        System.Single maxFrequency;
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
    
        System.Single Level;
        System.Single minLevel;
        System.Single maxLevel;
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
    
        System.Single sweepTime;
        System.Single minSweepTime;
        System.Single maxSweepTime;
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
    
        System.Single temperature;
        System.Single minTemperature;
        System.Single maxTemperature;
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
    
        System.SByte Setting;
        System.SByte minSetting;
        System.SByte maxSetting;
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
    
        System.Int16 Setting;
        System.Int16 minSetting;
        System.Int16 maxSetting;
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
    
        System.Int32 Setting;
        System.Int32 minSetting;
        System.Int32 maxSetting;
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
    
        System.Int64 Setting;
        System.Int64 minSetting;
        System.Int64 maxSetting;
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
    
        System.Byte Setting;
        System.Byte minSetting;
        System.Byte maxSetting;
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
    
        System.UInt16 Setting;
        System.UInt16 minSetting;
        System.UInt16 maxSetting;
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
    
        System.UInt32 Setting;
        System.UInt32 minSetting;
        System.UInt32 maxSetting;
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
    
        System.UInt64 Setting;
        System.UInt64 minSetting;
        System.UInt64 maxSetting;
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
    
        System.Single Setting;
        System.Single minSetting;
        System.Single maxSetting;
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
    
        System.Double Setting;
        System.Double minSetting;
        System.Double maxSetting;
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
    
        System.Single Reading;
        System.Single minReading;
        System.Single maxReading;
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
    
        System.Single Reading;
        System.Single minReading;
        System.Single maxReading;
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
    
        System.Single Reading;
        System.Single minReading;
        System.Single maxReading;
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
    
        System.Single Reading;
        System.Single minReading;
        System.Single maxReading;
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
    
        System.Single Reading;
        System.Single minReading;
        System.Single maxReading;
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
    
        System.Single Reading;
        System.Single minReading;
        System.Single maxReading;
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
    
        OcaImpedance Reading;
        OcaImpedance minReading;
        OcaImpedance maxReading;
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
    
        System.SByte Reading;
        System.SByte minReading;
        System.SByte maxReading;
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
    
        System.Int16 Reading;
        System.Int16 minReading;
        System.Int16 maxReading;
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
    
        System.Int32 Reading;
        System.Int32 minReading;
        System.Int32 maxReading;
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
    
        System.Int64 Reading;
        System.Int64 minReading;
        System.Int64 maxReading;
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
    
        System.Byte Reading;
        System.Byte minReading;
        System.Byte maxReading;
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
    
        System.UInt16 Reading;
        System.UInt16 minReading;
        System.UInt16 maxReading;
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
    
        System.UInt32 Reading;
        System.UInt32 minReading;
        System.UInt32 maxReading;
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
    
        System.UInt64 Reading;
        System.UInt64 minReading;
        System.UInt64 maxReading;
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
    
        System.Single Reading;
        System.Single minReading;
        System.Single maxReading;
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
    
        System.Double Reading;
        System.Double minReading;
        System.Double maxReading;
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
  
  
  
    public OcaBlock(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// This method is called 'GetType' in the OCA specification
    /// but was renamed here to not collide with the GetType() method
    /// defined in object.
    public async Task<System.UInt32> GetBlockType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(0, 1), p);
    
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
    
        System.UInt16 x;
        System.UInt16 y;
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
    
        System.UInt16 xSize;
        System.UInt16 ySize;
        System.UInt16 minXSize;
        System.UInt16 maxXSize;
        System.UInt16 minYSize;
        System.UInt16 maxYSize;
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
    
        System.String[] NamePath;
        System.UInt32[] ONoPath;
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
    
        System.UInt16 Index;
        System.UInt32 ProxyONo;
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
  
  
  
    public OcaPowerSupply(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    /// This method is called 'GetType' in the OCA specification
    /// but was renamed here to not collide with the GetType() method
    /// defined in object.
    public async Task<OcaPowerSupplyType> GetPowerSupplyType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(0, 1), p);
    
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
    
        System.Single Duration;
        System.Single miinDuration;
        System.Single maxDuration;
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
  }
  
  
  /// Base class for constructors of OcaTask objects. Used by the OcaBlock
  /// method ConstructMemberUsingFactory(...) to create tasks.
  public class OcaTaskFactory : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 13 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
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
    
        System.Single Duration;
        System.Single miinDuration;
        System.Single maxDuration;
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
  }
  
  
  /// A group of tasks that may be started and stopped as a unit.
  public class OcaTaskGroup : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 14 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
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
  }
  
  
  /// A media clock, internal or external. OCA Connection Management 3
  /// (OCA-CM3) version.
  public class OcaMediaClock3 : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 15 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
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
    
        OcaMediaClockRate Rate;
        System.UInt32 TimeSourceONo;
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
  }
  
  
  /// A time source, internal or external. See RFC 7273 for a detailed
  /// discussion of time sources.
  public class OcaTimeSource : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 16 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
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
  }
  
  
  /// Physical position of device or an element of it. Three position
  /// coordinates, three rotation coordinates.
  public class OcaPhysicalPosition : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 17 };
  
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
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
    
        System.Single[] PositionAndRotation;
        System.Single[] minPositionAndRotation;
        System.Single[] maxPositionAndRotation;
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
  }
  
  
  /// Abstract base class from which the application network classes
  /// inherit.
  public class OcaApplicationNetwork : OcaRoot
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 4 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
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
    
        System.String[] NamePath;
        System.UInt32[] ONoPath;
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
  }
  
  
  public class OcaMediaTransportNetwork : OcaApplicationNetwork
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 4, 2 };
  
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16 ClassVersion = 1;
  
  
  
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
    
        System.Single Level;
        System.Single MinLevel;
        System.Single MaxLevel;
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
    
        System.Single Gain;
        System.Single minGain;
        System.Single maxGain;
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
        return "Role";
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
      Console.WriteLine("Received some data: {0} {1}", p.count, p.data); 
      Console.WriteLine("{0}", BitConverter.ToString(p.data));
    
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
    
        System.Single Duration;
        System.Single miinDuration;
        System.Single maxDuration;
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
  }
  
  
  /// DEPRECATED CLASS Replaced by OcaMediaClock3 A media clock, internal or
  /// external.
  public class OcaMediaClock : OcaAgent
  {
    /// This property is an override of the OcaRoot property.
    public static readonly new System.UInt16[] ClassID = { 1, 2, 6 };
  
    public static readonly new System.UInt16 ClassVersion = 2;
  
  
  
    public OcaMediaClock(Device device, uint ObjectNumber) : base(device, ObjectNumber) {}
  
    
    /// This method is called 'GetType' in the OCA specification
    /// but was renamed here to not collide with the GetType() method
    /// defined in object.
    public async Task<OcaMediaClockType> GetMediaClockType()
    {
      Parameters p;
      p = new Parameters();
      Response response = await device.SendCommandRrq(this.ObjectNumber, new OcaMethodID(0, 1), p);
    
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