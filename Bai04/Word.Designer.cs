namespace Bai04
{
    partial class frmText
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtText = new RichTextBox();
            menuStrip1 = new MenuStrip();
            mnHeThong = new ToolStripMenuItem();
            mnNew = new ToolStripMenuItem();
            mnOpen = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            mnSave = new ToolStripMenuItem();
            mnExit = new ToolStripMenuItem();
            mnDinhDang = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            btnNew = new ToolStripButton();
            btnSave = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            cbFont = new ToolStripComboBox();
            cbSize = new ToolStripComboBox();
            btnBold = new ToolStripButton();
            btnItalicezed = new ToolStripButton();
            btnUnderline = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripProgressBar1 = new ToolStripProgressBar();
            fontDialog1 = new FontDialog();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtText
            // 
            txtText.Font = new Font("Tahoma", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtText.Location = new Point(0, 59);
            txtText.Name = "txtText";
            txtText.Size = new Size(800, 395);
            txtText.TabIndex = 0;
            txtText.Text = "";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.Control;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnHeThong, mnDinhDang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnHeThong
            // 
            mnHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnNew, mnOpen, toolStripMenuItem2, mnSave, mnExit });
            mnHeThong.Name = "mnHeThong";
            mnHeThong.Size = new Size(85, 24);
            mnHeThong.Text = "Hệ thống";
            // 
            // mnNew
            // 
            mnNew.Image = Properties.Resources.document;
            mnNew.Name = "mnNew";
            mnNew.ShortcutKeys = Keys.Control | Keys.N;
            mnNew.Size = new Size(285, 26);
            mnNew.Text = "Tạo văn bản mới";
            mnNew.Click += mnNew_Click;
            // 
            // mnOpen
            // 
            mnOpen.Image = Properties.Resources.folder;
            mnOpen.Name = "mnOpen";
            mnOpen.Size = new Size(285, 26);
            mnOpen.Text = "Mở tập tin";
            mnOpen.Click += mnOpen_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(282, 6);
            // 
            // mnSave
            // 
            mnSave.Image = Properties.Resources.diskette;
            mnSave.Name = "mnSave";
            mnSave.ShortcutKeys = Keys.Control | Keys.S;
            mnSave.Size = new Size(285, 26);
            mnSave.Text = "Lưu nội dung văn bản";
            mnSave.Click += mnSave_Click;
            // 
            // mnExit
            // 
            mnExit.Name = "mnExit";
            mnExit.Size = new Size(285, 26);
            mnExit.Text = "Thoát";
            // 
            // mnDinhDang
            // 
            mnDinhDang.Name = "mnDinhDang";
            mnDinhDang.Size = new Size(92, 24);
            mnDinhDang.Text = "Định dạng";
            mnDinhDang.Click += mnDinhDang_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = SystemColors.Control;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnNew, btnSave, toolStripSeparator1, cbFont, cbSize, btnBold, btnItalicezed, btnUnderline, toolStripSeparator2, toolStripProgressBar1 });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 28);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnNew
            // 
            btnNew.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnNew.Image = Properties.Resources.document;
            btnNew.ImageTransparentColor = Color.Magenta;
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(29, 25);
            btnNew.Text = "toolStripButton1";
            btnNew.Click += mnNew_Click;
            // 
            // btnSave
            // 
            btnSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnSave.Image = Properties.Resources.diskette;
            btnSave.ImageTransparentColor = Color.Magenta;
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(29, 25);
            btnSave.Text = "toolStripButton2";
            btnSave.Click += mnSave_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 28);
            // 
            // cbFont
            // 
            cbFont.Name = "cbFont";
            cbFont.Size = new Size(230, 28);
            cbFont.SelectedIndexChanged += cbFont_SelectedIndexChanged;
            // 
            // cbSize
            // 
            cbSize.Name = "cbSize";
            cbSize.Size = new Size(100, 28);
            cbSize.SelectedIndexChanged += cbSize_SelectedIndexChanged;
            // 
            // btnBold
            // 
            btnBold.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnBold.Image = Properties.Resources.bold;
            btnBold.ImageTransparentColor = Color.Magenta;
            btnBold.Name = "btnBold";
            btnBold.Size = new Size(29, 25);
            btnBold.Text = "toolStripButton3";
            btnBold.Click += btnBold_Click;
            // 
            // btnItalicezed
            // 
            btnItalicezed.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnItalicezed.Image = Properties.Resources.italicize_text;
            btnItalicezed.ImageTransparentColor = Color.Magenta;
            btnItalicezed.Name = "btnItalicezed";
            btnItalicezed.Size = new Size(29, 25);
            btnItalicezed.Text = "toolStripButton4";
            btnItalicezed.Click += btnItalicezed_Click;
            // 
            // btnUnderline
            // 
            btnUnderline.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnUnderline.Image = Properties.Resources.underline;
            btnUnderline.ImageTransparentColor = Color.Magenta;
            btnUnderline.Name = "btnUnderline";
            btnUnderline.Size = new Size(29, 25);
            btnUnderline.Text = "toolStripButton5";
            btnUnderline.Click += btnUnderline_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 28);
            // 
            // toolStripProgressBar1
            // 
            toolStripProgressBar1.BackColor = Color.SkyBlue;
            toolStripProgressBar1.Name = "toolStripProgressBar1";
            toolStripProgressBar1.Size = new Size(280, 25);
            // 
            // frmText
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            Controls.Add(txtText);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmText";
            Text = "Soạn thảo văn bản";
            Load += frmText_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox txtText;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnHeThong;
        private ToolStripMenuItem mnDinhDang;
        private ToolStrip toolStrip1;
        private ToolStripButton btnNew;
        private ToolStripButton btnSave;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripComboBox cbFont;
        private ToolStripComboBox cbSize;
        private ToolStripButton btnBold;
        private ToolStripButton btnItalicezed;
        private ToolStripButton btnUnderline;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripProgressBar toolStripProgressBar1;
        private ToolStripMenuItem mnNew;
        private ToolStripMenuItem mnOpen;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem mnSave;
        private ToolStripMenuItem mnExit;
        private FontDialog fontDialog1;
    }
}
