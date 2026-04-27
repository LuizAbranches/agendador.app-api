using System;
using System.Collections.Generic;

namespace Agendador.Shared.Models
{

    public class BookingAvailableModel
    {
        /// <summary>
        /// Identificador da "Disponibilidades da Agenda"
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// Identificador do estabelecimento
        /// </summary>
        public Guid establishment { get; set; }

        /// <summary>
        /// Data de início da disponibilidade da agenda
        /// </summary>
        public DateTime date_begin { get; set; }

        /// <summary>
        /// Data de fim da disponibilidade da agenda
        /// </summary>
        public DateTime date_end { get; set; }

        /// <summary>
        /// Horários disponíveis
        /// </summary>
        public List<BookingAvailableTimeModel> available_times { get; set; }

    }
}
