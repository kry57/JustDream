namespace JustDream.Application.DTOs.AuthenticationProfile
{
    public record RegisterRequest(
        string FristName , 
        string SecondName,
        string Email,
        string Password,
        string Role 

     );
}
