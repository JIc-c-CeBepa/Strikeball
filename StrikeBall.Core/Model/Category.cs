using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StrikeBall.Core.Model;

public partial class Category
{
    public int IdCategories { get; set; }

    public string? NameCategories { get; set; }
    [JsonIgnore]
    public virtual ICollection<Good> Goods { get; set; } = new List<Good>();
}
