using MediatR;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Entities;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Trips.Commands
{
    public class AddTripParticipantCommandHandler : IRequestHandler<AddTripParticipantCommand, Unit>
    {
        private readonly ITripRepository _tripRepository;
        private readonly IUserRepository _userRepository;

        public AddTripParticipantCommandHandler(ITripRepository tripRepository, IUserRepository userRepository)
        {
            _tripRepository = tripRepository;
            _userRepository = userRepository;
        }

        public async Task<Unit> Handle(AddTripParticipantCommand request, CancellationToken cancellationToken)
        {
            var trip = TripAccessGuard.EnsureFound(
                await _tripRepository.GetByIdAsync(request.TripId, cancellationToken));

            TripAccessGuard.EnsureOwner(trip, request.CurrentUserId, "Tylko właściciel może dodawać uczestników.");

            if (request.UserId == request.CurrentUserId)
                throw new RequestValidationException("Nie możesz dodać siebie jako uczestnika.");

            if (trip.Participants.Any(p => p.UserId == request.UserId))
                throw new ConflictException("Ten użytkownik jest już uczestnikiem wycieczki.");

            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
            if (user is null)
                throw new NotFoundException("Użytkownik nie istnieje.");

            var participant = new TripParticipant(trip.Id, request.UserId);
            await _tripRepository.AddParticipantAsync(participant, cancellationToken);
            await _tripRepository.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
