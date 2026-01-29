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
    public partial class kayıt : Form
    {
        public kayıt()
        {
            InitializeComponent();
        }

        private void kayıt_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            kullanici kullanici = new kullanici();
            kullanici.label1.Text = "Hoşgeldin" + txtKullanici.Text;
            kullanici.Show();
            this.Hide();
        }
    }
}
