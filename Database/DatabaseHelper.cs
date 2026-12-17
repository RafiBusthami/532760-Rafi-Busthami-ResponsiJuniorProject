using Npgsql;

namespace ResponsiJunpro.Database
{
    /// <summary>
    /// One place that knows how to connect to PostgreSQL.
    /// Change the connection string here only.
    /// </summary>
    public static class DatabaseHelper
    {
        // Local PostgreSQL (pgAdmin)
        private const string ConnectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=rafi123;Database=responsijunpro";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }
    }
}