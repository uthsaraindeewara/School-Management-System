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
    public partial class AddTeacher : Form
    {
        // Connection string
        string cs = @"Data Source=DESKTOP-36FV1BH; Initial Catalog=Studentsdb; Integrated Security=True";
        string teacherID = "";

        public AddTeacher()
        {
            InitializeComponent();
        }

        // Constructor which get called when the form is loaded for update
        public AddTeacher(string id)
        {
            InitializeComponent();
            this.teacherID = id;
            changeButtonToUpdate();
        }

        private void AddTeacher_Load(object sender, EventArgs e)
        {
            try
            {
                this.cmbSubject.Items.Clear();

                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT sub_name FROM subjects";
                SqlCommand com = new SqlCommand(sql, con);

                SqlDataReader dr = com.ExecuteReader();

                while (dr.Read())
                {
                    this.cmbSubject.Items.Add(dr.GetValue(0).ToString());
                }

                dr.Close();

                if (this.teacherID == "")
                {
                    string sql2 = @"SELECT MAX(teacher_id) FROM teachers";
                    SqlCommand com2 = new SqlCommand(sql2, con);

                    SqlDataReader dr2 = com2.ExecuteReader();

                    if (dr2.Read())
                    {
                        if (dr2.GetValue(0).ToString() == "")
                        {
                            this.txtID.Text = "1";
                        }
                        else
                        {
                            this.txtID.Text = (Convert.ToInt32(dr2.GetValue(0)) + 1).ToString();
                        }
                    }
                    else
                    {
                        this.txtID.Text = "1";
                    }
                }

                con.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error: {ex.Message}", " Error");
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

                    string sql = @"INSERT INTO teachers (teacher_name, age, address, gender, subject) VALUES(@name, @age, @address, @gender, @subject)";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@name", this.txtName.Text);
                    com.Parameters.AddWithValue("@age", this.txtAge.Text);
                    com.Parameters.AddWithValue("@address", this.txtAddress.Text);
                    com.Parameters.AddWithValue("@subject", this.cmbSubject.Text);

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
                        SuccessMessage message = new SuccessMessage("Teacher added successfully");
                        message.ShowDialog();
                        this.clearFields();
                        this.AddTeacher_Load(this, null);
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Add teacher unsuccessful");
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

        public void changeButtonToUpdate()
        {
            this.Text = "Update Teacher";

            try
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT teacher_id, teacher_name, age, address, gender, subject FROM teachers WHERE teacher_id = @id";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@id", teacherID);

                SqlDataReader dr = com.ExecuteReader();

                while (dr.Read())
                {
                    this.txtID.Text = dr["teacher_id"].ToString();
                    this.txtName.Text = dr["teacher_name"].ToString();
                    this.txtAge.Text = dr["age"].ToString();
                    this.txtAddress.Text = dr["address"].ToString();
                    this.cmbSubject.Text = dr["subject"].ToString();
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
                MessageBox.Show($"SQL ERROR: {ex.Message}", "Error");
            }

            this.btnAdd.Text = "Update";

            // Remove add button click event from the add button and add the update button click event to the add button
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

                    string sql = "UPDATE teachers SET teacher_name = @name, age = @age, address = @address, gender = @gender, subject = @subject WHERE teacher_id = @id";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@name", this.txtName.Text);
                    com.Parameters.AddWithValue("@age", this.txtAge.Text);
                    com.Parameters.AddWithValue("@address", this.txtAddress.Text);
                    com.Parameters.AddWithValue("@subject", this.cmbSubject.Text);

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
                        SuccessMessage message = new SuccessMessage("Teacher " + this.txtID.Text + " updated successfully");
                        message.ShowDialog();
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Update teacher unsuccessful");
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
            this.txtAddress.Clear();
            this.rbMale.Checked = false;
            this.rbFemale.Checked = false;
            this.cmbSubject.Text = string.Empty;
        }

        // Validate user inputs
        private bool validate()
        {
            if (string.IsNullOrWhiteSpace(this.txtName.Text))
            {
                MessageBox.Show("Name cannot be empty", "Error");
                return false;
            }
            if (!int.TryParse(this.txtAge.Text, out _))
            {
                MessageBox.Show("Enter valid age", "Error");
                return false;
            }
            if (string.IsNullOrWhiteSpace(this.txtAddress.Text))
            {
                MessageBox.Show("Address cannot be empty");
                return false;
            }
            if (rbMale.Checked == false && rbFemale.Checked == false)
            {
                MessageBox.Show("Select a gender", "Error");
                return false;
            }
            if (string.IsNullOrWhiteSpace(this.cmbSubject.Text))
            {
                MessageBox.Show("Select a subject", "Error");
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
