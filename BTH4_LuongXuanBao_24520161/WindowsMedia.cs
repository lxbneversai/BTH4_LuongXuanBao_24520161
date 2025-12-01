namespace BTH4_LuongXuanBao_24520161
{
    public partial class WindowsMedia : Form
    {
        public WindowsMedia()
        {
            InitializeComponent();
        }

        private void mnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Media Files|*.mp3;*.mp4;*.wav;*.avi;*.mpeg;*.midi";
            if (open.ShowDialog() == DialogResult.OK)
            {
                axVideo.URL = open.FileName;
            }
        }

        private void mnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            stsStatus.Text = "Hôm nay là ngày " + DateTime.Now.ToString("dd/MM/yyyy")
                + " - Bây giờ là " + DateTime.Now.ToString("hh:mm:ss tt");
        }
    }
}
