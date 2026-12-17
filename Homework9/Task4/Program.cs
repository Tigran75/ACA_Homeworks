using System.Reflection;

namespace Task4;

class Program {
    static void Main(string[] args) {
        //Usage for Task a
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        string[] words = { "apple", "kiwi", "banana", "fig" };
        NumberFilter numberFilter = n => n % 2 != 0;
        
        int[] evens = Filter(numbers, n => numberFilter(n));
        int[] odds = Filter(numbers, n => numberFilter(n)); //or numberFilter.Invoke
        int[] squares = Map(evens, n => n * n);
        int sum = Reduce(squares, 0, (acc, n) => acc + n);
        int biggestNum = Reduce(numbers,int.MinValue, (acc, n) => n > acc ? n : acc);
        string[] longWords = FilterText(words, s => s.Length > 3);
        string[] wordsChanges = MapText(words, s => "\"" + s + "\"");
        string initials = ReduceText(words, "", (acc, s) => acc + s[0]);
        string longestWord = ReduceText(words, "", (acc, s) => s.Length > acc.Length ? s : acc);
        
        //Usage for Task b
        TextMap slug = TextCompose(
            s => s.Trim(), 
            s => s.ToUpper(),
            s => s.Replace(" ", "_"));
        //Console.WriteLine(slug("   How are you? "));
        
        IntMap math = Compose(n => n + 1,
            n => n * 10,
            n => n - 3);
        //Console.WriteLine(math(4));
        
        //Usage for Task c
        int calls = 0;
        int Flaky() {
            calls++;
            if (calls < 3) throw new TimeoutException("Timeout");
            return 42;
        }

        // int result = Retry(Flaky, 0, 
        //     (n, ex) => Console.WriteLine($"Attempt {n} failed: {ex.Message}"));
        // Console.WriteLine($"Result {result}");

        //Task d
        void toSms(string msg) {
            Console.WriteLine($"[sms] {msg}");
        }
        
        Notify toLog = msg => Console.WriteLine($"[log]: {msg}");
        Notify toEmail = msg => Console.WriteLine($"[email]: {msg}");

        Notify notify = toLog;
        notify += toEmail;
        notify += toSms;
        //notify("Order 17 shipped");
        notify -= msg=> Console.WriteLine($"[email]: {msg}"); //creates another heap object
        //notify -= toEmail; //the working way to remove toEmail
        //notify("Order 18 shipped");
        
        //Usage for Task e
        //WhatDoesItPrint();
        
    }
    
    //Task a
    static int[] Filter(int[] items, IntCheck check) {
        int count = 0;
        for (int i = 0; i < items.Length; i++) {
            if (check(items[i]))
                count++;
        }

        int[] result = new int[count];
        int n = 0;
        for (int i = 0; i < items.Length; i++) {
            if (check(items[i]))
                result[n++] = items[i];
        }

        return result;
    }

    static int[] Map(int[] items, IntMap map) {
        int[] result = new int[items.Length];
        for (int i = 0; i < items.Length; i++) {
            result[i] = map(items[i]);
        }

        return result;
    }

    static int Reduce(int[] items, int seed, IntStep step) {
        for (int i = 0; i < items.Length; i++) {
            seed = step(seed, items[i]);
        }

        return seed;
    }

    static string[] FilterText(string[] items, TextCheck check) {
        int count = 0;
        for (int i = 0; i < items.Length; i++) {
            if (check(items[i]))
                count++;
        }

        string[] result = new string[count];
        int n = 0;
        for (int i = 0; i < items.Length; i++) {
            if (check(items[i]))
                result[n++] = items[i];
        }

        return result;
    }

    static string[] MapText(string[] items, TextMap map) {
        string[] result = new string[items.Length];
        for (int i = 0; i < items.Length; i++) {
            result[i] = map(items[i]);
        }
        
        return result;
    }

    static string ReduceText(string[] items, string seed, TextStep step) {
        for (int i = 0; i < items.Length; i++) {
            seed = step(seed, items[i]);
        }

        return seed;
    }
    
    //Task b
    static TextMap TextCompose(params TextMap[] steps) {
        return s => {
            foreach (TextMap step in steps)
                s = step(s);

            return s;
        };
    }

    static IntMap Compose(params IntMap[] steps) {
        return n => {
            foreach (IntMap step in steps) {
                n = step(n);
            }

            return n;
        };

    }
    
    //Task c
    static int Retry(IntJob job, int attempts, FailHandler onFail) {
        if (attempts <= 0)
            throw new ArgumentOutOfRangeException(nameof(attempts), "Attempts were less than 1");
        int attemptNumber = 0;
        while (attemptNumber < attempts) {
              try {
                  attemptNumber++;
                  return job();
              }
              catch (Exception exception) {
                  onFail(attemptNumber, exception);
                  if (attemptNumber == attempts)
                      throw;
              }
        }

        return -1;
    }
    
    //Task e
    static void WhatDoesItPrint() {
        // Snippet 1
        Number f = () => 1;
        f += () => 2;
        f += () => 3;
        Console.WriteLine(f());
        
        // Snippet 2
        Job[] jobs = new Job[3];
        for (int i = 0; i < 3; i++)
            jobs[i] = () => Console.Write(i + " ");
        foreach (Job j in jobs) j();
        Console.WriteLine();
        
        // Snippet 3
        Job[] jobs2 = new Job[3];
        int k = 0;
        foreach (int i in new[] { 0, 1, 2 }) {
            jobs2[k] = () => Console.Write(i + " ");
            k++;
        }
        foreach (Job j in jobs2) j();
    }

    
}

public delegate bool IntCheck(int n);
public delegate int IntMap(int n);
public delegate int IntStep(int acc, int n);

public delegate bool TextCheck(string s);
public delegate string TextMap(string s);
public delegate string TextStep(string acc, string s);

public delegate int IntJob();
public delegate void FailHandler(int attempt, Exception ex);

public delegate void Notify(string msg);

public delegate int Number();
public delegate void Job();

public delegate bool NumberFilter(int n);