using System;

namespace Agendador.Shared.Models
{
    public class ServiceModel
    {
        /// <summary>
        /// Identificador do serviço
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// Identificador do estabelecimento
        /// </summary>
        public Guid establishment { get; set; }

        /// <summary>
        /// Nome do serviço
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// Descrição do serviço
        /// </summary>
        public string description { get; set; }

        /// <summary>
        /// Duração (em minutos) do serviço
        /// </summary>
        public int duration { get; set; }

        /// <summary>
        /// Indica se o serviço está ativo (Exclusão lógica)
        /// </summary>
        public bool enabled { get; set; }
    }
}
