using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.Interfaces
{
    public interface IInventarioService
    {
        // Ingreso de mercadería (Suma stock)
        Task RegistrarEntrada(int productoId, decimal cantidad, string motivo, int usuarioId);

        // Egreso o Ajuste negativo (Resta stock)
        Task RegistrarSalida(int productoId, decimal cantidad, string motivo, int usuarioId);
    }
}
