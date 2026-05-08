using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
//
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace db_perpustakaan_mya
{
    public partial class FormLogin : Form
    {

        public FormLogin()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            tbuser.Clear();
            tbpass.Clear();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = koneksi.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM petugas WHERE username=@username AND password=@password";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", tbuser.Text);
                    cmd.Parameters.AddWithValue("@password", tbpass.Text);
                    SqlDataReader rd = cmd.ExecuteReader();

                    if (rd.Read())
                    {
                        MessageBox.Show("Login Berhasil!");
                        Session.Username = rd["nama_petugas"].ToString();

                        MenuUtama menu = new MenuUtama();
                        menu.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah!");
                    }

                    rd.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
