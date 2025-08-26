using AutoMapper;
using MediatR;
using UserManagement.Application.Queries.GetAllUser;
using UserManagement.Domain.ViewModel;
using UserManagement.Infrastructure.Repositories.Users;

namespace UserManagement.Application.Queries
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserViewModel>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUsersQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<List<UserViewModel>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var users = await _userRepository.GetAllActiveAsync();
                return _mapper.Map<List<UserViewModel>>(users);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Kullanıcılar alınırken bir hata oluştu.", ex);
            }
        }
    }
}
