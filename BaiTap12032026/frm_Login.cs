using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BaiTap12032026
{
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtAccount.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!");
                return;
            }

            using (var db = new QLSinhVienEntities()) 
            {
                
                var account = db.tbl_Account.SingleOrDefault(u => u.TenDangNhap == user && u.MatKhau == pass);

                if (account != null)
                {
                    MessageBox.Show("Đăng nhập thành công! Quyền của bạn là: " + account.Quyen);

                    this.Hide();

                    if (account.Quyen == "Admin_QLSV")
                    {
                        frm_QLSV frm = new frm_QLSV();
                        frm.ShowDialog();
                    }
                    else if (account.Quyen == "Admin_QLLH")
                    {
                        frm_QLLH frm = new frm_QLLH();
                        frm.ShowDialog();
                    }
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!");
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void txtAccount_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAccount.Clear();
            txtPassword.Clear();
            txtAccount.Focus();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
