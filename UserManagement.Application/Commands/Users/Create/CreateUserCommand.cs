using MediatR;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Commands.Users.Create
{
    public record CreateUserCommand(string FirstName, string LastName, string Email, string? Address) : IRequest<User>;
}
