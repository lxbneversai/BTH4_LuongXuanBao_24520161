using Microsoft.Data.SqlClient;
using System.Data;

namespace Bai05
{
    public partial class QLSV : Form
    {
        public QLSV()
        {
            InitializeComponent();
        }
        private BindingSource bs = new BindingSource();
        private void LoadDS()
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-6RA33NCB\\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
            con.Open();
            SqlDataAdapter adapter = new SqlDataAdapter("select * from SINHVIEN", con);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dt.Columns.Add("TEN_RIENG", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                string hoTen = row["TENSV"].ToString().Trim();
                string[] parts = hoTen.Split(' ');
                string tenRieng = parts[parts.Length - 1];

                row["TEN_RIENG"] = tenRieng.ToLower(); // CHỮ THƯỜNG
            }
            bs.DataSource = dt;
            dataGridView1.Columns["DTB"].DefaultCellStyle.Format = "0.0";
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void mnThem_Click(object sender, EventArgs e)
        {
            ThemSV form2 = new ThemSV();
            form2.ShowDialog();
            LoadDS();
        }

        private void mnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDS();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim().ToLower();
            bs.Filter = $"TEN_RIENG LIKE '%{text}%'";
        }
    }
}
