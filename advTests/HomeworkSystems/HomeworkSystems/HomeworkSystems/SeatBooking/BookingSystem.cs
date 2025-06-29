namespace HomeworkSystems.SeatBooking;

public class BookingSystem
{
    private readonly ISeatRepository _seatRepo;
    private readonly IBookingRepository _bookingRepo;

    public BookingSystem(ISeatRepository seatRepo, IBookingRepository bookingRepo)
    {
        _seatRepo = seatRepo;
        _bookingRepo = bookingRepo;
    }

    public bool BookSeat(int row, int preferredSeat, string customerName)
    {
        if (_seatRepo.IsSeatAvailable(row, preferredSeat))
        {
            _seatRepo.ReserveSeat(row, preferredSeat);
            var booking = new Booking(row + preferredSeat, customerName, row, preferredSeat);
            if (_bookingRepo.SaveBooking(booking)) return true;

            _bookingRepo.CancelBooking(booking.Id);
            return false;
        }

        var alternatives = _seatRepo.GetAvailableSeatsInRow(row);
        foreach (var altSeat in alternatives)
        {
            _seatRepo.ReserveSeat(row, altSeat);
            var booking = new Booking(row + altSeat, customerName, row, altSeat);
            if (_bookingRepo.SaveBooking(booking)) return true;

            _bookingRepo.CancelBooking(booking.Id);
        }

        return false;
    }
}