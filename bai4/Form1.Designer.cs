namespace bai4
{
    partial class frmpheptinh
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
            this.labso1 = new System.Windows.Forms.Label();
            this.labso2 = new System.Windows.Forms.Label();
            this.texso1 = new System.Windows.Forms.TextBox();
            this.texso2 = new System.Windows.Forms.TextBox();
            this.gropheptinh = new System.Windows.Forms.GroupBox();
            this.radcong = new System.Windows.Forms.RadioButton();
            this.radtru = new System.Windows.Forms.RadioButton();
            this.radnhan = new System.Windows.Forms.RadioButton();
            this.radchia = new System.Windows.Forms.RadioButton();
            this.texketqua = new System.Windows.Forms.TextBox();
            this.labketqua = new System.Windows.Forms.Label();
            this.gropheptinh.SuspendLayout();
            this.SuspendLayout();
            // 
            // labso1
            // 
            this.labso1.AutoSize = true;
            this.labso1.Location = new System.Drawing.Point(77, 56);
            this.labso1.Name = "labso1";
            this.labso1.Size = new System.Drawing.Size(57, 25);
            this.labso1.TabIndex = 0;
            this.labso1.Text = "So 1";
            // 
            // labso2
            // 
            this.labso2.AutoSize = true;
            this.labso2.Location = new System.Drawing.Point(77, 106);
            this.labso2.Name = "labso2";
            this.labso2.Size = new System.Drawing.Size(57, 25);
            this.labso2.TabIndex = 1;
            this.labso2.Text = "So 2";
            // 
            // texso1
            // 
            this.texso1.Location = new System.Drawing.Point(151, 51);
            this.texso1.Name = "texso1";
            this.texso1.Size = new System.Drawing.Size(625, 30);
            this.texso1.TabIndex = 2;
            this.texso1.TextChanged += new System.EventHandler(this.texso1_TextChanged);
            // 
            // texso2
            // 
            this.texso2.Location = new System.Drawing.Point(151, 101);
            this.texso2.Name = "texso2";
            this.texso2.Size = new System.Drawing.Size(625, 30);
            this.texso2.TabIndex = 3;
            this.texso2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // gropheptinh
            // 
            this.gropheptinh.Controls.Add(this.radchia);
            this.gropheptinh.Controls.Add(this.radnhan);
            this.gropheptinh.Controls.Add(this.radtru);
            this.gropheptinh.Controls.Add(this.radcong);
            this.gropheptinh.Location = new System.Drawing.Point(82, 175);
            this.gropheptinh.Name = "gropheptinh";
            this.gropheptinh.Size = new System.Drawing.Size(694, 134);
            this.gropheptinh.TabIndex = 4;
            this.gropheptinh.TabStop = false;
            this.gropheptinh.Text = "Phep tinh";
            // 
            // radcong
            // 
            this.radcong.AutoSize = true;
            this.radcong.Location = new System.Drawing.Point(33, 50);
            this.radcong.Name = "radcong";
            this.radcong.Size = new System.Drawing.Size(89, 29);
            this.radcong.TabIndex = 0;
            this.radcong.TabStop = true;
            this.radcong.Text = "Cong";
            this.radcong.UseVisualStyleBackColor = true;
            this.radcong.CheckedChanged += new System.EventHandler(this.radcong_CheckedChanged);
            // 
            // radtru
            // 
            this.radtru.AutoSize = true;
            this.radtru.Location = new System.Drawing.Point(225, 50);
            this.radtru.Name = "radtru";
            this.radtru.Size = new System.Drawing.Size(70, 29);
            this.radtru.TabIndex = 1;
            this.radtru.TabStop = true;
            this.radtru.Text = "Tru";
            this.radtru.UseVisualStyleBackColor = true;
            this.radtru.CheckedChanged += new System.EventHandler(this.radtru_CheckedChanged);
            // 
            // radnhan
            // 
            this.radnhan.AutoSize = true;
            this.radnhan.Location = new System.Drawing.Point(404, 50);
            this.radnhan.Name = "radnhan";
            this.radnhan.Size = new System.Drawing.Size(88, 29);
            this.radnhan.TabIndex = 2;
            this.radnhan.TabStop = true;
            this.radnhan.Text = "Nhan";
            this.radnhan.UseVisualStyleBackColor = true;
            this.radnhan.CheckedChanged += new System.EventHandler(this.radnhan_CheckedChanged);
            // 
            // radchia
            // 
            this.radchia.AutoSize = true;
            this.radchia.Location = new System.Drawing.Point(577, 50);
            this.radchia.Name = "radchia";
            this.radchia.Size = new System.Drawing.Size(82, 29);
            this.radchia.TabIndex = 3;
            this.radchia.TabStop = true;
            this.radchia.Text = "Chia";
            this.radchia.UseVisualStyleBackColor = true;
            this.radchia.CheckedChanged += new System.EventHandler(this.radchia_CheckedChanged);
            // 
            // texketqua
            // 
            this.texketqua.Location = new System.Drawing.Point(170, 367);
            this.texketqua.Name = "texketqua";
            this.texketqua.Size = new System.Drawing.Size(606, 30);
            this.texketqua.TabIndex = 6;
            this.texketqua.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // labketqua
            // 
            this.labketqua.AutoSize = true;
            this.labketqua.Location = new System.Drawing.Point(77, 370);
            this.labketqua.Name = "labketqua";
            this.labketqua.Size = new System.Drawing.Size(87, 25);
            this.labketqua.TabIndex = 5;
            this.labketqua.Text = "Ket qua";
            this.labketqua.Click += new System.EventHandler(this.label1_Click);
            // 
            // frmpheptinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1156, 562);
            this.Controls.Add(this.texketqua);
            this.Controls.Add(this.labketqua);
            this.Controls.Add(this.gropheptinh);
            this.Controls.Add(this.texso2);
            this.Controls.Add(this.texso1);
            this.Controls.Add(this.labso2);
            this.Controls.Add(this.labso1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmpheptinh";
            this.Text = "Phep tinh";
            this.Load += new System.EventHandler(this.frmpheptinh_Load);
            this.gropheptinh.ResumeLayout(false);
            this.gropheptinh.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labso1;
        private System.Windows.Forms.Label labso2;
        private System.Windows.Forms.TextBox texso1;
        private System.Windows.Forms.TextBox texso2;
        private System.Windows.Forms.GroupBox gropheptinh;
        private System.Windows.Forms.RadioButton radnhan;
        private System.Windows.Forms.RadioButton radtru;
        private System.Windows.Forms.RadioButton radcong;
        private System.Windows.Forms.RadioButton radchia;
        private System.Windows.Forms.TextBox texketqua;
        private System.Windows.Forms.Label labketqua;
    }
}

