using System;
using System.Collections.Generic;

namespace Demo2.Models;

public partial class Manufacturer
{
    public int Manufacturerid { get; set; }

    public string? Manufacturername { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
