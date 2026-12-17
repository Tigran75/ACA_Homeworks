namespace Task2;

class Program {
    static void Main(string[] args) {
        string inboxDirPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "inbox");
        Directory.CreateDirectory(inboxDirPath);

        int fileCount = 0;
        foreach (string filePath in Directory.EnumerateFiles(inboxDirPath)) {
            string fileName = Path.GetFileName(filePath);
            long fileSize = new FileInfo(filePath).Length;

            Console.WriteLine($"{fileName} — {fileSize} bytes");
            fileCount++;
        }

        Console.WriteLine($"Total files: {fileCount}");
    }
}