using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ditec_Final_Project
{
    public partial class homepage : Form
    {
        public homepage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            student st = new student();
            st.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            teacher tr = new teacher();
            tr.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Subject sb = new Subject();
            sb.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Exam ex = new Exam();
            ex.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void homepage_Load(object sender, EventArgs e)
        {

        }
    }
}
