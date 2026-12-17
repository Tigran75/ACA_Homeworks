using System.Text;

namespace Task4;

class Program {
    static void Main(string[] args) {
        string logsDirPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "logs");
        Directory.CreateDirectory(logsDirPath);
        string logFilePath = Path.Combine(logsDirPath, "app.log");
        Encoding utf8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        using (StreamWriter writer = new StreamWriter(logFilePath, append: false, encoding: utf8Encoding)) {
            writer.WriteLine("INFO User logged in");
            writer.WriteLine("INFO Slow response");
            writer.WriteLine("INFO Ожидание ответа от базы данных");
            writer.WriteLine("ERROR Failed to connect to database");
            writer.WriteLine("ERROR Ошибка чтения файла пользователя");
        }

        int errorCount = 0;
        using (StreamReader reader = new StreamReader(logFilePath, encoding: utf8Encoding)) {
            string? line;
            while ((line = reader.ReadLine()) != null) {
                Console.WriteLine(line);
                if (line.Contains("ERROR"))
                    errorCount++;
            }
        }

        Console.WriteLine($"Error lines count: {errorCount}");
    }
}