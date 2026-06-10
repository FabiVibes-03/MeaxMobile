using MeaxMobile.Presentation.Views.Produccion.PPH;
using System.Windows;
using System.Windows.Controls;

namespace MeaxMobile.Presentation.Views.Produccion
{
    public partial class ProduccionView : UserControl
    {
        // Evento para pedirle a MainWindow que navegue
        public delegate void NavegacionHandler(string titulo, UserControl vista);
        public event NavegacionHandler? OnNavegar;

        public ProduccionView() => InitializeComponent();

        private void BtnMdwP_Click(object sender, RoutedEventArgs e)
        {
            // Por implementar
        }

        private void BtnPph_Click(object sender, RoutedEventArgs e)
        {
            OnNavegar?.Invoke("PPH", new PPHView());
        }

        private void BtnCambio4M_Click(object sender, RoutedEventArgs e)
        {
            // Por implementar
        }

        private void BtnMdwN_Click(object sender, RoutedEventArgs e)
        {
            // Por implementar
        }
    }
}