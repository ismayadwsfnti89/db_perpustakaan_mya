using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace db_perpustakaan_mya
{
    public partial class MenuUtama : Form
    {
        public MenuUtama()
        {
            InitializeComponent();
        }

        private void MenuUtama_Load(object sender, EventArgs e)
        {
            if (Session.Username == null)
            {
                MessageBox.Show("Silahkan login terlebih dahulu!");

                FormLogin login = new FormLogin();
                login.Show();
                this.Close();
                return;

            }
            label2.Text = "Selamat datang, " + Session.Username;
        }

        private void dataBukuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Buku fbuku = new Buku();
            fbuku.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show("Yakin Keluar?", "Konfirmasi",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                Session.Username = null;
                this.Close();

                FormLogin login = new FormLogin();
                login.Show();
            }

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
