using CommunityToolkit.Mvvm.Input;
using PruebaMauiApp01.Models;

namespace PruebaMauiApp01.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}