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
    public partial class StudentReports : Form
    {
        string cs = @"Data Source=DESKTOP-36FV1BH; Initial Catalog=Studentsdb; Integrated Security=True";

        public StudentReports()
        {
            InitializeComponent();
        }

        private void rbStudent_CheckedChanged(object sender, EventArgs e)
        {
            reportTypeChange();
        }

        private void rbClass_CheckedChanged(object sender, EventArgs e)
        {
            reportTypeChange();
        }

        private void reportTypeChange()
        {
            this.cmbGrade.Text = "";
            this.cmbClass.Text = "";
            this.cmbID.Text = "";
            this.cmbClass.Items.Clear();
            this.cmbID.Items.Clear();
            this.btnGenerate.Enabled = false;

            if (rbStudent.Checked)
            {
                this.label1.Enabled = true;
                this.cmbID.Enabled = true;
            }
            else if (rbClass.Checked)
            {
                this.label1.Enabled = false;
                this.cmbID.Enabled = false;
            }
        }

        private void cmbGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cmbID.Text = "";
            cmbClass.Text = "";
            this.cmbClass.Items.Clear();
            this.cmbID.Items.Clear();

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

            this.btnGenerate.Enabled = false;
        }

        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.cmbID.Text = "";
            this.cmbID.Items.Clear();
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

            if (rbClass.Checked)
            {
                this.btnGenerate.Enabled = true;
            }
            else
            {
                this.btnGenerate.Enabled = false;
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (rbStudent.Checked)
            {
                report rpt = new report(this.cmbID.Text, "student");
                rpt.ShowDialog();
            }
            else if (rbClass.Checked)
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT class_id FROM classes WHERE class_name = @name AND grade = @grade";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@name", this.cmbClass.Text);
                com.Parameters.AddWithValue("@grade", this.cmbGrade.Text);

                SqlDataReader dr = com.ExecuteReader();

                if (dr.Read())
                {
                    report rpt = new report(dr.GetValue(0).ToString(), "class");
                    rpt.ShowDialog();
                }
            }
        }

        private void cmbID_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.btnGenerate.Enabled = true;
        }

        public void changeType()
        {
            this.rbStudent.Checked = false;
            this.rbClass.Checked = true;
        }
    }
}
