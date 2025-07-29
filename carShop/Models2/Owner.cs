namespace CarShop.Data.Models2;

public class Owner
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Age { get; set; }
    
    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
    
}