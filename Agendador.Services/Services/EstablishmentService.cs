using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using System;
using System.Threading.Tasks;

namespace Agendador.Services.Services
{
    public class EstablishmentService : IEstablishmentService

    {
        private readonly IEstablishmentRepository _establishmentRepository;

        public EstablishmentService(IEstablishmentRepository establishmentRepository)
        {
            _establishmentRepository = establishmentRepository;
        }

        public async Task<GenericResponse<EstablishmentModel>> CreateEstablishment(EstablishmentModel establishment)
        {
            try
            {
                establishment.id = Guid.NewGuid();
                var result = await _establishmentRepository.CreateEstablishment(establishment);


                return new GenericResponse<EstablishmentModel>(result.Single);

            }
            catch (Exception ex)
            {
                return new GenericResponse<EstablishmentModel>(ex.Message);
            }
        }


        public async Task<GenericResponse<EstablishmentModel>> GetEstablishmentById(Guid id)
        {
            try
            {
                var result = await _establishmentRepository.GetEstablishmentById(id);
                return new GenericResponse<EstablishmentModel>(result.Single);
            }
            catch (Exception ex)
            {
                return new GenericResponse<EstablishmentModel>(ex.Message);
            }
        }
    }
}
