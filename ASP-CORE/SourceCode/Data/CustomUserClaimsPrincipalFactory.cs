using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace _31241026283_NguyenThiHoaiThuong.Data
{
    public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<IdentityUser, IdentityRole>
    {
        public CustomUserClaimsPrincipalFactory(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(IdentityUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            var roles = await UserManager.GetRolesAsync(user);

            // Nếu người dùng chưa có Role nào, mặc định gán Role "Customer"
            if (!roles.Any())
            {
                await UserManager.AddToRoleAsync(user, "Customer");
                identity.AddClaim(new Claim(ClaimTypes.Role, "Customer"));
            }

            return identity;
        }
    }
}
