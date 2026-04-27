using Agendador.Repository.Sqls;
using Agendador.Shared.Interfaces.Repositorys;
using Agendador.Shared.Models;
using Dapper;
using MySqlConnector;
using System.Threading.Tasks;

namespace Agendador.Repository.Repositories
{
    public class BookingAvailableRepository : IBookingAvailableRepository
    {

        private readonly string connectionString = "Server=31.97.83.78;Uid=admin;Pwd=@dmin;Database=agendador;Allow User Variables=true";

        public async Task<BookingAvailableModel> CreateBookingAvailable(BookingAvailableModel booking)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(BookingsAvailablesSql.InsertBookinsAvailables, booking);

                foreach (var item in booking.available_times)
                    await connection.ExecuteAsync(BookingsAvailablesSql.InsertBookinsAvailablesTimes, item);
            }

            return booking;
        }

        public async Task<BookingAvailableModel> UpdateBookingAvailable(BookingAvailableModel booking)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(BookingsAvailablesSql.UpdateBookinsAvailables, booking);
                await connection.ExecuteAsync(BookingsAvailablesSql.DeleteBookinsAvailablesTimes, new {booking_available = booking.id});

                foreach (var item in booking.available_times)
                    await connection.ExecuteAsync(BookingsAvailablesSql.InsertBookinsAvailablesTimes, item);
            }

            return booking;
        }

    }
}
