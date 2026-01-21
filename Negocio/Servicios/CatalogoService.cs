using Datos.Contexto;
using Entities;
using Negocio.DTOs;
using Negocio.DTOs.Negocio.DTOs;
using Negocio.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Negocio.Servicios
{
    public class CatalogoService : ICatalogoService
    {
        private readonly AppDbContext _context;

        // Inyección del Contexto de Base de Datos
        public CatalogoService(AppDbContext context)
        {
            _context = context;
        }

        // -------------------------------------------------------------------
        // 1. LECTURA OPTIMIZADA (Para Buscadores)
        // -------------------------------------------------------------------
        public async Task<List<ProductoResumenDto>> BuscarProductos(string textoBusqueda, bool soloActivos = true)
        {
            // Paso 1: Preparamos la consulta (sin ejecutarla aún)
            // AsNoTracking() es vital para lectura: no guarda caché de cambios, es más rápido.
            var query = _context.Productos.AsNoTracking().AsQueryable();

            // Paso 2: Filtros
            if (soloActivos)
            {
                query = query.Where(p => p.Activo == true);
            }

            if (!string.IsNullOrWhiteSpace(textoBusqueda))
            {
                // Buscamos coincidencia en Nombre, Código de Barras o Interno
                query = query.Where(p =>
                    p.Nombre.Contains(textoBusqueda) ||
                    (p.CodigoBarra != null && p.CodigoBarra.Contains(textoBusqueda)) ||
                    (p.CodigoInterno != null && p.CodigoInterno.Contains(textoBusqueda))
                );
            }

            // Paso 3: PROYECCIÓN (Select) - Aquí convertimos a DTO directamente en SQL
            var lista = await query
                .Select(p => new ProductoResumenDto
                {
                    Id = p.Id,
                    // Si no tiene código de barra, mostramos el interno, o un guion.
                    Codigo = p.CodigoBarra ?? p.CodigoInterno ?? "-",
                    Nombre = p.Nombre,
                    // Obtenemos el nombre de la categoría o "Sin Categoría" si es null
                    Categoria = p.IdCategoriaNavigation != null ? p.IdCategoriaNavigation.Nombre : "Sin Categoría",

                    StockActual = p.StockActual ?? 0,

                    // Calculamos un Precio de Venta Referencial (Costo + IVA)
                    // Nota: El precio real de venta vendrá del gestor de Listas de Precios luego.
                    PrecioVenta = (p.PrecioCosto ?? 0) * (1 + (p.AlicuotaIva ?? 21) / 100),

                    Estado = (p.Activo == true) ? "Activo" : "Inactivo"
                })
                .OrderBy(p => p.Nombre) // Ordenamos alfabéticamente
                .ToListAsync(); // ¡Recién aquí se ejecuta el SQL!

            return lista;
        }

        // -------------------------------------------------------------------
        // 2. DETALLE (Para Edición)
        // -------------------------------------------------------------------
        public async Task<ProductoDetalleDto?> ObtenerPorId(int id)
        {
            var p = await _context.Productos
                .Include(x => x.ProductoPrecios) // IMPORTANTE: Traer los precios guardados
                .FirstOrDefaultAsync(x => x.Id == id);

            if (p == null) return null;

            // 1. Obtenemos TODAS las listas de precios activas del sistema
            var listasActivas = await _context.ListaPrecios
                .AsNoTracking()
                .Where(l => l.Activa == true)
                .ToListAsync();

            // 2. Preparamos la lista de DTOs mezclando datos
            var listaPreciosDto = new List<ProductoPrecioDto>();

            decimal costo = p.PrecioCosto ?? 0;
            decimal alicuota = p.AlicuotaIva ?? 21;
            decimal factorIva = 1 + (alicuota / 100);

            foreach (var lista in listasActivas)
            {
                // ¿Existe precio guardado para este producto en esta lista?
                var precioGuardado = p.ProductoPrecios.FirstOrDefault(pp => pp.IdListaPrecio == lista.Id);

                

                if (precioGuardado != null)
                {
                    // CASO 1: YA EXISTE PRECIO GUARDADO
                    decimal precioFinal = precioGuardado.PrecioVenta ;

                    // Lógica Profesional: Calculamos la rentabilidad real actual
                    // Fórmula: Rentabilidad = ((PrecioNeto / Costo) - 1) * 100
                    decimal rentabilidadCalculada = 0;

                    if (costo > 0)
                    {
                        decimal precioSinIva = precioFinal / factorIva;
                        rentabilidadCalculada = ((precioSinIva / costo) - 1) * 100;
                    }

                    listaPreciosDto.Add(new ProductoPrecioDto
                    {
                        Id = precioGuardado.Id,
                        IdListaPrecio = lista.Id,
                        NombreLista = lista.Nombre,
                        PrecioVenta = precioFinal,

                        // Aquí mostramos lo que rinde realmente hoy, no lo que dice la lista
                        PorcentajeRentabilidad = Math.Round(rentabilidadCalculada, 2),

                        // Precio Sugerido (si usáramos la rentabilidad por defecto de la lista)
                        PrecioSugerido = costo * (1 + ((lista.PorcentajeRentabilidad ?? 0) / 100)) * factorIva
                    });
                }
                else
                {
                    // ES NUEVO: Sugerimos valores por defecto de la lista
                    decimal rentabilidadDefault = lista.PorcentajeRentabilidad ?? 0;
                    decimal precioCalculado = costo * (1 + (rentabilidadDefault / 100)) * (1 + (alicuota / 100));

                    listaPreciosDto.Add(new ProductoPrecioDto
                    {
                        Id = 0, // 0 indica que es nuevo y hay que insertarlo
                        IdListaPrecio = lista.Id,
                        NombreLista = lista.Nombre,
                        PorcentajeRentabilidad = rentabilidadDefault,
                        PrecioVenta = precioCalculado,
                        PrecioSugerido = precioCalculado
                    });
                }
            }

            // 3. Retornamos el DTO completo
            return new ProductoDetalleDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                CodigoBarra = p.CodigoBarra,
                CodigoInterno = p.CodigoInterno,
                IdCategoria = p.IdCategoria,
                IdUnidadMedida = p.IdUnidadMedida,
                IdProveedor = p.IdProveedor,
                PrecioCosto = p.PrecioCosto ?? 0,
                AlicuotaIva = p.AlicuotaIva ?? 21,
                PermiteStockNegativo = p.PermiteStockNegativo ?? false,
                Activo = p.Activo ?? true,
                StockActual = p.StockActual ?? 0, // Visual

                Precios = listaPreciosDto // Asignamos la lista calculada
            };
        }

        public async Task<bool> ExisteCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo)) return false;

            // Verificamos si existe algún producto activo con ese código de barras
            return await _context.Productos
                .AnyAsync(p => p.CodigoBarra == codigo && p.Activo == true);
        }

        // -------------------------------------------------------------------
        // 3. ESCRITURA (Guardar/Editar)
        // -------------------------------------------------------------------
        public async Task<int> CrearProducto(ProductoDetalleDto dto)
        {
            // Validación de negocio: No duplicar códigos
            if (!string.IsNullOrEmpty(dto.CodigoBarra) && await ExisteCodigo(dto.CodigoBarra))
            {
                throw new InvalidOperationException($"El código de barras '{dto.CodigoBarra}' ya existe.");
            }

            var entidad = new Producto
            {
                Nombre = dto.Nombre,
                CodigoBarra = dto.CodigoBarra,
                CodigoInterno = dto.CodigoInterno,
                Descripcion = dto.Descripcion,
                IdCategoria = dto.IdCategoria,
                IdProveedor = dto.IdProveedor,
                IdUnidadMedida = dto.IdUnidadMedida,
                PrecioCosto = dto.PrecioCosto,
                AlicuotaIva = dto.AlicuotaIva,
                StockMinimo = dto.StockMinimo,
                PermiteStockNegativo = dto.PermiteStockNegativo,

                // Valores por defecto obligatorios
                Activo = true,
                CreatedAt = DateTime.Now,
                StockActual = 0, // Siempre nace con 0 stock
                UpdatedAt = DateTime.Now
            };

            _context.Productos.Add(entidad);
            await _context.SaveChangesAsync();

            return entidad.Id;
        }

        public async Task ActualizarProducto(ProductoDetalleDto dto)
        {
            var entidad = await _context.Productos
            .Include(p => p.ProductoPrecios)
            .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (entidad == null) throw new Exception("Producto no encontrado");

            // Pasamos los datos del DTO a la entidad
            // NOTA: No tocamos StockActual ni CreatedAt
            entidad.Nombre = dto.Nombre;
            entidad.CodigoBarra = dto.CodigoBarra;
            entidad.CodigoInterno = dto.CodigoInterno;
            entidad.Descripcion = dto.Descripcion;
            entidad.IdCategoria = dto.IdCategoria;
            entidad.IdProveedor = dto.IdProveedor;
            entidad.IdUnidadMedida = dto.IdUnidadMedida;
            entidad.PrecioCosto = dto.PrecioCosto;
            entidad.AlicuotaIva = dto.AlicuotaIva;
            entidad.StockMinimo = dto.StockMinimo;
            entidad.StockActual = dto.StockActual;
            entidad.PermiteStockNegativo = dto.PermiteStockNegativo;
            entidad.Activo = dto.Activo;
            entidad.UpdatedAt = DateTime.Now;


            foreach (var precioDto in dto.Precios)
            {
                var precioEntidad = entidad.ProductoPrecios
                    .FirstOrDefault(pp => pp.IdListaPrecio == precioDto.IdListaPrecio);

                if (precioEntidad != null)
                {
                    // Solo actualizamos el PrecioVenta y la Fecha
                    // NO intentamos guardar PorcentajeRentabilidad porque no existe en la tabla
                    precioEntidad.PrecioVenta = precioDto.PrecioVenta;
                    // precioEntidad.FechaActualizacion = DateTime.Now; // Si tienes esta columna
                }
                else
                {
                    // Insertamos nuevo
                    entidad.ProductoPrecios.Add(new ProductoPrecio
                    {
                        IdListaPrecio = precioDto.IdListaPrecio,
                        PrecioVenta = precioDto.PrecioVenta,
                        // IdProducto lo pone EF solo
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task EliminarProducto(int id)
        {
            var entidad = await _context.Productos.FindAsync(id);
            if (entidad != null)
            {
                // Soft Delete (Borrado Lógico)
                entidad.Activo = false;
                entidad.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        // -------------------------------------------------------------------
        // 4. AUXILIARES (Listas para ComboBox)
        // -------------------------------------------------------------------
        public async Task<List<CategoriaDto>> ObtenerCategorias()
        {
            return await _context.Categorias
                .AsNoTracking()
                .Where(c => c.Activo == true)
                .OrderBy(c => c.Nombre)
                .Select(c => new CategoriaDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre
                })
                .ToListAsync();
        }

        public async Task<List<ProveedorDto>> ObtenerProveedores()
        {
            // Ojo: En tu DbContext la tabla se llama "Proveedors"
            return await _context.Proveedors
                .AsNoTracking()
                .Where(p => p.Activo == true)
                .OrderBy(p => p.RazonSocial)
                .Select(p => new ProveedorDto
                {
                    Id = p.Id,
                    Nombre = p.RazonSocial // Mapeamos RazonSocial a Nombre del DTO
                })
                .ToListAsync();
        }

        public async Task<List<UnidadMedidaDto>> ObtenerUnidades()
        {
            // En tu DbContext la tabla se llama "UnidadMedidas"
            return await _context.UnidadMedidas
                .AsNoTracking()
                .OrderBy(u => u.Unidad)
                .Select(u => new UnidadMedidaDto
                {
                    Id = u.Id,
                    Nombre = $"{u.Unidad} ({u.Simbolo})" // Formato amigable ej: "Kilo (Kg)"
                })
                .ToListAsync();
        }
    }
}
