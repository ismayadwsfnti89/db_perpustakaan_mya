namespace db_perpustakaan_mya
{
    partial class MenuUtama
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuUtama));
            menustripdata = new MenuStrip();
            masterToolStripMenuItem = new ToolStripMenuItem();
            dataBukuToolStripMenuItem = new ToolStripMenuItem();
            dataAnggotaToolStripMenuItem = new ToolStripMenuItem();
            transaksiToolStripMenuItem = new ToolStripMenuItem();
            peminjamanToolStripMenuItem = new ToolStripMenuItem();
            pengembalianToolStripMenuItem = new ToolStripMenuItem();
            laporanToolStripMenuItem = new ToolStripMenuItem();
            peminjamanToolStripMenuItem1 = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            menustripdata.SuspendLayout();
            SuspendLayout();
            // 
            // menustripdata
            // 
            menustripdata.Items.AddRange(new ToolStripItem[] { masterToolStripMenuItem, transaksiToolStripMenuItem, laporanToolStripMenuItem, logoutToolStripMenuItem });
            menustripdata.Location = new Point(0, 0);
            menustripdata.Name = "menustripdata";
            menustripdata.Size = new Size(1029, 24);
            menustripdata.TabIndex = 0;
            // 
            // masterToolStripMenuItem
            // 
            masterToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dataBukuToolStripMenuItem, dataAnggotaToolStripMenuItem });
            masterToolStripMenuItem.Name = "masterToolStripMenuItem";
            masterToolStripMenuItem.Size = new Size(55, 20);
            masterToolStripMenuItem.Text = "Master";
            // 
            // dataBukuToolStripMenuItem
            // 
            dataBukuToolStripMenuItem.Name = "dataBukuToolStripMenuItem";
            dataBukuToolStripMenuItem.Size = new Size(147, 22);
            dataBukuToolStripMenuItem.Text = "Data buku";
            dataBukuToolStripMenuItem.Click += dataBukuToolStripMenuItem_Click;
            // 
            // dataAnggotaToolStripMenuItem
            // 
            dataAnggotaToolStripMenuItem.Name = "dataAnggotaToolStripMenuItem";
            dataAnggotaToolStripMenuItem.Size = new Size(147, 22);
            dataAnggotaToolStripMenuItem.Text = "Data Anggota";
            // 
            // transaksiToolStripMenuItem
            // 
            transaksiToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { peminjamanToolStripMenuItem, pengembalianToolStripMenuItem });
            transaksiToolStripMenuItem.Name = "transaksiToolStripMenuItem";
            transaksiToolStripMenuItem.Size = new Size(66, 20);
            transaksiToolStripMenuItem.Text = "Transaksi";
            // 
            // peminjamanToolStripMenuItem
            // 
            peminjamanToolStripMenuItem.Name = "peminjamanToolStripMenuItem";
            peminjamanToolStripMenuItem.Size = new Size(150, 22);
            peminjamanToolStripMenuItem.Text = "Peminjaman";
            // 
            // pengembalianToolStripMenuItem
            // 
            pengembalianToolStripMenuItem.Name = "pengembalianToolStripMenuItem";
            pengembalianToolStripMenuItem.Size = new Size(150, 22);
            pengembalianToolStripMenuItem.Text = "Pengembalian";
            // 
            // laporanToolStripMenuItem
            // 
            laporanToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { peminjamanToolStripMenuItem1 });
            laporanToolStripMenuItem.Name = "laporanToolStripMenuItem";
            laporanToolStripMenuItem.Size = new Size(62, 20);
            laporanToolStripMenuItem.Text = "Laporan";
            // 
            // peminjamanToolStripMenuItem1
            // 
            peminjamanToolStripMenuItem1.Name = "peminjamanToolStripMenuItem1";
            peminjamanToolStripMenuItem1.Size = new Size(141, 22);
            peminjamanToolStripMenuItem1.Text = "Peminjaman";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(57, 20);
            logoutToolStripMenuItem.Text = "Logout";
            logoutToolStripMenuItem.Click += logoutToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 81);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(846, 92);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 2;
            label2.Text = "label2";
            // 
            // MenuUtama
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1029, 726);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menustripdata);
            MainMenuStrip = menustripdata;
            Name = "MenuUtama";
            Text = "MenuUtama";
            Load += MenuUtama_Load;
            menustripdata.ResumeLayout(false);
            menustripdata.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menustripdata;
        private ToolStripMenuItem masterToolStripMenuItem;
        private ToolStripMenuItem transaksiToolStripMenuItem;
        private ToolStripMenuItem laporanToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private ToolStripMenuItem dataBukuToolStripMenuItem;
        private ToolStripMenuItem dataAnggotaToolStripMenuItem;
        private ToolStripMenuItem peminjamanToolStripMenuItem;
        private ToolStripMenuItem pengembalianToolStripMenuItem;
        private ToolStripMenuItem peminjamanToolStripMenuItem1;
        private Label label1;
        private Label label2;
    }
}