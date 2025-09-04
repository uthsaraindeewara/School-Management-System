using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;

namespace WindowsFormsApp10
{
    public partial class frmSchollManagement : Form
    {
        public frmSchollManagement()
        {
            InitializeComponent();
        }

        private void btnAddStudents_Click(object sender, EventArgs e)
        {
            AddStudent addStudent = new AddStudent();
            addStudent.ShowDialog();
        }

        private void btnAddTeachers_Click(object sender, EventArgs e)
        {
            AddTeacher addTeacher = new AddTeacher();
            addTeacher.ShowDialog();
        }

        private void btnAddClass_Click(object sender, EventArgs e)
        {
            AddClass addClass = new AddClass();
            addClass.ShowDialog();
        }

        private void btnStudentMarks_Click(object sender, EventArgs e)
        {
            AddMarks addMarks = new AddMarks();
            addMarks.ShowDialog();
        }

        private void btnViewRecords_Click(object sender, EventArgs e)
        {
            viewStudents viewStudents = new viewStudents();
            viewStudents.ShowDialog();
        }

        private void addStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddStudent addStudent = new AddStudent();
            addStudent.ShowDialog();
        }

        private void addTeacherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddTeacher addTeacher = new AddTeacher();
            addTeacher.ShowDialog();
        }

        private void addClassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddClass addClass = new AddClass();
            addClass.ShowDialog();
        }

        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            StudentReports rpt = new StudentReports();
            rpt.ShowDialog();
        }

        private void classesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            StudentReports rpt = new StudentReports();
            rpt.changeType();
            rpt.ShowDialog();
        }

        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewStudents studentsForm = new viewStudents();
            studentsForm.ShowDialog();
        }

        private void teachersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewStudents teachersForm = new viewStudents();
            teachersForm.setType("teacher");
            teachersForm.ShowDialog();
        }

        private void classesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewStudents classesForm = new viewStudents();
            classesForm.setType("class");
            classesForm.ShowDialog();
        }

        private void frmSchollManagement_Shown(object sender, EventArgs e)
        {
            Welcome welcomeForm = new Welcome();
            welcomeForm.ShowDialog();
        }
    }
}
