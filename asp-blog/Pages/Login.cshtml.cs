using AspBlog.Models.Domain;
using AspBlog.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspBlog.Pages;

public class LoginModel(UserManager<AppUser> userManager) : PageModel
{
    [BindProperty]
    public LoginRequest Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult>OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Username) || string.IsNullOrWhiteSpace((Input.Password)))
        {
            ModelState.AddModelError("", "Invalid Username or Password.");
            return Page();
        }
        return Page();
    }
}