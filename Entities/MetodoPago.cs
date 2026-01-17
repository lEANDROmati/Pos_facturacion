using System;
using System.Collections.Generic;

namespace Entities;

public partial class MetodoPago
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public bool? EsEfectivo { get; set; }

    public bool? EsCuentaCorriente { get; set; }

    public decimal? Recargo { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
