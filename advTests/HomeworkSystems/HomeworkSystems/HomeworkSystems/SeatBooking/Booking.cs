namespace HomeworkSystems.SeatBooking;

public class Booking
{
    public int Id { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public string Name { get; set; }

    public Booking(int id, string name, int row, int column)
    {
        Id = id;
        Row = row;
        Column = column;
        Name = name;
    }
}