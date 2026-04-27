using Agendador.Repository.Sqls;
using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using Dapper;
using MySqlConnector;
using System;
using System.Threading.Tasks;

namespace Agendador.Repository.Repositories
{
    public class EstablishmentRepository : IEstablishmentRepository
    {

        private readonly string connectionString = "Server=31.97.83.78;Uid=admin;Pwd=@dmin;Database=agendador;Allow User Variables=true";


        public async Task<GenericResponse<EstablishmentModel>> CreateEstablishment(EstablishmentModel establishment)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(EstablishmentsSql.InsertEstablishment, establishment);
            }
            ;

            return new GenericResponse<EstablishmentModel>(establishment);
        }

        public async Task<GenericResponse<EstablishmentModel>> GetEstablishmentById(Guid id)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var result = await connection.QuerySingleAsync<EstablishmentModel>(EstablishmentsSql.GetEstablishmentById, new { id = id.ToString() });
                return new GenericResponse<EstablishmentModel>(result);
            }
        }

    }
}
