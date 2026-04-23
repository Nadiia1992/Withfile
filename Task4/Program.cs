/*
 Завдання 4
У файлі міститься 100000 цілих чисел. Додаток повинен
проаналізувати файл і відобразити статистику по ньому:
• кількість додатних чисел;
• кількість від'ємних чисел;
• кількість двозначних чисел;
• кількість п'ятизначних чисел.
Крім цього, додаток має створити окремі файли з цими числами
(додатні, від'ємні тощо).

 */

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            Console.Write("Input file path: ");
            string path = Console.ReadLine();

            string[] data = File.ReadAllLines(path);

            int positive = 0;
            int negative = 0;
            int twoDigit = 0;
            int fiveDigit = 0;

            string posFile = "positive.txt";
            string negFile = "negative.txt";
            string twoFile = "twodigit.txt";
            string fiveFile = "fivedigit.txt";

            foreach (string item in data)
            {
                if (int.TryParse(item, out int num))
                {
                    
                    if (num > 0)
                    {
                        positive++;
                        File.AppendAllText(posFile, num + "\n");
                    }

                    
                    if (num < 0)
                    {
                        negative++;
                        File.AppendAllText(negFile, num + "\n");
                    }

                    
                    if (Math.Abs(num) >= 10 && Math.Abs(num) <= 99)
                    {
                        twoDigit++;
                        File.AppendAllText(twoFile, num + "\n");
                    }

                    
                    if (Math.Abs(num) >= 10000 && Math.Abs(num) <= 99999)
                    {
                        fiveDigit++;
                        File.AppendAllText(fiveFile, num + "\n");
                    }
                }
            }

            Console.WriteLine("Statistics:");
            Console.WriteLine($"Positive: {positive}");
            Console.WriteLine($"Negative: {negative}");
            Console.WriteLine($"Two-digit: {twoDigit}");
            Console.WriteLine($"Five-digit: {fiveDigit}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
