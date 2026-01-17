using System;
using System.Collections.Generic;

namespace Entities;

public partial class TipoComprobante
{
    public int Id { get; set; }

    public int CodigoAfip { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Letra { get; set; } = null!;

    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
