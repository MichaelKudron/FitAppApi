using Fit.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Fit.Application.Users.Commands.UpdateUserAvatar
{
    public class UpdateUserAvatarCommandHandler : IRequestHandler<UpdateUserAvatarCommand, bool>
    {
        private readonly IFitDbContext _context;

        public UpdateUserAvatarCommandHandler(IFitDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateUserAvatarCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
            
            if (user == null) return false;

            user.AvatarUrl = request.AvatarUrl;
            
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
