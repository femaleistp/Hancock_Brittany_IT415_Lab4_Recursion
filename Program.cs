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
        static void Main(string[] args)
        {
            Console.WriteLine("== IT415 Lab 4: Practicing Recursion ==");
            Console.WriteLine();
            Console.WriteLine("-- Factorial Tests --");
            Console.WriteLine($"Factorial(0) = {Factorial(0)} (expected 1)");
            Console.WriteLine($"Factorial(0) = {Factorial(5)} (expected 120)");
            Console.WriteLine();

        }
    }
}
