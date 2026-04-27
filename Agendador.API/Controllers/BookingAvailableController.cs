using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Agendador.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookingAvailableController : ControllerBase
    {

        private readonly IBookingAvailableService _service;

        public BookingAvailableController(IBookingAvailableService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("create")]
        public async Task<BookingAvailableModel> Create(BookingAvailableModel booking)
        {
            var result = await _service.CreateBookingAvailable(booking);
            return result;
        }

        [HttpPut]
        [Route("update")]
        public async Task<BookingAvailableModel> Update(BookingAvailableModel booking)
        {
            var result = await _service.UpdateBookingAvailable(booking);
            return result;
        }

    }
}
