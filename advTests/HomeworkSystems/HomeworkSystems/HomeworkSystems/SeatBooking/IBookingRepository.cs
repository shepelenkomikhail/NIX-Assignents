namespace HomeworkSystems.SeatBooking;

public interface IBookingRepository
{
    bool SaveBooking(Booking booking);
    void CancelBooking(int bookingId);
}