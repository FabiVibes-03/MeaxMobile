using MeaxMobile.Application.Services;
using MeaxMobile.Presentation.ViewModels.Produccion;
using System;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MeaxMobile.Presentation.Views.Produccion.PPH.Modos
{
    public partial class PPHGraficasView : UserControl
    {
        private PPHGraficasViewModel? _vm;

        public PPHGraficasView() => InitializeComponent();

        public async Task CargarAsync(PPHService service,
            int idLinea, string nombreLinea,
            string estacion, int idEstacion, DateTime fecha)
        {
            _vm = new PPHGraficasViewModel();
            DataContext = _vm;

            var datos = await service.ObtenerDatosGraficasAsync(
                idLinea, nombreLinea, estacion, idEstacion, fecha);

            _vm.CargarDatos(datos);

            GridModelos.ItemsSource = datos.ModelosProducidos;
            LblPPHPromedio.Text = datos.PPHPromedio.ToString();
        }
    }
}