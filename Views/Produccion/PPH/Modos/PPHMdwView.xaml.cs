using MeaxMobile.Application.Services;
using System;
using System.Collections.Generic;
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

namespace MeaxMobile.Presentation.Views.Produccion.PPH
{
    /// <summary>
    /// Interaction logic for PPHMdwView.xaml
    /// </summary>
    public partial class PPHMdwView : UserControl
    {
        public PPHMdwView()
        {
            InitializeComponent();
        }

        public async Task CargarAsync(PPHService service,
            int idLinea, string nombreLinea,
            string estacion, int idEstacion, DateTime fecha)
        {
            // Implementación completa pendiente
            await Task.CompletedTask;
        }
    }
}
