using MediatR;

namespace UserManagement.Application.Commands.Users.Delete
{
    public record DeleteUserCommand(int Id) : IRequest;
}
