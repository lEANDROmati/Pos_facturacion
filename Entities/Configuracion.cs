using System;
using System.Collections.Generic;

namespace Entities;

public partial class Configuracion
{
    public string Clave { get; set; } = null!;

    public string Valor { get; set; } = null!;

    public string? Descripcion { get; set; }
}
