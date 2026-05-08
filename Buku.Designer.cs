namespace db_perpustakaan_mya
{
    partial class Buku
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            tbidbuku = new TextBox();
            tbjdul = new TextBox();
            tbpenulis = new TextBox();
            tbpenerbit = new TextBox();
            tbthunterbit = new TextBox();
            tbstok = new TextBox();
            tbcari = new TextBox();
            btncari = new Button();
            btnhps = new Button();
            btnedit = new Button();
            btnbtl = new Button();
            btnsimpan = new Button();
            btnupload = new Button();
            dataGridViewbook = new DataGridView();
            openFileDialog1 = new OpenFileDialog();
            pic = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewbook).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Baskerville Old Face", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(128, 25);
            label1.Name = "label1";
            label1.Size = new Size(500, 23);
            label1.TabIndex = 0;
            label1.Text = "WELCOME TO FORM BOOK MY_APP";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.UseMnemonic = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(45, 102);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 1;
            label2.Text = "Id Buku";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 139);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 2;
            label3.Text = "Judul";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 173);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Penulis";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 211);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 4;
            label5.Text = "Penerbit";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(45, 248);
            label6.Name = "label6";
            label6.Size = new Size(71, 15);
            label6.TabIndex = 5;
            label6.Text = "Tahun Terbit";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(45, 282);
            label7.Name = "label7";
            label7.Size = new Size(30, 15);
            label7.TabIndex = 6;
            label7.Text = "Stok";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(45, 319);
            label8.Name = "label8";
            label8.Size = new Size(38, 15);
            label8.TabIndex = 7;
            label8.Text = "Cover";
            // 
            // tbidbuku
            // 
            tbidbuku.Location = new Point(146, 99);
            tbidbuku.Name = "tbidbuku";
            tbidbuku.Size = new Size(100, 23);
            tbidbuku.TabIndex = 8;
            // 
            // tbjdul
            // 
            tbjdul.Location = new Point(146, 136);
            tbjdul.Name = "tbjdul";
            tbjdul.Size = new Size(100, 23);
            tbjdul.TabIndex = 9;
            // 
            // tbpenulis
            // 
            tbpenulis.Location = new Point(146, 170);
            tbpenulis.Name = "tbpenulis";
            tbpenulis.Size = new Size(100, 23);
            tbpenulis.TabIndex = 10;
            // 
            // tbpenerbit
            // 
            tbpenerbit.Location = new Point(146, 208);
            tbpenerbit.Name = "tbpenerbit";
            tbpenerbit.Size = new Size(100, 23);
            tbpenerbit.TabIndex = 11;
            // 
            // tbthunterbit
            // 
            tbthunterbit.Location = new Point(146, 245);
            tbthunterbit.Name = "tbthunterbit";
            tbthunterbit.Size = new Size(100, 23);
            tbthunterbit.TabIndex = 12;
            // 
            // tbstok
            // 
            tbstok.Location = new Point(146, 279);
            tbstok.Name = "tbstok";
            tbstok.Size = new Size(100, 23);
            tbstok.TabIndex = 13;
            // 
            // tbcari
            // 
            tbcari.Location = new Point(352, 107);
            tbcari.Name = "tbcari";
            tbcari.Size = new Size(196, 23);
            tbcari.TabIndex = 14;
            // 
            // btncari
            // 
            btncari.Location = new Point(566, 107);
            btncari.Name = "btncari";
            btncari.Size = new Size(103, 23);
            btncari.TabIndex = 15;
            btncari.Text = "Cari";
            btncari.UseVisualStyleBackColor = true;
            // 
            // btnhps
            // 
            btnhps.Location = new Point(629, 307);
            btnhps.Name = "btnhps";
            btnhps.Size = new Size(75, 23);
            btnhps.TabIndex = 16;
            btnhps.Text = "Hapus";
            btnhps.UseVisualStyleBackColor = true;
            btnhps.Click += btnhps_Click;
            // 
            // btnedit
            // 
            btnedit.Location = new Point(516, 307);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(75, 23);
            btnedit.TabIndex = 17;
            btnedit.Text = "Edit";
            btnedit.UseVisualStyleBackColor = true;
            // 
            // btnbtl
            // 
            btnbtl.Location = new Point(413, 307);
            btnbtl.Name = "btnbtl";
            btnbtl.Size = new Size(75, 23);
            btnbtl.TabIndex = 18;
            btnbtl.Text = "Batal";
            btnbtl.UseVisualStyleBackColor = true;
            btnbtl.Click += btnbtl_Click;
            // 
            // btnsimpan
            // 
            btnsimpan.Location = new Point(317, 307);
            btnsimpan.Name = "btnsimpan";
            btnsimpan.Size = new Size(75, 23);
            btnsimpan.TabIndex = 19;
            btnsimpan.Text = "Simpan";
            btnsimpan.UseVisualStyleBackColor = true;
            btnsimpan.Click += btnsimpan_Click;
            // 
            // btnupload
            // 
            btnupload.Location = new Point(98, 387);
            btnupload.Name = "btnupload";
            btnupload.Size = new Size(75, 23);
            btnupload.TabIndex = 20;
            btnupload.Text = "Upload";
            btnupload.UseVisualStyleBackColor = true;
            btnupload.Click += btnupload_Click;
            // 
            // dataGridViewbook
            // 
            dataGridViewbook.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewbook.Location = new Point(317, 136);
            dataGridViewbook.Name = "dataGridViewbook";
            dataGridViewbook.Size = new Size(387, 150);
            dataGridViewbook.TabIndex = 21;
            dataGridViewbook.CellContentClick += dataGridViewbook_CellContentClick;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pic
            // 
            pic.Location = new Point(146, 319);
            pic.Name = "pic";
            pic.Size = new Size(55, 50);
            pic.TabIndex = 22;
            pic.TabStop = false;
            // 
            // Buku
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pic);
            Controls.Add(dataGridViewbook);
            Controls.Add(btnupload);
            Controls.Add(btnsimpan);
            Controls.Add(btnbtl);
            Controls.Add(btnedit);
            Controls.Add(btnhps);
            Controls.Add(btncari);
            Controls.Add(tbcari);
            Controls.Add(tbstok);
            Controls.Add(tbthunterbit);
            Controls.Add(tbpenerbit);
            Controls.Add(tbpenulis);
            Controls.Add(tbjdul);
            Controls.Add(tbidbuku);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Buku";
            Text = "Buku";
            Load += Buku_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewbook).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox tbidbuku;
        private TextBox tbjdul;
        private TextBox tbpenulis;
        private TextBox tbpenerbit;
        private TextBox tbthunterbit;
        private TextBox tbstok;
        private TextBox tbcari;
        private Button btncari;
        private Button btnhps;
        private Button btnedit;
        private Button btnbtl;
        private Button btnsimpan;
        private Button btnupload;
        private DataGridView dataGridViewbook;
        private OpenFileDialog openFileDialog1;
        private PictureBox pic;
    }
}