namespace 移动机器人上位机
{
    partial class Form_debug_PID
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
            bt_设置目标 = new Button();
            label4 = new Label();
            comboBox_设置目标 = new ComboBox();
            bt_设置D = new Button();
            bt_设置I = new Button();
            bt_设置P = new Button();
            domainUpDown_设置D = new DomainUpDown();
            domainUpDown_设置I = new DomainUpDown();
            domainUpDown_设置P = new DomainUpDown();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            comboBox_前缀 = new ComboBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // bt_设置目标
            // 
            bt_设置目标.Location = new Point(180, 181);
            bt_设置目标.Name = "bt_设置目标";
            bt_设置目标.Size = new Size(80, 25);
            bt_设置目标.TabIndex = 12;
            bt_设置目标.Text = "设置";
            bt_设置目标.UseVisualStyleBackColor = true;
            bt_设置目标.Click += bt_设置目标_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 184);
            label4.Name = "label4";
            label4.Size = new Size(56, 17);
            label4.TabIndex = 11;
            label4.Text = "目标值：";
            // 
            // comboBox_设置目标
            // 
            comboBox_设置目标.FlatStyle = FlatStyle.System;
            comboBox_设置目标.FormattingEnabled = true;
            comboBox_设置目标.Items.AddRange(new object[] { "-100", "-90", "-80", "-70", "-60", "-50", "-40", "-30", "-20", "-10", "0", "10", "20", "30", "40", "50", "60", "70", "80", "90", "100" });
            comboBox_设置目标.Location = new Point(67, 181);
            comboBox_设置目标.Name = "comboBox_设置目标";
            comboBox_设置目标.Size = new Size(100, 25);
            comboBox_设置目标.TabIndex = 9;
            comboBox_设置目标.Text = "0";
            // 
            // bt_设置D
            // 
            bt_设置D.Location = new Point(180, 123);
            bt_设置D.Name = "bt_设置D";
            bt_设置D.Size = new Size(80, 23);
            bt_设置D.TabIndex = 8;
            bt_设置D.Text = "设置";
            bt_设置D.UseVisualStyleBackColor = true;
            bt_设置D.Click += bt_设置D_Click;
            // 
            // bt_设置I
            // 
            bt_设置I.Location = new Point(180, 93);
            bt_设置I.Name = "bt_设置I";
            bt_设置I.Size = new Size(80, 23);
            bt_设置I.TabIndex = 7;
            bt_设置I.Text = "设置";
            bt_设置I.UseVisualStyleBackColor = true;
            bt_设置I.Click += bt_设置I_Click;
            // 
            // bt_设置P
            // 
            bt_设置P.Location = new Point(180, 65);
            bt_设置P.Name = "bt_设置P";
            bt_设置P.Size = new Size(80, 23);
            bt_设置P.TabIndex = 6;
            bt_设置P.Text = "设置";
            bt_设置P.UseVisualStyleBackColor = true;
            bt_设置P.Click += bt_设置P_Click;
            // 
            // domainUpDown_设置D
            // 
            domainUpDown_设置D.Location = new Point(67, 123);
            domainUpDown_设置D.Name = "domainUpDown_设置D";
            domainUpDown_设置D.Size = new Size(100, 23);
            domainUpDown_设置D.TabIndex = 5;
            domainUpDown_设置D.Text = "0.0";
            domainUpDown_设置D.TextAlign = HorizontalAlignment.Center;
            // 
            // domainUpDown_设置I
            // 
            domainUpDown_设置I.Location = new Point(67, 94);
            domainUpDown_设置I.Name = "domainUpDown_设置I";
            domainUpDown_设置I.Size = new Size(100, 23);
            domainUpDown_设置I.TabIndex = 4;
            domainUpDown_设置I.Text = "1.0";
            domainUpDown_设置I.TextAlign = HorizontalAlignment.Center;
            // 
            // domainUpDown_设置P
            // 
            domainUpDown_设置P.Location = new Point(67, 65);
            domainUpDown_设置P.Name = "domainUpDown_设置P";
            domainUpDown_设置P.Size = new Size(100, 23);
            domainUpDown_设置P.TabIndex = 3;
            domainUpDown_设置P.Text = "1.0";
            domainUpDown_设置P.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 125);
            label3.Name = "label3";
            label3.Size = new Size(53, 17);
            label3.TabIndex = 2;
            label3.Text = "设置D：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 96);
            label2.Name = "label2";
            label2.Size = new Size(48, 17);
            label2.TabIndex = 1;
            label2.Text = "设置I：";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 67);
            label1.Name = "label1";
            label1.Size = new Size(51, 17);
            label1.TabIndex = 0;
            label1.Text = "设置P：";
            // 
            // comboBox_前缀
            // 
            comboBox_前缀.FormattingEnabled = true;
            comboBox_前缀.Items.AddRange(new object[] { "wheel_PID", "go_straight_PID" });
            comboBox_前缀.Location = new Point(67, 12);
            comboBox_前缀.Name = "comboBox_前缀";
            comboBox_前缀.Size = new Size(193, 25);
            comboBox_前缀.TabIndex = 15;
            comboBox_前缀.Text = "wheel_PID";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 15);
            label6.Name = "label6";
            label6.Size = new Size(44, 17);
            label6.TabIndex = 16;
            label6.Text = "前缀：";
            // 
            // Form_debug_PID
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(277, 224);
            Controls.Add(comboBox_设置目标);
            Controls.Add(label6);
            Controls.Add(comboBox_前缀);
            Controls.Add(domainUpDown_设置P);
            Controls.Add(bt_设置目标);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(domainUpDown_设置I);
            Controls.Add(bt_设置D);
            Controls.Add(domainUpDown_设置D);
            Controls.Add(bt_设置I);
            Controls.Add(bt_设置P);
            Name = "Form_debug_PID";
            Text = "调试助手 debug_PID";
            Load += Form_debug_PID_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label2;
        private Label label1;
        private DomainUpDown domainUpDown_设置P;
        private Button bt_设置目标;
        private Button bt_设置D;
        private Button bt_设置I;
        private Button bt_设置P;
        private DomainUpDown domainUpDown_设置D;
        private DomainUpDown domainUpDown_设置I;
        private Button bt_设置转速1;
        private Button bt_设置转速0;
        private Label label4;
        private ComboBox comboBox_设置转速1;
        private ComboBox comboBox_设置目标;
        private Label label5;
        private ComboBox comboBox_前缀;
        private Label label6;
    }
}