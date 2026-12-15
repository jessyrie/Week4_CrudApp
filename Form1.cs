using System;
using System.Data;
using System.IO;
using System.Text;  
using System.Windows.Forms;

namespace Week4_CrudApp
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository _repo = new StudentRepository();

       
        private Button btnExportCsv;

        public Form1()
        {
            InitializeComponent();
            CreateExportButton();   
            LoadStudents();
            lblStatus.Text = "Ready — Database connected.";
        }

        private void LoadStudents()
        {
            try
            {
                dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvStudents.DataSource = _repo.GetAllStudents();
                dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                lblStatus.Text = StudentValidator.GetFriendlyError(ex);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var result = StudentValidator.Validate(
                txtName.Text, txtCourse.Text, txtYear.Text, out int year);

            if (!result.IsValid)
            {
                lblStatus.Text = result.Message;
                return;
            }

            try
            {
                int newId = _repo.AddStudent(txtName.Text, txtCourse.Text, year);
                lblStatus.Text = $" Student added! New ID: {newId}";
                ClearInputs();
                LoadStudents();
            }
            catch (Exception ex)
            {
                lblStatus.Text = StudentValidator.GetFriendlyError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblStatus.Text = " Select a student first.";
                return;
            }

            var result = StudentValidator.Validate(
                txtName.Text, txtCourse.Text, txtYear.Text, out int year);

            if (!result.IsValid)
            {
                lblStatus.Text = result.Message;
                return;
            }

            try
            {
                int id = int.Parse(txtId.Text);
                if (_repo.UpdateStudent(id, txtName.Text, txtCourse.Text, year))
                {
                    lblStatus.Text = " Student updated successfully.";
                    ClearInputs();
                    LoadStudents();
                }
                else
                {
                    lblStatus.Text = " Student not found.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = StudentValidator.GetFriendlyError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                lblStatus.Text = " Select a student first.";
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Delete this student?\nThis action cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.No) return;

            try
            {
                int id = int.Parse(txtId.Text);
                if (_repo.DeleteStudent(id))
                {
                    lblStatus.Text = " Student deleted successfully.";
                    ClearInputs();
                    LoadStudents();
                }
                else
                {
                    lblStatus.Text = " Student not found.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = StudentValidator.GetFriendlyError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            lblStatus.Text = "Inputs cleared.";
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                txtId.Text = row.Cells["StudentId"].Value.ToString();
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtName.Clear();
            txtCourse.Clear();
            txtYear.Clear();
        }

        // ==============  NEW: EXPORT TO CSV FEATURE ==============

        private void CreateExportButton()
        {
            btnExportCsv = new Button();
            btnExportCsv.Text = "Export to CSV";
            btnExportCsv.Location = new Point(350, 130);
            btnExportCsv.Size = new Size(120, 35);
            btnExportCsv.Click += BtnExportCsv_Click;

            this.Controls.Add(btnExportCsv);
        }

        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV Files (*.csv)|*.csv";
                    saveDialog.FileName = $"Students_Backup_{DateTime.Now:yyyyMMdd}.csv";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        var students = _repo.GetAllStudents();
                        StringBuilder csv = new StringBuilder();
                        csv.AppendLine("StudentId,FullName,Course,YearLevel");

                        foreach (DataRow s in students.Rows)
                        {
                            csv.AppendLine($"{s["StudentId"]},\"{s["FullName"]}\",\"{s["Course"]}\",{s["YearLevel"]}");
                        }

                        {

                        }

                        File.WriteAllText(saveDialog.FileName, csv.ToString(), System.Text.Encoding.UTF8);

                        MessageBox.Show(
                            $" Export successful!\n\nFile saved to:\n{saveDialog.FileName}",
                            "Export Complete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $" Export failed: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
