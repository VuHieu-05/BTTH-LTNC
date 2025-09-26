namespace bai3
{
    partial class Frmcombobox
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
            this.gronhapso = new System.Windows.Forms.GroupBox();
            this.texnhapso = new System.Windows.Forms.TextBox();
            this.comnhapso = new System.Windows.Forms.ComboBox();
            this.grouocso = new System.Windows.Forms.GroupBox();
            this.buttong = new System.Windows.Forms.Button();
            this.butsolgchan = new System.Windows.Forms.Button();
            this.butsolgngto = new System.Windows.Forms.Button();
            this.butcapnhat = new System.Windows.Forms.Button();
            this.butthoat = new System.Windows.Forms.Button();
            this.lisketquacacuoc = new System.Windows.Forms.ListBox();
            this.gronhapso.SuspendLayout();
            this.grouocso.SuspendLayout();
            this.SuspendLayout();
            // 
            // gronhapso
            // 
            this.gronhapso.Controls.Add(this.butcapnhat);
            this.gronhapso.Controls.Add(this.comnhapso);
            this.gronhapso.Controls.Add(this.texnhapso);
            this.gronhapso.Location = new System.Drawing.Point(39, 55);
            this.gronhapso.Name = "gronhapso";
            this.gronhapso.Size = new System.Drawing.Size(316, 144);
            this.gronhapso.TabIndex = 0;
            this.gronhapso.TabStop = false;
            this.gronhapso.Text = "Nhap so";
            this.gronhapso.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // texnhapso
            // 
            this.texnhapso.Location = new System.Drawing.Point(17, 45);
            this.texnhapso.Name = "texnhapso";
            this.texnhapso.Size = new System.Drawing.Size(175, 26);
            this.texnhapso.TabIndex = 2;
            this.texnhapso.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // comnhapso
            // 
            this.comnhapso.FormattingEnabled = true;
            this.comnhapso.Location = new System.Drawing.Point(17, 100);
            this.comnhapso.Name = "comnhapso";
            this.comnhapso.Size = new System.Drawing.Size(285, 28);
            this.comnhapso.TabIndex = 0;
            this.comnhapso.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // grouocso
            // 
            this.grouocso.Controls.Add(this.lisketquacacuoc);
            this.grouocso.Location = new System.Drawing.Point(422, 55);
            this.grouocso.Name = "grouocso";
            this.grouocso.Size = new System.Drawing.Size(316, 144);
            this.grouocso.TabIndex = 1;
            this.grouocso.TabStop = false;
            this.grouocso.Text = "Danh sach cac uoc so";
            // 
            // buttong
            // 
            this.buttong.Location = new System.Drawing.Point(422, 220);
            this.buttong.Name = "buttong";
            this.buttong.Size = new System.Drawing.Size(316, 41);
            this.buttong.TabIndex = 2;
            this.buttong.Text = "Tong cac uoc so";
            this.buttong.UseVisualStyleBackColor = true;
            this.buttong.Click += new System.EventHandler(this.buttong_Click);
            // 
            // butsolgchan
            // 
            this.butsolgchan.Location = new System.Drawing.Point(422, 283);
            this.butsolgchan.Name = "butsolgchan";
            this.butsolgchan.Size = new System.Drawing.Size(316, 41);
            this.butsolgchan.TabIndex = 3;
            this.butsolgchan.Text = "So luong cac uoc so chan";
            this.butsolgchan.UseVisualStyleBackColor = true;
            this.butsolgchan.Click += new System.EventHandler(this.butsolgchan_Click);
            // 
            // butsolgngto
            // 
            this.butsolgngto.Location = new System.Drawing.Point(422, 349);
            this.butsolgngto.Name = "butsolgngto";
            this.butsolgngto.Size = new System.Drawing.Size(316, 41);
            this.butsolgngto.TabIndex = 4;
            this.butsolgngto.Text = "So luong cac uoc so nguyen to";
            this.butsolgngto.UseVisualStyleBackColor = true;
            this.butsolgngto.Click += new System.EventHandler(this.butsolgngto_Click);
            // 
            // butcapnhat
            // 
            this.butcapnhat.Location = new System.Drawing.Point(198, 38);
            this.butcapnhat.Name = "butcapnhat";
            this.butcapnhat.Size = new System.Drawing.Size(104, 41);
            this.butcapnhat.TabIndex = 5;
            this.butcapnhat.Text = "Cap nhat";
            this.butcapnhat.UseVisualStyleBackColor = true;
            this.butcapnhat.Click += new System.EventHandler(this.button4_Click);
            // 
            // butthoat
            // 
            this.butthoat.Location = new System.Drawing.Point(237, 349);
            this.butthoat.Name = "butthoat";
            this.butthoat.Size = new System.Drawing.Size(104, 41);
            this.butthoat.TabIndex = 6;
            this.butthoat.Text = "Thoat";
            this.butthoat.UseVisualStyleBackColor = true;
            this.butthoat.Click += new System.EventHandler(this.butthoat_Click);
            // 
            // lisketquacacuoc
            // 
            this.lisketquacacuoc.FormattingEnabled = true;
            this.lisketquacacuoc.ItemHeight = 20;
            this.lisketquacacuoc.Location = new System.Drawing.Point(19, 25);
            this.lisketquacacuoc.Name = "lisketquacacuoc";
            this.lisketquacacuoc.Size = new System.Drawing.Size(274, 104);
            this.lisketquacacuoc.TabIndex = 7;
            this.lisketquacacuoc.SelectedIndexChanged += new System.EventHandler(this.lisketquacacuoc_SelectedIndexChanged);
            // 
            // Frmcombobox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.butthoat);
            this.Controls.Add(this.butsolgngto);
            this.Controls.Add(this.butsolgchan);
            this.Controls.Add(this.buttong);
            this.Controls.Add(this.grouocso);
            this.Controls.Add(this.gronhapso);
            this.Name = "Frmcombobox";
            this.Text = "Combobox";
            this.gronhapso.ResumeLayout(false);
            this.gronhapso.PerformLayout();
            this.grouocso.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gronhapso;
        private System.Windows.Forms.ComboBox comnhapso;
        private System.Windows.Forms.GroupBox grouocso;
        private System.Windows.Forms.TextBox texnhapso;
        private System.Windows.Forms.Button butcapnhat;
        private System.Windows.Forms.Button buttong;
        private System.Windows.Forms.Button butsolgchan;
        private System.Windows.Forms.Button butsolgngto;
        private System.Windows.Forms.Button butthoat;
        private System.Windows.Forms.ListBox lisketquacacuoc;
    }
}

