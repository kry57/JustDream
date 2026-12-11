using JustDream.Application.DTOs.AuthenticationProfile;
using JustDream.Infrastructure.Identity;
using Mapster;

namespace JustDream.Infrastructure.Mapping
{
    public static class MapsterConfiguration
    {
        public static void Configure()
        {
            TypeAdapterConfig<RegisterRequest, ApplicationUser>
                .NewConfig()
                .Map(dest => dest.UserName, src => $"{src.FristName}{src.SecondName}")
                .Map(dest => dest.Role, src => src.Role);

            TypeAdapterConfig<ApplicationUser, RegisterResonse>
                .NewConfig()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Email, src => src.Email)
                .Map(dest => dest.FristName, src => src.FristName)
                .Map(dest => dest.SecondName, src => src.SecondName)
                .Map(dest => dest.Role, src => src.Role);
        }
    }
}
