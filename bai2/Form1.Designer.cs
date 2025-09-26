namespace bai2
{
    partial class Frmchangetext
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
            this.labnhapten = new System.Windows.Forms.Label();
            this.texhoten = new System.Windows.Forms.TextBox();
            this.butxoa = new System.Windows.Forms.Button();
            this.radthuong = new System.Windows.Forms.RadioButton();
            this.butketqua = new System.Windows.Forms.Button();
            this.texketqua = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupboxkieuchu = new System.Windows.Forms.GroupBox();
            this.radhoa = new System.Windows.Forms.RadioButton();
            this.groupboxkieuchu.SuspendLayout();
            this.SuspendLayout();
            // 
            // labnhapten
            // 
            this.labnhapten.AutoSize = true;
            this.labnhapten.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labnhapten.Location = new System.Drawing.Point(108, 50);
            this.labnhapten.Name = "labnhapten";
            this.labnhapten.Size = new System.Drawing.Size(163, 28);
            this.labnhapten.TabIndex = 0;
            this.labnhapten.Text = "Nhap ho va ten";
            // 
            // texhoten
            // 
            this.texhoten.Location = new System.Drawing.Point(291, 50);
            this.texhoten.Name = "texhoten";
            this.texhoten.Size = new System.Drawing.Size(387, 26);
            this.texhoten.TabIndex = 2;
            this.texhoten.TextChanged += new System.EventHandler(this.texhoten_TextChanged);
            // 
            // butxoa
            // 
            this.butxoa.Location = new System.Drawing.Point(578, 131);
            this.butxoa.Name = "butxoa";
            this.butxoa.Size = new System.Drawing.Size(100, 143);
            this.butxoa.TabIndex = 4;
            this.butxoa.Text = "Xoa";
            this.butxoa.UseVisualStyleBackColor = true;
            this.butxoa.Click += new System.EventHandler(this.butxoa_Click);
            // 
            // radthuong
            // 
            this.radthuong.AutoSize = true;
            this.radthuong.Location = new System.Drawing.Point(6, 43);
            this.radthuong.Name = "radthuong";
            this.radthuong.Size = new System.Drawing.Size(149, 24);
            this.radthuong.TabIndex = 5;
            this.radthuong.TabStop = true;
            this.radthuong.Text = "Kieu chu thuong";
            this.radthuong.UseVisualStyleBackColor = true;
            this.radthuong.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // butketqua
            // 
            this.butketqua.Location = new System.Drawing.Point(113, 311);
            this.butketqua.Name = "butketqua";
            this.butketqua.Size = new System.Drawing.Size(129, 33);
            this.butketqua.TabIndex = 7;
            this.butketqua.Text = "Ket qua";
            this.butketqua.UseVisualStyleBackColor = true;
            this.butketqua.Click += new System.EventHandler(this.butketqua_Click);
            // 
            // texketqua
            // 
            this.texketqua.Location = new System.Drawing.Point(291, 318);
            this.texketqua.Name = "texketqua";
            this.texketqua.Size = new System.Drawing.Size(387, 26);
            this.texketqua.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(663, 324);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 9;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupboxkieuchu
            // 
            this.groupboxkieuchu.Controls.Add(this.radhoa);
            this.groupboxkieuchu.Controls.Add(this.radthuong);
            this.groupboxkieuchu.Location = new System.Drawing.Point(121, 131);
            this.groupboxkieuchu.Name = "groupboxkieuchu";
            this.groupboxkieuchu.Size = new System.Drawing.Size(433, 143);
            this.groupboxkieuchu.TabIndex = 10;
            this.groupboxkieuchu.TabStop = false;
            this.groupboxkieuchu.Text = "Chon kieu chu";
            // 
            // radhoa
            // 
            this.radhoa.AutoSize = true;
            this.radhoa.Location = new System.Drawing.Point(6, 89);
            this.radhoa.Name = "radhoa";
            this.radhoa.Size = new System.Drawing.Size(131, 24);
            this.radhoa.TabIndex = 0;
            this.radhoa.TabStop = true;
            this.radhoa.Text = "KIEU IN HOA";
            this.radhoa.UseVisualStyleBackColor = true;
            this.radhoa.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // Frmchangetext
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(832, 450);
            this.Controls.Add(this.groupboxkieuchu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.texketqua);
            this.Controls.Add(this.butketqua);
            this.Controls.Add(this.butxoa);
            this.Controls.Add(this.texhoten);
            this.Controls.Add(this.labnhapten);
            this.Name = "Frmchangetext";
            this.ShowIcon = false;
            this.Text = "Change Text";
            this.Load += new System.EventHandler(this.Frmchangetext_Load);
            this.groupboxkieuchu.ResumeLayout(false);
            this.groupboxkieuchu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labnhapten;
        private System.Windows.Forms.TextBox texhoten;
        private System.Windows.Forms.Button butxoa;
        private System.Windows.Forms.RadioButton radthuong;
        private System.Windows.Forms.Button butketqua;
        private System.Windows.Forms.TextBox texketqua;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupboxkieuchu;
        private System.Windows.Forms.RadioButton radhoa;
    }
}

