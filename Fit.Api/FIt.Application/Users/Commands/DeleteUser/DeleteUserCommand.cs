using MediatR;
using System;

namespace Fit.Application.Users.Commands.DeleteUser
{
    public class DeleteUserCommand(Guid userId) : IRequest<bool>
    {
        public Guid UserId { get; set; } = userId;
    }
}
