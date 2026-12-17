namespace ResponsiJunpro.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.grpDeveloper = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblProject = new System.Windows.Forms.Label();
            this.cbProject = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.grpPerformance = new System.Windows.Forms.GroupBox();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.nudFeatures = new System.Windows.Forms.NumericUpDown();
            this.lblFeaturesHint = new System.Windows.Forms.Label();
            this.lblBugs = new System.Windows.Forms.Label();
            this.nudBugs = new System.Windows.Forms.NumericUpDown();
            this.lblBugsHint = new System.Windows.Forms.Label();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblList = new System.Windows.Forms.Label();
            this.dgvDevelopers = new System.Windows.Forms.DataGridView();
            this.grpDeveloper.SuspendLayout();
            this.grpPerformance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFeatures)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBugs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevelopers)).BeginInit();
            this.SuspendLayout();
            //
            // lblLogo
            //
            this.lblLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLogo.Location = new System.Drawing.Point(20, 15);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(110, 55);
            this.lblLogo.Text = "LOGO";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(150, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "DevTrack";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.Location = new System.Drawing.Point(153, 48);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Developer Team Performance Tracker";
            //
            // grpDeveloper
            //
            this.grpDeveloper.Controls.Add(this.lblName);
            this.grpDeveloper.Controls.Add(this.txtName);
            this.grpDeveloper.Controls.Add(this.lblProject);
            this.grpDeveloper.Controls.Add(this.cbProject);
            this.grpDeveloper.Controls.Add(this.lblStatus);
            this.grpDeveloper.Controls.Add(this.cbStatus);
            this.grpDeveloper.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDeveloper.Location = new System.Drawing.Point(20, 85);
            this.grpDeveloper.Name = "grpDeveloper";
            this.grpDeveloper.Size = new System.Drawing.Size(420, 125);
            this.grpDeveloper.Text = "DEVELOPER DATA";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblName.Location = new System.Drawing.Point(15, 30);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Developer Name";
            //
            // txtName
            //
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtName.Location = new System.Drawing.Point(140, 27);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(260, 23);
            this.txtName.TabIndex = 0;
            //
            // lblProject
            //
            this.lblProject.AutoSize = true;
            this.lblProject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProject.Location = new System.Drawing.Point(15, 62);
            this.lblProject.Name = "lblProject";
            this.lblProject.Text = "Select Project";
            //
            // cbProject
            //
            this.cbProject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbProject.Location = new System.Drawing.Point(140, 59);
            this.cbProject.Name = "cbProject";
            this.cbProject.Size = new System.Drawing.Size(260, 23);
            this.cbProject.TabIndex = 1;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.Location = new System.Drawing.Point(15, 94);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Contract Status";
            //
            // cbStatus
            //
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbStatus.Location = new System.Drawing.Point(140, 91);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(260, 23);
            this.cbStatus.TabIndex = 2;
            //
            // grpPerformance
            //
            this.grpPerformance.Controls.Add(this.lblFeatures);
            this.grpPerformance.Controls.Add(this.nudFeatures);
            this.grpPerformance.Controls.Add(this.lblFeaturesHint);
            this.grpPerformance.Controls.Add(this.lblBugs);
            this.grpPerformance.Controls.Add(this.nudBugs);
            this.grpPerformance.Controls.Add(this.lblBugsHint);
            this.grpPerformance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPerformance.Location = new System.Drawing.Point(20, 220);
            this.grpPerformance.Name = "grpPerformance";
            this.grpPerformance.Size = new System.Drawing.Size(420, 95);
            this.grpPerformance.Text = "PERFORMANCE DATA";
            //
            // lblFeatures
            //
            this.lblFeatures.AutoSize = true;
            this.lblFeatures.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFeatures.Location = new System.Drawing.Point(15, 30);
            this.lblFeatures.Name = "lblFeatures";
            this.lblFeatures.Text = "Features Done";
            //
            // nudFeatures
            //
            this.nudFeatures.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudFeatures.Location = new System.Drawing.Point(140, 27);
            this.nudFeatures.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudFeatures.Name = "nudFeatures";
            this.nudFeatures.Size = new System.Drawing.Size(80, 23);
            this.nudFeatures.TabIndex = 3;
            //
            // lblFeaturesHint
            //
            this.lblFeaturesHint.AutoSize = true;
            this.lblFeaturesHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblFeaturesHint.ForeColor = System.Drawing.Color.Gray;
            this.lblFeaturesHint.Location = new System.Drawing.Point(230, 30);
            this.lblFeaturesHint.Name = "lblFeaturesHint";
            this.lblFeaturesHint.Text = "(number of features completed)";
            //
            // lblBugs
            //
            this.lblBugs.AutoSize = true;
            this.lblBugs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBugs.Location = new System.Drawing.Point(15, 62);
            this.lblBugs.Name = "lblBugs";
            this.lblBugs.Text = "Bug Count";
            //
            // nudBugs
            //
            this.nudBugs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudBugs.Location = new System.Drawing.Point(140, 59);
            this.nudBugs.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudBugs.Name = "nudBugs";
            this.nudBugs.Size = new System.Drawing.Size(80, 23);
            this.nudBugs.TabIndex = 4;
            //
            // lblBugsHint
            //
            this.lblBugsHint.AutoSize = true;
            this.lblBugsHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblBugsHint.ForeColor = System.Drawing.Color.Gray;
            this.lblBugsHint.Location = new System.Drawing.Point(230, 62);
            this.lblBugsHint.Name = "lblBugsHint";
            this.lblBugsHint.Text = "(number of bugs found)";
            //
            // btnInsert
            //
            this.btnInsert.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInsert.Location = new System.Drawing.Point(470, 95);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(140, 40);
            this.btnInsert.TabIndex = 5;
            this.btnInsert.Text = "INSERT";
            this.btnInsert.UseVisualStyleBackColor = true;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Location = new System.Drawing.Point(470, 145);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(140, 40);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(470, 195);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(140, 40);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClear.Location = new System.Drawing.Point(470, 245);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(140, 40);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // lblList
            //
            this.lblList.AutoSize = true;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblList.Location = new System.Drawing.Point(20, 330);
            this.lblList.Name = "lblList";
            this.lblList.Text = "TEAM PERFORMANCE LIST";
            //
            // dgvDevelopers
            //
            this.dgvDevelopers.AllowUserToAddRows = false;
            this.dgvDevelopers.AllowUserToDeleteRows = false;
            this.dgvDevelopers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDevelopers.BackgroundColor = System.Drawing.Color.White;
            this.dgvDevelopers.Location = new System.Drawing.Point(20, 355);
            this.dgvDevelopers.MultiSelect = false;
            this.dgvDevelopers.Name = "dgvDevelopers";
            this.dgvDevelopers.ReadOnly = true;
            this.dgvDevelopers.RowHeadersVisible = false;
            this.dgvDevelopers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDevelopers.Size = new System.Drawing.Size(840, 240);
            this.dgvDevelopers.TabIndex = 9;
            this.dgvDevelopers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDevelopers_CellClick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 615);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpDeveloper);
            this.Controls.Add(this.grpPerformance);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblList);
            this.Controls.Add(this.dgvDevelopers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Developer Team Performance Tracker";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpDeveloper.ResumeLayout(false);
            this.grpDeveloper.PerformLayout();
            this.grpPerformance.ResumeLayout(false);
            this.grpPerformance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFeatures)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBugs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevelopers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpDeveloper;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.ComboBox cbProject;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.GroupBox grpPerformance;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.NumericUpDown nudFeatures;
        private System.Windows.Forms.Label lblFeaturesHint;
        private System.Windows.Forms.Label lblBugs;
        private System.Windows.Forms.NumericUpDown nudBugs;
        private System.Windows.Forms.Label lblBugsHint;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.DataGridView dgvDevelopers;
    }
}
