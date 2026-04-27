using System;

namespace Agendador.Shared.Models
{
    public class BookingModel
    {
        /// <summary>
        /// Identificador do profissional 
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// Identificador do estabelecimento
        /// </summary>
        public Guid establishment { get; set; }
        
        /// <summary>
        /// Hora de início da agenda
        /// </summary>
        public DateTime time_begin { get; set; }

        /// <summary>
        /// Hora de início da agenda
        /// </summary>
        public DateTime time_end { get; set; }
        
        /// <summary>
        /// Identificador do usuário
        /// </summary>
        public Guid user_id { get; set; }
        
        /// <summary>
        /// Nome do usuário
        /// </summary>
        public string user_name { get; set; }
        
        /// <summary>
        /// Numero do telefone do usuário
        /// </summary>
        public string user_phone_number { get; set; }
        
        /// <summary>
        /// Identificador do usuário
        /// </summary>
        public Guid service { get; set; }
        
        /// <summary>
        /// Tipo de agenda
        /// </summary>
        public int type { get; set; }
    }
}
