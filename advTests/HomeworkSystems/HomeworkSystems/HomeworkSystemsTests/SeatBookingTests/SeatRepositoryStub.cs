using HomeworkSystems.SeatBooking;

namespace HomeworkSystemsTests.SeatBookingTests;

public class SeatRepositoryStub : ISeatRepository
{
    public HashSet<(int row, int seat)> TakenSeats { get; set; } = new();
    public List<int> AlternativeSeatsInRow { get; set; } = new();
    public List<(int row, int seat)> ReservedSeats { get; private set; } = new();

    public bool IsSeatAvailable(int row, int seat)
    {
        return !TakenSeats.Contains((row, seat));
    }

    public List<int> GetAvailableSeatsInRow(int row)
    {
        return AlternativeSeatsInRow;
    }

    public void ReserveSeat(int row, int seat)
    {
        ReservedSeats.Add((row, seat));
    }
}