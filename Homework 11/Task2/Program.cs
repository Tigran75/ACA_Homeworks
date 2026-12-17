namespace Task2;

class Program {
    static void Main() {
        List<Sale> sales = [
            new("Arman", "Yerevan", 25000),
            new("Ani", "Gyumri", 9000),
            new("Arman", "Gyumri", 12000),
            new("Mane", "Yerevan", 30000),
            new("Ani", "Yerevan", 4000)
        ];

        List<Group<string, Sale>> bySeller = Report.GroupBy(sales, s => s.Seller);
        Report.Print(bySeller, g => $"{g.Key}: {Report.Aggregate(g.Items, 0m, (sum, s) => sum + s.Amount)}");

        Report.Print(Report.GroupBy(sales, s => s.City), g => $"{g.Key}: {g.Items.Count} sales");

        List<Sale> biggest = Report.Select(bySeller, g => Report.MaxBy(g.Items, s => s.Amount));
        Report.Print(biggest, s => $"{s.Seller}: {s.Amount} in {s.City}");

        List<string> words = ["cat", "door", "sun", "tree", "a"];
        List<Group<int, string>> byLength = Report.GroupBy(words, w => w.Length);
        Report.Print(byLength, g => $"{g.Key}: {string.Join(" ", g.Items)}");

        string longest = Report.Aggregate(words, "", (best, w) => w.Length > best.Length ? w : best);
        Console.WriteLine($"longest: {longest}");
    }
}