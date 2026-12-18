using GestorTareas.Models;
using GestorTareas.Pages;
using GestorTareas.ViewModels;

namespace GestorTareas
{
    public partial class MainPage : ContentPage
    {
        private readonly TareasViewModel viewModel;

        // Al arrancar la app, MauiProgram le pasa el TareasViewModel mediante el builder a la MainPage
        public MainPage(TareasViewModel vm)
        {
            InitializeComponent();
            viewModel = vm;
            BindingContext = viewModel;
        }

        private async void OnIrANuevaTareaClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NuevaTareaPage(viewModel));
        }

        private async void OnIrAcercaDeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AcercaDePage());
        }

        private async void OnTareaSeleccionada(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault()
                is not Tarea tareaSeleccionada) return;

            if (sender is CollectionView lista)
                lista.SelectedItem = null;

            await Navigation.PushAsync(

                new DetalleTareaPage(viewModel, tareaSeleccionada));

        }

    }
}
