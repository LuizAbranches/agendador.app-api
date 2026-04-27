using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agendador.Services.Services
{
    public class ServiceService : IServiceService

    {
        private readonly IServiceRepository _serviceRepository;

        public ServiceService(IServiceRepository serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<ServiceModel> CreateService(ServiceModel service)
        {
            try
            {
                service.id = Guid.NewGuid();
                var result = await _serviceRepository.CreateService(service);

                return result;

            }
            catch (Exception ex)
            {
                return service;
            }
        }

        public async Task<List<ServiceModel>> GetServices(Guid establishment)
        {
            try
            {
                var result = await _serviceRepository.GetServices(establishment);
                return result;
            }
            catch (Exception ex)
            {
                return new List<ServiceModel>();
            }
        }

        public async Task<ServiceModel> UpdateService(ServiceModel service)
        {
            try
            {
                var result = await _serviceRepository.UpdateService(service);
                return result;
            }
            catch (Exception ex)
            {
                return service;
            }
        }

        public async Task<ServiceModel> DeleteService(Guid idService)
        {
            try
            {
                var result = await _serviceRepository.DeleteService(idService);
                return result;
            }
            catch (Exception ex)
            {
                return new ServiceModel();
            }
        }

    }
}
