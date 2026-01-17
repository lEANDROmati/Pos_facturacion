using System;
using System.Collections.Generic;

namespace Entities;

public partial class ListaPrecio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal? PorcentajeRentabilidad { get; set; }

    public bool? Activa { get; set; }

    public virtual ICollection<ProductoPrecio> ProductoPrecios { get; set; } = new List<ProductoPrecio>();
}
