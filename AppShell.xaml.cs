using AlfinfData.Views;
using AlfinfData.ViewModels;

namespace AlfinfData
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            RegisterRoutes();
            BindingContext = new MainViewModel();
        }

        private void RegisterRoutes()
        {
            Routing.RegisterRoute(nameof(InicioPage), typeof(InicioPage));
            Routing.RegisterRoute(nameof(SeleccionPage), typeof(SeleccionPage));
            Routing.RegisterRoute(nameof(SalidasPage), typeof(SalidasPage));
            Routing.RegisterRoute(nameof(HorasPage), typeof(HorasPage));
            Routing.RegisterRoute(nameof(ProduccionPage), typeof(ProduccionPage));
            Routing.RegisterRoute(nameof(FinPage), typeof(FinPage));
            Routing.RegisterRoute(nameof(ConfiguracionPage), typeof(ConfiguracionPage));
            Routing.RegisterRoute(nameof(MenuPage), typeof(MenuPage));

        }
    }
}
