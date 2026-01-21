using Negocio.DTOs;
using Negocio.DTOs.Negocio.DTOs;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocio.Interfaces
{
    public interface ICatalogoService
    {
       
  
        Task<List<ProductoResumenDto>> BuscarProductos(string textoBusqueda, bool soloActivos = true);    
        Task<ProductoDetalleDto?> ObtenerPorId(int id);
        Task<bool> ExisteCodigo(string codigo);

           
        Task<int> CrearProducto(ProductoDetalleDto dto);
        Task ActualizarProducto(ProductoDetalleDto dto);
        Task EliminarProducto(int id);


        // ---  --
        Task<List<CategoriaDto>> ObtenerCategorias();
        Task<List<ProveedorDto>> ObtenerProveedores();
        Task<List<UnidadMedidaDto>> ObtenerUnidades();
    }
}
