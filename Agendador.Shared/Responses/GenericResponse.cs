using System.Collections.Generic;

namespace Agendador.Shared.Responses
{
    public class GenericResponse<T> where T : class
    {
        /// <summary>
        /// Construtor para sucesso sem retorno de objeto
        /// </summary>
        public GenericResponse()
        {
            Success = true;
            Message = string.Empty;
            Single = null;
            List = null;
        }

        /// <summary>
        /// Construtor para retorno de um único objeto
        /// </summary>
        /// <param name="single">Objeto a ser retornado</param>
        public GenericResponse(T single)
        {
            Success = true;
            Message = string.Empty;
            Single = single;
            List = null;
        }

        /// <summary>
        /// Construtor para retorno de lista de objetos
        /// </summary>
        /// <param name="list">Lista de objetos a serem retornados</param>
        public GenericResponse(IList<T> list)
        {
            Success = true;
            Message = string.Empty;
            Single = null;
            List = list;
        }

        /// <summary>
        /// Construtor para erro
        /// </summary>
        /// <param name="errorMessage">Mensagem de erro</param>
        public GenericResponse(string errorMessage)
        {
            Success = false;
            Message = errorMessage;
            Single = null;
            List = null;
        }

        /// <summary>
        /// Status de sucesso da operação
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensagem de erro, quando houver
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Objeto a ser retornado
        /// </summary>
        public T Single { get; set; }

        /// <summary>
        /// Lista de objetos a serem retornados
        /// </summary>
        public IList<T> List { get; set; }
    }
}