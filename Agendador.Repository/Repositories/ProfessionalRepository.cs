using Agendador.Repository.Sqls;
using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using Dapper;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Agendador.Repository.Repositories
{
    public class ProfessionalRepository : IProfessionalRepository
    {

        private readonly string connectionString = "Server=31.97.83.78;Uid=admin;Pwd=@dmin;Database=agendador;Allow User Variables=true";


        public async Task<GenericResponse<ProfessionalModel>> CreateProfessional(ProfessionalModel professional)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(ProfessionalsSql.InsertProfessional, professional);
            }
            ;

            return new GenericResponse<ProfessionalModel>(professional);
        }

        public async Task<GenericResponse<ProfessionalModel>> GetProfessionalById(Guid id)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var result = await connection.QuerySingleAsync<ProfessionalModel>(ProfessionalsSql.GetProfessionalById, new { id = id.ToString() });
                return new GenericResponse<ProfessionalModel>(result);
            }
        }

        public async Task<List<ProfessionalModel>> GetProfessionalByEstablishment(Guid establishment)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var result = await connection.QueryAsync<ProfessionalModel>(ProfessionalsSql.GetProfessionalByEstablishment, new { establishment = establishment.ToString() });
                List<ProfessionalModel> professionals = result.ToList();
                return professionals;
            }
        }

        public async Task<ProfessionalModel> UpdateProfessional(ProfessionalModel professional)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(ProfessionalsSql.UpdateProfessional, professional);
                return professional;
            }
        }

        public async Task<ProfessionalModel> DeleteProfessional(Guid professionalId)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(ProfessionalsSql.DeleteProfessional, new { id = professionalId });
                return new ProfessionalModel();
            }
        }
    }
}
