using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Interfaces.Services;
using Agendador.Shared.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Agendador.Services.Services
{
    public class BookingAvailableService : IBookingAvailableService

    {
        private readonly IBookingAvailableRepository _bookingAvailableRepository;

        public BookingAvailableService(IBookingAvailableRepository bookingAvailableRepository)
        {
            _bookingAvailableRepository = bookingAvailableRepository;
        }


        public async Task<BookingAvailableModel> CreateBookingAvailable(BookingAvailableModel booking)
        {
            try
            {
                var result = await _bookingAvailableRepository.CreateBookingAvailable(booking);

                return result;

            }
            catch (Exception ex)
            {
                return booking;
            }
        }

        public async Task<BookingAvailableModel> UpdateBookingAvailable(BookingAvailableModel booking)
        {
            try
            {
                var result = await _bookingAvailableRepository.UpdateBookingAvailable(booking);

                return result;

            }
            catch (Exception ex)
            {
                return booking;
            }
        }
    }
}
