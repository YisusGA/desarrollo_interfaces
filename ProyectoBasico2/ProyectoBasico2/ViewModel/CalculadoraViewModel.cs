using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace ProyectoBasico2.ViewModel
{
    public class CalculadoraViewModel : INotifyPropertyChanged
    {
        private double numero1, numero2, resultado;
        public double Numero1 { get => numero1; set { numero1 = value; OnPropertyChanged(); } }
        public double Numero2 { get => numero2; set { numero2 = value; OnPropertyChanged(); } }

        public double Resultado
        {
            get => resultado;
            private set
            {
                resultado = value;
                OnPropertyChanged(); // siempre actualiza la UI, sin condiciones
            }
        }
        public ICommand CalcularCommand { get; } // Propiedad de tipo función
        public ICommand Reset { get; }
        public CalculadoraViewModel()
        {
            // Se define el comportamiento de la función al instanciar un objeto de la clase, mediante su constructor
            CalcularCommand = new Command(() => { Resultado = Numero1 + Numero2; });
            Reset = new Command(() => { Numero1 = 0; Numero2 = 0; Resultado = 0; });
        }
        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string propiedad = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
    }

}
