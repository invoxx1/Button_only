using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            button1.Click += (sender, e) =>GetInfo();
           

        }

        private void GetInfo() {

            MessageBox.Show("i");
            MessageBox.Show("love");
            MessageBox.Show("TAGAYTAY!!!");

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
