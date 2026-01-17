using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.Interfaces
{
    public interface ISesionManager
    {
        Usuario UsuarioActual { get; }
        void IniciarSesion(Usuario usuario);
        void CerrarSesion();
    }
}
