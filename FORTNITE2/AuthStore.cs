using System;

namespace FORTNITE2
{
    // Almacenamiento de la cuenta registrada (sencillo, en memoria).
    // No usar en producción sin hashing/seguridad.
    public static class AuthStore
    {
        private static Profile _registered;

        public static bool IsRegistered => _registered != null;

        public static Profile Current => _registered;

        public static void Register(Profile profile)
        {
            _registered = profile ?? throw new ArgumentNullException(nameof(profile));
            // También guardamos en el listado de perfiles para poder verlos en ProfilesWindow
            ProfilesStore.AddProfile(profile);
        }

        public static bool Validate(string username, string password)
        {
            if (_registered == null) return false;
            return string.Equals(_registered.Username, username) && string.Equals(_registered.Password, password);
        }

        public static void Clear()
        {
            _registered = null;
        }
    }
}