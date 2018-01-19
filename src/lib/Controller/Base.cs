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

    protected readonly object EventLock = new object();

    private int HandlerCount = 0;

    protected void RegisterPropertyChanged() {
      int count = System.Threading.Interlocked.Increment(ref HandlerCount);
      if (count == 1 && this is OcaRoot) {
        ((OcaRoot)this).OcaPropertyChanged += OcaPropertyChangedHandler;
      }
    }

    protected void UnregisterPropertyChanged() {
      int count = System.Threading.Interlocked.Decrement(ref HandlerCount);
      if (count == 0 && this is OcaRoot) {
        ((OcaRoot)this).OcaPropertyChanged -= OcaPropertyChangedHandler;
      }
    }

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
  }

  /// <summary>
  /// Delegate for a remote object factory.
  /// </summary>
  public delegate ObjectBase FactoryFunc(ushort[] ClassID, Device device, uint ObjectNumber);

  /// <summary>
  /// Object representing an object tree.
  /// </summary>
  /// <remarks>
  /// This tree implements <see cref="IEnumerable<ObjectBase>" />. The iteration
  /// traverses the tree in depth-first order.
  /// </remarks>
  public class ObjectTree : IEnumerable<ObjectBase> {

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
    public ObjectBase Item;

    public ObjectTree(ObjectBase Item, ObjectTree Parent = null) {
      this.Item = Item;
      this.Parent = Parent;
    }

    protected ObjectTree Add(ObjectBase Item) {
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
      Device device = Item.device;

      var nodes = new Dictionary<uint,ObjectTree>();

      nodes[Item.ObjectNumber] = this;

      for (int i = 0; i < members.Length; i++) {
        ObjectBase o = device.CreateObject(members[i].MemberObjectIdentification);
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

    public IEnumerator<ObjectBase> GetEnumerator() {
      return new ObjectTreeIterator(this);
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() {
      return new ObjectTreeIterator(this);
    }
  }

  public class ObjectTreeIterator : IEnumerator<ObjectBase> {
    private ObjectTree start;
    private IEnumerator<ObjectBase> it;
    private int pos;

    public ObjectBase Current {
      get {
        if (pos == -1) return start.Item;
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
