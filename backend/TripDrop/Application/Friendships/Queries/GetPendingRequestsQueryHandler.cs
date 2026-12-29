using MediatR;
using TripDrop.Application.Friendships.DTOs;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Friendships.Queries
{
    public class GetPendingRequestsQueryHandler : IRequestHandler<GetPendingRequestsQuery, IEnumerable<PendingFriendRequestDto>>
    {
        private readonly IFriendshipRepository _friendshipRepository;

        public GetPendingRequestsQueryHandler(IFriendshipRepository friendshipRepository)
        {
            _friendshipRepository = friendshipRepository;
        }

        public async Task<IEnumerable<PendingFriendRequestDto>> Handle(GetPendingRequestsQuery request, CancellationToken cancellationToken)
        {
            var pending = await _friendshipRepository.GetPendingForUserAsync(request.CurrentUserId, cancellationToken);

            return pending
                .Where(f => f.Requester is not null)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new PendingFriendRequestDto(
                    f.Id,
                    new UserSummaryDto(f.Requester.Id, f.Requester.Username),
                    f.CreatedAt))
                .ToList();
        }
    }
}
