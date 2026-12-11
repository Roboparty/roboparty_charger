namespace 移动机器人上位机
{
    partial class Form_tool_文本加密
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
            menuStrip1 = new MenuStrip();
            保存ToolStripMenuItem = new ToolStripMenuItem();
            richTextBox = new RichTextBox();
            statusStrip1 = new StatusStrip();
            tSSLabel_log = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { 保存ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1086, 25);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 保存ToolStripMenuItem
            // 
            保存ToolStripMenuItem.Name = "保存ToolStripMenuItem";
            保存ToolStripMenuItem.Size = new Size(59, 21);
            保存ToolStripMenuItem.Text = "保存(&S)";
            保存ToolStripMenuItem.Click += 保存ToolStripMenuItem_Click;
            // 
            // richTextBox
            // 
            richTextBox.BorderStyle = BorderStyle.None;
            richTextBox.Font = new Font("Courier New", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox.Location = new Point(12, 28);
            richTextBox.Name = "richTextBox";
            richTextBox.Size = new Size(1062, 545);
            richTextBox.TabIndex = 1;
            richTextBox.Text = "";
            richTextBox.TextChanged += richTextBox_TextChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { tSSLabel_log, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 581);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1086, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // tSSLabel_log
            // 
            tSSLabel_log.AutoSize = false;
            tSSLabel_log.Name = "tSSLabel_log";
            tSSLabel_log.Size = new Size(300, 17);
            tSSLabel_log.Text = "欢迎使用";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(11, 17);
            toolStripStatusLabel2.Text = "|";
            // 
            // Form_tool_文本加密
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 603);
            Controls.Add(statusStrip1);
            Controls.Add(richTextBox);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form_tool_文本加密";
            Text = "文本加密";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem 保存ToolStripMenuItem;
        private RichTextBox richTextBox;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tSSLabel_log;
        private ToolStripStatusLabel toolStripStatusLabel2;
    }
}