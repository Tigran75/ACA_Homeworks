namespace Task1;

class Program {
    static void Main(string[] args) {
        
        string reportsDirPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "reports");
        Directory.CreateDirectory(reportsDirPath);
        
        string fileName = $"report_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
        string filePath = Path.Combine(reportsDirPath, fileName);

        string reportContent = string.Join(Environment.NewLine, 
            $"Daily Report — {DateTime.Now:yyyy-MM-dd_HH-mm-ss}",
            "Everything is OK"
        );

        File.WriteAllText(filePath, reportContent);
        string readContent = File.ReadAllText(filePath);

        if (readContent == reportContent)
            Console.WriteLine($"Saved OK");
        else
            Console.WriteLine("Save problem");
    }
}