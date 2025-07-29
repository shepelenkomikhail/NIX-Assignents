using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShop.Data.Models
{
    public class Car
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty;
        
        public int Price { get; set; }
        public int? BrandId { get; set; }
        
        [ForeignKey(nameof(BrandId))]
        [InverseProperty(nameof(Brand.Cars))]
        public virtual Brand? Brand { get; set; }

        public int? OwnerId { get; set; }
        
        [ForeignKey(nameof(OwnerId))]
        [InverseProperty(nameof(Owner.Cars))]
        public virtual Owner? Owner { get; set; }
    }
}
