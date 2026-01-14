using Bakery.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Bakery.Pages
{
    [Authorize]
    public class AdminModel : PageModel
    {
        private UserManager<AppUser> userManager;
        private IPasswordHasher<AppUser> passwordHasher;
        public User user { get; set; }
        public IEnumerable<AppUser> Users { get; set; }=Enumerable.Empty<AppUser>();
        public AdminModel(UserManager<AppUser> usrMgr, IPasswordHasher<AppUser> pwdHasher)
        {
            userManager = usrMgr;
            passwordHasher = pwdHasher;
        }

        
 
        public IActionResult Admin()
        {
            return Page();
        }
        [HttpPost]
        public async Task<IActionResult> OnPostCreateAsync(User user)
        {
            if (ModelState.IsValid)
            {
                AppUser appUser = new AppUser
                {
                    UserName = user.Name,
                    Email = user.Email,
                };
                IdentityResult result = await userManager.CreateAsync(appUser, user.Password);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"User '{user.Name}' was created successfully!";
                    return RedirectToAction("Admin");
                }
                else
                {
                    foreach (IdentityError error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }

            }
            return Page();

        }

        [HttpGet]
        public async Task<IActionResult> OnGetAsync()
        {
             Users = userManager.Users.ToList();
            return Page();
        }

         
        public async Task<IActionResult> UpdateAsync(User user)
        {
            var appUser = await userManager.FindByIdAsync(user.Id.ToString());
            if (appUser != null)
            {
                
                var result = await userManager.UpdateAsync(appUser);
                if (result.Succeeded)
                {
                    return RedirectToAction("Admin");
                }
                else
                {
                    foreach (IdentityError error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return Page();
        }

      
        public async Task<IActionResult> OnPostUpdateAsync(String id, String email, String password)
        {
            var appUser = await userManager.FindByIdAsync(id);
            if (appUser != null)
            {
                appUser.Email = email;
                if (!string.IsNullOrEmpty(password))
                {
                    appUser.PasswordHash = passwordHasher.HashPassword(appUser, password);
                }
                var result = await userManager.UpdateAsync(appUser);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"User '{appUser.UserName}' was updated successfully!";
                    return RedirectToAction("Admin");
                }
                else
                {
                    foreach (IdentityError error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return Page();
        }
        public async Task<IActionResult> Delete(String id)
        {
            var appUser = await userManager.FindByIdAsync(id);
            if (appUser != null)
            {
                var result = await userManager.DeleteAsync(appUser);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"User '{appUser.UserName}' was deleted successfully!";
                    return RedirectToAction("Admin");
                }
                else
                {
                    foreach (IdentityError error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return Page();
        }
    }
}
