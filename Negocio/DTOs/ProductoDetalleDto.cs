using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.DTOs
{
    public class ProductoDetalleDto
    {
        public int Id { get; set; }

        public string? CodigoBarra { get; set; }
        public string? CodigoInterno { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        // Relaciones: Guardamos los IDs para seleccionarlos en los ComboBox
        public int? IdCategoria { get; set; }
        public int? IdProveedor { get; set; }
        public int? IdUnidadMedida { get; set; }

        // Datos Económicos y Fiscales
        public decimal PrecioCosto { get; set; }
        public decimal AlicuotaIva { get; set; } // Ejemplo: 21.00

        // Configuración
        public decimal StockMinimo { get; set; }
        public decimal StockActual { get; set; }
        public bool PermiteStockNegativo { get; set; }
        public bool Activo { get; set; }


        public List<ProductoPrecioDto> Precios { get; set; } = new List<ProductoPrecioDto>();
    }
}
