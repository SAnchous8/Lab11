using System;
using System.IO;

namespace Компилятор
{
    static class InputOutputTests
    {
        private static string CreateTestFile(string fileName, string content)
        {
            string filePath = AppDomain.CurrentDomain.BaseDirectory + fileName;
            File.WriteAllText(filePath, content);
            return filePath;
        }

        private static void TestLexicalAnalyzer()
        {
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║   ТЕСТ ЛЕКСИЧЕСКОГО АНАЛИЗАТОРА    ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            string content =
                "program example;\n" +
                "var a, b, c : integer;\n" +
                "begin\n" +
                "  a := 10;\n" +
                "  b := 20;\n" +
                "  c := a + b * 2;\n" +
                "end.";

            string filePath = CreateTestFile("test_lexer.pas", content);
            InputOutput.OpenFile(filePath);

            Console.WriteLine("Исходный код:\n");

            string[] lines = content.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string lineNum = (i + 1).ToString();
                while (lineNum.Length < 4)
                {
                    lineNum = " " + lineNum;
                }
                Console.WriteLine(lineNum + " " + lines[i]);
            }

            Console.WriteLine("\n=== ЛЕКСИЧЕСКИЙ АНАЛИЗ ===\n");

            LexicalAnalyzer lexer = new LexicalAnalyzer();
            byte sym;

            do
            {
                sym = lexer.NextSym();

                if (sym != 0)
                {
                    Console.Write("  Код: " + sym.ToString().PadLeft(3));
                    Console.Write(" | Позиция: строка " + lexer.Token.LineNumber + ", символ " + lexer.Token.CharNumber);

                    if (sym == 2)
                    {
                        Console.Write(" | Идентификатор: " + lexer.AddrName);
                    }
                    else if (sym == 15)
                    {
                        Console.Write(" | Целое: " + lexer.NmbInt);
                    }
                    else if (sym == 82)
                    {
                        Console.Write(" | Вещественное: " + lexer.NmbFloat);
                    }

                    Console.WriteLine();
                }

            } while (sym != 0);

            lexer.PrintOutputCodesByLine();
            InputOutput.CloseFile();
        }

        private static void TestLexerWithErrors()
        {
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║   ТЕСТ ЛЕКСИЧЕСКОГО АНАЛИЗАТОРА    ║");
            Console.WriteLine("║        С ОШИБКАМИ                  ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            string content =
                "program test;\n" +
                "var x : integer;\n" +
                "begin\n" +
                "  x := 999999;\n" +
                "  x := @;\n" +
                "end.";

            string filePath = CreateTestFile("test_lexer_errors.pas", content);
            InputOutput.OpenFile(filePath);

            Console.WriteLine("Исходный код:\n");

            string[] lines = content.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string lineNum = (i + 1).ToString();
                while (lineNum.Length < 4)
                {
                    lineNum = " " + lineNum;
                }
                Console.WriteLine(lineNum + " " + lines[i]);
            }

            Console.WriteLine("\n=== ЛЕКСИЧЕСКИЙ АНАЛИЗ ===\n");

            LexicalAnalyzer lexer = new LexicalAnalyzer();
            byte sym;

            do
            {
                sym = lexer.NextSym();

                if (sym != 0)
                {
                    Console.Write("  Код: " + sym.ToString().PadLeft(3));
                    Console.Write(" | Позиция: строка " + lexer.Token.LineNumber + ", символ " + lexer.Token.CharNumber);

                    if (sym == 2)
                    {
                        Console.Write(" | Идентификатор: " + lexer.AddrName);
                    }
                    else if (sym == 15)
                    {
                        Console.Write(" | Целое: " + lexer.NmbInt);
                    }

                    Console.WriteLine();
                }

            } while (sym != 0);

            Console.WriteLine("\n--- ДЕТАЛЬНЫЙ ВЫВОД (как в исходном задании) ---\n");

            InputOutput.CloseFile();
            InputOutput.OpenFile(filePath);

            LexicalAnalyzer lexer2 = new LexicalAnalyzer();
            byte sym2;

            do
            {
                sym2 = lexer2.NextSym();
            } while (sym2 != 0);

            lexer2.PrintOutputCodesByLine();
            InputOutput.CloseFile();
        }

        public static void RunAllTests()
        {
            TestLexicalAnalyzer();
            TestLexerWithErrors();
            Console.WriteLine("\n=== Все тесты завершены ===");
        }
    }
}