using MeaxMobile.Presentation.Views.Calidad;
using MeaxMobile.Presentation.Views.Configuracion;
using MeaxMobile.Presentation.Views.Ingenieria;
using MeaxMobile.Presentation.Views.MejoraContinua;
using MeaxMobile.Presentation.Views.Produccion;
using MeaxMobile.Presentation.Views.RecursosHumanos;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MeaxMobile
{
    public partial class MainWindow : Window
    {
        private bool _sidebarOpen = true;
        private bool _loginPanelOpen = false;
        private bool _sesionActiva = false;
        private const double SidebarOpenWidth = 230;
        private const double SidebarClosedWidth = 0;
        private Button? _activeButton;

        public MainWindow()
        {
            InitializeComponent();
            SetActive(BtnProduccion);
            NavigateTo("Producción", new ProduccionView());
        }

        // ── Navegación ────────────────────────────────────────────────
        private void NavigateTo(string title, UserControl view)
        {
            PageTitle.Text = title;
            MainContent.Content = view;
        }

        private void SetActive(Button btn)
        {
            if (_activeButton != null)
                _activeButton.Style = (Style)FindResource("MenuButtonStyle");
            btn.Style = (Style)FindResource("MenuButtonActiveStyle");
            _activeButton = btn;
        }

        private void BtnProduccion_Click(object sender, RoutedEventArgs e)
        {
            SetActive(BtnProduccion);
            var vista = new ProduccionView();

            // Cuando la vista hija pida navegar, lo manejamos aquí
            vista.OnNavegar += (titulo, subVista) =>
            {
                PageTitle.Text = titulo;
                MainContent.Content = subVista;
            };

            NavigateTo("Producción", vista);
        }

        private void BtnIngenieria_Click(object sender, RoutedEventArgs e)
        { SetActive(BtnIngenieria); NavigateTo("Ingeniería", new IngenieriaView()); }

        private void BtnCalidad_Click(object sender, RoutedEventArgs e)
        { SetActive(BtnCalidad); NavigateTo("Calidad", new CalidadView()); }

        private void BtnMejora_Click(object sender, RoutedEventArgs e)
        { SetActive(BtnMejora); NavigateTo("Mejora Continua", new MejoraView()); }

        private void BtnRH_Click(object sender, RoutedEventArgs e)
        { SetActive(BtnRH); NavigateTo("Recursos Humanos", new RecursosHumanosView()); }

        private void BtnConfiguracion_Click(object sender, RoutedEventArgs e)
        { SetActive(BtnConfiguracion); NavigateTo("Configuración", new ConfiguracionView()); }

        // ── Toggle panel login ────────────────────────────────────────
        private void BtnToggleLogin_Click(object sender, RoutedEventArgs e)
        {
            _loginPanelOpen = !_loginPanelOpen;
            PanelLoginDesplegable.Visibility = _loginPanelOpen
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // ── Login ─────────────────────────────────────────────────────
        private void BtnEntrar_Click(object sender, RoutedEventArgs e)
            => IntentarLogin();

        private void TxtEmpleado_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) IntentarLogin();
        }

        private void IntentarLogin()
        {
            string num = TxtEmpleado.Text.Trim();
            if (string.IsNullOrEmpty(num)) return;

            // ── Aquí irá la llamada a Application → Infrastructure
            // Por ahora datos de prueba
            if (num == "9999")
            {
                MostrarSesion("Fabian Gonzalez", "9999");
            }
            else
            {
                LblLoginError.Visibility = Visibility.Visible;
            }
        }

        private void MostrarSesion(string nombre, string numEmpleado)
        {
            _sesionActiva = true;

            // Cambiar formulario por info de sesión
            PanelFormLogin.Visibility = Visibility.Collapsed;
            PanelInfoSesion.Visibility = Visibility.Visible;
            LblLoginError.Visibility = Visibility.Collapsed;

            LblNombreUsuario.Text = nombre;
            LblNumEmpleado.Text = numEmpleado;

            // Footer: mostrar nombre si sidebar abierta
            FooterVersionSolo.Visibility = Visibility.Collapsed;
            FooterUserInfo.Visibility = _sidebarOpen
                ? Visibility.Visible
                : Visibility.Collapsed;
            FooterNombre.Text = nombre.Split(' ')[0]; // solo primer nombre

            // Avatar: inicial en lugar de ícono
            var avatarText = (TextBlock)BtnToggleLogin
                .Template.FindName("AvatarInicial", BtnToggleLogin);
            if (avatarText != null)
                avatarText.Text = nombre.Substring(0, 1).ToUpper();

            TxtEmpleado.Text = string.Empty;

            // Cerrar panel automáticamente
            _loginPanelOpen = false;
            PanelLoginDesplegable.Visibility = Visibility.Collapsed;
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            _sesionActiva = false;

            PanelFormLogin.Visibility = Visibility.Visible;
            PanelInfoSesion.Visibility = Visibility.Collapsed;

            FooterUserInfo.Visibility = Visibility.Collapsed;
            FooterVersionSolo.Visibility = Visibility.Visible;

            var avatarText = (TextBlock)BtnToggleLogin
                .Template.FindName("AvatarInicial", BtnToggleLogin);
            if (avatarText != null)
                avatarText.Text = "👤";

            _loginPanelOpen = false;
            PanelLoginDesplegable.Visibility = Visibility.Collapsed;
        }

        // ── Sidebar toggle ────────────────────────────────────────────
        private void ToggleSidebar_Click(object sender, RoutedEventArgs e)
        {
            bool closing = _sidebarOpen;
            double to = closing ? SidebarClosedWidth : SidebarOpenWidth;
            Visibility txt = closing ? Visibility.Collapsed : Visibility.Visible;

            AppTitle.Visibility = txt;
            LblProduccion.Visibility = txt;
            LblIngenieria.Visibility = txt;
            LblCalidad.Visibility = txt;
            LblMejora.Visibility = txt;
            LblRH.Visibility = txt;
            LblConfiguracion.Visibility = txt;

            // Footer: ocultar texto al cerrar
            if (_sesionActiva)
                FooterUserInfo.Visibility = txt;
            else
                FooterVersionSolo.Visibility = txt;

            // Cerrar panel login si estaba abierto
            if (closing && _loginPanelOpen)
            {
                _loginPanelOpen = false;
                PanelLoginDesplegable.Visibility = Visibility.Collapsed;
            }

            HamburgerWhenHidden.Visibility = closing
                ? Visibility.Visible
                : Visibility.Collapsed;

            SidebarColumn.Width = new GridLength(to);
            _sidebarOpen = !_sidebarOpen;
        }
    }
}