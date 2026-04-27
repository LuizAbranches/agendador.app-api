using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using Agendador.Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Agendador.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EstablishmentController : ControllerBase
    {

        private readonly IEstablishmentService _service;

        public EstablishmentController(IEstablishmentService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("create")]
        public async Task<GenericResponse<EstablishmentModel>> Create(EstablishmentModel establishment)
        {
            var result = await _service.CreateEstablishment(establishment);
            return new GenericResponse<EstablishmentModel>(result.Single);
        }

        [HttpGet]
        [Route("get")]
        public async Task<GenericResponse<EstablishmentModel>> Get(Guid establishmentId)
        {
            var result = await _service.GetEstablishmentById(establishmentId);
            return new GenericResponse<EstablishmentModel>(result.Single);
        }

    }
}
