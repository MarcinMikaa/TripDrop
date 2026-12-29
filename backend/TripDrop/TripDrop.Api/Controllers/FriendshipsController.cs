using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TripDrop.Api.Infrastructure;
using TripDrop.Application.Friendships.Commands;
using TripDrop.Application.Friendships.Queries;

namespace TripDrop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FriendshipsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FriendshipsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchUsers([FromQuery] string? term, CancellationToken cancellationToken)
        {
            var users = await _mediator.Send(new SearchUsersQuery(term, User.GetUserId()), cancellationToken);
            return Ok(users);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRequests(CancellationToken cancellationToken)
        {
            var pending = await _mediator.Send(new GetPendingRequestsQuery(User.GetUserId()), cancellationToken);
            return Ok(pending);
        }

        [HttpGet]
        public async Task<IActionResult> GetFriends(CancellationToken cancellationToken)
        {
            var friends = await _mediator.Send(new GetFriendsQuery(User.GetUserId()), cancellationToken);
            return Ok(friends);
        }

        [HttpPost("invite")]
        public async Task<IActionResult> SendInvite([FromBody] SendInviteDto dto, CancellationToken cancellationToken)
        {
            var friendshipId = await _mediator.Send(
                new SendFriendRequestCommand(User.GetUserId(), dto.AddresseeId), cancellationToken);
            return Ok(new { FriendshipId = friendshipId });
        }

        [HttpPost("{id:guid}/accept")]
        public async Task<IActionResult> Accept(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new AcceptFriendRequestCommand(id, User.GetUserId()), cancellationToken);
            return Ok();
        }

        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new RejectFriendRequestCommand(id, User.GetUserId()), cancellationToken);
            return Ok();
        }
    }

    public record SendInviteDto(Guid AddresseeId);
}
