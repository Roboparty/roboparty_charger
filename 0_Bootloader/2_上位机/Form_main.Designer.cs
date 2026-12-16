namespace 移动机器人上位机
{
    partial class Form_main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_main));
            groupBox3 = new GroupBox();
            label_com_sta = new Label();
            label4 = new Label();
            button_清空接收 = new Button();
            button_发送 = new Button();
            comboBox_发送下拉 = new ComboBox();
            textBox_发送 = new RichTextBox();
            label3 = new Label();
            textBox_接收 = new RichTextBox();
            button_重启串口 = new Button();
            comboBox_串口号 = new ComboBox();
            label1 = new Label();
            comboBox_波特率 = new ComboBox();
            label2 = new Label();
            statusStrip = new StatusStrip();
            tSSta_Label_log = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            tssLabel_Rx_count = new ToolStripStatusLabel();
            toolStripStatusLabel4 = new ToolStripStatusLabel();
            toolStripStatusLabel5 = new ToolStripStatusLabel();
            tsslabel_ack_count = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripStatusLabel8 = new ToolStripStatusLabel();
            tSS_Label_byte = new ToolStripStatusLabel();
            toolStripStatusLabel10 = new ToolStripStatusLabel();
            tS_ProgressBar = new ToolStripProgressBar();
            toolStripStatusLabel6 = new ToolStripStatusLabel();
            menuStrip = new MenuStrip();
            文件FToolStripMenuItem = new ToolStripMenuItem();
            新建NToolStripMenuItem = new ToolStripMenuItem();
            打开OToolStripMenuItem = new ToolStripMenuItem();
            保存SToolStripMenuItem = new ToolStripMenuItem();
            退出QToolStripMenuItem = new ToolStripMenuItem();
            窗口WToolStripMenuItem = new ToolStripMenuItem();
            通信协议分析助手ToolStripMenuItem = new ToolStripMenuItem();
            调试助手PIDPToolStripMenuItem = new ToolStripMenuItem();
            固件升级GToolStripMenuItem = new ToolStripMenuItem();
            bootloader升级LToolStripMenuItem = new ToolStripMenuItem();
            设置SToolStripMenuItem = new ToolStripMenuItem();
            默认启动项设置ToolStripMenuItem = new ToolStripMenuItem();
            调试DToolStripMenuItem = new ToolStripMenuItem();
            文本框TToolStripMenuItem = new ToolStripMenuItem();
            折线图SToolStripMenuItem = new ToolStripMenuItem();
            帮助HToolStripMenuItem = new ToolStripMenuItem();
            关于AToolStripMenuItem = new ToolStripMenuItem();
            tabPage_主机调试 = new TabPage();
            pictureBox_demo = new PictureBox();
            progressBar_升级 = new ProgressBar();
            label_升级进度 = new Label();
            label5 = new Label();
            TextBox_升级日志 = new RichTextBox();
            textBox_固件文件 = new TextBox();
            label6 = new Label();
            bt_选择升级文件 = new Button();
            bt_升级 = new Button();
            TabCont = new TabControl();
            tabPage1 = new TabPage();
            timer_com_open = new System.Windows.Forms.Timer(components);
            label7 = new Label();
            groupBox3.SuspendLayout();
            statusStrip.SuspendLayout();
            menuStrip.SuspendLayout();
            tabPage_主机调试.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_demo).BeginInit();
            TabCont.SuspendLayout();
            tabPage1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label_com_sta);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(button_清空接收);
            groupBox3.Controls.Add(button_发送);
            groupBox3.Controls.Add(comboBox_发送下拉);
            groupBox3.Controls.Add(textBox_发送);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(textBox_接收);
            groupBox3.Controls.Add(button_重启串口);
            groupBox3.Controls.Add(comboBox_串口号);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(comboBox_波特率);
            groupBox3.Controls.Add(label2);
            groupBox3.Location = new Point(22, 46);
            groupBox3.Margin = new Padding(6, 5, 6, 5);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(6, 5, 6, 5);
            groupBox3.Size = new Size(420, 904);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "串口";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // label_com_sta
            // 
            label_com_sta.AutoSize = true;
            label_com_sta.Location = new Point(375, 36);
            label_com_sta.Margin = new Padding(6, 0, 6, 0);
            label_com_sta.Name = "label_com_sta";
            label_com_sta.Size = new Size(23, 28);
            label_com_sta.TabIndex = 9;
            label_com_sta.Text = "x";
            label_com_sta.Click += label_com_sta_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 733);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(75, 28);
            label4.TabIndex = 14;
            label4.Text = "发送：";
            // 
            // button_清空接收
            // 
            button_清空接收.Location = new Point(11, 692);
            button_清空接收.Margin = new Padding(6, 5, 6, 5);
            button_清空接收.Name = "button_清空接收";
            button_清空接收.Size = new Size(394, 41);
            button_清空接收.TabIndex = 9;
            button_清空接收.Text = "清空接收";
            button_清空接收.UseVisualStyleBackColor = true;
            button_清空接收.Click += button_清空接收_Click;
            // 
            // button_发送
            // 
            button_发送.Location = new Point(15, 852);
            button_发送.Margin = new Padding(6, 5, 6, 5);
            button_发送.Name = "button_发送";
            button_发送.Size = new Size(355, 41);
            button_发送.TabIndex = 11;
            button_发送.Text = "发送";
            button_发送.UseVisualStyleBackColor = true;
            button_发送.Click += button_发送_Click;
            // 
            // comboBox_发送下拉
            // 
            comboBox_发送下拉.FormattingEnabled = true;
            comboBox_发送下拉.Location = new Point(15, 852);
            comboBox_发送下拉.Margin = new Padding(6, 5, 6, 5);
            comboBox_发送下拉.Name = "comboBox_发送下拉";
            comboBox_发送下拉.Size = new Size(387, 36);
            comboBox_发送下拉.TabIndex = 10;
            comboBox_发送下拉.SelectedIndexChanged += comboBox_发送下拉_SelectedIndexChanged;
            // 
            // textBox_发送
            // 
            textBox_发送.BorderStyle = BorderStyle.None;
            textBox_发送.Font = new Font("Courier New", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox_发送.Location = new Point(15, 766);
            textBox_发送.Margin = new Padding(6, 5, 6, 5);
            textBox_发送.Name = "textBox_发送";
            textBox_发送.Size = new Size(390, 82);
            textBox_发送.TabIndex = 13;
            textBox_发送.Text = "BOOT:1;";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 173);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(75, 28);
            label3.TabIndex = 9;
            label3.Text = "接收：";
            // 
            // textBox_接收
            // 
            textBox_接收.BorderStyle = BorderStyle.None;
            textBox_接收.Font = new Font("Courier New", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox_接收.Location = new Point(15, 204);
            textBox_接收.Margin = new Padding(6, 5, 6, 5);
            textBox_接收.Name = "textBox_接收";
            textBox_接收.Size = new Size(390, 484);
            textBox_接收.TabIndex = 9;
            textBox_接收.Text = "";
            // 
            // button_重启串口
            // 
            button_重启串口.Location = new Point(50, 130);
            button_重启串口.Margin = new Padding(6, 5, 6, 5);
            button_重启串口.Name = "button_重启串口";
            button_重启串口.Size = new Size(320, 41);
            button_重启串口.TabIndex = 9;
            button_重启串口.Text = "打开串口";
            button_重启串口.UseVisualStyleBackColor = true;
            button_重启串口.Click += button_重启串口_Click;
            // 
            // comboBox_串口号
            // 
            comboBox_串口号.FormattingEnabled = true;
            comboBox_串口号.Location = new Point(113, 30);
            comboBox_串口号.Margin = new Padding(6, 5, 6, 5);
            comboBox_串口号.Name = "comboBox_串口号";
            comboBox_串口号.Size = new Size(253, 36);
            comboBox_串口号.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 35);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(96, 28);
            label1.TabIndex = 9;
            label1.Text = "串口号：";
            // 
            // comboBox_波特率
            // 
            comboBox_波特率.FormattingEnabled = true;
            comboBox_波特率.Location = new Point(113, 79);
            comboBox_波特率.Margin = new Padding(6, 5, 6, 5);
            comboBox_波特率.Name = "comboBox_波特率";
            comboBox_波特率.Size = new Size(253, 36);
            comboBox_波特率.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 84);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(96, 28);
            label2.TabIndex = 10;
            label2.Text = "波特率：";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(28, 28);
            statusStrip.Items.AddRange(new ToolStripItem[] { tSSta_Label_log, toolStripStatusLabel1, toolStripStatusLabel3, tssLabel_Rx_count, toolStripStatusLabel4, toolStripStatusLabel5, tsslabel_ack_count, toolStripStatusLabel2, toolStripStatusLabel8, tSS_Label_byte, toolStripStatusLabel10, tS_ProgressBar, toolStripStatusLabel6 });
            statusStrip.Location = new Point(0, 969);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(2, 0, 26, 0);
            statusStrip.Size = new Size(1459, 37);
            statusStrip.TabIndex = 7;
            statusStrip.Text = "statusStrip1";
            // 
            // tSSta_Label_log
            // 
            tSSta_Label_log.AutoSize = false;
            tSSta_Label_log.Name = "tSSta_Label_log";
            tSSta_Label_log.Size = new Size(230, 28);
            tSSta_Label_log.Text = "欢迎使用";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(30, 28);
            toolStripStatusLabel1.Text = " | ";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(42, 28);
            toolStripStatusLabel3.Text = "Rx:";
            // 
            // tssLabel_Rx_count
            // 
            tssLabel_Rx_count.AutoSize = false;
            tssLabel_Rx_count.Name = "tssLabel_Rx_count";
            tssLabel_Rx_count.Size = new Size(75, 28);
            tssLabel_Rx_count.Text = "0";
            // 
            // toolStripStatusLabel4
            // 
            toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            toolStripStatusLabel4.Size = new Size(18, 28);
            toolStripStatusLabel4.Text = "|";
            // 
            // toolStripStatusLabel5
            // 
            toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            toolStripStatusLabel5.Size = new Size(59, 28);
            toolStripStatusLabel5.Text = "ACK:";
            // 
            // tsslabel_ack_count
            // 
            tsslabel_ack_count.AutoSize = false;
            tsslabel_ack_count.Name = "tsslabel_ack_count";
            tsslabel_ack_count.Size = new Size(75, 28);
            tsslabel_ack_count.Text = "0";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(18, 28);
            toolStripStatusLabel2.Text = "|";
            // 
            // toolStripStatusLabel8
            // 
            toolStripStatusLabel8.Name = "toolStripStatusLabel8";
            toolStripStatusLabel8.Size = new Size(53, 28);
            toolStripStatusLabel8.Text = "Len:";
            // 
            // tSS_Label_byte
            // 
            tSS_Label_byte.AutoSize = false;
            tSS_Label_byte.Name = "tSS_Label_byte";
            tSS_Label_byte.Size = new Size(75, 28);
            tSS_Label_byte.Text = "0";
            // 
            // toolStripStatusLabel10
            // 
            toolStripStatusLabel10.Name = "toolStripStatusLabel10";
            toolStripStatusLabel10.Size = new Size(30, 28);
            toolStripStatusLabel10.Text = " | ";
            // 
            // tS_ProgressBar
            // 
            tS_ProgressBar.Name = "tS_ProgressBar";
            tS_ProgressBar.Size = new Size(371, 27);
            // 
            // toolStripStatusLabel6
            // 
            toolStripStatusLabel6.Name = "toolStripStatusLabel6";
            toolStripStatusLabel6.Size = new Size(30, 28);
            toolStripStatusLabel6.Text = " | ";
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(28, 28);
            menuStrip.Items.AddRange(new ToolStripItem[] { 文件FToolStripMenuItem, 窗口WToolStripMenuItem, 固件升级GToolStripMenuItem, 设置SToolStripMenuItem, 调试DToolStripMenuItem, 帮助HToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(11, 3, 0, 3);
            menuStrip.Size = new Size(1459, 38);
            menuStrip.TabIndex = 8;
            menuStrip.Text = "menuStrip1";
            // 
            // 文件FToolStripMenuItem
            // 
            文件FToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 新建NToolStripMenuItem, 打开OToolStripMenuItem, 保存SToolStripMenuItem, 退出QToolStripMenuItem });
            文件FToolStripMenuItem.Name = "文件FToolStripMenuItem";
            文件FToolStripMenuItem.Size = new Size(97, 32);
            文件FToolStripMenuItem.Text = "文件(&F)";
            // 
            // 新建NToolStripMenuItem
            // 
            新建NToolStripMenuItem.Name = "新建NToolStripMenuItem";
            新建NToolStripMenuItem.Size = new Size(202, 40);
            新建NToolStripMenuItem.Text = "新建(&N)";
            // 
            // 打开OToolStripMenuItem
            // 
            打开OToolStripMenuItem.Name = "打开OToolStripMenuItem";
            打开OToolStripMenuItem.Size = new Size(202, 40);
            打开OToolStripMenuItem.Text = "打开(&O)";
            打开OToolStripMenuItem.Click += 打开OToolStripMenuItem_Click;
            // 
            // 保存SToolStripMenuItem
            // 
            保存SToolStripMenuItem.Name = "保存SToolStripMenuItem";
            保存SToolStripMenuItem.Size = new Size(202, 40);
            保存SToolStripMenuItem.Text = "保存(&S)";
            保存SToolStripMenuItem.Click += 保存SToolStripMenuItem_Click;
            // 
            // 退出QToolStripMenuItem
            // 
            退出QToolStripMenuItem.Name = "退出QToolStripMenuItem";
            退出QToolStripMenuItem.Size = new Size(202, 40);
            退出QToolStripMenuItem.Text = "退出(&X)";
            // 
            // 窗口WToolStripMenuItem
            // 
            窗口WToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 通信协议分析助手ToolStripMenuItem, 调试助手PIDPToolStripMenuItem });
            窗口WToolStripMenuItem.Name = "窗口WToolStripMenuItem";
            窗口WToolStripMenuItem.Size = new Size(107, 32);
            窗口WToolStripMenuItem.Text = "工具(&W)";
            // 
            // 通信协议分析助手ToolStripMenuItem
            // 
            通信协议分析助手ToolStripMenuItem.Name = "通信协议分析助手ToolStripMenuItem";
            通信协议分析助手ToolStripMenuItem.Size = new Size(325, 40);
            通信协议分析助手ToolStripMenuItem.Text = "通信协议分析助手(&C)";
            通信协议分析助手ToolStripMenuItem.Click += 通信协议分析助手ToolStripMenuItem_Click;
            // 
            // 调试助手PIDPToolStripMenuItem
            // 
            调试助手PIDPToolStripMenuItem.Name = "调试助手PIDPToolStripMenuItem";
            调试助手PIDPToolStripMenuItem.Size = new Size(325, 40);
            调试助手PIDPToolStripMenuItem.Text = "调试助手PID(&P)";
            // 
            // 固件升级GToolStripMenuItem
            // 
            固件升级GToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { bootloader升级LToolStripMenuItem });
            固件升级GToolStripMenuItem.Name = "固件升级GToolStripMenuItem";
            固件升级GToolStripMenuItem.Size = new Size(144, 32);
            固件升级GToolStripMenuItem.Text = "固件升级(&G)";
            // 
            // bootloader升级LToolStripMenuItem
            // 
            bootloader升级LToolStripMenuItem.Name = "bootloader升级LToolStripMenuItem";
            bootloader升级LToolStripMenuItem.Size = new Size(307, 40);
            bootloader升级LToolStripMenuItem.Text = "Bootloader升级(&L)";
            bootloader升级LToolStripMenuItem.Click += bootloader升级LToolStripMenuItem_Click;
            // 
            // 设置SToolStripMenuItem
            // 
            设置SToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 默认启动项设置ToolStripMenuItem });
            设置SToolStripMenuItem.Name = "设置SToolStripMenuItem";
            设置SToolStripMenuItem.Size = new Size(98, 32);
            设置SToolStripMenuItem.Text = "设置(&S)";
            // 
            // 默认启动项设置ToolStripMenuItem
            // 
            默认启动项设置ToolStripMenuItem.Name = "默认启动项设置ToolStripMenuItem";
            默认启动项设置ToolStripMenuItem.Size = new Size(276, 40);
            默认启动项设置ToolStripMenuItem.Text = "默认启动项设置";
            默认启动项设置ToolStripMenuItem.Click += 默认启动项设置ToolStripMenuItem_Click;
            // 
            // 调试DToolStripMenuItem
            // 
            调试DToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 文本框TToolStripMenuItem, 折线图SToolStripMenuItem });
            调试DToolStripMenuItem.Name = "调试DToolStripMenuItem";
            调试DToolStripMenuItem.Size = new Size(102, 32);
            调试DToolStripMenuItem.Text = "调试(&D)";
            // 
            // 文本框TToolStripMenuItem
            // 
            文本框TToolStripMenuItem.Name = "文本框TToolStripMenuItem";
            文本框TToolStripMenuItem.Size = new Size(218, 40);
            文本框TToolStripMenuItem.Text = "文本框(&T)";
            文本框TToolStripMenuItem.Click += 文本框TToolStripMenuItem_Click;
            // 
            // 折线图SToolStripMenuItem
            // 
            折线图SToolStripMenuItem.Name = "折线图SToolStripMenuItem";
            折线图SToolStripMenuItem.Size = new Size(218, 40);
            折线图SToolStripMenuItem.Text = "折线图(&S)";
            折线图SToolStripMenuItem.Click += 折线图SToolStripMenuItem_Click;
            // 
            // 帮助HToolStripMenuItem
            // 
            帮助HToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 关于AToolStripMenuItem });
            帮助HToolStripMenuItem.Name = "帮助HToolStripMenuItem";
            帮助HToolStripMenuItem.Size = new Size(102, 32);
            帮助HToolStripMenuItem.Text = "帮助(&H)";
            // 
            // 关于AToolStripMenuItem
            // 
            关于AToolStripMenuItem.Name = "关于AToolStripMenuItem";
            关于AToolStripMenuItem.Size = new Size(200, 40);
            关于AToolStripMenuItem.Text = "关于(&A)";
            关于AToolStripMenuItem.Click += 关于AToolStripMenuItem_Click;
            // 
            // tabPage_主机调试
            // 
            tabPage_主机调试.Controls.Add(pictureBox_demo);
            tabPage_主机调试.Controls.Add(progressBar_升级);
            tabPage_主机调试.Controls.Add(label_升级进度);
            tabPage_主机调试.Controls.Add(label5);
            tabPage_主机调试.Controls.Add(TextBox_升级日志);
            tabPage_主机调试.Controls.Add(textBox_固件文件);
            tabPage_主机调试.Controls.Add(label6);
            tabPage_主机调试.Controls.Add(bt_选择升级文件);
            tabPage_主机调试.Controls.Add(bt_升级);
            tabPage_主机调试.Location = new Point(4, 37);
            tabPage_主机调试.Margin = new Padding(6, 5, 6, 5);
            tabPage_主机调试.Name = "tabPage_主机调试";
            tabPage_主机调试.Padding = new Padding(6, 5, 6, 5);
            tabPage_主机调试.Size = new Size(972, 860);
            tabPage_主机调试.TabIndex = 0;
            tabPage_主机调试.Text = " 充电座固件升级 ";
            tabPage_主机调试.UseVisualStyleBackColor = true;
            tabPage_主机调试.Click += tabPage_主机调试_Click;
            // 
            // pictureBox_demo
            // 
            pictureBox_demo.BackColor = Color.White;
            pictureBox_demo.Location = new Point(778, 678);
            pictureBox_demo.Margin = new Padding(6, 5, 6, 5);
            pictureBox_demo.Name = "pictureBox_demo";
            pictureBox_demo.Size = new Size(150, 150);
            pictureBox_demo.TabIndex = 68;
            pictureBox_demo.TabStop = false;
            pictureBox_demo.Click += bt_升级_Click;
            // 
            // progressBar_升级
            // 
            progressBar_升级.Location = new Point(155, 98);
            progressBar_升级.Margin = new Padding(6, 5, 6, 5);
            progressBar_升级.Name = "progressBar_升级";
            progressBar_升级.Size = new Size(630, 38);
            progressBar_升级.TabIndex = 64;
            // 
            // label_升级进度
            // 
            label_升级进度.AutoSize = true;
            label_升级进度.Location = new Point(78, 103);
            label_升级进度.Margin = new Padding(6, 0, 6, 0);
            label_升级进度.Name = "label_升级进度";
            label_升级进度.Size = new Size(43, 28);
            label_升级进度.TabIndex = 65;
            label_升级进度.Text = "0%";
            label_升级进度.TextAlign = ContentAlignment.TopCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 103);
            label5.Margin = new Padding(6, 0, 6, 0);
            label5.Name = "label5";
            label5.Size = new Size(54, 28);
            label5.TabIndex = 67;
            label5.Text = "进度";
            // 
            // TextBox_升级日志
            // 
            TextBox_升级日志.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextBox_升级日志.Location = new Point(30, 166);
            TextBox_升级日志.Margin = new Padding(6, 5, 6, 5);
            TextBox_升级日志.Name = "TextBox_升级日志";
            TextBox_升级日志.Size = new Size(910, 675);
            TextBox_升级日志.TabIndex = 66;
            TextBox_升级日志.Text = "";
            // 
            // textBox_固件文件
            // 
            textBox_固件文件.Location = new Point(155, 31);
            textBox_固件文件.Margin = new Padding(6, 5, 6, 5);
            textBox_固件文件.Name = "textBox_固件文件";
            textBox_固件文件.ReadOnly = true;
            textBox_固件文件.Size = new Size(626, 34);
            textBox_固件文件.TabIndex = 62;
            textBox_固件文件.Text = "C:\\Users\\DELL\\work_wxw\\mobilerobot\\SW\\2_APP\\Debug\\AT32F403A_DEMO.bin";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 37);
            label6.Margin = new Padding(6, 0, 6, 0);
            label6.Name = "label6";
            label6.Size = new Size(96, 28);
            label6.TabIndex = 63;
            label6.Text = "选择文件";
            // 
            // bt_选择升级文件
            // 
            bt_选择升级文件.Location = new Point(795, 31);
            bt_选择升级文件.Margin = new Padding(6, 5, 6, 5);
            bt_选择升级文件.Name = "bt_选择升级文件";
            bt_选择升级文件.Size = new Size(149, 38);
            bt_选择升级文件.TabIndex = 61;
            bt_选择升级文件.Text = "选择文件";
            bt_选择升级文件.UseVisualStyleBackColor = true;
            bt_选择升级文件.Click += bt_选择升级文件_Click;
            // 
            // bt_升级
            // 
            bt_升级.Location = new Point(795, 98);
            bt_升级.Margin = new Padding(6, 5, 6, 5);
            bt_升级.Name = "bt_升级";
            bt_升级.Size = new Size(149, 38);
            bt_升级.TabIndex = 60;
            bt_升级.Text = "升级(F7)";
            bt_升级.UseVisualStyleBackColor = true;
            bt_升级.Click += bt_升级_Click;
            // 
            // TabCont
            // 
            TabCont.Controls.Add(tabPage_主机调试);
            TabCont.Controls.Add(tabPage1);
            TabCont.Location = new Point(457, 56);
            TabCont.Margin = new Padding(6, 5, 6, 5);
            TabCont.Name = "TabCont";
            TabCont.SelectedIndex = 0;
            TabCont.Size = new Size(980, 901);
            TabCont.TabIndex = 10;
            TabCont.SelectedIndexChanged += TabCont_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label7);
            tabPage1.Location = new Point(4, 37);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(972, 860);
            tabPage1.TabIndex = 1;
            tabPage1.Text = " BMS固件升级 ";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // timer_com_open
            // 
            timer_com_open.Enabled = true;
            timer_com_open.Interval = 1000;
            timer_com_open.Tick += timer_com_open_Tick;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label7.Location = new Point(370, 409);
            label7.Margin = new Padding(6, 0, 6, 0);
            label7.Name = "label7";
            label7.Size = new Size(200, 75);
            label7.TabIndex = 64;
            label7.Text = "未完成";
            // 
            // Form_main
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1459, 1006);
            Controls.Add(TabCont);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Controls.Add(groupBox3);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip;
            Margin = new Padding(6, 5, 6, 5);
            Name = "Form_main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "萝博RP1充电座上位机  V1.0";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            SizeChanged += Form_main_SizeChanged;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            tabPage_主机调试.ResumeLayout(false);
            tabPage_主机调试.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_demo).EndInit();
            TabCont.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox3;
        private StatusStrip statusStrip;
        private MenuStrip menuStrip;
        private ToolStripMenuItem 文件FToolStripMenuItem;
        private Label label1;
        private Label label2;
        private ComboBox comboBox_串口号;
        private ComboBox comboBox_波特率;
        private ToolStripStatusLabel tSSta_Label_log;
        private Button button_重启串口;
        private Button button_清空接收;
        private Button button_发送;
        private ComboBox comboBox_发送下拉;
        private RichTextBox textBox_发送;
        private Label label3;
        private Label label4;
        private Label label_com_sta;
        private ToolStripMenuItem 新建NToolStripMenuItem;
        private ToolStripMenuItem 打开OToolStripMenuItem;
        private ToolStripMenuItem 保存SToolStripMenuItem;
        private ToolStripMenuItem 退出QToolStripMenuItem;
        private ToolStripMenuItem 窗口WToolStripMenuItem;
        private ToolStripMenuItem 帮助HToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripMenuItem 设置SToolStripMenuItem;
        private ToolStripMenuItem 关于AToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel8;
        private ToolStripStatusLabel tSS_Label_byte;
        private ToolStripStatusLabel toolStripStatusLabel10;
        private ToolStripMenuItem 串口接收SToolStripMenuItem;
        public RichTextBox textBox_接收;
        private ToolStripProgressBar tS_ProgressBar;
        private ToolStripMenuItem 固件升级GToolStripMenuItem;
        private ToolStripMenuItem bootloader升级LToolStripMenuItem;
        private ToolStripMenuItem 通信协议分析助手ToolStripMenuItem;
        private ToolStripMenuItem 默认启动项设置ToolStripMenuItem;
        private TabPage tabPage_主机调试;
        private TabControl TabCont;
        private System.Windows.Forms.Timer timer_com_open;
        private ToolStripMenuItem 调试DToolStripMenuItem;
        private ToolStripMenuItem 折线图SToolStripMenuItem;
        private ToolStripMenuItem 文本框TToolStripMenuItem;
        private ComboBox comboBox_set_start_up;
        private Button bt_set_start_up;
        private ToolStripMenuItem 调试助手PIDPToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripStatusLabel tssLabel_Rx_count;
        private ToolStripStatusLabel toolStripStatusLabel4;
        private ToolStripStatusLabel toolStripStatusLabel5;
        private ToolStripStatusLabel tsslabel_ack_count;
        private ToolStripStatusLabel toolStripStatusLabel6;
        private Label label29;
        private PictureBox pictureBox1;
        private PictureBox pictureBox_demo;
        private ProgressBar progressBar_升级;
        private Label label_升级进度;
        private Label label5;
        private RichTextBox TextBox_升级日志;
        private TextBox textBox_固件文件;
        private Label label6;
        private Button bt_选择升级文件;
        private Button bt_升级;
        private TabPage tabPage1;
        private Label label7;
    }
}
