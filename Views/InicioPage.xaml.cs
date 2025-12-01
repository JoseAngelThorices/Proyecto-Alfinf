using AlfinfData.ViewModels;
using System;

namespace AlfinfData.Views
{
    public partial class InicioPage : ContentPage
    {
        public InicioPage()
        {
            InitializeComponent();
            BindingContext = new InicioViewModel();
            
        }
    }

    public class InicioViewModel : BindableObject
    {
        public string FechaActual => DateTime.Now.ToString("dd-MM-yyyy HH:mm");

        public Command EntradaCommand { get; }
        public Command DescargasCommand { get; }
        public Command SeleccionDatosCommand { get; }
        public Command OtraOpcionCommand { get; }

        public InicioViewModel()
        {
            EntradaCommand = new Command(OnEntradaClicked);
            DescargasCommand = new Command(OnDescargasClicked);
            SeleccionDatosCommand = new Command(OnSeleccionDatosClicked);
            OtraOpcionCommand = new Command(OnOtraOpcionClicked);
        }

        private void OnEntradaClicked()
        {
            // Lógica para el botón ENTRADA
            Console.WriteLine("ENTRADA clickeado");
        }

        private void OnDescargasClicked()
        {
            // Lógica para el botón DESCARGAS
            Console.WriteLine("DESCARGAS clickeado");
        }

        private void OnSeleccionDatosClicked()
        {
            // Lógica para el botón SELECCIÓN DATOS
            Console.WriteLine("SELECCIÓN DATOS clickeado");
        }

        private void OnOtraOpcionClicked()
        {
            // Lógica para el cuarto botón
            Console.WriteLine("OTRA OPCIÓN clickeado");
        }
    }
}