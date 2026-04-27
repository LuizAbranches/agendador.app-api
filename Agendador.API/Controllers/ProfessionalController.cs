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
    public class ProfessionalController : ControllerBase
    {

        private readonly IProfessionalService _service;

        public ProfessionalController(IProfessionalService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("create")]
        public async Task<GenericResponse<ProfessionalModel>> Create(ProfessionalModel professional)
        {
            var result = await _service.CreateProfessional(professional);
            return new GenericResponse<ProfessionalModel>(result.Single);
        }

        [HttpGet]
        [Route("get")]
        public async Task<GenericResponse<ProfessionalModel>> Get(Guid id)
        {
            var result = await _service.GetProfessionalById(id);
            return new GenericResponse<ProfessionalModel>(result.Single);
        }

        [HttpGet]
        [Route("getByEstablishment")]
        public async Task<List<ProfessionalModel>> GetByEstablishment(Guid establishmentId)
        {
            var result = await _service.GetProfessionalByEstablishment(establishmentId);
            return result;
        }

        [HttpPut]
        [Route("update")]
        public async Task<ProfessionalModel> Udpate(ProfessionalModel professional)
        {
            var result = await _service.UpdateProfessional(professional);
            return result;
        }

        [HttpDelete]
        [Route("delete")]
        public async Task<ProfessionalModel> Delete(Guid professionalId)
        {
            var result = await _service.DeleteProfessional(professionalId);
            return result;
        }

    }
}
