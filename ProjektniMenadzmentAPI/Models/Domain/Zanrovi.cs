using System;
using System.Collections.Generic;

namespace ProjektniMenadzmentAPI.Models.Domain;

public partial class Zanrovi
{
    public Guid Id { get; set; }

    public string Naziv { get; set; } = null!;

    public DateTime? DatumKreiranja { get; set; }

    public virtual ICollection<ProjekatZanrovi> ProjekatZanrovis { get; set; } = new List<ProjekatZanrovi>();
}
