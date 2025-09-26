using System;
using System.Windows.Forms;

namespace bai4
{
    public partial class frmpheptinh : Form
    {
        public frmpheptinh()
        {
            InitializeComponent();
            texso1.Focus();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void radtru_CheckedChanged(object sender, EventArgs e)
        {
            if (!radtru.Checked) return;   

            if (!int.TryParse(texso1.Text, out int so1) || !int.TryParse(texso2.Text, out int so2))
            {
                MessageBox.Show("Vui lòng nhập số nguyên cho cả hai ô", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            texketqua.Text = (so1 - so2).ToString();
        }

        private void frmpheptinh_Load(object sender, EventArgs e)
        {

        }

        private void radcong_CheckedChanged(object sender, EventArgs e)
        {
            if (!radcong.Checked) return;

            if (!int.TryParse(texso1.Text, out int so1) || !int.TryParse(texso2.Text, out int so2))
            {
                MessageBox.Show("Vui lòng nhập số nguyên cho cả hai ô", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            texketqua.Text = (so1 + so2).ToString();
        }

        private void radnhan_CheckedChanged(object sender, EventArgs e)
        {
            if (!radnhan.Checked) return;

            if (!int.TryParse(texso1.Text, out int so1) || !int.TryParse(texso2.Text, out int so2))
            {
                MessageBox.Show("Vui lòng nhập số nguyên cho cả hai ô", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            texketqua.Text = (so1 * so2).ToString();
        }

        private void radchia_CheckedChanged(object sender, EventArgs e)
        {
            if (!radchia.Checked) return;

            if (!int.TryParse(texso1.Text, out int so1) || !int.TryParse(texso2.Text, out int so2))
            {
                MessageBox.Show("Vui lòng nhập số nguyên cho cả hai ô", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (so2 == 0)
            {
                MessageBox.Show("Mẫu số phải khác 0", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                texso2.Focus();
                return;
            }
            texketqua.Text = (so1 / so2).ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void texso1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
