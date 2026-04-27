namespace Agendador.Repository.Sqls
{
    public class UsersSql
    {
        public const string InsertUser = @"INSERT INTO users (
                                                id,
                                                name,
                                                last_name,
                                                phone_number,
                                                email,
                                                birth_date,
                                                keyword)
                                            VALUES (
                                                @id,
                                                @name,
                                                @last_name,
                                                @phone_number,
                                                @email,
                                                @birth_date,
                                                @keyword)";

        public const string GetUserByEmail = @"SELECT
                                                    id,
                                                    name,
                                                    last_name,
                                                    phone_number,
                                                    email,
                                                    birth_date,
                                                    keyword
                                                FROM users
                                                WHERE email = @email";

        public const string UpdateUser = @"UPDATE users
                                            SET
                                                name = @name,
                                                last_name = @last_name,
                                                phone_number = @phone_number,
                                                email = @email,
                                                birth_date = @birth_date,
                                                keyword = @keyword
                                            WHERE id = @id;";
    }
}
