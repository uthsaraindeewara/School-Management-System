using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp10
{
    public partial class AddStudent : Form
    {
        // Connection string
        string cs = @"Data Source=DESKTOP-36FV1BH; Initial Catalog=Studentsdb; Integrated Security=True";
        string studentID = "";

        public AddStudent()
        {
            InitializeComponent();
        }

        // Constructor which gets called when the form is load to update
        public AddStudent(string id)
        {
            InitializeComponent();
            this.studentID = id;
            changeButtonToUpdate();
        }

        private void AddStudent_Load(object sender, EventArgs e)
        {
            if (this.studentID == "")
            {
                try
                {
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    string sql = @"SELECT MAX(st_id) FROM students";
                    SqlCommand com = new SqlCommand(sql, con);

                    SqlDataReader dr = com.ExecuteReader();

                    if (dr.Read())
                    {
                        if (dr.GetValue(0).ToString() == "")
                        {
                            this.txtID.Text = "1";
                        }
                        else
                        {
                            this.txtID.Text = (Convert.ToInt32(dr.GetValue(0)) + 1).ToString();
                        }
                    }
                    else
                    {
                        this.txtID.Text = "1";
                    }

                    con.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Error");
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    string sql = @"INSERT INTO students (st_name, st_age, grade, class, st_address, gender) VALUES(@name, @age, @grade, @class, @address, @gender)";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@name", this.txtName.Text);
                    com.Parameters.AddWithValue("@age", this.txtAge.Text);
                    com.Parameters.AddWithValue("@grade", this.cmbGrade.Text);
                    com.Parameters.AddWithValue("@class", this.cmbClass.Text);
                    com.Parameters.AddWithValue("@address", this.txtAddress.Text);

                    if (this.rbMale.Checked)
                    {
                        com.Parameters.AddWithValue("@gender", "Male");
                    }
                    else
                    {
                        com.Parameters.AddWithValue("@gender", "Female");
                    }

                    int ret = com.ExecuteNonQuery();

                    if (ret == 1)
                    {
                        SuccessMessage message = new SuccessMessage("Student added successfully");
                        message.ShowDialog();
                        this.clearFields();
                        this.AddStudent_Load(this, null);
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Add student unsuccessful");
                        message.ShowDialog();
                    }

                    con.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Error");
                }
            }
        }

        private void cmbGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Clear the existing classes
                this.cmbClass.Items.Clear();

                SqlConnection con = new SqlConnection(cs);
                con.Open();

                // Add new classees for the selected grade
                string sql = @"SELECT class_name FROM classes WHERE grade = @grade";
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

        // Change add button to update and load data for the delected student
        public void changeButtonToUpdate()
        {
            try
            {
                this.Text = "Update Student";

                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT st_id, st_name, st_age, grade, class, st_address, gender FROM students WHERE st_id = @id";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@id", studentID);

                SqlDataReader dr = com.ExecuteReader();

                while (dr.Read())
                {
                    this.txtID.Text = dr["st_id"].ToString();
                    this.txtName.Text = dr["st_name"].ToString();
                    this.txtAge.Text = dr["st_age"].ToString();
                    this.cmbGrade.Text = dr["grade"].ToString();
                    this.cmbClass.Text = dr["class"].ToString();
                    this.txtAddress.Text = dr["st_address"].ToString();
                    if (dr["gender"].ToString() == "Male")
                    {
                        this.rbMale.Checked = true;
                    }
                    else
                    {
                        this.rbFemale.Checked = true;
                    }
                }

                con.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error");
            }

            this.btnAdd.Text = "Update";

            // Remove the add button click event from the add button and add upload button click event to the add button
            this.btnAdd.Click -= btnAdd_Click;
            this.btnAdd.Click += btnUpdate_Click;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    string sql = "UPDATE students SET st_name = @name, st_age = @age, grade = @grade, class = @class, st_address = @address, gender = @gender WHERE st_id = @id";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@name", this.txtName.Text);
                    com.Parameters.AddWithValue("@age", this.txtAge.Text);
                    com.Parameters.AddWithValue("@grade", this.cmbGrade.Text);
                    com.Parameters.AddWithValue("@class", this.cmbClass.Text);
                    com.Parameters.AddWithValue("@address", this.txtAddress.Text);

                    if (this.rbMale.Checked)
                    {
                        com.Parameters.AddWithValue("@gender", "Male");
                    }
                    else if (this.rbFemale.Checked)
                    {
                        com.Parameters.AddWithValue("@gender", "Female");
                    }

                    com.Parameters.AddWithValue("@id", this.txtID.Text);

                    int ret = com.ExecuteNonQuery();

                    if (ret == 1)
                    {
                        SuccessMessage message = new SuccessMessage("Student " + this.txtID.Text + " updated successfully");
                        message.ShowDialog();
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Update student unsuccessful");
                        message.ShowDialog();
                    }

                    con.Close();

                    this.Dispose();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"SQL Error: {ex.Message}", "Error");
                }
            }
        }

        private void clearFields()
        {
            this.txtName.Clear();
            this.txtAge.Clear();
            this.cmbGrade.Text = string.Empty;
            this.cmbClass.Items.Clear();
            this.cmbClass.Text = string.Empty;
            this.txtAddress.Clear();
            this.rbMale.Checked = false;
            this.rbFemale.Checked = false;
        }

        // Validate the user input
        private bool validate()
        {
            if (string.IsNullOrWhiteSpace(this.txtName.Text))
            {
                MessageBox.Show("Name cannot be empty", "Error");
                return false;
            }
            if (!int.TryParse(txtAge.Text, out _))
            {
                MessageBox.Show("Enter a valid age", "Error");
                return false;
            }
            if (!int.TryParse(cmbGrade.Text, out _))
            {
                MessageBox.Show("Select a grade", "Error");
                return false;
            }
            if (string.IsNullOrWhiteSpace(cmbClass.Text))
            {
                MessageBox.Show("Select a class", "Error");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Name cannot be empty", "Error");
                return false;
            }
            if (rbMale.Checked == false && rbFemale.Checked == false)
            {
                MessageBox.Show(" Select a gender", "Error");
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
