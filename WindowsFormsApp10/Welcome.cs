using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp10
{
    public partial class Welcome : Form
    {
        Timer timer;
        public Welcome()
        {
            InitializeComponent();
        }

        private void Welcome_Shown(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.ShowDialog();

            timer = new Timer();
            timer.Interval = 50;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (this.Opacity > 0)
            {
                this.Opacity -= 0.03;
            }
            else
            {
                timer.Stop();
                this.Close();
            }
        }
    }
}
