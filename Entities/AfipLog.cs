using System;
using System.Collections.Generic;

namespace Entities;

public partial class AfipLog
{
    public int Id { get; set; }

    public int? IdVenta { get; set; }

    public string? TipoOperacion { get; set; }

    public string? RequestXml { get; set; }

    public string? ResponseXml { get; set; }

    public bool? EsError { get; set; }

    public DateTime? Fecha { get; set; }

    public virtual Venta? IdVentaNavigation { get; set; }
}
