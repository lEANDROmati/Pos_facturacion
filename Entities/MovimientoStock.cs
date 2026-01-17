using System;
using System.Collections.Generic;

namespace Entities;

public partial class MovimientoStock
{
    public int Id { get; set; }

    public int IdProducto { get; set; }

    public int IdUsuario { get; set; }

    public decimal Cantidad { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public int? IdVenta { get; set; }

    public string? Observacion { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
