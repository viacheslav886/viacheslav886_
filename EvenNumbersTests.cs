using System;
using System.Linq;

namespace EvenNumbersGenerator.Tests
{
    public class EvenNumbersTests
    {
        public static void RunTests()
        {
            Console.WriteLine("Running Even Numbers Generator Tests...");
            Console.WriteLine("=======================================\n");

            TestGetFirstEvenNumbers(1, new int[] { 2 });
            TestGetFirstEvenNumbers(3, new int[] { 2, 4, 6 });
            TestGetFirstEvenNumbers(5, new int[] { 2, 4, 6, 8, 10 });
            TestGetFirstEvenNumbers(0, new int[] { });
            TestGetFirstEvenNumbers(7, new int[] { 2, 4, 6, 8, 10, 12, 14 });

            Console.WriteLine("\nAll tests completed!");
        }

        private static void TestGetFirstEvenNumbers(int count, int[] expected)
        {
            try
            {
                var result = GetFirstEvenNumbers(count);
                
                bool isEqual = result.SequenceEqual(expected);
                
                if (isEqual)
                {
                    Console.WriteLine($"✓ Test passed for count={count}");
                    Console.WriteLine($"  Expected: [{string.Join(", ", expected)}]");
                    Console.WriteLine($"  Got:      [{string.Join(", ", result)}]");
                }
                else
                {
                    Console.WriteLine($"✗ Test failed for count={count}");
                    Console.WriteLine($"  Expected: [{string.Join(", ", expected)}]");
                    Console.WriteLine($"  Got:      [{string.Join(", ", result)}]");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Test crashed for count={count}: {ex.Message}");
            }
        }

        public static int[] GetFirstEvenNumbers(int count)
        {
            var result = new int[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = (i + 1) * 2;
            }
            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            EvenNumbersTests.RunTests();
        }
    }
}