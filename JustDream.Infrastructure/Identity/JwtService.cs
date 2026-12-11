using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Options;
using JustDream.Infrastructure.OptionsPattern;

namespace JustDream.Infrastructure.Identity
{
    public class JwtService(IOptions<JwtOptions> options) : IJwtService
    {
        private readonly IOptions<JwtOptions> _options = options;

        public (string token, int expiresIn) GetAccessTokenAsync(ApplicationUser user)
        {
            //claims 
            Claim[] claims = [
                new (JwtRegisteredClaimNames.Sub, user.Id) ,
                new (JwtRegisteredClaimNames.Email, user.Email!) ,
                new (JwtRegisteredClaimNames.Name, user.FristName) ,
                new (JwtRegisteredClaimNames.FamilyName, user.SecondName) ,
                new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) ,


                ];

            // symmetrical
            var symmKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Value.Key));

            // signInCredentials
            var signInCredentials = new SigningCredentials(symmKey, SecurityAlgorithms.HmacSha256);

            // return the token 

            var expireIn = 5;

            var token = new JwtSecurityToken(

                issuer : _options.Value.Issuer ,
                audience : _options.Value.Audience ,
                signingCredentials: signInCredentials,
                claims : claims,
                expires : DateTime.UtcNow.AddMinutes(expireIn)
                );

            return (token: new JwtSecurityTokenHandler().WriteToken(token), expireIn: expireIn);

        }
    }
}
