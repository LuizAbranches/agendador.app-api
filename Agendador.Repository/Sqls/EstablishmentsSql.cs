namespace Agendador.Repository.Sqls
{
    public class EstablishmentsSql
    {

        public const string InsertEstablishment = @"INSERT INTO establishments (
                                                        id,
                                                        name,
                                                        state,
                                                        city,
                                                        street,
                                                        complement,      
                                                        phone_number)
                                                    VALUES (
                                                        @id,
                                                        @name,
                                                        @state,
                                                        @city,
                                                        @street,
                                                        @complement,
                                                        @phone_number);";

        public const string GetEstablishmentById = @"SELECT 
                                                        id,
                                                        name,
                                                        state,
                                                        city,
                                                        street,
                                                        complement,      
                                                        phone_number
                                                    FROM establishments
                                                    WHERE id = @id;";
    }
}
