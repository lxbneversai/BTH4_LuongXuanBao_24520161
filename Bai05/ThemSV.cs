using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Bai05
{
    public partial class ThemSV : Form
    {
        public ThemSV()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if(txtMSSV.Text != "" && txtTen.Text != "" && cbKhoa.SelectedItem != null && txtDTB.Text != "")
            {
                float dtb = float.Parse(txtDTB.Text);
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-6RA33NCB\\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
                con.Open();
                string query = "insert into SINHVIEN (MSSV, TENSV, KHOA, DTB) values (@mssv, @tensv, @khoa, @dtb)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@mssv", txtMSSV.Text);
                cmd.Parameters.AddWithValue("@tensv", txtTen.Text);
                cmd.Parameters.AddWithValue("@khoa", cbKhoa.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("dtb", dtb);
                cmd.ExecuteNonQuery();
                con.Close();
                this.Close();
            }
        }
    }
}
