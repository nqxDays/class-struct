using System;

namespace WorkersApp
{
    class Worker
    {
        private string fullName;
        private int age;
        private decimal salary;
        private DateTime hireDate;


        public string FullName
        {
            get => fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("ПІБ не може бути порожнім!");

                fullName = value;
            }
        }


        public int Age
        {
            get => age;
            set
            {
                if (value < 18 || value > 100)
                    throw new Exception("Некоректний вік!");

                age = value;
            }
        }


        public decimal Salary
        {
            get => salary;
            set
            {
                if (value < 0)
                    throw new Exception("Зарплата не може бути від'ємною!");

                salary = value;
            }
        }


        public DateTime HireDate
        {
            get => hireDate;
            set
            {
                if (value > DateTime.Now)
                    throw new Exception("Дата не може бути в майбутньому!");

                hireDate = value;
            }
        }


        public Worker(string fullName, int age, decimal salary, DateTime hireDate)
        {
            FullName = fullName;
            Age = age;
            Salary = salary;
            HireDate = hireDate;
        }


        public int GetExperience()
        {
            int exp = DateTime.Now.Year - HireDate.Year;

            if (DateTime.Now.DayOfYear < HireDate.DayOfYear)
                exp--;

            return exp;
        }

        public void Print()
        {
            Console.WriteLine(
                $"ПІБ: {FullName}, " +
                $"Вік: {Age}, " +
                $"ЗП: {Salary}, " +
                $"Дата прийняття: {HireDate.ToShortDateString()}"
            );
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Worker[] workers = new Worker[5];

            for (int i = 0; i < workers.Length; i++)
            {
                while (true)
                {
                    try
                    {
                        Console.WriteLine($"\nПрацівник #{i + 1}");

                        Console.Write("Введіть ПІБ: ");
                        string name = Console.ReadLine();

                        Console.Write("Введіть вік: ");
                        int age = int.Parse(Console.ReadLine());

                        Console.Write("Введіть зарплату: ");
                        decimal salary = decimal.Parse(Console.ReadLine());

                        Console.Write("Введіть дату прийняття (дд.мм.рррр): ");
                        DateTime hireDate = DateTime.Parse(Console.ReadLine());

                        workers[i] = new Worker(name, age, salary, hireDate);

                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Помилка формату даних!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }


            Array.Sort(workers, (a, b) => a.FullName.CompareTo(b.FullName));

            Console.WriteLine("\nВідсортований список:\n");

            foreach (Worker worker in workers)
            {
                worker.Print();
            }

            Console.Write("\nВведіть мінімальний стаж: ");
            int minExp = int.Parse(Console.ReadLine());

            Console.WriteLine("\nПрацівники зі стажем більше заданого:\n");

            foreach (Worker worker in workers)
            {
                if (worker.GetExperience() > minExp)
                {
                    Console.WriteLine(worker.FullName);
                }
            }
        }
    }
}