using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai1
{
    public partial class formlogin : Form
    {
        private string correctusername = "VuHieu";
        private string correctpassword = "12345̉̃́6789";
        public formlogin()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void butlogin_Click(object sender, EventArgs e)
        {
            string thongbao;
            thongbao = "Ten dang nhap la: ";
            thongbao += texusername.Text;
            thongbao += "\nMat khau la: ";
            thongbao += texpassword.Text;
            if (texusername.Text == correctusername && texpassword.Text == correctpassword)
            {
                thongbao += "\nBan da dang nhap thanh cong";
                if (this.chememori.Checked == true)
                {
                    thongbao += "\nBan da nghi nho mat khau";
                }
                MessageBox.Show(thongbao, "Thong bao", MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Information);
            }
            else
            {
                thongbao += "\nBan da dang nhap that bai";
                MessageBox.Show(thongbao, "Thong bao", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            }
        }

        private void butdete_Click(object sender, EventArgs e)
        {
            this.texusername.Clear();
            this.texpassword.Clear();
            this.texusername.Focus();
        }

        private void butstop_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
