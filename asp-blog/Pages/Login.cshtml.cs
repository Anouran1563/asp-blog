using AspBlog.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspBlog.Pages;

public class LoginModel : PageModel
{
    [BindProperty]
    public LoginRequest Input { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        return Page();
    }
}