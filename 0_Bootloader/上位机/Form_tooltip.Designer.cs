namespace 移动机器人上位机
{
    partial class Form_tooltip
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
            components = new System.ComponentModel.Container();
            label_tooltip = new Label();
            timer_auto_close = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // label_tooltip
            // 
            label_tooltip.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label_tooltip.Location = new Point(12, 9);
            label_tooltip.Name = "label_tooltip";
            label_tooltip.Size = new Size(260, 143);
            label_tooltip.TabIndex = 0;
            label_tooltip.Text = "label";
            label_tooltip.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer_auto_close
            // 
            timer_auto_close.Enabled = true;
            timer_auto_close.Interval = 2000;
            timer_auto_close.Tick += timer_auto_close_Tick;
            // 
            // Form_tooltip
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 161);
            ControlBox = false;
            Controls.Add(label_tooltip);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_tooltip";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "提示框";
            Load += Form_tooltip_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label label_tooltip;
        private System.Windows.Forms.Timer timer_auto_close;
    }
}