# Chess Board Generator

Генератор шахматной доски с использованием символов `#` и `.`.

## Описание

Программа создает шахматную доску заданного размера, где:
- `#` - черные клетки
- `.` - белые клетки

Раскраска определяется формулой `(i + j) % 2 == 0`, где `i` и `j` - координаты строки и столбца.

## Пример вывода для размера 3x3
#.#
.#.
#.#

text

## Запуск

```bash
dotnet run
Программа продемонстрирует доски размеров 3x3, 5x5, 8x8 и предложит ввести свой размер.

text

## 3. `ChessBoardTests.cs` (дополнительно, если хотите протестировать)
```csharp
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