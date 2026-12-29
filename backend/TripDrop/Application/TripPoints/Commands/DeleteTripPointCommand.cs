using MediatR;

namespace TripDrop.Application.TripPoints.Commands
{
    public record DeleteTripPointCommand(Guid TripId, Guid TripPointId, Guid CurrentUserId) : IRequest<Unit>;
}
