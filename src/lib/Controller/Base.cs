using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace DeusO.AES70.Controller {

  public interface IRemoteObject {
    ObjectPropertiesBase CreateProperties();
    Task<ObjectPropertiesBase> FetchProperties();
    Device GetDevice();
    uint GetObjectNumber();
    List<string> GetAllOcaPropertyNames();
    Task<bool> PropertyExists(OcaPropertyID id);
    Task<bool> PropertyExists(string name);
  }

  public interface IRemoteProperties<T> {
    T GetObject();
  }

  public class Base {
    protected readonly object EventLock = new object();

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
  }

  /// <summary>
  /// Base class for all Remote objects inside of the controller.
  /// </summary>
  public abstract class ObjectBase : Base {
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

    public Device GetDevice() {
      return device;
    }

    public uint GetObjectNumber() {
      return ObjectNumber;
    }

    public virtual string GetOcaPropertyName(OcaPropertyID id) {
      return null;
    }

    public async Task<ObjectTree> GetAllChildren() {
      ObjectTree tree = new ObjectTree((IRemoteObject)this);

      await tree.FetchChildren();

      return tree;
    }

    public virtual List<string> GetAllOcaPropertyNames() {
      return new List<string>();
    }

    public virtual OcaPropertyID? GetOcaPropertyID(string name) {
      return null;
    }

    public virtual Task<bool> PropertyExists(OcaPropertyID id) {
      return Task.FromResult(false);
    }

    public Task<bool> PropertyExists(string name) {
      OcaPropertyID? id = GetOcaPropertyID(name);

      if (id == null) {
        return Task.FromResult(false);
      } else {
        return PropertyExists(id.Value);
      }
    }
  }

  public class ObjectPropertiesBase : Base, INotifyPropertyChanged {
    protected ObjectBase o;

    private int HandlerCount = 0;

    /// <summary>
    /// The OCA object number.
    /// </summary>
    public uint ObjectNumber {
      get {
        return o.ObjectNumber;
      }
    }

    public ObjectPropertiesBase(ObjectBase o) {
      this.o = o;
    }

    private void OcaPropertyChangedHandler(object sender, Tuple<OcaPropertyID, System.Byte[],
                                           OcaPropertyChangeType> data)
    {
      this.SynchronizeAllPropertiesHandler(data.Item1, data.Item2, data.Item3);
    }

    protected void RegisterPropertyChanged() {
      int count = System.Threading.Interlocked.Increment(ref HandlerCount);
      if (count == 1 && this is OcaRootProperties) {
        ((OcaRoot)o).OcaPropertyChanged += this.OcaPropertyChangedHandler;
      }
    }

    protected void UnregisterPropertyChanged() {
      int count = System.Threading.Interlocked.Decrement(ref HandlerCount);
      if (count == 0 && this is OcaRootProperties) {
        ((OcaRoot)o).OcaPropertyChanged -= this.OcaPropertyChangedHandler;
      }
    }

    /// <summary>
    /// This event is triggered when a OCA property changes.
    /// </summary>
    /// <remarks>
    /// Adding this event handler will automatically subscribe to
    /// property changed events in the remote device. Use <see cref="FetchAllProperties" />
    /// to update all properties from the remote side.
    /// </remarks>
    private event PropertyChangedEventHandler _PropertyChanged;

    public event PropertyChangedEventHandler PropertyChanged {
      add {
        lock (EventLock) {
          _PropertyChanged += value;
        }
        RegisterPropertyChanged();
      }
      remove {
        lock (EventLock) {
          _PropertyChanged += value;
        }
        UnregisterPropertyChanged();
      }
    }

    protected void OnPropertyChanged(string propertyName = null) {
      PropertyChangedEventHandler handler = _PropertyChanged;
      if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Fetch all Oca properties. Once all returned Tasks complete successfully, the corresponding
    /// properties can be accessed.
    /// </summary>
    /// <returns></returns>
    public virtual List<Task> FetchAllProperties() {
      return new List<Task>();
    }

    protected virtual void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data,
                                                        OcaPropertyChangeType type) { }

    /// <summary>
    /// Fetch all properties and keep them updated using the <see cref='OcaRoot.OcaPropertyChanged'>OcaPropertyChanged</see> event.
    /// </summary>
    /// <returns>
    /// Returns a list of Tasks, one for each property being updated.
    /// </returns>
    public virtual List<Task> SynchronizeAllProperties() {
      RegisterPropertyChanged();
      return FetchAllProperties();
    }

    public virtual Dictionary<string,object> GetAllOcaPropertyValues() {
      return new Dictionary<string,object>();
    }
  }

  /// <summary>
  /// Delegate for a remote object factory.
  /// </summary>
  public delegate IRemoteObject FactoryFunc(ushort[] ClassID, Device device, uint ObjectNumber);

  /// <summary>
  /// Object representing an object tree.
  /// </summary>
  /// <remarks>
  /// This tree implements <see cref="IEnumerable&lt;IRemoteObject&gt;" />. The iteration
  /// traverses the tree in depth-first order.
  /// </remarks>
  public class ObjectTree : IEnumerable<ObjectTree> {

    /// <summary>
    /// The parent node. If parent is null, this is the root node.
    /// </summary>
    public ObjectTree Parent;

    /// <summary>
    /// The list of child nodes. This is null unless the current node contains an instance
    /// of <see cref="OcaBlock" />.
    /// </summary>
    public List<ObjectTree> Children;

    /// <summary>
    /// The Oca object corresponing to this node.
    /// </summary>
    public IRemoteObject Item;

    private ObjectPropertiesBase _properties; 
    private TaskCompletionSource<ObjectPropertiesBase> _properties_source;

    /// <summary>
    /// Fetch the ObjectProperties of <see cref="Item" />. The properties object
    /// is internally cached.
    /// </summary>
    public async Task<ObjectPropertiesBase> FetchProperties() {
      ObjectPropertiesBase p = _properties;

      if (p != null) return p;

      TaskCompletionSource<ObjectPropertiesBase> tmp;

      lock(this) {
        tmp = _properties_source;

        if (tmp == null) 
          _properties_source = new TaskCompletionSource<ObjectPropertiesBase>();
      }

      if (tmp != null)
        return await tmp.Task;

      _properties = await Item.FetchProperties();

      return _properties;
    }

    public ObjectTree(IRemoteObject Item, ObjectTree Parent = null) {
      this.Item = Item;
      this.Parent = Parent;
    }

    protected ObjectTree Add(IRemoteObject Item) {
      return Add(new ObjectTree(Item, this));
    }

    protected ObjectTree Add(ObjectTree child) {
      if (Children == null) {
        Children = new List<ObjectTree>();
      }
      Children.Add(child);
      return child;
    }

    private async Task FetchChildrenFaster() {
      OcaBlockMember[] members = await ((OcaBlock)Item).GetMembersRecursive();
      Device device = Item.GetDevice();

      var nodes = new Dictionary<uint,ObjectTree>();

      nodes[Item.GetObjectNumber()] = this;

      for (int i = 0; i < members.Length; i++) {
        IRemoteObject o = device.CreateObject(members[i].MemberObjectIdentification);
        nodes[members[i].ContainerObjectNumber].Add(o);
      }
    }

    public async Task FetchChildren() {
      if (!(Item is OcaBlock)) return;

      try {
        await FetchChildrenFaster();
        return;
      } catch (CommandError) { }

      var children = await ((OcaBlock)Item).GetChildren();

      List<Task> tasks = new List<Task>();

      for (int i = 0; i < children.Length; i++) {
        ObjectTree tmp = Add(children[i]);
        tasks.Add(tmp.FetchChildren());
      }

      await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Returns true if this node has any children.
    /// </summary>
    public bool HasChildren() {
      return Children != null && Children.Count > 0;
    }

    /// <summary>
    /// Returns an enumerator which can be used to iterate the object tree in depth-first
    /// order.
    /// </summary>
    public IEnumerator<ObjectTree> GetEnumerator() {
      return new ObjectTreeIterator(this);
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() {
      return new ObjectTreeIterator(this);
    }
  }

  public class ObjectTreeIterator : IEnumerator<ObjectTree> {
    private ObjectTree start;
    private IEnumerator<ObjectTree> it;
    private int pos;

    public ObjectTree Current {
      get {
        if (pos == -1) return start;
        if (it != null) return it.Current;
        return null;
      }
    }

    object System.Collections.IEnumerator.Current {
      get { return Current; }
    }

    public bool MoveNext() {
      if (it != null && it.MoveNext()) return true;
      pos ++;
      if (start.Children != null && pos < start.Children.Count) {
        it = start.Children[pos].GetEnumerator();
        return true;
      } else {
        return false;
      }
    }

    public ObjectTreeIterator(ObjectTree start) {
      this.start = start;
      Reset();
    }

    public void Reset() {
      it = null;
      pos = -1;
    }

    void IDisposable.Dispose() { }
  }

}
