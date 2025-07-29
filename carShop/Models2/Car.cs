using System;
using System.Collections.Generic;

namespace CarShop.Data.Models2;

public partial class Car
{
    public int Id { get; set; }

    public string Model { get; set; } = null!;

    public string? Owner { get; set; } = string.Empty;
    
    public int? OwnerId { get; set; }

    public int Price { get; set; }

    public int? BrandId { get; set; }

    public virtual Brand? Brand { get; set; }
}
