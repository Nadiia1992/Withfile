/*
Завдання 1
Користувач вводить із клавіатури слово для пошуку у файлі та
слово для заміни. Додаток повинен змінити всі входження шуканого
слова на слово для заміни. Статистику роботи додатка потрібно
відобразити на екран.
*/

using System;
using System.Text;
using System.IO;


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

            StreamReader sr = new StreamReader(filename, Encoding.UTF8);

            string str;

            Console.WriteLine("Input word you want to replace from file: ");
            string word1 = Console.ReadLine();

            Console.WriteLine("Input new word to replace: ");
            string word2 = Console.ReadLine();

            string result = "";
            int count = 0;

            while ((str = sr.ReadLine()) != null)
            {
                string[] words = str.Split(' ');

                for (int i = 0; i < words.Length; i++)
                {
                    if (words[i] == word1)
                    {
                        words[i] = word2;
                        count++;
                    }
                }
                result += string.Join(" ", words) + "\n";
            }

            sr.Close();


            File.WriteAllText(filename, result);
            Console.WriteLine($"Replaced {count} times");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
