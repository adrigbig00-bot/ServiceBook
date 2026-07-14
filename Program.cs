using System;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Threading;
using UchebaPoBiblii;

namespace UchebProgramm
{
    class Program
    {
        static void Main(string[] args)
        {
          while(true)
          {
              Console.Title = "Сервис печатных и электронных книг";
              Console.ForegroundColor = ConsoleColor.Magenta;
              Console.WriteLine("1. Добавить книгу\n2. Добавить электронную книгу\n3. Показать все книги\n4. Удалить книгу по названию\n5. Выход");

              Console.Write("Введите цифру того действия, которое хотите сделать: ");
                Console.ForegroundColor = ConsoleColor.Blue;
                string num = Console.ReadLine();

                switch (num)
                {
                    case "1":
                        Library.Zapolnenie(num);
                        break;
                    case "2":
                        Library.Zapolnenie(num);
                        break;
                    case "3":
                        Library.PrintAll();
                        break;
                    case "4":
                        Library.Remove();
                        break;
                    case "5":
                        Library.Quit();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Beep();
                        Console.WriteLine("Ошибка! Неизвестное значение!");
                        break;
                }
            }
        }
    }
}
