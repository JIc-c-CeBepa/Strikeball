using System;
using System.Collections.Generic;

namespace StrikeBall.Core.Model;

public partial class User
{
    public int IdUser { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string? Nickname { get; set; }

    public byte[]? Photo { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
