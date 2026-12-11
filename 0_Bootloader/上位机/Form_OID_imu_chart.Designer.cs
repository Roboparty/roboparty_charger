namespace 移动机器人上位机
{
    partial class Form_OID_imu_chart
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
            formsPlot_BWE = new ScottPlot.WinForms.FormsPlot();
            timer_refresh = new System.Windows.Forms.Timer(components);
            numericUpDown_yMin = new NumericUpDown();
            numericUpDown_yMax = new NumericUpDown();
            numericUpDown_xMin = new NumericUpDown();
            numericUpDown_xMax = new NumericUpDown();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            bt_OID_隐藏X = new Button();
            bt_OID_隐藏Y = new Button();
            bt_OID_隐藏Z = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMax).BeginInit();
            SuspendLayout();
            // 
            // formsPlot_BWE
            // 
            formsPlot_BWE.DisplayScale = 1F;
            formsPlot_BWE.Location = new Point(102, 12);
            formsPlot_BWE.Name = "formsPlot_BWE";
            formsPlot_BWE.Size = new Size(1790, 937);
            formsPlot_BWE.TabIndex = 20;
            // 
            // timer_refresh
            // 
            timer_refresh.Enabled = true;
            timer_refresh.Interval = 20;
            timer_refresh.Tick += timer_refresh_Tick;
            // 
            // numericUpDown_yMin
            // 
            numericUpDown_yMin.Location = new Point(46, 169);
            numericUpDown_yMin.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown_yMin.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDown_yMin.Name = "numericUpDown_yMin";
            numericUpDown_yMin.Size = new Size(50, 23);
            numericUpDown_yMin.TabIndex = 30;
            numericUpDown_yMin.TextAlign = HorizontalAlignment.Center;
            numericUpDown_yMin.Value = new decimal(new int[] { 500, 0, 0, int.MinValue });
            numericUpDown_yMin.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // numericUpDown_yMax
            // 
            numericUpDown_yMax.Location = new Point(46, 143);
            numericUpDown_yMax.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown_yMax.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDown_yMax.Name = "numericUpDown_yMax";
            numericUpDown_yMax.Size = new Size(50, 23);
            numericUpDown_yMax.TabIndex = 29;
            numericUpDown_yMax.TextAlign = HorizontalAlignment.Center;
            numericUpDown_yMax.Value = new decimal(new int[] { 500, 0, 0, 0 });
            numericUpDown_yMax.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // numericUpDown_xMin
            // 
            numericUpDown_xMin.Location = new Point(46, 77);
            numericUpDown_xMin.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown_xMin.Name = "numericUpDown_xMin";
            numericUpDown_xMin.Size = new Size(50, 23);
            numericUpDown_xMin.TabIndex = 28;
            numericUpDown_xMin.TextAlign = HorizontalAlignment.Center;
            numericUpDown_xMin.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // numericUpDown_xMax
            // 
            numericUpDown_xMax.Location = new Point(46, 48);
            numericUpDown_xMax.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown_xMax.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            numericUpDown_xMax.Name = "numericUpDown_xMax";
            numericUpDown_xMax.Size = new Size(50, 23);
            numericUpDown_xMax.TabIndex = 27;
            numericUpDown_xMax.TextAlign = HorizontalAlignment.Center;
            numericUpDown_xMax.Value = new decimal(new int[] { 500, 0, 0, 0 });
            numericUpDown_xMax.ValueChanged += numericUpDown_Range_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 172);
            label4.Name = "label4";
            label4.Size = new Size(30, 17);
            label4.TabIndex = 26;
            label4.Text = "Min";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 146);
            label5.Name = "label5";
            label5.Size = new Size(33, 17);
            label5.TabIndex = 25;
            label5.Text = "Max";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(28, 123);
            label6.Name = "label6";
            label6.Size = new Size(51, 17);
            label6.TabIndex = 24;
            label6.Text = "纵坐标Y";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 80);
            label3.Name = "label3";
            label3.Size = new Size(30, 17);
            label3.TabIndex = 23;
            label3.Text = "Min";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 51);
            label2.Name = "label2";
            label2.Size = new Size(33, 17);
            label2.TabIndex = 22;
            label2.Text = "Max";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 28);
            label1.Name = "label1";
            label1.Size = new Size(52, 17);
            label1.TabIndex = 21;
            label1.Text = "横坐标X";
            // 
            // bt_OID_隐藏X
            // 
            bt_OID_隐藏X.Location = new Point(12, 228);
            bt_OID_隐藏X.Name = "bt_OID_隐藏X";
            bt_OID_隐藏X.Size = new Size(89, 25);
            bt_OID_隐藏X.TabIndex = 72;
            bt_OID_隐藏X.Text = "显示/隐藏X";
            bt_OID_隐藏X.UseVisualStyleBackColor = true;
            bt_OID_隐藏X.Click += bt_OID_隐藏X_Click;
            // 
            // bt_OID_隐藏Y
            // 
            bt_OID_隐藏Y.Location = new Point(12, 259);
            bt_OID_隐藏Y.Name = "bt_OID_隐藏Y";
            bt_OID_隐藏Y.Size = new Size(89, 25);
            bt_OID_隐藏Y.TabIndex = 73;
            bt_OID_隐藏Y.Text = "显示/隐藏Y";
            bt_OID_隐藏Y.UseVisualStyleBackColor = true;
            bt_OID_隐藏Y.Click += bt_OID_隐藏Y_Click;
            // 
            // bt_OID_隐藏Z
            // 
            bt_OID_隐藏Z.Location = new Point(12, 290);
            bt_OID_隐藏Z.Name = "bt_OID_隐藏Z";
            bt_OID_隐藏Z.Size = new Size(89, 25);
            bt_OID_隐藏Z.TabIndex = 74;
            bt_OID_隐藏Z.Text = "显示/隐藏Z";
            bt_OID_隐藏Z.UseVisualStyleBackColor = true;
            bt_OID_隐藏Z.Click += bt_OID_隐藏Z_Click;
            // 
            // Form_OID_imu_chart
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 961);
            Controls.Add(bt_OID_隐藏Z);
            Controls.Add(bt_OID_隐藏Y);
            Controls.Add(bt_OID_隐藏X);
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
            Controls.Add(formsPlot_BWE);
            Name = "Form_OID_imu_chart";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form_OID_imu_chart";
            WindowState = FormWindowState.Maximized;
            Load += Form_OID_imu_chart_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_yMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_xMax).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ScottPlot.WinForms.FormsPlot formsPlot_BWE;
        private System.Windows.Forms.Timer timer_refresh;
        private NumericUpDown numericUpDown_yMin;
        private NumericUpDown numericUpDown_yMax;
        private NumericUpDown numericUpDown_xMin;
        private NumericUpDown numericUpDown_xMax;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button bt_OID_隐藏X;
        private Button bt_OID_隐藏Y;
        private Button bt_OID_隐藏Z;
    }
}