using System;
using System.Collections.Generic;

namespace StrikeBall.Core.Model;

public partial class Good
{
    public int IdGood { get; set; }

    public string? NameGood { get; set; }

    public int? IdCategory { get; set; }

    public string? NameProdGood { get; set; }

    public string? Material { get; set; }

    public string? DescriptionGood { get; set; }

    public decimal? Price { get; set; }

    public byte[]? ImageGood { get; set; }

    public bool? Active { get; set; }

    public int? AmountOnStorage { get; set; }

    public virtual ICollection<Cartitem> Cartitems { get; set; } = new List<Cartitem>();

    public virtual Category? IdCategoryNavigation { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
