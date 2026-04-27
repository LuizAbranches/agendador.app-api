using Agendador.Shared.Models;
using System.Threading.Tasks;

namespace Agendador.Shared.Interfaces.Services
{
    public interface IBookingAvailableService
    {

        /// <summary>
        /// Cria um registro de Disponibilidade de Agenda
        /// </summary>
        /// <param name="booking">Modelo de Disponibilidade de Agenda</param>
        /// <returns></returns>
        public Task<BookingAvailableModel> CreateBookingAvailable(BookingAvailableModel booking);

        /// <summary>
        /// Atualiza um registro de Disponibilidade de Agenda
        /// </summary>
        /// <param name="booking">Modelo de Disponibilidade de Agenda</param>
        /// <returns></returns>
        public Task<BookingAvailableModel> UpdateBookingAvailable(BookingAvailableModel booking);

    }
}
