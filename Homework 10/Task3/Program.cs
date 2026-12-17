namespace Task3;

class Program {
    static void Main(string[] args) {
        string downloadsDirPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "downloads");
        Directory.CreateDirectory(downloadsDirPath);

        string filePath = Path.Combine(downloadsDirPath, "partial_download.bin");

        byte[] blockA = "BLOCK_A_START"u8.ToArray();
        byte[] blockB = "BLOCK_B_AT_1024"u8.ToArray();

        using (FileStream writeStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write)) {
            writeStream.Write(blockA, 0, blockA.Length);
            writeStream.Seek(1024, SeekOrigin.Begin);
            writeStream.Write(blockB, 0, blockB.Length);
        }
        
        byte[] readA = new byte[blockA.Length];
        byte[] readB = new byte[blockB.Length];

        using (FileStream readStream = new FileStream(filePath, FileMode.Open, FileAccess.Read)) {
            readStream.ReadExactly(readA, 0, readA.Length);
            readStream.Seek(1024, SeekOrigin.Begin);
            readStream.ReadExactly(readB, 0, readB.Length);
        }

        bool isAValid = readA.AsSpan().SequenceEqual(blockA);
        bool isBValid = readB.AsSpan().SequenceEqual(blockB);

        Console.WriteLine($"Block A OK: {isAValid}");
        Console.WriteLine($"Block B OK: {isBValid}");
    }
}