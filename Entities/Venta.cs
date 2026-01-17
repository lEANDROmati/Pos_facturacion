using System;
using System.Collections.Generic;

namespace Entities;

public partial class Venta
{
    public int Id { get; set; }

    public DateTime? Fecha { get; set; }

    public int IdCliente { get; set; }

    public int IdUsuario { get; set; }

    public int? IdCajaSesion { get; set; }

    public int IdMetodoPago { get; set; }

    public int IdTipoComprobante { get; set; }

    public int PuntoVenta { get; set; }

    public int NumeroComprobante { get; set; }

    public string? Cae { get; set; }

    public DateOnly? VencimientoCae { get; set; }

    public string? DataQr { get; set; }

    public decimal? ImporteNeto { get; set; }

    public decimal? ImporteIva { get; set; }

    public decimal? ImporteTributos { get; set; }

    public decimal? ImporteExento { get; set; }

    public decimal Total { get; set; }

    public string? Estado { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<AfipLog> AfipLogs { get; set; } = new List<AfipLog>();

    public virtual ICollection<CuentaCorriente> CuentaCorrientes { get; set; } = new List<CuentaCorriente>();

    public virtual ICollection<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();

    public virtual CajaSesion? IdCajaSesionNavigation { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual MetodoPago IdMetodoPagoNavigation { get; set; } = null!;

    public virtual TipoComprobante IdTipoComprobanteNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
