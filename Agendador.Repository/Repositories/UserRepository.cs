using Agendador.Repository.Sqls;
using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Models;
using Dapper;
using MySqlConnector;
using System.Threading.Tasks;

namespace Agendador.Repository.Repositories
{
    public class UserRepository : IUserRepository
    {

        private readonly string connectionString = "Server=31.97.83.78;Uid=admin;Pwd=@dmin;Database=agendador;Allow User Variables=true";

        public async Task<UserModel> CreateUser(UserModel user)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(UsersSql.InsertUser, user);
            }
            
            return user;
        }

        public async Task<UserModel> GetUser(string email)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var result = await connection.QuerySingleAsync<UserModel>(UsersSql.GetUserByEmail, new { email = email });
                return result;
            }
        }

        public async Task<UserModel> UpdateUser(UserModel user)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(UsersSql.UpdateUser , user);
                return user;
            }
        }

    }
}
