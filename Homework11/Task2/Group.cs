namespace Task2;

public sealed class Group<TKey, TItem>(TKey key) {
    public TKey Key { get; } = key;
    public List<TItem> Items { get; } = [];
}

public static class Report {
    public static List<Group<TKey, TItem>> GroupBy<TItem, TKey>(
        List<TItem> items, Func<TItem, TKey> keyOf) where TKey : IEquatable<TKey> {
        List<Group<TKey, TItem>> groups = [];
        foreach (TItem item in items) {
            TKey key = keyOf(item);
            Group<TKey, TItem>? found = null;
            foreach (Group<TKey, TItem> g in groups) {
                if (g.Key.Equals(key)) {
                    found = g;
                    break;
                }
            }
            if (found is null) {
                found = new Group<TKey, TItem>(key);
                groups.Add(found);
            }
            found.Items.Add(item);
        }
        return groups;
    }

    public static TResult Aggregate<TItem, TResult>(
        List<TItem> items, TResult seed, Func<TResult, TItem, TResult> add) {
        TResult acc = seed;
        foreach (TItem item in items)
            acc = add(acc, item);
        return acc;
    }

    public static List<TOut> Select<TIn, TOut>(List<TIn> items, Func<TIn, TOut> convert) {
        List<TOut> res = new(items.Count);
        foreach (TIn item in items)
            res.Add(convert(item));
        return res;
    }

    public static TItem MaxBy<TItem, TValue>(
        List<TItem> items, Func<TItem, TValue> valueOf) where TValue : IComparable<TValue> {
        TItem best = items[0];
        TValue bestVal = valueOf(best);
        for (int i = 1; i < items.Count; i++) {
            TValue val = valueOf(items[i]);
            if (val.CompareTo(bestVal) > 0) {
                best = items[i];
                bestVal = val;
            }
        }
        return best;
    }

    public static void Print<T>(List<T> items, Func<T, string> format) {
        foreach (T item in items)
            Console.WriteLine(format(item));
    }
}

public sealed class Sale(string seller, string city, decimal amount) {
    public string Seller { get; } = seller;
    public string City { get; } = city;
    public decimal Amount { get; } = amount;
}