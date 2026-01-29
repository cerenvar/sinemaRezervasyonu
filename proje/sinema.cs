using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proje
{
    public partial class sinema : Form
    {
        public sinema()
        {
            InitializeComponent();
        }

        public sinema(string film, string salon, string seans)
        {
            InitializeComponent();

            label1.Text = film;
            label2.Text = salon;
            label3.Text = seans;
        }

        private void button31_Click(object sender, EventArgs e)
        {
            kullanici k = new kullanici();
            k.Show();
            this.Hide();
        }
    }
}
