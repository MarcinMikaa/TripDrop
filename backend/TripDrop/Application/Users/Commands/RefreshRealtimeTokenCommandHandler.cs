using MediatR;
using TripDrop.Application.Common;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Application.Users.Dto;

namespace TripDrop.Application.Users.Commands
{
    public class RefreshRealtimeTokenCommandHandler : IRequestHandler<RefreshRealtimeTokenCommand, RealtimeTokenDto>
    {
        private readonly ISupabaseSessionService _sessionService;

        public RefreshRealtimeTokenCommandHandler(ISupabaseSessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<RealtimeTokenDto> Handle(RefreshRealtimeTokenCommand request, CancellationToken cancellationToken)
        {
            var refreshToken = request.RefreshToken?.Trim();

            if (string.IsNullOrEmpty(refreshToken))
                throw new RequestValidationException("Brak tokena odświeżania.");

            var session = await _sessionService.RefreshAsync(refreshToken, cancellationToken)
                ?? throw new AuthenticationFailedException("Sesja wygasła. Zaloguj się ponownie.");

            if (session.UserId != request.CurrentUserId)
                throw new ForbiddenAccessException("Token odświeżania należy do innego konta.");

            return new RealtimeTokenDto(session.AccessToken, session.RefreshToken, session.ExpiresAt);
        }
    }
}
