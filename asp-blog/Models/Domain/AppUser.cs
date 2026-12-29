using Microsoft.AspNetCore.Identity;

namespace AspBlog.Models.Domain;

public class AppUser : IdentityUser
{
    public string? DspUser { get; set; }
    public DateTime? DoC { get; set; }
}