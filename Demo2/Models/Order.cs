using System;
using System.Collections.Generic;

namespace Demo2.Models;

public partial class Order
{
    public int Orderid { get; set; }

    public DateOnly? Orderdate { get; set; }

    public DateOnly? Deliverydate { get; set; }

    public int? Pointid { get; set; }

    public int? Userid { get; set; }

    public int? Code { get; set; }

    public string? Status { get; set; }

    public virtual Point? Point { get; set; }

    public virtual User? User { get; set; }
}
