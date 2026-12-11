using JustDream.Application.DTOs.AuthenticationProfile;
using JustDream.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JustDream.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var user = await  _authService.RegisterAsync(request);

            return  Ok(user);
        }
        //[HttpGet("id")]
        //public IActionResult GetById([FromRoute] string id)
        //{
        //    return Ok();
        //}
    }
}
