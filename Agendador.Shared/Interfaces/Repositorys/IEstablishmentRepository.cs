using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using System;
using System.Threading.Tasks;

namespace Agendador.Shared.Interfaces.Repositorys
{
    public interface IEstablishmentRepository
    {
        /// <summary>
        /// Cria um estabelecimento
        /// </summary>
        /// <param name="establishment">Classe modelo Estabelecimento</param>
        /// <returns>Classe modelo Estabelecimento</returns>
        public Task<GenericResponse<EstablishmentModel>> CreateEstablishment(EstablishmentModel establishment);

        /// <summary>
        /// Obtem um estabelecimento
        /// </summary>
        /// <param name="id">Identificador Guid do estabelecimento</param>
        /// <returns></returns>
        public Task<GenericResponse<EstablishmentModel>> GetEstablishmentById(Guid id);


    }
}
