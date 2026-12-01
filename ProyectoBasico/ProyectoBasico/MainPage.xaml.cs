namespace ProyectoBasico
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;
            if (count == 1)
                EtiquetaMensaje.Text = $"Clicked {count} time";
            else
                EtiquetaMensaje.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(EtiquetaMensaje.Text);
        }
    }
}
