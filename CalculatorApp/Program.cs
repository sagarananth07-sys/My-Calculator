internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("===== MY CALCULATOR =====");

        Console.Write("Enter first number: ");

        if (!double.TryParse(Console.ReadLine(), out double num1))
        {
            Console.WriteLine("Invalid input! Please enter a number.");
            return;
        }

        Console.Write("Enter second number: ");

        if (!double.TryParse(Console.ReadLine(), out double num2))
        {
            Console.WriteLine("Invalid input! Please enter a number.");
            return;
        }
        Console.WriteLine("\nChoose an operation:");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");
        Console.WriteLine("5. Remainder");

        Console.Write("Enter your choice: ");
        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Invalid choice! Please enter a number.");
            return;
        }
        if (choice == 1)
        {
            Console.WriteLine("Result: " + (num1 + num2));
        }
        else if (choice == 2)
        {
            Console.WriteLine("Result: " + (num1 - num2));
        }
        else if (choice == 3)
        {
            Console.WriteLine("Result: " + num1 * num2);
        }
        else if (choice == 4)
        {
            if (num2 != 0)
                Console.WriteLine("Result: " + num1 / num2);
            else
                Console.WriteLine("Cannot divide by zero!");
        }
        else if (choice == 5)
        {
            if (num2 != 0)
                Console.WriteLine("Remainder: " + num1 % num2);
            else
                Console.WriteLine("Cannot find remainder when dividing by zero!");
        }
        else
        {
            Console.WriteLine("Invalid choice!");
        }
    }
}