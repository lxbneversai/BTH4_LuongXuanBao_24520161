namespace Bai04
{
    public partial class frmText : Form
    {
        public frmText()
        {
            InitializeComponent();
        }
        private string currentFilePath = "";

        private void mnDinhDang_Click(object sender, EventArgs e)
        {

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtText.SelectionFont = fontDialog1.Font;
            }
        }

        private void frmText_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                cbFont.Items.Add(font.Name);
            }
            int index = cbFont.Items.IndexOf("Tahoma");
            if (index != -1)
            {
                cbFont.SelectedIndex = index;
            }

            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20,
                    22, 24, 26, 28, 36, 48, 72 };

            foreach (int s in sizes)
            {
                cbSize.Items.Add(s);
            }
            cbSize.SelectedItem = 14;

            fontDialog1.Font = txtText.Font;

        }

        private void mnNew_Click(object sender, EventArgs e)
        {
            txtText.Text = "";
            int index = cbFont.Items.IndexOf("Tahoma");
            if (index != -1)
            {
                cbFont.SelectedIndex = index;
            }
            cbSize.SelectedItem = 14;
            isBold = false;
            isItalic = false;
            isUnderline = false;
        }

        private void mnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Media Files|*.txt;*.rtf";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = ofd.FileName;
                if (ofd.FileName.EndsWith(".rtf"))
                    txtText.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                else
                    txtText.LoadFile(ofd.FileName, RichTextBoxStreamType.PlainText);
            }
        }

        private void mnSave_Click(object sender, EventArgs e)
        {
            if (currentFilePath == "")
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text Format (*.rtf)|*.rtf";
                sfd.DefaultExt = "rtf";
                sfd.AddExtension = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = sfd.FileName;
                    txtText.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                }
            }
            else
            {
                txtText.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu văn bản thành công");
            }
        }

        private void cbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFont.SelectedItem != null)
            {
                string fontName = cbFont.SelectedItem.ToString();
                txtText.SelectionFont = new Font(fontName, txtText.SelectionFont.Size, txtText.SelectionFont.Style);
            }
        }

        private void cbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSize.SelectedItem != null)
            {
                int size = int.Parse(cbSize.SelectedItem.ToString());
                txtText.SelectionFont = new Font(txtText.SelectionFont.FontFamily, size, txtText.SelectionFont.Style);
            }
        }
        private bool isBold = false;
        private bool isItalic = false;
        private bool isUnderline = false;
        private void ApplyFontStyle()
        {
            FontStyle style = FontStyle.Regular;
            if (isBold) style |= FontStyle.Bold;
            if (isItalic) style |= FontStyle.Italic;
            if (isUnderline) style |= FontStyle.Underline;
            txtText.SelectionFont = new Font(txtText.SelectionFont.FontFamily, txtText.SelectionFont.Size, style);
        }


        private void btnBold_Click(object sender, EventArgs e)
        {
            isBold = !isBold;
            ApplyFontStyle();
        }

        private void btnItalicezed_Click(object sender, EventArgs e)
        {
            isItalic = !isItalic;
            ApplyFontStyle();
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            isUnderline = !isUnderline;
            ApplyFontStyle();
        }
    }
}
