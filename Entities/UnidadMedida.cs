using System;
using System.Collections.Generic;

namespace Entities;

public partial class UnidadMedida
{
    public int Id { get; set; }

    public string Unidad { get; set; } = null!;

    public string Simbolo { get; set; } = null!;

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
