using System.Windows;

namespace FORTNITE2
{
    public partial class ProfilesWindow : Window
    {
        public ProfilesWindow()
        {
            InitializeComponent();
            ProfilesDataGrid.ItemsSource = ProfilesStore.Profiles;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProfilesDataGrid.SelectedItem as Profile;
            if (selected == null)
            {
                MessageBox.Show("Selecciona un perfil para borrar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ProfilesStore.RemoveProfile(selected);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
