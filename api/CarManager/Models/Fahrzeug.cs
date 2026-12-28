using System;
using System.Collections.Generic;

namespace CarManager.Models;

public partial class Fahrzeug
{
    public int Id { get; set; }

    public string Fahrgestellnummer { get; set; } = null!;

    public int ModellId { get; set; }

    public int HalterId { get; set; }

    public string? Kennzeichen { get; set; }

    public DateTime? Erstzulassung { get; set; }

    public virtual Halter Halter { get; set; } = null!;

    public virtual Modell Modell { get; set; } = null!;

    public virtual ICollection<Tankfuellung> Tankfuellungs { get; set; } = new List<Tankfuellung>();

    public virtual ICollection<Wartung> Wartungs { get; set; } = new List<Wartung>();
}
