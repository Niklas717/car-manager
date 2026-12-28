using System;
using System.Collections.Generic;

namespace CarManager.Models;

public partial class Modell
{
    public int Id { get; set; }

    public int HerstellerId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Fahrzeug> Fahrzeugs { get; set; } = new List<Fahrzeug>();

    public virtual Hersteller Hersteller { get; set; } = null!;
}
