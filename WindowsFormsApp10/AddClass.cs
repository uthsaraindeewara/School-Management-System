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
    public partial class AddClass : Form
    {
        // Connection string
        string cs = @"Data Source=DESKTOP-36FV1BH; Initial Catalog=studentsdb; Integrated Security=True";
        string classID = "";

        public AddClass()
        {
            InitializeComponent();
        }

        // Constructor which get called when the form is loaded for update
        public AddClass(string id)
        {
            InitializeComponent();
            this.classID = id;
            changeButtonToUpdate();
        }

        private void AddClass_Load(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                if (this.classID == "")
                {
                    string sql = @"SELECT MAX(class_id) FROM classes";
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

                    dr.Close();
                }
                // Adding auto complete dunctionality to select the class teacher
                AutoCompleteStringCollection autoCompleteData = new AutoCompleteStringCollection();

                string sql1 = @"SELECT teacher_name FROM teachers";
                SqlCommand com1 = new SqlCommand(sql1, con);

                SqlDataReader dr1 = com1.ExecuteReader();

                while (dr1.Read())
                {
                    autoCompleteData.Add(dr1.GetValue(0).ToString());
                    this.cmbClassTeacher.Items.Add(dr1.GetValue(0).ToString());
                }

                this.cmbClassTeacher.AutoCompleteCustomSource = autoCompleteData;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error");
            }
        }

        private void cmbGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT MAX(class_name) FROM classes WHERE grade=@grade";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@grade", this.cmbGrade.Text);

                SqlDataReader dr = com.ExecuteReader();

                // Set class name to the next available class for selected grade
                if (dr.Read())
                {
                    if (dr.GetValue(0).ToString() == "")
                    {
                        this.txtName.Text = "A";
                    }
                    else
                    {
                        this.txtName.Text = Convert.ToChar((Convert.ToChar(dr.GetValue(0)) + 1)).ToString();
                    }
                }
                else
                {
                    this.txtName.Text = "A";
                }

                con.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    // Getting the class teacher id for the class teacher selected
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    string sql = @"SELECT teacher_id FROM teachers WHERE teacher_name = @name";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@name", this.cmbClassTeacher.Text);

                    SqlDataReader dr = com.ExecuteReader();

                    if (!dr.Read())
                    {
                        MessageBox.Show("Invalid Teache Name", "Error");
                        return;
                    }

                    string sql1 = @"INSERT INTO classes (grade, class_name, capacity, class_teacher) VALUES(@grade, @name, @capacity, @teacher)";
                    SqlCommand com1 = new SqlCommand(sql1, con);
                    com1.Parameters.AddWithValue("@grade", this.cmbGrade.Text);
                    com1.Parameters.AddWithValue("@name", this.txtName.Text);
                    com1.Parameters.AddWithValue("@capacity", this.txtCapacity.Text);
                    com1.Parameters.AddWithValue("@teacher", dr.GetValue(0));

                    dr.Close();

                    int ret = com1.ExecuteNonQuery();

                    if (ret == 1)
                    {
                        SuccessMessage message = new SuccessMessage("Class added successfully");
                        message.ShowDialog();
                        this.clearFields();
                        this.AddClass_Load(this, null);
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Add class unsuccessful");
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

        // Change add button to update and load data for selected class
        public void changeButtonToUpdate()
        {
            try
            {
                this.Text = "Update Class";

                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT classes.class_id, classes.class_name, classes.grade, classes.capacity, teachers.teacher_name FROM classes INNER JOIN teachers ON classes.class_teacher = teachers.teacher_id WHERE class_id = @id";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@id", classID);

                SqlDataReader dr = com.ExecuteReader();

                while (dr.Read())
                {
                    this.txtID.Text = dr["class_id"].ToString();
                    this.txtName.Text = dr["class_name"].ToString();
                    this.txtCapacity.Text = dr["capacity"].ToString();
                    this.cmbGrade.Text = dr["grade"].ToString();
                    this.cmbClassTeacher.Text = dr["teacher_name"].ToString();
                }

                con.Close();

                this.btnAdd.Text = "Update";

                // Remove add butoon click event from add button and add update button click event to the add button
                this.btnAdd.Click -= btnAdd_Click;
                this.btnAdd.Click += btnUpdate_Click;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error: {ex.Message}", "Error");
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                try
                {
                    SqlConnection con = new SqlConnection(cs);
                    con.Open();

                    string sql = "UPDATE classes SET class_name = @name, grade = @grade, capacity = @capacity, class_teacher = @classTeacher WHERE class_id = @id";
                    SqlCommand com = new SqlCommand(sql, con);
                    com.Parameters.AddWithValue("@name", this.txtName.Text);
                    com.Parameters.AddWithValue("@grade", this.cmbGrade.Text);
                    com.Parameters.AddWithValue("@capacity", this.txtCapacity.Text);
                    com.Parameters.AddWithValue("@classTeacher", this.cmbClassTeacher.Text);

                    com.Parameters.AddWithValue("@id", this.txtID.Text);

                    int ret = com.ExecuteNonQuery();

                    if (ret == 1)
                    {
                        SuccessMessage message = new SuccessMessage("Class " + this.txtID.Text + " updated successfully");
                        message.ShowDialog();
                    }
                    else
                    {
                        UnsuccessMessage message = new UnsuccessMessage("Update class unsuccessful");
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
            this.txtCapacity.Clear();
            this.cmbGrade.Text = string.Empty;
            this.cmbClassTeacher.Items.Clear();
            this.cmbClassTeacher.Text = string.Empty;
        }

        // Validating user inputs
        private bool validate()
        {
            if (!int.TryParse(this.cmbGrade.Text, out _))
            {
                MessageBox.Show("Select a grade", "Error");
                return false;
            }
            if (!int.TryParse(this.txtCapacity.Text, out _))
            {
                MessageBox.Show("Enter a valid capacity");
                return false;
            }
            if (string.IsNullOrWhiteSpace(this.cmbClassTeacher.Text))
            {
                MessageBox.Show("Select a class teacher");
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
