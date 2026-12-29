using MediatR;
using TripDrop.Application.Users.Dto;

namespace TripDrop.Application.Users.Commands
{
    public record RefreshRealtimeTokenCommand(Guid CurrentUserId, string? RefreshToken) : IRequest<RealtimeTokenDto>;
}
