using System.Windows;

namespace FORTNITE2
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = RegUsernameTextBox.Text?.Trim() ?? string.Empty;
            string email = RegEmailTextBox.Text?.Trim() ?? string.Empty;
            string password = RegPasswordBox.Password ?? string.Empty;
            string confirm = RegConfirmPasswordBox.Password ?? string.Empty;
            bool termsAccepted = TermsCheckBox.IsChecked == true;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Introduce un nombre de usuario.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Introduce un correo electrónico.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Introduce una contraseña.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!termsAccepted)
            {
                MessageBox.Show("Debes aceptar los términos y condiciones.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var profile = new Profile
            {
                Username = username,
                Email = email,
                Password = password
            };

            AuthStore.Register(profile);

            MessageBox.Show("Registro completado. Ahora puedes iniciar sesión.", "Registro", MessageBoxButton.OK, MessageBoxImage.Information);

            // Cerrar y volver al login (MainWindow sigue abierto si fue el Owner)
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
