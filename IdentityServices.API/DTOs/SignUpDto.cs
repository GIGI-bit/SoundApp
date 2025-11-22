namespace IdentityServices.API.DTOs
{
    public class SignUpDto
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? Image { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
    }
}
