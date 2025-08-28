using AssetManagementSystem.Interfaces;
using AssetManagementSystem.Models.DTOs;
using log4net;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagementSystem.Services
{
    public class TokenService : ITokenService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(TokenService));
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration configuration)
        {
            _key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? throw new ArgumentNullException("Jwt:Key not set"))
            );
        }

        public Task<string> GenerateToken(EmployeeDTO user)
        {
            log.Info($"Generating token for {user.Username}");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role) // critical for [Authorize(Roles="...")]
            };

            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature);
            var token = new JwtSecurityToken(
                issuer: "AssetManagementSystem",
                audience: "AssetManagementSystemUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
            );

            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}
