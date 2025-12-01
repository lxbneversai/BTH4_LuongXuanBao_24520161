namespace Bai05
{
    partial class ThemSV
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtMSSV = new TextBox();
            txtTen = new TextBox();
            txtDTB = new TextBox();
            cbKhoa = new ComboBox();
            btnThem = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(44, 41);
            label1.Name = "label1";
            label1.Size = new Size(179, 31);
            label1.TabIndex = 0;
            label1.Text = "Mã Số Sinh Viên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(44, 97);
            label2.Name = "label2";
            label2.Size = new Size(150, 31);
            label2.TabIndex = 0;
            label2.Text = "Tên Sinh Viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(44, 151);
            label3.Name = "label3";
            label3.Size = new Size(65, 31);
            label3.TabIndex = 0;
            label3.Text = "Khoa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(44, 206);
            label4.Name = "label4";
            label4.Size = new Size(99, 31);
            label4.TabIndex = 0;
            label4.Text = "Điểm TB";
            // 
            // txtMSSV
            // 
            txtMSSV.BorderStyle = BorderStyle.FixedSingle;
            txtMSSV.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtMSSV.Location = new Point(243, 45);
            txtMSSV.Name = "txtMSSV";
            txtMSSV.Size = new Size(264, 31);
            txtMSSV.TabIndex = 1;
            // 
            // txtTen
            // 
            txtTen.BorderStyle = BorderStyle.FixedSingle;
            txtTen.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtTen.Location = new Point(243, 97);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(343, 31);
            txtTen.TabIndex = 1;
            // 
            // txtDTB
            // 
            txtDTB.BorderStyle = BorderStyle.FixedSingle;
            txtDTB.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtDTB.Location = new Point(243, 206);
            txtDTB.Name = "txtDTB";
            txtDTB.Size = new Size(117, 31);
            txtDTB.TabIndex = 1;
            // 
            // cbKhoa
            // 
            cbKhoa.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbKhoa.FormattingEnabled = true;
            cbKhoa.Items.AddRange(new object[] { "Công Nghệ Thông Tin", "Công Nghệ Phần Mềm", "Mạng Máy Tính", "Hệ Thống Thông Tin", "Kỹ Thuật Máy Tính" });
            cbKhoa.Location = new Point(243, 153);
            cbKhoa.Name = "cbKhoa";
            cbKhoa.Size = new Size(343, 33);
            cbKhoa.TabIndex = 2;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(0, 192, 0);
            btnThem.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnThem.Location = new Point(359, 267);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(124, 37);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm Mới";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(255, 128, 0);
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnExit.Location = new Point(489, 267);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 37);
            btnExit.TabIndex = 3;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(625, 323);
            Controls.Add(btnExit);
            Controls.Add(btnThem);
            Controls.Add(cbKhoa);
            Controls.Add(txtDTB);
            Controls.Add(txtTen);
            Controls.Add(txtMSSV);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Thêm Sinh Viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMSSV;
        private TextBox txtTen;
        private TextBox txtDTB;
        private ComboBox cbKhoa;
        private Button btnThem;
        private Button btnExit;
    }
}