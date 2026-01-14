using Bakery.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Bakery.Pages.Auth
{
    public class LogoutModel : PageModel
    {
       
        private SignInManager<AppUser> SignInManager;
        public LogoutModel(SignInManager<AppUser> signInManager)
        {
            SignInManager = signInManager;
        }
        public async Task<IActionResult> OnPostAsync()
        {
            await HttpContext.SignOutAsync();
            await SignInManager.SignOutAsync();

            return RedirectToPage("/Auth/Login");
        }
    }
}
