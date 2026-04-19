using Anticafe.BLL;
using System;

namespace Anticafe.UI
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            AnticafeService service = new AnticafeService();

            Console.WriteLine("=== Система управління Антикафе (Варіант 10) ===");

            var halls = service.GetAvailableHalls();
            Console.WriteLine("\nДоступні зали:");
            foreach (var hall in halls)
            {
                Console.WriteLine($"ID: {hall.Id} | Назва: {hall.Name} | Активність: {hall.ActivityType}");
            }

            // Демонстрація бронювання
            DateTime targetTime = DateTime.Now.AddHours(2);
            Console.WriteLine($"\nСпроба забронювати Геймерську (ID: 2) на {targetTime}:");

            // 1. Успішне бронювання
            string result1 = service.BookHall(2, targetTime, isCustomEvent: false);
            Console.WriteLine(result1);

            // 2. Спроба забронювати той самий зал на той самий час (викличе помилку бізнес-логіки)
            Console.WriteLine($"\nПовторна спроба забронювати Геймерську на той самий час:");
            string result2 = service.BookHall(2, targetTime, isCustomEvent: false);
            Console.WriteLine(result2);

            // 3. Бронювання заходу "під ключ"
            DateTime customTime = DateTime.Now.AddDays(1);
            Console.WriteLine($"\nБронювання Кінозалу (ID: 1) під ключ на {customTime}:");
            string result3 = service.BookHall(1, customTime, isCustomEvent: true);
            Console.WriteLine(result3);

            Console.ReadLine();
        }
    }
}