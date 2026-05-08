using Microsoft.Data.SqlClient;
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
    public partial class Buku : Form
    {
        string pathCover = "";
        int idBuku;
        public Buku()
        {
            InitializeComponent();
        }

        private void Buku_Load(object sender, EventArgs e)
        {
            Tampildata();
            tbidbuku.ReadOnly = true;
        }
        private void Tampildata()
        {
            using (SqlConnection conn = koneksi.GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM buku ORDER BY judul ASC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewbook.DataSource = dt;


            }
        }
        private void btnsimpan_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = koneksi.GetConnection())
            {
                try
                {
                    if (pathCover == "")
                    {
                        MessageBox.Show("Silahkan upload gambar!");
                        return;
                    }
                    conn.Open();
                    string query = "INSERT INTO buku VALUES (@judul, @penulis," + "@penerbit, @tahun_terbit, @stok, @cover)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@judul", tbjdul.Text);
                    cmd.Parameters.AddWithValue("@kode_buku", tbidbuku.Text);
                    cmd.Parameters.AddWithValue("@penulis", tbpenulis.Text);
                    cmd.Parameters.AddWithValue("@penerbit", tbpenerbit.Text);
                    cmd.Parameters.AddWithValue("@tahun_terbit", tbthunterbit.Text);
                    cmd.Parameters.AddWithValue("@stok", tbstok.Text);
                    cmd.Parameters.AddWithValue("@cover", pathCover);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil disimpan!");
                    Tampildata();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan sistem: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnupload_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "image Files|*.jpg;*.png;*.jpeg";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pathCover = openFileDialog1.FileName;
                pic.Image = Image.FromFile(pathCover);
            }
        }

        private void dataGridViewbook_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idBuku = Convert.ToInt32(dataGridViewbook.Rows[e.RowIndex].Cells[0].Value);
                tbidbuku.Text = idBuku.ToString();
                tbjdul.Text = dataGridViewbook.Rows[e.RowIndex].Cells[2].Value.ToString();
                tbpenulis.Text = dataGridViewbook.Rows[e.RowIndex].Cells[3].Value.ToString();
                tbpenerbit.Text = dataGridViewbook.Rows[e.RowIndex].Cells[4].Value.ToString();
                tbthunterbit.Text = dataGridViewbook.Rows[e.RowIndex].Cells[5].Value.ToString();

                pathCover = dataGridViewbook.Rows[e.RowIndex].Cells[6].Value.ToString();
                if (System.IO.File.Exists(pathCover))
                {
                    pic.Image = Image.FromFile(pathCover);
                }

            }
        }

        private void btnhps_Click(object sender, EventArgs e)
        {
            if (dataGridViewbook == null || dataGridViewbook.CurrentRow.Index < 0)
            {
                MessageBox.Show("Silahkan pilih di data tabel yang ingin dihapus!",
                    "Peingatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show($"Apakah andaa yakin ingin menghapus data ini?",
                "Konfirmasi hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection())
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM buku WHERE id_buku = @id_buku", conn);
                        cmd.Parameters.AddWithValue("@id_buku", tbidbuku.Text);

                        int hasil = cmd.ExecuteNonQuery();

                        if (hasil > 0)
                        {
                            MessageBox.Show("Data berhasil dihapus dari database.", "Sukses", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            Tampildata();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menghapus data. \nDetail: " + ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnbtl_Click(object sender, EventArgs e)
        {
            tbidbuku.Clear();
            tbjdul.Clear();
            tbpenerbit.Clear();
            tbpenulis.Clear();
            tbstok.Clear();
        }
    }
}
