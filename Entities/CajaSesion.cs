using System;
using System.Collections.Generic;

namespace Entities;
public partial class CajaSesion
{
    public int Id { get; set; }

    public int IdCaja { get; set; }

    public int IdUsuario { get; set; }

    public DateTime? FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal MontoInicial { get; set; }

    public decimal? MontoFinal { get; set; }

    public string? Estado { get; set; }

    public virtual Caja IdCajaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<MovimientoCaja> MovimientoCajas { get; set; } = new List<MovimientoCaja>();

    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
