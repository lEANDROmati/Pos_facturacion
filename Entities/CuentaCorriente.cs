using System;
using System.Collections.Generic;

namespace Entities;

public partial class CuentaCorriente
{
    public int Id { get; set; }

    public int IdCliente { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Debe { get; set; }

    public decimal? Haber { get; set; }

    public decimal Saldo { get; set; }

    public int? IdVenta { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Venta? IdVentaNavigation { get; set; }
}
