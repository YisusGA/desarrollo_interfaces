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

namespace ControlesMedia
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpcionAudio_Checked(object sender, RoutedEventArgs e)
        {
            ScrollViewer_Audio.Visibility = Visibility.Visible;
            ScrollViewer_Video.Visibility = Visibility.Collapsed;
            ScrollViewer_Apariencia.Visibility = Visibility.Collapsed;
            ScrollViewer_Sistema.Visibility = Visibility.Collapsed;
        }

        private void OpcionVideo_Checked(object sender, RoutedEventArgs e)
        {
            ScrollViewer_Audio.Visibility = Visibility.Collapsed;
            ScrollViewer_Video.Visibility = Visibility.Visible;
            ScrollViewer_Apariencia.Visibility = Visibility.Collapsed;
            ScrollViewer_Sistema.Visibility = Visibility.Collapsed;
        }

        private void OpcionApariencia_Checked(object sender, RoutedEventArgs e)
        {
            ScrollViewer_Audio.Visibility = Visibility.Collapsed;
            ScrollViewer_Video.Visibility = Visibility.Collapsed;
            ScrollViewer_Apariencia.Visibility = Visibility.Visible;
            ScrollViewer_Sistema.Visibility = Visibility.Collapsed;
        }

        private void OpcionSistema_Checked(object sender, RoutedEventArgs e)
        {
            ScrollViewer_Audio.Visibility = Visibility.Collapsed;
            ScrollViewer_Video.Visibility = Visibility.Collapsed;
            ScrollViewer_Apariencia.Visibility = Visibility.Collapsed;
            ScrollViewer_Sistema.Visibility = Visibility.Visible;
        }
    }
}