using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TripDrop.Application.Common;

namespace TripDrop.Infrastructure.Auth
{
    public class SupabaseSessionService : ISupabaseSessionService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SupabaseSessionService> _logger;
        private readonly string _supabaseUrl;
        private readonly string _apiKey;

        public SupabaseSessionService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<SupabaseSessionService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _supabaseUrl = (configuration["Supabase:Url"]
                ?? throw new InvalidOperationException("Brak konfiguracji Supabase:Url.")).TrimEnd('/');
            _apiKey = configuration["Supabase:Key"]
                ?? throw new InvalidOperationException("Brak konfiguracji Supabase:Key.");
        }

        public async Task<SupabaseSession?> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_supabaseUrl}/auth/v1/token?grant_type=refresh_token")
            {
                Content = JsonContent.Create(new { refresh_token = refreshToken })
            };
            request.Headers.Add("apikey", _apiKey);

            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                return null;

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("Odświeżenie sesji Supabase nieudane: {Status} {Body}", response.StatusCode, body);
                throw new HttpRequestException($"Supabase Auth zwrócił status {(int)response.StatusCode}.");
            }

            var payload = await response.Content.ReadFromJsonAsync<RefreshResponse>(cancellationToken: cancellationToken);

            if (payload is null ||
                string.IsNullOrEmpty(payload.AccessToken) ||
                string.IsNullOrEmpty(payload.RefreshToken) ||
                !Guid.TryParse(payload.User?.Id, out var userId))
                throw new InvalidOperationException("Supabase Auth zwrócił niepełną sesję.");

            var expiresAt = payload.ExpiresAt > 0
                ? payload.ExpiresAt
                : DateTimeOffset.UtcNow.AddSeconds(payload.ExpiresIn).ToUnixTimeSeconds();

            return new SupabaseSession(payload.AccessToken, payload.RefreshToken, expiresAt, userId);
        }

        private sealed record RefreshResponse(
            [property: JsonPropertyName("access_token")] string? AccessToken,
            [property: JsonPropertyName("refresh_token")] string? RefreshToken,
            [property: JsonPropertyName("expires_in")] long ExpiresIn,
            [property: JsonPropertyName("expires_at")] long ExpiresAt,
            [property: JsonPropertyName("user")] RefreshUser? User);

        private sealed record RefreshUser(
            [property: JsonPropertyName("id")] string? Id);
    }
}
