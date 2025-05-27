namespace ConsoleApp1.Entities;

public abstract class Ship
{
    private string _name;
    public string Name
    {
        protected get => _name;
        set
        {
            if( value != "") _name = value;
        }
    }
    
    public string Manufacturer {get; set;}
    public string SerialNumber {get; init;}
    public static int NumberOfShips {get; set;}

    public Ship()
    {
        NumberOfShips++;
    }
}