using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp10
{
    public partial class AddMarks : Form
    {
        // Connection String
        string cs = @"Data Source=DESKTOP-36FV1BH; Initial Catalog=Studentsdb; Integrated Security=True";
        bool updating = false;

        public AddMarks()
        {
            InitializeComponent();
        }

        private void cmbGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cmbClass.Text = "";
            this.cmbClass.Items.Clear();
            this.cmbID.Text = "";
            this.cmbID.Items.Clear();
            clearMarks();

            try
            {
                // Get available class names for a selected grade
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT class_name FROM classes WHERE grade = @grade ORDER BY class_name";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@grade", this.cmbGrade.Text);

                SqlDataReader dr = com.ExecuteReader();

                while (dr.Read())
                {
                    this.cmbClass.Items.Add(dr.GetValue(0).ToString());
                }

                con.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error");
            }
        }

        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cmbID.Items.Clear();
            this.cmbID.Text = "";
            clearMarks();

            try
            {
                // Get available student ids for a selected grade and class name
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT st_id FROM students WHERE grade = @grade AND class = @class ORDER BY st_id";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@grade", this.cmbGrade.Text);
                com.Parameters.AddWithValue("@class", this.cmbClass.Text);

                SqlDataReader dr = com.ExecuteReader();

                while (dr.Read())
                {
                    this.cmbID.Items.Add(dr.GetValue(0).ToString());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error");
            }
        }
        private void cmbID_SelectedIndexChanged(object sender, EventArgs e)
        {
            clearMarks();

            try
            {
                // Loading marks if they already exist for a student
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT sub_name, marks FROM subjects INNER JOIN marks ON subjects.sub_id = marks.subject_id WHERE marks.student_id = @id";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@id", this.cmbID.Text);

                SqlDataReader dr = com.ExecuteReader();

                if (dr.HasRows)
                {
                    updating = true;
                    this.btnUpdate.Enabled = true;
                    this.btnAdd.Enabled = false;

                    Dictionary<string, string> marks = new Dictionary<string, string>();

                    while (dr.Read())
                    {
                        marks.Add(dr.GetValue(0).ToString(), dr.GetValue(1).ToString());
                    }

                    this.txtMaths.Text = marks["Maths"];
                    this.txtScience.Text = marks["Science"];
                    this.txtHistory.Text = marks["History"];
                    this.txtEnglish.Text = marks["English"];
                    this.txtGeography.Text = marks["Geography"];
                    this.txtIT.Text = marks["IT"];
                }
                else
                {
                    clearMarks();
                    updating = false;
                    this.btnUpdate.Enabled = false;
                    this.btnAdd.Enabled = true;
                }

                con.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.cmbID.Text = "";
            updating = false;
            this.btnUpdate.Enabled = false;
            this.btnAdd.Enabled = true;
            clearMarks();
        }

        private void clearMarks()
        {
            this.txtMaths.Clear();
            this.txtScience.Clear();
            this.txtHistory.Clear();
            this.txtEnglish.Clear();
            this.txtGeography.Clear();
            this.txtIT.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    string sql = @"UPDATE marks SET marks.marks = CASE subjects.sub_name WHEN 'Maths' THEN @maths WHEN 'Science' THEN @science WHEN 'History' THEN @history WHEN 'English' THEN @english WHEN 'Geography' THEN @geography WHEN 'IT' THEN @it ELSE marks.marks END FROM marks JOIN subjects ON marks.subject_id = subjects.sub_id WHERE marks.student_id = @id";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@maths", this.txtMaths.Text);
                    com.Parameters.AddWithValue("@science", this.txtScience.Text);
                    com.Parameters.AddWithValue("@history", this.txtHistory.Text);
                    com.Parameters.AddWithValue("@english", this.txtEnglish.Text);
                    com.Parameters.AddWithValue("@geography", this.txtGeography.Text);
                    com.Parameters.AddWithValue("@it", this.txtIT.Text);
                    com.Parameters.AddWithValue("@id", this.cmbID.Text);

                    int ret = com.ExecuteNonQuery();

                    if (ret == 6)
                    {
                        SuccessMessage message = new SuccessMessage("Marks updated successfully");
                        message.ShowDialog();
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Update marks unsuccessful");
                        message.ShowDialog();
                    }

                    con.Close();

                    btnClear_Click(this, null);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Error");
                }
            }
            else
            {
                MessageBox.Show("Enter valid marks", "Error");
            }
        }

        private bool validate()
        {
            if (!int.TryParse(this.txtMaths.Text, out _))
            {
                return false;
            }
            if (!int.TryParse(this.txtScience.Text, out _))
            {
                return false;
            }
            if (!int.TryParse(this.txtHistory.Text, out _))
            {
                return false;
            }
            if (!int.TryParse(this.txtEnglish.Text, out _))
            {
                return false;
            }
            if (!int.TryParse(this.txtGeography.Text, out _))
            {
                return false;
            }
            if (!int.TryParse(this.txtIT.Text, out _))
            {
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    string sql = @"INSERT INTO marks (student_id, subject_id, marks) SELECT @id AS student_id, subjects.sub_id, CASE subjects.sub_name WHEN 'Maths' THEN @maths WHEN 'Science' THEN @science WHEN 'History' THEN @history WHEN 'English' THEN @english WHEN 'Geography' THEN @geography WHEN 'IT' THEN @it END AS mark FROM subjects WHERE subjects.sub_name IN ('Maths', 'Science', 'History', 'English', 'Geography', 'IT')";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@id", this.cmbID.Text);
                    com.Parameters.AddWithValue("@maths", this.txtMaths.Text);
                    com.Parameters.AddWithValue("@science", this.txtScience.Text);
                    com.Parameters.AddWithValue("@history", this.txtHistory.Text);
                    com.Parameters.AddWithValue("@english", this.txtEnglish.Text);
                    com.Parameters.AddWithValue("@geography", this.txtGeography.Text);
                    com.Parameters.AddWithValue("@it", this.txtIT.Text);

                    int ret = com.ExecuteNonQuery();

                    if (ret == 6)
                    {
                        SuccessMessage message = new SuccessMessage("Marks added successfully");
                        message.ShowDialog();
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Add marks unsuccessful");
                        message.ShowDialog();
                    }

                    con.Close();

                    btnClear_Click(this, null);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Error");
                }
            }
            else
            {
                MessageBox.Show("Enter valid marks", "Error");
            }
        }
    }
}
