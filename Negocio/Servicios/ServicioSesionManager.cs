using Entities;
using Negocio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.Servicios
{
    public class ServicioSesionManager:ISesionManager
    {
        public Usuario UsuarioActual { get; private set; }

        public void IniciarSesion(Usuario usuario)
        {
            UsuarioActual = usuario;
        }

        public void CerrarSesion()
        {
            UsuarioActual = null;
        }
    }
}
