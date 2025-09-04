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
    public partial class viewStudents : Form
    {
        // Connection string
        string cs = @"Data Source = DESKTOP-36FV1BH; Initial Catalog = studentsdb; Integrated Security = True";

        public viewStudents()
        {
            InitializeComponent();
        }

        private void viewStudents_Load(object sender, EventArgs e)
        {
            txtSearch_TextChanged(this, null);

            dataGridView1.CellClick += dataGridView1_cellClick;
        }

        private void dataGridView1_cellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (dataGridView1.Columns[e.ColumnIndex].Name == "update")
                {
                    string id = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();

                    if (this.rbStudent.Checked)
                    {
                        AddStudent updateStudent = new AddStudent(id);
                        updateStudent.ShowDialog();
                        txtSearch_TextChanged(this, null);
                    }
                    else if (this.rbTeacher.Checked)
                    {
                        AddTeacher updateTeacher = new AddTeacher(id);
                        updateTeacher.ShowDialog();
                    }
                    else if (this.rbClass.Checked)
                    {
                        AddClass updateClass = new AddClass(id);
                        updateClass.ShowDialog();
                    }
                }
                if (dataGridView1.Columns[e.ColumnIndex].Name == "delete")
                {
                    string id = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                    DialogResult result = MessageBox.Show("Are you sure you want to delete ID " + id, "Confirmation", MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            SqlConnection con = new SqlConnection(cs);
                            con.Open();

                            string sql = "";

                            if (this.rbStudent.Checked)
                            {
                                sql = @"DELETE FROM students WHERE st_id = @id";
                            }
                            else if (this.rbTeacher.Checked)
                            {
                                sql = @"DELETE FROM teachers WHERE teacher_id = @id";
                            }
                            else if (this.rbClass.Checked)
                            {
                                sql = @"DELETE FROM classes WHERE class_id = @id";
                            }

                            SqlCommand com = new SqlCommand(sql, con);
                            com.Parameters.AddWithValue("@id", id);

                            int ret = com.ExecuteNonQuery();

                            if (ret == 1)
                            {
                                txtSearch_TextChanged(this, null);
                                SuccessMessage message = new SuccessMessage("ID " + id + " deleted successfully");
                                message.ShowDialog();
                            }
                            else
                            {
                                UnsuccessMessage message = new UnsuccessMessage("Delete unsuccessful");
                                message.ShowDialog();
                            }
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show("SQL Error: " + ex.Message, "Error");
                        }
                    }
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.dataGridView1.Columns.Clear();
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string id = "";
                string name = "";

                if (this.cmbSearchby.Text == "ID")
                {
                    id = this.txtSearch.Text;
                }
                else if (this.cmbSearchby.Text == "Name")
                {
                    name = this.txtSearch.Text;
                }

                string sql = "";

                if (this.rbStudent.Checked)
                {
                    sql = @"SELECT st_id AS ID, st_name AS Name, grade AS Grade, class AS Class FROM students WHERE (st_id LIKE '%' + @id + '%') AND (st_name LIKE '%' + @name + '%') ORDER BY st_id";
                }
                else if (this.rbTeacher.Checked)
                {
                    sql = @"SELECT teacher_id AS ID, teacher_name AS Name FROM teachers WHERE (teacher_id LIKE '%' + @id + '%') AND (teacher_name LIKE '%' + @name + '%') ORDER BY teacher_id";
                }
                else if (this.rbClass.Checked)
                {
                    sql = @"SELECT class_id AS ID, class_name AS Name, grade AS Grade FROM classes WHERE (class_id LIKE '%' + @id + '%') AND (class_name LIKE '%' + @name + '%') ORDER BY class_id";
                }

                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@id", id);
                com.Parameters.AddWithValue("@name", name);

                SqlDataAdapter da = new SqlDataAdapter(com);
                DataSet ds = new DataSet();
                da.Fill(ds);


                dataGridView1.DataSource = ds.Tables[0];

                // Adding update and delete button columns
                DataGridViewButtonColumn updateButtonColumn = new DataGridViewButtonColumn();
                updateButtonColumn.Name = "update";
                updateButtonColumn.HeaderText = "";
                updateButtonColumn.Text = "Update";
                updateButtonColumn.UseColumnTextForButtonValue = true;
                dataGridView1.Columns.Add(updateButtonColumn);

                DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
                deleteButtonColumn.Name = "delete";
                deleteButtonColumn.HeaderText = "";
                deleteButtonColumn.Text = "Delete";
                deleteButtonColumn.UseColumnTextForButtonValue = true;
                dataGridView1.Columns.Add(deleteButtonColumn);

                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                con.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message, "Error");
            }
        }

        private void rbStudent_CheckedChanged(object sender, EventArgs e)
        {
            this.txtSearch.Text = "";
            txtSearch_TextChanged(this, null);
        }

        private void rbTeacher_CheckedChanged(object sender, EventArgs e)
        {
            this.txtSearch.Text = "";
            txtSearch_TextChanged(this, null);
        }

        private void rbClass_CheckedChanged(object sender, EventArgs e)
        {
            this.txtSearch.Text = "";
            txtSearch_TextChanged(this, null);
        }

        private void cmbSearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txtSearch.Text = "";
            txtSearch_TextChanged(this, null);
        }

        public void setType(string type)
        {
            if (type == "student")
            {
                this.rbStudent.Checked = true;
            }
            else if (type == "teacher")
            {
                this.rbTeacher.Checked = true;
            }
            else if (type == "class")
            {
                this.rbClass.Checked = true;
            }
        }
    }
}
