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
    public partial class rezervasyonlarim : Form
    {
        public rezervasyonlarim()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            kullanici k = new kullanici();
            k.Show();
            this.Hide();
        }
    }
}
