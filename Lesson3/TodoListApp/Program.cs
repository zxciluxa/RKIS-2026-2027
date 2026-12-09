using System;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Матущенко Илья Станиславович, группа 3831.9");

            Console.Write("Введите имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string surname = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            int birthYear = int.Parse(Console.ReadLine());

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {name} {surname}, возраст - {age}");

            string[] todos = new string[2];
            int count = 0;

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();

                if (input == "help")
                {
                    Console.WriteLine("help - список команд");
                    Console.WriteLine("profile - данные пользователя");
                    Console.WriteLine("add \"текст задачи\" - добавить задачу");
                    Console.WriteLine("view - показать все задачи");
                    Console.WriteLine("exit - выход");
                }
                else if (input == "profile")
                {
                    Console.WriteLine($"{name} {surname}, {birthYear}");
                }
                else if (input == "exit")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда");
                }
            }
        }
    }
}
