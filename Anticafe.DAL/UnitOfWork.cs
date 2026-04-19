namespace Anticafe.DAL
{
    public class UnitOfWork
    {
        private readonly AnticafeContext _context = new AnticafeContext();
        private HallRepository _hallRepository;
        private BookingRepository _bookingRepository;

        public HallRepository Halls => _hallRepository ??= new HallRepository(_context);
        public BookingRepository Bookings => _bookingRepository ??= new BookingRepository(_context);

        public void Save() => _context.SaveChanges();
    }
}