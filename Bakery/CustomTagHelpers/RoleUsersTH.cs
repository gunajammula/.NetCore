using Bakery.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Bakery.CustomTagHelpers
{
    [HtmlTargetElement("td",Attributes ="i-role")]
    public class RoleUsersTH:TagHelper
    {
        private UserManager<AppUser> userManager;   
        private RoleManager<IdentityRole> roleManager;
        public RoleUsersTH(UserManager<AppUser> usrMgr, RoleManager<IdentityRole> roleMgr)
        {
            userManager = usrMgr;
            roleManager = roleMgr;
        }   
        [HtmlAttributeName("i-role")]
        public string RoleName { get; set; } = string.Empty;
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            List<string> names=new List<string>();
            IdentityRole role=await roleManager.FindByNameAsync(RoleName);
            if(role!=null )
            {
                foreach(var user in userManager.Users)
                {
                    if(user !=null && await userManager.IsInRoleAsync(user,RoleName))
                    {
                        names.Add(user.UserName);
                    }
                }
            }
            output.Content.SetContent(names.Count == 0 ? "No Users" : string.Join(", ", names));
        }

    }
}
