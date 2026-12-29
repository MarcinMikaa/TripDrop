using MediatR;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Domain.Entities;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Trips.Commands
{
    public class CreateTripCommandHandler : IRequestHandler<CreateTripCommand, Guid>
    {
        private readonly ITripRepository _tripRepository;
        private readonly IUserRepository _userRepository;

        public CreateTripCommandHandler(ITripRepository tripRepository, IUserRepository userRepository)
        {
            _tripRepository = tripRepository;
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(CreateTripCommand request, CancellationToken cancellationToken)
        {
            var name = TripRules.NormalizeName(request.Name);
            var description = TripRules.NormalizeDescription(request.Description);

            var validationError = TripRules.ValidateDetails(name, description, request.StartDate, request.EndDate);
            if (validationError is not null)
                throw new RequestValidationException(validationError);

            var trip = new Trip(name, request.OwnerId, description, request.StartDate, request.EndDate);

            var participantIds = (request.ParticipantIds ?? Enumerable.Empty<Guid>())
                .Where(id => id != request.OwnerId)
                .Distinct();

            foreach (var participantId in participantIds)
            {
                var user = await _userRepository.GetByIdAsync(participantId, cancellationToken);
                if (user is null)
                    throw new NotFoundException("Jeden z wybranych uczestników nie istnieje.");

                trip.Participants.Add(new TripParticipant(trip.Id, participantId));
            }

            await _tripRepository.AddAsync(trip, cancellationToken);
            await _tripRepository.SaveChangesAsync(cancellationToken);

            return trip.Id;
        }
    }
}
