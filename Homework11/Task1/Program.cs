namespace Task1;

class Program {
    static void Main(string[] args) {
        Leaderboard<int> scores = new Leaderboard<int>(3);
        Console.WriteLine($"{scores.TryGetBest(out int none)} {none}");

        foreach (int score in new int[] { 40, 95, 10, 70, 95, 5 })
            scores.Add(score);
        Console.WriteLine(string.Join(", ", scores.GetTop()));

        Leaderboard<Player> top = new Leaderboard<Player>(2);
        top.Add(new Player("Arman", 80));
        top.Add(new Player("Ani", 120));
        top.Add(new Player("Mane", 100));
        top.Add(new Player("Bob", 120));
        Console.WriteLine(string.Join(", ", top.GetTop()));

        top.TryGetBest(out Player? best);
        Console.WriteLine($"best: {best}, count: {top.Count}");
    }
}
