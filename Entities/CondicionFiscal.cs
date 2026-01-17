using System;
using System.Collections.Generic;

namespace Entities;

public partial class CondicionFiscal
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public int CodigoAfip { get; set; }

    public string? LetraFiscal { get; set; }

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}
