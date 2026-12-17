namespace ResponsiJunpro.Models
{
    /// <summary>
    /// PARENT (base) class for all developers.
    ///
    /// ENCAPSULATION: all fields are private. Outside code can only touch them
    /// through properties, and the property setters check the value first
    /// (no empty names, no negative numbers).
    ///
    /// INHERITANCE: this class is abstract, so you can't create a plain "Developer".
    /// You create a FulltimeDeveloper or a FreelanceDeveloper, which inherit
    /// everything here and fill in the parts that are different.
    /// </summary>
    public abstract class Developer
    {
        private int _idDev;
        private string _devName;
        private int _idProject;
        private string _projectName;
        private int _featuresCompleted;
        private int _bugCount;

        protected Developer(int idDev, string devName, int idProject,
                            int featuresCompleted, int bugCount, string projectName)
        {
            _idDev = idDev;
            DevName = devName;                     // goes through the validation below
            IdProject = idProject;
            FeaturesCompleted = featuresCompleted;
            BugCount = bugCount;
            _projectName = projectName ?? "";
        }

        public int IdDev => _idDev;                // read-only: the database decides the ID

        public string DevName
        {
            get => _devName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Developer name cannot be empty.");
                _devName = value.Trim();
            }
        }

        public int IdProject
        {
            get => _idProject;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Please select a project.");
                _idProject = value;
            }
        }

        public string ProjectName => _projectName;  // filled from the JOIN query

        public int FeaturesCompleted
        {
            get => _featuresCompleted;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Features done cannot be negative.");
                _featuresCompleted = value;
            }
        }

        public int BugCount
        {
            get => _bugCount;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Bug count cannot be negative.");
                _bugCount = value;
            }
        }

        // ---- The parts that are DIFFERENT for each child class ----

        /// <summary>"Fulltime" or "Freelance" - each child class answers this itself.</summary>
        public abstract string ContractStatus { get; }

        /// <summary>Payroll is different for permanent staff and freelancers (the case study).</summary>
        public abstract decimal CalculateSalary();

        // ---- Shared by everyone ----

        /// <summary>Simple performance score: features are good, bugs are bad.</summary>
        public int CalculatePerformanceScore()
        {
            return (_featuresCompleted * 10) - (_bugCount * 5);
        }
    }
}
