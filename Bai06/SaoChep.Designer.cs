namespace Bai06
{
    partial class SaoChep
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
            groupBox1 = new GroupBox();
            btnSaoChep = new Button();
            btnDich = new Button();
            btnNguon = new Button();
            txtDich = new TextBox();
            txtNguon = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pgSaoChep = new ProgressBar();
            groupBox2 = new GroupBox();
            toolTip1 = new ToolTip(components);
            statusStrip1 = new StatusStrip();
            lblSaoChep = new ToolStripStatusLabel();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSaoChep);
            groupBox1.Controls.Add(btnDich);
            groupBox1.Controls.Add(btnNguon);
            groupBox1.Controls.Add(txtDich);
            groupBox1.Controls.Add(txtNguon);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox1.ForeColor = Color.Blue;
            groupBox1.Location = new Point(27, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(748, 205);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sao chép tập tin";
            // 
            // btnSaoChep
            // 
            btnSaoChep.BackColor = Color.FromArgb(224, 224, 224);
            btnSaoChep.FlatAppearance.BorderSize = 0;
            btnSaoChep.FlatStyle = FlatStyle.Flat;
            btnSaoChep.ForeColor = Color.Black;
            btnSaoChep.Location = new Point(260, 147);
            btnSaoChep.Name = "btnSaoChep";
            btnSaoChep.Size = new Size(207, 37);
            btnSaoChep.TabIndex = 2;
            btnSaoChep.Text = "Sao chép ";
            btnSaoChep.UseVisualStyleBackColor = false;
            btnSaoChep.Click += btnSaoChep_Click;
            // 
            // btnDich
            // 
            btnDich.BackColor = Color.FromArgb(224, 224, 224);
            btnDich.FlatAppearance.BorderSize = 0;
            btnDich.FlatStyle = FlatStyle.Flat;
            btnDich.Location = new Point(671, 91);
            btnDich.Name = "btnDich";
            btnDich.Size = new Size(60, 30);
            btnDich.TabIndex = 2;
            btnDich.Text = "...";
            btnDich.UseVisualStyleBackColor = false;
            btnDich.Click += btnDich_Click;
            // 
            // btnNguon
            // 
            btnNguon.BackColor = Color.FromArgb(224, 224, 224);
            btnNguon.FlatAppearance.BorderSize = 0;
            btnNguon.FlatStyle = FlatStyle.Flat;
            btnNguon.Location = new Point(671, 46);
            btnNguon.Name = "btnNguon";
            btnNguon.Size = new Size(60, 30);
            btnNguon.TabIndex = 2;
            btnNguon.Text = "...";
            btnNguon.UseVisualStyleBackColor = false;
            btnNguon.Click += btnNguon_Click;
            // 
            // txtDich
            // 
            txtDich.BorderStyle = BorderStyle.FixedSingle;
            txtDich.Location = new Point(289, 96);
            txtDich.Name = "txtDich";
            txtDich.Size = new Size(367, 30);
            txtDich.TabIndex = 1;
            // 
            // txtNguon
            // 
            txtNguon.BorderStyle = BorderStyle.FixedSingle;
            txtNguon.Location = new Point(289, 46);
            txtNguon.Name = "txtNguon";
            txtNguon.Size = new Size(367, 30);
            txtNguon.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(39, 98);
            label2.Name = "label2";
            label2.Size = new Size(209, 23);
            label2.TabIndex = 0;
            label2.Text = "Đường Dẫn Thư Mục Đích";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(39, 48);
            label1.Name = "label1";
            label1.Size = new Size(228, 23);
            label1.TabIndex = 0;
            label1.Text = "Đường Dẫn Thư Mục Nguồn";
            // 
            // pgSaoChep
            // 
            pgSaoChep.Location = new Point(25, 41);
            pgSaoChep.Name = "pgSaoChep";
            pgSaoChep.Size = new Size(706, 29);
            pgSaoChep.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(pgSaoChep);
            groupBox2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            groupBox2.ForeColor = Color.Blue;
            groupBox2.Location = new Point(27, 258);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(748, 91);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tiến trình sao chép";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblSaoChep });
            statusStrip1.Location = new Point(0, 367);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblSaoChep
            // 
            lblSaoChep.Name = "lblSaoChep";
            lblSaoChep.Size = new Size(108, 20);
            lblSaoChep.Text = "Đang sao chép";
            // 
            // SaoChep
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 393);
            Controls.Add(statusStrip1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "SaoChep";
            Text = "Sao chép tập tin";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Button btnSaoChep;
        private Button btnDich;
        private Button btnNguon;
        private TextBox txtDich;
        private TextBox txtNguon;
        private Label label2;
        private ProgressBar pgSaoChep;
        private GroupBox groupBox2;
        private ToolTip toolTip1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblSaoChep;
    }
}
