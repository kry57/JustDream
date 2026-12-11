namespace JustDream.Infrastructure.Identity
{
    public interface IJwtService
    {
        (string token, int expiresIn) GetAccessTokenAsync(ApplicationUser user);
    }
}
