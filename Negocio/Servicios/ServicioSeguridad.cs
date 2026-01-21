using Datos.Contexto;
using Entities;
using Microsoft.EntityFrameworkCore;
using Negocio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.Servicios
{
    public class ServicioSeguridad : IServicioSeguridad
    {
        private readonly AppDbContext _context;

        public ServicioSeguridad(AppDbContext context)
        {
            _context = context;
        }

        public Usuario ValidarLogin(string nombreUsuario, string passwordTextoPlano)
        {
            var usuario = _context.Usuarios
                                  .Include(u => u.IdRolNavigation)
                                  .SingleOrDefault(u => u.NombreUsuario == nombreUsuario);

            if (usuario == null) return null;
            if (usuario.Activo == false) return null;

            bool passwordCorrecto = BCrypt.Net.BCrypt.Verify(passwordTextoPlano, usuario.PasswordHash);

            if (passwordCorrecto)
            {
                usuario.UltimoLogin = DateTime.Now;
                usuario.IntentosFallidos = 0;
                _context.SaveChanges();
                return usuario;
            }
            else
            {
                usuario.IntentosFallidos = (usuario.IntentosFallidos ?? 0) + 1;
                _context.SaveChanges();
                return null;
            }
        }
    }
}
