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
    public partial class report : Form
    {
        string cs = @"Data Source=DESKTOP-36FV1BH; Initial Catalog=Studentsdb; Integrated Security=True";
        int id;
        string type;

        public report(string id, string type)
        {
            this.id = Convert.ToInt32(id);
            this.type = type;
            InitializeComponent();
        }

        private void report_Load(object sender, EventArgs e)
        {
            if (type == "student")
            {
                CrystalReport5 report5 = new CrystalReport5();
                report5.Load(@"D:\cs\WindowsFormsApp10\WindowsFormsApp10\CrystalReport5.rpt");
                report5.SetParameterValue("student_id", id);

                crystalReportViewer1.ReportSource = report5;
            }
            else if (type == "class")
            {
                SqlConnection con = new SqlConnection(cs);
                con.Open();

                string sql = @"SELECT classes.class_id, classes.class_name, classes.grade, teachers.teacher_name, students.st_id, students.st_name, AVG(marks.marks) AS average_marks FROM students JOIN classes ON students.grade = classes.grade AND students.class = classes.class_name JOIN teachers ON classes.class_teacher = teachers.teacher_id JOIN marks ON students.st_id = marks.student_id WHERE classes.class_id = @id GROUP BY students.st_id, classes.class_id, classes.class_name, classes.grade, teachers.teacher_name, students.st_id, students.st_name";
                SqlCommand com = new SqlCommand(sql, con);
                com.Parameters.AddWithValue("@id", id);

                SqlDataAdapter da = new SqlDataAdapter(com);
                DataSet ds = new DataSet();
                da.Fill(ds);

                CrystalReport6 report6 = new CrystalReport6();
                report6.Load(@"D:\cs\WindowsFormsApp10\WindowsFormsApp10\CrystalReport6.rpt");
                report6.SetDataSource(ds.Tables[0]);

                crystalReportViewer1.ReportSource = report6;
            }
        }
    }
}
