using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Negocio.DTOs;
using Negocio.DTOs.Negocio.DTOs;
using Negocio.Interfaces;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;

namespace GestorStock.ViewModels
{
    public partial class ProductoViewModel : ObservableObject
    {
        private readonly ICatalogoService _catalogoService;
        private readonly IInventarioService _inventarioService; 
        private readonly ISesionManager _sesionManager; 

        // --- PROPIEDADES PARA LA VISTA ---

        [ObservableProperty]
        private string textoBusqueda;

        [ObservableProperty]
        private bool isBusy; // Para mostrar un cargando... esta ocupado?

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EsEdicionVisible))] // Avisa a la vista que cambie visibilidad
        private ProductoDetalleDto? productoEdicion;

        [ObservableProperty]
        private bool esPanelAjusteVisible; // Controla el popup

        [ObservableProperty]
        private decimal cantidadAjuste;

        [ObservableProperty]
        private string motivoAjuste;

        [ObservableProperty]
        private bool esEntrada = true; // Checkbox: True = Entrada, False = Salida

        // Propiedad calculada para saber si mostramos el formulario o la lista
        public bool EsEdicionVisible => ProductoEdicion != null;    
        public bool EsListaVisible => ProductoEdicion == null;

        // COLECCIONES (Listas que ve el usuario)
        public ObservableCollection<ProductoResumenDto> ListaProductos { get; } = new();
        public ObservableCollection<CategoriaDto> ListaCategorias { get; } = new();
        public ObservableCollection<ProveedorDto> ListaProveedores { get; } = new();
        public ObservableCollection<UnidadMedidaDto> ListaUnidades { get; } = new();

        // --- CONSTRUCTOR ---
        public ProductoViewModel(
            ICatalogoService catalogoService,
            IInventarioService inventarioService,
            ISesionManager sesionManager
            )
        {
            _catalogoService = catalogoService;
            _inventarioService = inventarioService;
            _sesionManager = sesionManager;

            CargarListasAuxiliares();
        }

        // --- COMANDOS (Botones) ---

        [RelayCommand]
        public async Task Buscar()
        {
            IsBusy = true;
            try
            {
                var resultados = await _catalogoService.BuscarProductos(TextoBusqueda);
                ListaProductos.Clear();
                foreach (var p in resultados) ListaProductos.Add(p);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Nuevo()
        {
            // Preparamos un DTO vacío para crear
            ProductoEdicion = new ProductoDetalleDto
            {
                Activo = true,
                AlicuotaIva = 21, // Valor por defecto común
                PermiteStockNegativo = false
            };
            OnPropertyChanged(nameof(EsListaVisible)); // Actualiza visibilidad
        }

        [RelayCommand]
        public async Task Editar(ProductoResumenDto item)
        {
            if (item == null) return;
            IsBusy = true;
            try
            {
                // Buscamos el detalle completo a la BD
                var detalle = await _catalogoService.ObtenerPorId(item.Id);
                if (detalle != null)
                {
                    ProductoEdicion = detalle;
                    OnPropertyChanged(nameof(EsListaVisible));
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task Guardar()
        {
            if (ProductoEdicion == null) return;

            // Validación simple antes de llamar al servicio
            if (string.IsNullOrWhiteSpace(ProductoEdicion.Nombre))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }

            IsBusy = true;
            try
            {
                if (ProductoEdicion.Id == 0)
                {
                    await _catalogoService.CrearProducto(ProductoEdicion);
                    MessageBox.Show("Producto creado correctamente.");
                }
                else
                {
                    await _catalogoService.ActualizarProducto(ProductoEdicion);
                    MessageBox.Show("Producto actualizado.");
                }

                // Volvemos a la lista y refrescamos
                ProductoEdicion = null;
                OnPropertyChanged(nameof(EsListaVisible));
                await Buscar();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void CancelarEdicion()
        {
            ProductoEdicion = null;
            OnPropertyChanged(nameof(EsListaVisible));
        }

        [RelayCommand]
        public async Task Eliminar(ProductoResumenDto item)
        {
            if (item == null) return;

            var result = MessageBox.Show($"¿Seguro de eliminar '{item.Nombre}'?", "Confirmar", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                await _catalogoService.EliminarProducto(item.Id);
                await Buscar(); // Refrescar lista
            }
        }

        // --- MÉTODOS PRIVADOS ---
        private async void CargarListasAuxiliares()
        {
            IsBusy = true;
            try
            {
                var cats = await _catalogoService.ObtenerCategorias();
                foreach (var c in cats) ListaCategorias.Add(c);

                var provs = await _catalogoService.ObtenerProveedores();
                foreach (var p in provs) ListaProveedores.Add(p);

                var unis = await _catalogoService.ObtenerUnidades();
                foreach (var u in unis) ListaUnidades.Add(u);

                // Carga inicial de productos
                await Buscar();
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void AbrirAjuste()
        {
            // Preparamos el popup limpio
            CantidadAjuste = 0;
            MotivoAjuste = "Ajuste manual de stock";
            EsEntrada = true;
            EsPanelAjusteVisible = true;
        }

        [RelayCommand]
        public void CerrarAjuste()
        {
            EsPanelAjusteVisible = false;
        }

        [RelayCommand]
        public async Task ConfirmarAjuste()
        {
            if (ProductoEdicion == null) return;
            if (CantidadAjuste <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.");
                return;
            }

            IsBusy = true;
            try
            {
                int idUsuario = _sesionManager.UsuarioActual?.Id ?? 1; // Fallback a 1 si no hay sesión (dev)

                if (EsEntrada)
                {
                    await _inventarioService.RegistrarEntrada(ProductoEdicion.Id, CantidadAjuste, MotivoAjuste, idUsuario);
                }
                else
                {
                    await _inventarioService.RegistrarSalida(ProductoEdicion.Id, CantidadAjuste, MotivoAjuste, idUsuario);
                }

                MessageBox.Show("Stock actualizado correctamente.");
                EsPanelAjusteVisible = false;

                // REFRESCAR: Truco importante
                // Como el ProductoEdicion (DTO) no se actualizó solo, lo recargamos de la BD
                // para que el número de stock en pantalla cambie.
                var productoActualizado = await _catalogoService.ObtenerPorId(ProductoEdicion.Id);
                // Mapeamos el stock actualizado (que no estaba en el DTO detalle, pero ahora lo necesitamos visualizar)
                // O mejor aún: Volvemos a la lista o refrescamos la vista.

                // Opción rápida: Forzar refresco visual si tu DTO tuviera la propiedad StockActual.
                // Como ProductoDetalleDto NO tiene StockActual (por diseño), cerramos y buscamos de nuevo.
                await Buscar(); // Refresca la grilla de fondo

                // Si quieres ver el stock nuevo en el formulario, tendrías que agregarlo al DTO Detalle como solo lectura
                // o mostrar un mensaje. Por ahora volvamos a la lista para ver el cambio.
                ProductoEdicion = null;
                OnPropertyChanged(nameof(EsListaVisible));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
