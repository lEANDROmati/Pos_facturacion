using System;
using System.Collections.Generic;

namespace Entities;

public partial class Caja
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public bool? Activa { get; set; }

    public virtual ICollection<CajaSesion> CajaSesions { get; set; } = new List<CajaSesion>();
}
