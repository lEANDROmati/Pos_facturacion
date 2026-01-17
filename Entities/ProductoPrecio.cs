using System;
using System.Collections.Generic;

namespace Entities;

public partial class ProductoPrecio
{
    public int Id { get; set; }

    public int IdProducto { get; set; }

    public int IdListaPrecio { get; set; }

    public decimal PrecioVenta { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ListaPrecio IdListaPrecioNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
