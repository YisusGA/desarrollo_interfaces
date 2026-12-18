using GestorTareas.Models;
using GestorTareas.ViewModels;

namespace GestorTareas.Pages;

public partial class NuevaTareaPage : ContentPage
{
    private readonly TareasViewModel viewModel;
    public NuevaTareaPage(TareasViewModel vm)
    {
        InitializeComponent();
        viewModel = vm;
    }

    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TituloEntry.Text))
        {
            await DisplayAlertAsync("Error",
                "Introduce un título", "OK");
            return;
        }
        var nueva = new Tarea
        {
            Titulo = TituloEntry.Text.Trim(),
            Descripcion = DescripcionEditor.Text ?? ""
        };
        viewModel.Tareas.Add(nueva);
        await Navigation.PopAsync();
    }
}