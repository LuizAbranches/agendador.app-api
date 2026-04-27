using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using System;
using System.Threading.Tasks;

namespace Agendador.Services.Services
{
    public class UserService : IUserService

    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserModel> CreateUser(UserModel user)
        {
            try
            {
                user.id = Guid.NewGuid();
                var result = await _userRepository.CreateUser(user);

                return result;

            }
            catch (Exception ex)
            {
                return user;
            }
        }

        public async Task<UserModel> GetUser(string email)
        {
            try
            {
                var result = await _userRepository.GetUser(email);
                return result;
            }
            catch (Exception ex)
            {
                return new UserModel { email = email };
            }
        }

        public async Task<UserModel> UpdateUser(UserModel user) {
            try
            {
                var result = await _userRepository.UpdateUser(user);
                return result;
            }
            catch (Exception ex)
            {
                return user;
            }
        }

    }
}
