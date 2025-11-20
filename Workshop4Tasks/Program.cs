using System;

namespace Workshop4Tasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1_StudentDemo();
            Task2_CalculatorDemo();
            Task3_ParameterDemo();
            Task4_PlayerDemo();
            Task5_EnumAndRecordDemo();
            Task6_DebuggingDemo();
        }

        // -------------------------------
        // Task 1: Student Objects
        // -------------------------------
        static void Task1_StudentDemo()
        {
            Console.WriteLine("Task 1: Student Demo\n");

            Student s1 = new Student { name = "Saskreet", age = 21, faculty = "BSc Computing" };
            Student s2 = new Student { name = "Aarav", age = 20, faculty = "BIT" };

            Console.WriteLine("---- Student 1 ----");
            Console.WriteLine($"Name: {s1.name}\nAge: {s1.age}\nFaculty: {s1.faculty}");

            Console.WriteLine("\n---- Student 2 ----");
            Console.WriteLine($"Name: {s2.name}\nAge: {s2.age}\nFaculty: {s2.faculty}");

            Console.WriteLine($"\nCollege (Static Field): {Student.college}\n");
        }

        // -------------------------------
        // Task 2: Calculator Demo
        // -------------------------------
        static void Task2_CalculatorDemo()
        {
            Console.WriteLine("Task 2: Calculator Demo\n");

            Calculator calc = new Calculator();
            calc.PrintWelcome();

            int sum = calc.Add(10, 20);
            int product1 = calc.Multiply(5, 3);
            int product2 = calc.Multiply(7);

            Console.WriteLine($"Addition Result: {sum}");
            Console.WriteLine($"Multiplication Result (5 * 3): {product1}");
            Console.WriteLine($"Multiplication Result (7 * default 1): {product2}\n");
        }

        // -------------------------------
        // Task 3: ParameterDemo
        // -------------------------------
        static void Task3_ParameterDemo()
        {
            Console.WriteLine("Task 3: Parameter Demo\n");

            ParameterDemo demo = new ParameterDemo();

            int myNumber = 20;
            demo.Increase(ref myNumber);
            Console.WriteLine($"After Increase: {myNumber}");

            demo.GetFullName(out string fullName);
            Console.WriteLine($"Full Name: {fullName}");

            int total = demo.SumAll(5, 10, 15, 20);
            Console.WriteLine($"Sum of All Numbers: {total}\n");
        }

        // -------------------------------
        // Task 4: Player Demo
        // -------------------------------
        static void Task4_PlayerDemo()
        {
            Console.WriteLine("Task 4: Player Demo\n");

            Player p1 = new Player();
            p1.playerName = "Unknown Player";
            p1.level = 1;
            p1.health = 100;

            Player p2 = new Player("Saskreet", 10, 250);

            Console.WriteLine("--- Player 1 (Default Constructor) ---");
            Console.WriteLine($"Name: {p1.playerName}\nLevel: {p1.level}\nHealth: {p1.health}");

            Console.WriteLine("\n--- Player 2 (Parameterized Constructor) ---");
            Console.WriteLine($"Name: {p2.playerName}\nLevel: {p2.level}\nHealth: {p2.health}\n");
        }

        // -------------------------------
        // Task 5: Enum & Record Demo
        // -------------------------------
        static void Task5_EnumAndRecordDemo()
        {
            Console.WriteLine("Task 5: Enum & Record Demo\n");

            // Enum demo
            Console.Write("Enter a day (e.g., Sunday): ");
            string dayInput = Console.ReadLine().ToLower();

            DayType dayType = (dayInput == "friday" || dayInput == "saturday")
                              ? DayType.Weekend
                              : DayType.Weekday;

            Console.WriteLine($"It is: {dayType}\n");

            // Record demo
            Book book1 = new Book("C# Programming", "Saskreet Bhattarai", 799.99);
            Book book2 = book1 with { title = "Advanced C#", price = 999.99 };

            Console.WriteLine("---- Book 1 ----");
            Console.WriteLine(book1);

            var (title2, author2, price2) = book2;
            Console.WriteLine("\n---- Book 2 (Deconstructed) ----");
            Console.WriteLine($"Title: {title2}\nAuthor: {author2}\nPrice: {price2}\n");
        }

        // -------------------------------
        // Task 6: Debugging Demo
        // -------------------------------
        static void Task6_DebuggingDemo()
        {
            Console.WriteLine("Task 6: Debugging Demo\n");

            Console.Write("Enter the marks obtained: ");
            string markInput = Console.ReadLine();

            Console.Write("Enter the total marks: ");
            string totalInput = Console.ReadLine();

            if (!int.TryParse(markInput, out int marks))
            {
                Console.WriteLine("Invalid input for marks.");
                return;
            }

            if (!int.TryParse(totalInput, out int total))
            {
                Console.WriteLine("Invalid input for total marks.");
                return;
            }

            if (total == 0)
            {
                Console.WriteLine("Total marks cannot be zero.");
                return;
            }

            // Correct calculation
            double percentage = (double)marks / total * 100.0;
            Console.WriteLine($"Percentage = {percentage}%\n");
        }
    }
}
