namespace bai1
{
    partial class formlogin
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
            this.texusername = new System.Windows.Forms.TextBox();
            this.labusername = new System.Windows.Forms.Label();
            this.labpassword = new System.Windows.Forms.Label();
            this.texpassword = new System.Windows.Forms.TextBox();
            this.chememori = new System.Windows.Forms.CheckBox();
            this.butlogin = new System.Windows.Forms.Button();
            this.butdete = new System.Windows.Forms.Button();
            this.butstop = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // texusername
            // 
            this.texusername.Location = new System.Drawing.Point(280, 65);
            this.texusername.Name = "texusername";
            this.texusername.Size = new System.Drawing.Size(422, 28);
            this.texusername.TabIndex = 0;
            this.texusername.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // labusername
            // 
            this.labusername.AutoSize = true;
            this.labusername.Location = new System.Drawing.Point(139, 71);
            this.labusername.Name = "labusername";
            this.labusername.Size = new System.Drawing.Size(82, 20);
            this.labusername.TabIndex = 1;
            this.labusername.Text = "Username";
            // 
            // labpassword
            // 
            this.labpassword.AutoSize = true;
            this.labpassword.Location = new System.Drawing.Point(139, 129);
            this.labpassword.Name = "labpassword";
            this.labpassword.Size = new System.Drawing.Size(79, 20);
            this.labpassword.TabIndex = 3;
            this.labpassword.Text = "Password";
            // 
            // texpassword
            // 
            this.texpassword.Location = new System.Drawing.Point(280, 121);
            this.texpassword.Name = "texpassword";
            this.texpassword.Size = new System.Drawing.Size(422, 28);
            this.texpassword.TabIndex = 2;
            // 
            // chememori
            // 
            this.chememori.AutoSize = true;
            this.chememori.Location = new System.Drawing.Point(143, 201);
            this.chememori.Name = "chememori";
            this.chememori.Size = new System.Drawing.Size(93, 24);
            this.chememori.TabIndex = 4;
            this.chememori.Text = "Ghi nho";
            this.chememori.UseVisualStyleBackColor = true;
            // 
            // butlogin
            // 
            this.butlogin.Location = new System.Drawing.Point(143, 274);
            this.butlogin.Name = "butlogin";
            this.butlogin.Size = new System.Drawing.Size(114, 39);
            this.butlogin.TabIndex = 5;
            this.butlogin.Text = "Dang nhap";
            this.butlogin.UseVisualStyleBackColor = true;
            this.butlogin.Click += new System.EventHandler(this.butlogin_Click);
            // 
            // butdete
            // 
            this.butdete.Location = new System.Drawing.Point(368, 274);
            this.butdete.Name = "butdete";
            this.butdete.Size = new System.Drawing.Size(114, 39);
            this.butdete.TabIndex = 6;
            this.butdete.Text = "Xoa";
            this.butdete.UseVisualStyleBackColor = true;
            this.butdete.Click += new System.EventHandler(this.butdete_Click);
            // 
            // butstop
            // 
            this.butstop.Location = new System.Drawing.Point(588, 274);
            this.butstop.Name = "butstop";
            this.butstop.Size = new System.Drawing.Size(114, 39);
            this.butstop.TabIndex = 7;
            this.butstop.Text = "Dung";
            this.butstop.UseVisualStyleBackColor = true;
            this.butstop.Click += new System.EventHandler(this.butstop_Click);
            // 
            // formlogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(889, 450);
            this.Controls.Add(this.butstop);
            this.Controls.Add(this.butdete);
            this.Controls.Add(this.butlogin);
            this.Controls.Add(this.chememori);
            this.Controls.Add(this.labpassword);
            this.Controls.Add(this.texpassword);
            this.Controls.Add(this.labusername);
            this.Controls.Add(this.texusername);
            this.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "formlogin";
            this.Text = "form Login";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox texusername;
        private System.Windows.Forms.Label labusername;
        private System.Windows.Forms.Label labpassword;
        private System.Windows.Forms.TextBox texpassword;
        private System.Windows.Forms.CheckBox chememori;
        private System.Windows.Forms.Button butlogin;
        private System.Windows.Forms.Button butdete;
        private System.Windows.Forms.Button butstop;
    }
}

