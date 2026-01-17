using CommunityToolkit.Mvvm.ComponentModel; 
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Negocio.Interfaces;
using System.Windows;
using System.Windows.Controls;

namespace GestorStock.ViewModels
{
   
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IServicioSeguridad _servicioSeguridad;
        private readonly ISesionManager _ServiciosesionManager; 
        private readonly IServiceProvider _serviceProvider;

        public event Action RequestClose;

        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _mensajeError;

        // --- CONSTRUCTOR ---
        public LoginViewModel(
            IServicioSeguridad servicioSeguridad,ISesionManager ServiciosesionManager, IServiceProvider serviceProvider)
        {
            _servicioSeguridad = servicioSeguridad;
            _ServiciosesionManager = ServiciosesionManager;
            _serviceProvider = serviceProvider;
        }

        // --- COMANDOS ---
        
        [RelayCommand]
        private void Login(object parameter)
        {
            var passwordBox = parameter as PasswordBox;
            string password = passwordBox?.Password;

            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(password))
            {
                MensajeError = "Debes completar usuario y contraseña.";
                return;
            }

            try
            {
                var usuario = _servicioSeguridad.ValidarLogin(Username, password);

                if (usuario != null)
                {
                    // EN MEMORIA 
                    _ServiciosesionManager.IniciarSesion(usuario);

                    
                    //  instancia nueva de MainWindow al inyector
                    var main = _serviceProvider.GetRequiredService<MainWindow>();
                    main.Show();

                    // LOGIN cierra
                   
                    RequestClose?.Invoke();
                }
                else
                {
                    MensajeError = "Datos incorrectos.";
                }
            }
            catch (Exception ex)
            {
                MensajeError = "Error: " + ex.Message;
            }
        }
    }
}