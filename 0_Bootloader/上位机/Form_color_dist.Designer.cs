namespace 移动机器人上位机
{
    partial class Form_color_dist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_color_dist));
            label_VB = new Label();
            label_VG = new Label();
            label_VR = new Label();
            bt_color_show = new Button();
            bt_color_res = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            timer_refresh = new System.Windows.Forms.Timer(components);
            label_L = new Label();
            label_S = new Label();
            label_H = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label_PR = new Label();
            label_PG = new Label();
            label_PB = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label_PL = new Label();
            label_PS = new Label();
            label_PH = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label_VB
            // 
            label_VB.AutoSize = true;
            label_VB.Location = new Point(330, 143);
            label_VB.Name = "label_VB";
            label_VB.Size = new Size(29, 17);
            label_VB.TabIndex = 11;
            label_VB.Text = "255";
            // 
            // label_VG
            // 
            label_VG.AutoSize = true;
            label_VG.Location = new Point(330, 108);
            label_VG.Name = "label_VG";
            label_VG.Size = new Size(29, 17);
            label_VG.TabIndex = 10;
            label_VG.Text = "255";
            // 
            // label_VR
            // 
            label_VR.AutoSize = true;
            label_VR.Location = new Point(330, 73);
            label_VR.Name = "label_VR";
            label_VR.Size = new Size(29, 17);
            label_VR.TabIndex = 9;
            label_VR.Text = "255";
            // 
            // bt_color_show
            // 
            bt_color_show.Font = new Font("Microsoft YaHei UI", 10.5F);
            bt_color_show.Location = new Point(69, 25);
            bt_color_show.Name = "bt_color_show";
            bt_color_show.Size = new Size(255, 30);
            bt_color_show.TabIndex = 12;
            bt_color_show.Text = "0xffffff";
            bt_color_show.UseVisualStyleBackColor = true;
            // 
            // bt_color_res
            // 
            bt_color_res.Font = new Font("Microsoft YaHei UI", 10.5F);
            bt_color_res.Location = new Point(449, 25);
            bt_color_res.Name = "bt_color_res";
            bt_color_res.Size = new Size(240, 30);
            bt_color_res.TabIndex = 13;
            bt_color_res.Text = "None";
            bt_color_res.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8 });
            dataGridView1.Location = new Point(12, 214);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(735, 357);
            dataGridView1.TabIndex = 14;
            // 
            // Column1
            // 
            Column1.HeaderText = "传感器数据";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "R";
            Column2.Name = "Column2";
            Column2.Width = 50;
            // 
            // Column3
            // 
            Column3.HeaderText = "G";
            Column3.Name = "Column3";
            Column3.Width = 50;
            // 
            // Column4
            // 
            Column4.HeaderText = "B";
            Column4.Name = "Column4";
            Column4.Width = 50;
            // 
            // Column5
            // 
            Column5.HeaderText = "H";
            Column5.Name = "Column5";
            Column5.Width = 50;
            // 
            // Column6
            // 
            Column6.HeaderText = "S";
            Column6.Name = "Column6";
            Column6.Width = 50;
            // 
            // Column7
            // 
            Column7.HeaderText = "L";
            Column7.Name = "Column7";
            Column7.Width = 50;
            // 
            // Column8
            // 
            Column8.HeaderText = "备注";
            Column8.Name = "Column8";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 33);
            label1.Name = "label1";
            label1.Size = new Size(56, 17);
            label1.TabIndex = 15;
            label1.Text = "传感器：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(407, 33);
            label2.Name = "label2";
            label2.Size = new Size(44, 17);
            label2.TabIndex = 16;
            label2.Text = "识别：";
            // 
            // timer_refresh
            // 
            timer_refresh.Enabled = true;
            timer_refresh.Interval = 500;
            timer_refresh.Tick += timer_refresh_Tick;
            // 
            // label_L
            // 
            label_L.AutoSize = true;
            label_L.Location = new Point(698, 140);
            label_L.Name = "label_L";
            label_L.Size = new Size(29, 17);
            label_L.TabIndex = 22;
            label_L.Text = "240";
            // 
            // label_S
            // 
            label_S.AutoSize = true;
            label_S.Location = new Point(698, 105);
            label_S.Name = "label_S";
            label_S.Size = new Size(29, 17);
            label_S.TabIndex = 21;
            label_S.Text = "240";
            // 
            // label_H
            // 
            label_H.AutoSize = true;
            label_H.Location = new Point(698, 70);
            label_H.Name = "label_H";
            label_H.Size = new Size(29, 17);
            label_H.TabIndex = 20;
            label_H.Text = "240";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 143);
            label3.Name = "label3";
            label3.Size = new Size(40, 17);
            label3.TabIndex = 31;
            label3.Text = "蓝色B";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 108);
            label4.Name = "label4";
            label4.Size = new Size(41, 17);
            label4.TabIndex = 30;
            label4.Text = "绿色G";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 73);
            label5.Name = "label5";
            label5.Size = new Size(40, 17);
            label5.TabIndex = 29;
            label5.Text = "红色R";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(404, 143);
            label6.Name = "label6";
            label6.Size = new Size(38, 17);
            label6.TabIndex = 34;
            label6.Text = "亮度L";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(404, 108);
            label7.Name = "label7";
            label7.Size = new Size(39, 17);
            label7.TabIndex = 33;
            label7.Text = "饱和S";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(403, 73);
            label8.Name = "label8";
            label8.Size = new Size(41, 17);
            label8.TabIndex = 32;
            label8.Text = "色相H";
            // 
            // label_PR
            // 
            label_PR.BackColor = Color.Red;
            label_PR.Location = new Point(69, 69);
            label_PR.Name = "label_PR";
            label_PR.Size = new Size(255, 24);
            label_PR.TabIndex = 35;
            label_PR.Text = "R";
            label_PR.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_PG
            // 
            label_PG.BackColor = Color.Green;
            label_PG.Location = new Point(69, 105);
            label_PG.Name = "label_PG";
            label_PG.Size = new Size(255, 24);
            label_PG.TabIndex = 36;
            label_PG.Text = "G";
            label_PG.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_PB
            // 
            label_PB.BackColor = Color.Blue;
            label_PB.Location = new Point(69, 141);
            label_PB.Name = "label_PB";
            label_PB.Size = new Size(255, 24);
            label_PB.TabIndex = 37;
            label_PB.Text = "B";
            label_PB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.BackColor = Color.Silver;
            label9.Location = new Point(69, 141);
            label9.Name = "label9";
            label9.Size = new Size(255, 24);
            label9.TabIndex = 40;
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.BackColor = Color.Silver;
            label10.Location = new Point(69, 105);
            label10.Name = "label10";
            label10.Size = new Size(255, 24);
            label10.TabIndex = 39;
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.BackColor = Color.Silver;
            label11.Location = new Point(69, 69);
            label11.Name = "label11";
            label11.Size = new Size(255, 24);
            label11.TabIndex = 38;
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            label12.BackColor = Color.Silver;
            label12.Location = new Point(450, 137);
            label12.Name = "label12";
            label12.Size = new Size(240, 24);
            label12.TabIndex = 43;
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            label13.BackColor = Color.Silver;
            label13.Location = new Point(450, 101);
            label13.Name = "label13";
            label13.Size = new Size(240, 24);
            label13.TabIndex = 42;
            label13.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            label14.BackColor = Color.Silver;
            label14.Image = (Image)resources.GetObject("label14.Image");
            label14.Location = new Point(450, 71);
            label14.Name = "label14";
            label14.Size = new Size(240, 12);
            label14.TabIndex = 41;
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_PL
            // 
            label_PL.BackColor = Color.White;
            label_PL.Location = new Point(450, 141);
            label_PL.Name = "label_PL";
            label_PL.Size = new Size(240, 16);
            label_PL.TabIndex = 46;
            label_PL.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_PS
            // 
            label_PS.BackColor = Color.White;
            label_PS.Location = new Point(450, 105);
            label_PS.Name = "label_PS";
            label_PS.Size = new Size(240, 16);
            label_PS.TabIndex = 45;
            label_PS.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_PH
            // 
            label_PH.BackColor = Color.White;
            label_PH.Location = new Point(450, 65);
            label_PH.Name = "label_PH";
            label_PH.Size = new Size(240, 24);
            label_PH.TabIndex = 44;
            label_PH.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Form_color_dist
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(757, 583);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label_L);
            Controls.Add(label_S);
            Controls.Add(label_H);
            Controls.Add(bt_color_res);
            Controls.Add(label2);
            Controls.Add(bt_color_show);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(label_VB);
            Controls.Add(label_VG);
            Controls.Add(label_VR);
            Controls.Add(label_PB);
            Controls.Add(label_PG);
            Controls.Add(label_PR);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(label14);
            Controls.Add(label_PL);
            Controls.Add(label_PS);
            Controls.Add(label_PH);
            Controls.Add(label12);
            Controls.Add(label13);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form_color_dist";
            Text = "颜色识别分析助手";
            Load += Form_color_dist_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_VB;
        private Label label_VG;
        private Label label_VR;
        private Button bt_color_show;
        private Button bt_color_res;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private System.Windows.Forms.Timer timer_refresh;
        private Label label_L;
        private Label label_S;
        private Label label_H;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label_PR;
        private Label label_PG;
        private Label label_PB;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label_PL;
        private Label label_PS;
        private Label label_PH;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
    }
}