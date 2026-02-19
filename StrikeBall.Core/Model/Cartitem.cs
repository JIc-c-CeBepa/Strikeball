using System;
using System.Collections.Generic;

namespace StrikeBall.Core.Model;

public partial class Cartitem
{
    public int IdCartItem { get; set; }

    public int CartId { get; set; }

    public int GoodId { get; set; }

    public int? Amount { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual Good Good { get; set; } = null!;
}
