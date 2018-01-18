using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace DeusO.AES70.Controller {
  /// <summary>
  /// Base class for all Remote objects inside of the controller.
  /// </summary>
  public class ObjectBase : INotifyPropertyChanged {
    /// <summary>
    /// The OCA object number.
    /// </summary>
    public uint ObjectNumber;

    /// <summary>
    /// The remote device this object exists in.
    /// </summary>
    public Device device;

    public ObjectBase(Device device, uint ObjectNumber) {
      this.device = device;
      this.ObjectNumber = ObjectNumber;
    }

    /// <summary>
    /// Returns the name of a given OCA property.
    /// <summary>
    public virtual string GetOcaPropertyName(OcaPropertyID id) {
      return null;
    }

    /// <summary>
    /// When using property setters to change a OCA properties the setter will
    /// return immediately. If the corresponding asynchronous task generates
    /// an exception, it will be emitted by this event.
    /// </summary>
    public event EventHandler<Exception> AsyncError;

    protected void OnAsyncError(Exception e) {
      var handler = AsyncError;
      if (handler != null) handler(this, e);
    }

    protected void HandleAsyncError(Task task) {
      task.ContinueWith(t => OnAsyncError(t.Exception),
                        TaskContinuationOptions.OnlyOnFaulted);
    }

    private static void OcaPropertyChangedHandler(object sender, Tuple<OcaPropertyID, System.Byte[], OcaPropertyChangeType> data) {
      // Warn here?
      (sender as ObjectBase).SynchronizeAllPropertiesHandler(data.Item1, data.Item2, data.Item3);
    }

    public virtual void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data, OcaPropertyChangeType type) {

    }

    /// <summary>
    /// Fetch all Oca properties. Once all returned Tasks complete successfully, the corresponding
    /// properties can be accessed.
    /// </summary>
    /// <returns></returns>
    public virtual List<Task> FetchAllProperties() {
      return new List<Task>();
    }

    /// <summary>
    /// Fetch all properties and keep them updated using the <see cref='OcaRoot.OcaPropertyChanged'>OcaPropertyChanged</see> event.
    /// </summary>
    /// <returns>
    /// Returns a list of Tasks, one for each property being updated.
    /// </returns>
    public virtual List<Task> SynchronizeAllProperties() {
      if (this is OcaRoot) {
        ((OcaRoot)this).OcaPropertyChanged += OcaPropertyChangedHandler;
      }
      return FetchAllProperties();
    }

    /// <summary>
    /// This event is triggered when a OCA property changes. This event will only trigger after
    /// <see cref="SynchronizeAllProperties">SynchronizeAllProperties</see> has been called.
    /// </summary>
    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName = null) {
      PropertyChangedEventHandler handler = PropertyChanged;
      if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
    }
  }

  /// <summary>
  /// Delegate for a remote object factory.
  /// </summary>
  public delegate ObjectBase FactoryFunc(ushort[] ClassID, Device device, uint ObjectNumber);
}
