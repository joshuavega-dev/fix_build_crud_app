using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repo = new StudentRepository();

        public Form1() : this("")
        {
        }

        public Form1(string userName)
        {
            InitializeComponent();

            this.Text = "Student Records - " + userName + " (v" + Application.ProductVersion + ")";

            this.Load += Form1_Load;
            btnAdd.Click += btnAdd_Click;
            btnRemove.Click += btnRemove_Click;
            btnExport.Click += btnExport_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboPurpose.Items.Add("BSIT");
            cboPurpose.Items.Add("BSED");
            cboPurpose.Items.Add("BSCS");
            cboPurpose.DropDownStyle = ComboBoxStyle.DropDownList;

            string lastCourse = SettingsStore.LoadLastCourse();
            if (!string.IsNullOrEmpty(lastCourse))
            {
                cboPurpose.SelectedItem = lastCourse;
            }

            try
            {
                RefreshList();
                lblStatus.Text = "Ready";
            }
            catch (SqlException)
            {
                AppLog.Write("ERROR", "Database error on Form1_Load.");
                lblStatus.Text = "Cannot reach the database.";
                MessageBox.Show("Could not connect to the database. Please check that it is running.",
                    "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshList()
        {
            lstQueue.Items.Clear();
            foreach (Student s in repo.GetAll())
            {
                lstQueue.Items.Add(s);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string course = cboPurpose.SelectedItem == null ? "" : cboPurpose.SelectedItem.ToString();

            if (!StudentValidator.TryValidate(txtResident.Text, course, txtYear.Text,
                                              out int year, out string error))
            {
                MessageBox.Show(error, "Check your input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                repo.Add(txtResident.Text, course, year);
                SettingsStore.SaveLastCourse(course);
                txtResident.Clear();
                txtYear.Clear();
                txtResident.Focus();
                RefreshList();
                lblStatus.Text = "Student added.";
            }
            catch (SqlException)
            {
                AppLog.Write("ERROR", "Database error when adding student.");
                MessageBox.Show("Could not save. Please check the database and try again.",
                    "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (!(lstQueue.SelectedItem is Student chosen))
            {
                MessageBox.Show("Select a student first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Delete " + chosen.FullName + "?",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.No)
            {
                lblStatus.Text = "Delete canceled.";
                return;
            }

            try
            {
                if (repo.Delete(chosen.StudentId))
                {
                    RefreshList();
                    lblStatus.Text = "Student deleted.";
                }
                else
                {
                    lblStatus.Text = "Nothing was deleted.";
                }
            }
            catch (SqlException)
            {
                AppLog.Write("ERROR", "Database error when deleting student.");
                MessageBox.Show("Could not delete. Please check the database and try again.",
                    "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string CsvField(string text)
        {
            if (text == null) text = "";
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV file (*.csv)|*.csv";
                dialog.FileName = "students_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var lines = new List<string>();
                    lines.Add("StudentId,FullName,Course,YearLevel");

                    foreach (Student s in repo.GetAll())
                    {
                        lines.Add(s.StudentId + "," + CsvField(s.FullName) + "," +
                                  CsvField(s.Course) + "," + s.YearLevel);
                    }

                    File.WriteAllLines(dialog.FileName, lines);
                    lblStatus.Text = "Report saved.";
                }
                catch (IOException)
                {
                    AppLog.Write("ERROR", "IO error during CSV export.");
                    MessageBox.Show("Could not save the file. Is it open in another program?",
                        "Export", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException)
                {
                    AppLog.Write("ERROR", "Permission error during CSV export.");
                    MessageBox.Show("You do not have permission to save there. Pick another folder.",
                        "Export", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (SqlException)
                {
                    AppLog.Write("ERROR", "Database error during export.");
                    MessageBox.Show("Could not read the students. Please try again.",
                        "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void cboPurpose_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstQueue_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}