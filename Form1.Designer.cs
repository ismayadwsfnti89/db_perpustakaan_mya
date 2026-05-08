namespace db_perpustakaan_mya
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            btncancel = new Button();
            btnlogin = new Button();
            label1 = new Label();
            tbpass = new TextBox();
            tbuser = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSlateGray;
            panel1.BackgroundImageLayout = ImageLayout.Center;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btncancel);
            panel1.Controls.Add(btnlogin);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(tbpass);
            panel1.Controls.Add(tbuser);
            panel1.Cursor = Cursors.SizeNWSE;
            panel1.Location = new Point(307, 132);
            panel1.Name = "panel1";
            panel1.Size = new Size(482, 314);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(56, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(58, 44);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(56, 186);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 146);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 5;
            label2.Text = "Username";
            // 
            // btncancel
            // 
            btncancel.BackColor = Color.IndianRed;
            btncancel.Location = new Point(239, 236);
            btncancel.Name = "btncancel";
            btncancel.Size = new Size(75, 23);
            btncancel.TabIndex = 4;
            btncancel.Text = "CANCEL";
            btncancel.UseVisualStyleBackColor = false;
            btncancel.Click += btncancel_Click;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.DodgerBlue;
            btnlogin.Location = new Point(148, 236);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(75, 23);
            btnlogin.TabIndex = 3;
            btnlogin.Text = "LOGIN";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(106, 66);
            label1.Name = "label1";
            label1.Size = new Size(358, 47);
            label1.TabIndex = 2;
            label1.Text = "PERPUSTAKAAN MYAPP";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tbpass
            // 
            tbpass.BackColor = SystemColors.InactiveCaption;
            tbpass.CausesValidation = false;
            tbpass.Location = new Point(148, 183);
            tbpass.Name = "tbpass";
            tbpass.PasswordChar = '*';
            tbpass.Size = new Size(192, 23);
            tbpass.TabIndex = 1;
            tbpass.UseSystemPasswordChar = true;
            // 
            // tbuser
            // 
            tbuser.BackColor = SystemColors.InactiveCaption;
            tbuser.Location = new Point(148, 143);
            tbuser.Name = "tbuser";
            tbuser.Size = new Size(192, 23);
            tbuser.TabIndex = 0;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1174, 624);
            Controls.Add(panel1);
            Cursor = Cursors.Cross;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormLogin";
            Text = "Form Login";
            Load += FormLogin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox tbpass;
        private TextBox tbuser;
        private Button btncancel;
        private Button btnlogin;
        private Label label3;
        private Label label2;
        private PictureBox pictureBox1;
    }
}
