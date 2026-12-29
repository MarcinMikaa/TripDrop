using MediatR;
using TripDrop.Application.Common;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Entities;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Friendships.Commands
{
    public class SendFriendRequestCommandHandler : IRequestHandler<SendFriendRequestCommand, Guid>
    {
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public SendFriendRequestCommandHandler(
            IFriendshipRepository friendshipRepository,
            IUserRepository userRepository,
            IRealtimeNotifier realtimeNotifier)
        {
            _friendshipRepository = friendshipRepository;
            _userRepository = userRepository;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task<Guid> Handle(SendFriendRequestCommand request, CancellationToken cancellationToken)
        {
            if (request.AddresseeId == Guid.Empty)
                throw new RequestValidationException("Nie wskazano użytkownika.");

            if (request.RequesterId == request.AddresseeId)
                throw new RequestValidationException("Nie możesz wysłać zaproszenia do samego siebie.");

            var addressee = await _userRepository.GetByIdAsync(request.AddresseeId, cancellationToken);
            if (addressee is null)
                throw new NotFoundException("Użytkownik nie istnieje.");

            var existing = await _friendshipRepository.GetBetweenUserAsync(
                request.RequesterId, request.AddresseeId, cancellationToken);

            if (existing is not null)
                throw new ConflictException("Zaproszenie już istnieje lub jesteście już znajomymi.");

            var friendship = new Friendship(request.RequesterId, request.AddresseeId);
            await _friendshipRepository.AddAsync(friendship, cancellationToken);
            await _friendshipRepository.SaveChangesAsync(cancellationToken);

            await _realtimeNotifier.NotifyFriendRequestsChangedAsync(request.AddresseeId, cancellationToken);

            return friendship.Id;
        }
    }
}
