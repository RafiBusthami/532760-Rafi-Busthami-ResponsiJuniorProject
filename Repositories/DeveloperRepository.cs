using Npgsql;
using ResponsiJunpro.Database;
using ResponsiJunpro.Models;

namespace ResponsiJunpro.Repositories
{
    /// <summary>
    /// All SQL for the developer table lives here (Create, Read, Update, Delete).
    /// Every query uses @parameters, never string concatenation (safe from SQL injection).
    /// </summary>
    public class DeveloperRepository
    {
        // READ
        public List<Developer> GetAll()
        {
            var developers = new List<Developer>();
            const string sql = @"
                SELECT d.id_dev, d.dev_name, d.contract_status, d.id_project,
                       p.project_name, d.features_completed, d.bug_count
                FROM developer d
                JOIN project p ON d.id_project = p.id_project
                ORDER BY d.id_dev";

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                developers.Add(DeveloperFactory.Create(
                    contractStatus:    reader.GetString(2),
                    idDev:             reader.GetInt32(0),
                    devName:           reader.GetString(1),
                    idProject:         reader.GetInt32(3),
                    featuresCompleted: reader.GetInt32(5),
                    bugCount:          reader.GetInt32(6),
                    projectName:       reader.GetString(4)));
            }
            return developers;
        }

        // CREATE
        public void Insert(Developer dev)
        {
            const string sql = @"
                INSERT INTO developer (id_project, dev_name, contract_status, features_completed, bug_count)
                VALUES (@id_project, @dev_name, @contract_status, @features_completed, @bug_count)";

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_project", dev.IdProject);
            cmd.Parameters.AddWithValue("@dev_name", dev.DevName);
            cmd.Parameters.AddWithValue("@contract_status", dev.ContractStatus);
            cmd.Parameters.AddWithValue("@features_completed", dev.FeaturesCompleted);
            cmd.Parameters.AddWithValue("@bug_count", dev.BugCount);
            cmd.ExecuteNonQuery();
        }

        // UPDATE
        public void Update(Developer dev)
        {
            const string sql = @"
                UPDATE developer
                SET id_project = @id_project,
                    dev_name = @dev_name,
                    contract_status = @contract_status,
                    features_completed = @features_completed,
                    bug_count = @bug_count
                WHERE id_dev = @id_dev";

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_project", dev.IdProject);
            cmd.Parameters.AddWithValue("@dev_name", dev.DevName);
            cmd.Parameters.AddWithValue("@contract_status", dev.ContractStatus);
            cmd.Parameters.AddWithValue("@features_completed", dev.FeaturesCompleted);
            cmd.Parameters.AddWithValue("@bug_count", dev.BugCount);
            cmd.Parameters.AddWithValue("@id_dev", dev.IdDev);
            cmd.ExecuteNonQuery();
        }

        // DELETE
        public void Delete(int idDev)
        {
            const string sql = "DELETE FROM developer WHERE id_dev = @id_dev";

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id_dev", idDev);
            cmd.ExecuteNonQuery();
        }
    }
}
