using Bakery.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Bakery.Pages.Auth
{
     [AllowAnonymous]
    public class LoginModel : PageModel
    {
        [Required, EmailAddress,BindProperty]
        public string Email { get; set; }
        [Required, BindProperty, DataType(DataType.Password)]
        public string Password { get; set; }
        [BindProperty(SupportsGet =true)]
        public string ReturnUrl { get; set; }="/Auth/Login";

        public bool RememberMe { get; set; } = false;

        private UserManager<AppUser> userManager;
        private SignInManager<AppUser> signInManager;

        public LoginModel(UserManager<AppUser> usrMgr, SignInManager<AppUser> signInMgr)
        {
            userManager = usrMgr;
            signInManager = signInMgr;
        }

        public void OnGet(string returnUrl)
        {
         ReturnUrl = returnUrl ?? Url.Content("~/");
        }

  

        [ValidateAntiForgeryToken]
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> OnPostLoginAsync()
        {
            if(ModelState.IsValid)
            {
                AppUser user = await userManager.FindByEmailAsync(Email);
                if (user != null)
                {
                    await signInManager.SignOutAsync();
                    Microsoft.AspNetCore.Identity.SignInResult result = await signInManager.PasswordSignInAsync(user, Password, RememberMe, false);
                    if (result.Succeeded)
                    {
                        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                        {
                            return Redirect(ReturnUrl);
                        }
                        else
                        {
                            return RedirectToPage("/Login");
                        }
                    }
                }
                ModelState.AddModelError("", "Invalid name or password");
            }
            return Page();

        }
    }
}
