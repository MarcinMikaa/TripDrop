namespace TripDrop.Application.Common
{
    public record SupabaseSession(string AccessToken, string RefreshToken, long ExpiresAt, Guid UserId);

    public interface ISupabaseSessionService
    {
        Task<SupabaseSession?> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    }
}
