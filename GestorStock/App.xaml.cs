using Datos.Contexto;
using GestorStock.ViewModels;
using GestorStock.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Negocio.Interfaces;
using Negocio.Servicios;
using System;
using System.Configuration;
using System.Data;
using System.Windows;

namespace GestorStock
{
  
    public partial class App : Application
    {
        // Esta propiedad guardará el "cerebro" que reparte las dependencias
        public IServiceProvider ServiceProvider { get; private set; }

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // . CONFIGURACIÓN BASE DE DATOS
            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=BD_Stock_arca_final;Trusted_Connection=True;TrustServerCertificate=True;";

            // Contexto para que pueda ser inyectado
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            //servicios e intefaces
            services.AddScoped<IServicioSeguridad, ServicioSeguridad>();
            services.AddSingleton<ISesionManager, ServicioSesionManager>();
            services.AddScoped<ICatalogoService, CatalogoService>();
            services.AddScoped<IInventarioService, InventarioService>();




            //  Views/ViewModels
            services.AddSingleton<MainWindow>();
            services.AddTransient<MainViewModel>();

            services.AddTransient<LoginView>();            
            services.AddTransient<LoginViewModel>();

            services.AddTransient<Views.HomeView>();       
            services.AddTransient<ViewModels.HomeViewModel>();

            services.AddTransient<ProductoViewModel>();
            services.AddTransient<ProductoView>(); 

        }

        
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

           
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

          //  var loginWindow = ServiceProvider.GetRequiredService<LoginView>();
           // loginWindow.Show();

           // var ProductoWindow = ServiceProvider.GetRequiredService<LogView>();
           // loginWindow.Show();
        }
    }

}
