using System;
using System.Collections.Generic;

namespace Demo2.Models;

public partial class Tovarorder
{
    public int? Orderid { get; set; }

    public string? Articul { get; set; }

    public int? Count { get; set; }

    public virtual Tovar? ArticulNavigation { get; set; }

    public virtual Order? Order { get; set; }
}
