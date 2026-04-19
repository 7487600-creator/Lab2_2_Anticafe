using System;

namespace Anticafe.DAL
{
    public class Hall
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ActivityType { get; set; } // Кіно, Настільні ігри, PS5
    }

    public class Booking
    {
        public int Id { get; set; }
        public int HallId { get; set; }
        public Hall Hall { get; set; }
        public DateTime StartTime { get; set; }
        public bool IsCustomEvent { get; set; } // Для замовлення "під ключ"
    }
}