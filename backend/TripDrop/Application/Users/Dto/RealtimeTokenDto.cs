namespace TripDrop.Application.Users.Dto
{
    public record RealtimeTokenDto(string SupabaseToken, string SupabaseRefreshToken, long SupabaseExpiresAt);
}
