using System;

namespace Agendador.Shared.Models
{
    public class ProfessionalModel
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
        /// Primeiro nome do profissional
        /// </summary>
        public string name { get; set; }
        
        /// <summary>
        /// Sobrenome do profissional
        /// </summary>
        public string lastname { get; set; }
        
        /// <summary>
        /// Possui perfil de administrador
        /// </summary>
        public bool administrator { get; set; }
    }
}
