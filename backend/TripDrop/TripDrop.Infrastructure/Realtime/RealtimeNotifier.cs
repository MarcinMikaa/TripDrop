using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using TripDrop.Application.Common;

namespace TripDrop.Infrastructure.Realtime
{
    public class RealtimeNotifier : IRealtimeNotifier
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<RealtimeNotifier> _logger;
        private readonly string? _supabaseUrl;
        private readonly string? _serviceKey;

        public RealtimeNotifier(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<RealtimeNotifier> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _supabaseUrl = configuration["Supabase:Url"]?.TrimEnd('/');
            _serviceKey = configuration["Supabase:ServiceRoleKey"];
        }

        public Task NotifyTripPointsChangedAsync(Guid tripId, CancellationToken cancellationToken)
            => BroadcastAsync($"trip:{tripId}", "points_changed", new { tripId }, cancellationToken);

        public Task NotifyTripPlanLockChangedAsync(Guid tripId, bool isPlanLocked, CancellationToken cancellationToken)
            => BroadcastAsync($"trip:{tripId}", "plan_lock_changed", new { tripId, isPlanLocked }, cancellationToken);

        public Task NotifyFriendRequestsChangedAsync(Guid userId, CancellationToken cancellationToken)
            => BroadcastAsync($"user:{userId}", "friend_requests_changed", new { userId }, cancellationToken);

        private async Task BroadcastAsync(string topic, string eventName, object data, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_supabaseUrl) || string.IsNullOrWhiteSpace(_serviceKey))
            {
                _logger.LogWarning("Pominięto powiadomienie realtime na temat {Topic}: brak Supabase:Url lub Supabase:ServiceRoleKey w konfiguracji.", topic);
                return;
            }

            var url = $"{_supabaseUrl}/realtime/v1/api/broadcast/{topic}/events/{eventName}?private=true";

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(data)
            };
            request.Headers.Add("apikey", _serviceKey);
            request.Headers.Add("Authorization", $"Bearer {_serviceKey}");

            try
            {
                using var response = await _httpClient.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogWarning("Broadcast na temat {Topic} nieudany: {Status} {Body}", topic, response.StatusCode, body);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Nie udało się wysłać powiadomienia realtime na temat {Topic}", topic);
            }
        }
    }
}
