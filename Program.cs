using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        ApiService api = new ApiService();

        Console.WriteLine("1 - Всі товари");
        Console.WriteLine("2 - Товар за ID");
        Console.Write("Ваш вибір: ");

        string choice = Console.ReadLine();

        Task<string> task = null;

        if (choice == "1")
        {
            task = api.GetAllProductsAsync();
        }
        else if (choice == "2")
        {
            Console.Write("Введіть ID: ");
            int id = int.Parse(Console.ReadLine());
            task = api.GetProductByIdAsync(id);
        }
        else
        {
            Console.WriteLine("Невірний вибір");
            return;
        }

        // Анимация загрузки
        while (!task.IsCompleted)
        {
            Console.Write("*");
            Thread.Sleep(200);
        }

        Console.WriteLine("\n\nРезультат:\n");

        string result = await task;
        Console.WriteLine(result);
    }
}