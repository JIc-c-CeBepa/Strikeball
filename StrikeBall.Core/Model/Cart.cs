using System;
using System.Collections.Generic;

namespace StrikeBall.Core.Model;

public partial class Cart
{
    public int IdCart { get; set; }

    public int? IdUser { get; set; }

    public virtual ICollection<Cartitem> Cartitems { get; set; } = new List<Cartitem>();

    public virtual User? IdUserNavigation { get; set; }
}
