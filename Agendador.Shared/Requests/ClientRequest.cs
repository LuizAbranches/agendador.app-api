using System;

namespace Agendador.Shared.Requests
{
    public class ClientRequest
    {
        /// <summary>
        /// Número único de identificação do cliente
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do cliente
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Telefone do cliente
        /// </summary>
        public string TelephoneNumber { get; set; }

        /// <summary>
        /// CEP do cliente
        /// </summary>
        public string Cep { get; set; }

        /// <summary>
        /// Rua do cliente
        /// </summary>
        public string Street { get; set; }

        /// <summary>
        /// Bairro do cliente
        /// </summary>
        public string Neighborhood { get; set; }

        /// <summary>
        /// CPF ou CNPJ do cliente
        /// </summary>
        public string CpfCnpj { get; set; }

        /// <summary>
        /// Complemento de endereço do cliente
        /// </summary>
        public string Complement { get; set; }

        /// <summary>
        /// Número do endereço do cliente
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Data de nascimento do cliente
        /// </summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>
        /// Email do cliente
        /// </summary>
        public string Email { get; set; }
    }
}
