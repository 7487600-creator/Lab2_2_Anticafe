using System.Collections.Generic;
using System.Linq;

namespace Anticafe.DAL
{
    public class HallRepository
    {
        private readonly AnticafeContext _context;
        public HallRepository(AnticafeContext context) => _context = context;

        public List<Hall> GetAll() => _context.Halls.ToList();
        public void Add(Hall hall) => _context.Halls.Add(hall);
    }

    public class BookingRepository
    {
        private readonly AnticafeContext _context;
        public BookingRepository(AnticafeContext context) => _context = context;

        public List<Booking> GetAll() => _context.Bookings.ToList();
        public void Add(Booking booking) => _context.Bookings.Add(booking);
    }
}