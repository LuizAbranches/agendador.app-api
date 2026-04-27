namespace Agendador.Repository.Sqls
{
    public class ProfessionalsSql
    {

        public const string InsertProfessional = @"INSERT INTO professionals (
                                                        id,
                                                        establishment,
                                                        name,
                                                        lastname,
                                                        administrator,
                                                        enabled)
                                                    VALUES (
                                                        @id,
                                                        @establishment,
                                                        @name,
                                                        @lastname,
                                                        @administrator,
                                                        1);";

        public const string GetProfessionalById = @"SELECT 
                                                        id,
                                                        establishment,
                                                        name,
                                                        lastname,
                                                        administrator
                                                    FROM professionals
                                                    WHERE id = @id and enabled = 1;";

        public const string GetProfessionalByEstablishment = @"SELECT 
                                                                    id,
                                                                    establishment,
                                                                    name,
                                                                    lastname,
                                                                    administrator
                                                                FROM professionals
                                                                WHERE establishment = @establishment and enabled = 1;";

        public const string UpdateProfessional = @"UPDATE professionals
                                                   SET
                                                        id = @id,
                                                        establishment = @establishment,
                                                        name = @name,
                                                        lastname = @lastname,
                                                        administrator = @administrator
                                                    WHERE id = @id;";

        public const string DeleteProfessional = @"UPDATE professionals
                                                    SET enabled = 0
                                                    WHERE id = @id;";
    }
}
