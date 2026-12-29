using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Entities;
using TripDrop.Domain.Enums;

namespace TripDrop.Application.Friendships
{
    public static class FriendshipGuard
    {
        public static Friendship EnsurePendingForAddressee(Friendship? friendship, Guid currentUserId)
        {
            if (friendship is null)
                throw new NotFoundException("Zaproszenie nie istnieje.");

            if (friendship.AddresseeId != currentUserId)
                throw new ForbiddenAccessException("To zaproszenie nie jest skierowane do Ciebie.");

            if (friendship.Status != FriendshipStatus.Pending)
                throw new ConflictException("To zaproszenie zostało już rozpatrzone.");

            return friendship;
        }
    }
}
