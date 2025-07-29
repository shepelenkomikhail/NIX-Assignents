using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShop.Data.Models
{
    public class Brand
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        // reference propery / navigational property
        [InverseProperty(nameof(Car.Brand))]
        public virtual ICollection<Car> Cars { get; set; } = new HashSet<Car>();
    }
    /*
    if .EnableLazyLoadProxies() in DbContext
    class BrandProxy : Brand
    {
        public override ICollection<Car> Cars
        {
            get
            {
                if (_carsCollection == null) 
                    _carsCollection = loadCarsFromDb(this.Id);
                return _carsCollection;
            }
        }
    }
    */
    /*
     * Brand b = SomeDbContext.Brands.Single(brand => brand.Id=42);
     * Console.WriteLine(b.Name);
     * 
     * Console.WriteLine(b.Cars.Count());
     * foreach (Car c in b.Cars) Console.WriteLine(c.Model);
     */
}
