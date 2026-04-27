using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agendador.Shared.Interfaces.Repositorys
{
    public interface IProfessionalRepository
    {
        /// <summary>
        /// Cria um profissional
        /// </summary>
        /// <param name="establishment">Classe modelo profissional</param>
        /// <returns>Classe modelo profissional</returns>
        public Task<GenericResponse<ProfessionalModel>> CreateProfessional(ProfessionalModel professional);

        /// <summary>
        /// Obtem um profissional
        /// </summary>
        /// <param name="id">Identificador Guid do profissional</param>
        /// <returns>Classe modelo profissional</returns>
        public Task<GenericResponse<ProfessionalModel>> GetProfessionalById(Guid id);

        /// <summary>
        /// Obtem uma lista de profissionais de um estabelecimento
        /// </summary>
        /// <param name="establishment">Identificador Guid de um estabelecimento</param>
        /// <returns>Lista de profissionais</returns>
        public Task<List<ProfessionalModel>> GetProfessionalByEstablishment(Guid establishment);

        /// <summary>
        /// Atualiza um profissional
        /// </summary>
        /// <param name="professional">Modelo do Profissional</param>
        /// <returns></returns>
        public Task<ProfessionalModel> UpdateProfessional(ProfessionalModel professional);

        /// <summary>
        /// Deleta logicamente um profissional
        /// </summary>
        /// <param name="idProfessional">Identificador do profissional</param>
        /// <returns></returns>
        public Task<ProfessionalModel> DeleteProfessional(Guid idProfessional);
    }
}
