using MediatR;
using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Context;
using UserManagement.Infrastructure.Repositories.Users;

namespace UserManagement.Application.Commands.Users.Create
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, User>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = new User
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    Address = request.Address
                };

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                return user;
            }
            catch (DbUpdateException dbEx)
            {
                if (dbEx.InnerException != null && dbEx.InnerException.Message.Contains("unique", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Bu email zaten kullanılıyor.");
                }

                throw new InvalidOperationException("Kullanıcı oluşturulurken bir hata oluştu.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Kullanıcı oluşturulurken bir hata oluştu.");
            }
        }
    }
}
