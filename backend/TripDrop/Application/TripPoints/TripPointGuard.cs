using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Entities;

namespace TripDrop.Application.TripPoints
{
    public static class TripPointGuard
    {
        public const string PointNotFoundMessage = "Pinezka nie istnieje.";

        public static TripPoint EnsureFoundInTrip(TripPoint? point, Guid tripId)
        {
            if (point is null || point.TripId != tripId)
                throw new NotFoundException(PointNotFoundMessage);

            return point;
        }
    }
}
