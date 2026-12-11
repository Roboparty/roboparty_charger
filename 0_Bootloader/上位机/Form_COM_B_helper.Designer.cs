namespace 移动机器人上位机
{
    partial class Form_COM_B_helper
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
            bt_分析 = new Button();
            richTextBox_数据输入 = new RichTextBox();
            label1 = new Label();
            richTextBox_数据输出 = new RichTextBox();
            bt_粘贴_分析 = new Button();
            bt_清空 = new Button();
            bt_上一帧 = new Button();
            bt_下一帧 = new Button();
            label_帧数 = new Label();
            bt_发送帧 = new Button();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            textBox_帧HEX = new TextBox();
            comboBox_发送方 = new ComboBox();
            comboBox_接收方 = new ComboBox();
            comboBox_命令字 = new ComboBox();
            textBox_负载内容 = new TextBox();
            label_帧长度 = new Label();
            label4 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // bt_分析
            // 
            bt_分析.Location = new Point(794, 208);
            bt_分析.Name = "bt_分析";
            bt_分析.Size = new Size(110, 33);
            bt_分析.TabIndex = 0;
            bt_分析.Text = "分  析";
            bt_分析.UseVisualStyleBackColor = true;
            bt_分析.Click += bt_分析_Click;
            // 
            // richTextBox_数据输入
            // 
            richTextBox_数据输入.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox_数据输入.Location = new Point(7, 27);
            richTextBox_数据输入.Name = "richTextBox_数据输入";
            richTextBox_数据输入.Size = new Size(898, 172);
            richTextBox_数据输入.TabIndex = 1;
            richTextBox_数据输入.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(7, 7);
            label1.Name = "label1";
            label1.Size = new Size(898, 18);
            label1.TabIndex = 2;
            label1.Text = " 0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29";
            // 
            // richTextBox_数据输出
            // 
            richTextBox_数据输出.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox_数据输出.Location = new Point(4, 249);
            richTextBox_数据输出.Name = "richTextBox_数据输出";
            richTextBox_数据输出.ReadOnly = true;
            richTextBox_数据输出.Size = new Size(900, 303);
            richTextBox_数据输出.TabIndex = 17;
            richTextBox_数据输出.Text = "";
            // 
            // bt_粘贴_分析
            // 
            bt_粘贴_分析.Location = new Point(678, 208);
            bt_粘贴_分析.Name = "bt_粘贴_分析";
            bt_粘贴_分析.Size = new Size(110, 33);
            bt_粘贴_分析.TabIndex = 18;
            bt_粘贴_分析.Text = "一键 粘贴 分析";
            bt_粘贴_分析.UseVisualStyleBackColor = true;
            bt_粘贴_分析.Click += bt_粘贴_分析_Click;
            // 
            // bt_清空
            // 
            bt_清空.Location = new Point(12, 208);
            bt_清空.Name = "bt_清空";
            bt_清空.Size = new Size(110, 33);
            bt_清空.TabIndex = 19;
            bt_清空.Text = "清空";
            bt_清空.UseVisualStyleBackColor = true;
            bt_清空.Click += bt_清空_Click;
            // 
            // bt_上一帧
            // 
            bt_上一帧.Location = new Point(726, 558);
            bt_上一帧.Name = "bt_上一帧";
            bt_上一帧.Size = new Size(62, 33);
            bt_上一帧.TabIndex = 20;
            bt_上一帧.Text = "上一帧";
            bt_上一帧.UseVisualStyleBackColor = true;
            bt_上一帧.Click += bt_上一帧_Click;
            // 
            // bt_下一帧
            // 
            bt_下一帧.Location = new Point(842, 558);
            bt_下一帧.Name = "bt_下一帧";
            bt_下一帧.Size = new Size(62, 33);
            bt_下一帧.TabIndex = 21;
            bt_下一帧.Text = "下一帧";
            bt_下一帧.UseVisualStyleBackColor = true;
            bt_下一帧.Click += bt_下一帧_Click;
            // 
            // label_帧数
            // 
            label_帧数.Location = new Point(791, 566);
            label_帧数.Name = "label_帧数";
            label_帧数.Size = new Size(48, 17);
            label_帧数.TabIndex = 22;
            label_帧数.Text = "1/3";
            label_帧数.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bt_发送帧
            // 
            bt_发送帧.Location = new Point(786, 28);
            bt_发送帧.Name = "bt_发送帧";
            bt_发送帧.Size = new Size(104, 65);
            bt_发送帧.TabIndex = 23;
            bt_发送帧.Text = "发送帧";
            bt_发送帧.UseVisualStyleBackColor = true;
            bt_发送帧.Click += bt_发送帧_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 31);
            label6.Name = "label6";
            label6.Size = new Size(44, 17);
            label6.TabIndex = 28;
            label6.Text = "发送方";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(273, 32);
            label7.Name = "label7";
            label7.Size = new Size(44, 17);
            label7.TabIndex = 29;
            label7.Text = "接收方";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(531, 32);
            label8.Name = "label8";
            label8.Size = new Size(44, 17);
            label8.TabIndex = 30;
            label8.Text = "命令字";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 73);
            label9.Name = "label9";
            label9.Size = new Size(32, 17);
            label9.TabIndex = 31;
            label9.Text = "负载";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label_帧长度);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox_帧HEX);
            groupBox1.Controls.Add(comboBox_发送方);
            groupBox1.Controls.Add(comboBox_接收方);
            groupBox1.Controls.Add(comboBox_命令字);
            groupBox1.Controls.Add(textBox_负载内容);
            groupBox1.Controls.Add(bt_发送帧);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Location = new Point(8, 608);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(896, 149);
            groupBox1.TabIndex = 33;
            groupBox1.TabStop = false;
            groupBox1.Text = "发送助手";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 113);
            label2.Name = "label2";
            label2.Size = new Size(32, 17);
            label2.TabIndex = 39;
            label2.Text = "HEX";
            // 
            // textBox_帧HEX
            // 
            textBox_帧HEX.BackColor = SystemColors.Menu;
            textBox_帧HEX.BorderStyle = BorderStyle.FixedSingle;
            textBox_帧HEX.Location = new Point(53, 110);
            textBox_帧HEX.Name = "textBox_帧HEX";
            textBox_帧HEX.ReadOnly = true;
            textBox_帧HEX.Size = new Size(722, 23);
            textBox_帧HEX.TabIndex = 38;
            // 
            // comboBox_发送方
            // 
            comboBox_发送方.FlatStyle = FlatStyle.Flat;
            comboBox_发送方.FormattingEnabled = true;
            comboBox_发送方.Location = new Point(55, 28);
            comboBox_发送方.Name = "comboBox_发送方";
            comboBox_发送方.Size = new Size(200, 25);
            comboBox_发送方.TabIndex = 34;
            comboBox_发送方.Text = "Role_PC_USB";
            // 
            // comboBox_接收方
            // 
            comboBox_接收方.FlatStyle = FlatStyle.Flat;
            comboBox_接收方.FormattingEnabled = true;
            comboBox_接收方.Location = new Point(316, 28);
            comboBox_接收方.Name = "comboBox_接收方";
            comboBox_接收方.Size = new Size(200, 25);
            comboBox_接收方.TabIndex = 35;
            comboBox_接收方.Text = "Role_Robot_Master";
            // 
            // comboBox_命令字
            // 
            comboBox_命令字.FlatStyle = FlatStyle.Flat;
            comboBox_命令字.FormattingEnabled = true;
            comboBox_命令字.Location = new Point(575, 28);
            comboBox_命令字.Name = "comboBox_命令字";
            comboBox_命令字.Size = new Size(200, 25);
            comboBox_命令字.TabIndex = 36;
            comboBox_命令字.Text = "CMD_text";
            comboBox_命令字.SelectedIndexChanged += comboBox_命令字_SelectedIndexChanged;
            // 
            // textBox_负载内容
            // 
            textBox_负载内容.BorderStyle = BorderStyle.FixedSingle;
            textBox_负载内容.Location = new Point(53, 70);
            textBox_负载内容.Name = "textBox_负载内容";
            textBox_负载内容.Size = new Size(722, 23);
            textBox_负载内容.TabIndex = 37;
            // 
            // label_帧长度
            // 
            label_帧长度.Location = new Point(786, 112);
            label_帧长度.Name = "label_帧长度";
            label_帧长度.Size = new Size(58, 17);
            label_帧长度.TabIndex = 34;
            label_帧长度.Text = "0";
            label_帧长度.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Location = new Point(850, 113);
            label4.Name = "label4";
            label4.Size = new Size(40, 17);
            label4.TabIndex = 40;
            label4.Text = "字节";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form_COM_B_helper
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(911, 769);
            Controls.Add(groupBox1);
            Controls.Add(label_帧数);
            Controls.Add(bt_下一帧);
            Controls.Add(bt_上一帧);
            Controls.Add(bt_清空);
            Controls.Add(bt_粘贴_分析);
            Controls.Add(richTextBox_数据输出);
            Controls.Add(label1);
            Controls.Add(richTextBox_数据输入);
            Controls.Add(bt_分析);
            Name = "Form_COM_B_helper";
            Text = "通信协议分析助手";
            Load += Form_COM_B_helper_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bt_分析;
        private RichTextBox richTextBox_数据输入;
        private Label label1;
        private RichTextBox richTextBox_数据输出;
        private Button bt_粘贴_分析;
        private Button bt_清空;
        private Button bt_上一帧;
        private Button bt_下一帧;
        private Label label_帧数;
        private Button bt_发送帧;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private GroupBox groupBox1;
        private TextBox textBox_负载内容;
        private ComboBox comboBox_命令字;
        private ComboBox comboBox_接收方;
        private ComboBox comboBox_发送方;
        private Label label2;
        private TextBox textBox_帧HEX;
        private Label label4;
        private Label label_帧长度;
    }
}