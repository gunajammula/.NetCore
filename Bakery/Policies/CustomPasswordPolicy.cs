using Bakery.Models;
using Microsoft.AspNetCore.Identity;

namespace Bakery.Policies
{
    public class CustomPasswordPolicy:PasswordValidator<AppUser>
    {
        public override async Task<IdentityResult> ValidateAsync(UserManager<AppUser> manager, AppUser user, string password)
        {
            IdentityResult result = await base.ValidateAsync(manager, user, password);
            List<IdentityError> errors = result.Succeeded ? new List<IdentityError>() : result.Errors.ToList();
            if (password.ToLower().Contains(user.UserName.ToLower()))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordContainsUserName",
                    Description = "Password cannot contain username."
                });
            }
            if (password.ToLower().Contains("bakery"))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordContainsBakery",
                    Description = "Password cannot contain the word 'bakery'."
                });
            }
            return errors.Count == 0 ? IdentityResult.Success : IdentityResult.Failed(errors.ToArray());
        }
    }
}
