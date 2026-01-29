using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace proje
{
    public partial class rezervasyonlar : Form
    {
        public rezervasyonlar()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void rezervasyonlar_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Salon 1");
            comboBox1.Items.Add("Salon 2");
            comboBox1.Items.Add("Salon 3");
            comboBox1.Items.Add("Salon 4");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            admin admin = new admin();
            admin.Show();
            this.Hide();
        }
    }
}
