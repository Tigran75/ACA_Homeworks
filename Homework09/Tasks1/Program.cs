namespace Tasks1;

class Program {
    static void Main(string[] args) {
        int[] changes = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };
        int[] levelScores = { 73, 74, 75, 71, 69, 72, 76, 73 };
        int[] array = { 1, 2, 3, 4, 5, 6, 7 };
        int[] sorted = { 1, 1, 2, 3, 3, 3, 4 };
        
        //Console.WriteLine($"Best streak: {Beststreak(changes, out int start, out int end)} | Start: {start} | End: {end}");
        //RotateRight(array, 3);
        //DaysUntilBetter(levelScores);
        //int a = RemoveDuplicates(sorted);
        
    }
    
    //Tasks a
    static int Beststreak(int[] arr, out int start, out int end) {
        if (arr.Length == 0)
            throw new ArgumentException();
        int current = arr[0];
        int best = arr[0];
        int tempStart = 0;
        start = 0;
        end = 0;
        for (int i = 1; i < arr.Length; i++) {
            if (current < 0) {
                current = arr[i];
                tempStart = i;
            }
            else 
                current += arr[i]; 
            
            if (current > best) { 
                best = current;
                start = tempStart;
                end = i;
            }
        }

        return best;
    }
    
    //Tasks b
    static void RotateRight(int[] arr, int k) {
        if (arr.Length == 0 || k < 0)
            throw new ArgumentException();
        if (k == arr.Length) 
            return;
        if (k > arr.Length) 
            k %= arr.Length;

        Reverse(arr, 0, arr.Length-1);
        Reverse(arr, 0, k-1);
        Reverse(arr, k, arr.Length-1);
    }

    static void Reverse(int[] arr, int from, int to) {
        if (arr.Length == 0 || from < 0 || to >= arr.Length || from >= to)
            return;

        while (from < to) {
            (arr[from], arr[to]) = (arr[to], arr[from]);
            from++;
            to--;
        }
    }

    //Task c
    static int[] DaysUntilBetter(int[] scores) {
        int[] result = new int[scores.Length];
        if (scores.Length == 0) return result;
        int[] stack = new int[scores.Length];
        int top = 0;
        
        for (int i = 0; i < scores.Length; i++) {
            while (top > 0 && scores[i] > scores[stack[top - 1]]) {
                top--;
                int prevDay = stack[top];
                result[prevDay] = i - prevDay;
            }
            stack[top] = i;
            top++;
        }

        return result;
    }
    
    //Bonus)))
    static int RemoveDuplicates(int[] sorted) {
        int counter = 1;
        int current = sorted[0];
        for (int i = 1; i < sorted.Length; i++) {
            if (sorted[i] != current) {
                sorted[counter] = sorted[i];
                current = sorted[i];
                counter++;
            }
        }

        return counter;
    }
}