using Entities;
using Microsoft.EntityFrameworkCore;

namespace Datos.Contexto
{
    public static class DbSeeder
    {
        // Este método extiende al ModelBuilder original
        public static void Seed(this ModelBuilder modelBuilder)
        {
            // 1. Roles
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Administrador", Activo = true },
                new Rol { Id = 2, Nombre = "Vendedor", Activo = true }
            );

            // 2. Condiciones Fiscales
            modelBuilder.Entity<CondicionFiscal>().HasData(
                new CondicionFiscal { Id = 1, Descripcion = "Responsable Inscripto", CodigoAfip = 1, LetraFiscal = "A" },
                new CondicionFiscal { Id = 2, Descripcion = "Monotributo", CodigoAfip = 6, LetraFiscal = "B" },
                new CondicionFiscal { Id = 3, Descripcion = "Exento", CodigoAfip = 4, LetraFiscal = "B" },
                new CondicionFiscal { Id = 4, Descripcion = "Consumidor Final", CodigoAfip = 5, LetraFiscal = "B" }
            );

            // 3. Tipos de Comprobante
            modelBuilder.Entity<TipoComprobante>().HasData(
                new TipoComprobante { Id = 1, CodigoAfip = 1, Descripcion = "Factura A", Letra = "A" },
                new TipoComprobante { Id = 2, CodigoAfip = 6, Descripcion = "Factura B", Letra = "B" },
                new TipoComprobante { Id = 3, CodigoAfip = 11, Descripcion = "Factura C", Letra = "C" },
                new TipoComprobante { Id = 4, CodigoAfip = 2, Descripcion = "Nota de Débito A", Letra = "A" },
                new TipoComprobante { Id = 5, CodigoAfip = 3, Descripcion = "Nota de Crédito A", Letra = "A" },
                new TipoComprobante { Id = 6, CodigoAfip = 7, Descripcion = "Nota de Débito B", Letra = "B" },
                new TipoComprobante { Id = 7, CodigoAfip = 8, Descripcion = "Nota de Crédito B", Letra = "B" }
            );

            // 4. Métodos de Pago
            modelBuilder.Entity<MetodoPago>().HasData(
                new MetodoPago { Id = 1, Nombre = "Efectivo", EsEfectivo = true, EsCuentaCorriente = false, Activo = true },
                new MetodoPago { Id = 2, Nombre = "Tarjeta Débito", EsEfectivo = false, EsCuentaCorriente = false, Activo = true },
                new MetodoPago { Id = 3, Nombre = "Tarjeta Crédito", EsEfectivo = false, EsCuentaCorriente = false, Activo = true },
                new MetodoPago { Id = 4, Nombre = "Cuenta Corriente", EsEfectivo = false, EsCuentaCorriente = true, Activo = true }
            );

            // 5. Empresa
            modelBuilder.Entity<Empresa>().HasData(
                new Empresa
                {
                    Id = 1,
                    RazonSocial = "MI EMPRESA S.A.",
                    Cuit = "20000000001",
                    CondicionIva = 1,
                    Direccion = "Calle Falsa 123",
                    CreatedAt = new DateTime(2026, 1, 1)
                }
            );

            // 6. Lista Precio
            modelBuilder.Entity<ListaPrecio>().HasData(
                new ListaPrecio { Id = 1, Nombre = "Minorista", PorcentajeRentabilidad = 0, Activa = true }
            );

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id = 1,
                    NombreUsuario = "admin",
                    NombreCompleto = "Administrador del Sistema",
                    // Este hash corresponde a "admin123". 

                    // Clave: admin123
                    PasswordHash = "$2a$12$J05JIrujAsJZJEw5PWaFj.WvTmIJdbekmpzLSDN1mAxExNMRJaVfu",
                    // NOTA: Como BCrypt genera sales aleatorias, para el Seed Data necesitamos un hash fijo.
                    // Usemos este valor de ejemplo real para "admin123":
                    // 
                    IdRol = 1, // Rol Administrador 
                    Activo = true,
                    CreatedAt = new DateTime(2026, 1, 1)
                }
            );

        }
    }
}