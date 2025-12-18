using Fit.Domain.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Fit.Application.Users.Commands.DeleteUser
{
    public class DeleteUserCommandHandler(IUserRepository userRepository) : IRequestHandler<DeleteUserCommand, bool>
    {
        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetUserByIdAsync(request.UserId, cancellationToken);
            if (user == null) return false;

            await userRepository.DeleteUser(user, cancellationToken);
            return true;
        }
    }
}
