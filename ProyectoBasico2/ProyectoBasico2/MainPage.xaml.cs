using ProyectoBasico2.ViewModel;

namespace ProyectoBasico2
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new CalculadoraViewModel();
        }

        private void OnSumarClicked(object sender, EventArgs e) { 
            double n1, n2; 
            if (double.TryParse(Entry1.Text, out n1) && double.TryParse(Entry2.Text, out n2))
                ResultadoLabel.Text = $"{n1 + n2}"; 
            else 
                ResultadoLabel.Text = "Introduce números válidos."; }
    }
}
