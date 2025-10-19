namespace Hancock_Brittany_IT415_Lab4_Recursion
{
    public class Program
    {
        /// <summary>
        /// Calculates the factorial of a non-negative integer n using recursion.
        /// </summary>
        /// <param name="n">Non-negative integer</param>
        /// <returns>Factorial of n</returns>
        /// <exception cref="ArgumentException">Thrown when n is negative</exception>
        /// <remarks>Complexity time O(n) and space O(n)</remarks>
        static int Factorial(int n)
        {
            // Input validation
            if (n<0)
            {
                throw new ArgumentException("Input must be a non-negative integer.");
            }

            // Base case
            if (n == 0)
            {
                return 1;
            }

            // Recursive case
            return n * Factorial(n - 1);
        }

        /// <summary>
        /// Calculates the nth Fibonacci number using recursion.
        /// </summary>
        /// <param name="n">Non-negative integer</param>
        /// <returns>The nth Fibonacci number</returns>
        /// <exception cref="ArgumentException">>Thrown when n is negative</exception>
        /// <remarks>Complexity time O(2^n) and space O(n)</remarks>
        static int Fibonacci(int n)
        {
            // Input validation 
            if (n < 0)
            { 
                throw new ArgumentException("Input must be a non-negative integer.");
            }

            // Base cases
            if (n == 0)
            {
                return 0;
            }
            else if (n == 1)
            {
                return 1;
            }

            // Recursive case
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("== IT415 Lab 4: Practicing Recursion ==");
            Console.WriteLine();
            Console.WriteLine("-- Factorial Tests --");
            Console.WriteLine($"Factorial(0) = {Factorial(0)} (expected 1)");
            Console.WriteLine($"Factorial(0) = {Factorial(5)} (expected 120)");
            Console.WriteLine();

            Console.WriteLine("-- Fibonacci Tests --");
            Console.WriteLine($"Fibonacci(0) = {Fibonacci(0)} (expected 0)");
            Console.WriteLine($"Fibonacci(1) = {Fibonacci(1)} (expected 1)");
            Console.WriteLine($"Fibonacci(7) = {Fibonacci(7)} (expected 13)");
            Console.WriteLine();


        }
    }
}
