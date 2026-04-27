using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agendador.Services.Services
{
    public class ProfessionalService : IProfessionalService

    {
        private readonly IProfessionalRepository _professionalRepository;

        public ProfessionalService(IProfessionalRepository professionalRepository)
        {
            _professionalRepository = professionalRepository;
        }

        public async Task<GenericResponse<ProfessionalModel>> CreateProfessional(ProfessionalModel professional)
        {
            try
            {
                professional.id = Guid.NewGuid();
                var result = await _professionalRepository.CreateProfessional(professional);

                return new GenericResponse<ProfessionalModel>(result.Single);

            }
            catch (Exception ex)
            {
                return new GenericResponse<ProfessionalModel>(ex.Message);
            }
        }

        public async Task<GenericResponse<ProfessionalModel>> GetProfessionalById(Guid id)
        {
            try
            {
                var result = await _professionalRepository.GetProfessionalById(id);
                return new GenericResponse<ProfessionalModel>(result.Single);
            }
            catch (Exception ex)
            {
                return new GenericResponse<ProfessionalModel>(ex.Message);
            }
        }

        public async Task<List<ProfessionalModel>> GetProfessionalByEstablishment(Guid establishment)
        {
            try
            {
                var result = await _professionalRepository.GetProfessionalByEstablishment(establishment);
                return result;
            }
            catch (Exception ex)
            {
                return new List<ProfessionalModel>();
            }
        }


        public async Task<ProfessionalModel> UpdateProfessional(ProfessionalModel professional)
        {
            try
            {
                var result = await _professionalRepository.UpdateProfessional(professional);
                return result;
            }
            catch (Exception ex)
            {
                return professional;
            }
        }


        public async Task<ProfessionalModel> DeleteProfessional(Guid idProfessional)
        {
            try
            {
                var result = await _professionalRepository.DeleteProfessional(idProfessional);
                return result;
            }
            catch (Exception ex)
            {
                return new ProfessionalModel();
            }
        }
    }
}
