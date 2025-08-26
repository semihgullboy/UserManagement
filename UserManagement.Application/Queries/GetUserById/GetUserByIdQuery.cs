using MediatR;
using UserManagement.Domain.ViewModel;

namespace UserManagement.Application.Queries.GetUserById
{
    public record GetUserByIdQuery(int Id) : IRequest<UserViewModel>;
}
