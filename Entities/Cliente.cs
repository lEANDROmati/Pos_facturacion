using System;
using System.Collections.Generic;

namespace Entities;

public partial class Cliente
{
    public int Id { get; set; }

    public string RazonSocial { get; set; } = null!;

    public int TipoDocumentoAfip { get; set; }

    public string NumeroDocumento { get; set; } = null!;

    public int IdCondicionFiscal { get; set; }

    public string? Direccion { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public decimal? LimiteCredito { get; set; }

    public bool? Activo { get; set; }

    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<CuentaCorriente> CuentaCorrientes { get; set; } = new List<CuentaCorriente>();

    public virtual CondicionFiscal IdCondicionFiscalNavigation { get; set; } = null!;

    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
