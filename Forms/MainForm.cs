using Npgsql;
using ResponsiJunpro.Models;
using ResponsiJunpro.Repositories;

namespace ResponsiJunpro.Forms
{
    public partial class MainForm : Form
    {
        private readonly ProjectRepository _projectRepo = new ProjectRepository();
        private readonly DeveloperRepository _developerRepo = new DeveloperRepository();

        private List<Developer> _developers = new List<Developer>();
        private int _selectedDevId = 0;   // 0 = nothing selected in the table

        public MainForm()
        {
            InitializeComponent();

            // Don't auto-highlight the first row when the table loads
            dgvDevelopers.DataBindingComplete += (s, e) => dgvDevelopers.ClearSelection();
        }

        // ================= LOAD =================

        private void MainForm_Load(object sender, EventArgs e)
        {
            cbStatus.Items.AddRange(new object[] { "Fulltime", "Freelance" });

            try
            {
                LoadProjects();
                LoadDevelopers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to the database.\n\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProjects()
        {
            cbProject.DataSource = _projectRepo.GetAll();
            cbProject.DisplayMember = "ProjectName";   // what the user sees
            cbProject.ValueMember = "IdProject";       // what we save to the DB
        }

        private void LoadDevelopers()
        {
            _developers = _developerRepo.GetAll();

            // Only show the columns the exam asks for (+ 2 extra columns that come from OOP)
            dgvDevelopers.DataSource = _developers.Select(d => new
            {
                Name = d.DevName,
                Status = d.ContractStatus,
                Project = d.ProjectName,
                FeaturesDone = d.FeaturesCompleted,
                Bugs = d.BugCount,
                Score = d.CalculatePerformanceScore(),
                Salary = d.CalculateSalary().ToString("N0")   // polymorphism: each child calculates differently
            }).ToList();

            dgvDevelopers.Columns["FeaturesDone"].HeaderText = "Features Done";
            dgvDevelopers.Columns["Salary"].HeaderText = "Est. Salary (Rp)";
            dgvDevelopers.ClearSelection();
        }

        // ================= HELPERS =================

        /// <summary>Reads the input boxes and builds the right Developer object.</summary>
        private Developer ReadForm(int idDev)
        {
            if (cbProject.SelectedValue == null)
                throw new ArgumentException("Please select a project.");

            return DeveloperFactory.Create(
                contractStatus:    cbStatus.SelectedItem?.ToString(),
                idDev:             idDev,
                devName:           txtName.Text,
                idProject:         (int)cbProject.SelectedValue,
                featuresCompleted: (int)nudFeatures.Value,
                bugCount:          (int)nudBugs.Value);
        }

        private void ClearForm()
        {
            _selectedDevId = 0;
            txtName.Clear();
            cbProject.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
            nudFeatures.Value = 0;
            nudBugs.Value = 0;
            dgvDevelopers.ClearSelection();
            txtName.Focus();
        }

        private static void ShowError(Exception ex)
        {
            if (ex is ArgumentException)   // our own validation messages
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (ex is NpgsqlException || ex is PostgresException)
                MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ================= TABLE CLICK =================

        private void dgvDevelopers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _developers.Count) return;   // header clicked

            Developer dev = _developers[e.RowIndex];
            _selectedDevId = dev.IdDev;

            txtName.Text = dev.DevName;
            cbProject.SelectedValue = dev.IdProject;
            cbStatus.SelectedItem = dev.ContractStatus;
            nudFeatures.Value = dev.FeaturesCompleted;
            nudBugs.Value = dev.BugCount;
        }

        // ================= BUTTONS =================

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Developer dev = ReadForm(0);   // id 0: the database will create the real ID
                _developerRepo.Insert(dev);
                LoadDevelopers();
                ClearForm();
                MessageBox.Show("Developer added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedDevId == 0)
            {
                MessageBox.Show("Click a developer in the table first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Developer dev = ReadForm(_selectedDevId);
                _developerRepo.Update(dev);
                LoadDevelopers();
                ClearForm();
                MessageBox.Show("Developer updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedDevId == 0)
            {
                MessageBox.Show("Click a developer in the table first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var answer = MessageBox.Show($"Delete \"{txtName.Text}\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                _developerRepo.Delete(_selectedDevId);
                LoadDevelopers();
                ClearForm();
                MessageBox.Show("Developer deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
