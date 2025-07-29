using System;
using System.Collections.Generic;

namespace CarShop.Data.Models2;

public partial class Brand
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Country { get; set; } = string.Empty;

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
}
