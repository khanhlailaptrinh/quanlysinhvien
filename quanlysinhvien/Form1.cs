using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanlysinhvien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
            private void Form1_Load(object sender, EventArgs e)
        {
            cbChuyenNganh.Items.Add("CNTT");
            cbChuyenNganh.Items.Add("HTTTQL");
            cbChuyenNganh.Items.Add("Kế toán");
            cbChuyenNganh.Items.Add("Ngân hàng");
        }

        
            private void btnNhap_Click(object sender, EventArgs e)
        {
            string masv = txtMaSV.Text;
            string hoten = txtHoTen.Text;
            DateTime ns = dtNgaySinh.Value;
            double dtb = double.Parse(txtDiemTB.Text);
            string cn = cbChuyenNganh.Text;

            SinhVienChuyenNganh sv =
                new SinhVienChuyenNganh(masv, hoten, ns, dtb, cn);

            lblKetQua.Text = sv.GetInfor();
        }

        private void txtKetQua_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtNgaySinh_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
    }
