namespace FORTNITE2
{
    public class Profile
    {
        public string Username { get; set; }
        public string Email { get; set; }
        // No almacenar contraseñas en claro en producción
        public string Password { get; set; }
    }
}
