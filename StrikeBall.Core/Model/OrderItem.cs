using System;
using System.Collections.Generic;

namespace StrikeBall.Core.Model;

public partial class OrderItem
{
    public int IdorderItems { get; set; }

    public int? GoodId { get; set; }

    public int? Amount { get; set; }

    public decimal? GoodPrice { get; set; }

    public int? IdOrder { get; set; }

    public virtual Good? Good { get; set; }

    public virtual Order? IdOrderNavigation { get; set; }
}
