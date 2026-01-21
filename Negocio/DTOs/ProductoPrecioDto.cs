using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.DTOs
{
    public class ProductoPrecioDto
    {
        public int Id { get; set; } 

        public int IdListaPrecio { get; set; }
        public string NombreLista { get; set; } // Ej: "Minorista"       
        public decimal PorcentajeRentabilidad { get; set; }

        // El precio final guardado
        public decimal PrecioVenta { get; set; }

        // Helper visual: Precio calculado sugerido (Costo * Rentabilidad * IVA)
        public decimal PrecioSugerido { get; set; }
    }
}