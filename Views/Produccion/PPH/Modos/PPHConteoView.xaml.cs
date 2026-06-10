using MeaxMobile.Application.Services;
using MeaxMobile.Models.Produccion;
using MeaxMobile.Presentation.Views.Produccion.PPH.Ventanas;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace MeaxMobile.Presentation.Views.Produccion.PPH.Modos
{
    public partial class PPHConteoView : UserControl
    {
        private PPHConteoModel? _modeloActual;
        private PPHService? _service;
        private int _idLinea;
        private string _nombreLinea = string.Empty;
        private string _estacion = string.Empty;
        private DateTime _fecha;
        private readonly DispatcherTimer _timer = new();
        private int _idEstacion = 0;

        public PPHConteoView()
        {
            InitializeComponent();

            _timer.Interval = TimeSpan.FromMinutes(1);
            _timer.Tick += async (_, _) =>
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Timer] Tick disparado | {DateTime.Now:HH:mm:ss}");
                await RefrescarAsync();
            };

            Loaded += (_, _) =>
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] UserControl Loaded | " +
                    $"Timer activo={_timer.IsEnabled}");

            Unloaded += (_, _) =>
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] UserControl Unloaded — deteniendo timer");
                _timer.Stop();
            };
        }

        public async Task CargarAsync(PPHService service,
            int idLinea, string nombreLinea,
            string estacion, int idEstacion, DateTime fecha)
        {
            _service = service;
            _idLinea = idLinea;
            _nombreLinea = nombreLinea;
            _estacion = estacion;
            _idEstacion = idEstacion;
            _fecha = fecha;

            await RefrescarAsync();

            bool esHoy = fecha.Date == DateTime.Today;
            if (esHoy)
            {
                _timer.Start();
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] Timer INICIADO | IsEnabled={_timer.IsEnabled}");
            }
        }

        private async Task RefrescarAsync()
        {
            if (_service == null) return;

            try
            {
                if (_fecha.Date == DateTime.Today)
                    _fecha = DateTime.Today;

                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] RefrescarAsync START | {DateTime.Now:HH:mm:ss}");

                var modelo = await _service.ObtenerConteoAsync(
                    _idLinea, _nombreLinea, _estacion, _idEstacion, _fecha);

                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] RefrescarAsync DONE | " +
                    $"Real={modelo.RealTurno} | Ideal={modelo.IdealTurno} | " +
                    $"Prom={modelo.RealPromedio} | Cargando={modelo.Cargando}");

                _modeloActual = modelo;
                MostrarModelo(modelo);
                ActualizarVentanaExpandida(modelo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] RefrescarAsync EXCEPCION: {ex.Message}");
            }
        }

        private void MostrarModelo(PPHConteoModel modelo)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[Conteo] MostrarModelo | " +
                $"Real={modelo.RealTurno} | Ideal={modelo.IdealTurno}");

            LetrasTurno.ItemsSource = new List<string> { "T", "U", "R", "N", "O" };
            LetrasProm.ItemsSource = new List<string> { "P", "R", "O", "M" };

            LblRealTurno.Text = modelo.RealTurno.ToString();
            LblIdealTurno.Text = modelo.IdealTurno.ToString();
            LblRealProm.Text = modelo.RealPromedio.ToString();
            LblIdealProm.Text = modelo.IdealPromedio.ToString();

            LblCargando.Visibility = Visibility.Collapsed;
            GridConteo.Visibility = Visibility.Visible;
        }

        private WeakReference<PPHConteoWindow>? _ventanaExpandida;

        private void BtnExpandir_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[Conteo] BtnExpandir_Click");

            if (_modeloActual == null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] _modeloActual es null, no se abre ventana");
                return;
            }

            if (_ventanaExpandida != null &&
                _ventanaExpandida.TryGetTarget(out var ventanaExistente) &&
                ventanaExistente.IsLoaded)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] Ventana ya abierta — activando");
                ventanaExistente.Activate();
                return;
            }

            System.Diagnostics.Debug.WriteLine(
                $"[Conteo] Abriendo nueva ventana expandida");

            var ventana = new PPHConteoWindow(_modeloActual);
            _ventanaExpandida = new WeakReference<PPHConteoWindow>(ventana);
            ventana.Show();
        }

        private void ActualizarVentanaExpandida(PPHConteoModel modelo)
        {
            if (_ventanaExpandida == null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] Sin ventana expandida abierta");
                return;
            }

            if (!_ventanaExpandida.TryGetTarget(out var ventana))
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] Ventana expandida fue recolectada por GC");
                return;
            }

            if (!ventana.IsLoaded)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[Conteo] Ventana expandida cerrada");
                return;
            }

            System.Diagnostics.Debug.WriteLine(
                $"[Conteo] Actualizando ventana expandida");
            ventana.ActualizarDatos(modelo);
        }
    }
}