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

namespace BaiTap12032026
{
    public partial class frm_QLSV : Form
    {
        tbl_sinhvien model = new tbl_sinhvien();

        public frm_QLSV()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadComboBoxLop();
            Clear();
            this.ActiveControl = txtName;
            LoadData();
        }
        
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã Sinh Viên!");
                return;
            }

            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {

                string checkId = txtId.Text.Trim();
                if (db.tbl_sinhvien.Any(x => x.id == checkId))
                {
                    MessageBox.Show("Mã Sinh Viên này đã tồn tại!");
                    return;
                }

                if (cmbMaLop.SelectedValue != null)
                {
                    model.ClassId = cmbMaLop.SelectedValue.ToString();
                }
                else
                {
                    model.ClassId = "";
                }

                model.id = checkId;
                model.Name = txtName.Text.Trim();
                model.Male = cmbGioiTinh.Text.Trim();
                model.ClassId = cmbMaLop.Text.Trim();
                model.Date = dtpNgaySinh.Value;

                db.tbl_sinhvien.Add(model);
                db.SaveChanges();
            }
            Clear();
            LoadData();
            MessageBox.Show("Thêm Thành Công!");
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa sinh viên này?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (QLSinhVienEntities db = new QLSinhVienEntities())
                {
                    var entry = db.Entry(model);
                    if (entry.State == EntityState.Detached)
                    {
                        db.tbl_sinhvien.Attach(model);
                    }
                    db.tbl_sinhvien.Remove(model);
                    db.SaveChanges();

                    LoadData();
                    Clear();
                    MessageBox.Show("Xóa Thành Công!");
                }
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Index != -1)
            {
                
                string selectedId = dataGridView1.CurrentRow.Cells["dgID"].Value.ToString();

                using (QLSinhVienEntities db = new QLSinhVienEntities())
                {
                    
                    model = db.tbl_sinhvien.Where(x => x.id == selectedId).FirstOrDefault();

                    if (model != null)
                    {
                        txtId.Text = model.id;
                        txtName.Text = model.Name;
                        cmbGioiTinh.Text = model.Male;
                        cmbMaLop.Text = model.ClassId;

                        if (model.Date.HasValue)
                            dtpNgaySinh.Value = model.Date.Value;
                        else
                            dtpNgaySinh.Value = DateTime.Now;

                        if (model.ClassId != null)
                        {
                            cmbMaLop.SelectedValue = model.ClassId;
                        }
                    }
                }

                txtId.ReadOnly = true;
                btnSave.Enabled = false;
                btnSua.Enabled = true;
                btnDelete.Enabled = true;
            }
        }
        void LoadData()
        {
            dataGridView1.AutoGenerateColumns = false;
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                dataGridView1.DataSource = db.tbl_sinhvien.ToList();
            }
        }

        void Clear()
        {
            txtId.Text = txtName.Text = txtTimKiem.Text = "";
            cmbGioiTinh.SelectedIndex = -1;
            cmbMaLop.SelectedIndex = -1;

            dtpNgaySinh.Value = DateTime.Now;

            txtId.ReadOnly = false;
            btnSave.Enabled = true;
            btnSua.Enabled = false;
            btnDelete.Enabled = false;

            model = new tbl_sinhvien();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                var sv = db.tbl_sinhvien.Where(x => x.id == model.id).FirstOrDefault();
                if (sv != null)
                {
                    sv.Name = txtName.Text.Trim();
                    sv.Male = cmbGioiTinh.Text.Trim();
                    sv.ClassId = cmbMaLop.Text.Trim();
                    sv.Date = dtpNgaySinh.Value;

                    if (cmbMaLop.SelectedValue != null)
                    {
                        model.ClassId = cmbMaLop.SelectedValue.ToString();
                    }
                    else
                    {
                        model.ClassId = "";
                    }

                    db.Entry(sv).State = EntityState.Modified;
                    db.SaveChanges();

                    Clear();
                    LoadData();
                    MessageBox.Show("Sửa Thành Công!");
                }
            }
        }
        

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            using (var db = new QLSinhVienEntities())
            {
                var ketQua = db.tbl_sinhvien.Where(s =>
                                s.id.Contains(keyword) ||
                                s.Name.Contains(keyword) ||
                                s.ClassId.Contains(keyword)
                             ).ToList();
                dataGridView1.DataSource = ketQua;
            }
        }

        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {

        }
        void LoadComboBoxLop()
        {
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                var listLop = db.tbl_lop.ToList();

                cmbMaLop.DataSource = listLop;

                cmbMaLop.DisplayMember = "TenLop";

                cmbMaLop.ValueMember = "ClassId";

                cmbMaLop.SelectedIndex = -1;
            }
        }
    }
}
