using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class Resursi
{
    public Guid Id { get; set; }

    public string Naziv { get; set; } = null!;

    public string? Opis { get; set; }

    public string? Tip { get; set; }

    public decimal Cena { get; set; }

    public DateTime? DatumKreiranja { get; set; }

    public virtual ICollection<ProjekatResursi> ProjekatResursis { get; set; } = new List<ProjekatResursi>();
}
