using System;
using System.Windows.Forms;

namespace bai3
{
    public partial class Frmcombobox : Form
    {
        public Frmcombobox()
        {
            InitializeComponent();
            texnhapso.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Kiểm tra số nguyên dương
            if (!int.TryParse(texnhapso.Text.Trim(), out int so) || so <= 0)
            {
                MessageBox.Show("Vui lòng nhập một số nguyên dương hợp lệ.",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                texnhapso.Clear();
                texnhapso.Focus();
                return;
            }

            // Thêm vào ComboBox nếu chưa có
            if (!comnhapso.Items.Contains(so))
                comnhapso.Items.Add(so);

            texnhapso.Clear();
            texnhapso.Focus();
        }

        // Khi chọn số trong ComboBox -> liệt kê ước số
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            lisketquacacuoc.Items.Clear();
            if (comnhapso.SelectedItem == null) return;

            int so = Convert.ToInt32(comnhapso.SelectedItem);
            for (int i = 1; i <= so; i++)
            {
                if (so % i == 0)
                    lisketquacacuoc.Items.Add(i);
            }
        }

        private void buttong_Click(object sender, EventArgs e)
        {
            int tong = 0;
            for (int i = 0; i < lisketquacacuoc.Items.Count; i++)
            {
                tong += Convert.ToInt32(lisketquacacuoc.Items[i]);
            }
            MessageBox.Show("Tổng các ước số là: " + tong);
        }

        private void butsolgchan_Click(object sender, EventArgs e)
        {
            int dem = 0;
            for (int i = 0; i < lisketquacacuoc.Items.Count; i++)
            {
                int u = Convert.ToInt32(lisketquacacuoc.Items[i]);
                if (u % 2 == 0) dem++;
            }
            MessageBox.Show("Số lượng ước chẵn là: " + dem);
        }

        private void butsolgngto_Click(object sender, EventArgs e)
        {
            int dem = 0;
            for (int i = 0; i < lisketquacacuoc.Items.Count; i++)
            {
                int u = Convert.ToInt32(lisketquacacuoc.Items[i]);
                if (u < 2) continue;

                bool isPrime = true;
                for (int j = 2; j <= Math.Sqrt(u); j++)
                {
                    if (u % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime) dem++;
            }
            MessageBox.Show("Số lượng ước nguyên tố là: " + dem);
        }

        private void butthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Các handler không dùng có thể bỏ trống hoặc xóa
        private void groupBox1_Enter(object sender, EventArgs e) {
        }
        private void textBox1_TextChanged(object sender, EventArgs e) {
        }
        private void lisketquacacuoc_SelectedIndexChanged(object sender, EventArgs e) {
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) {
        }
    }
}
