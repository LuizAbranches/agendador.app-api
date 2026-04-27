using System;

namespace Agendador.Shared.Models
{
    public class UserModel
    {
        /// <summary>
        /// Identificador do profissional 
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// Nome do usuário
        /// </summary>
        public string name { get; set; }
        
        /// <summary>
        /// Sobrenome do usuário
        /// </summary>
        public string last_name { get; set; }

        /// <summary>
        /// Telefone do usuário
        /// </summary>
        public string phone_number { get; set; }

        /// <summary>
        /// Email do usuário
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// Data de aniversário do usuário
        /// </summary>
        public string birth_date { get; set; }


        /// <summary>
        /// Senha do usuário
        /// </summary>
        public string keyword { get; set; }
    }
}
