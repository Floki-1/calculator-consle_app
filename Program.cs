namespace calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Basic Calculator ");

                double num1 = ReadDouble("Enter your first number:");
                string op = ReadOperator("Enter operator (+, -, *, /):");
                double num2 = ReadDouble("Enter your second number:");

                double? result = Calculate(num1, num2, op);

                if (result.HasValue)
                {
                    Console.WriteLine("Result: " + result.Value);
                }

                Console.WriteLine("Do you want to calculate again? (yes/no)");
                string again = Console.ReadLine();
                if (!again.Equals("yes", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
            }
        }

        static double ReadDouble(string prompt)
        {
            double value;
            Console.WriteLine(prompt);
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Invalid input. Please enter a valid number:");
            }
            return value;
        }

        static string ReadOperator(string prompt)
        {
            string[] validOps = { "+", "-", "*", "/" };
            Console.WriteLine(prompt);
            string op = Console.ReadLine();
            while (Array.IndexOf(validOps, op) == -1)
            {
                Console.WriteLine("Invalid operator! Please enter one of (+, -, *, /):");
                op = Console.ReadLine();
            }
            return op;
        }

        static double? Calculate(double num1, double num2, string op)
        {
            switch (op)
            {
                case "+": return num1 + num2;
                case "-": return num1 - num2;
                case "*": return num1 * num2;
                case "/":
                    if (num2 != 0)
                        return num1 / num2;
                    Console.WriteLine("Cannot divide by zero!");
                    return null;
                default:
                    Console.WriteLine("Invalid operator!");
                    return null;
            }


        }

        static string readstring(string prompt)
        {


            Console.WriteLine(prompt);
            return Console.ReadLine();
        }
}   }