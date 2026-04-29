using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_8__Trs_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Запускаємо асинхронний метод і чекаємо на його завершення
            RunTasksAsync().GetAwaiter().GetResult();

            Console.WriteLine("\nРобота завершена. Натисніть Enter.");
            Console.ReadLine();
        }

        static async Task RunTasksAsync()
        {
            Console.WriteLine("Запуск задач на швидкість...");

            // Створюємо список задач
            Task<string> t1 = DoWorkAsync(1, 3000, "Сервер А");
            Task<string> t2 = DoWorkAsync(2, 1000, "Сервер Б");
            Task<string> t3 = DoWorkAsync(3, 2000, "Сервер В");

            var allTasks = new List<Task<string>> { t1, t2, t3 };

            try
            {
                Console.WriteLine("Очікуємо завершення будь-якої задачі з групи...");

                // Task.WhenAny повертає Task, який завершився першим
                Task<string> finishedTask = await Task.WhenAny(allTasks);

                // Отримуємо результат саме цієї завершеної задачі
                string result = await finishedTask;

                Console.WriteLine($"\nРЕАКЦІЯ: {result} була виконана першою!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Виникла помилка: {ex.Message}");
            }
        }

        static async Task<string> DoWorkAsync(int id, int delay, string name)
        {
            Console.WriteLine($"Задача {id} ({name}) запущена. Час очікування: {delay}мс");
            await Task.Delay(delay);
            return $"Задача {id} ({name})";
        }
    }
}
