namespace BTH4_LuongXuanBao_24520161
{
    partial class WindowsMedia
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindowsMedia));
            axVideo = new AxWMPLib.AxWindowsMediaPlayer();
            menuStrip1 = new MenuStrip();
            mnFile = new ToolStripMenuItem();
            mnOpen = new ToolStripMenuItem();
            mnExit = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            stsStatus = new ToolStripStatusLabel();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)axVideo).BeginInit();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // axVideo
            // 
            axVideo.Enabled = true;
            axVideo.Location = new Point(12, 37);
            axVideo.Name = "axVideo";
            axVideo.OcxState = (AxHost.State)resources.GetObject("axVideo.OcxState");
            axVideo.Size = new Size(776, 384);
            axVideo.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnFile });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "File";
            // 
            // mnFile
            // 
            mnFile.DropDownItems.AddRange(new ToolStripItem[] { mnOpen, mnExit });
            mnFile.Name = "mnFile";
            mnFile.Size = new Size(46, 24);
            mnFile.Text = "File";
            // 
            // mnOpen
            // 
            mnOpen.Name = "mnOpen";
            mnOpen.Size = new Size(128, 26);
            mnOpen.Text = "Open";
            mnOpen.Click += mnOpen_Click;
            // 
            // mnExit
            // 
            mnExit.Name = "mnExit";
            mnExit.Size = new Size(128, 26);
            mnExit.Text = "Exit";
            mnExit.Click += mnExit_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { stsStatus });
            statusStrip1.Location = new Point(0, 424);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // stsStatus
            // 
            stsStatus.Name = "stsStatus";
            stsStatus.Size = new Size(151, 20);
            stsStatus.Text = "toolStripStatusLabel1";
            // 
            // timer
            // 
            timer.Enabled = true;
            timer.Interval = 1000;
            timer.Tick += timer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(axVideo);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Chương trình Windows Media";
            ((System.ComponentModel.ISupportInitialize)axVideo).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private AxWMPLib.AxWindowsMediaPlayer axVideo;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnFile;
        private ToolStripMenuItem mnOpen;
        private ToolStripMenuItem mnExit;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel stsStatus;
        private System.Windows.Forms.Timer timer;
    }
}
