using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PrimeraPruebaWPFInterfaces
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int contador;
        public MainWindow()
        {
            InitializeComponent();
            contador = 0;
            txtBlockResult.Text = "0";
            txtNumASumar.Text = "0";
        }


        private void btnSumar1_Click(object sender, RoutedEventArgs e)
        {
            contador++;
            txtBlockResult.Text = contador.ToString();
        }

        private void btnReiniciar_Click(object sender, RoutedEventArgs e)
        {
            contador = 0;
            txtBlockResult.Text = "0";
        }

        private void btnSumar_Click(object sender, RoutedEventArgs e)
        {
            int result = int.Parse(txtBlockResult.Text) + int.Parse(txtNumASumar.Text);
            txtBlockResult.Text = result.ToString();
        }
    }
}