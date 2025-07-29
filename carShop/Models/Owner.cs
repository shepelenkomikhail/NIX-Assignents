using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarShop.Data.Models;

public class Owner
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public int Age { get; set; }
    
    [InverseProperty(nameof(Car.Owner))]
    public virtual ICollection<Car> Cars { get; set; } = new HashSet<Car>();
}