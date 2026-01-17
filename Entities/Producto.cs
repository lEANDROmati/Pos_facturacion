using System;
using System.Collections.Generic;

namespace Entities;

public partial class Producto
{
    public int Id { get; set; }

    public string? CodigoBarra { get; set; }

    public string? CodigoInterno { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdCategoria { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdUnidadMedida { get; set; }

    public decimal? StockActual { get; set; }

    public decimal? StockMinimo { get; set; }

    public bool? PermiteStockNegativo { get; set; }

    public decimal? PrecioCosto { get; set; }

    public decimal? AlicuotaIva { get; set; }

    public bool? Activo { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();

    public virtual Categoria? IdCategoriaNavigation { get; set; }

    public virtual Proveedor? IdProveedorNavigation { get; set; }

    public virtual UnidadMedida? IdUnidadMedidaNavigation { get; set; }

    public virtual ICollection<MovimientoStock> MovimientoStocks { get; set; } = new List<MovimientoStock>();

    public virtual ICollection<ProductoPrecio> ProductoPrecios { get; set; } = new List<ProductoPrecio>();
}
