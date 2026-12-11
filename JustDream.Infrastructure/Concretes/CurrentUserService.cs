using Microsoft.AspNetCore.Http;
using System.Security.Claims;
namespace JustDream.Infrastructure.Concretes
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        public string? UserId
        {
            get
            {
                var user = httpContextAccessor.HttpContext?.User;

                return user?.FindFirstValue(ClaimTypes.NameIdentifier)
                       ?? user?.FindFirstValue("sub");
            }
        }
    }
}
