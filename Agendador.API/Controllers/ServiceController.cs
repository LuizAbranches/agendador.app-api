using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agendador.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServiceController : ControllerBase
    {

        private readonly IServiceService _service;

        public ServiceController(IServiceService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("create")]
        public async Task<ServiceModel> Create(ServiceModel service)
        {
            var result = await _service.CreateService(service);
            return result;
        }

        [HttpGet]
        [Route("get")]
        public async Task<List<ServiceModel>> Get(Guid serviceId)
        {
            var result = await _service.GetServices(serviceId);
            return result;
        }

        [HttpPut]
        [Route("update")]
        public async Task<ServiceModel> Update(ServiceModel service)
        {
            var result = await _service.UpdateService(service);
            return result;
        }

        [HttpDelete]
        [Route("delete")]
        public async Task<ServiceModel> Delete(Guid serviceId)
        {
            var result = await _service.DeleteService(serviceId);
            return result;
        }

    }
}
