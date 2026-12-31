namespace AspBlog.Models.ViewModels
{
    public class RegisterRequest
    {
        public Guid Id { get; set; }
        public string? Username { get; set; }
        public string? DisplayUsername { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}