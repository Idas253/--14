using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14Л
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите путь к файлу");

            string путь = Console.ReadLine(); // C:\\Users\\perde\\source\\repos\\TextbyLab.txt

            string вывод = File.ReadAllText(путь); // Читаем файл по пути, котоырй мы указываем в скобках

            Console.WriteLine($"Текст файла: {вывод}");

            string создать = @"";

            try
            {
                File.WriteAllText(создать/*(1)*/, вывод /*(2)*/); // создаем файл по пути сверху(1) и записываем туда информацию из 1 файла (2)

                Console.WriteLine("Текстовый файл успешно создан и заполнен");
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
