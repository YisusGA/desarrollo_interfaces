using GestorTareas.Pages;
using GestorTareas.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace GestorTareas
{

    public partial class App : Application
    {
        // Aquí usamos inyección de dependencias
        private readonly IServiceProvider servicios;
        public App(IServiceProvider servicios)

        {
            InitializeComponent();
            this.servicios = servicios;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            var inicio = servicios.GetRequiredService<MainPage>();
            return new Window(new NavigationPage(inicio));
        }

    }

} 