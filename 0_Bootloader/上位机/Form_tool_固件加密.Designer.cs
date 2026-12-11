namespace 移动机器人上位机
{
    partial class Form_tool_固件加密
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
            label1 = new Label();
            bt_选择文件以加密 = new Button();
            textBox_未加密固件 = new TextBox();
            bt_加密 = new Button();
            label2 = new Label();
            progressBar_加密 = new ProgressBar();
            label3 = new Label();
            TextBox_加密日志 = new RichTextBox();
            pictureBox_加密 = new PictureBox();
            bt_解密 = new Button();
            textBox_已加密固件 = new TextBox();
            bt_选择文件以解密 = new Button();
            label4 = new Label();
            label5 = new Label();
            progressBar_解密 = new ProgressBar();
            label6 = new Label();
            pictureBox_解密 = new PictureBox();
            TextBox_解密日志 = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox_加密).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_解密).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 14);
            label1.Name = "label1";
            label1.Size = new Size(56, 17);
            label1.TabIndex = 0;
            label1.Text = "选择文件";
            // 
            // bt_选择文件以加密
            // 
            bt_选择文件以加密.Location = new Point(418, 10);
            bt_选择文件以加密.Name = "bt_选择文件以加密";
            bt_选择文件以加密.Size = new Size(80, 26);
            bt_选择文件以加密.TabIndex = 1;
            bt_选择文件以加密.Text = "选择文件";
            bt_选择文件以加密.UseVisualStyleBackColor = true;
            bt_选择文件以加密.Click += bt_选择文件以加密_Click;
            // 
            // textBox_未加密固件
            // 
            textBox_未加密固件.BorderStyle = BorderStyle.FixedSingle;
            textBox_未加密固件.Location = new Point(69, 10);
            textBox_未加密固件.Name = "textBox_未加密固件";
            textBox_未加密固件.Size = new Size(340, 23);
            textBox_未加密固件.TabIndex = 2;
            // 
            // bt_加密
            // 
            bt_加密.Location = new Point(418, 49);
            bt_加密.Name = "bt_加密";
            bt_加密.Size = new Size(80, 26);
            bt_加密.TabIndex = 4;
            bt_加密.Text = "加密(F7)";
            bt_加密.UseVisualStyleBackColor = true;
            bt_加密.Click += bt_加密_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 53);
            label2.Name = "label2";
            label2.Size = new Size(32, 17);
            label2.TabIndex = 3;
            label2.Text = "进度";
            // 
            // progressBar_加密
            // 
            progressBar_加密.Location = new Point(69, 50);
            progressBar_加密.Name = "progressBar_加密";
            progressBar_加密.Size = new Size(340, 23);
            progressBar_加密.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 53);
            label3.Name = "label3";
            label3.Size = new Size(26, 17);
            label3.TabIndex = 6;
            label3.Text = "0%";
            // 
            // TextBox_加密日志
            // 
            TextBox_加密日志.BorderStyle = BorderStyle.None;
            TextBox_加密日志.Location = new Point(8, 91);
            TextBox_加密日志.Name = "TextBox_加密日志";
            TextBox_加密日志.Size = new Size(490, 228);
            TextBox_加密日志.TabIndex = 7;
            TextBox_加密日志.Text = "";
            // 
            // pictureBox_加密
            // 
            pictureBox_加密.BackColor = SystemColors.ButtonHighlight;
            pictureBox_加密.Location = new Point(406, 227);
            pictureBox_加密.Name = "pictureBox_加密";
            pictureBox_加密.Size = new Size(90, 90);
            pictureBox_加密.TabIndex = 8;
            pictureBox_加密.TabStop = false;
            pictureBox_加密.Click += bt_加密_Click;
            // 
            // bt_解密
            // 
            bt_解密.Location = new Point(968, 48);
            bt_解密.Name = "bt_解密";
            bt_解密.Size = new Size(80, 26);
            bt_解密.TabIndex = 9;
            bt_解密.Text = "解密(F8)";
            bt_解密.UseVisualStyleBackColor = true;
            bt_解密.Click += bt_解密_Click;
            // 
            // textBox_已加密固件
            // 
            textBox_已加密固件.BorderStyle = BorderStyle.FixedSingle;
            textBox_已加密固件.Location = new Point(619, 14);
            textBox_已加密固件.Name = "textBox_已加密固件";
            textBox_已加密固件.Size = new Size(340, 23);
            textBox_已加密固件.TabIndex = 12;
            // 
            // bt_选择文件以解密
            // 
            bt_选择文件以解密.Location = new Point(968, 14);
            bt_选择文件以解密.Name = "bt_选择文件以解密";
            bt_选择文件以解密.Size = new Size(80, 26);
            bt_选择文件以解密.TabIndex = 11;
            bt_选择文件以解密.Text = "选择文件";
            bt_选择文件以解密.UseVisualStyleBackColor = true;
            bt_选择文件以解密.Click += bt_选择文件以解密_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(558, 18);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 10;
            label4.Text = "选择文件";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(585, 54);
            label5.Name = "label5";
            label5.Size = new Size(26, 17);
            label5.TabIndex = 15;
            label5.Text = "0%";
            // 
            // progressBar_解密
            // 
            progressBar_解密.Location = new Point(619, 51);
            progressBar_解密.Name = "progressBar_解密";
            progressBar_解密.Size = new Size(340, 23);
            progressBar_解密.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(558, 54);
            label6.Name = "label6";
            label6.Size = new Size(32, 17);
            label6.TabIndex = 13;
            label6.Text = "进度";
            // 
            // pictureBox_解密
            // 
            pictureBox_解密.BackColor = SystemColors.ButtonHighlight;
            pictureBox_解密.Location = new Point(956, 225);
            pictureBox_解密.Name = "pictureBox_解密";
            pictureBox_解密.Size = new Size(90, 90);
            pictureBox_解密.TabIndex = 17;
            pictureBox_解密.TabStop = false;
            pictureBox_解密.Click += bt_解密_Click;
            // 
            // TextBox_解密日志
            // 
            TextBox_解密日志.BorderStyle = BorderStyle.None;
            TextBox_解密日志.Location = new Point(558, 89);
            TextBox_解密日志.Name = "TextBox_解密日志";
            TextBox_解密日志.Size = new Size(490, 228);
            TextBox_解密日志.TabIndex = 16;
            TextBox_解密日志.Text = "";
            // 
            // Form_tool_固件加密
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 331);
            Controls.Add(pictureBox_解密);
            Controls.Add(TextBox_解密日志);
            Controls.Add(label5);
            Controls.Add(progressBar_解密);
            Controls.Add(label6);
            Controls.Add(textBox_已加密固件);
            Controls.Add(bt_选择文件以解密);
            Controls.Add(label4);
            Controls.Add(bt_解密);
            Controls.Add(pictureBox_加密);
            Controls.Add(TextBox_加密日志);
            Controls.Add(label3);
            Controls.Add(progressBar_加密);
            Controls.Add(bt_加密);
            Controls.Add(label2);
            Controls.Add(textBox_未加密固件);
            Controls.Add(bt_选择文件以加密);
            Controls.Add(label1);
            Name = "Form_tool_固件加密";
            Text = "固件加密工具";
            FormClosing += Form_tool_固件加密_FormClosing;
            Load += Form_tool_固件加密_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox_加密).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox_解密).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button bt_选择文件以加密;
        private TextBox textBox_未加密固件;
        private Button bt_加密;
        private Label label2;
        private ProgressBar progressBar_加密;
        private Label label3;
        private RichTextBox TextBox_加密日志;
        private PictureBox pictureBox_加密;
        private Button bt_解密;
        private TextBox textBox_已加密固件;
        private Button bt_选择文件以解密;
        private Label label4;
        private Label label5;
        private ProgressBar progressBar_解密;
        private Label label6;
        private PictureBox pictureBox_解密;
        private RichTextBox TextBox_解密日志;
    }
}