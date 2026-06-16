using System;
using System.Collections.Generic;

namespace Demo2.Models;

public partial class Supplier
{
    public int Supplierid { get; set; }

    public string? Suppliername { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
