using JustDream.Application.DTOs.AuthenticationProfile;
using JustDream.Application.Services;
using JustDream.Infrastructure.Identity;
using MapsterMapper;


namespace JustDream.Infrastructure.Concretes
{
    public class AuthService(UserManager<ApplicationUser> userManager , IMapper mapper) : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IMapper _mapper = mapper;

        public async Task<RegisterResonse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);

            if (existingUser is not null)
                throw new Exception("Email already exists.");



            var user = _mapper.Map<ApplicationUser>(request);

            var createUser = await _userManager.CreateAsync(user, request.Password);

            if (!createUser.Succeeded)
                throw new Exception(string.Join(", ", createUser.Errors.Select(e => e.Description)));
                                    
            return _mapper.Map<RegisterResonse>(user);


        }
    }
}
