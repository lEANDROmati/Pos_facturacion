using System;
using System.Collections.Generic;

namespace Entities;

public partial class Usuario
{
    public int Id { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string NombreCompleto { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int IdRol { get; set; }

    public string? Email { get; set; }

    public bool? Activo { get; set; }

    public DateTime? UltimoLogin { get; set; }

    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    public int? IntentosFallidos { get; set; }

    public virtual ICollection<CajaSesion> CajaSesions { get; set; } = new List<CajaSesion>();

    public virtual Rol IdRolNavigation { get; set; } = null!;

    public virtual ICollection<MovimientoStock> MovimientoStocks { get; set; } = new List<MovimientoStock>();

    public virtual ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
