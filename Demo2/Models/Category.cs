using System;
using System.Collections.Generic;

namespace Demo2.Models;

public partial class Category
{
    public int Categoryid { get; set; }

    public string? Categoryname { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
