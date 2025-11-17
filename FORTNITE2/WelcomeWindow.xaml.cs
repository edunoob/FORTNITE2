using System.Windows;

namespace FORTNITE2
{
    public partial class WelcomeWindow : Window
    {
        public WelcomeWindow()
        {
            InitializeComponent();
        }

        private void CreateProfile_Click(object sender, RoutedEventArgs e)
        {
            var create = new CreateProfileWindow { Owner = this };
            // Modal para que al SALIR vuelva a esta ventana
            create.ShowDialog();
        }

        private void ViewProfile_Click(object sender, RoutedEventArgs e)
        {
            // Abrir la ventana de perfiles como modal. Al cerrarla volveremos a WelcomeWindow automáticamente.
            var profiles = new ProfilesWindow { Owner = this };
            profiles.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            // Al cerrar sesión se abre la ventana de login y se cierra la de bienvenida
            var login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}