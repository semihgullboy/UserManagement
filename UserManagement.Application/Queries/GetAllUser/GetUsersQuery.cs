using MediatR;
using UserManagement.Domain.ViewModel;

namespace UserManagement.Application.Queries.GetAllUser
{
    public record GetUsersQuery() : IRequest<List<UserViewModel>>;
}
