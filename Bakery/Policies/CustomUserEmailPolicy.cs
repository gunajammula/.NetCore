using Bakery.Models;
using Microsoft.AspNetCore.Identity;

namespace Bakery.Policies
{
    public class CustomUserEmailPolicy:UserValidator<AppUser>
    {
        public override async Task<IdentityResult> ValidateAsync(UserManager<AppUser> manager, AppUser user)
        {
            IdentityResult result = await base.ValidateAsync(manager, user);
            List<IdentityError> errors = result.Succeeded ? new List<IdentityError>() : result.Errors.ToList();
            if (user.Email != null && user.Email.ToLower().EndsWith("@spam.com"))
            {
                errors.Add(new IdentityError
                {
                    Code = "InvalidEmailDomain",
                    Description = "Email addresses from 'spam.com' are not allowed."
                });
            }
            return errors.Count == 0 ? IdentityResult.Success : IdentityResult.Failed(errors.ToArray());
        }
    }
}
