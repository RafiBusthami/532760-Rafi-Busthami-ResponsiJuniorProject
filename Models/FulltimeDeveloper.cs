namespace ResponsiJunpro.Models
{
    /// <summary>
    /// CHILD class: permanent employee.
    /// Gets a fixed base salary + a bonus per feature, minus a small penalty per bug.
    /// </summary>
    public class FulltimeDeveloper : Developer
    {
        private const decimal BaseSalary = 5_000_000m;
        private const decimal BonusPerFeature = 200_000m;
        private const decimal PenaltyPerBug = 50_000m;

        public FulltimeDeveloper(int idDev, string devName, int idProject,
                                 int featuresCompleted, int bugCount, string projectName = "")
            : base(idDev, devName, idProject, featuresCompleted, bugCount, projectName)
        {
        }

        public override string ContractStatus => "Fulltime";

        public override decimal CalculateSalary()
        {
            decimal salary = BaseSalary
                           + (FeaturesCompleted * BonusPerFeature)
                           - (BugCount * PenaltyPerBug);
            return Math.Max(salary, BaseSalary);   // never below the base salary
        }
    }
}
