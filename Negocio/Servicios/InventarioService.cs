using Datos.Contexto;
using Entities;
using Microsoft.EntityFrameworkCore;
using Negocio.Interfaces;
using System;
using System.Threading.Tasks;

namespace Negocio.Servicios
{
    public class InventarioService : IInventarioService
    {
        private readonly AppDbContext _context;

        public InventarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task RegistrarEntrada(int productoId, decimal cantidad, string motivo, int usuarioId)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");

            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) throw new Exception("Producto no encontrado.");

            // 1. Aumentamos el stock
            producto.StockActual = (producto.StockActual ?? 0) + cantidad;

            // 2. Registramos el movimiento (Auditoría)
            var movimiento = new MovimientoStock
            {
                IdProducto = productoId,
                Fecha = DateTime.Now,
                Cantidad = cantidad,
                TipoMovimiento = "ENTRADA", // O usa un Enum si prefieres
                Observacion = motivo,
                IdUsuario = usuarioId
            };

            _context.MovimientoStocks.Add(movimiento);

            // 3. Guardamos todo en una sola transacción
            await _context.SaveChangesAsync();
        }

        public async Task RegistrarSalida(int productoId, decimal cantidad, string motivo, int usuarioId)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");

            var producto = await _context.Productos.FindAsync(productoId);
            if (producto == null) throw new Exception("Producto no encontrado.");

            // Validación de Stock Negativo
            decimal stockFinal = (producto.StockActual ?? 0) - cantidad;

            if (stockFinal < 0 && (producto.PermiteStockNegativo == false))
            {
                throw new InvalidOperationException($"Stock insuficiente. Stock actual: {producto.StockActual ?? 0}");
            }

            // 1. Descontamos el stock
            producto.StockActual = stockFinal;

            // 2. Registramos el movimiento
            var movimiento = new MovimientoStock
            {
                IdProducto = productoId,
                Fecha = DateTime.Now,
                Cantidad = -cantidad, // Guardamos negativo para indicar salida
                TipoMovimiento = "SALIDA",
                Observacion = motivo,
                IdUsuario = usuarioId
            };

            _context.MovimientoStocks.Add(movimiento);
            await _context.SaveChangesAsync();
        }
    }
}