using JustDream.Application.DTOs.AuthenticationProfile;
using System;
using System.Collections.Generic;
using System.Text;

namespace JustDream.Application.Services
{
    public interface IAuthService
    {
        Task<RegisterResonse> RegisterAsync(RegisterRequest request);
    }
}
