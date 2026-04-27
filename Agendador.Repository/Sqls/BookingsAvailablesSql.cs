namespace Agendador.Repository.Sqls
{
    public class BookingsAvailablesSql
    {
        public const string InsertBookinsAvailables = @"INSERT INTO bookings_availables (
                                                            id,
                                                            establishment,
                                                            date_begin,
                                                            date_end)
                                                        VALUES (
                                                            @id,
                                                            @establishment,
                                                            @date_begin,
                                                            @date_end)";

        public const string UpdateBookinsAvailables = @"UPDATE bookings_availables
                                                        SET
                                                            id = @id,
                                                            establishment = @establishment,
                                                            date_begin = @date_begin,
                                                            date_end = @date_end
                                                        WHERE id = @id;";

        public const string InsertBookinsAvailablesTimes = @"INSERT INTO bookings_availables_times (
                                                                id,
                                                                booking_available,
                                                                time_begin,
                                                                time_end,
                                                                day_of_week)
                                                            VALUES (
                                                                @id,
                                                                @booking_available,
                                                                @time_begin,
                                                                @time_end,
                                                                @day_of_week);";
        
        public const string DeleteBookinsAvailablesTimes = @"DELETE FROM bookings_availables_times
                                                            WHERE booking_available = @booking_available;";
    }
}
