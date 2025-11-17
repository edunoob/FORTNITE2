using System;
using System.Windows;

namespace FORTNITE2
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenRegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Abrir modal para registrarse; al cerrar volvemos al login
            var registerWindow = new RegisterWindow { Owner = this };
            registerWindow.ShowDialog();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredUser = UsernameTextBox.Text ?? string.Empty;
            string enteredPassword = PasswordBox.Password ?? string.Empty;

            if (!AuthStore.IsRegistered || !AuthStore.Validate(enteredUser, enteredPassword))
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Credenciales correctas: abrir WelcomeWindow
            var welcome = new WelcomeWindow();
            welcome.Show();

            // Cerrar ventana de login
            this.Close();
        }
    }
}


