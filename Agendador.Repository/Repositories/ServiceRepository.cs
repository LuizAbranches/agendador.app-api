using Agendador.Repository.Sqls;
using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Models;
using Dapper;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Agendador.Repository.Repositories
{
    public class ServiceRepository : IServiceRepository
    {

        private readonly string connectionString = "Server=31.97.83.78;Uid=admin;Pwd=@dmin;Database=agendador;Allow User Variables=true";

        public async Task<ServiceModel> CreateService(ServiceModel service)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(ServicesSql.InsertService, service);
            }

            return service;
        }

        public async Task<List<ServiceModel>> GetServices(Guid establishment)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var result = await connection.QueryAsync<ServiceModel>(ServicesSql.GetServiceByEstablishment, new { establishment = establishment });
                List<ServiceModel> services = result.ToList();
                return services;
            }
        }

        public async Task<ServiceModel> UpdateService(ServiceModel service)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(ServicesSql.UpdateService, service);
                return service;
            }
        }

        public async Task<ServiceModel> DeleteService(Guid serviceId)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(ServicesSql.DeleteService, new { id = serviceId });
                return new ServiceModel();
            }
        }

    }
}
