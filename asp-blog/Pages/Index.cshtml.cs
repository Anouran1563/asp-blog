using AspBlog.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AspBlog.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        private readonly UserManager<AppUser> _userManager;

        public string WelcomeName { get; private set; } = "Guest";

        public IndexModel(ILogger<IndexModel> logger, UserManager<AppUser> userManager)
        {
            _logger = logger;
            _userManager = userManager;
        }

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                WelcomeName = string.IsNullOrWhiteSpace(user.DspUser) ? user.UserName! : user.DspUser;
            }
        }
    }
}
