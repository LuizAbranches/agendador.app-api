using System;

namespace Agendador.Shared.Models
{
    public class EstablishmentModel
    {
        /// <summary>
        /// Identificador do estabelecimento
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// Nome do estabelecimento
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// Estado do estabelecimento
        /// </summary>
        public string state { get; set; }

        /// <summary>
        /// Cidade do estabelecimento
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// Rua do estabelecimento
        /// </summary>
        public string street { get; set; }

        /// <summary>
        /// Complemento do estabelecimento
        /// </summary>
        public string complement { get; set; }

        /// <summary>
        /// Telefone do estabelecimento
        /// </summary>
        public string phone_number { get; set; }
    }
}
