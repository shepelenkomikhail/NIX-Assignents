using System.ComponentModel.DataAnnotations.Schema;
using HomeworkSystems.SeatBooking;

namespace HomeworkSystemsTests.SeatBookingTests;

using Xunit;
using HomeworkSystems;

public class BookingSystemTests
{
    [Theory]
    [InlineData(true, true, true, false, "Seat available, save successful")]
    [InlineData(false, true, true, false, "Seat taken, alternative exists")]
    [InlineData(false, false, false, false, "Seat taken, no alternatives")]
    [InlineData(true, true, false, true, "Seat available, save fails")]
    public void BookSeat_HandlesScenariosCorrectly(bool preferredAvailable, bool hasAlternative, bool saveSuccessful, bool expectCancelCalled, string scenario) 
    {
        // Arrange
        var seatStub = new SeatRepositoryStub();
        var bookingStub = new BookingRepositoryStub { ShouldSaveSucceed = saveSuccessful };

        int preferredSeat = 5;
        int altSeat = 6;
        int row = 1;

        if (!preferredAvailable)
            seatStub.TakenSeats.Add((row, preferredSeat));

        if (hasAlternative)
            seatStub.AlternativeSeatsInRow.Add(altSeat);

        var system = new BookingSystem(seatStub, bookingStub);

        // Act
        bool result = system.BookSeat(row, preferredSeat, "John");

        // Assert
        if (preferredAvailable && saveSuccessful)
        {
            Assert.True(result);
            Assert.Contains((row, preferredSeat), seatStub.ReservedSeats);
            Assert.False(bookingStub.CancelWasCalled);
        }
        else if (!preferredAvailable && hasAlternative && saveSuccessful)
        {
            Assert.True(result);
            Assert.Contains((row, altSeat), seatStub.ReservedSeats);
            Assert.False(bookingStub.CancelWasCalled);
        }
        else if (!preferredAvailable && !hasAlternative)
        {
            Assert.False(result);
            Assert.Empty(seatStub.ReservedSeats);
            Assert.False(bookingStub.CancelWasCalled);
        }
        else if (preferredAvailable && !saveSuccessful)
        {
            Assert.False(result);
            Assert.True(bookingStub.CancelWasCalled);
        }
    }
}