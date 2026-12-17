namespace ResponsiJunpro.Models
{
    /// <summary>
    /// CHILD class: freelancer.
    /// No base salary - paid only per feature, with a bigger penalty per bug.
    /// </summary>
    public class FreelanceDeveloper : Developer
    {
        private const decimal PayPerFeature = 500_000m;
        private const decimal PenaltyPerBug = 100_000m;

        public FreelanceDeveloper(int idDev, string devName, int idProject,
                                  int featuresCompleted, int bugCount, string projectName = "")
            : base(idDev, devName, idProject, featuresCompleted, bugCount, projectName)
        {
        }

        public override string ContractStatus => "Freelance";

        public override decimal CalculateSalary()
        {
            decimal salary = (FeaturesCompleted * PayPerFeature)
                           - (BugCount * PenaltyPerBug);
            return Math.Max(salary, 0);            // never negative
        }
    }
}
