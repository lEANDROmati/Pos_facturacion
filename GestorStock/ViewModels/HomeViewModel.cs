using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestorStock.ViewModels
{
    public class HomeViewModel : ObservableObject
    {
        public string MensajeInicio => "Bienvenido al Panel de Control";
        public string FechaActual => System.DateTime.Now.ToLongDateString();
    }
}
