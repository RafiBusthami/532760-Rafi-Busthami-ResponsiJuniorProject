using Npgsql;
using ResponsiJunpro.Database;
using ResponsiJunpro.Models;

namespace ResponsiJunpro.Repositories
{
    /// <summary>Reads projects from the database (projects are fixed, so read-only).</summary>
    public class ProjectRepository
    {
        public List<Project> GetAll()
        {
            var projects = new List<Project>();
            const string sql = "SELECT id_project, project_name, client, budget FROM project ORDER BY id_project";

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                projects.Add(new Project(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetDecimal(3)));
            }
            return projects;
        }
    }
}
