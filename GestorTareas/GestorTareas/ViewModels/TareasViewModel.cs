using GestorTareas.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace GestorTareas.ViewModels;
public class TareasViewModel
{
    public ObservableCollection<Tarea> Tareas { get; } = new()
    {
        new Tarea {Titulo = "Tarea 1", Descripcion = "Descripcion de la tarea 1"},
        new Tarea {Titulo = "Tarea 2", Descripcion = "Descripcion de la tarea 2"},
        new Tarea {Titulo = "Tarea 3", Descripcion = "Descripcion de la tarea 3"}
    };
}
