using System;
using System.Windows.Forms;

namespace bai2
{
    public partial class Frmchangetext : Form
    {
        public Frmchangetext()
        {
            InitializeComponent();
        }

        private void Frmchangetext_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void butketqua_Click(object sender, EventArgs e)
        {
            string hoten = this.texhoten.Text.Trim();
            if (this.radthuong.Checked == true)
            {
                texketqua.Text = hoten.ToLower();
            }
            if (this.radhoa.Checked == true)
            {
                texketqua.Text = hoten.ToUpper();
            }

        }

        private void texhoten_TextChanged(object sender, EventArgs e)
        {
            string hoten = this.texhoten.Text.Trim();
        }

        private void butxoa_Click(object sender, EventArgs e)
        {
            this.texhoten.Clear();
            this.texketqua.Clear();
            this.texhoten.Focus();
        }
    }
}
