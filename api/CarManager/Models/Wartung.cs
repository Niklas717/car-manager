using System;
using System.Collections.Generic;

namespace CarManager.Models;

public partial class Wartung
{
    public int Id { get; set; }

    public int FahrzeugId { get; set; }

    public DateTime Datum { get; set; }

    public int Kilometerstand { get; set; }

    public string Beschreibung { get; set; } = null!;

    public decimal Preis { get; set; }

    public virtual Fahrzeug Fahrzeug { get; set; } = null!;
}
