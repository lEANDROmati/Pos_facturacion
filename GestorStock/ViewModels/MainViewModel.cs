using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestorStock.Views;
using Microsoft.Extensions.DependencyInjection;
using Negocio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestorStock.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ISesionManager _sesionManager;
        private readonly IServiceProvider _serviceProvider;

        // Propiedad para mostrar en el título de la ventana
        [ObservableProperty]
        private string _textoBienvenida;

        [ObservableProperty]
        private object _vistaActual;

        [ObservableProperty]
        private string _tituloVista;

        public MainViewModel(ISesionManager ServiciosesionManager, IServiceProvider serviceProvider)
        {
            _sesionManager = ServiciosesionManager;
            _serviceProvider = serviceProvider;

            // Cargamos el nombre del usuario desde la memoria
            if (_sesionManager.UsuarioActual != null)
            {
                TextoBienvenida = $"Usuario: {_sesionManager.UsuarioActual.NombreUsuario}";
            }
            else
            {
                TextoBienvenida = "Sistema de Stock (Sin Sesión)";
            }
            Navegar(nameof(HomeViewModel));
        }

        [RelayCommand]
        private void Navegar(string nombreVista)
        {
            // Dependiendo del botón, cargamos un ViewModel diferente
            switch (nombreVista)
            {
                case nameof(HomeViewModel):
                    VistaActual = _serviceProvider.GetRequiredService<HomeViewModel>();
                    break;

                // Aquí agregaremos los otros casos (Productos, Ventas...)
                // case nameof(ProductosViewModel): ...
                case nameof(ProductoViewModel):
                    // 1. Pedimos la VISTA (El diseño XAML)
                    var viewProd = _serviceProvider.GetRequiredService<ProductoView>();

                    // 2. Pedimos el VIEWMODEL (La lógica con BD)
                    var vmProd = _serviceProvider.GetRequiredService<ProductoViewModel>();

                    // 3. Los conectamos
                    viewProd.DataContext = vmProd;

                    // 4. Mostramos
                    VistaActual = viewProd;
                    TituloVista = "Gestión de Productos";
                    break;

                default:
                    break;
            }
        }

        [RelayCommand]
        private void CerrarSesion()
        {
            // Aquí programaremos luego la salida
        }
    }
}
