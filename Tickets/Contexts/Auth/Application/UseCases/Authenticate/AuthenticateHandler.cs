using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Tickets.Contexts.Auth.Application.Responses;
using Tickets.Contexts.Auth.Domain.Interfaces;

namespace Tickets.Contexts.Auth.Application.UseCases.Authenticate
{
    public class AuthenticateHandler : IRequestHandler<AuthenticateCommand, AuthResponse>
    {
        private readonly IUserRepository _repository;
        private readonly IConfiguration _configuration;

        public AuthenticateHandler(IUserRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task<AuthResponse> Handle(AuthenticateCommand command, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByEmailAsync(command.Email)
                ?? throw new UnauthorizedAccessException("Invalid credentials.");

            var passwordValid = BCrypt.Net.BCrypt.Verify(command.Password, user.PasswordHash);
            if (!passwordValid)
                throw new UnauthorizedAccessException("Invalid credentials.");

            var expiresAt = DateTime.UtcNow.AddHours(
                double.Parse(_configuration["Jwt:ExpirationHours"]!));

            var token = GenerateToken(user.Id, user.Email, user.Name, expiresAt);

            return new AuthResponse { Token = token, ExpiresAt = expiresAt };
        }

        private string GenerateToken(Guid userId, string email, string name, DateTime expiresAt)
        {
            // Claims são as informações que ficam dentro do token
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Name, name),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
