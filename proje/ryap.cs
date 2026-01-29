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
    public partial class ryap : Form
    {
        public ryap()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            kullanici k = new kullanici();
            k.Show();
            this.Close();
        }

        private void ryap_Load(object sender, EventArgs e)
        {
            comboBoxFilmAdi.Items.Add("Uykucu");
            comboBoxFilmAdi.Items.Add("Yıldızlar Arası");
            comboBoxFilmAdi.Items.Add("Açlık Oyunları");
            comboBoxFilmAdi.Items.Add("Buz Devri");
            comboBoxSalon.Items.Add("Salon 1");
            comboBoxSalon.Items.Add("Salon 2");
            comboBoxSalon.Items.Add("Salon 3");
            comboBoxSalon.Items.Add("Salon 4");
            comboBoxSeans.Items.Add("11.00");
            comboBoxSeans.Items.Add("15.00");
            comboBoxSeans.Items.Add("18.30");
            comboBoxSeans.Items.Add("22.00");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxFilmAdi.SelectedItem == null ||
         comboBoxSalon.SelectedItem == null ||
         comboBoxSeans.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları seçiniz");
                return;
            }

            sinema s = new sinema(
                comboBoxFilmAdi.SelectedItem.ToString(),
                comboBoxSalon.SelectedItem.ToString(),
                comboBoxSeans.SelectedItem.ToString()
            );

            s.Show();
            this.Hide();
        }
    }
}
