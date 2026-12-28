using System;
using System.Collections.Generic;

namespace CarManager.Models;

public partial class Hersteller
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Modell> Modells { get; set; } = new List<Modell>();
}
