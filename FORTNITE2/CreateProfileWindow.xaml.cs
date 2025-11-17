using System.Windows;

namespace FORTNITE2
{
    public partial class CreateProfileWindow : Window
    {
        public CreateProfileWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var user = ProfileUsernameTextBox.Text ?? string.Empty;
            var email = ProfileEmailTextBox.Text ?? string.Empty;
            var pw = ProfilePasswordBox.Password ?? string.Empty;
            var confirm = ProfileConfirmPasswordBox.Password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Usuario y correo obligatorios.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (pw != confirm)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Guardar perfil en ProfilesStore
            var profile = new Profile { Username = user, Email = email, Password = pw };
            ProfilesStore.AddProfile(profile);

            MessageBox.Show("Perfil creado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            // Volver a la ventana de bienvenida (si existe)
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
            this.Close();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            // Redirigir a WelcomeWindow: si Owner existe, mostrarlo; si no crear uno nuevo.
            if (this.Owner != null)
            {
                this.Owner.Show();
            }
            else
            {
                var welcome = new WelcomeWindow();
                welcome.Show();
            }

            this.Close();
        }
    }
}