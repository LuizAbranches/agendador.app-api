namespace Agendador.Repository.Sqls
{
    public class ServicesSql
    {
        public const string InsertService = @"INSERT INTO services (
                                                id,
                                                establishment,
                                                name,
                                                description,
                                                duration,
                                                enabled)
                                            VALUES (
                                                @id,
                                                @establishment,
                                                @name,
                                                @description,
                                                @duration,
                                                1)";

        public const string GetServiceByEstablishment = @"SELECT
                                                            id,
                                                            establishment,
                                                            name,
                                                            description,
                                                            duration
                                                        FROM services
                                                        WHERE establishment = @establishment 
                                                            and enabled=1";

        public const string UpdateService = @"UPDATE services
                                            SET
                                                id = @id,
                                                establishment = @establishment,
                                                name = @name,
                                                description = @description,
                                                duration = @duration
                                            WHERE id = @id;";

        public const string DeleteService = @"UPDATE services
                                            SET
                                                enabled = 0
                                            WHERE id = @id;";
    }
}
