using MeaxMobile.Models.Produccion;
using System.Collections.Generic;
using System.Windows;

namespace MeaxMobile.Presentation.Views.Produccion.PPH.Ventanas
{
    public partial class PPHConteoWindow : Window
    {
        public PPHConteoWindow(PPHConteoModel modelo)
        {
            InitializeComponent();
            CargarModelo(modelo);
        }

        // Llamado por el timer del UserControl padre
        public void ActualizarDatos(PPHConteoModel modelo)
        {
            // Dispatcher por si se llama desde otro hilo
            Dispatcher.Invoke(() => CargarModelo(modelo));
        }

        private void CargarModelo(PPHConteoModel modelo)
        {
            Title = $"PPH Conteo — {modelo.NombreLinea}";
            LblTitulo.Text = modelo.NombreLinea;
            LblSubtitulo.Text = modelo.Estacion;

            LetrasTurno.ItemsSource = new List<string> { "T", "U", "R", "N", "O" };
            LetrasProm.ItemsSource = new List<string> { "P", "R", "O", "M" };

            LblRealTurno.Text = modelo.RealTurno.ToString();
            LblIdealTurno.Text = modelo.IdealTurno.ToString();
            LblRealProm.Text = modelo.RealPromedio.ToString();
            LblIdealProm.Text = modelo.IdealPromedio.ToString();
        }
    }
}