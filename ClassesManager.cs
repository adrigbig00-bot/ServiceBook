using System;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters;
using System.Threading;

namespace UchebaPoBiblii
{
    class UserAccount
    {
        private string _username;

        public string Username
        {
            get { return _username; }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length >= 3)
                {
                    _username = value;
                }
                else
                {
                    Console.WriteLine("Имя пустое или меньше 3 символов!");
                }
            }
        }

        private decimal _balance;

        public decimal Balance
        {
            get { return _balance; }
            set
            {
                if (value >= 0)
                {
                    _balance = value;
                }
                else
                {
                    Console.WriteLine("Баланс не может быть отрицательным!");
                }
            }
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine("Успешное пополнение! Ваш баланс: " + Balance);
            }
            else
            {
                Console.WriteLine("Ошибка! Таким образом пополнять баланс нельзя!");
            }
        }
        public bool Withdraw(decimal amount)
        {

            if (amount <= 0)
            {
                Console.WriteLine("Сумма должна быть больше 0!");
                return false;
            }
            else if (amount > Balance)
            {
                Console.WriteLine("Недостаточно средств, чтобы вывести их!");
                return false;
            }
            else
            {
                Balance -= amount;
                Console.WriteLine("Успешное снятие! Ваш баланс: " + Balance);
                return true;
            }
        }
        public void SetUsername(string name)
        {
            Username = name;
        }
        public void SetBalance(decimal balance)
        {
            Balance = balance;
        }
        public void ShowInfo()
        {
            Console.WriteLine("Ваше имя: " + Username);
            Console.WriteLine("Ваш баланс: " + Balance);
        }
    }

    //public Constructor() : this(10, 3, 8) { } // Данная конструкция сработает, если при объявлении объекта значения не были указаны(Constructor balance = new Constructor();)
    
    class Calculation
    {
        public double FirstNumber { get; set; }
        public double SecondNumber { get; set; }
        public double result { get; set; }

        List<string> History = new List<string>();

        int i = 1;
        public void Calculate()
        {
            Console.Title = "Калькулятор";
            while (true)
            {
                Console.WriteLine("Введите первое число: ");
                string first = Console.ReadLine();
                if (CheckExit(first)) return;
                if (HistoryCalcut(first)) continue;
                if (double.TryParse(first, out double num1))
                {
                    FirstNumber = num1;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода!");
                    continue;
                }

                Console.WriteLine("Введите второе число: ");
                string second = Console.ReadLine();
                if (CheckExit(second)) return;
                if (HistoryCalcut(second)) continue;
                if (double.TryParse(second, out double num2))
                {
                    SecondNumber = num2;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода!");
                    continue;
                }
                Console.WriteLine("Выберите операцию (+, -, *, /): ");
                string oper = Console.ReadLine();
                if (CheckExit(oper)) return;
                if (HistoryCalcut(oper)) continue;

                switch (oper)
                {
                    case "*":
                        double resMult = FirstNumber * SecondNumber;
                        result = resMult;
                        break;
                    case "+":
                        double resPlus = FirstNumber + SecondNumber;
                        result = resPlus;
                        break;
                    case "-":
                        double resMinus = FirstNumber - SecondNumber;
                        result = resMinus;
                        break;
                    case "/":
                        double resDivide = FirstNumber / SecondNumber;
                        result = resDivide;
                        break;
                    default:
                        Console.WriteLine("Неизвестное значение!");
                        continue;
                }
                Thread.Sleep(800);
                Console.WriteLine("Результат: " + result);
                string Operation = i + ") " + FirstNumber + " " + oper + " " + SecondNumber + " = " + result;
                History.Add(Operation);
                i += 1;
            }
        }
        bool CheckExit(string input)
        {
            if (input.Equals("Выйти", StringComparison.OrdinalIgnoreCase))
            {
                Thread.Sleep(300);
                Console.WriteLine("Выход из калькулятора. Спасибо за пользование приложением:)");
                return true;
            }
            return false;
        }

        bool HistoryCalcut(string input)
        {
            if (input.Equals("История", StringComparison.OrdinalIgnoreCase))
            {
                Thread.Sleep(500);
                Console.WriteLine("История вычислений на калькуляторе:");
                foreach (string primer in History)
                {
                    Console.WriteLine(primer);
                }
                return true;
            }
            return false;
        }
    }
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }

        public Book(string title, string author, int year, int pages)
        {
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;
        }
        public virtual string GetInfo() // Виртальный метод, который будет переопределять EBook, но при вызове Book будет этот метод
        {
            return $"{Title} - {Author}({Year}), {Pages} страниц";
        }
    }
    class EBook : Book
    {
        public double fileSizeMb { get; set; }

        public EBook(string title, string author, int year, int pages, double filesizeMb) : base(title, author, year, pages) // Передаём в конструкторе наследованные значения родителю, а новое записываем
        {
            this.fileSizeMb = filesizeMb;
        }
        public override string GetInfo() // Переопределённый метод, который изменяется при вызове Ebook 
        {
            return $"{Title} - {Author}({Year}), {Pages} страниц, {fileSizeMb} МБ";
        }
    }

    class Library
    {
        private static List<Book> books = new List<Book>();

        private static int count = 0; // Количество книг
        private const int maxBooks = 5;
        public static void Add(Book book)
        {
            if (book != null)
            {
                books.Add(book);
            }
        }
        public static void Remove()
        {
            Console.Write("Напишите название книги, чтобы её удалить: ");
            string title = Console.ReadLine();
            Book bookToRemove = null;
            foreach (Book book in books)
            {
                if (book.Title == title)
                {
                    bookToRemove = book;
                    break;
                }
            }
            if (bookToRemove != null)
            {
                books.Remove(bookToRemove);
                Thread.Sleep(800);
                Console.WriteLine("Книга была успешно удалена!");
            }
            else
            {
                Console.WriteLine("Книга не найдена!");
            }
        }
        public static void Quit()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Завершение работы программы. До свидания!");
            Thread.Sleep(1500);
            Console.ForegroundColor = ConsoleColor.White;
        }
        
        public static void PrintAll()
        {
            
            Console.WriteLine("===== Список книг =====");
            int number = 1;
            foreach(Book book in books)
            {
                Console.WriteLine($"{number}. {book.GetInfo()}");
                number++;
            }
        }
            public static void Zapolnenie(string number)
            {
                if (books.Count >= maxBooks)
                {
                    Console.WriteLine("Создано слишком много книг(5 максимум)!");
                    return;
                }

                Book book = null;

                Console.Write("Введите название книги: ");
                string title = Console.ReadLine();

                Console.Write("Введите автора книги: ");
                string author = Console.ReadLine();

                Console.Write("Введите год книги: ");
                string yearInput = Console.ReadLine();
                int year;
                while (!int.TryParse(yearInput, out year)) // Пока пользователь допускает ошибки - пишется определённое сообщение(пока нельзя запарсить yearInput делаем то то)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Beep();
                    Console.WriteLine("Ошибка! Год должен быть числом!");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("Введите год книги: ");
                    yearInput = Console.ReadLine();
                }

                Console.Write("Введите количество страниц книги: ");
                string pagesInput = Console.ReadLine();
                int pages;
                while (!int.TryParse(pagesInput, out pages))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Beep();
                    Console.WriteLine("Ошибка! Количество страниц должно быть числом!");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("Введите количество страниц книги: ");
                    pagesInput = Console.ReadLine();
                }

                if (number == "2")
                {
                    Console.Write("Введите вес книги(МБ): ");
                    string mbInput = Console.ReadLine();
                    int mb;
                    while (!int.TryParse(mbInput, out mb))
                    {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Beep();
                    Console.WriteLine("Ошибка! Вес книги должен быть числом!");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("Введите вес книги: ");
                        mbInput = Console.ReadLine();
                    }
                    book = new EBook(title, author, year, pages, mb); // Чтобы не произошло ошибки, убираем этот блок кода из цикла while. Иначе - пока пользователь не допустит ошибку, книга сохранятся не будет
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Электронная книга была успешно добавлена!");
                }
                if (number == "1")
                {
                    book = new Book(title, author, year, pages);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Книга была успешно добавлена!");
                }
                Add(book);
                book = null;
                Thread.Sleep(500);
            }
    }
}