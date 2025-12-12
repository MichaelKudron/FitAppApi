using Fit.Application.Users.DTOs;
using MediatR;

namespace Fit.Application.Users.Queries.SearchUsers
{
    public class SearchUsersQuery : IRequest<IEnumerable<UserSearchResultDto>>
    {
        public string SearchTerm { get; set; } = default!;
        public Guid CurrentUserId { get; set; } // To exclude self from results
    }
}
