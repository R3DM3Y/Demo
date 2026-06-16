using System;
using System.Collections.Generic;

namespace Demo2.Models;

public partial class Point
{
    public int Pointid { get; set; }

    public string? Pointaddress { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
