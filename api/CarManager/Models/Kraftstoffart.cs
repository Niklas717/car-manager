using System;
using System.Collections.Generic;

namespace CarManager.Models;

public partial class Kraftstoffart
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tankfuellung> Tankfuellungs { get; set; } = new List<Tankfuellung>();
}
