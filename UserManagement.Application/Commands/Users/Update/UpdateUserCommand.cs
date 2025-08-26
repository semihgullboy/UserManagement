using MediatR;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Commands.Users.Update
{
    public record UpdateUserCommand(int Id, string FirstName, string LastName, string Email, string? Address) : IRequest<User>;
}
