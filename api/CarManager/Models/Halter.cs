using System;
using System.Collections.Generic;

namespace CarManager.Models;

public partial class Halter
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Adresse { get; set; }

    public virtual ICollection<Fahrzeug> Fahrzeugs { get; set; } = new List<Fahrzeug>();
}
