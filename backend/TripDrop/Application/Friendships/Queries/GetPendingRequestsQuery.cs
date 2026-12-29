using MediatR;
using TripDrop.Application.Friendships.DTOs;

namespace TripDrop.Application.Friendships.Queries
{
    public record GetPendingRequestsQuery(Guid CurrentUserId) : IRequest<IEnumerable<PendingFriendRequestDto>>;
}
