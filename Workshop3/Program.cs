using System;

namespace Workshop3
{
    // ===== Task 1: Operators =====
    class Operators
    {
        public void Add(int a, int b)
        {
            Console.WriteLine("Sum: " + (a + b));
        }

        public void Subtract(int a, int b)
        {
            Console.WriteLine("Difference: " + (a - b));
        }

        public void Multiply(int a, int b)
        {
            Console.WriteLine("Product: " + (a * b));
        }

        public void Divide(int a, int b)
        {
            if (b != 0)
                Console.WriteLine("Division: " + ((double)a / b));
            else
                Console.WriteLine("Cannot divide by zero!");
        }

        public void OddEvenFinder(int number)
        {
            string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
            Console.WriteLine(result);
        }
    }

    // ===== Task 2: Null Operations =====
    class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;

            // Ternary check
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Null-Coalescing Operator
            Console.WriteLine(username ?? "Username is not available");

            // Null-Coalescing Assignment
            username ??= "NewUser";
            Console.WriteLine("Updated Username: " + username);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // ===== Task 1 =====
            Console.WriteLine("=== Task 1: Operators ===");
            Operators op = new Operators();
            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(7);

            // ===== Task 2 =====
            Console.WriteLine("\n=== Task 2: Null Operations ===");
            NullOperations nOp = new NullOperations();
            nOp.PerformNullChecks();

            // ===== Task 3: If Else Age =====
            Console.WriteLine("\n=== Task 3: If Else Age ===");
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            if (age < 13)
                Console.WriteLine("Child");
            else if (age <= 19)
                Console.WriteLine("Teenager");
            else
                Console.WriteLine("Adult");

            // ===== Task 4: Switch Day =====
            Console.WriteLine("\n=== Task 4: Switch Day ===");
            Console.Write("Enter a number (1-7): ");
            int dayNum = Convert.ToInt32(Console.ReadLine());
            switch (dayNum)
            {
                case 1: Console.WriteLine("Sunday"); break;
                case 2: Console.WriteLine("Monday"); break;
                case 3: Console.WriteLine("Tuesday"); break;
                case 4: Console.WriteLine("Wednesday"); break;
                case 5: Console.WriteLine("Thursday"); break;
                case 6: Console.WriteLine("Friday"); break;
                case 7: Console.WriteLine("Saturday"); break;
                default: Console.WriteLine("Invalid number!"); break;
            }

            // ===== Task 5: Loops =====
            Console.WriteLine("\n=== Task 5: Loops ===");
            Console.Write("Enter a number N: ");
            int N = Convert.ToInt32(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= N; i++)
                sum += i;
            Console.WriteLine("Sum from 1 to " + N + " = " + sum);

            Console.WriteLine("\nWhile loop from 1 to 20 (skip multiples of 4, stop at 15):");
            int num = 1;
            while (num <= 20)
            {
                if (num == 15) break;
                if (num % 4 == 0)
                {
                    num++;
                    continue;
                }
                Console.WriteLine(num);
                num++;
            }

            Console.WriteLine("\nSum of array elements using foreach:");
            int[] arr = { 2, 4, 6, 8, 10 };
            int arraySum = 0;
            foreach (int item in arr)
                arraySum += item;
            Console.WriteLine("Array Sum = " + arraySum);

            // ===== Task 6: Try Catch Finally =====
            Console.WriteLine("\n=== Task 6: Try Catch Finally ===");
            try
            {
                Console.Write("Enter a number: ");
                int numInput = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("You entered: " + numInput);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }

            try
            {
                Console.Write("\nEnter a password: ");
                string password = Console.ReadLine();
                if (password.Length < 6)
                    throw new Exception("Password must be at least 6 characters.");
                Console.WriteLine("Password satisfied the requirement");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
