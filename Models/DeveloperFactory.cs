namespace ResponsiJunpro.Models
{
    /// <summary>
    /// Turns the text "Fulltime" / "Freelance" into the right child object.
    /// Used when reading from the database and when reading the form.
    /// </summary>
    public static class DeveloperFactory
    {
        public static Developer Create(string contractStatus, int idDev, string devName,
                                       int idProject, int featuresCompleted, int bugCount,
                                       string projectName = "")
        {
            if (string.Equals(contractStatus, "Freelance", StringComparison.OrdinalIgnoreCase))
                return new FreelanceDeveloper(idDev, devName, idProject, featuresCompleted, bugCount, projectName);

            if (string.Equals(contractStatus, "Fulltime", StringComparison.OrdinalIgnoreCase))
                return new FulltimeDeveloper(idDev, devName, idProject, featuresCompleted, bugCount, projectName);

            throw new ArgumentException("Please select a contract status (Fulltime or Freelance).");
        }
    }
}
