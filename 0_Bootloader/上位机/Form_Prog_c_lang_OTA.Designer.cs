namespace 移动机器人上位机
{
    partial class Form_Prog_c_lang_OTA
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
            校准Z轴ToolStripMenuItem = new ToolStripMenuItem();
            关于AToolStripMenuItem = new ToolStripMenuItem();
            groupBox2 = new GroupBox();
            bt_格式化 = new Button();
            button_清空 = new Button();
            button_运行 = new Button();
            button_下载 = new Button();
            Text_script = new RichTextBox();
            statusStrip = new StatusStrip();
            tSSta_Label_log = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel8 = new ToolStripStatusLabel();
            tSS_Label_byte = new ToolStripStatusLabel();
            toolStripStatusLabel10 = new ToolStripStatusLabel();
            progressBar_升级 = new ToolStripProgressBar();
            label_升级进度 = new ToolStripStatusLabel();
            toolStripStatusLabel9 = new ToolStripStatusLabel();
            帮助HToolStripMenuItem = new ToolStripMenuItem();
            TextBox_升级日志 = new RichTextBox();
            标定灰度传感器ToolStripMenuItem = new ToolStripMenuItem();
            menuStrip = new MenuStrip();
            文件FToolStripMenuItem = new ToolStripMenuItem();
            新建NToolStripMenuItem = new ToolStripMenuItem();
            打开OToolStripMenuItem = new ToolStripMenuItem();
            保存SToolStripMenuItem = new ToolStripMenuItem();
            退出QToolStripMenuItem = new ToolStripMenuItem();
            窗口WToolStripMenuItem = new ToolStripMenuItem();
            绘图DToolStripMenuItem = new ToolStripMenuItem();
            c语言编程CToolStripMenuItem = new ToolStripMenuItem();
            设置SToolStripMenuItem = new ToolStripMenuItem();
            groupBox2.SuspendLayout();
            statusStrip.SuspendLayout();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // 校准Z轴ToolStripMenuItem
            // 
            校准Z轴ToolStripMenuItem.Name = "校准Z轴ToolStripMenuItem";
            校准Z轴ToolStripMenuItem.Size = new Size(160, 22);
            校准Z轴ToolStripMenuItem.Text = "校准Z轴";
            // 
            // 关于AToolStripMenuItem
            // 
            关于AToolStripMenuItem.Name = "关于AToolStripMenuItem";
            关于AToolStripMenuItem.Size = new Size(116, 22);
            关于AToolStripMenuItem.Text = "关于(&A)";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(bt_格式化);
            groupBox2.Controls.Add(button_清空);
            groupBox2.Controls.Add(button_运行);
            groupBox2.Controls.Add(button_下载);
            groupBox2.Controls.Add(Text_script);
            groupBox2.Location = new Point(12, 37);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(744, 528);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "脚本";
            // 
            // bt_格式化
            // 
            bt_格式化.Location = new Point(6, 491);
            bt_格式化.Name = "bt_格式化";
            bt_格式化.Size = new Size(86, 23);
            bt_格式化.TabIndex = 12;
            bt_格式化.Text = "格式化代码";
            bt_格式化.UseVisualStyleBackColor = true;
            bt_格式化.Click += bt_格式化_Click;
            // 
            // button_清空
            // 
            button_清空.Location = new Point(410, 491);
            button_清空.Name = "button_清空";
            button_清空.Size = new Size(104, 23);
            button_清空.TabIndex = 11;
            button_清空.Text = "清空";
            button_清空.UseVisualStyleBackColor = true;
            button_清空.Click += button_清空_Click;
            // 
            // button_运行
            // 
            button_运行.Location = new Point(630, 491);
            button_运行.Name = "button_运行";
            button_运行.Size = new Size(104, 23);
            button_运行.TabIndex = 10;
            button_运行.Text = "运行(F8)";
            button_运行.UseVisualStyleBackColor = true;
            button_运行.Click += button_运行_Click;
            // 
            // button_下载
            // 
            button_下载.Location = new Point(520, 491);
            button_下载.Name = "button_下载";
            button_下载.Size = new Size(104, 23);
            button_下载.TabIndex = 9;
            button_下载.Text = "下载(F7)";
            button_下载.UseVisualStyleBackColor = true;
            button_下载.Click += button_下载_Click;
            button_下载.KeyDown += button_下载_KeyDown;
            // 
            // Text_script
            // 
            Text_script.BorderStyle = BorderStyle.None;
            Text_script.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text_script.Location = new Point(6, 22);
            Text_script.Name = "Text_script";
            Text_script.Size = new Size(728, 463);
            Text_script.TabIndex = 0;
            Text_script.Text = "";
            Text_script.TextChanged += Text_script_TextChanged;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { tSSta_Label_log, toolStripStatusLabel1, toolStripStatusLabel8, tSS_Label_byte, toolStripStatusLabel10, progressBar_升级, label_升级进度, toolStripStatusLabel9 });
            statusStrip.Location = new Point(0, 580);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1018, 22);
            statusStrip.TabIndex = 16;
            statusStrip.Text = "statusStrip1";
            // 
            // tSSta_Label_log
            // 
            tSSta_Label_log.AutoSize = false;
            tSSta_Label_log.Name = "tSSta_Label_log";
            tSSta_Label_log.Size = new Size(200, 17);
            tSSta_Label_log.Text = "欢迎使用";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(19, 17);
            toolStripStatusLabel1.Text = " | ";
            // 
            // toolStripStatusLabel8
            // 
            toolStripStatusLabel8.Name = "toolStripStatusLabel8";
            toolStripStatusLabel8.Size = new Size(36, 17);
            toolStripStatusLabel8.Text = "Byte:";
            // 
            // tSS_Label_byte
            // 
            tSS_Label_byte.Name = "tSS_Label_byte";
            tSS_Label_byte.Size = new Size(15, 17);
            tSS_Label_byte.Text = "0";
            // 
            // toolStripStatusLabel10
            // 
            toolStripStatusLabel10.Name = "toolStripStatusLabel10";
            toolStripStatusLabel10.Size = new Size(19, 17);
            toolStripStatusLabel10.Text = " | ";
            // 
            // progressBar_升级
            // 
            progressBar_升级.Name = "progressBar_升级";
            progressBar_升级.Size = new Size(100, 16);
            // 
            // label_升级进度
            // 
            label_升级进度.Name = "label_升级进度";
            label_升级进度.Size = new Size(26, 17);
            label_升级进度.Text = "0%";
            // 
            // toolStripStatusLabel9
            // 
            toolStripStatusLabel9.Name = "toolStripStatusLabel9";
            toolStripStatusLabel9.Size = new Size(19, 17);
            toolStripStatusLabel9.Text = " | ";
            // 
            // 帮助HToolStripMenuItem
            // 
            帮助HToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 关于AToolStripMenuItem });
            帮助HToolStripMenuItem.Name = "帮助HToolStripMenuItem";
            帮助HToolStripMenuItem.Size = new Size(61, 21);
            帮助HToolStripMenuItem.Text = "帮助(&H)";
            // 
            // TextBox_升级日志
            // 
            TextBox_升级日志.BorderStyle = BorderStyle.None;
            TextBox_升级日志.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextBox_升级日志.Location = new Point(762, 60);
            TextBox_升级日志.Name = "TextBox_升级日志";
            TextBox_升级日志.Size = new Size(249, 509);
            TextBox_升级日志.TabIndex = 17;
            TextBox_升级日志.Text = "";
            // 
            // 标定灰度传感器ToolStripMenuItem
            // 
            标定灰度传感器ToolStripMenuItem.Name = "标定灰度传感器ToolStripMenuItem";
            标定灰度传感器ToolStripMenuItem.Size = new Size(160, 22);
            标定灰度传感器ToolStripMenuItem.Text = "校准灰度传感器";
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { 文件FToolStripMenuItem, 窗口WToolStripMenuItem, 设置SToolStripMenuItem, 帮助HToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1018, 25);
            menuStrip.TabIndex = 14;
            menuStrip.Text = "menuStrip1";
            // 
            // 文件FToolStripMenuItem
            // 
            文件FToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 新建NToolStripMenuItem, 打开OToolStripMenuItem, 保存SToolStripMenuItem, 退出QToolStripMenuItem });
            文件FToolStripMenuItem.Name = "文件FToolStripMenuItem";
            文件FToolStripMenuItem.Size = new Size(58, 21);
            文件FToolStripMenuItem.Text = "文件(&F)";
            // 
            // 新建NToolStripMenuItem
            // 
            新建NToolStripMenuItem.Name = "新建NToolStripMenuItem";
            新建NToolStripMenuItem.Size = new Size(118, 22);
            新建NToolStripMenuItem.Text = "新建(&N)";
            // 
            // 打开OToolStripMenuItem
            // 
            打开OToolStripMenuItem.Name = "打开OToolStripMenuItem";
            打开OToolStripMenuItem.Size = new Size(118, 22);
            打开OToolStripMenuItem.Text = "打开(&O)";
            打开OToolStripMenuItem.Click += 打开OToolStripMenuItem_Click;
            // 
            // 保存SToolStripMenuItem
            // 
            保存SToolStripMenuItem.Name = "保存SToolStripMenuItem";
            保存SToolStripMenuItem.Size = new Size(118, 22);
            保存SToolStripMenuItem.Text = "保存(&S)";
            // 
            // 退出QToolStripMenuItem
            // 
            退出QToolStripMenuItem.Name = "退出QToolStripMenuItem";
            退出QToolStripMenuItem.Size = new Size(118, 22);
            退出QToolStripMenuItem.Text = "退出(&X)";
            // 
            // 窗口WToolStripMenuItem
            // 
            窗口WToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 绘图DToolStripMenuItem, c语言编程CToolStripMenuItem });
            窗口WToolStripMenuItem.Name = "窗口WToolStripMenuItem";
            窗口WToolStripMenuItem.Size = new Size(64, 21);
            窗口WToolStripMenuItem.Text = "工具(&W)";
            // 
            // 绘图DToolStripMenuItem
            // 
            绘图DToolStripMenuItem.Name = "绘图DToolStripMenuItem";
            绘图DToolStripMenuItem.Size = new Size(148, 22);
            绘图DToolStripMenuItem.Text = "绘图(&D)";
            // 
            // c语言编程CToolStripMenuItem
            // 
            c语言编程CToolStripMenuItem.Name = "c语言编程CToolStripMenuItem";
            c语言编程CToolStripMenuItem.Size = new Size(148, 22);
            c语言编程CToolStripMenuItem.Text = "C语言编程(&C)";
            // 
            // 设置SToolStripMenuItem
            // 
            设置SToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 标定灰度传感器ToolStripMenuItem, 校准Z轴ToolStripMenuItem });
            设置SToolStripMenuItem.Name = "设置SToolStripMenuItem";
            设置SToolStripMenuItem.Size = new Size(59, 21);
            设置SToolStripMenuItem.Text = "设置(&S)";
            // 
            // Form_Prog_c_lang_OTA
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1018, 602);
            Controls.Add(groupBox2);
            Controls.Add(statusStrip);
            Controls.Add(TextBox_升级日志);
            Controls.Add(menuStrip);
            Name = "Form_Prog_c_lang_OTA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "模拟OTA协议";
            groupBox2.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripMenuItem 校准Z轴ToolStripMenuItem;
        private ToolStripMenuItem 关于AToolStripMenuItem;
        private GroupBox groupBox2;
        private Button bt_格式化;
        private Button button_清空;
        private Button button_运行;
        private Button button_下载;
        private RichTextBox Text_script;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel tSSta_Label_log;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel8;
        private ToolStripStatusLabel tSS_Label_byte;
        private ToolStripStatusLabel toolStripStatusLabel10;
        private ToolStripProgressBar progressBar_升级;
        private ToolStripStatusLabel label_升级进度;
        private ToolStripStatusLabel toolStripStatusLabel9;
        private ToolStripMenuItem 帮助HToolStripMenuItem;
        private RichTextBox TextBox_升级日志;
        private ToolStripMenuItem 标定灰度传感器ToolStripMenuItem;
        private MenuStrip menuStrip;
        private ToolStripMenuItem 文件FToolStripMenuItem;
        private ToolStripMenuItem 新建NToolStripMenuItem;
        private ToolStripMenuItem 打开OToolStripMenuItem;
        private ToolStripMenuItem 保存SToolStripMenuItem;
        private ToolStripMenuItem 退出QToolStripMenuItem;
        private ToolStripMenuItem 窗口WToolStripMenuItem;
        private ToolStripMenuItem 绘图DToolStripMenuItem;
        private ToolStripMenuItem c语言编程CToolStripMenuItem;
        private ToolStripMenuItem 设置SToolStripMenuItem;
    }
}