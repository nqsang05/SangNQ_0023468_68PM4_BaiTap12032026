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
    public partial class Form1 : Form
    {
        tbl_sinhvien model = new tbl_sinhvien();

        public Form1()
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
            //model.id = txtId.Text.Trim();
            model.Name = txtName.Text.Trim();
            model.Male = txtMale.Text.Trim();
            model.ClassId = txtClassId.Text.Trim();
            model.Khoa = txtKhoa.Text.Trim();
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                if(model.id == 0)
                db.tbl_sinhvien.Add(model);
                else
                    db.Entry(model).State = EntityState.Modified;
                db.SaveChanges();
            }
            Clear();
            LoadData();
            MessageBox.Show("Luu Thanh Cong!");
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ban co muon xoa sinh vien nay?","Message",MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (QLSinhVienEntities db = new QLSinhVienEntities())
                {
                    var entry = db.Entry(model);
                    if(entry.State == EntityState.Detached)
                    {
                        db.tbl_sinhvien.Attach(model);
                        db.tbl_sinhvien.Remove(model);
                        db.SaveChanges();
                        LoadData();
                        Clear();
                        MessageBox.Show("Xoa Thanh Cong!");
                    }
                }
                //btnDelete.Enabled = true;
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if(dataGridView1.CurrentRow.Index != -1)
            {
                model.id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["dgID"].Value);
                using(QLSinhVienEntities db = new QLSinhVienEntities())
                {
                    model = db.tbl_sinhvien.Where(x => x.id == model.id).FirstOrDefault();
                    //txtId.Text = model.id;
                    txtName.Text = model.Name;
                    txtMale.Text = model.Male;
                    txtClassId.Text = model.ClassId;
                    txtKhoa.Text = model.Khoa;
                }
                btnSave.Text = "Update";
                btnDelete.Enabled = true;
            };
        }
        void LoadData()
        {
            dataGridView1.AutoGenerateColumns = false;
            using (QLSinhVienEntities db = new QLSinhVienEntities())
            {
                dataGridView1.DataSource = db.tbl_sinhvien.ToList<tbl_sinhvien>();
            }
        }

        void Clear()
        {
            txtId.Text = txtName.Text = txtMale.Text = txtClassId.Text = txtKhoa.Text = "";
            btnSave.Text = "Save";
            btnDelete.Enabled = false;
            model.id = 0;
        }
    }
}
