using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Supabase.Gotrue.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Users.Queries
{
    public class LoginUserQueryHandler : IRequestHandler<LoginUserQuery, LoginResponse>
    {
        private readonly Supabase.Client _supabaseClient;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public LoginUserQueryHandler(
            Supabase.Client supabaseClient,
            IUserRepository userRepository,
            IConfiguration configuration)
        {
            _supabaseClient = supabaseClient;
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponse> Handle(LoginUserQuery request, CancellationToken cancellationToken)
        {
            var email = UserRules.NormalizeEmail(request.Email);

            if (email.Length == 0 || string.IsNullOrEmpty(request.Password))
                throw new RequestValidationException("Podaj adres e-mail i hasło.");

            Supabase.Gotrue.Session? session;
            try
            {
                session = await _supabaseClient.Auth.SignIn(email, request.Password);
            }
            catch (GotrueException)
            {
                throw new AuthenticationFailedException("Nieprawidłowy email lub hasło.");
            }

            if (string.IsNullOrEmpty(session?.AccessToken) || string.IsNullOrEmpty(session.RefreshToken))
                throw new InvalidOperationException("Dostawca tożsamości nie zwrócił pełnej sesji.");

            var user = await _userRepository.GetByEmailAsync(email, cancellationToken)
                ?? throw new AuthenticationFailedException("Konto istnieje w systemie uwierzytelniania, ale brak profilu użytkownika.");

            var token = GenerateJwt(user.Id, user.Email, user.Username);
            var supabaseExpiresAt = DateTimeOffset.UtcNow.AddSeconds(session.ExpiresIn).ToUnixTimeSeconds();

            return new LoginResponse(
                user.Id,
                token,
                user.Username,
                session.AccessToken,
                session.RefreshToken,
                supabaseExpiresAt);
        }

        private string GenerateJwt(Guid userId, string email, string username)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim("username", username),
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}