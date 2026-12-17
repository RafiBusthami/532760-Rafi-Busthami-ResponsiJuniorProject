namespace ResponsiJunpro.Models
{
    /// <summary>
    /// A project (fixed data). Fields are private (encapsulation),
    /// and can only be read from outside through properties.
    /// </summary>
    public class Project
    {
        private int _idProject;
        private string _projectName;
        private string _client;
        private decimal _budget;

        public Project(int idProject, string projectName, string client, decimal budget)
        {
            _idProject = idProject;
            _projectName = projectName;
            _client = client;
            _budget = budget;
        }

        public int IdProject => _idProject;
        public string ProjectName => _projectName;
        public string Client => _client;
        public decimal Budget => _budget;

        public override string ToString() => _projectName;
    }
}
