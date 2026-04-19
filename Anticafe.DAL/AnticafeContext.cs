using Microsoft.EntityFrameworkCore;

namespace Anticafe.DAL
{
    public class AnticafeContext : DbContext
    {
        public DbSet<Hall> Halls { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Найпростіший варіант - БД в пам'яті. Не треба нічого налаштовувати.
            optionsBuilder.UseInMemoryDatabase("AnticafeDb");
        }
    }
}