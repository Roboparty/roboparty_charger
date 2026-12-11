namespace 移动机器人上位机
{
    partial class Form_Upgrade_Robot_bk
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Upgrade_Robot_bk));
            progressBar_升级 = new ProgressBar();
            label_升级进度 = new Label();
            label1 = new Label();
            TextBox_升级日志 = new RichTextBox();
            textBox_固件文件 = new TextBox();
            label5 = new Label();
            bt_选择升级文件 = new Button();
            bt_升级 = new Button();
            pictureBox_demo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox_demo).BeginInit();
            SuspendLayout();
            // 
            // progressBar_升级
            // 
            progressBar_升级.Location = new Point(136, 86);
            progressBar_升级.Margin = new Padding(6, 5, 6, 5);
            progressBar_升级.Name = "progressBar_升级";
            progressBar_升级.Size = new Size(630, 38);
            progressBar_升级.TabIndex = 19;
            // 
            // label_升级进度
            // 
            label_升级进度.AutoSize = true;
            label_升级进度.Location = new Point(59, 91);
            label_升级进度.Margin = new Padding(6, 0, 6, 0);
            label_升级进度.Name = "label_升级进度";
            label_升级进度.Size = new Size(43, 28);
            label_升级进度.TabIndex = 20;
            label_升级进度.Text = "0%";
            label_升级进度.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 91);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(54, 28);
            label1.TabIndex = 22;
            label1.Text = "进度";
            // 
            // TextBox_升级日志
            // 
            TextBox_升级日志.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextBox_升级日志.Location = new Point(11, 153);
            TextBox_升级日志.Margin = new Padding(6, 5, 6, 5);
            TextBox_升级日志.Name = "TextBox_升级日志";
            TextBox_升级日志.Size = new Size(910, 380);
            TextBox_升级日志.TabIndex = 21;
            TextBox_升级日志.Text = "";
            // 
            // textBox_固件文件
            // 
            textBox_固件文件.Location = new Point(136, 18);
            textBox_固件文件.Margin = new Padding(6, 5, 6, 5);
            textBox_固件文件.Name = "textBox_固件文件";
            textBox_固件文件.ReadOnly = true;
            textBox_固件文件.Size = new Size(626, 34);
            textBox_固件文件.TabIndex = 17;
            textBox_固件文件.Text = "C:\\Users\\DELL\\work_wxw\\mobilerobot\\SW\\2_APP\\Debug\\AT32F403A_DEMO.bin";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 25);
            label5.Margin = new Padding(6, 0, 6, 0);
            label5.Name = "label5";
            label5.Size = new Size(96, 28);
            label5.TabIndex = 18;
            label5.Text = "选择文件";
            // 
            // bt_选择升级文件
            // 
            bt_选择升级文件.Location = new Point(776, 18);
            bt_选择升级文件.Margin = new Padding(6, 5, 6, 5);
            bt_选择升级文件.Name = "bt_选择升级文件";
            bt_选择升级文件.Size = new Size(149, 38);
            bt_选择升级文件.TabIndex = 16;
            bt_选择升级文件.Text = "选择文件";
            bt_选择升级文件.UseVisualStyleBackColor = true;
            bt_选择升级文件.Click += bt_选择升级文件_Click;
            // 
            // bt_升级
            // 
            bt_升级.Location = new Point(776, 86);
            bt_升级.Margin = new Padding(6, 5, 6, 5);
            bt_升级.Name = "bt_升级";
            bt_升级.Size = new Size(149, 38);
            bt_升级.TabIndex = 15;
            bt_升级.Text = "升级(F7)";
            bt_升级.UseVisualStyleBackColor = true;
            bt_升级.Click += bt_升级_Click;
            // 
            // pictureBox_demo
            // 
            pictureBox_demo.BackColor = Color.White;
            pictureBox_demo.Location = new Point(752, 381);
            pictureBox_demo.Margin = new Padding(6, 5, 6, 5);
            pictureBox_demo.Name = "pictureBox_demo";
            pictureBox_demo.Size = new Size(150, 150);
            pictureBox_demo.TabIndex = 59;
            pictureBox_demo.TabStop = false;
            pictureBox_demo.Click += bt_升级_Click;
            // 
            // Form_Upgrade_Robot_bk
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(936, 545);
            Controls.Add(pictureBox_demo);
            Controls.Add(progressBar_升级);
            Controls.Add(label_升级进度);
            Controls.Add(label1);
            Controls.Add(TextBox_升级日志);
            Controls.Add(textBox_固件文件);
            Controls.Add(label5);
            Controls.Add(bt_选择升级文件);
            Controls.Add(bt_升级);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(6, 5, 6, 5);
            Name = "Form_Upgrade_Robot_bk";
            Text = "机器人备份固件升级";
            FormClosing += Form_Upgrade_Robot_bk_FormClosing;
            Load += Form_Robot_bk_Upgrade_Load;
            KeyDown += Form_Upgrade_Robot_bk_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox_demo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar_升级;
        private Label label_升级进度;
        private Label label1;
        private RichTextBox TextBox_升级日志;
        private TextBox textBox_固件文件;
        private Label label5;
        private Button bt_选择升级文件;
        private Button bt_升级;
        private PictureBox pictureBox_demo;
    }
}