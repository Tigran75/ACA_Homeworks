namespace Task1;

public sealed class Leaderboard<T> where T : IComparable<T> {
    private readonly List<T> _items;
    private readonly int _capacity;

    public Leaderboard(int capacity) {
        _capacity = capacity;
        _items = new List<T>(capacity);
    }

    public int Count => _items.Count;

    public void Add(T item) {
        int i = 0;
        while (i < _items.Count && item.CompareTo(_items[i]) <= 0)
            i++;

        if (i >= _capacity)
            return;

        _items.Insert(i, item);
        if (_items.Count > _capacity)
            _items.RemoveAt(_capacity);
    }

    public bool TryGetBest(out T best) {
        if (_items.Count == 0) {
            best = default!;
            return false;
        }
        best = _items[0];
        return true;
    }

    public List<T> GetTop() => new(_items);
}

public sealed class Player : IComparable<Player> {
    public string Name { get; }
    public int Score { get; }

    public Player(string name, int score) {
        Name = name; 
        Score = score;
    }
    public int CompareTo(Player? other) => other == null ? 1 : Score.CompareTo(other.Score);
    public override string ToString() => $"{Name} {Score}";
}