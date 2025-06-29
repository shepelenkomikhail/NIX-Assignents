namespace HomeworkSystems.SeatBooking;

public interface ISeatRepository
{
    bool IsSeatAvailable(int row, int seat);
    List<int> GetAvailableSeatsInRow(int row);
    void ReserveSeat(int row, int seat);
}