using AspBlog.Models.Domain;
using AspBlog.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspBlog.Pages;

public class RegisterModel(UserManager<AppUser> userManager) : PageModel
{
    [BindProperty]
    public RegisterRequest Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Username) || string.IsNullOrWhiteSpace(Input.Password))
        {
            ModelState.AddModelError("", "Username and Password are required");
            return Page();
        }

        if (Input.Password != Input.ConfirmPassword)
        {
            ModelState.AddModelError("", "Passwords don't match.");
            return Page();
        }

        var user = new AppUser
        {
            UserName = Input.Username,
            DspUser = Input.DisplayUsername,
            DoC = DateTime.Now
        };

        var result = await userManager.CreateAsync(user, Input.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(nameof(Input.Password), error.Description);
            
        }
        return Page();
    }
}