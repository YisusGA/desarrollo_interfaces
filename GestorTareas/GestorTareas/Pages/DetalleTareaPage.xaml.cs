using GestorTareas.Models;
using GestorTareas.ViewModels;

namespace GestorTareas.Pages;

public partial class DetalleTareaPage : ContentPage
{
    private readonly TareasViewModel viewModel;
    private readonly Tarea tarea;
    public DetalleTareaPage(TareasViewModel vm, Tarea tareaSeleccionada)
    {
        InitializeComponent();
        viewModel = vm;
        tarea = tareaSeleccionada;
        BindingContext = tarea;
    }
    private async void OnGuardarCambiosClicked(object? sender, EventArgs e) 
    {
        // Aunque parezca que no guardamos nada, sí que se guarda, porque Titulo y Descripcion de Tarea están
        // bindeados al objeto Tarea de forma TwoWay. Lo único que el cambio no se va a ver reflejado en la 
        // interfaz de la MainPage. Y esto es porque la ObservableColletion sólo actualiza la interfaz si se
        // añade o elimina un elemento Tarea, no si se ha modificado un elemento Tarea. Aunque internamente en el
        // Model sí que se ha modificado el elemento Tarea en la ObservableCollection. Veremos más adelante cómo
        // hacer que se actualice la interfaz al modificar la Tarea, usando INotifyPropertyChanged. Por ahora, 
        // salimos del paso creando una nueva Tarea, asignándole los atributos de la Tarea que se está mostrando en
        // la interfaz de DetalleTareaPage, eliminando la Tarea que se cargó desde la ObservableCollection y añadiendo
        // esta nueva Tarea modificada en la ObservableCollection. De esta forma, la ObservableCollection sí que avisa 
        // a la interfaz de que se ha producido este cambio y esta pinta de nuevo la parte visible con los cambios. Lo 
        // único, que el índice de la Tarea no coincidirá con el que tenía la anterior en la ObservableCollection. Hay
        // formas de pensar cómo solucionar esto, pero no merece la pena ponerse con ello, ya que veremos formas más
        // profesionales (y las que verdaderamente se usan) para que la interfaz se vueva a pintar cuando se ha modificado
        // alguno de los elementos de la ObservableCollection que usa como fuente de datos
        await DisplayAlertAsync("Guardado", "Cambios actualizados", "OK");
        Tarea tareaModificada = new Tarea();
        tareaModificada.Titulo = tarea.Titulo;
        tareaModificada.Descripcion = tarea.Descripcion;
        viewModel.Tareas.Remove(tarea);
        viewModel.Tareas.Add(tareaModificada);
        await Navigation.PopAsync();
    }
    private async void OnEliminarClicked(object? sender, EventArgs e) 
    {
        bool confirmar = await DisplayAlertAsync(
        "Eliminar tarea",
        "¿Seguro que deseas eliminar esta tarea?",
        "Sí", "No");
        if (!confirmar) return;

        viewModel.Tareas.Remove(tarea);
        await Navigation.PopAsync();
    }
    private async void OnVolverClicked(object? sender, EventArgs e)
        => await Navigation.PopAsync();

}