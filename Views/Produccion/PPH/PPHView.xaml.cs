using MeaxMobile.Application.Services;
using MeaxMobile.Models.Produccion;
using MeaxMobile.Presentation.Views.Produccion.PPH.Modos;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace MeaxMobile.Presentation.Views.Produccion.PPH
{
    public partial class PPHView : UserControl
    {
        private readonly PPHService _service = new();
        private readonly DispatcherTimer _timer = new();
        private bool _filtrosAbiertos = true;
        private const double FiltrosAncho = 200;
        private Button? _modoActivo;

        private int _idLinea = 0;
        private int _idEstacion = 0;
        private string _nombreLinea = string.Empty;
        private string _estacion = string.Empty;
        private int _nave = 1;

        public PPHView()
        {
            InitializeComponent();
            DpFecha.SelectedDate = DateTime.Today;

            _timer.Interval = TimeSpan.FromMinutes(5);
            _timer.Tick += async (_, _) => await RefrescarVistaAsync();
            _timer.Start();

            _modoActivo = BtnModoPPH;
            Loaded += async (_, _) => await CargarLineasAsync();
        }

        // ── Líneas ────────────────────────────────────────────────────
        private async System.Threading.Tasks.Task CargarLineasAsync()
        {
            try
            {
                var lineas = await _service.ObtenerLineasAsync(_nave);
                CmbLinea.Items.Clear();

                foreach (var l in lineas)
                    CmbLinea.Items.Add(l);

                CmbLinea.DisplayMemberPath = "NombreLinea";

                if (CmbLinea.Items.Count > 0)
                    CmbLinea.SelectedIndex = 0;

                System.Diagnostics.Debug.WriteLine(
                    $"[PPH] Líneas cargadas: {lineas.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[PPH] Error cargando líneas: {ex.Message}");
            }
        }

        private async void Nave_Checked(object sender, RoutedEventArgs e)
        {
            _nave = RbNave1.IsChecked == true ? 1
                  : RbNave2.IsChecked == true ? 2 : 3;
            await CargarLineasAsync();
        }

        // ── Estaciones ────────────────────────────────────────────────
        private async void CmbLinea_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (CmbLinea.SelectedItem is not LineaModel linea) return;

            _idLinea = linea.IdLinea;
            _nombreLinea = linea.NombreLinea;

            try
            {
                var estaciones = await _service.ObtenerEstacionesAsync(
                    _idLinea, _nombreLinea);

                CmbEstacion.Items.Clear();
                foreach (var est in estaciones)
                    CmbEstacion.Items.Add(est);

                CmbEstacion.DisplayMemberPath = "EstacionConcatenada";

                if (CmbEstacion.Items.Count > 0)
                {
                    CmbEstacion.SelectedIndex = 0;
                    AsignarEstacion(CmbEstacion.Items[0]);
                }

                System.Diagnostics.Debug.WriteLine(
                    $"[PPH] Estaciones cargadas: {estaciones.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[PPH] Error cargando estaciones: {ex.Message}");
            }

            ActualizarInfoLinea();
        }

        private void CmbEstacion_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            if (CmbEstacion.SelectedItem == null) return;
            AsignarEstacion(CmbEstacion.SelectedItem);
            ActualizarInfoLinea();
        }

        private void AsignarEstacion(object item)
        {
            if (item is EstacionModel est)
            {
                _estacion = est.NombreEstacion;
                _idEstacion = est.IdEstacion;
                System.Diagnostics.Debug.WriteLine(
                    $"[PPH] Estación asignada: {_estacion}");
            }
        }

        // ── Fecha ─────────────────────────────────────────────────────
        private void DpFecha_Changed(object sender, SelectionChangedEventArgs e)
        {
            bool esHoy = DpFecha.SelectedDate?.Date == DateTime.Today;
            _timer.IsEnabled = esHoy;
            IndTimer.Fill = new SolidColorBrush(esHoy
                ? Color.FromRgb(46, 204, 113)
                : Color.FromRgb(180, 180, 180));
            LblTimer.Text = esHoy ? "Auto: activo" : "Auto: pausado";
        }

        // ── Modos ─────────────────────────────────────────────────────
        private async void BtnModoPPH_Click(object sender, RoutedEventArgs e)
        {
            SetModoActivo(BtnModoPPH);
            LblModoActual.Text = "PPH — Gráficas";
            await CargarModoAsync();
        }

        private async void BtnModoPPHMDW_Click(object sender, RoutedEventArgs e)
        {
            SetModoActivo(BtnModoPPHMDW);
            LblModoActual.Text = "PPH / MDW";
            await CargarModoAsync();
        }

        private async void BtnModoConteo_Click(object sender, RoutedEventArgs e)
        {
            SetModoActivo(BtnModoConteo);
            LblModoActual.Text = "PPH Conteo";
            await CargarModoAsync();
        }

        private void SetModoActivo(Button btn)
        {
            if (_modoActivo != null)
                _modoActivo.Style = (Style)FindResource("ModeButtonStyle");
            btn.Style = (Style)FindResource("ModeButtonActiveStyle");
            _modoActivo = btn;
        }

        // ── Carga de modo — método único ──────────────────────────────
        private async System.Threading.Tasks.Task CargarModoAsync()
        {
            System.Diagnostics.Debug.WriteLine(
                $"[PPH] Cargando | idLinea={_idLinea} " +
                $"| linea={_nombreLinea} | estacion={_estacion}");

            if (_idLinea == 0 || string.IsNullOrEmpty(_estacion))
            {
                ContenidoPPH.Content = new System.Windows.Controls.TextBlock
                {
                    Text = "Selecciona línea y estación",
                    Foreground = (Brush)FindResource("AccentLightBrush"),
                    FontSize = 16,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                return;
            }

            var fecha = DpFecha.SelectedDate ?? DateTime.Today;

            try
            {
                if (_modoActivo == BtnModoPPH)
                {
                    var vista = new PPHGraficasView();
                    ContenidoPPH.Content = vista;
                    await vista.CargarAsync(_service, _idLinea, _nombreLinea,
                        _estacion, _idEstacion, fecha);
                }
                else if (_modoActivo == BtnModoPPHMDW)
                {
                    var vista = new PPHMdwView();
                    ContenidoPPH.Content = vista;
                    await vista.CargarAsync(_service, _idLinea, _nombreLinea,
                        _estacion, _idEstacion, fecha);
                }
                else
                {
                    if (ContenidoPPH.Content is PPHConteoView vistaExistente)
                        await vistaExistente.CargarAsync(_service, _idLinea,
                            _nombreLinea, _estacion, _idEstacion, fecha);
                    else
                    {
                        var vista = new PPHConteoView();
                        ContenidoPPH.Content = vista;
                        await vista.CargarAsync(_service, _idLinea,
                            _nombreLinea, _estacion, _idEstacion, fecha);
                    }
                }

                LblUltimaActualizacion.Text =
                    $"Actualizado: {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[PPH] Error en CargarModoAsync: {ex.Message}");

                ContenidoPPH.Content = new System.Windows.Controls.TextBlock
                {
                    Text = $"Error: {ex.Message}",
                    Foreground = Brushes.Red,
                    FontSize = 13,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(16),
                    VerticalAlignment = VerticalAlignment.Top
                };
            }
        }

        private async System.Threading.Tasks.Task RefrescarVistaAsync()
            => await CargarModoAsync();

        private void ActualizarInfoLinea()
        {
            LblLineaActiva.Text = string.IsNullOrEmpty(_nombreLinea)
                ? string.Empty
                : $"{_nombreLinea}  ·  {_estacion}";
        }

        // ── Toggle filtros ────────────────────────────────────────────
        private void ToggleFiltros_Click(object sender, RoutedEventArgs e)
        {
            _filtrosAbiertos = !_filtrosAbiertos;
            ColFiltros.Width = new GridLength(
                _filtrosAbiertos ? FiltrosAncho : 0);
            BtnFiltrosHidden.Visibility = _filtrosAbiertos
                ? Visibility.Collapsed
                : Visibility.Visible;
        }
    }
}