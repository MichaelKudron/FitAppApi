using Fit.Application.Interfaces;
using Fit.Application.Users.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Fit.Application.Users.Queries.SearchUsers
{
    public class SearchUsersQueryHandler(IFitDbContext context) 
        : IRequestHandler<SearchUsersQuery, IEnumerable<UserSearchResultDto>>
    {
        public async Task<IEnumerable<UserSearchResultDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
        {
            var searchTerm = request.SearchTerm.ToLower();

            var users = await context.Users
                .Where(u => u.Id != request.CurrentUserId &&
                           (u.Name.ToLower().Contains(searchTerm) || 
                            u.Email.ToLower().Contains(searchTerm)))
                .Take(20) // Limit results
                .Select(u => new UserSearchResultDto
                {
                    UserId = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    AvatarUrl = u.AvatarUrl
                })
                .ToListAsync(cancellationToken);

            return users;
        }
    }
}
