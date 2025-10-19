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

        /// <summary>
        /// Calculates the sum of all elements in an integer array using recursion.
        /// </summary>
        /// <param name="arr">an integer array</param>
        /// <param name="index">an index to start summing from</param>
        /// <returns>The sum of all elements in the array</returns>
        /// <exception cref="ArgumentNullException">>Thrown when arr is null</exception>
        /// <remarks>Complexity time O(n) and space O(n)</remarks>
        static int SumArray(int[] arr, int index)
        {
            // Input validation
            if (arr == null)
            {
                throw new ArgumentNullException(nameof(arr));
            }

            // Base case
            if (index == arr.Length)
            {
                return 0;
            }

            // Recursive case
            return arr[index] + SumArray(arr, index + 1);
        }

        /// <summary>
        /// Determines if a target integer exists in an integer array using recursion.
        /// </summary>
        /// <param name="arr">an integer array</param>
        /// <param name="index">an index to start searching from</param>
        /// <param name="target">the target integer to search for</param>
        /// <returns>True if the target exists in the array, otherwise false</returns>
        /// <exception cref="ArgumentNullException">>Thrown when arr is null</exception>
        /// <remarks>Complexity time O(n) and space O(n)</remarks>
        static bool Contains(int[] arr, int index, int target)
        {
            // Input validation
            if (arr == null)
            { 
                throw new ArgumentNullException(nameof(arr));
            }

            // Base case
            if (index == arr.Length)
            {
                return false;
            }

            // Recursive case
            if (arr[index] == target)
            {
                return true;
            }
            // Continue searching in the rest of the array
            return Contains(arr, index + 1, target);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("== IT415 Lab 4: Practicing Recursion ==");
            Console.WriteLine();
            Console.WriteLine("-- Factorial Tests --");
            Console.WriteLine($"Factorial(0) = {Factorial(0)} (expected 1)");
            Console.WriteLine($"Factorial(5) = {Factorial(5)} (expected 120)");
            Console.WriteLine();

            Console.WriteLine("-- Fibonacci Tests --");
            Console.WriteLine($"Fibonacci(0) = {Fibonacci(0)} (expected 0)");
            Console.WriteLine($"Fibonacci(1) = {Fibonacci(1)} (expected 1)");
            Console.WriteLine($"Fibonacci(7) = {Fibonacci(7)} (expected 13)");
            Console.WriteLine();

            Console.WriteLine("-- SumArray Tests --");
            int[] array1 = { };
            int[] array2 = { 1, 2, 3 };
            Console.WriteLine($"SumArray([]) = {SumArray(array1, 0)} (expected 0)");
            Console.WriteLine($"SumArray([1,2,3]) = {SumArray(array2, 0)} (expected 6)");
            Console.WriteLine();

            Console.WriteLine("-- Contains Tests --");
            int[] c1 = {3, 5, 7, 9 };
            Console.WriteLine($"Contains([3,5,7,9], 0, 7) = {Contains(c1, 0, 7)} (expected True)");
            Console.WriteLine($"Contains([3,5,7,9], 0, 4) = {Contains(c1, 0, 4)} (expected False)");
            Console.WriteLine();
        }
    }
}
