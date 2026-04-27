using Agendador.Shared.Models;
using System.Threading.Tasks;

namespace Agendador.Shared.Interfaces.Repositorys
{
    public interface IBookingAvailableRepository
    {
        /// <summary>
        /// Insere um novo registro nas tabelas bookings_availables e bookings_availables_times
        /// </summary>
        /// <param name="booking">Modelo de Disponibilidade de Agenda</param>
        /// <returns></returns>
        public Task<BookingAvailableModel> CreateBookingAvailable(BookingAvailableModel booking);

        /// <summary>
        /// Atualiza os registros das tabelas bookings_availables e bookings_availables_times
        /// </summary>
        /// <param name="booking">Modelo de Disponibilidade de Agenda</param>
        /// <returns></returns>
        public Task<BookingAvailableModel> UpdateBookingAvailable(BookingAvailableModel booking);
    }
}
