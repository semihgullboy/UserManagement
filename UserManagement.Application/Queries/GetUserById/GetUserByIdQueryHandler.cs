using AutoMapper;
using MediatR;
using UserManagement.Domain.ViewModel;
using UserManagement.Infrastructure.Repositories.Users;

namespace UserManagement.Application.Queries.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserViewModel>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserByIdQueryHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UserViewModel> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(request.Id);

                if (user == null || !user.IsActive)
                    throw new InvalidOperationException($"ID'si {request.Id} olan kullanıcı bulunamadı veya pasif.");

                return _mapper.Map<UserViewModel>(user);
            }
            catch (Exception ex) when (!(ex is KeyNotFoundException))
            {
                throw new InvalidOperationException("Kullanıcı getirilirken bir hata oluştu.", ex);
            }
        }
    }
}
