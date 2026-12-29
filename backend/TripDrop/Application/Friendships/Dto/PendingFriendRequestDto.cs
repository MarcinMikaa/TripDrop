namespace TripDrop.Application.Friendships.DTOs
{
    public record PendingFriendRequestDto(Guid Id, UserSummaryDto Requester, DateTime CreatedAt);
}
