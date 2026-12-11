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
            button_扫描串口 = new Button();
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
            机器人工厂测试ToolStripMenuItem = new ToolStripMenuItem();
            通信协议分析助手ToolStripMenuItem = new ToolStripMenuItem();
            汉字内码转换HToolStripMenuItem = new ToolStripMenuItem();
            调试助手PIDPToolStripMenuItem = new ToolStripMenuItem();
            固件加密工具EToolStripMenuItem = new ToolStripMenuItem();
            文本加密MToolStripMenuItem = new ToolStripMenuItem();
            固件升级GToolStripMenuItem = new ToolStripMenuItem();
            机器人固件升级ToolStripMenuItem = new ToolStripMenuItem();
            机器人备份固件升级ToolStripMenuItem = new ToolStripMenuItem();
            bootloader升级LToolStripMenuItem = new ToolStripMenuItem();
            编程工具BToolStripMenuItem = new ToolStripMenuItem();
            c语言编程CToolStripMenuItem = new ToolStripMenuItem();
            模拟OTA协议ToolStripMenuItem = new ToolStripMenuItem();
            设置SToolStripMenuItem = new ToolStripMenuItem();
            默认启动项设置ToolStripMenuItem = new ToolStripMenuItem();
            调试DToolStripMenuItem = new ToolStripMenuItem();
            文本框TToolStripMenuItem = new ToolStripMenuItem();
            折线图SToolStripMenuItem = new ToolStripMenuItem();
            帮助HToolStripMenuItem = new ToolStripMenuItem();
            关于AToolStripMenuItem = new ToolStripMenuItem();
            tabPage_主机调试 = new TabPage();
            groupBox_cmd_program = new GroupBox();
            comboBox_程序指令 = new ComboBox();
            bt_程序指令 = new Button();
            comboBox_小游戏 = new ComboBox();
            bt_小游戏 = new Button();
            comboBox_sys = new ComboBox();
            bt_run_sys = new Button();
            comboBox_模式 = new ComboBox();
            bt_run_mode = new Button();
            pictureBox_demo = new PictureBox();
            TabCont = new TabControl();
            timer_com_open = new System.Windows.Forms.Timer(components);
            Text_script = new RichTextBox();
            groupBox2 = new GroupBox();
            groupBox3.SuspendLayout();
            statusStrip.SuspendLayout();
            menuStrip.SuspendLayout();
            tabPage_主机调试.SuspendLayout();
            groupBox_cmd_program.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_demo).BeginInit();
            TabCont.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button_扫描串口);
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
            // button_扫描串口
            // 
            button_扫描串口.Location = new Point(22, 130);
            button_扫描串口.Margin = new Padding(6, 5, 6, 5);
            button_扫描串口.Name = "button_扫描串口";
            button_扫描串口.Size = new Size(186, 41);
            button_扫描串口.TabIndex = 15;
            button_扫描串口.Text = "扫描串口";
            button_扫描串口.UseVisualStyleBackColor = true;
            button_扫描串口.Click += button_扫描串口_Click;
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
            textBox_发送.Text = "reset";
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
            button_重启串口.Location = new Point(219, 130);
            button_重启串口.Margin = new Padding(6, 5, 6, 5);
            button_重启串口.Name = "button_重启串口";
            button_重启串口.Size = new Size(186, 41);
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
            statusStrip.Size = new Size(2004, 37);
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
            menuStrip.Items.AddRange(new ToolStripItem[] { 文件FToolStripMenuItem, 窗口WToolStripMenuItem, 固件升级GToolStripMenuItem, 编程工具BToolStripMenuItem, 设置SToolStripMenuItem, 调试DToolStripMenuItem, 帮助HToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(11, 3, 0, 3);
            menuStrip.Size = new Size(2004, 38);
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
            窗口WToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 机器人工厂测试ToolStripMenuItem, 通信协议分析助手ToolStripMenuItem, 汉字内码转换HToolStripMenuItem, 调试助手PIDPToolStripMenuItem, 固件加密工具EToolStripMenuItem, 文本加密MToolStripMenuItem });
            窗口WToolStripMenuItem.Name = "窗口WToolStripMenuItem";
            窗口WToolStripMenuItem.Size = new Size(107, 32);
            窗口WToolStripMenuItem.Text = "工具(&W)";
            // 
            // 机器人工厂测试ToolStripMenuItem
            // 
            机器人工厂测试ToolStripMenuItem.Name = "机器人工厂测试ToolStripMenuItem";
            机器人工厂测试ToolStripMenuItem.Size = new Size(325, 40);
            机器人工厂测试ToolStripMenuItem.Text = "Pubbo工厂测试(&B)";
            机器人工厂测试ToolStripMenuItem.Click += 机器人工厂测试ToolStripMenuItem_Click;
            // 
            // 通信协议分析助手ToolStripMenuItem
            // 
            通信协议分析助手ToolStripMenuItem.Name = "通信协议分析助手ToolStripMenuItem";
            通信协议分析助手ToolStripMenuItem.Size = new Size(325, 40);
            通信协议分析助手ToolStripMenuItem.Text = "通信协议分析助手(&C)";
            通信协议分析助手ToolStripMenuItem.Click += 通信协议分析助手ToolStripMenuItem_Click;
            // 
            // 汉字内码转换HToolStripMenuItem
            // 
            汉字内码转换HToolStripMenuItem.Name = "汉字内码转换HToolStripMenuItem";
            汉字内码转换HToolStripMenuItem.Size = new Size(325, 40);
            汉字内码转换HToolStripMenuItem.Text = "汉字内码转换(&H)";
            汉字内码转换HToolStripMenuItem.Click += 汉字内码转换HToolStripMenuItem_Click;
            // 
            // 调试助手PIDPToolStripMenuItem
            // 
            调试助手PIDPToolStripMenuItem.Name = "调试助手PIDPToolStripMenuItem";
            调试助手PIDPToolStripMenuItem.Size = new Size(325, 40);
            调试助手PIDPToolStripMenuItem.Text = "调试助手PID(&P)";
            调试助手PIDPToolStripMenuItem.Click += 调试助手PIDPToolStripMenuItem_Click;
            // 
            // 固件加密工具EToolStripMenuItem
            // 
            固件加密工具EToolStripMenuItem.Name = "固件加密工具EToolStripMenuItem";
            固件加密工具EToolStripMenuItem.Size = new Size(325, 40);
            固件加密工具EToolStripMenuItem.Text = "固件加密工具(&E)";
            固件加密工具EToolStripMenuItem.Click += 固件加密工具EToolStripMenuItem_Click;
            // 
            // 文本加密MToolStripMenuItem
            // 
            文本加密MToolStripMenuItem.Name = "文本加密MToolStripMenuItem";
            文本加密MToolStripMenuItem.Size = new Size(325, 40);
            文本加密MToolStripMenuItem.Text = "文本加密(&M)";
            文本加密MToolStripMenuItem.Click += 文本加密MToolStripMenuItem_Click;
            // 
            // 固件升级GToolStripMenuItem
            // 
            固件升级GToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 机器人固件升级ToolStripMenuItem, 机器人备份固件升级ToolStripMenuItem, bootloader升级LToolStripMenuItem });
            固件升级GToolStripMenuItem.Name = "固件升级GToolStripMenuItem";
            固件升级GToolStripMenuItem.Size = new Size(144, 32);
            固件升级GToolStripMenuItem.Text = "固件升级(&G)";
            // 
            // 机器人固件升级ToolStripMenuItem
            // 
            机器人固件升级ToolStripMenuItem.Name = "机器人固件升级ToolStripMenuItem";
            机器人固件升级ToolStripMenuItem.Size = new Size(345, 40);
            机器人固件升级ToolStripMenuItem.Text = "机器人固件升级(&G)";
            机器人固件升级ToolStripMenuItem.Click += 机器人固件升级ToolStripMenuItem_Click;
            // 
            // 机器人备份固件升级ToolStripMenuItem
            // 
            机器人备份固件升级ToolStripMenuItem.Name = "机器人备份固件升级ToolStripMenuItem";
            机器人备份固件升级ToolStripMenuItem.Size = new Size(345, 40);
            机器人备份固件升级ToolStripMenuItem.Text = "机器人备份固件升级(&B)";
            机器人备份固件升级ToolStripMenuItem.Click += 机器人备份固件升级ToolStripMenuItem_Click;
            // 
            // bootloader升级LToolStripMenuItem
            // 
            bootloader升级LToolStripMenuItem.Name = "bootloader升级LToolStripMenuItem";
            bootloader升级LToolStripMenuItem.Size = new Size(345, 40);
            bootloader升级LToolStripMenuItem.Text = "Bootloader升级(&L)";
            bootloader升级LToolStripMenuItem.Click += bootloader升级LToolStripMenuItem_Click;
            // 
            // 编程工具BToolStripMenuItem
            // 
            编程工具BToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { c语言编程CToolStripMenuItem, 模拟OTA协议ToolStripMenuItem });
            编程工具BToolStripMenuItem.Name = "编程工具BToolStripMenuItem";
            编程工具BToolStripMenuItem.Size = new Size(141, 32);
            编程工具BToolStripMenuItem.Text = "编程工具(&B)";
            // 
            // c语言编程CToolStripMenuItem
            // 
            c语言编程CToolStripMenuItem.Name = "c语言编程CToolStripMenuItem";
            c语言编程CToolStripMenuItem.Size = new Size(330, 40);
            c语言编程CToolStripMenuItem.Text = "C语言编程(&C)";
            c语言编程CToolStripMenuItem.Click += c语言编程CToolStripMenuItem_Click;
            // 
            // 模拟OTA协议ToolStripMenuItem
            // 
            模拟OTA协议ToolStripMenuItem.Name = "模拟OTA协议ToolStripMenuItem";
            模拟OTA协议ToolStripMenuItem.Size = new Size(330, 40);
            模拟OTA协议ToolStripMenuItem.Text = "模拟OTA协议编程(&O)";
            模拟OTA协议ToolStripMenuItem.Click += 模拟OTA协议ToolStripMenuItem_Click;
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
            tabPage_主机调试.Controls.Add(groupBox_cmd_program);
            tabPage_主机调试.Location = new Point(4, 37);
            tabPage_主机调试.Margin = new Padding(6, 5, 6, 5);
            tabPage_主机调试.Name = "tabPage_主机调试";
            tabPage_主机调试.Padding = new Padding(6, 5, 6, 5);
            tabPage_主机调试.Size = new Size(1138, 860);
            tabPage_主机调试.TabIndex = 0;
            tabPage_主机调试.Text = "主机调试";
            tabPage_主机调试.UseVisualStyleBackColor = true;
            // 
            // groupBox_cmd_program
            // 
            groupBox_cmd_program.Controls.Add(comboBox_程序指令);
            groupBox_cmd_program.Controls.Add(bt_程序指令);
            groupBox_cmd_program.Controls.Add(comboBox_小游戏);
            groupBox_cmd_program.Controls.Add(bt_小游戏);
            groupBox_cmd_program.Controls.Add(comboBox_sys);
            groupBox_cmd_program.Controls.Add(bt_run_sys);
            groupBox_cmd_program.Controls.Add(comboBox_模式);
            groupBox_cmd_program.Controls.Add(bt_run_mode);
            groupBox_cmd_program.Controls.Add(pictureBox_demo);
            groupBox_cmd_program.Location = new Point(11, 10);
            groupBox_cmd_program.Margin = new Padding(6, 5, 6, 5);
            groupBox_cmd_program.Name = "groupBox_cmd_program";
            groupBox_cmd_program.Padding = new Padding(6, 5, 6, 5);
            groupBox_cmd_program.Size = new Size(1109, 832);
            groupBox_cmd_program.TabIndex = 4;
            groupBox_cmd_program.TabStop = false;
            groupBox_cmd_program.Text = "指令";
            // 
            // comboBox_程序指令
            // 
            comboBox_程序指令.FormattingEnabled = true;
            comboBox_程序指令.Items.AddRange(new object[] { "1档", "2档", "3档", "前进", "后退", "左转", "右转", "掉头", "开始巡线", "停止巡线", "路口左转", "路口右转", "巡线到路口", "左电机正转", "左电机反转", "右电机正转", "右电机反转", "抬头", "低头", "红色", "绿色", "蓝色", "黄色", "紫色", "青色", "灯光开", "灯光关", "你好", "欢迎", "谢谢", "请多关照", "再见", "口哨声", "鸭子", "鸟", "马蹄", "羊", "猫", "狗", "牛", "恐龙", "公鸡", "飞机起飞", "直升机起飞", "汽车启动", "坦克开炮", "循环开始", "循环结束", "循环直到", "等待直到", "有障碍", "无障碍", "等待1s", "随机数", "数字1", "数字2", "数字3", "数字4", "数字5", "数字6", "数字7", "数字8", "数字9", "数字10" });
            comboBox_程序指令.Location = new Point(193, 184);
            comboBox_程序指令.Margin = new Padding(6, 5, 6, 5);
            comboBox_程序指令.Name = "comboBox_程序指令";
            comboBox_程序指令.Size = new Size(275, 36);
            comboBox_程序指令.TabIndex = 64;
            comboBox_程序指令.Text = "前进";
            // 
            // bt_程序指令
            // 
            bt_程序指令.Location = new Point(15, 184);
            bt_程序指令.Margin = new Padding(6, 5, 6, 5);
            bt_程序指令.Name = "bt_程序指令";
            bt_程序指令.Size = new Size(165, 41);
            bt_程序指令.TabIndex = 63;
            bt_程序指令.Text = "程序指令";
            bt_程序指令.UseVisualStyleBackColor = true;
            bt_程序指令.Click += bt_程序指令_Click;
            // 
            // comboBox_小游戏
            // 
            comboBox_小游戏.FormattingEnabled = true;
            comboBox_小游戏.Items.AddRange(new object[] { "贪吃蛇", "赛车", "水果机", "遥控钢琴", "遥控架子鼓（未实现）", "打地鼠（未实现）", "飞机大作战（未实现）", "2048（未实现）", "拼图（未实现）", "水排序（未实现）", "打砖块（未实现）", "跳跳向上（未实现）" });
            comboBox_小游戏.Location = new Point(193, 132);
            comboBox_小游戏.Margin = new Padding(6, 5, 6, 5);
            comboBox_小游戏.Name = "comboBox_小游戏";
            comboBox_小游戏.Size = new Size(275, 36);
            comboBox_小游戏.TabIndex = 62;
            comboBox_小游戏.Text = "贪吃蛇";
            // 
            // bt_小游戏
            // 
            bt_小游戏.Location = new Point(15, 132);
            bt_小游戏.Margin = new Padding(6, 5, 6, 5);
            bt_小游戏.Name = "bt_小游戏";
            bt_小游戏.Size = new Size(165, 41);
            bt_小游戏.TabIndex = 61;
            bt_小游戏.Text = "小游戏";
            bt_小游戏.UseVisualStyleBackColor = true;
            bt_小游戏.Click += bt_小游戏_Click;
            // 
            // comboBox_sys
            // 
            comboBox_sys.FormattingEnabled = true;
            comboBox_sys.Items.AddRange(new object[] { "Bootloader_permission", "BootLoader", "ASR_Enable(0)", "ASR_Enable(1)", "BLE_Enable(0)", "BLE_Enable(1)", "Teach_Enable(0)", "Teach_Enable(1)", "audio_vol(0)", "audio_vol(1)", "audio_vol(2)", "audio_vol(3)", "time_Pag_jump(300)", "if config", "factory_default", "ID_SET", "firmware_default", "bt_prog_matrix_debug", "print_Bt_prog", "Charge_motor_Lock", "IP2315_print_sta", "IP2315_ChargerEn(0)", "IP2315_ChargerEn(1)", "OID_print_sta", "ADC_print_sta", "size", "help", "time", "clear", "cpuid", "reset", "power on", "cat pico.c", "Picoc_run", "Gray_in_calib(0)", "Gray_in_calib(1)", "IMU_Z_calib" });
            comboBox_sys.Location = new Point(191, 79);
            comboBox_sys.Margin = new Padding(6, 5, 6, 5);
            comboBox_sys.Name = "comboBox_sys";
            comboBox_sys.Size = new Size(275, 36);
            comboBox_sys.TabIndex = 58;
            comboBox_sys.Text = "Bootloader_permission";
            // 
            // bt_run_sys
            // 
            bt_run_sys.Location = new Point(15, 79);
            bt_run_sys.Margin = new Padding(6, 5, 6, 5);
            bt_run_sys.Name = "bt_run_sys";
            bt_run_sys.Size = new Size(165, 41);
            bt_run_sys.TabIndex = 57;
            bt_run_sys.Text = "系统";
            bt_run_sys.UseVisualStyleBackColor = true;
            bt_run_sys.Click += bt_run_sys_Click;
            // 
            // comboBox_模式
            // 
            comboBox_模式.FormattingEnabled = true;
            comboBox_模式.Items.AddRange(new object[] { "Pag_desktop", "Pag_desk_voice", "Pag_desk_lively", "Pag_prog_bt", "Pag_prog_Voice", "Pag_prog_run", "Pag_C_run", "Pag_C_stop", "Pag_free_emoji", "Pag_Low_power", "Pag_download_PC", "Pag_sleep", "Pag_bt_bind", "Pag_follow_line", "Pag_follow_line_AI_find", "patrol_AI", "Pag_go_line_RGB", "Pag_operation", "Pag_user_guide", "Pag_PWER_ON", "Pag_PWER_OFF", "Pag_info_BT_break", "Pag_info_BT_connect", "Pag_charge_not_ON", "Pag_charge_full_not_ON", "Pag_LOW_BAT", "Pag_LOW_BAT_PWER_OFF", "Pag_task_mgr", "Pag_debug", "Pag_Factory_mode" });
            comboBox_模式.Location = new Point(191, 30);
            comboBox_模式.Margin = new Padding(6, 5, 6, 5);
            comboBox_模式.Name = "comboBox_模式";
            comboBox_模式.Size = new Size(275, 36);
            comboBox_模式.TabIndex = 56;
            comboBox_模式.Text = "Pag_desktop";
            // 
            // bt_run_mode
            // 
            bt_run_mode.Location = new Point(15, 28);
            bt_run_mode.Margin = new Padding(6, 5, 6, 5);
            bt_run_mode.Name = "bt_run_mode";
            bt_run_mode.Size = new Size(165, 41);
            bt_run_mode.TabIndex = 55;
            bt_run_mode.Text = "模式";
            bt_run_mode.UseVisualStyleBackColor = true;
            bt_run_mode.Click += bt_run_mode_Click;
            // 
            // pictureBox_demo
            // 
            pictureBox_demo.Location = new Point(662, 503);
            pictureBox_demo.Margin = new Padding(6, 5, 6, 5);
            pictureBox_demo.Name = "pictureBox_demo";
            pictureBox_demo.Size = new Size(310, 310);
            pictureBox_demo.TabIndex = 52;
            pictureBox_demo.TabStop = false;
            pictureBox_demo.Click += pictureBox_demo_Click;
            // 
            // TabCont
            // 
            TabCont.Controls.Add(tabPage_主机调试);
            TabCont.Location = new Point(457, 56);
            TabCont.Margin = new Padding(6, 5, 6, 5);
            TabCont.Name = "TabCont";
            TabCont.SelectedIndex = 0;
            TabCont.Size = new Size(1146, 901);
            TabCont.TabIndex = 10;
            TabCont.SelectedIndexChanged += TabCont_SelectedIndexChanged;
            // 
            // timer_com_open
            // 
            timer_com_open.Enabled = true;
            timer_com_open.Interval = 1000;
            timer_com_open.Tick += timer_com_open_Tick;
            // 
            // Text_script
            // 
            Text_script.BorderStyle = BorderStyle.None;
            Text_script.Font = new Font("Courier New", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text_script.Location = new Point(11, 36);
            Text_script.Margin = new Padding(6, 5, 6, 5);
            Text_script.Name = "Text_script";
            Text_script.Size = new Size(357, 796);
            Text_script.TabIndex = 0;
            Text_script.Text = "";
            Text_script.TextChanged += Text_script_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Text_script);
            groupBox2.Location = new Point(1614, 63);
            groupBox2.Margin = new Padding(6, 5, 6, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(6, 5, 6, 5);
            groupBox2.Size = new Size(379, 894);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "记录";
            // 
            // Form_main
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2004, 1006);
            Controls.Add(groupBox2);
            Controls.Add(TabCont);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Controls.Add(groupBox3);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip;
            Margin = new Padding(6, 5, 6, 5);
            Name = "Form_main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pubbo 上位机";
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
            groupBox_cmd_program.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_demo).EndInit();
            TabCont.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox2;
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
        private ToolStripMenuItem 编程工具BToolStripMenuItem;
        private ToolStripMenuItem c语言编程CToolStripMenuItem;
        private ToolStripMenuItem 模拟OTA协议ToolStripMenuItem;
        private ToolStripMenuItem 机器人固件升级ToolStripMenuItem;
        private ToolStripMenuItem 机器人备份固件升级ToolStripMenuItem;
        private ToolStripMenuItem bootloader升级LToolStripMenuItem;
        private ToolStripMenuItem 机器人工厂测试ToolStripMenuItem;
        private ToolStripMenuItem 通信协议分析助手ToolStripMenuItem;
        private ToolStripMenuItem 默认启动项设置ToolStripMenuItem;
        private Button button_扫描串口;
        private TabPage tabPage_主机调试;
        private GroupBox groupBox_cmd_program;
        private PictureBox pictureBox_demo;
        private TabControl TabCont;
        private ComboBox comboBox_模式;
        private Button bt_run_mode;
        private System.Windows.Forms.Timer timer_com_open;
        private ComboBox comboBox_sys;
        private Button bt_run_sys;
        private ToolStripMenuItem 调试DToolStripMenuItem;
        private ToolStripMenuItem 折线图SToolStripMenuItem;
        private ToolStripMenuItem 文本框TToolStripMenuItem;
        private ToolStripMenuItem 汉字内码转换HToolStripMenuItem;
        private ComboBox comboBox_set_start_up;
        private Button bt_set_start_up;
        private ToolStripMenuItem 调试助手PIDPToolStripMenuItem;
        private ComboBox comboBox_小游戏;
        private Button bt_小游戏;
        private ToolStripMenuItem 固件加密工具EToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripStatusLabel tssLabel_Rx_count;
        private ToolStripStatusLabel toolStripStatusLabel4;
        private ToolStripStatusLabel toolStripStatusLabel5;
        private ToolStripStatusLabel tsslabel_ack_count;
        private ToolStripStatusLabel toolStripStatusLabel6;
        private Label label29;
        private PictureBox pictureBox1;
        private ComboBox comboBox_程序指令;
        private Button bt_程序指令;
        private ToolStripMenuItem 文本加密MToolStripMenuItem;
        public static RichTextBox Text_script;
    }
}
