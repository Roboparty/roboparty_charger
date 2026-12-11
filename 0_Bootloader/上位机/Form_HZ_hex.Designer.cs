namespace 移动机器人上位机
{
    partial class Form_HZ_hex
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
            richTextBox_汉字输入 = new RichTextBox();
            richTextBox_GBK编码 = new RichTextBox();
            richTextBox_UTF8编码 = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            bt_转换 = new Button();
            SuspendLayout();
            // 
            // richTextBox_汉字输入
            // 
            richTextBox_汉字输入.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox_汉字输入.Location = new Point(12, 33);
            richTextBox_汉字输入.Name = "richTextBox_汉字输入";
            richTextBox_汉字输入.Size = new Size(400, 98);
            richTextBox_汉字输入.TabIndex = 0;
            richTextBox_汉字输入.Text = "";
            richTextBox_汉字输入.TextChanged += richTextBox_汉字输入_TextChanged;
            // 
            // richTextBox_GBK编码
            // 
            richTextBox_GBK编码.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox_GBK编码.Location = new Point(12, 181);
            richTextBox_GBK编码.Name = "richTextBox_GBK编码";
            richTextBox_GBK编码.Size = new Size(400, 98);
            richTextBox_GBK编码.TabIndex = 1;
            richTextBox_GBK编码.Text = "";
            richTextBox_GBK编码.TextChanged += richTextBox_GBK编码_TextChanged;
            // 
            // richTextBox_UTF8编码
            // 
            richTextBox_UTF8编码.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox_UTF8编码.Location = new Point(12, 329);
            richTextBox_UTF8编码.Name = "richTextBox_UTF8编码";
            richTextBox_UTF8编码.Size = new Size(400, 98);
            richTextBox_UTF8编码.TabIndex = 2;
            richTextBox_UTF8编码.Text = "";
            richTextBox_UTF8编码.TextChanged += richTextBox_UTF8编码_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 161);
            label1.Name = "label1";
            label1.Size = new Size(57, 17);
            label1.TabIndex = 3;
            label1.Text = "GBK编码";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 309);
            label2.Name = "label2";
            label2.Size = new Size(61, 17);
            label2.TabIndex = 4;
            label2.Text = "UTF8编码";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 13);
            label3.Name = "label3";
            label3.Size = new Size(56, 17);
            label3.TabIndex = 5;
            label3.Text = "汉字输入";
            // 
            // bt_转换
            // 
            bt_转换.Location = new Point(315, 137);
            bt_转换.Name = "bt_转换";
            bt_转换.Size = new Size(97, 25);
            bt_转换.TabIndex = 6;
            bt_转换.Text = "转换";
            bt_转换.UseVisualStyleBackColor = true;
            bt_转换.Click += bt_转换_Click;
            // 
            // Form_HZ_hex
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 440);
            Controls.Add(bt_转换);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(richTextBox_UTF8编码);
            Controls.Add(richTextBox_GBK编码);
            Controls.Add(richTextBox_汉字输入);
            Name = "Form_HZ_hex";
            Text = "汉字内码";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox_汉字输入;
        private RichTextBox richTextBox_GBK编码;
        private RichTextBox richTextBox_UTF8编码;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button bt_转换;
    }
}