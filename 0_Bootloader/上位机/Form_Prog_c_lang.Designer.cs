namespace 移动机器人上位机
{
    partial class Form_Prog_c_lang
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
            TreeNode treeNode1 = new TreeNode("#include <stdio.h>");
            TreeNode treeNode2 = new TreeNode(" ");
            TreeNode treeNode3 = new TreeNode("void fun(){}");
            TreeNode treeNode4 = new TreeNode(" ");
            TreeNode treeNode5 = new TreeNode("int a = 0;");
            TreeNode treeNode6 = new TreeNode("if(1){}");
            TreeNode treeNode7 = new TreeNode("else if(1){}");
            TreeNode treeNode8 = new TreeNode("else{}");
            TreeNode treeNode9 = new TreeNode(" ");
            TreeNode treeNode10 = new TreeNode("switch(a){}");
            TreeNode treeNode11 = new TreeNode("case 0:  break;");
            TreeNode treeNode12 = new TreeNode("default:  break");
            TreeNode treeNode13 = new TreeNode(" ");
            TreeNode treeNode14 = new TreeNode("continue;");
            TreeNode treeNode15 = new TreeNode("break;");
            TreeNode treeNode16 = new TreeNode(" ");
            TreeNode treeNode17 = new TreeNode("for(i=0;i<10;i++){}");
            TreeNode treeNode18 = new TreeNode("while(1){}");
            TreeNode treeNode19 = new TreeNode("do{}while(1);");
            TreeNode treeNode20 = new TreeNode("return;");
            TreeNode treeNode21 = new TreeNode(" ");
            TreeNode treeNode22 = new TreeNode("wait(1);");
            TreeNode treeNode23 = new TreeNode("read_time_s();");
            TreeNode treeNode24 = new TreeNode("timer_reset();");
            TreeNode treeNode25 = new TreeNode("timer_read();");
            TreeNode treeNode26 = new TreeNode("Sys_Reset();");
            TreeNode treeNode27 = new TreeNode("C语言语法", new TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode4, treeNode5, treeNode6, treeNode7, treeNode8, treeNode9, treeNode10, treeNode11, treeNode12, treeNode13, treeNode14, treeNode15, treeNode16, treeNode17, treeNode18, treeNode19, treeNode20, treeNode21, treeNode22, treeNode23, treeNode24, treeNode25, treeNode26 });
            TreeNode treeNode28 = new TreeNode("car_gal(1,30,180,20);");
            TreeNode treeNode29 = new TreeNode("CAR_turn_to_angle(1,180)");
            TreeNode treeNode30 = new TreeNode(" ");
            TreeNode treeNode31 = new TreeNode("motion_pwm_dir (30, forward);");
            TreeNode treeNode32 = new TreeNode("motion_pwm_dir_time (30, forward, 1);");
            TreeNode treeNode33 = new TreeNode("motion_pwm_dir_cm (30, forward, 10);");
            TreeNode treeNode34 = new TreeNode("motion_pwm_dir_angle (30, left, 90);");
            TreeNode treeNode35 = new TreeNode("motion_pwm_dir_angle_imu (30, left, 90);");
            TreeNode treeNode36 = new TreeNode("motion_stop ();");
            TreeNode treeNode37 = new TreeNode(" ");
            TreeNode treeNode38 = new TreeNode("Gray_Sensor_calib ();");
            TreeNode treeNode39 = new TreeNode("motion_follow_line_pwm (30);");
            TreeNode treeNode40 = new TreeNode("motion_follow_line_pwm_time (30, 5);");
            TreeNode treeNode41 = new TreeNode("motion_follow_line_pwm_road (30, T);");
            TreeNode treeNode42 = new TreeNode("motion_turn_line_pwm_dir (30, left);");
            TreeNode treeNode43 = new TreeNode(" ");
            TreeNode treeNode44 = new TreeNode("motion_wheel_pwm_dir(left, 30, positive);");
            TreeNode treeNode45 = new TreeNode("motion_wheel_pwm_dir_time(left, 30, positive, 5);");
            TreeNode treeNode46 = new TreeNode("motion_wheel_pwm_dir_angle(left, 30, positive, 90);");
            TreeNode treeNode47 = new TreeNode("motion_wheel2_pwm_dir(30, positive, 30, positive);");
            TreeNode treeNode48 = new TreeNode("motion_wheel2_pwm_dir_time(30, positive, 30, positive, 5);");
            TreeNode treeNode49 = new TreeNode("motion_wheel2_pwm_dir_angle(30, positive,90 , 30, positive, 90);");
            TreeNode treeNode50 = new TreeNode("motion_wheel_stop(both);");
            TreeNode treeNode51 = new TreeNode(" ");
            TreeNode treeNode52 = new TreeNode("motion_patrol_road(left, 30, 0.1);");
            TreeNode treeNode53 = new TreeNode("motion_patrol_time(30, 5);");
            TreeNode treeNode54 = new TreeNode("motor_set_PWM(left, 30);");
            TreeNode treeNode55 = new TreeNode("motor_read_PWM(left);");
            TreeNode treeNode56 = new TreeNode("motor_run_time(left, 30, 10);");
            TreeNode treeNode57 = new TreeNode("motor_run_angle(left, 30, 90);");
            TreeNode treeNode58 = new TreeNode(" 运动控制（Pubbo1）", new TreeNode[] { treeNode28, treeNode29, treeNode30, treeNode31, treeNode32, treeNode33, treeNode34, treeNode35, treeNode36, treeNode37, treeNode38, treeNode39, treeNode40, treeNode41, treeNode42, treeNode43, treeNode44, treeNode45, treeNode46, treeNode47, treeNode48, treeNode49, treeNode50, treeNode51, treeNode52, treeNode53, treeNode54, treeNode55, treeNode56, treeNode57 });
            TreeNode treeNode59 = new TreeNode("OID_map_set(2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,);");
            TreeNode treeNode60 = new TreeNode("");
            TreeNode treeNode61 = new TreeNode("motion_set_pwm(30);");
            TreeNode treeNode62 = new TreeNode("");
            TreeNode treeNode63 = new TreeNode("motion_go_forward_20cm_cnt(1);");
            TreeNode treeNode64 = new TreeNode("motion_go_backword_20cm_cnt(1);");
            TreeNode treeNode65 = new TreeNode("motion_turn_left_90_cnt(1);");
            TreeNode treeNode66 = new TreeNode("motion_turn_right_90_cnt(1);");
            TreeNode treeNode67 = new TreeNode("");
            TreeNode treeNode68 = new TreeNode("节点178");
            TreeNode treeNode69 = new TreeNode("节点179");
            TreeNode treeNode70 = new TreeNode("节点180");
            TreeNode treeNode71 = new TreeNode("节点181");
            TreeNode treeNode72 = new TreeNode(" 运动控制（Pubbo2）", new TreeNode[] { treeNode59, treeNode60, treeNode61, treeNode62, treeNode63, treeNode64, treeNode65, treeNode66, treeNode67, treeNode68, treeNode69, treeNode70, treeNode71 });
            TreeNode treeNode73 = new TreeNode("LCD_clear(0x000000);");
            TreeNode treeNode74 = new TreeNode("LCD_show_text(0, 0, \"hello\", 0xFFFFFF);");
            TreeNode treeNode75 = new TreeNode("LCD_head_act(head_up);");
            TreeNode treeNode76 = new TreeNode("LCD_set_emoji_color(0xFFFFFF, 0xFFFFFF);");
            TreeNode treeNode77 = new TreeNode("LCD_read_dist() == 0");
            TreeNode treeNode78 = new TreeNode("LCD_show_num(0, 0, \"%d\", 123, 0xff0000);");
            TreeNode treeNode79 = new TreeNode("LCD_show_float(0, 0, 3.14, 0xff0000);");
            TreeNode treeNode80 = new TreeNode("LCD_show_emoji(0);");
            TreeNode treeNode81 = new TreeNode("LCD_show_icon(0, 0, 0);");
            TreeNode treeNode82 = new TreeNode("LCD_show_line(0, 0, 100, 100, 2, 0xff0000);");
            TreeNode treeNode83 = new TreeNode("LCD_show_rect(10, 10, 100, 60, 1, 0xff0000);");
            TreeNode treeNode84 = new TreeNode("LCD_show_circle(200, 200, 100, 1, 0xff0000);");
            TreeNode treeNode85 = new TreeNode("  表情屏   ", new TreeNode[] { treeNode73, treeNode74, treeNode75, treeNode76, treeNode77, treeNode78, treeNode79, treeNode80, treeNode81, treeNode82, treeNode83, treeNode84 });
            TreeNode treeNode86 = new TreeNode("audio_set_vol(80);");
            TreeNode treeNode87 = new TreeNode("audio_play(sys_hello);");
            TreeNode treeNode88 = new TreeNode("audio_piano(piano_1, 0.25);");
            TreeNode treeNode89 = new TreeNode("audio_stop();");
            TreeNode treeNode90 = new TreeNode(" ");
            TreeNode treeNode91 = new TreeNode("LED_set_RGB_a_color(0, white);");
            TreeNode treeNode92 = new TreeNode("LED_wheel_color(left, 0xFFFFFF);");
            TreeNode treeNode93 = new TreeNode("LED_wheel_dir_shift(left, positive, 1);");
            TreeNode treeNode94 = new TreeNode("LED_off_dir(both);");
            TreeNode treeNode95 = new TreeNode(" 声音灯光 ", new TreeNode[] { treeNode86, treeNode87, treeNode88, treeNode89, treeNode90, treeNode91, treeNode92, treeNode93, treeNode94 });
            TreeNode treeNode96 = new TreeNode("matrix_clear();");
            TreeNode treeNode97 = new TreeNode("matrix_show_text(\"hello\");");
            TreeNode treeNode98 = new TreeNode("matrix_show_num(0);");
            TreeNode treeNode99 = new TreeNode("matrix_show_fmt_num(\"%x\", 127);");
            TreeNode treeNode100 = new TreeNode("matrix_set_point(0,0,1);");
            TreeNode treeNode101 = new TreeNode("matrix_toggle_point(0,0);");
            TreeNode treeNode102 = new TreeNode("matrix_show_float(3.14);");
            TreeNode treeNode103 = new TreeNode("matrix_set_all(0);");
            TreeNode treeNode104 = new TreeNode("matrix_show_emoji(0);");
            TreeNode treeNode105 = new TreeNode("matrix_show_image6(0);");
            TreeNode treeNode106 = new TreeNode("matrix_show_image24(0);");
            TreeNode treeNode107 = new TreeNode("emoji_set(emoji_happy);");
            TreeNode treeNode108 = new TreeNode(" 点阵屏幕 ", new TreeNode[] { treeNode96, treeNode97, treeNode98, treeNode99, treeNode100, treeNode101, treeNode102, treeNode103, treeNode104, treeNode105, treeNode106, treeNode107 });
            TreeNode treeNode109 = new TreeNode("key_read(TP_left) == 1");
            TreeNode treeNode110 = new TreeNode("Touch_read_bool==1");
            TreeNode treeNode111 = new TreeNode("bt_key_read(bt_key_up) == 1");
            TreeNode treeNode112 = new TreeNode(" ");
            TreeNode treeNode113 = new TreeNode("adc_read_voltage();");
            TreeNode treeNode114 = new TreeNode(" ");
            TreeNode treeNode115 = new TreeNode("Encoder_clear_count(left);");
            TreeNode treeNode116 = new TreeNode("Encoder_read_count(left);");
            TreeNode treeNode117 = new TreeNode("Encoder_read_speed(left);");
            TreeNode treeNode118 = new TreeNode(" ");
            TreeNode treeNode119 = new TreeNode("IMU_Z_calib();");
            TreeNode treeNode120 = new TreeNode("imu_read(imu_X);");
            TreeNode treeNode121 = new TreeNode("Acc_read_shake_bool");
            TreeNode treeNode122 = new TreeNode(" ");
            TreeNode treeNode123 = new TreeNode("IR_read_dist() == 0");
            TreeNode treeNode124 = new TreeNode("Auto_read_dist();");
            TreeNode treeNode125 = new TreeNode("Auto_read_dist_bool");
            TreeNode treeNode126 = new TreeNode(" ");
            TreeNode treeNode127 = new TreeNode("MIC_read()==0");
            TreeNode treeNode128 = new TreeNode("MICA_read()");
            TreeNode treeNode129 = new TreeNode(" ");
            TreeNode treeNode130 = new TreeNode("Lumin_read();");
            TreeNode treeNode131 = new TreeNode(" ");
            TreeNode treeNode132 = new TreeNode("Gray_in_read(0);");
            TreeNode treeNode133 = new TreeNode("Gray_in_read_line_bool==1");
            TreeNode treeNode134 = new TreeNode(" ");
            TreeNode treeNode135 = new TreeNode("RGB_in_read();");
            TreeNode treeNode136 = new TreeNode("RGB_in_color_read();");
            TreeNode treeNode137 = new TreeNode("  传感器   ", new TreeNode[] { treeNode109, treeNode110, treeNode111, treeNode112, treeNode113, treeNode114, treeNode115, treeNode116, treeNode117, treeNode118, treeNode119, treeNode120, treeNode121, treeNode122, treeNode123, treeNode124, treeNode125, treeNode126, treeNode127, treeNode128, treeNode129, treeNode130, treeNode131, treeNode132, treeNode133, treeNode134, treeNode135, treeNode136 });
            TreeNode treeNode138 = new TreeNode("rand();");
            TreeNode treeNode139 = new TreeNode("random(10,90);");
            TreeNode treeNode140 = new TreeNode("math_modulus(5,10);");
            TreeNode treeNode141 = new TreeNode("math_abs(-50);");
            TreeNode treeNode142 = new TreeNode("math_round(3.14);");
            TreeNode treeNode143 = new TreeNode("math_floor(3.14);");
            TreeNode treeNode144 = new TreeNode("math_ceiling(3.14);");
            TreeNode treeNode145 = new TreeNode("math_sqrt(100);");
            TreeNode treeNode146 = new TreeNode(" ");
            TreeNode treeNode147 = new TreeNode("math_sin(3.14);");
            TreeNode treeNode148 = new TreeNode("math_cos(3.14);");
            TreeNode treeNode149 = new TreeNode("math_tan(3.14);");
            TreeNode treeNode150 = new TreeNode("math_asin(3.14);");
            TreeNode treeNode151 = new TreeNode("math_acos(3.14);");
            TreeNode treeNode152 = new TreeNode("math_atan(3.14);");
            TreeNode treeNode153 = new TreeNode(" ");
            TreeNode treeNode154 = new TreeNode("math_ln(100);");
            TreeNode treeNode155 = new TreeNode("math_log(100);");
            TreeNode treeNode156 = new TreeNode("math_exp(100);");
            TreeNode treeNode157 = new TreeNode("math_pow10(100);");
            TreeNode treeNode158 = new TreeNode("    数学    ", new TreeNode[] { treeNode138, treeNode139, treeNode140, treeNode141, treeNode142, treeNode143, treeNode144, treeNode145, treeNode146, treeNode147, treeNode148, treeNode149, treeNode150, treeNode151, treeNode152, treeNode153, treeNode154, treeNode155, treeNode156, treeNode157 });
            TreeNode treeNode159 = new TreeNode("EX_LED_RGB_set(0xff0000);");
            TreeNode treeNode160 = new TreeNode("EX_Motor_set(100);");
            TreeNode treeNode161 = new TreeNode("EX_hand_left(0);");
            TreeNode treeNode162 = new TreeNode("");
            TreeNode treeNode163 = new TreeNode("res = IMR_read();");
            TreeNode treeNode164 = new TreeNode(" 扩展功能 ", new TreeNode[] { treeNode159, treeNode160, treeNode161, treeNode162, treeNode163 });
            TreeNode treeNode165 = new TreeNode("motion_go_forward_pwm(80);");
            TreeNode treeNode166 = new TreeNode("motion_go_backword_pwm(80);");
            TreeNode treeNode167 = new TreeNode("motion_turn_left_pwm(80);");
            TreeNode treeNode168 = new TreeNode("motion_turn_right_pwm(80);");
            TreeNode treeNode169 = new TreeNode("motion_go_forward_pwm_time(80,2);");
            TreeNode treeNode170 = new TreeNode("motion_go_backword_pwm_time(80,2);");
            TreeNode treeNode171 = new TreeNode("motion_turn_left_pwm_time(80,2);");
            TreeNode treeNode172 = new TreeNode("motion_turn_right_pwm_time(80,2);");
            TreeNode treeNode173 = new TreeNode("motion_go_forward_20cm_pwm_cnt(80,1);");
            TreeNode treeNode174 = new TreeNode("motion_go_backword_20cm_pwm_cnt(80,1);");
            TreeNode treeNode175 = new TreeNode("motion_turn_left_90_pwm_cnt(80,1);");
            TreeNode treeNode176 = new TreeNode("motion_turn_right_90_pwm_cnt(80,1);");
            TreeNode treeNode177 = new TreeNode("motion_follow_line_road_pwm(50);");
            TreeNode treeNode178 = new TreeNode("motion_follow_line_left(50);");
            TreeNode treeNode179 = new TreeNode("motion_follow_line_right(50);");
            TreeNode treeNode180 = new TreeNode("LED_set_RGB_color_act(0,0xff0000);");
            TreeNode treeNode181 = new TreeNode(" 手机 API ", new TreeNode[] { treeNode165, treeNode166, treeNode167, treeNode168, treeNode169, treeNode170, treeNode171, treeNode172, treeNode173, treeNode174, treeNode175, treeNode176, treeNode177, treeNode178, treeNode179, treeNode180 });
            TreeNode treeNode182 = new TreeNode("IIC_Start();");
            TreeNode treeNode183 = new TreeNode("IIC_Stop();");
            TreeNode treeNode184 = new TreeNode("IIC_Send_Byte(0x00);");
            TreeNode treeNode185 = new TreeNode("dat=IIC_Read_Byte(0);");
            TreeNode treeNode186 = new TreeNode("IIC_Wait_Ack();");
            TreeNode treeNode187 = new TreeNode("IIC_Send_Ack(0);");
            TreeNode treeNode188 = new TreeNode("");
            TreeNode treeNode189 = new TreeNode("int sta = IIC_if_online(0xaa);");
            TreeNode treeNode190 = new TreeNode("dat = IIC_Read_a_Reg(0x00, 0x01);");
            TreeNode treeNode191 = new TreeNode("res = IIC_Write_a_reg(0x00, 0x01, 0x02);");
            TreeNode treeNode192 = new TreeNode("  外接 IIC ", new TreeNode[] { treeNode182, treeNode183, treeNode184, treeNode185, treeNode186, treeNode187, treeNode188, treeNode189, treeNode190, treeNode191 });
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Prog_c_lang));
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
            标定灰度传感器ToolStripMenuItem = new ToolStripMenuItem();
            校准Z轴ToolStripMenuItem = new ToolStripMenuItem();
            帮助HToolStripMenuItem = new ToolStripMenuItem();
            关于AToolStripMenuItem = new ToolStripMenuItem();
            bt_停止运行 = new Button();
            bt_格式化 = new Button();
            button_清空 = new Button();
            button_运行 = new Button();
            button_下载 = new Button();
            Text_script = new RichTextBox();
            treeView1 = new TreeView();
            statusStrip = new StatusStrip();
            tSSta_Label_log = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel8 = new ToolStripStatusLabel();
            tSS_Label_byte = new ToolStripStatusLabel();
            toolStripStatusLabel10 = new ToolStripStatusLabel();
            progressBar_升级 = new ToolStripProgressBar();
            label_升级进度 = new ToolStripStatusLabel();
            toolStripStatusLabel9 = new ToolStripStatusLabel();
            TextBox_升级日志 = new RichTextBox();
            toolStrip1 = new ToolStrip();
            toolStripBt_Save = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStrip_Bt_下载 = new ToolStripButton();
            toolStrip_Bt_运行 = new ToolStripButton();
            toolStrip_Bt_停止 = new ToolStripButton();
            comboBox00 = new ComboBox();
            comboBox10 = new ComboBox();
            comboBox20 = new ComboBox();
            comboBox30 = new ComboBox();
            comboBox31 = new ComboBox();
            comboBox21 = new ComboBox();
            comboBox11 = new ComboBox();
            comboBox01 = new ComboBox();
            comboBox32 = new ComboBox();
            comboBox22 = new ComboBox();
            comboBox12 = new ComboBox();
            comboBox02 = new ComboBox();
            comboBox33 = new ComboBox();
            comboBox23 = new ComboBox();
            comboBox13 = new ComboBox();
            comboBox03 = new ComboBox();
            bt_插入地图 = new Button();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { 文件FToolStripMenuItem, 窗口WToolStripMenuItem, 设置SToolStripMenuItem, 帮助HToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1904, 25);
            menuStrip.TabIndex = 9;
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
            保存SToolStripMenuItem.Click += 保存SToolStripMenuItem_Click;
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
            // 标定灰度传感器ToolStripMenuItem
            // 
            标定灰度传感器ToolStripMenuItem.Name = "标定灰度传感器ToolStripMenuItem";
            标定灰度传感器ToolStripMenuItem.Size = new Size(160, 22);
            标定灰度传感器ToolStripMenuItem.Text = "校准灰度传感器";
            // 
            // 校准Z轴ToolStripMenuItem
            // 
            校准Z轴ToolStripMenuItem.Name = "校准Z轴ToolStripMenuItem";
            校准Z轴ToolStripMenuItem.Size = new Size(160, 22);
            校准Z轴ToolStripMenuItem.Text = "校准Z轴";
            // 
            // 帮助HToolStripMenuItem
            // 
            帮助HToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 关于AToolStripMenuItem });
            帮助HToolStripMenuItem.Name = "帮助HToolStripMenuItem";
            帮助HToolStripMenuItem.Size = new Size(61, 21);
            帮助HToolStripMenuItem.Text = "帮助(&H)";
            // 
            // 关于AToolStripMenuItem
            // 
            关于AToolStripMenuItem.Name = "关于AToolStripMenuItem";
            关于AToolStripMenuItem.Size = new Size(116, 22);
            关于AToolStripMenuItem.Text = "关于(&A)";
            // 
            // bt_停止运行
            // 
            bt_停止运行.Location = new Point(1574, 953);
            bt_停止运行.Name = "bt_停止运行";
            bt_停止运行.Size = new Size(105, 23);
            bt_停止运行.TabIndex = 13;
            bt_停止运行.Text = "停止运行(F9)";
            bt_停止运行.UseVisualStyleBackColor = true;
            bt_停止运行.Click += bt_停止运行_Click;
            // 
            // bt_格式化
            // 
            bt_格式化.Location = new Point(318, 953);
            bt_格式化.Name = "bt_格式化";
            bt_格式化.Size = new Size(86, 23);
            bt_格式化.TabIndex = 12;
            bt_格式化.Text = "格式化代码";
            bt_格式化.UseVisualStyleBackColor = true;
            bt_格式化.Click += bt_格式化_Click;
            // 
            // button_清空
            // 
            button_清空.Location = new Point(410, 953);
            button_清空.Name = "button_清空";
            button_清空.Size = new Size(105, 23);
            button_清空.TabIndex = 11;
            button_清空.Text = "清空";
            button_清空.UseVisualStyleBackColor = true;
            button_清空.Click += button_清空_Click;
            // 
            // button_运行
            // 
            button_运行.Location = new Point(1463, 953);
            button_运行.Name = "button_运行";
            button_运行.Size = new Size(105, 23);
            button_运行.TabIndex = 10;
            button_运行.Text = "运行(F8)";
            button_运行.UseVisualStyleBackColor = true;
            button_运行.Click += button_运行_Click;
            // 
            // button_下载
            // 
            button_下载.Location = new Point(1352, 953);
            button_下载.Name = "button_下载";
            button_下载.Size = new Size(105, 23);
            button_下载.TabIndex = 9;
            button_下载.Text = "下载(F7)";
            button_下载.UseVisualStyleBackColor = true;
            button_下载.Click += button_下载_Click;
            // 
            // Text_script
            // 
            Text_script.BorderStyle = BorderStyle.None;
            Text_script.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text_script.Location = new Point(306, 71);
            Text_script.Name = "Text_script";
            Text_script.Size = new Size(1386, 873);
            Text_script.TabIndex = 0;
            Text_script.Text = "float i;\nwhile(1)\n{\n    i=IR_read_dist(0);\n    matrix_show_num(i);\n\n\n    wait(0.1);\n}\n\n";
            Text_script.TextChanged += Text_script_TextChanged;
            Text_script.KeyDown += Text_script_KeyDown;
            // 
            // treeView1
            // 
            treeView1.Font = new Font("Microsoft YaHei UI", 12.75F, FontStyle.Regular, GraphicsUnit.Point, 134);
            treeView1.FullRowSelect = true;
            treeView1.Location = new Point(0, 71);
            treeView1.Name = "treeView1";
            treeNode1.BackColor = Color.FromArgb(192, 255, 192);
            treeNode1.Name = "节点6";
            treeNode1.Text = "#include <stdio.h>";
            treeNode2.Name = "节点14";
            treeNode2.Text = " ";
            treeNode3.BackColor = Color.FromArgb(192, 255, 192);
            treeNode3.Name = "节点7";
            treeNode3.Text = "void fun(){}";
            treeNode4.Name = "节点15";
            treeNode4.Text = " ";
            treeNode5.BackColor = Color.FromArgb(192, 255, 192);
            treeNode5.Name = "节点8";
            treeNode5.Text = "int a = 0;";
            treeNode6.BackColor = Color.FromArgb(192, 255, 192);
            treeNode6.Name = "节点9";
            treeNode6.Text = "if(1){}";
            treeNode7.BackColor = Color.FromArgb(192, 255, 192);
            treeNode7.Name = "节点12";
            treeNode7.Text = "else if(1){}";
            treeNode8.BackColor = Color.FromArgb(192, 255, 192);
            treeNode8.Name = "节点13";
            treeNode8.Text = "else{}";
            treeNode9.Name = "节点16";
            treeNode9.Text = " ";
            treeNode10.BackColor = Color.FromArgb(192, 255, 192);
            treeNode10.Name = "节点17";
            treeNode10.Text = "switch(a){}";
            treeNode11.BackColor = Color.FromArgb(192, 255, 192);
            treeNode11.Name = "节点18";
            treeNode11.Text = "case 0:  break;";
            treeNode12.BackColor = Color.FromArgb(192, 255, 192);
            treeNode12.Name = "节点19";
            treeNode12.Text = "default:  break";
            treeNode13.Name = "节点20";
            treeNode13.Text = " ";
            treeNode14.BackColor = Color.FromArgb(192, 255, 192);
            treeNode14.Name = "节点21";
            treeNode14.Text = "continue;";
            treeNode15.BackColor = Color.FromArgb(192, 255, 192);
            treeNode15.Name = "节点22";
            treeNode15.Text = "break;";
            treeNode16.Name = "节点23";
            treeNode16.Text = " ";
            treeNode17.BackColor = Color.FromArgb(192, 255, 192);
            treeNode17.Name = "节点24";
            treeNode17.Text = "for(i=0;i<10;i++){}";
            treeNode18.BackColor = Color.FromArgb(192, 255, 192);
            treeNode18.Name = "节点25";
            treeNode18.Text = "while(1){}";
            treeNode19.BackColor = Color.FromArgb(192, 255, 192);
            treeNode19.Name = "节点26";
            treeNode19.Text = "do{}while(1);";
            treeNode20.BackColor = Color.FromArgb(192, 255, 192);
            treeNode20.Name = "节点27";
            treeNode20.Text = "return;";
            treeNode21.Name = "节点28";
            treeNode21.Text = " ";
            treeNode22.BackColor = Color.FromArgb(192, 255, 192);
            treeNode22.Name = "节点91";
            treeNode22.Text = "wait(1);";
            treeNode23.BackColor = Color.FromArgb(192, 255, 192);
            treeNode23.Name = "节点92";
            treeNode23.Text = "read_time_s();";
            treeNode24.BackColor = Color.FromArgb(192, 255, 192);
            treeNode24.Name = "节点93";
            treeNode24.Text = "timer_reset();";
            treeNode25.BackColor = Color.FromArgb(192, 255, 192);
            treeNode25.Name = "节点94";
            treeNode25.Text = "timer_read();";
            treeNode26.BackColor = Color.FromArgb(192, 255, 192);
            treeNode26.Name = "节点4";
            treeNode26.Text = "Sys_Reset();";
            treeNode27.BackColor = Color.FromArgb(192, 255, 192);
            treeNode27.Name = "标题1";
            treeNode27.Text = "C语言语法";
            treeNode28.BackColor = Color.FromArgb(255, 192, 192);
            treeNode28.Name = "节点169";
            treeNode28.Text = "car_gal(1,30,180,20);";
            treeNode29.BackColor = Color.FromArgb(255, 192, 192);
            treeNode29.Name = "节点170";
            treeNode29.Text = "CAR_turn_to_angle(1,180)";
            treeNode30.Name = "节点168";
            treeNode30.Text = " ";
            treeNode31.BackColor = Color.FromArgb(255, 192, 192);
            treeNode31.Name = "节点10";
            treeNode31.Text = "motion_pwm_dir (30, forward);";
            treeNode31.ToolTipText = "以（ ）% 动力 （前进、后退、左转、右转）";
            treeNode32.BackColor = Color.FromArgb(255, 192, 192);
            treeNode32.Name = "节点11";
            treeNode32.Text = "motion_pwm_dir_time (30, forward, 1);";
            treeNode32.ToolTipText = "以（ ）% 动力 （前进、后退、左转、右转），持续（ ）秒";
            treeNode33.BackColor = Color.FromArgb(255, 192, 192);
            treeNode33.Name = "节点29";
            treeNode33.Text = "motion_pwm_dir_cm (30, forward, 10);";
            treeNode33.ToolTipText = "以（ ）% 动力 （前进、后退）（ ）cm";
            treeNode34.BackColor = Color.FromArgb(255, 192, 192);
            treeNode34.Name = "节点30";
            treeNode34.Text = "motion_pwm_dir_angle (30, left, 90);";
            treeNode34.ToolTipText = "以（ ）% 动力 （左转、右转）（ ）°";
            treeNode35.BackColor = Color.FromArgb(255, 192, 192);
            treeNode35.Name = "节点166";
            treeNode35.Text = "motion_pwm_dir_angle_imu (30, left, 90);";
            treeNode35.ToolTipText = "以（ ）% 动力 （左转、右转）（ ）°";
            treeNode36.BackColor = Color.FromArgb(255, 192, 192);
            treeNode36.Name = "节点31";
            treeNode36.Text = "motion_stop ();";
            treeNode36.ToolTipText = "停止运动";
            treeNode37.Name = "节点32";
            treeNode37.Text = " ";
            treeNode38.BackColor = Color.FromArgb(255, 192, 192);
            treeNode38.Name = "节点33";
            treeNode38.Text = "Gray_Sensor_calib ();";
            treeNode38.ToolTipText = "黑白检测";
            treeNode39.BackColor = Color.FromArgb(255, 192, 192);
            treeNode39.Name = "节点34";
            treeNode39.Text = "motion_follow_line_pwm (30);";
            treeNode39.ToolTipText = "以（ ）% 动力 巡线前进";
            treeNode40.BackColor = Color.FromArgb(255, 192, 192);
            treeNode40.Name = "节点35";
            treeNode40.Text = "motion_follow_line_pwm_time (30, 5);";
            treeNode40.ToolTipText = "以（ ）% 动力 巡线前进，持续（ ）秒";
            treeNode41.BackColor = Color.FromArgb(255, 192, 192);
            treeNode41.Name = "节点36";
            treeNode41.Text = "motion_follow_line_pwm_road (30, T);";
            treeNode41.ToolTipText = "以（ ）% 动力 巡线前进至（左侧、右侧、T型/十字）路口";
            treeNode42.BackColor = Color.FromArgb(255, 192, 192);
            treeNode42.Name = "节点37";
            treeNode42.Text = "motion_turn_line_pwm_dir (30, left);";
            treeNode42.ToolTipText = "以（ ）% 动力（左转、右转）至下一黑线";
            treeNode43.Name = "节点38";
            treeNode43.Text = " ";
            treeNode44.BackColor = Color.FromArgb(255, 192, 192);
            treeNode44.Name = "节点39";
            treeNode44.Text = "motion_wheel_pwm_dir(left, 30, positive);";
            treeNode44.ToolTipText = "（左轮、右轮，左右轮）以（ ）% 动力 （正传、反转）";
            treeNode45.BackColor = Color.FromArgb(255, 192, 192);
            treeNode45.Name = "节点40";
            treeNode45.Text = "motion_wheel_pwm_dir_time(left, 30, positive, 5);";
            treeNode45.ToolTipText = "（左轮、右轮，左右轮）以（ ）% 动力 （正传、反转），持续（ ）秒";
            treeNode46.BackColor = Color.FromArgb(255, 192, 192);
            treeNode46.Name = "节点41";
            treeNode46.Text = "motion_wheel_pwm_dir_angle(left, 30, positive, 90);";
            treeNode46.ToolTipText = "（左轮、右轮，左右轮）以（ ）% 动力 （正传、反转）（ ）°";
            treeNode47.BackColor = Color.FromArgb(255, 192, 192);
            treeNode47.Name = "节点42";
            treeNode47.Text = "motion_wheel2_pwm_dir(30, positive, 30, positive);";
            treeNode47.ToolTipText = "左轮以（ ）% 动力 （正传、反转），右轮以（ ）% 动力 （正传、反转）";
            treeNode48.BackColor = Color.FromArgb(255, 192, 192);
            treeNode48.Name = "节点43";
            treeNode48.Text = "motion_wheel2_pwm_dir_time(30, positive, 30, positive, 5);";
            treeNode48.ToolTipText = "左轮以（ ）% 动力 （正传、反转），右轮以（ ）% 动力 （正传、反转），持续（ ）秒";
            treeNode49.BackColor = Color.FromArgb(255, 192, 192);
            treeNode49.Name = "节点44";
            treeNode49.Text = "motion_wheel2_pwm_dir_angle(30, positive,90 , 30, positive, 90);";
            treeNode49.ToolTipText = "左轮以（ ）% 动力 （正传、反转），右轮以（ ）% 动力 （正传、反转），转动（ ）°";
            treeNode50.BackColor = Color.FromArgb(255, 192, 192);
            treeNode50.Name = "节点45";
            treeNode50.Text = "motion_wheel_stop(both);";
            treeNode50.ToolTipText = "停止（左轮、右轮、左右轮）转动";
            treeNode51.Name = "节点46";
            treeNode51.Text = " ";
            treeNode52.BackColor = Color.FromArgb(255, 192, 192);
            treeNode52.Name = "节点47";
            treeNode52.Text = "motion_patrol_road(left, 30, 0.1);";
            treeNode53.BackColor = Color.FromArgb(255, 192, 192);
            treeNode53.Name = "节点48";
            treeNode53.Text = "motion_patrol_time(30, 5);";
            treeNode54.BackColor = Color.FromArgb(255, 192, 192);
            treeNode54.Name = "节点49";
            treeNode54.Text = "motor_set_PWM(left, 30);";
            treeNode55.BackColor = Color.FromArgb(255, 192, 192);
            treeNode55.Name = "节点50";
            treeNode55.Text = "motor_read_PWM(left);";
            treeNode56.BackColor = Color.FromArgb(255, 192, 192);
            treeNode56.Name = "节点51";
            treeNode56.Text = "motor_run_time(left, 30, 10);";
            treeNode57.BackColor = Color.FromArgb(255, 192, 192);
            treeNode57.Name = "节点52";
            treeNode57.Text = "motor_run_angle(left, 30, 90);";
            treeNode58.BackColor = Color.FromArgb(255, 192, 192);
            treeNode58.Name = "标题2";
            treeNode58.Text = " 运动控制（Pubbo1）";
            treeNode59.BackColor = Color.FromArgb(255, 192, 192);
            treeNode59.Name = "节点172";
            treeNode59.Text = "OID_map_set(2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,2,);";
            treeNode59.ToolTipText = "设置地图";
            treeNode60.Name = "节点183";
            treeNode60.Text = "";
            treeNode61.BackColor = Color.FromArgb(255, 192, 192);
            treeNode61.Name = "节点167";
            treeNode61.Text = "motion_set_pwm(30);";
            treeNode62.Name = "节点182";
            treeNode62.Text = "";
            treeNode63.BackColor = Color.FromArgb(255, 192, 192);
            treeNode63.Name = "节点173";
            treeNode63.Text = "motion_go_forward_20cm_cnt(1);";
            treeNode63.ToolTipText = "前进1格";
            treeNode64.BackColor = Color.FromArgb(255, 192, 192);
            treeNode64.Name = "节点174";
            treeNode64.Text = "motion_go_backword_20cm_cnt(1);";
            treeNode64.ToolTipText = "后退1格";
            treeNode65.BackColor = Color.FromArgb(255, 192, 192);
            treeNode65.Name = "节点175";
            treeNode65.Text = "motion_turn_left_90_cnt(1);";
            treeNode65.ToolTipText = "左转";
            treeNode66.BackColor = Color.FromArgb(255, 192, 192);
            treeNode66.Name = "节点176";
            treeNode66.Text = "motion_turn_right_90_cnt(1);";
            treeNode66.ToolTipText = "右转";
            treeNode67.BackColor = Color.White;
            treeNode67.Name = "节点177";
            treeNode67.Text = "";
            treeNode68.BackColor = Color.FromArgb(255, 192, 192);
            treeNode68.Name = "节点178";
            treeNode68.Text = "节点178";
            treeNode69.BackColor = Color.FromArgb(255, 192, 192);
            treeNode69.Name = "节点179";
            treeNode69.Text = "节点179";
            treeNode70.BackColor = Color.FromArgb(255, 192, 192);
            treeNode70.Name = "节点180";
            treeNode70.Text = "节点180";
            treeNode71.BackColor = Color.FromArgb(255, 192, 192);
            treeNode71.Name = "节点181";
            treeNode71.Text = "节点181";
            treeNode72.BackColor = Color.FromArgb(255, 192, 192);
            treeNode72.Name = "节点171";
            treeNode72.Text = " 运动控制（Pubbo2）";
            treeNode73.BackColor = Color.FromArgb(224, 224, 224);
            treeNode73.Name = "节点53";
            treeNode73.Text = "LCD_clear(0x000000);";
            treeNode73.ToolTipText = "屏幕显示为（颜色）";
            treeNode74.BackColor = Color.FromArgb(224, 224, 224);
            treeNode74.Name = "节点54";
            treeNode74.Text = "LCD_show_text(0, 0, \"hello\", 0xFFFFFF);";
            treeNode74.ToolTipText = "屏幕显示文字（）在坐标 X:（ ）Y:（ ）颜色（）";
            treeNode75.BackColor = Color.FromArgb(224, 224, 224);
            treeNode75.Name = "节点55";
            treeNode75.Text = "LCD_head_act(head_up);";
            treeNode75.ToolTipText = "（抬头、低头）";
            treeNode76.BackColor = Color.FromArgb(224, 224, 224);
            treeNode76.Name = "节点56";
            treeNode76.Text = "LCD_set_emoji_color(0xFFFFFF, 0xFFFFFF);";
            treeNode76.ToolTipText = "设置表情屏配色 顶部 （） 底部 （）";
            treeNode77.BackColor = Color.FromArgb(224, 224, 224);
            treeNode77.Name = "节点57";
            treeNode77.Text = "LCD_read_dist() == 0";
            treeNode77.ToolTipText = "读取屏幕红外测距";
            treeNode78.BackColor = Color.FromArgb(224, 224, 224);
            treeNode78.Name = "节点5";
            treeNode78.Text = "LCD_show_num(0, 0, \"%d\", 123, 0xff0000);";
            treeNode78.ToolTipText = "液晶屏_显示数字(int16_t 坐标x, int16_t 坐标y, char 格式化, int16_t 数字, uint32_t 颜色);";
            treeNode79.BackColor = Color.FromArgb(224, 224, 224);
            treeNode79.Name = "节点87";
            treeNode79.Text = "LCD_show_float(0, 0, 3.14, 0xff0000);";
            treeNode79.ToolTipText = "液晶屏_显示浮点数";
            treeNode80.BackColor = Color.FromArgb(224, 224, 224);
            treeNode80.Name = "节点88";
            treeNode80.Text = "LCD_show_emoji(0);";
            treeNode80.ToolTipText = "液晶屏_显示表情";
            treeNode81.BackColor = Color.FromArgb(224, 224, 224);
            treeNode81.Name = "节点89";
            treeNode81.Text = "LCD_show_icon(0, 0, 0);";
            treeNode81.ToolTipText = "液晶屏_显示图标";
            treeNode82.BackColor = Color.FromArgb(224, 224, 224);
            treeNode82.Name = "节点90";
            treeNode82.Text = "LCD_show_line(0, 0, 100, 100, 2, 0xff0000);";
            treeNode82.ToolTipText = "液晶屏_画线";
            treeNode83.BackColor = Color.FromArgb(224, 224, 224);
            treeNode83.Name = "节点95";
            treeNode83.Text = "LCD_show_rect(10, 10, 100, 60, 1, 0xff0000);";
            treeNode83.ToolTipText = "液晶屏_画矩形";
            treeNode84.BackColor = Color.FromArgb(224, 224, 224);
            treeNode84.Name = "节点96";
            treeNode84.Text = "LCD_show_circle(200, 200, 100, 1, 0xff0000);";
            treeNode84.ToolTipText = "液晶屏_画圆";
            treeNode85.BackColor = Color.FromArgb(224, 224, 224);
            treeNode85.Name = "标题3";
            treeNode85.Text = "  表情屏   ";
            treeNode86.BackColor = Color.FromArgb(192, 255, 255);
            treeNode86.Name = "节点58";
            treeNode86.Text = "audio_set_vol(80);";
            treeNode86.ToolTipText = "设置音量";
            treeNode87.BackColor = Color.FromArgb(192, 255, 255);
            treeNode87.Name = "节点59";
            treeNode87.Text = "audio_play(sys_hello);";
            treeNode87.ToolTipText = "播放声音";
            treeNode88.BackColor = Color.FromArgb(192, 255, 255);
            treeNode88.Name = "节点60";
            treeNode88.Text = "audio_piano(piano_1, 0.25);";
            treeNode88.ToolTipText = "播放钢琴音";
            treeNode89.BackColor = Color.FromArgb(192, 255, 255);
            treeNode89.Name = "节点61";
            treeNode89.Text = "audio_stop();";
            treeNode89.ToolTipText = "停止播放";
            treeNode90.Name = "节点62";
            treeNode90.Text = " ";
            treeNode91.BackColor = Color.FromArgb(192, 255, 255);
            treeNode91.Name = "节点63";
            treeNode91.Text = "LED_set_RGB_a_color(0, white);";
            treeNode91.ToolTipText = "设置单颗灯颜色";
            treeNode92.BackColor = Color.FromArgb(192, 255, 255);
            treeNode92.Name = "节点64";
            treeNode92.Text = "LED_wheel_color(left, 0xFFFFFF);";
            treeNode92.ToolTipText = "设置轮子颜色";
            treeNode93.BackColor = Color.FromArgb(192, 255, 255);
            treeNode93.Name = "节点65";
            treeNode93.Text = "LED_wheel_dir_shift(left, positive, 1);";
            treeNode93.ToolTipText = "轮子颜色移动";
            treeNode94.BackColor = Color.FromArgb(192, 255, 255);
            treeNode94.Name = "节点66";
            treeNode94.Text = "LED_off_dir(both);";
            treeNode94.ToolTipText = "关闭灯光";
            treeNode95.BackColor = Color.FromArgb(192, 255, 255);
            treeNode95.Name = "标题4";
            treeNode95.Text = " 声音灯光 ";
            treeNode96.BackColor = Color.FromArgb(255, 224, 192);
            treeNode96.Name = "节点69";
            treeNode96.Text = "matrix_clear();";
            treeNode96.ToolTipText = "点阵_清屏";
            treeNode97.BackColor = Color.FromArgb(255, 224, 192);
            treeNode97.Name = "节点67";
            treeNode97.Text = "matrix_show_text(\"hello\");";
            treeNode97.ToolTipText = "点阵_显示文本";
            treeNode98.BackColor = Color.FromArgb(255, 224, 192);
            treeNode98.Name = "节点68";
            treeNode98.Text = "matrix_show_num(0);";
            treeNode98.ToolTipText = "点阵_显示数字";
            treeNode99.BackColor = Color.FromArgb(255, 224, 192);
            treeNode99.Name = "节点70";
            treeNode99.Text = "matrix_show_fmt_num(\"%x\", 127);";
            treeNode99.ToolTipText = "点阵_格式化显示数字";
            treeNode100.BackColor = Color.FromArgb(255, 224, 192);
            treeNode100.Name = "节点71";
            treeNode100.Text = "matrix_set_point(0,0,1);";
            treeNode100.ToolTipText = "点阵_画点";
            treeNode101.BackColor = Color.FromArgb(255, 224, 192);
            treeNode101.Name = "节点72";
            treeNode101.Text = "matrix_toggle_point(0,0);";
            treeNode101.ToolTipText = "点阵_反转点";
            treeNode102.BackColor = Color.FromArgb(255, 224, 192);
            treeNode102.Name = "节点73";
            treeNode102.Text = "matrix_show_float(3.14);";
            treeNode102.ToolTipText = "点阵_显示浮点数";
            treeNode103.BackColor = Color.FromArgb(255, 224, 192);
            treeNode103.Name = "节点74";
            treeNode103.Text = "matrix_set_all(0);";
            treeNode103.ToolTipText = "点阵_设置全屏颜色";
            treeNode104.BackColor = Color.FromArgb(255, 224, 192);
            treeNode104.Name = "节点97";
            treeNode104.Text = "matrix_show_emoji(0);";
            treeNode104.ToolTipText = "点阵_显示表情";
            treeNode105.BackColor = Color.FromArgb(255, 224, 192);
            treeNode105.Name = "节点98";
            treeNode105.Text = "matrix_show_image6(0);";
            treeNode105.ToolTipText = "点阵_显示图像";
            treeNode106.BackColor = Color.FromArgb(255, 224, 192);
            treeNode106.Name = "节点135";
            treeNode106.Text = "matrix_show_image24(0);";
            treeNode107.BackColor = Color.FromArgb(255, 224, 192);
            treeNode107.Name = "节点152";
            treeNode107.Text = "emoji_set(emoji_happy);";
            treeNode108.BackColor = Color.FromArgb(255, 224, 192);
            treeNode108.Name = "标题5";
            treeNode108.Text = " 点阵屏幕 ";
            treeNode109.BackColor = Color.FromArgb(192, 192, 255);
            treeNode109.Name = "节点75";
            treeNode109.Text = "key_read(TP_left) == 1";
            treeNode109.ToolTipText = "读取按键";
            treeNode110.BackColor = Color.FromArgb(192, 192, 255);
            treeNode110.Name = "节点124";
            treeNode110.Text = "Touch_read_bool==1";
            treeNode110.ToolTipText = "读取是否有触摸";
            treeNode111.BackColor = Color.FromArgb(192, 192, 255);
            treeNode111.Name = "节点76";
            treeNode111.Text = "bt_key_read(bt_key_up) == 1";
            treeNode111.ToolTipText = "读取遥控按键";
            treeNode112.Name = "节点127";
            treeNode112.Text = " ";
            treeNode113.BackColor = Color.FromArgb(192, 192, 255);
            treeNode113.Name = "节点77";
            treeNode113.Text = "adc_read_voltage();";
            treeNode113.ToolTipText = "读取电压";
            treeNode114.Name = "节点128";
            treeNode114.Text = " ";
            treeNode115.BackColor = Color.FromArgb(192, 192, 255);
            treeNode115.Name = "节点79";
            treeNode115.Text = "Encoder_clear_count(left);";
            treeNode115.ToolTipText = "编码器数值清零";
            treeNode116.BackColor = Color.FromArgb(192, 192, 255);
            treeNode116.Name = "节点78";
            treeNode116.Text = "Encoder_read_count(left);";
            treeNode116.ToolTipText = "读取编码器数值";
            treeNode117.BackColor = Color.FromArgb(192, 192, 255);
            treeNode117.Name = "节点80";
            treeNode117.Text = "Encoder_read_speed(left);";
            treeNode117.ToolTipText = "读取编码器速度";
            treeNode118.Name = "节点129";
            treeNode118.Text = " ";
            treeNode119.BackColor = Color.FromArgb(192, 192, 255);
            treeNode119.Name = "节点154";
            treeNode119.Text = "IMU_Z_calib();";
            treeNode120.BackColor = Color.FromArgb(192, 192, 255);
            treeNode120.Name = "节点81";
            treeNode120.Text = "imu_read(imu_X);";
            treeNode120.ToolTipText = "读取欧拉角";
            treeNode121.BackColor = Color.FromArgb(192, 192, 255);
            treeNode121.Name = "节点125";
            treeNode121.Text = "Acc_read_shake_bool";
            treeNode121.ToolTipText = "读取是否有震动";
            treeNode122.Name = "节点130";
            treeNode122.Text = " ";
            treeNode123.BackColor = Color.FromArgb(192, 192, 255);
            treeNode123.Name = "节点82";
            treeNode123.Text = "IR_read_dist() == 0";
            treeNode123.ToolTipText = "读取红外距离";
            treeNode124.BackColor = Color.FromArgb(192, 192, 255);
            treeNode124.Name = "节点83";
            treeNode124.Text = "Auto_read_dist();";
            treeNode124.ToolTipText = "读取距离";
            treeNode125.BackColor = Color.FromArgb(192, 192, 255);
            treeNode125.Name = "节点126";
            treeNode125.Text = "Auto_read_dist_bool";
            treeNode125.ToolTipText = "读取是否有障碍物";
            treeNode126.Name = "节点131";
            treeNode126.Text = " ";
            treeNode127.BackColor = Color.FromArgb(192, 192, 255);
            treeNode127.Name = "节点84";
            treeNode127.Text = "MIC_read()==0";
            treeNode127.ToolTipText = "读取麦克风";
            treeNode128.BackColor = Color.FromArgb(192, 192, 255);
            treeNode128.Name = "节点99";
            treeNode128.Text = "MICA_read()";
            treeNode128.ToolTipText = "读取麦克风";
            treeNode129.Name = "节点134";
            treeNode129.Text = " ";
            treeNode130.BackColor = Color.FromArgb(192, 192, 255);
            treeNode130.Name = "节点85";
            treeNode130.Text = "Lumin_read();";
            treeNode130.ToolTipText = "读取亮度";
            treeNode131.Name = "节点132";
            treeNode131.Text = " ";
            treeNode132.BackColor = Color.FromArgb(192, 192, 255);
            treeNode132.Name = "节点86";
            treeNode132.Text = "Gray_in_read(0);";
            treeNode132.ToolTipText = "读取灰度传感器";
            treeNode133.BackColor = Color.FromArgb(192, 192, 255);
            treeNode133.Name = "节点123";
            treeNode133.Text = "Gray_in_read_line_bool==1";
            treeNode133.ToolTipText = "是否有线条";
            treeNode134.Name = "节点133";
            treeNode134.Text = " ";
            treeNode135.BackColor = Color.FromArgb(192, 192, 255);
            treeNode135.Name = "节点100";
            treeNode135.Text = "RGB_in_read();";
            treeNode135.ToolTipText = "读取颜色";
            treeNode136.BackColor = Color.FromArgb(192, 192, 255);
            treeNode136.Name = "节点101";
            treeNode136.Text = "RGB_in_color_read();";
            treeNode136.ToolTipText = "读取识别到的颜色";
            treeNode137.BackColor = Color.FromArgb(192, 192, 255);
            treeNode137.Name = "标题6";
            treeNode137.Text = "  传感器   ";
            treeNode138.BackColor = SystemColors.Control;
            treeNode138.Name = "节点103";
            treeNode138.Text = "rand();";
            treeNode138.ToolTipText = "随机数";
            treeNode139.BackColor = SystemColors.Control;
            treeNode139.Name = "节点104";
            treeNode139.Text = "random(10,90);";
            treeNode139.ToolTipText = "随机数";
            treeNode140.BackColor = SystemColors.Control;
            treeNode140.Name = "节点105";
            treeNode140.Text = "math_modulus(5,10);";
            treeNode140.ToolTipText = "求余数";
            treeNode141.BackColor = SystemColors.Control;
            treeNode141.Name = "节点106";
            treeNode141.Text = "math_abs(-50);";
            treeNode141.ToolTipText = "求绝对值";
            treeNode142.BackColor = SystemColors.Control;
            treeNode142.Name = "节点107";
            treeNode142.Text = "math_round(3.14);";
            treeNode143.BackColor = SystemColors.Control;
            treeNode143.Name = "节点108";
            treeNode143.Text = "math_floor(3.14);";
            treeNode144.BackColor = SystemColors.Control;
            treeNode144.Name = "节点109";
            treeNode144.Text = "math_ceiling(3.14);";
            treeNode145.BackColor = SystemColors.Control;
            treeNode145.Name = "节点110";
            treeNode145.Text = "math_sqrt(100);";
            treeNode145.ToolTipText = "开根";
            treeNode146.Name = "节点114";
            treeNode146.Text = " ";
            treeNode147.BackColor = SystemColors.Control;
            treeNode147.Name = "节点111";
            treeNode147.Text = "math_sin(3.14);";
            treeNode147.ToolTipText = "求正弦";
            treeNode148.BackColor = SystemColors.Control;
            treeNode148.Name = "节点112";
            treeNode148.Text = "math_cos(3.14);";
            treeNode148.ToolTipText = "求余弦";
            treeNode149.BackColor = SystemColors.Control;
            treeNode149.Name = "节点113";
            treeNode149.Text = "math_tan(3.14);";
            treeNode149.ToolTipText = "求正切";
            treeNode150.BackColor = SystemColors.Control;
            treeNode150.Name = "节点115";
            treeNode150.Text = "math_asin(3.14);";
            treeNode151.BackColor = SystemColors.Control;
            treeNode151.Name = "节点116";
            treeNode151.Text = "math_acos(3.14);";
            treeNode152.BackColor = SystemColors.Control;
            treeNode152.Name = "节点117";
            treeNode152.Text = "math_atan(3.14);";
            treeNode153.Name = "节点118";
            treeNode153.Text = " ";
            treeNode154.BackColor = SystemColors.Control;
            treeNode154.Name = "节点119";
            treeNode154.Text = "math_ln(100);";
            treeNode155.BackColor = SystemColors.Control;
            treeNode155.Name = "节点120";
            treeNode155.Text = "math_log(100);";
            treeNode156.BackColor = SystemColors.Control;
            treeNode156.Name = "节点121";
            treeNode156.Text = "math_exp(100);";
            treeNode157.BackColor = SystemColors.Control;
            treeNode157.Name = "节点122";
            treeNode157.Text = "math_pow10(100);";
            treeNode158.BackColor = SystemColors.Control;
            treeNode158.Name = "节点102";
            treeNode158.Text = "    数学    ";
            treeNode159.BackColor = Color.FromArgb(255, 255, 192);
            treeNode159.Name = "节点0";
            treeNode159.Text = "EX_LED_RGB_set(0xff0000);";
            treeNode160.BackColor = Color.FromArgb(255, 255, 192);
            treeNode160.Name = "节点1";
            treeNode160.Text = "EX_Motor_set(100);";
            treeNode161.BackColor = Color.FromArgb(255, 255, 192);
            treeNode161.Name = "节点2";
            treeNode161.Text = "EX_hand_left(0);";
            treeNode161.ToolTipText = "左手：0空闲，1放下，2抬起";
            treeNode162.Name = "节点153";
            treeNode162.Text = "";
            treeNode163.BackColor = Color.FromArgb(255, 255, 192);
            treeNode163.Name = "节点3";
            treeNode163.Text = "res = IMR_read();";
            treeNode164.BackColor = Color.FromArgb(255, 255, 192);
            treeNode164.Name = "标题7";
            treeNode164.Text = " 扩展功能 ";
            treeNode165.BackColor = Color.FromArgb(255, 192, 255);
            treeNode165.Name = "节点136";
            treeNode165.Text = "motion_go_forward_pwm(80);";
            treeNode166.BackColor = Color.FromArgb(255, 192, 255);
            treeNode166.Name = "节点137";
            treeNode166.Text = "motion_go_backword_pwm(80);";
            treeNode167.BackColor = Color.FromArgb(255, 192, 255);
            treeNode167.Name = "节点138";
            treeNode167.Text = "motion_turn_left_pwm(80);";
            treeNode168.BackColor = Color.FromArgb(255, 192, 255);
            treeNode168.Name = "节点139";
            treeNode168.Text = "motion_turn_right_pwm(80);";
            treeNode169.BackColor = Color.FromArgb(255, 192, 255);
            treeNode169.Name = "节点140";
            treeNode169.Text = "motion_go_forward_pwm_time(80,2);";
            treeNode170.BackColor = Color.FromArgb(255, 192, 255);
            treeNode170.Name = "节点141";
            treeNode170.Text = "motion_go_backword_pwm_time(80,2);";
            treeNode171.BackColor = Color.FromArgb(255, 192, 255);
            treeNode171.Name = "节点142";
            treeNode171.Text = "motion_turn_left_pwm_time(80,2);";
            treeNode172.BackColor = Color.FromArgb(255, 192, 255);
            treeNode172.Name = "节点143";
            treeNode172.Text = "motion_turn_right_pwm_time(80,2);";
            treeNode173.BackColor = Color.FromArgb(255, 192, 255);
            treeNode173.Name = "节点144";
            treeNode173.Text = "motion_go_forward_20cm_pwm_cnt(80,1);";
            treeNode173.ToolTipText = "前进(pwm, 方格数);";
            treeNode174.BackColor = Color.FromArgb(255, 192, 255);
            treeNode174.Name = "节点145";
            treeNode174.Text = "motion_go_backword_20cm_pwm_cnt(80,1);";
            treeNode174.ToolTipText = "后退(pwm, 方格数);";
            treeNode175.BackColor = Color.FromArgb(255, 192, 255);
            treeNode175.Name = "节点146";
            treeNode175.Text = "motion_turn_left_90_pwm_cnt(80,1);";
            treeNode175.ToolTipText = "左转(pwm, 几次);";
            treeNode176.BackColor = Color.FromArgb(255, 192, 255);
            treeNode176.Name = "节点147";
            treeNode176.Text = "motion_turn_right_90_pwm_cnt(80,1);";
            treeNode176.ToolTipText = "右转(pwm, 几次);";
            treeNode177.BackColor = Color.FromArgb(255, 192, 255);
            treeNode177.Name = "节点148";
            treeNode177.Text = "motion_follow_line_road_pwm(50);";
            treeNode178.BackColor = Color.FromArgb(255, 192, 255);
            treeNode178.Name = "节点149";
            treeNode178.Text = "motion_follow_line_left(50);";
            treeNode179.BackColor = Color.FromArgb(255, 192, 255);
            treeNode179.Name = "节点150";
            treeNode179.Text = "motion_follow_line_right(50);";
            treeNode180.BackColor = Color.FromArgb(255, 192, 255);
            treeNode180.Name = "节点151";
            treeNode180.Text = "LED_set_RGB_color_act(0,0xff0000);";
            treeNode181.BackColor = Color.FromArgb(255, 192, 255);
            treeNode181.Name = "标题8";
            treeNode181.Text = " 手机 API ";
            treeNode182.BackColor = Color.FromArgb(224, 224, 224);
            treeNode182.Name = "节点156";
            treeNode182.Text = "IIC_Start();";
            treeNode183.BackColor = Color.FromArgb(224, 224, 224);
            treeNode183.Name = "节点157";
            treeNode183.Text = "IIC_Stop();";
            treeNode184.BackColor = Color.FromArgb(224, 224, 224);
            treeNode184.Name = "节点158";
            treeNode184.Text = "IIC_Send_Byte(0x00);";
            treeNode185.BackColor = Color.FromArgb(224, 224, 224);
            treeNode185.Name = "节点159";
            treeNode185.Text = "dat=IIC_Read_Byte(0);";
            treeNode186.BackColor = Color.FromArgb(224, 224, 224);
            treeNode186.Name = "节点160";
            treeNode186.Text = "IIC_Wait_Ack();";
            treeNode187.BackColor = Color.FromArgb(224, 224, 224);
            treeNode187.Name = "节点161";
            treeNode187.Text = "IIC_Send_Ack(0);";
            treeNode188.Name = "节点162";
            treeNode188.Text = "";
            treeNode189.BackColor = Color.FromArgb(224, 224, 224);
            treeNode189.Name = "节点165";
            treeNode189.Text = "int sta = IIC_if_online(0xaa);";
            treeNode190.BackColor = Color.FromArgb(224, 224, 224);
            treeNode190.Name = "节点163";
            treeNode190.Text = "dat = IIC_Read_a_Reg(0x00, 0x01);";
            treeNode191.BackColor = Color.FromArgb(224, 224, 224);
            treeNode191.Name = "节点164";
            treeNode191.Text = "res = IIC_Write_a_reg(0x00, 0x01, 0x02);";
            treeNode192.BackColor = Color.FromArgb(224, 224, 224);
            treeNode192.Name = "节点155";
            treeNode192.Text = "  外接 IIC ";
            treeView1.Nodes.AddRange(new TreeNode[] { treeNode27, treeNode58, treeNode72, treeNode85, treeNode95, treeNode108, treeNode137, treeNode158, treeNode164, treeNode181, treeNode192 });
            treeView1.ShowNodeToolTips = true;
            treeView1.Size = new Size(300, 905);
            treeView1.TabIndex = 17;
            treeView1.AfterSelect += treeView1_AfterSelect;
            treeView1.NodeMouseClick += treeView1_NodeMouseClick;
            treeView1.NodeMouseDoubleClick += treeView1_NodeMouseDoubleClick;
            treeView1.MouseLeave += treeView1_MouseLeave;
            treeView1.MouseMove += treeView1_MouseMove;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { tSSta_Label_log, toolStripStatusLabel1, toolStripStatusLabel8, tSS_Label_byte, toolStripStatusLabel10, progressBar_升级, label_升级进度, toolStripStatusLabel9 });
            statusStrip.Location = new Point(0, 996);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1904, 22);
            statusStrip.TabIndex = 11;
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
            tSS_Label_byte.AutoSize = false;
            tSS_Label_byte.Name = "tSS_Label_byte";
            tSS_Label_byte.Size = new Size(60, 17);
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
            progressBar_升级.Size = new Size(200, 16);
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
            // TextBox_升级日志
            // 
            TextBox_升级日志.BorderStyle = BorderStyle.None;
            TextBox_升级日志.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextBox_升级日志.Location = new Point(1698, 260);
            TextBox_升级日志.Name = "TextBox_升级日志";
            TextBox_升级日志.Size = new Size(206, 759);
            TextBox_升级日志.TabIndex = 12;
            TextBox_升级日志.Text = "";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(22, 22);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripBt_Save, toolStripSeparator1, toolStrip_Bt_下载, toolStrip_Bt_运行, toolStrip_Bt_停止 });
            toolStrip1.Location = new Point(0, 25);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1904, 29);
            toolStrip1.TabIndex = 18;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripBt_Save
            // 
            toolStripBt_Save.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripBt_Save.Image = (Image)resources.GetObject("toolStripBt_Save.Image");
            toolStripBt_Save.ImageTransparentColor = Color.Magenta;
            toolStripBt_Save.Name = "toolStripBt_Save";
            toolStripBt_Save.Size = new Size(26, 26);
            toolStripBt_Save.Text = "toolStripButton1";
            toolStripBt_Save.Click += toolStripBt_Save_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 29);
            // 
            // toolStrip_Bt_下载
            // 
            toolStrip_Bt_下载.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStrip_Bt_下载.Image = (Image)resources.GetObject("toolStrip_Bt_下载.Image");
            toolStrip_Bt_下载.ImageTransparentColor = Color.Magenta;
            toolStrip_Bt_下载.Name = "toolStrip_Bt_下载";
            toolStrip_Bt_下载.Size = new Size(26, 26);
            toolStrip_Bt_下载.Text = "下载";
            toolStrip_Bt_下载.Click += toolStrip_Bt_下载_Click;
            // 
            // toolStrip_Bt_运行
            // 
            toolStrip_Bt_运行.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStrip_Bt_运行.Image = (Image)resources.GetObject("toolStrip_Bt_运行.Image");
            toolStrip_Bt_运行.ImageTransparentColor = Color.Magenta;
            toolStrip_Bt_运行.Name = "toolStrip_Bt_运行";
            toolStrip_Bt_运行.Size = new Size(26, 26);
            toolStrip_Bt_运行.Text = "运行";
            toolStrip_Bt_运行.Click += toolStrip_Bt_运行_Click;
            // 
            // toolStrip_Bt_停止
            // 
            toolStrip_Bt_停止.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStrip_Bt_停止.Image = (Image)resources.GetObject("toolStrip_Bt_停止.Image");
            toolStrip_Bt_停止.ImageTransparentColor = Color.Magenta;
            toolStrip_Bt_停止.Name = "toolStrip_Bt_停止";
            toolStrip_Bt_停止.Size = new Size(26, 26);
            toolStrip_Bt_停止.Text = "停止";
            toolStrip_Bt_停止.Click += toolStrip_Bt_停止_Click;
            // 
            // comboBox00
            // 
            comboBox00.FormattingEnabled = true;
            comboBox00.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox00.Location = new Point(1704, 75);
            comboBox00.Margin = new Padding(1);
            comboBox00.Name = "comboBox00";
            comboBox00.Size = new Size(47, 25);
            comboBox00.TabIndex = 20;
            comboBox00.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox00.Click += comboBox_map_Click;
            // 
            // comboBox10
            // 
            comboBox10.FormattingEnabled = true;
            comboBox10.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox10.Location = new Point(1753, 75);
            comboBox10.Margin = new Padding(1);
            comboBox10.Name = "comboBox10";
            comboBox10.Size = new Size(47, 25);
            comboBox10.TabIndex = 21;
            comboBox10.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox10.Click += comboBox_map_Click;
            // 
            // comboBox20
            // 
            comboBox20.FormattingEnabled = true;
            comboBox20.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox20.Location = new Point(1802, 75);
            comboBox20.Margin = new Padding(1);
            comboBox20.Name = "comboBox20";
            comboBox20.Size = new Size(47, 25);
            comboBox20.TabIndex = 22;
            comboBox20.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox20.Click += comboBox_map_Click;
            // 
            // comboBox30
            // 
            comboBox30.FormattingEnabled = true;
            comboBox30.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox30.Location = new Point(1851, 75);
            comboBox30.Margin = new Padding(1);
            comboBox30.Name = "comboBox30";
            comboBox30.Size = new Size(47, 25);
            comboBox30.TabIndex = 23;
            comboBox30.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox30.Click += comboBox_map_Click;
            // 
            // comboBox31
            // 
            comboBox31.FormattingEnabled = true;
            comboBox31.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox31.Location = new Point(1851, 114);
            comboBox31.Margin = new Padding(1);
            comboBox31.Name = "comboBox31";
            comboBox31.Size = new Size(47, 25);
            comboBox31.TabIndex = 27;
            comboBox31.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox31.Click += comboBox_map_Click;
            // 
            // comboBox21
            // 
            comboBox21.FormattingEnabled = true;
            comboBox21.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox21.Location = new Point(1802, 114);
            comboBox21.Margin = new Padding(1);
            comboBox21.Name = "comboBox21";
            comboBox21.Size = new Size(47, 25);
            comboBox21.TabIndex = 26;
            comboBox21.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox21.Click += comboBox_map_Click;
            // 
            // comboBox11
            // 
            comboBox11.FormattingEnabled = true;
            comboBox11.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox11.Location = new Point(1753, 114);
            comboBox11.Margin = new Padding(1);
            comboBox11.Name = "comboBox11";
            comboBox11.Size = new Size(47, 25);
            comboBox11.TabIndex = 25;
            comboBox11.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox11.Click += comboBox_map_Click;
            // 
            // comboBox01
            // 
            comboBox01.FormattingEnabled = true;
            comboBox01.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox01.Location = new Point(1704, 114);
            comboBox01.Margin = new Padding(1);
            comboBox01.Name = "comboBox01";
            comboBox01.Size = new Size(47, 25);
            comboBox01.TabIndex = 24;
            comboBox01.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox01.Click += comboBox_map_Click;
            // 
            // comboBox32
            // 
            comboBox32.FormattingEnabled = true;
            comboBox32.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox32.Location = new Point(1851, 153);
            comboBox32.Margin = new Padding(1);
            comboBox32.Name = "comboBox32";
            comboBox32.Size = new Size(47, 25);
            comboBox32.TabIndex = 31;
            comboBox32.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox32.Click += comboBox_map_Click;
            // 
            // comboBox22
            // 
            comboBox22.FormattingEnabled = true;
            comboBox22.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox22.Location = new Point(1802, 153);
            comboBox22.Margin = new Padding(1);
            comboBox22.Name = "comboBox22";
            comboBox22.Size = new Size(47, 25);
            comboBox22.TabIndex = 30;
            comboBox22.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox22.Click += comboBox_map_Click;
            // 
            // comboBox12
            // 
            comboBox12.FormattingEnabled = true;
            comboBox12.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox12.Location = new Point(1753, 153);
            comboBox12.Margin = new Padding(1);
            comboBox12.Name = "comboBox12";
            comboBox12.Size = new Size(47, 25);
            comboBox12.TabIndex = 29;
            comboBox12.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox12.Click += comboBox_map_Click;
            // 
            // comboBox02
            // 
            comboBox02.FormattingEnabled = true;
            comboBox02.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox02.Location = new Point(1704, 153);
            comboBox02.Margin = new Padding(1);
            comboBox02.Name = "comboBox02";
            comboBox02.Size = new Size(47, 25);
            comboBox02.TabIndex = 28;
            comboBox02.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox02.Click += comboBox_map_Click;
            // 
            // comboBox33
            // 
            comboBox33.FormattingEnabled = true;
            comboBox33.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox33.Location = new Point(1851, 192);
            comboBox33.Margin = new Padding(1);
            comboBox33.Name = "comboBox33";
            comboBox33.Size = new Size(47, 25);
            comboBox33.TabIndex = 35;
            comboBox33.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox33.Click += comboBox_map_Click;
            // 
            // comboBox23
            // 
            comboBox23.FormattingEnabled = true;
            comboBox23.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox23.Location = new Point(1802, 192);
            comboBox23.Margin = new Padding(1);
            comboBox23.Name = "comboBox23";
            comboBox23.Size = new Size(47, 25);
            comboBox23.TabIndex = 34;
            comboBox23.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox23.Click += comboBox_map_Click;
            // 
            // comboBox13
            // 
            comboBox13.FormattingEnabled = true;
            comboBox13.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox13.Location = new Point(1753, 192);
            comboBox13.Margin = new Padding(1);
            comboBox13.Name = "comboBox13";
            comboBox13.Size = new Size(47, 25);
            comboBox13.TabIndex = 33;
            comboBox13.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox13.Click += comboBox_map_Click;
            // 
            // comboBox03
            // 
            comboBox03.FormattingEnabled = true;
            comboBox03.Items.AddRange(new object[] { "0未定义", "1起点", "2道路", "3障碍", "4得分", "5终点" });
            comboBox03.Location = new Point(1704, 192);
            comboBox03.Margin = new Padding(1);
            comboBox03.Name = "comboBox03";
            comboBox03.Size = new Size(47, 25);
            comboBox03.TabIndex = 32;
            comboBox03.SelectedIndexChanged += comboBox_map_SelectedIndexChanged;
            comboBox03.Click += comboBox_map_Click;
            // 
            // bt_插入地图
            // 
            bt_插入地图.Location = new Point(1704, 229);
            bt_插入地图.Name = "bt_插入地图";
            bt_插入地图.Size = new Size(78, 25);
            bt_插入地图.TabIndex = 36;
            bt_插入地图.Text = "插入地图";
            bt_插入地图.UseVisualStyleBackColor = true;
            bt_插入地图.Click += bt_插入地图_Click;
            // 
            // Form_Prog_c_lang
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1904, 1018);
            Controls.Add(bt_插入地图);
            Controls.Add(comboBox33);
            Controls.Add(comboBox23);
            Controls.Add(comboBox13);
            Controls.Add(comboBox03);
            Controls.Add(comboBox32);
            Controls.Add(comboBox22);
            Controls.Add(comboBox12);
            Controls.Add(comboBox02);
            Controls.Add(comboBox31);
            Controls.Add(comboBox21);
            Controls.Add(comboBox11);
            Controls.Add(comboBox01);
            Controls.Add(comboBox30);
            Controls.Add(comboBox20);
            Controls.Add(comboBox10);
            Controls.Add(comboBox00);
            Controls.Add(bt_停止运行);
            Controls.Add(button_运行);
            Controls.Add(button_下载);
            Controls.Add(toolStrip1);
            Controls.Add(treeView1);
            Controls.Add(Text_script);
            Controls.Add(bt_格式化);
            Controls.Add(button_清空);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Controls.Add(TextBox_升级日志);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form_Prog_c_lang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "C语言编程";
            WindowState = FormWindowState.Maximized;
            Load += Form_c_lang_Load;
            ResizeEnd += Form_Prog_c_lang_ResizeEnd;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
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
        private ToolStripMenuItem 标定灰度传感器ToolStripMenuItem;
        private ToolStripMenuItem 校准Z轴ToolStripMenuItem;
        private ToolStripMenuItem 帮助HToolStripMenuItem;
        private ToolStripMenuItem 关于AToolStripMenuItem;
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
        private Button bt_格式化;
        private ToolStripProgressBar progressBar_升级;
        private ToolStripStatusLabel label_升级进度;
        private ToolStripStatusLabel toolStripStatusLabel9;
        private RichTextBox TextBox_升级日志;
        private Button bt_停止运行;
        private TreeView treeView1;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStrip_Bt_下载;
        private ToolStripButton toolStrip_Bt_运行;
        private ToolStripButton toolStrip_Bt_停止;
        private ToolStripButton toolStripBt_Save;
        private ToolStripSeparator toolStripSeparator1;
        private ComboBox comboBox00;
        private ComboBox comboBox01;
        private ComboBox comboBox02;
        private ComboBox comboBox03;
        private ComboBox comboBox10;
        private ComboBox comboBox11;
        private ComboBox comboBox12;
        private ComboBox comboBox13;
        private ComboBox comboBox20;
        private ComboBox comboBox21;
        private ComboBox comboBox22;
        private ComboBox comboBox23;
        private ComboBox comboBox30;
        private ComboBox comboBox31;
        private ComboBox comboBox32;
        private ComboBox comboBox33;
        private Button bt_插入地图;
    }
}