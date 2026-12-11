namespace 移动机器人上位机
{
    partial class Form_debug_chart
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            numericUpDown_xMax = new NumericUpDown();
            numericUpDown_xMin = new NumericUpDown();
            numericUpDown_yMin = new NumericUpDown();
            numericUpDown_yMax = new NumericUpDown();
            timer_refresh = new System.Windows.Forms.Timer(components);
            richTextBox_log = new RichTextBox();
            bt_chart_clean = new Button();
            formsPlot_BWE = new ScottPlot.WinForms.FormsPlot();
            bt_export_csv = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMax).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 17);
            label1.Name = "label1";
            label1.Size = new Size(52, 17);
            label1.TabIndex = 1;
            label1.Text = "横坐标X";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 40);
            label2.Name = "label2";
            label2.Size = new Size(33, 17);
            label2.TabIndex = 2;
            label2.Text = "Max";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 69);
            label3.Name = "label3";
            label3.Size = new Size(30, 17);
            label3.TabIndex = 4;
            label3.Text = "Min";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 161);
            label4.Name = "label4";
            label4.Size = new Size(30, 17);
            label4.TabIndex = 9;
            label4.Text = "Min";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 135);
            label5.Name = "label5";
            label5.Size = new Size(33, 17);
            label5.TabIndex = 7;
            label5.Text = "Max";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 112);
            label6.Name = "label6";
            label6.Size = new Size(51, 17);
            label6.TabIndex = 6;
            label6.Text = "纵坐标Y";
            // 
            // numericUpDown_xMax
            // 
            numericUpDown_xMax.Location = new Point(43, 37);
            numericUpDown_xMax.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDown_xMax.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            numericUpDown_xMax.Name = "numericUpDown_xMax";
            numericUpDown_xMax.Size = new Size(50, 23);
            numericUpDown_xMax.TabIndex = 10;
            numericUpDown_xMax.TextAlign = HorizontalAlignment.Center;
            numericUpDown_xMax.Value = new decimal(new int[] { 500, 0, 0, 0 });
            numericUpDown_xMax.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // numericUpDown_xMin
            // 
            numericUpDown_xMin.Location = new Point(43, 66);
            numericUpDown_xMin.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown_xMin.Name = "numericUpDown_xMin";
            numericUpDown_xMin.Size = new Size(50, 23);
            numericUpDown_xMin.TabIndex = 11;
            numericUpDown_xMin.TextAlign = HorizontalAlignment.Center;
            numericUpDown_xMin.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // numericUpDown_yMin
            // 
            numericUpDown_yMin.Location = new Point(43, 158);
            numericUpDown_yMin.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDown_yMin.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            numericUpDown_yMin.Name = "numericUpDown_yMin";
            numericUpDown_yMin.Size = new Size(50, 23);
            numericUpDown_yMin.TabIndex = 13;
            numericUpDown_yMin.TextAlign = HorizontalAlignment.Center;
            numericUpDown_yMin.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // numericUpDown_yMax
            // 
            numericUpDown_yMax.Location = new Point(43, 132);
            numericUpDown_yMax.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDown_yMax.Minimum = new decimal(new int[] { 100000, 0, 0, int.MinValue });
            numericUpDown_yMax.Name = "numericUpDown_yMax";
            numericUpDown_yMax.Size = new Size(50, 23);
            numericUpDown_yMax.TabIndex = 12;
            numericUpDown_yMax.TextAlign = HorizontalAlignment.Center;
            numericUpDown_yMax.Value = new decimal(new int[] { 4096, 0, 0, 0 });
            numericUpDown_yMax.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // timer_refresh
            // 
            timer_refresh.Enabled = true;
            timer_refresh.Interval = 90;
            timer_refresh.Tick += timer_refresh_Tick;
            // 
            // richTextBox_log
            // 
            richTextBox_log.Location = new Point(1031, 12);
            richTextBox_log.Name = "richTextBox_log";
            richTextBox_log.Size = new Size(226, 437);
            richTextBox_log.TabIndex = 14;
            richTextBox_log.Text = "";
            // 
            // bt_chart_clean
            // 
            bt_chart_clean.Location = new Point(6, 198);
            bt_chart_clean.Name = "bt_chart_clean";
            bt_chart_clean.Size = new Size(88, 29);
            bt_chart_clean.TabIndex = 15;
            bt_chart_clean.Text = "清空";
            bt_chart_clean.UseVisualStyleBackColor = true;
            bt_chart_clean.Click += bt_chart_clean_Click;
            // 
            // formsPlot_BWE
            // 
            formsPlot_BWE.DisplayScale = 1F;
            formsPlot_BWE.Location = new Point(102, 12);
            formsPlot_BWE.Name = "formsPlot_BWE";
            formsPlot_BWE.Size = new Size(900, 500);
            formsPlot_BWE.TabIndex = 20;
            // 
            // bt_export_csv
            // 
            bt_export_csv.Location = new Point(5, 233);
            bt_export_csv.Name = "bt_export_csv";
            bt_export_csv.Size = new Size(88, 29);
            bt_export_csv.TabIndex = 21;
            bt_export_csv.Text = "导出csv";
            bt_export_csv.UseVisualStyleBackColor = true;
            bt_export_csv.Click += bt_export_csv_Click;
            // 
            // Form_debug_chart
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 522);
            Controls.Add(bt_chart_clean);
            Controls.Add(numericUpDown_yMin);
            Controls.Add(numericUpDown_yMax);
            Controls.Add(numericUpDown_xMin);
            Controls.Add(numericUpDown_xMax);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(bt_export_csv);
            Controls.Add(formsPlot_BWE);
            Controls.Add(richTextBox_log);
            Name = "Form_debug_chart";
            Text = "折线图调试";
            Load += Form_debug_chart_Load;
            SizeChanged += Form_debug_chart_SizeChanged;
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMax).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private NumericUpDown numericUpDown_xMax;
        private NumericUpDown numericUpDown_xMin;
        private NumericUpDown numericUpDown_yMin;
        private NumericUpDown numericUpDown_yMax;
        private System.Windows.Forms.Timer timer_refresh;
        private RichTextBox richTextBox_log;
        private Button bt_chart_clean;
        private Button bt_export_csv;
        private static ScottPlot.WinForms.FormsPlot formsPlot_BWE;
    }
}