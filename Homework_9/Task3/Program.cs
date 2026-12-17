namespace Task3;

class Program {
    static void Main(string[] args) {
        int[][] mountain =
        {
            new[] { 2 },
            new[] { 3, 4 },
            new[] { 6, 5, 7 },
            new[] { 4, 1, 8, 3 },
        };
        string[] students = { "Anna", "Bob", "Carl", "Dina" };
        int[][] grades =
        {
            new[] { 90, 85, 77 },
            new[] { 60 },
            new int[0], // Carl is new, no grades yet
            new[] { 100, 95, 98, 91 },
        };

        int[][] jagged = {
            new[] { 5, 9, 10 },
            new[] { 100, 130, 132, 450 },
            new[] { 1, 5, 8 },
            new[] { 70, 200 }
        };

        //Pascal(5);
        //Console.WriteLine(MinPathDown(mountain));
        //int[] minPath = MinPath(mountain);
        //AverageGrades(students, grades);
        //int[] sorted = ToOneArray(jagged);
    }

    
    //Task a
    static int[][] Pascal(int rows) {
        int[][] jagged = new int[rows][];
        for (int i = 0; i < jagged.Length; i++)
            jagged[i] = new int[i + 1];
        for (int row = 0; row < jagged.Length; row++) {
            for (int i = 0; i < jagged[row].Length; i++) {
                if(i == 0 || i == jagged[row].Length-1)
                    jagged[row][i] = 1;
                else
                    jagged[row][i] = jagged[row - 1][i] + jagged[row - 1][i - 1];
            }
        }

        for (int row = 0; row < jagged.Length; row++) {
            for (int i = 0; i < jagged[row].Length; i++)
                Console.Write(jagged[row][i] + " ");
            Console.WriteLine();
        }

        return jagged;
    }
    
    //Task b
    static int[][] Sums(int[][] m) {
        int[][] sums = new int[m.Length][];
        for (int row = m.Length-1; row >= 0; row--) {
            sums[row] = new int[m[row].Length];
            for (int j = 0; j < m[row].Length; j++) {
                if (row == m.Length-1)
                    sums[row][j] = m[row][j];
                else
                    sums[row][j] = m[row][j] + Math.Min(sums[row + 1][j], sums[row + 1][j + 1]);
            }
        }

        return sums;
    }
    static int MinPathDown(int[][] m) {
        int[][] sums = Sums(m);
        return sums[0][0];
    }

    static int[] MinPath(int[][] m) {
        int[][] sums = Sums(m);
        int[] minPath = new int[m.Length];
        int column = 0;

        for (int row = 0; row < m.Length; row++) {
            minPath[row] = m[row][column];
            if (row < m.Length - 1 && sums[row + 1][column + 1] < sums[row + 1][column])
                column++;
        }

        return minPath;
    }
    
    //Task c
    static void AverageGrades(string[] students, int[][] grades) {
        double? max = null;
        string best = "";
        double? max2 = null;
        string best2 = "";
        for (int row = 0; row < grades.Length; row++) {
            int sum = 0;
            Console.Write(students[row]);
            if (grades[row].Length == 0) {
                Console.WriteLine(": No grades");
                continue;
            }

            for (int i = 0; i < grades[row].Length; i++)
                sum += grades[row][i];

            double avg = (double)sum / grades[row].Length;
            Console.WriteLine($": {avg:F2}");
            if (max == null || avg > max.Value) {
                max = avg;
                best = students[row];
            }
            else if (avg == max.Value && max2 == null) {
                max2 = avg;
                best2 = students[row];
            }
        }

        if (max == null)
            Console.WriteLine("No best average");
        else if (max2 != null && max == max2)
            Console.WriteLine($"Best averages: {best} ({max:F2}) , {best2} ({max2:F2})");
        else
            Console.WriteLine($"Best average: {best} ({max:F2})");
    }

    //Bonus))))))
    static int[] ToOneArray(int[][] jagged) {
        int sum = 0;
        for (int row = 0; row < jagged.Length; row++)
            sum += jagged[row].Length;

        int[] sorted = new int[sum];
        int[] pos = new int[jagged.Length];

        for (int i = 0; i < sum; i++) {
            int min = int.MaxValue;
            int minRow = -1;

            for (int row = 0; row < jagged.Length; row++) {
                if (pos[row] < jagged[row].Length && jagged[row][pos[row]] < min) {
                    min = jagged[row][pos[row]];
                    minRow = row;
                }
            }

            sorted[i] = min;
            pos[minRow]++;
        }

        return sorted;
    }
}