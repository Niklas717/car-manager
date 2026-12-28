using System;
using System.Collections.Generic;

namespace CarManager.Models;

public partial class Tankfuellung
{
    public int Id { get; set; }

    public int FahrzeugId { get; set; }

    public int KraftstoffartId { get; set; }

    public DateTime Datum { get; set; }

    public int Kilometerstand { get; set; }

    public decimal Liter { get; set; }

    public decimal Preis { get; set; }

    public virtual Fahrzeug Fahrzeug { get; set; } = null!;

    public virtual Kraftstoffart Kraftstoffart { get; set; } = null!;
}
