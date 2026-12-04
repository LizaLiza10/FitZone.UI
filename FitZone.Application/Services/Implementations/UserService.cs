using FitZone.Domain.Interfaces;
using FitZone.Domain.Models;

namespace FitZone.Application.Services.Implementations
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void RegisterUser(User user)
        {
            _userRepository.AddUser(user);

        }
    }
}
