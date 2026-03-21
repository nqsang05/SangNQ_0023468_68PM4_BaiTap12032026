using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BaiTap12032026
{
    public partial class frm_QLLH : Form
    {
        tbl_lop model = new tbl_lop();
        public frm_QLLH()
        {
            InitializeComponent();
        }

        private void QLLH_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtMaLop_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenLop_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                model.ClassId = txtMaLop.Text.Trim();
                model.TenLop = txtTenLop.Text.Trim();
                model.Khoa = cmbKhoa.Text.Trim();

                db.tbl_lop.Add(model);
                db.SaveChanges();
            }
            Clear();
            LoadData();
            MessageBox.Show("Thêm Thành Công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                var sv = db.tbl_lop.Where(x => x.ClassId == model.ClassId).FirstOrDefault();
                if (sv != null)
                {
                    sv.ClassId = txtMaLop.Text.Trim();
                    sv.TenLop = txtTenLop.Text.Trim();
                    sv.Khoa = cmbKhoa.Text.Trim();

                    db.Entry(sv).State = EntityState.Modified;
                    db.SaveChanges();

                    Clear();
                    LoadData();
                    MessageBox.Show("Sửa Thành Công!");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa lớp học này?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (QLSinhVienEntities db = new QLSinhVienEntities())
                {
                    var entry = db.Entry(model);
                    if (entry.State == EntityState.Detached)
                    {
                        db.tbl_lop.Attach(model);
                    }
                    db.tbl_lop.Remove(model);
                    db.SaveChanges();

                    LoadData();
                    Clear();
                    MessageBox.Show("Xóa Thành Công!");
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            using (var db = new QLSinhVienEntities())
            {
                var ketQua = db.tbl_lop.Where(s =>
                                s.ClassId.Contains(keyword)
                             ).ToList();
                dataGridView1.DataSource = ketQua;
            }
        }
        void LoadData()
        {
            dataGridView1.AutoGenerateColumns = false;
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                dataGridView1.DataSource = db.tbl_lop.ToList();
            }
        }
        void Clear()
        {
            txtMaLop.Text = txtTenLop.Text = txtTimKiem.Text = "";
            cmbKhoa.SelectedIndex = -1;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;

            model = new tbl_lop();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index != -1)
            {

                string selectedClassId = dataGridView1.CurrentRow.Cells["dgClassId"].Value.ToString();

                using (QLSinhVienEntities db = new QLSinhVienEntities())
                {

                    model = db.tbl_lop.Where(x => x.ClassId == selectedClassId).FirstOrDefault();

                    if (model != null)
                    {
                        txtMaLop.Text = model.ClassId;
                        txtTenLop.Text = model.TenLop;
                        cmbKhoa.Text = model.Khoa;
                    }
                }

                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }
    }
}
