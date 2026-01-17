using System;
using System.Collections.Generic;

namespace Entities;

public partial class MovimientoCaja
{
    public int Id { get; set; }

    public int IdCajaSesion { get; set; }

    public DateTime? Fecha { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Monto { get; set; }

    public string? Descripcion { get; set; }

    public virtual CajaSesion IdCajaSesionNavigation { get; set; } = null!;
}
