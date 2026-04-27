using Agendador.Shared.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agendador.Shared.Interfaces.Services
{
    public interface IServiceService
    {
        /// <summary>
        /// Cria um serviço
        /// </summary>
        /// <param name="user">Modelo do serviço</param>
        /// <returns></returns>
        public Task<ServiceModel> CreateService(ServiceModel service);

        /// <summary>
        /// Obtem uma lista de serviços
        /// </summary>
        /// <param name="email">Identificador do serviço</param>
        /// <returns></returns>
        public Task<List<ServiceModel>> GetServices(Guid establishment);

        /// <summary>
        /// Atualiza um serviço
        /// </summary>
        /// <param name="user">Modelo do serviço</param>
        /// <returns></returns>
        public Task<ServiceModel> UpdateService(ServiceModel service);

        /// <summary>
        /// Deleta logicamente um serviço
        /// </summary>
        /// <param name="idService">Identificador do Serviço</param>
        /// <returns></returns>
        public Task<ServiceModel> DeleteService(Guid idService);

    }
}
