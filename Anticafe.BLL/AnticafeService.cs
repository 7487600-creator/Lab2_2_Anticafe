using Anticafe.DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Anticafe.BLL
{
    public class AnticafeService
    {
        private readonly UnitOfWork _uow;

        public AnticafeService()
        {
            _uow = new UnitOfWork();
            SeedData(); // Заповнюємо тестовими даними при першому запуску
        }

        public List<Hall> GetAvailableHalls()
        {
            return _uow.Halls.GetAll();
        }

        public string BookHall(int hallId, DateTime time, bool isCustomEvent)
        {
            var existingBookings = _uow.Bookings.GetAll();

            // Логіка: перевіряємо, чи немає вже броні на цей зал на цей час
            bool isOccupied = existingBookings.Any(b => b.HallId == hallId && b.StartTime == time);

            if (isOccupied)
            {
                return "Помилка: Зал вже заброньовано на цей час!";
            }

            var booking = new Booking
            {
                HallId = hallId,
                StartTime = time,
                IsCustomEvent = isCustomEvent
            };

            _uow.Bookings.Add(booking);
            _uow.Save();

            string eventType = isCustomEvent ? "Спецзахід 'під ключ'" : "Стандартне відвідування";
            return $"Успіх! {eventType} заброньовано на {time}.";
        }

        // Метод для створення початкових даних
        private void SeedData()
        {
            if (!_uow.Halls.GetAll().Any())
            {
                _uow.Halls.Add(new Hall { Name = "Кінозал", ActivityType = "Перегляд фільмів" });
                _uow.Halls.Add(new Hall { Name = "Геймерська", ActivityType = "PlayStation 5" });
                _uow.Halls.Add(new Hall { Name = "Тиха кімната", ActivityType = "Настільні ігри" });
                _uow.Save();
            }
        }
    }
}