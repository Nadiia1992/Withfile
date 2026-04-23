/*
 Завдання 3
Користувач вводить шлях до файлу. Додаток має перевернути
вміст файлу та утворити новий файл.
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

            string text = File.ReadAllText(path, Encoding.UTF8);

            char[] arr = text.ToCharArray();
            Array.Reverse(arr);

            string reversed = new string(arr);

            string newFile = "reversed.txt";

            File.WriteAllText(newFile, reversed, Encoding.UTF8);

            Console.WriteLine("Done!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}