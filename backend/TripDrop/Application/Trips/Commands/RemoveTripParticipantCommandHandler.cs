using MediatR;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Trips.Commands
{
    public class RemoveTripParticipantCommandHandler : IRequestHandler<RemoveTripParticipantCommand, Unit>
    {
        private readonly ITripRepository _repository;

        public RemoveTripParticipantCommandHandler(ITripRepository repository) => _repository = repository;

        public async Task<Unit> Handle(RemoveTripParticipantCommand request, CancellationToken cancellationToken)
        {
            var trip = TripAccessGuard.EnsureFound(
                await _repository.GetByIdAsync(request.TripId, cancellationToken));

            TripAccessGuard.EnsureOwner(trip, request.CurrentUserId, "Tylko właściciel może usuwać uczestników.");

            var participant = trip.Participants.FirstOrDefault(p => p.UserId == request.ParticipantUserId)
                ?? throw new NotFoundException("Ten użytkownik nie jest uczestnikiem.");

            trip.Participants.Remove(participant);
            await _repository.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
