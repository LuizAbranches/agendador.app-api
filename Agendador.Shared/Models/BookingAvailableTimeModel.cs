using System;

namespace Agendador.Shared.Models
{
    public class BookingAvailableTimeModel
    {
        /// <summary>
        /// Identificador do horário da "Disponibilidades da Agenda"
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// Identificador da "Disponibilidades da Agenda"
        /// </summary>
        public Guid booking_available { get; set; }

        /// <summary>
        /// Data de início da disponibilidade 
        /// </summary>
        public DateTime time_begin { get; set; }

        /// <summary>
        /// Data de fim da disponibilidade
        /// </summary>
        public DateTime time_end { get; set; }

        /// <summary>
        /// Identificador do dia da semana
        /// </summary>
        public int day_of_week { get; set; }

    }
}
