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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtKullaniciAdi.Text == "admin")
            {
                if (txtSifre.Text=="admin")
                {
                    admin a = new admin();
                    a.Show();
                    this.Hide();
                }
            }

            if (txtKullaniciAdi.Text=="ceren")
            {
                if(txtSifre.Text=="11")
                {
                    kullanici k = new kullanici();
                    k.label1.Text = "Hoşgeldiniz ceren";
                    k.Show();
                    this.Hide();
                }
            }

            else
            {
                MessageBox.Show("Yanlış Giriş", "HATA", MessageBoxButtons.OK);
            }
        }

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            kayıt kayıt = new kayıt();
            kayıt.Show();
            this.Hide();
        }
    } 
}
