using MediatR;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Repositories.Users;

namespace UserManagement.Application.Commands.Users.Update
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, User>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(request.Id);
                if (user == null)
                    throw new InvalidOperationException("Kullanıcı bulunamadı.");

                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.Email = request.Email;
                user.Address = request.Address;

                await _userRepository.SaveChangesAsync();
                return user;
            }
            catch (Exception)
            {
                throw new InvalidOperationException("Kullanıcı güncellenirken bir hata oluştu.");
            }
        }
    }
}
