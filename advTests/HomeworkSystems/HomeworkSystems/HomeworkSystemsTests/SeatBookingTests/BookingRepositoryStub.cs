using HomeworkSystems.SeatBooking;

namespace HomeworkSystemsTests.SeatBookingTests;

public class BookingRepositoryStub : IBookingRepository
{
    public bool ShouldSaveSucceed { get; set; } = true;
    public bool SaveWasCalled { get; private set; } = false;
    public bool CancelWasCalled { get; private set; } = false;

    public bool SaveBooking(Booking booking)
    {
        SaveWasCalled = true;
        return ShouldSaveSucceed;
    }

    public void CancelBooking(int bookingId)
    {
        CancelWasCalled = true;
    }
}