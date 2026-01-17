using System;
using System.Collections.Generic;

namespace Entities;

public partial class Empresa
{
    public int Id { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string? NombreFantasia { get; set; }

    public string Cuit { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Localidad { get; set; }

    public string? Provincia { get; set; }

    public int CondicionIva { get; set; }

    public string? Iibb { get; set; }

    public DateOnly? InicioActividades { get; set; }

    public byte[]? Logo { get; set; }

    public DateTime? CreatedAt { get; set; }
}
