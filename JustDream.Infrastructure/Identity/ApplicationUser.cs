namespace JustDream.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FristName { get; set; } = string.Empty; 
        public string SecondName { get; set; } = string.Empty; 
        public string Role {  get; set; } = string.Empty;
    }
}
