using MediatR;
using TripDrop.Application.Common.Exceptions;
using TripDrop.Application.Friendships.DTOs;
using TripDrop.Application.Users;
using TripDrop.Domain.Repositories;

namespace TripDrop.Application.Friendships.Queries
{
    public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, IEnumerable<UserSummaryDto>>
    {
        private const int MinTermLength = 3;
        private const int MaxTermLength = UserRules.UsernameMaxLength;

        private readonly IUserRepository _userRepository;

        public SearchUsersQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserSummaryDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
        {
            var term = request.SearchTerm?.Trim() ?? string.Empty;

            if (term.Length < MinTermLength)
                throw new RequestValidationException($"Wyszukiwana fraza musi mieć minimum {MinTermLength} znaki.");

            if (term.Length > MaxTermLength)
                throw new RequestValidationException($"Wyszukiwana fraza może mieć najwyżej {MaxTermLength} znaków.");

            var users = await _userRepository.SearchByUsernameAsync(term, request.CurrentUserId, cancellationToken);

            return users.Select(u => new UserSummaryDto(u.Id, u.Username)).ToList();
        }
    }
}
