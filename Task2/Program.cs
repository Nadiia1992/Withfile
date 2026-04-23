/*
 Завдання 2
 Створіть додаток "Модератор". Користувач вводить шлях до файлу
 з текстом і до файлу зі словами для модерування. За підсумками роботи
 додатка всі слова для модерування у вихідному файлі мають бути
 замінені на *.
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
            Console.WriteLine("Input way to file: ");
            string filename = Console.ReadLine();

            Console.WriteLine("Input way to file with words: ");
            string filewords = Console.ReadLine();

            string text = File.ReadAllText(filename, Encoding.UTF8);
            string[] filew = File.ReadAllLines(filewords, Encoding.UTF8);

            int count = 0;

            foreach (string word in filew)
            {
                string stars = new string('*', word.Length);

                    while (text.Contains(word))
                    {
                        text = text.Replace(word, stars);
                        count++;
                    }
                
            }

            File.WriteAllText(filename, text, Encoding.UTF8);

            Console.WriteLine($"Replaced words: {count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}