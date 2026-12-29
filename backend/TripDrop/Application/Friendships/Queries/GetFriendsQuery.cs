using MediatR;
using TripDrop.Application.Friendships.DTOs;

namespace TripDrop.Application.Friendships.Queries
{
    public record GetFriendsQuery(Guid CurrentUserId) : IRequest<IEnumerable<UserSummaryDto>>;
}
