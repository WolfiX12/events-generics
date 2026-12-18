class Item
{
    public int Id;
    public string Name;
    public decimal Price;
}

class Repo<T> where T : class
{
    public event Action<T> Added;
    public event Action<T> Removed;
    List<T> l = new();
    public void Add(T x) { l.Add(x); Added?.Invoke(x); }
    public bool Remove(T x) { var r = l.Remove(x); if (r) Removed?.Invoke(x); return r; }
    public IEnumerable<T> Find(Func<T, bool> f) => l.Where(f);
    public int Count => l.Count;
}

class Cache<K, V>
{
    Dictionary<K, V> d = new();
    public event EventHandler<K> Miss;
    public V Get(K k, Func<K, V> f)
    {
        if (!d.TryGetValue(k, out var v))
        {
            Miss?.Invoke(this, k);
            v = d[k] = f(k);
        }
        return v;
    }
}

class Bus
{
    Dictionary<Type, List<Delegate>> h = new();
    public void Sub<T>(Action<T> a)
    {
        if (!h.ContainsKey(typeof(T))) h[typeof(T)] = new();
        h[typeof(T)].Add(a);
    }
    public void Pub<T>(T m)
    {
        if (h.TryGetValue(typeof(T), out var l))
            foreach (Action<T> a in l) a(m);
    }
}

class Program
{
    static void Main()
    {
        var r = new Repo<Item>();
        var q = new Queue<string>();
        var s = new Stack<Item>();
        var hs = new HashSet<int>();
        r.Added += x => { q.Enqueue(x.Name); s.Push(x); hs.Add(x.Id); };
        r.Removed += x => hs.Remove(x.Id);
        var a = new Item { Id = 1, Name = "a", Price = 10 };
        var b = new Item { Id = 2, Name = "b", Price = 20 };
        r.Add(a);
        r.Add(b);
        r.Remove(a);
        var exp = r.Find(x => x.Price > 15).ToList();

        var c = new Cache<int, string>();
        var misses = new List<int>();
        c.Miss += (o, k) => misses.Add(k);
        c.Get(1, k => "v" + k);
        c.Get(1, k => "v" + k);
        c.Get(2, k => "v" + k);

        var bus = new Bus();
        var log = new LinkedList<string>();
        bus.Sub<int>(n => log.AddLast("i" + n));
        bus.Sub<string>(t => log.AddLast("s" + t));
        bus.Pub(5);
        bus.Pub("x");

        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}
