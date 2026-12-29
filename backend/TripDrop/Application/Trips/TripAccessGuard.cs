using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Entities;

namespace TripDrop.Application.Trips
{
    public static class TripAccessGuard
    {
        public const string TripNotFoundMessage = "Wycieczka nie istnieje.";
        public const string NoAccessMessage = "Brak dostępu do tej wycieczki.";

        public static Trip EnsureFound(Trip? trip)
        {
            return trip ?? throw new NotFoundException(TripNotFoundMessage);
        }

        public static bool IsMember(Trip trip, Guid userId)
        {
            return trip.OwnerId == userId || trip.Participants.Any(p => p.UserId == userId);
        }

        public static void EnsureMember(Trip trip, Guid userId)
        {
            if (!IsMember(trip, userId))
                throw new ForbiddenAccessException(NoAccessMessage);
        }

        public static void EnsureOwner(Trip trip, Guid userId, string message)
        {
            if (trip.OwnerId != userId)
                throw new ForbiddenAccessException(message);
        }
    }
}
