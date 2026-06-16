using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace Demo2.Models;

public partial class Tovar
{
    public int Tovarid { get; set; }

    public string Articul { get; set; } = null!;

    public string? Tovarname { get; set; }

    public string? Edinica { get; set; }

    public decimal? Price { get; set; }

    public int? Supplierid { get; set; }

    public int? Manufacturerid { get; set; }

    public int? Categoryid { get; set; }

    public int? Discount { get; set; }

    public int? Countinstock { get; set; }

    public string? Discription { get; set; }

    public string? Imagepath { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual Supplier? Supplier { get; set; }

    public Bitmap GetImage
    {
        get
        {
            if(!string.IsNullOrWhiteSpace(Imagepath))
            {
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Image/" + Imagepath);
            }
            else
            {
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Image/picture.png");
            }
        }
    }

    public string GetColor
    {
        get
        {
            if (Countinstock == 0)
                return "Blue";
            else if (Discount > 12)
                return "#F4A460";
            else
                return "White";
        }
    }

    public decimal? RealPrice
    {
        get
        {
            if (Discount > 0)
                return Price - (Price / 100 * Discount);
            else
                return Price;
        }
    }

    public bool TrOrFl
    {
        get
        {
            if (Discount > 0)
                return true;
            else
                return false;
        }
    }

    public bool NotTrOrFl => !TrOrFl;
}
