using AutoMapper;
using UserManagement.Domain.Entities;
using UserManagement.Domain.ViewModel;

namespace UserManagement.Application.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserViewModel>();
        }
    }
}
