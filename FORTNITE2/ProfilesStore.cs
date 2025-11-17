using System.Collections.ObjectModel;

namespace FORTNITE2
{
    // Almacenamiento simple de perfiles en memoria
    public static class ProfilesStore
    {
        private static ObservableCollection<Profile> _profiles = new ObservableCollection<Profile>();

        public static ObservableCollection<Profile> Profiles => _profiles;

        public static void AddProfile(Profile p)
        {
            _profiles.Add(p);
        }

        public static void RemoveProfile(Profile p)
        {
            _profiles.Remove(p);
        }
    }
}
