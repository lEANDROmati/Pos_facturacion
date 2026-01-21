using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.DTOs
{
    namespace Negocio.DTOs
    {
        public class ProductoResumenDto
        {
            public int Id { get; set; }

            // Combinaremos CodigoBarra o CodigoInterno según disponibilidad
            public string Codigo { get; set; } = string.Empty;

            public string Nombre { get; set; } = string.Empty;

            // Aquí solo guardamos el NOMBRE de la categoría, no el objeto entero
            public string Categoria { get; set; } = string.Empty;

            // Stock actual (Solo lectura para el buscador)
            public decimal StockActual { get; set; }

            // Precio calculado (Costo + Rentabilidad + IVA) para mostrar rápido
            public decimal PrecioVenta { get; set; }

            // "Activo" o "Inactivo" para mostrar en la grilla
            public string Estado { get; set; } = string.Empty;
        }
    }
}
