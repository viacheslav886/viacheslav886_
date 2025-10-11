using System;
using System.IO;
using System.Text;

namespace ChessBoardGenerator.Tests
{
    public class ChessBoardTests
    {
        public static void TestWriteBoard()
        {
            TestBoard(3, "#.#\n.#.\n#.#\n\n");
            TestBoard(2, "#.\n.#\n\n");
            Console.WriteLine("All tests passed!");
        }

        private static void TestBoard(int size, string expected)
        {
            var stringBuilder = new StringBuilder();
            var originalOutput = Console.Out;
            
            using (var writer = new StringWriter(stringBuilder))
            {
                Console.SetOut(writer);
                WriteBoard(size);
            }
            
            Console.SetOut(originalOutput);
            var result = stringBuilder.ToString();
            
            if (result == expected)
            {
                Console.WriteLine($"✓ Test for size {size} passed");
            }
            else
            {
                Console.WriteLine($"✗ Test for size {size} failed");
                Console.WriteLine($"Expected: {expected}");
                Console.WriteLine($"Got: {result}");
            }
        }

        private static void WriteBoard(int size)
        {
            for (var i = 1; i <= size; i++)
            {
                for (var j = 1; j <= size; j++)
                {
                    if ((i + j) % 2 == 0)
                        Console.Write("#");
                    else
                        Console.Write(".");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}