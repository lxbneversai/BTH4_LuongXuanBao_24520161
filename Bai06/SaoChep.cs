namespace Bai06
{
    public partial class SaoChep : Form
    {
        public SaoChep()
        {
            InitializeComponent();
        }

        private void btnNguon_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtNguon.Text = fbd.SelectedPath;
                }
            }
        }

        private void btnDich_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtDich.Text = fbd.SelectedPath;
                }
            }
        }

        private void btnSaoChep_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(txtDich.Text);

            string[] files = Directory.GetFiles(txtNguon.Text);
            pgSaoChep.Minimum = 0;
            pgSaoChep.Maximum = files.Length;
            pgSaoChep.Value = 0;

            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(txtDich.Text, fileName);

                toolTip1.SetToolTip(pgSaoChep, fileName);
                lblSaoChep.Text ="Ðang sao chép: "+ file;
                File.Copy(file, destFile, true);
                pgSaoChep.Value += 1;
            }
        }
    }
}
