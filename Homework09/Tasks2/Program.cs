namespace Tasks2;

class Program {
    const int MaxPerSlot = 3;
    static void Main(string[] args) {
        string[] gates = { "A1", "A2", "B1", "B2" };
        string[] hours = { "06:00", "07:00", "08:00", "09:00", "10:00" };
        int[,] flights = {
            { 2, 3, 1, 0, 2 }, // A1
            { 1, 3, 3, 2, 0 }, // A2
            { 0, 2, 3, 1, 1 }, // B1
            { 3, 1, 0, 0, 2 }, // B2
        };
        // Console.WriteLine(GateTotal(flights, 1));
        // Console.WriteLine(HourTotal(flights, 3));
        
        // PrintBoard(flights, gates, hours);
        // Console.WriteLine();
        
        // Console.WriteLine("Bussiest gate: " + gates[BusiestGate(flights)] + " (" + GateTotal(flights, BusiestGate(flights)) + " flights)");
        // Console.WriteLine("Rush hour: " + hours[RushHour(flights)] + " (" + HourTotal(flights, RushHour(flights)) + " flights)");
        // Console.WriteLine("Quitsets hour: " + hours[QuietestHour(flights)] + " (" + HourTotal(flights, QuietestHour(flights)) + " flights)");
        // Console.WriteLine();
        
        // string[] Full = FullSlots(flights, gates, hours);
        // for (int i = 0; i < Full.Length; i++) {
        //     if (Full[i + 1] == null!) {
        //         Console.Write(Full[i]);
        //         break;
        //     }
        //     Console.Write(Full[i] + ", ");
        // }
        // Console.WriteLine();
        
        // string[] Idle = IdleSlots(flights, gates, hours);
        // for (int i = 0; i < Idle.Length; i++) {
        //     if (Idle[i + 1] == null!) {
        //         Console.Write(Idle[i]);
        //         break;
        //     }
        //     Console.Write(Idle[i] + ", ");
        // }
        // Console.WriteLine("\n");
        
        // Console.WriteLine(AssignFlight(flights, gates, 1));
        // Console.WriteLine(AssignFlight(flights, gates, 1));
        // Console.WriteLine(AssignFlight(flights, gates, 1));
        // Console.WriteLine(AssignFlight(flights, gates, 1));
        // Console.WriteLine();
        
        //int[,] arr = Transpose(flights);
    }
    
    //Tasks a
    static int GateTotal(int[,] flights, int gate) {
        int sum = 0;
        for (int column = 0; column < flights.GetLength(1); column++)
            sum += flights[gate, column];
        return sum;
    }

    static int HourTotal(int[,] flights, int hour) {
        int sum = 0;
        for (int row = 0; row < flights.GetLength(0); row++)
            sum += flights[row, hour];
        return sum;
    }
    
    //Task b
    static void PrintBoard(int[,] flights, string[] gates, string[] hours) {
        if (gates.Length != flights.GetLength(0))
            throw new ArgumentException();
        Console.Write("       ");
        for (int i = 0; i < hours.Length; i++) {
            Console.Write($"{hours[i]}  ");  
        }

        Console.WriteLine("    |   Total");
        for (int row = 0; row < flights.GetLength(0); row++) {
            Console.Write(gates[row] + "         ");
            for (int column = 0; column < flights.GetLength(1); column++)
                Console.Write(flights[row, column] + "      ");
            Console.WriteLine($"|       {GateTotal(flights, row)}");
        }
        Console.WriteLine("________________________________________________________");
        Console.Write("Total      ");
        int sum = 0;
        for (int i = 0; i < hours.Length; i++) {
            Console.Write($"{HourTotal(flights, i)}      ");
            sum += HourTotal(flights, i);
        }

        Console.Write($"|      {sum}");
        Console.WriteLine();
    }   
    
    //Tasks c
    static int BusiestGate(int[,] flights) {
        int max = GateTotal(flights, 0);
        int index = 0;
        for (int row = 1; row < flights.GetLength(0); row++) {
            if (GateTotal(flights, row) > max) {
                max = GateTotal(flights, row);
                index = row;
            }
        }

        return index;
    }

    static int RushHour(int[,] flights) {
        int max = HourTotal(flights, 0);
        int index = 0;
        for (int column = 1; column < flights.GetLength(1); column++) {
            if (HourTotal(flights, column) > max) {
                max = HourTotal(flights, column);
                index = column;
            }
        }

        return index;
    }
    
    static int QuietestHour(int[,] flights) {
        int min = HourTotal(flights, 0);
        int index = 0;
        for (int column = 1; column < flights.GetLength(1); column++) {
            if (HourTotal(flights, column) < min) {
                min = HourTotal(flights, column);
                index = column;
            }
        }

        return index;
    }
    
    //Tasks d
    static string[] FullSlots(int[,] flights, string[] gates, string[] hours) {
        string[] arr = new string[flights.Length];
        int count = 0;
        for (int row = 0; row < flights.GetLength(0); row++) {
            for (int column = 0; column < flights.GetLength(1); column++) {
                if (flights[row, column] == MaxPerSlot) {
                    arr[count] = $"{gates[row]} at {hours[column]}";
                    count++;
                }
            }
        }

        return arr;
    }

    static string[] IdleSlots(int[,] flights, string[] gates, string[] hours) {
        string[] arr = new string[flights.Length];
        int count = 0;
        for (int row = 0; row < flights.GetLength(0); row++) {
            for (int column = 0; column < flights.GetLength(1); column++) {
                if (flights[row, column] == 0) {
                    arr[count] = $"{gates[row]} at {hours[column]}";
                    count++;
                }
            }
        }
        
        return arr;
    }
    
    //Task e
     static string? AssignFlight(int[,] flights, string[] gates, int hour) {
         if (hour < 0 || hour > 4)
             throw new ArgumentOutOfRangeException();
         int minVal = 3;
         int Row = 0;
         for (int row = 0; row < flights.GetLength(0); row++) {
             if (flights[row, hour] < minVal) {
                 minVal = flights[row, hour];
                 Row = row;
             }
         }

         if (minVal == 3)
             return null;
         flights[Row, hour]++;
         return gates[Row];
     }
     
     //Bonus)))
     static int[,] Transpose(int[,] flights) {
         int[,] NewFlights = new int[flights.GetLength(1), flights.GetLength(0)];
         for (int row = 0; row < NewFlights.GetLength(0); row++) {
             for (int column = 0; column < NewFlights.GetLength(1); column++)
                 NewFlights[row, column] = flights[column, row];
         }

         return NewFlights;
     }
}