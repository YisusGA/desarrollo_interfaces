using PruebaMauiApp01.Models;
using PruebaMauiApp01.PageModels;

namespace PruebaMauiApp01.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}