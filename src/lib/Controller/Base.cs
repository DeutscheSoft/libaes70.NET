using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Linq;

namespace DeusO.AES70.Controller
{

    /// <summary>
    /// Interface implemented by all remote objects.
    /// </summary>
    public interface IRemoteObject
    {
        /// <summary>
        /// Creates a property object.
        /// </summary>
        ObjectPropertiesBase CreateProperties();

        /// <summary>
        /// Creates a property object and synchronizes all properties.
        /// </summary>
        Task<ObjectPropertiesBase> FetchProperties(HashSet<string> blacklist = null);

        /// <summary>
        /// Returns the device object.
        /// </summary>
        Device GetDevice();

        /// <summary>
        /// Returns the OCA object number.
        /// </summary>
        uint GetObjectNumber();

        /// <summary>
        /// Returns the list of all property names.
        /// </summary>
        List<string> GetAllOcaPropertyNames();

        /// <summary>
        /// Returns <c>true</c> if the given property is defined
        /// and implemented by the remote object.
        /// </summary>
        Task<bool> PropertyExists(OcaPropertyID id);

        /// <summary>
        /// Returns <c>true</c> if the given property is defined
        /// and implemented by the remote object.
        /// </summary>
        Task<bool> PropertyExists(string name);
    }

    /// <summary>
    /// Interface implemented by all remote property objects.
    /// </summary>
    public interface IRemoteProperties<T>
    {
        /// <summary>
        /// Returns the corresponding remote object instance.
        /// </summary>
        T GetObject();
    }

    /// <summary>
    /// Generic base class used both for remote objects and their
    /// property objects.
    /// </summary>
    public class Base
    {
        /// <summary>
        /// Internally used to synchronize event handlers.
        /// </summary>
        protected readonly object EventLock = new object();

        /// <summary>
        /// When using property setters to change a OCA properties the setter will
        /// return immediately. If the corresponding asynchronous task generates
        /// an exception, it will be emitted by this event.
        /// </summary>
        public event EventHandler<Exception> AsyncError;

        /// <summary>
        /// Used to trigger <see cref='AsyncError'/>.
        /// </summary>
        protected void OnAsyncError(Exception e)
        {
            var handler = AsyncError;
            if (handler != null) handler(this, e);
        }

        /// <summary>
        /// Execute a task and handle any exceptions by triggering <see cref='AsyncError'/>.
        /// </summary>
        protected void HandleAsyncError(Task task)
        {
            task.ContinueWith(t => OnAsyncError(t.Exception),
                              TaskContinuationOptions.OnlyOnFaulted);
        }
    }

    /// <summary>
    /// Base class for all Remote objects inside of the controller.
    /// </summary>
    public abstract class ObjectBase : Base
    {
        /// <summary>
        /// The OCA object number.
        /// </summary>
        public uint ObjectNumber;

        /// <summary>
        /// The remote device this object exists in.
        /// </summary>
        public Device device;

        public static List<string> OcaPropertyNames()
        {
            return new List<string>();
        }

        /// <summary>
        /// Basic constructor.
        /// </summary>
        public ObjectBase(Device device, uint ObjectNumber)
        {
            this.device = device;
            this.ObjectNumber = ObjectNumber;
        }

        /// <summary>
        /// Returns the <see cref='Device' /> instance this object belongs to.
        /// </summary>
        public Device GetDevice()
        {
            return device;
        }

        /// <summary>
        /// Returns the OCA object number of this object.
        /// </summary>
        public uint GetObjectNumber()
        {
            return ObjectNumber;
        }

        /// <summary>
        /// Returns the name of the given property.
        /// </summary>
        public virtual string GetOcaPropertyName(OcaPropertyID id)
        {
            return null;
        }

        /// <summary>
        /// Returns a <see cref='ObjectTree' /> instance for the sub-tree starting at
        /// this object. This method will fetch the full sub-tree.
        /// </summary>
        public async Task<ObjectTree> GetAllChildren()
        {
            ObjectTree tree = new ObjectTree((IRemoteObject)this);

            await tree.FetchChildren();

            return tree;
        }

        /// <summary>
        /// Returns a list of all property names.
        /// </summary>
        public virtual List<string> GetAllOcaPropertyNames()
        {
            return new List<string>();
        }

        /// <summary>
        /// Returns the <see cref='OcaPropertyID' /> by name.
        /// </summary>
        public virtual OcaPropertyID? GetOcaPropertyID(string name)
        {
            return null;
        }

        /// <summary>
        /// Returns <c>true</c> if the given property is defined and
        /// implemented by the remote object.
        /// </summary>
        public virtual Task<bool> PropertyExists(OcaPropertyID id)
        {
            return Task.FromResult(false);
        }

        /// <summary>
        /// Returns <c>true</c> if the given property is defined and
        /// implemented by the remote object.
        /// </summary>
        public Task<bool> PropertyExists(string name)
        {
            OcaPropertyID? id = GetOcaPropertyID(name);

            if (id == null)
            {
                return Task.FromResult(false);
            }
            else
            {
                return PropertyExists(id.Value);
            }
        }
    }

    /// <summary>
    /// Base class for all Properties objects.
    /// </summary>
    public class ObjectPropertiesBase : Base, INotifyPropertyChanged
    {
        /// <summary>
        /// The object this properties belong to.
        /// </summary>
        protected ObjectBase o;

        private int HandlerCount = 0;

        /// <summary>
        /// The OCA object number.
        /// </summary>
        public uint ObjectNumber
        {
            get
            {
                return o.ObjectNumber;
            }
        }

        /// <summary>
        /// Basic constructor.
        /// </summary>
        public ObjectPropertiesBase(ObjectBase o)
        {
            this.o = o;
        }

        private void OcaPropertyChangedHandler(object sender, Tuple<OcaPropertyID, System.Byte[],
                                               OcaPropertyChangeType> data)
        {
            this.SynchronizeAllPropertiesHandler(data.Item1, data.Item2, data.Item3);
        }

        /// <summary>
        /// Register that some handler will be listening for ProperyChangedEvents
        /// internally.
        /// </summary>
        protected void RegisterPropertyChanged()
        {
            // Errors are reported using the AsyncError event of the object.
            RegisterPropertyChangedAsync();
        }

        /// <summary>
        /// Like <see cref="RegisterPropertyChanged" />. The returned task completes
        /// when the subscription exists in the device, or fails if the subscription
        /// could not be created.
        /// </summary>
        protected Task RegisterPropertyChangedAsync()
        {
            int count = System.Threading.Interlocked.Increment(ref HandlerCount);

            if (!(this is OcaRootPropertiesBase))
                return Task.FromResult(0);

            if (count == 1)
            {
                ((OcaRootBase)o).OcaPropertyChanged += this.OcaPropertyChangedHandler;
            }

            // An earlier registration might still be waiting for its subscription.
            return o.device.GetSubscription(new OcaEvent(o.ObjectNumber, new OcaEventID(1, 1)));
        }

        /// <summary>
        /// Unregister a handler from listening for ProperyChangedEvents.
        /// </summary>
        protected void UnregisterPropertyChanged()
        {
            int count = System.Threading.Interlocked.Decrement(ref HandlerCount);
            if (count == 0 && this is OcaRootPropertiesBase)
            {
                ((OcaRootBase)o).OcaPropertyChanged -= this.OcaPropertyChangedHandler;
            }
        }

        private event PropertyChangedEventHandler _PropertyChanged;

        /// <summary>
        /// This event is triggered when a OCA property changes.
        /// </summary>
        /// <remarks>
        /// Adding this event handler will automatically subscribe to
        /// property changed events in the remote device. Use <see cref="FetchAllProperties" />
        /// to update all properties from the remote side.
        /// </remarks>
        public event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                lock (EventLock)
                {
                    _PropertyChanged += value;
                }
                RegisterPropertyChanged();
            }
            remove
            {
                lock (EventLock)
                {
                    _PropertyChanged += value;
                }
                UnregisterPropertyChanged();
            }
        }

        /// <summary>
        /// Internal method called when a property changed.
        /// </summary>
        protected void OnPropertyChanged(string propertyName = null)
        {
            PropertyChangedEventHandler handler = _PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Fetch all Oca properties. Once all returned Tasks complete successfully, the corresponding
        /// properties can be accessed.
        /// </summary>
        /// <returns></returns>
        public virtual List<Task> FetchAllProperties(HashSet<string> blacklist = null)
        {
            return new List<Task>();
        }

        /// <summary>
        /// This method handles property changed events. Will be overwritten by sub-classes.
        /// </summary>
        protected virtual void SynchronizeAllPropertiesHandler(OcaPropertyID ID, System.Byte[] data,
                                                               OcaPropertyChangeType type)
        { }

        /// <summary>
        /// Fetch all properties and keep them updated using the <see cref='OcaRootBase.OcaPropertyChanged' />
        /// event.
        /// </summary>
        /// <returns>
        /// Returns a list of Tasks. All properties have been updated when they are
        /// completed.
        /// </returns>
        public virtual List<Task> SynchronizeAllProperties(HashSet<string> blacklist = null)
        {
            return new List<Task> { FetchAllPropertiesAfterSubscribing(RegisterPropertyChangedAsync(), blacklist) };
        }

        private async Task FetchAllPropertiesAfterSubscribing(Task subscription, HashSet<string> blacklist)
        {
            // Changes which happen after fetching a property but before the
            // subscription exists would be lost.
            try
            {
                await subscription;
            }
            catch (Exception)
            {
                // The values can still be fetched once. The error is reported
                // using the AsyncError event of the object.
            }
            await Task.WhenAll(FetchAllProperties(blacklist));
        }

        /// <summary>
        /// Returns all OCA Properties and their values.
        /// </summary>
        public virtual Dictionary<string, object> GetAllOcaPropertyValues()
        {
            return new Dictionary<string, object>();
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
    public class ObjectTree : IEnumerable<ObjectTree>
    {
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

        private Dictionary<string, ObjectTree> _rolemap;
        private TaskCompletionSource<Dictionary<string, ObjectTree>> _rolemap_source;

        /// <summary>
        /// Returns a map of Role names to child objects. Children with duplicate
        /// role names will have numbers appended to their role names in order to
        /// make them unique.
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<string, ObjectTree>> FetchRoleMap()
        {
            Dictionary<string, ObjectTree> map = _rolemap;

            if (map != null)
                return map;

            TaskCompletionSource<Dictionary<string, ObjectTree>> tmp;

            lock (this)
            {
                tmp = _rolemap_source;

                if (tmp == null)
                    _rolemap_source = new TaskCompletionSource<Dictionary<string, ObjectTree>>();
            }

            if (tmp != null)
                return await tmp.Task;

            map = new Dictionary<string, ObjectTree>();

            if (Children.Count > 0)
            {
                List<Task<string>> tasks = new List<Task<string>>();

                foreach (ObjectTree child in Children)
                {
                    Task<string> task = (child.Item as OcaRootBase).GetRole();
                    tasks.Add(task);
                }
                await Task.WhenAll(tasks);

                int index = 0;
                foreach (Task<string> task in tasks)
                {
                    string name = task.Result;

                    for (int j = 0; map.ContainsKey(name); j++)
                    {
                        name = task.Result + j;
                    }

                    map.Add(name, Children[index++]);
                }
            }

            lock (this)
            {
                tmp = _rolemap_source;
                _rolemap = map;
                _rolemap_source = null;
            }
            tmp.SetResult(map);
            return map;
        }

        /// <summary>
        /// Tries to locate an object with the given path. The path consists of a
        /// series of Role names.
        /// Returns null if no object with the given path name can be found, or if the
        /// type of the object found is not compatible with the type parameter T.
        /// </summary>
        /// <typeparam name="T">The object type, e.g. <see cref="OcaGain"/></typeparam>
        /// <param name="path">The path name.</param>
        /// <returns></returns>
        public async Task<T> FindObject<T>(IEnumerable<string> path) where T : ObjectBase
        {
            foreach (string role in path)
            {
                Dictionary<string, ObjectTree> map = await FetchRoleMap();

                if (map.ContainsKey(role))
                    return await map[role].FindObject<T>(path.Skip(1));

                return null;
            }

            return Item as T;
        }

        /// <summary>
        /// Tries to locate an object with the given path. The path consists of a
        /// series of Role names.
        /// Returns null if no object with the given path name can be found, or if the
        /// type of the object found is not compatible with the type parameter T.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path"></param>
        /// <returns></returns>
        public async Task<T> FindObject<T>(params string[] path) where T : ObjectBase
        {
            return await FindObject<T>(new ArraySegment<string>(path));
        }

        /// <summary>
        /// Fetch the ObjectProperties of <see cref="Item" />. The properties object
        /// is internally cached if blacklist if null.
        /// </summary>
        /// <param name="blacklist">A blacklist of property names which are not supposed
        /// to be cached.</param>
        public async Task<ObjectPropertiesBase> FetchProperties(HashSet<string> blacklist = null)
        {
            ObjectPropertiesBase p = _properties;

            if (p != null) return p;

            if (blacklist != null)
            {
                return await Item.FetchProperties(blacklist);
            }

            TaskCompletionSource<ObjectPropertiesBase> tmp;

            lock (this)
            {
                tmp = _properties_source;

                if (tmp == null)
                    _properties_source = new TaskCompletionSource<ObjectPropertiesBase>();
            }

            if (tmp != null)
                return await tmp.Task;

            _properties = await Item.FetchProperties();

            return _properties;
        }

        /// <summary>
        /// Creates a tree node for the given <c>Item</c> and parent node <c>Parent</c>.
        /// </summary>
        public ObjectTree(IRemoteObject Item, ObjectTree Parent = null)
        {
            this.Item = Item;
            this.Parent = Parent;
        }

        /// <summary>
        /// Add an object as a child node. Returns the created <c>child</c>.
        /// </summary>
        protected ObjectTree Add(IRemoteObject Item)
        {
            return Add(new ObjectTree(Item, this));
        }

        /// <summary>
        /// Add a child node. Returns the <c>child</c>.
        /// </summary>
        protected ObjectTree Add(ObjectTree child)
        {
            if (Children == null)
            {
                Children = new List<ObjectTree>();
            }
            Children.Add(child);
            return child;
        }

        private async Task<bool> FetchChildrenFaster()
        {
            Device device = Item.GetDevice();

            if (!device.supports_get_members_recursive) return false;

            var tmp = await ((OcaBlock)Item).TryGetMembersRecursive();

            if (tmp is OcaStatus)
            {
                device.supports_get_members_recursive = false;
                return false;
            }

            OcaBlockMember[] members = (OcaBlockMember[])tmp;

            var nodes = new Dictionary<uint, ObjectTree>();

            nodes[Item.GetObjectNumber()] = this;

            for (int i = 0; i < members.Length; i++)
            {
                IRemoteObject o = device.CreateObject(members[i].MemberObjectIdentification);
                nodes[members[i].ContainerObjectNumber].Add(o);
            }

            return true;
        }

        /// <summary>
        /// Fetch all children in the sub-tree.
        /// </summary>
        public async Task FetchChildren()
        {
            if (!(Item is OcaBlock)) return;

            if (await FetchChildrenFaster()) return;

            var children = await ((OcaBlock)Item).GetChildren();

            List<Task> tasks = new List<Task>();

            for (int i = 0; i < children.Length; i++)
            {
                ObjectTree tmp = Add(children[i]);
                tasks.Add(tmp.FetchChildren());
            }

            await Task.WhenAll(tasks);
        }

        /// <summary>
        /// Returns true if this node has any children.
        /// </summary>
        public bool HasChildren()
        {
            return Children != null && Children.Count > 0;
        }

        /// <summary>
        /// Returns an enumerator which can be used to iterate the object tree in depth-first
        /// order.
        /// </summary>
        public IEnumerator<ObjectTree> GetEnumerator()
        {
            return new ObjectTreeIterator(this);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return new ObjectTreeIterator(this);
        }
    }

    /// <summary>
    /// Iterator implementation for <see cref='ObjectTree' /> trees. It can be used to iterate
    /// the tree in depth-first order.
    /// </summary>
    public class ObjectTreeIterator : IEnumerator<ObjectTree>
    {
        private ObjectTree start;
        private IEnumerator<ObjectTree> it;
        private int pos;

        /// <summary>
        /// Returns the current tree node.
        /// </summary>
        public ObjectTree Current
        {
            get
            {
                if (pos == -1) return start;
                if (it != null) return it.Current;
                return null;
            }
        }

        object System.Collections.IEnumerator.Current
        {
            get { return Current; }
        }

        /// <summary>
        /// Step forward.
        /// </summary>
        public bool MoveNext()
        {
            if (it != null && it.MoveNext()) return true;
            pos++;
            if (start.Children != null && pos < start.Children.Count)
            {
                it = start.Children[pos].GetEnumerator();
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Create an iterator starting at <c>start</c>. Will iterate the full
        /// sub-tree below <c>start</c> inclusing <c>start</c> itself.
        /// </summary>
        public ObjectTreeIterator(ObjectTree start)
        {
            this.start = start;
            Reset();
        }

        /// <summary>
        /// Reset the iterator.
        /// </summary>
        public void Reset()
        {
            it = null;
            pos = -1;
        }

        void IDisposable.Dispose() { }
    }

}
