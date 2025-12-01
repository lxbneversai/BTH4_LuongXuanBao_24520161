namespace Bai05
{
    partial class QLSV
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
            menuStrip1 = new MenuStrip();
            chứcNăngToolStripMenuItem = new ToolStripMenuItem();
            mnThem = new ToolStripMenuItem();
            mnThoat = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            btnThem = new ToolStripButton();
            toolStripLabel1 = new ToolStripLabel();
            toolStripLabel2 = new ToolStripLabel();
            txtSearch = new ToolStripTextBox();
            dataGridView1 = new DataGridView();
            STT = new DataGridViewTextBoxColumn();
            MSSV = new DataGridViewTextBoxColumn();
            TENSV = new DataGridViewTextBoxColumn();
            KHOA = new DataGridViewTextBoxColumn();
            DTB = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            chứcNăngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnThem, mnThoat });
            chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            chứcNăngToolStripMenuItem.Size = new Size(93, 24);
            chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // mnThem
            // 
            mnThem.Name = "mnThem";
            mnThem.ShortcutKeys = Keys.Control | Keys.N;
            mnThem.Size = new Size(212, 26);
            mnThem.Text = "Thêm mới";
            mnThem.Click += mnThem_Click;
            // 
            // mnThoat
            // 
            mnThoat.Name = "mnThoat";
            mnThoat.Size = new Size(212, 26);
            mnThoat.Text = "Thoát";
            mnThoat.Click += mnThoat_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnThem, toolStripLabel1, toolStripLabel2, txtSearch });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 34);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnThem
            // 
            btnThem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnThem.Image = Properties.Resources.add;
            btnThem.ImageTransparentColor = Color.Magenta;
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(29, 31);
            btnThem.Text = "toolStripButton1";
            btnThem.Click += mnThem_Click;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(117, 31);
            toolStripLabel1.Text = "Thêm mới";
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(169, 31);
            toolStripLabel2.Text = "Tìm kiếm theo tên";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 34);
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { STT, MSSV, TENSV, KHOA, DTB });
            dataGridView1.Location = new Point(12, 84);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(776, 354);
            dataGridView1.TabIndex = 2;
            // 
            // STT
            // 
            STT.DataPropertyName = "STT";
            STT.HeaderText = "Số TT";
            STT.MinimumWidth = 6;
            STT.Name = "STT";
            STT.Width = 125;
            // 
            // MSSV
            // 
            MSSV.DataPropertyName = "MSSV";
            MSSV.HeaderText = "Mã Số SV";
            MSSV.MinimumWidth = 6;
            MSSV.Name = "MSSV";
            MSSV.Width = 125;
            // 
            // TENSV
            // 
            TENSV.DataPropertyName = "TENSV";
            TENSV.HeaderText = "Tên Sinh Viên";
            TENSV.MinimumWidth = 6;
            TENSV.Name = "TENSV";
            TENSV.Width = 200;
            // 
            // KHOA
            // 
            KHOA.DataPropertyName = "KHOA";
            KHOA.HeaderText = "Khoa";
            KHOA.MinimumWidth = 6;
            KHOA.Name = "KHOA";
            KHOA.Width = 200;
            // 
            // DTB
            // 
            DTB.DataPropertyName = "DTB";
            DTB.HeaderText = "Điểm TB";
            DTB.MinimumWidth = 6;
            DTB.Name = "DTB";
            DTB.Width = 125;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Quản Lý Sinh Viên";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton btnThem;
        private ToolStripLabel toolStripLabel1;
        private ToolStripLabel toolStripLabel2;
        private ToolStripTextBox txtSearch;
        private DataGridView dataGridView1;
        private ToolStripMenuItem mnThem;
        private ToolStripMenuItem mnThoat;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn MSSV;
        private DataGridViewTextBoxColumn TENSV;
        private DataGridViewTextBoxColumn KHOA;
        private DataGridViewTextBoxColumn DTB;
    }
}
