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
    public partial class FilmEkle : Form
    {
        public FilmEkle()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(txtFilmAdi.Text);
            txtFilmAdi.Text = "";
            txtKonu.Text = "";
            txtOyuncular.Text = "";
            txtYonetmen.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button34_Click(object sender, EventArgs e)
        {
            admin admin = new admin();
            admin.Hide();
            this.Hide();
        }
    }
}
