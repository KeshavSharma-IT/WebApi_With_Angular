using CitiesManager.Core.DTO;
using CitiesManager.Core.Identity;
using CitiesManager.Core.ServiceContracts;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CitiesManager.Core.Services
{
    public class JwtService : IJwtService
    {
        public readonly IConfiguration configuration;
        public JwtService(IConfiguration _configuration)
        {
           configuration=_configuration;
        }
        public AuthenticationResponce CreateJwtToken(ApplicationUser user)
        {
            DateTime expiration = DateTime.UtcNow.AddMinutes(Convert.ToDouble(configuration["Jwt:EXPIRATION_MINUTES"]));

            Claim[] claims = new Claim[]
            {
                 new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),  //subject- user id
                 new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),   //JTI=JWT unique  ID
                 new Claim(JwtRegisteredClaimNames.Iat,DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()) ,  //iat issues at (date time of token generated)
                 new Claim(ClaimTypes.NameIdentifier, user.Email) ,
                 new Claim(ClaimTypes.Email, user.Email) ,
                 new Claim(ClaimTypes.Name, user.PersonName) ,
            };

            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"])
                );

            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(
                configuration["Jwt:Issuer"],
                configuration["Jwt:Audiance"],
                claims,
                expires: expiration,
                signingCredentials: signingCredentials

                );

            JwtSecurityTokenHandler jwtSecurityTokenHandler= new JwtSecurityTokenHandler();

            string token=jwtSecurityTokenHandler.WriteToken(jwtSecurityToken);


            return new AuthenticationResponce()
            {
                Token = token,
                Email = user.Email,
                PersonName = user.PersonName,
                Expiration = expiration,
                RefreshToken = GenerateRefreshToken(),
                RefreshTokenExpirationDateTime = DateTime.Now.AddMinutes(Convert.ToInt32(configuration["RefreshToken:EXPIRATION_MINUTES"]))
            };


        }


        private string GenerateRefreshToken()
        {
            Byte[] bytes=new Byte[64];
            var randomNumberGenerator=RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
        public ClaimsPrincipal? GetPrincipleFromJwtToken(string? token)
        {
            var tokenValidationParameters = new TokenValidationParameters()
            {
                ValidateAudience = true    ,
                ValidAudience= configuration["Jwt:Audiance"],
                ValidateIssuer = true ,
                ValidIssuer  = configuration["Jwt:Issuer"]  ,
                IssuerSigningKey = new SymmetricSecurityKey( Encoding.UTF8.GetBytes(configuration["Jwt:Key"])),
                ValidateLifetime = false ,

            };

            JwtSecurityTokenHandler jwtSecurityTokenHandler= new JwtSecurityTokenHandler();

            ClaimsPrincipal claimsPrincipal= jwtSecurityTokenHandler.ValidateToken(token, tokenValidationParameters,out SecurityToken securityToken);


            if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,StringComparison.InvariantCultureIgnoreCase)) {
                throw new SecurityTokenException("Invalid token");
            }

            return claimsPrincipal;
        }
    }
}
