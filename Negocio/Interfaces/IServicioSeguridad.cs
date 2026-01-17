using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.Interfaces
{
    public interface IServicioSeguridad
    {
        /// <summary>
        /// Valida las credenciales y devuelve el usuario si es correcto.
        /// Devuelve null si falla o está bloqueado.
        /// </summary>
        Usuario ValidarLogin(string nombreUsuario, string passwordTextoPlano);
    }
}
