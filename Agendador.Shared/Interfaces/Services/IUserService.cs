using Agendador.Shared.Models;
using System.Threading.Tasks;

namespace Agendador.Shared.Interfaces.Services
{
    public interface IUserService
    {
        /// <summary>
        /// Cria um usuário
        /// </summary>
        /// <param name="user">Modelo do usuário</param>
        /// <returns></returns>
        public Task<UserModel> CreateUser(UserModel user);

        /// <summary>
        /// Obtem um usuário
        /// </summary>
        /// <param name="email">E-mail do usuário</param>
        /// <returns></returns>
        public Task<UserModel> GetUser(string email);

        /// <summary>
        /// Atualiza um usuário
        /// </summary>
        /// <param name="user">Modelo do usuário</param>
        /// <returns></returns>
        public Task<UserModel> UpdateUser(UserModel user);

    }
}
