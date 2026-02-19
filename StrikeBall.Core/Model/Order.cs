using System;
using System.Collections.Generic;

namespace StrikeBall.Core.Model;

public partial class Order
{
    public int IdOrder { get; set; }

    public int? IdUser { get; set; }

    public DateOnly? DateOrder { get; set; }

    public virtual User? IdUserNavigation { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
