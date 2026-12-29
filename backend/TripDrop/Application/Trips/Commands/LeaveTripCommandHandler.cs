using MediatR;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Trips.Commands
{
    public class LeaveTripCommandHandler : IRequestHandler<LeaveTripCommand, Unit>
    {
        private readonly ITripRepository _repository;

        public LeaveTripCommandHandler(ITripRepository repository) => _repository = repository;

        public async Task<Unit> Handle(LeaveTripCommand request, CancellationToken cancellationToken)
        {
            var trip = TripAccessGuard.EnsureFound(
                await _repository.GetByIdAsync(request.TripId, cancellationToken));

            if (trip.OwnerId == request.CurrentUserId)
                throw new ConflictException("Organizator nie może opuścić własnej wycieczki. Możesz ją usunąć.");

            var participant = trip.Participants.FirstOrDefault(p => p.UserId == request.CurrentUserId)
                ?? throw new ForbiddenAccessException("Nie jesteś uczestnikiem tej wycieczki.");

            trip.Participants.Remove(participant);
            await _repository.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
