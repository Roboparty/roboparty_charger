using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using ScottPlot.Colormaps;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static 移动机器人上位机.COM_B;
using static 移动机器人上位机.CRC;
using static 移动机器人上位机.OID_jigsaw;

namespace 移动机器人上位机
{
    public partial class Form_Factory_Pubbo : Form
    {
        Thread thread_send;

        private System.Timers.Timer timer_refresh = new System.Timers.Timer();
        private System.Timers.Timer timer_com_sta = new System.Timers.Timer();

        public Form_Factory_Pubbo()
        {
            InitializeComponent();
        }

        private void Form_Factory_test_Load(object sender, EventArgs e)
        {
            /* 中间图片 */
            pictureBox_Pubbo.Image = Image.FromFile("./image/mobilebot_front.png");
            pictureBox_Pubbo.SizeMode = PictureBoxSizeMode.StretchImage;

            pictureBox_Pubbo2.Image = Image.FromFile("./image/mobilebot_2_Front.png");
            pictureBox_Pubbo2.SizeMode = PictureBoxSizeMode.StretchImage;

            /* 地图小车 透明底 */
            label_小车位置.BackColor = Color.Transparent;

            /* 创建线程，发送 */
            thread_send = new Thread(Thread_Factory_send);
            thread_send.Start();

            /* 定时器使能 */
            timer_refresh.Interval = 400;
            timer_refresh.Elapsed += new ElapsedEventHandler(timer_refresh_Tick);
            timer_refresh.Enabled = true;


            timer_wdog_send.Enabled = true;

            timer_com_sta.Interval = 1600;
            timer_com_sta.Elapsed += new ElapsedEventHandler(timer_com_sta_Tick);
            timer_com_sta.Enabled = true;
        }

        private void Thread_Factory_send()
        {
            byte[] Send_arr = new byte[1];

            while (true)
            {
                //if (Com_B_Pag_em.Upgrade != Sta_Robot_Master.mode)
                {
                    try
                    {
                        Send_arr[0] = 0;

                        if (Form_main.form_main.serialPort.IsOpen == false) return;

                        if (Robot_Master_HardInfo == "")
                        {
                            /* 询问设备信息 */
                            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_AskDevInfo, Send_arr, 0);
                        }
                        else
                        {
                            /* 询问状态 */
                            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_AskSta, Send_arr, 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        //Console.WriteLine(ex.ToString());
                    }
                }

                try
                {
                    //if (Com_B_Pag_em.Upgrade == Sta_Robot_Master.mode)
                    //{
                    //    Thread.Sleep(1500);
                    //}
                    //else
                    {
                        Thread.Sleep(500);
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine(ex.ToString());
                }
            }
        }

        int Refresh_GC_count = 0;   // 垃圾回收计数，避免过于频繁的GC
        private void timer_refresh_Tick(object sender, EventArgs e)
        {
            try
            {
                Invoke((new Action(() =>
                {
                    if (PB1_com_sta == 1)
                    {
                        Pubbo_1_sta_refresh();
                    }
                    else if (PB2_com_sta == 1)
                    {
                        Pubbo_2_sta_refresh();
                    }
                    else
                    {
//                        Debug.WriteLine("PB_com_sta 0");
                    }
                })));
            }
            catch
            {
//                Debug.WriteLine("timer_refresh_Tick");
            }

            // 垃圾回收
            Refresh_GC_count++;
            if (Refresh_GC_count >= 10)
            {
                GC.Collect();
                Refresh_GC_count = 0;
            }
        }

        private void Pubbo_1_sta_refresh()
        {
            if (tabPage_PB1 != tabControl1.SelectedTab)
            {
                tabControl1.SelectTab(tabPage_PB1);
            }

            int temp;

            /* 模式 */
            label_模式.Text = Sta_Robot_Master.mode.ToString();
            switch (Sta_Robot_Master.mode)
            {
                case Com_B_Pag_em.遥控运行:
                case Com_B_Pag_em.脚本运行:
                case Com_B_Pag_em.动作组合:
                case Com_B_Pag_em.语音运行: label_模式.BackColor = Color.Green; break;

                default: label_模式.BackColor = this.BackColor; break;
            }

            label_页面参数.Text = Sta_Robot_Master.Pag_arg.ToString();
            label_emoji_id.Text = Sta_Robot_Master.emoji_id.ToString();

            /* 电池电压 */
            temp = Sta_Robot_Master.voltage_bat;
            label_电池电压.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00") + "V";
            label_电池电压.BackColor = Sta_Robot_Master.voltage_bat < 360 ? Color.Red : this.BackColor;

            /* USB电压 */
            temp = Sta_Robot_Master.voltage_USB;
            label_充电电压.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00") + "V";
            label_充电电压.BackColor = Sta_Robot_Master.voltage_USB < 440 ? Color.Red : this.BackColor;

            if (Sta_Robot_Master.charge_in > 0)
            {
                label_充电状态.Text = "正在充电";
                label_充电状态.BackColor = Color.Lime;
            }
            else
            {
                label_充电状态.Text = "没有充电";
                label_充电状态.BackColor = this.BackColor;
            }

            /*  */
            string HardInfo = Robot_Master_HardInfo;
            HardInfo = HardInfo.Replace(";", "\r\n");
            HardInfo = HardInfo.Replace(":", ": ");

            textBox_HardInfo.Text = HardInfo;

            /* 电机PWM */
            label_电机左PWM.Text = Sta_Robot_Master.Motor_val_0.ToString();
            label_电机左PWM.BackColor = Sta_Robot_Master.Motor_val_0 != 0 ? Color.Lime : this.BackColor;

            label_电机右PWM.Text = Sta_Robot_Master.Motor_val_1.ToString();
            label_电机右PWM.BackColor = Sta_Robot_Master.Motor_val_0 != 0 ? Color.Lime : this.BackColor;

            /* 编码器 速度 */
            label_速度左.Text = Sta_Robot_Master.Encoder_speed_0.ToString();
            label_速度左.BackColor = Sta_Robot_Master.Encoder_speed_0 != 0 ? Color.Lime : this.BackColor;

            label_速度右.Text = Sta_Robot_Master.Encoder_speed_1.ToString();
            label_速度右.BackColor = Sta_Robot_Master.Encoder_speed_1 != 0 ? Color.Lime : this.BackColor;

            /* 编码器 累加 */
            label_编码器左.Text = Sta_Robot_Master.Encoder_0.ToString();
            label_编码器右.Text = Sta_Robot_Master.Encoder_1.ToString();

            /* 陀螺仪 */
            temp = Sta_Robot_Master.Gyro_0;
            label_陀螺仪X.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Master.Gyro_1;
            label_陀螺仪Y.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Master.Gyro_2;
            label_陀螺仪Z.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            /* 加速度 */
            temp = Sta_Robot_Master.Acc_0;
            label_加速度X.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Master.Acc_1;
            label_加速度Y.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Master.Acc_2;
            label_加速度Z.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            /* 角度 */
            temp = Sta_Robot_Master.imu_0;
            label_角度X.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Master.imu_1;
            label_角度Y.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Master.imu_2;
            label_角度Z.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            /* 按键 */
            label_按键1.BackColor = (Sta_Robot_Master.key_1_sta == 1) ? Color.Lime : this.BackColor;
            label_按键2.BackColor = (Sta_Robot_Master.key_ON_sta == 1) ? Color.Lime : this.BackColor;
            label_按键3.BackColor = (Sta_Robot_Master.key_2_sta == 1) ? Color.Lime : this.BackColor;

            /* 蓝牙 */
            label_蓝牙状态.BackColor = (Sta_Robot_Master.Bt_sta == 1) ? Color.Lime : this.BackColor;
            label_蓝牙状态.Text = (Sta_Robot_Master.Bt_sta == 1) ? "已连接" : "未连接";
            label_bt_mac.Text = BtRmt.MAC;

            /* 头顶触摸 */
            label_触摸左.BackColor = (Sta_Robot_Master.TP1_sta == 1) ? Color.Lime : this.BackColor;
            label_触摸右.BackColor = (Sta_Robot_Master.TP2_sta == 1) ? Color.Lime : this.BackColor;

            /* 话筒响度 */
            label_话筒响度.Text = Sta_Robot_Master.MIC_sta.ToString();
            label_话筒响度.BackColor = (Sta_Robot_Master.MIC_sta == 1) ? Color.Lime : this.BackColor;

            /* 红外测距 */
            label_红外测距.Text = (Sta_Robot_Master.IRdis_sta == 1) ? "远" : "近";
            label_红外测距.BackColor = (Sta_Robot_Master.IRdis_sta == 0) ? Color.Lime : this.BackColor;

            /* 来自遥控的按键 */
            //Sta_Robot_Master.remote_key_0 = data[13];
            //Sta_Robot_Master.remote_key_1 = data[14];
            //Sta_Robot_Master.remote_key_2 = data[15];
            ////Bt_Analyze_Package(Sta_Robot_Master.remote_key);

            /* 光照强度 */
            label_光照强度.Text = Sta_Robot_Master.adc_Lumin.ToString();

            /* 灰度传感器 */
            label_灰度传感器0.Text = Sta_Robot_Master.Gray_in_0.ToString();
            label_灰度传感器1.Text = Sta_Robot_Master.Gray_in_1.ToString();
            label_灰度传感器2.Text = Sta_Robot_Master.Gray_in_2.ToString();
            label_灰度传感器3.Text = Sta_Robot_Master.Gray_in_3.ToString();
            label_灰度传感器4.Text = Sta_Robot_Master.Gray_in_4.ToString();

            temp = (100 - Sta_Robot_Master.Gray_in_0) * 255 / 100;
            temp = temp > 255 ? 252 : temp;
            label_灰度0.BackColor = Color.FromArgb(temp, temp, temp);

            temp = (100 - Sta_Robot_Master.Gray_in_1) * 255 / 100;
            temp = temp > 255 ? 255 : temp;
            label_灰度1.BackColor = Color.FromArgb(temp, temp, temp);

            temp = (100 - Sta_Robot_Master.Gray_in_2) * 255 / 100;
            temp = temp > 255 ? 255 : temp;
            label_灰度2.BackColor = Color.FromArgb(temp, temp, temp);

            temp = (100 - Sta_Robot_Master.Gray_in_3) * 255 / 100;
            temp = temp > 255 ? 255 : temp;
            label_灰度3.BackColor = Color.FromArgb(temp, temp, temp);

            temp = (100 - Sta_Robot_Master.Gray_in_4) * 255 / 100;
            temp = temp > 255 ? 252 : temp;
            label_灰度4.BackColor = Color.FromArgb(temp, temp, temp);

            /* 颜色识别 */
            Int64 color_in = Sta_Robot_Master.RGB_in_0 << 16 | Sta_Robot_Master.RGB_in_1 << 8 | Sta_Robot_Master.RGB_in_2;
            label_颜色传感器.Text = color_in.ToString("X06");
            label_颜色.BackColor = Color.FromArgb(Sta_Robot_Master.RGB_in_0, Sta_Robot_Master.RGB_in_1, Sta_Robot_Master.RGB_in_2);

            /* 颜色识别结果 */
            string[] color_string = { "红色", "橙色", "黄色", "绿色", "青色", "蓝色", "紫色", "白色", "黑色" };
            Color[] Color_code = { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Cyan, Color.Blue, Color.Purple, Color.White, Color.Black };
            if ((int)Sta_Robot_Master.color_res <= 8)
            {
                label_识别颜色.BackColor = Color_code[(int)Sta_Robot_Master.color_res];
                label_颜色识别结果.Text = color_string[(int)Sta_Robot_Master.color_res];
            }
            else
            {
                label_识别颜色.BackColor = this.BackColor;
                label_颜色识别结果.Text = "未知";
            }

            /* 配置 */
            label_蓝牙通信.Text = Sta_Robot_Master.BLE_Enable.ToString();
            label_蓝牙通信.BackColor = (Sta_Robot_Master.BLE_Enable > 0) ? Color.Lime : Color.Yellow;

            label_语音识别.Text = Sta_Robot_Master.ASR_Enable.ToString();
            label_语音识别.BackColor = (Sta_Robot_Master.ASR_Enable > 0) ? Color.Lime : Color.Yellow;

            label_教学场景.Text = Sta_Robot_Master.Teach_Enable.ToString();
            label_教学场景.BackColor = (Sta_Robot_Master.Teach_Enable > 0) ? Color.Lime : Color.Yellow;

            label_默认音量.Text = Sta_Robot_Master.voice_vol.ToString();
            label_默认音量.BackColor = (Sta_Robot_Master.voice_vol > 0) ? Color.Lime : Color.Yellow;

            label_遥控速度.Text = Sta_Robot_Master.Rmt_sped.ToString();

            /*  */
            TSS_Label_LCD_emoji_online.Text = (Sta_Robot_Master.LCD_emoji_online == 1) ? "在线" : "离线";
            TSS_Label_LCD_emoji_online.BackColor = (Sta_Robot_Master.LCD_emoji_online == 1) ? Color.Lime : this.BackColor;

            TSS_Label_LCD_AI_online.Text = (Sta_Robot_Master.LCD_AI_online == 1) ? "在线" : "离线";
            TSS_Label_LCD_AI_online.BackColor = (Sta_Robot_Master.LCD_AI_online == 1) ? Color.Lime : this.BackColor;

            tSS_Label_IIC电源.Text = (Sta_Robot_Master.IIC_Power == 1) ? "开启" : "关闭";
            tSS_Label_IIC电源.BackColor = (Sta_Robot_Master.IIC_Power == 1) ? Color.Lime : this.BackColor;

            /* 通信统计 */
            label_通信统计.Text = Sta_Robot_Master.frame_count.ToString();
        }

        private void Pubbo_2_sta_refresh()
        {
            if (tabPage_PB2 != tabControl1.SelectedTab)
            {
                tabControl1.SelectTab(tabPage_PB2);
            }

            int temp;

            /* 模式 */
            label_PB2_模式.Text = Sta_Robot_Pubbo_2.mode.ToString();
            switch (Sta_Robot_Pubbo_2.mode)
            {
                case Com_B_Pag_em.遥控运行:
                case Com_B_Pag_em.脚本运行:
                case Com_B_Pag_em.动作组合:
                case Com_B_Pag_em.语音运行: label_PB2_模式.BackColor = Color.Green; break;

                default: label_PB2_模式.BackColor = this.BackColor; break;
            }

            label_PB2_页面参数.Text = Sta_Robot_Pubbo_2.Pag_arg.ToString();
            label_PB2_emoji_id.Text = Sta_Robot_Pubbo_2.emoji_id.ToString();

            /* 电池电压 */
            temp = Sta_Robot_Pubbo_2.voltage_bat;
            label_PB2_电池电压.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00") + "V";
            label_PB2_电池电压.BackColor = Sta_Robot_Pubbo_2.voltage_bat < 360 ? Color.Red : this.BackColor;

            /* USB电压 */
            temp = Sta_Robot_Pubbo_2.voltage_USB;
            label_PB2_充电电压.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00") + "V";
            label_PB2_充电电压.BackColor = Sta_Robot_Pubbo_2.voltage_USB < 440 ? Color.Red : this.BackColor;

            if (Sta_Robot_Pubbo_2.charge_in == true)
            {
                if (Sta_Robot_Pubbo_2.charge_full == true)
                {
                    label_PB2_充电状态.Text = "充电中，已充满";
                    label_PB2_充电状态.BackColor = Color.Lime;
                }
                else
                {
                    label_PB2_充电状态.Text = "充电中，未充满";
                    label_PB2_充电状态.BackColor = Color.Orange;
                }
            }
            else
            {
                label_PB2_充电状态.Text = "没有充电";
                label_PB2_充电状态.BackColor = this.BackColor;
            }

            /*  */
            string HardInfo = Robot_Master_HardInfo;
            HardInfo = HardInfo.Replace(";", "\r\n");
            HardInfo = HardInfo.Replace(":", ": ");

            textBox_PB2_HardInfo.Text = HardInfo;

            /* 电机PWM */
            label_PB2_电机左PWM.Text = Sta_Robot_Pubbo_2.Motor_val_0.ToString();
            label_PB2_电机左PWM.BackColor = Sta_Robot_Pubbo_2.Motor_val_0 != 0 ? Color.Lime : this.BackColor;

            label_PB2_电机右PWM.Text = Sta_Robot_Pubbo_2.Motor_val_1.ToString();
            label_PB2_电机右PWM.BackColor = Sta_Robot_Pubbo_2.Motor_val_0 != 0 ? Color.Lime : this.BackColor;

            /* 编码器 速度 */
            label_PB2_速度左.Text = Sta_Robot_Pubbo_2.Encoder_speed_0.ToString();
            label_PB2_速度左.BackColor = Sta_Robot_Pubbo_2.Encoder_speed_0 != 0 ? Color.Lime : this.BackColor;

            label_PB2_速度右.Text = Sta_Robot_Pubbo_2.Encoder_speed_1.ToString();
            label_PB2_速度右.BackColor = Sta_Robot_Pubbo_2.Encoder_speed_1 != 0 ? Color.Lime : this.BackColor;

            /* 编码器 累加 */
            label_PB2_编码器左.Text = Sta_Robot_Pubbo_2.Encoder_0.ToString();
            label_PB2_编码器右.Text = Sta_Robot_Pubbo_2.Encoder_1.ToString();

            /* 陀螺仪 */
            temp = Sta_Robot_Pubbo_2.Gyro_0;
            label_PB2_陀螺仪X.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Pubbo_2.Gyro_1;
            label_PB2_陀螺仪Y.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Pubbo_2.Gyro_2;
            label_PB2_陀螺仪Z.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            /* 加速度 */
            temp = Sta_Robot_Pubbo_2.Acc_0;
            label_PB2_加速度X.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Pubbo_2.Acc_1;
            label_PB2_加速度Y.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Pubbo_2.Acc_2;
            label_PB2_加速度Z.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            /* 角度 */
            temp = Sta_Robot_Pubbo_2.imu_0;
            label_PB2_角度X.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Pubbo_2.imu_1;
            label_PB2_角度Y.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            temp = Sta_Robot_Pubbo_2.imu_2;
            label_PB2_角度Z.Text = (temp / 100).ToString() + "." + (Math.Abs(temp) % 100).ToString("00");

            /* 按键 */
            label_PB2_按键1.BackColor = (Sta_Robot_Pubbo_2.key_1_sta == 1) ? Color.Lime : this.BackColor;
            label_PB2_按键2.BackColor = (Sta_Robot_Pubbo_2.key_ON_sta == 1) ? Color.Lime : this.BackColor;
            label_PB2_按键3.BackColor = (Sta_Robot_Pubbo_2.key_2_sta == 1) ? Color.Lime : this.BackColor;

            /* 蓝牙 */
            label_PB2_蓝牙状态.BackColor = (Sta_Robot_Pubbo_2.Bt_sta == 1) ? Color.Lime : this.BackColor;
            label_PB2_蓝牙状态.Text = (Sta_Robot_Pubbo_2.Bt_sta == 1) ? "已连接" : "未连接";
            label_PB2_bt_mac.Text = BtRmt.MAC;

            /* 头顶触摸 */
            label_PB2_触摸左.BackColor = (Sta_Robot_Pubbo_2.TP1_sta == 1) ? Color.Lime : this.BackColor;
            label_PB2_触摸右.BackColor = (Sta_Robot_Pubbo_2.TP2_sta == 1) ? Color.Lime : this.BackColor;

            /* 来自遥控的按键 */
            //Sta_Robot_Pubbo_2.remote_key_0 = data[13];
            //Sta_Robot_Pubbo_2.remote_key_1 = data[14];
            //Sta_Robot_Pubbo_2.remote_key_2 = data[15];
            ////Bt_Analyze_Package(Sta_Robot_Pubbo_2.remote_key);

            /* 话筒响度 */
            label_PB2_话筒响度1.Text = Sta_Robot_Pubbo_2.MIC_1.ToString();
            label_PB2_话筒响度1.BackColor = (Sta_Robot_Pubbo_2.MIC_1 > 70) ? Color.Lime : this.BackColor;

            label_PB2_话筒响度2.Text = Sta_Robot_Pubbo_2.MIC_2.ToString();
            label_PB2_话筒响度2.BackColor = (Sta_Robot_Pubbo_2.MIC_2 > 70) ? Color.Lime : this.BackColor;

            /* 红外测距 */
            label_PB2_红外测距1.Text = Sta_Robot_Pubbo_2.IRdis_1.ToString();
            label_PB2_红外测距1.BackColor = (Sta_Robot_Pubbo_2.IRdis_1 < 100) ? Color.Lime : this.BackColor;

            label_PB2_红外测距2.Text = Sta_Robot_Pubbo_2.IRdis_2.ToString();
            label_PB2_红外测距2.BackColor = (Sta_Robot_Pubbo_2.IRdis_2 < 100) ? Color.Lime : this.BackColor;

            /* 光照强度 */
            label_PB2_光照强度1.Text = Sta_Robot_Pubbo_2.Lumin_1.ToString();
            label_PB2_光照强度1.BackColor = (Sta_Robot_Pubbo_2.Lumin_1 > 10) ? Color.Lime : this.BackColor;

            label_PB2_光照强度2.Text = Sta_Robot_Pubbo_2.Lumin_2.ToString();
            label_PB2_光照强度2.BackColor = (Sta_Robot_Pubbo_2.Lumin_2 > 10) ? Color.Lime : this.BackColor;

            /* 点读笔 */
            label_PB2_OID信号.Text = (Sta_Robot_Pubbo_2.On_SIG == true) ? "在线" : "离线";
            label_PB2_OID信号.BackColor = (Sta_Robot_Pubbo_2.On_SIG == true) ? Color.Lime : this.BackColor;

            label_PB2_OID故障.Text = (Sta_Robot_Pubbo_2.OID_Fault == true) ? "故障" : "正常";
            label_PB2_OID故障.BackColor = (Sta_Robot_Pubbo_2.OID_Fault == true) ? Color.Red : this.BackColor;

            label_PB2_OID_code.Text = Sta_Robot_Pubbo_2.OID_code.ToString();                    // 点读笔事件
            label_PB2_OID_流水号.Text = Sta_Robot_Pubbo_2.OID_seq.ToString();
            pictureBox_PB2_OID_code.Image = Get_OID_code_Image(Sta_Robot_Pubbo_2.OID_code);

            label_PB2_OID坐标X.Text = Sta_Robot_Pubbo_2.OID_Pos_X.ToString();
            label_PB2_OID坐标Y.Text = Sta_Robot_Pubbo_2.OID_Pos_Y.ToString();
            //Sta_Robot_Pubbo_2.OID_Pos_count.ToString();

            /* 拼图  */
            Sta_Robot_Pubbo_2.OID_jigsaw = OID_Jigsaw.OID_Jigsaw_Cheak_Fun(Sta_Robot_Pubbo_2.OID_Pos_X, Sta_Robot_Pubbo_2.OID_Pos_Y);
            pictureBox_PB2_jigsaw.Image  = Get_jigsaw_Image(Sta_Robot_Pubbo_2.OID_jigsaw);
            label_PB2_OID拼图.Text = Sta_Robot_Pubbo_2.OID_jigsaw.ToString().Replace("OGJP_", "");

            label_PB2_OID角度.Text = Sta_Robot_Pubbo_2.OID_Angle.ToString();
            label_PB2_OID角度流水号.Text = Sta_Robot_Pubbo_2.OID_Angle_count.ToString();

            /* 地图上的坐标 */
            小车位置_set(Sta_Robot_Pubbo_2.OID_Pos_X, Sta_Robot_Pubbo_2.OID_Pos_Y);
            小车角度_set(Sta_Robot_Pubbo_2.OID_Angle);

            /*  */

            /* 配置 */
            label_PB2_蓝牙通信.Text = Sta_Robot_Pubbo_2.BLE_Enable.ToString();
            label_PB2_蓝牙通信.BackColor = (Sta_Robot_Pubbo_2.BLE_Enable > 0) ? Color.Lime : Color.Yellow;

            label_PB2_语音识别.Text = Sta_Robot_Pubbo_2.ASR_Enable.ToString();
            label_PB2_语音识别.BackColor = (Sta_Robot_Pubbo_2.ASR_Enable > 0) ? Color.Lime : Color.Yellow;

            label_PB2_教学场景.Text = Sta_Robot_Pubbo_2.Teach_Enable.ToString();
            label_PB2_教学场景.BackColor = (Sta_Robot_Pubbo_2.Teach_Enable > 0) ? Color.Lime : Color.Yellow;

            label_PB2_默认音量.Text = Sta_Robot_Pubbo_2.voice_vol.ToString();
            label_PB2_默认音量.BackColor = (Sta_Robot_Pubbo_2.voice_vol > 0) ? Color.Lime : Color.Yellow;

            label_PB2_遥控速度.Text = Sta_Robot_Pubbo_2.Rmt_sped.ToString();

            /*  */
            TSS_Label_LCD_emoji_online.Text = (Sta_Robot_Pubbo_2.LCD_emoji_online == 1) ? "在线" : "离线";
            TSS_Label_LCD_emoji_online.BackColor = (Sta_Robot_Pubbo_2.LCD_emoji_online == 1) ? Color.Lime : this.BackColor;

            TSS_Label_LCD_AI_online.Text = (Sta_Robot_Pubbo_2.LCD_AI_online == 1) ? "在线" : "离线";
            TSS_Label_LCD_AI_online.BackColor = (Sta_Robot_Pubbo_2.LCD_AI_online == 1) ? Color.Lime : this.BackColor;

            tSS_Label_IIC电源.Text = (Sta_Robot_Pubbo_2.IIC_Power == 1) ? "开启" : "关闭";
            tSS_Label_IIC电源.BackColor = (Sta_Robot_Pubbo_2.IIC_Power == 1) ? Color.Lime : this.BackColor;

            /* 通信统计 */
            label_PB2_通信统计.Text = Sta_Robot_Pubbo_2.frame_seq.ToString();
        }

        /*
         * 通信状态
         */
        UInt32 PB1_frame_count_last = 0;
        int PB1_com_sta = 0, PB1_com_sta_last = 0xff;

        UInt32 PB2_frame_count_last = 0;
        int PB2_com_sta = 0, PB2_com_sta_last = 0xff;

        private void timer_com_sta_Tick(object sender, EventArgs e)
        {
            /* PB 1 通信状态  */
            if (PB1_frame_count_last != Sta_Robot_Master.frame_count)
            {
                PB1_frame_count_last = Sta_Robot_Master.frame_count;
                PB1_com_sta = 1;
            }
            else
            {
                PB1_com_sta = 0;
            }

            if (PB1_com_sta_last != PB1_com_sta)
            {
                PB1_com_sta_last = PB1_com_sta;
                if (1 == PB1_com_sta)
                {
                    Invoke((new Action(() =>
                    {
                        label_通信状态.Text = "通信正常";
                        label_通信状态.BackColor = this.BackColor;

                        Robot_Master_HardInfo = "";
                        textBox_HardInfo.Text = "";
                    })));

                }
                else
                {
                    Invoke((new Action(() =>
                    {
                        label_通信状态.Text = "通信断开";
                        label_通信状态.BackColor = Color.Red;
                    })));
                }
            }

            /* PB 2 通信状态  */
            if (PB2_frame_count_last != Sta_Robot_Pubbo_2.frame_seq)
            {
                PB2_frame_count_last = Sta_Robot_Pubbo_2.frame_seq;
                PB2_com_sta = 1;
            }
            else
            {
                PB2_com_sta = 0;
            }

            if (PB2_com_sta_last != PB2_com_sta)
            {
                PB2_com_sta_last = PB2_com_sta;
                if (1 == PB2_com_sta)
                {
                    Invoke((new Action(() =>
                    {
                        label_PB2_通信状态.Text = "通信正常";
                        label_PB2_通信状态.BackColor = this.BackColor;

                        Robot_Master_HardInfo = "";
                        textBox_PB2_HardInfo.Text = "";
                    })));
                }
                else
                {
                    Invoke((new Action(() =>
                    {
                        label_PB2_通信状态.Text = "通信断开";
                        label_PB2_通信状态.BackColor = Color.Red;
                    })));
                }
            }
        }

        private void button_你好_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "audio_play(people_hello);\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_冒泡声_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "audio_play(music_bubble);\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_点阵测试_Click(object sender, EventArgs e)
        {
            Thread t = new Thread(Thread_show_test);
            t.Start();
        }

        private void Thread_show_test()
        {
            int i;
            string p = "";
            byte[] byteArray;

            for (i = 0; i < 7; i++)
            {
                p = "show_test(";
                p += i.ToString();
                p += ");\r";
                byteArray = System.Text.Encoding.Default.GetBytes(p);
                Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
                Thread.Sleep(500);
            }
        }

        private void button_点阵测试_横1_Click(object sender, EventArgs e)
        {
            string p = "show_test(0);\r";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_点阵测试_横2_Click(object sender, EventArgs e)
        {
            string p = "show_test(1);\r";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_点阵测试_竖1_Click(object sender, EventArgs e)
        {
            string p = "show_test(2);\r";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_点阵测试_竖2_Click(object sender, EventArgs e)
        {
            string p = "show_test(3);\r";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_点阵测试_斜1_Click(object sender, EventArgs e)
        {
            string p = "show_test(4);\r";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_点阵测试_斜2_Click(object sender, EventArgs e)
        {
            string p = "show_test(5);\r";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_点阵测试_全亮_Click(object sender, EventArgs e)
        {
            string p = "show_test(6);\r";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void button_颜色测试_Click(object sender, EventArgs e)
        {
            Thread t = new Thread(Thread_color_test);
            t.Start();
        }

        private void Thread_color_test()
        {
            string[] color = { "red", "green", "blue", "white", "off" };
            int i;
            string p = "";
            byte[] byteArray;

            for (i = 0; i < 5; i++)
            {
                p = "LED_set_color(";
                p += color[i];
                p += ");\r";
                byteArray = System.Text.Encoding.Default.GetBytes(p);
                Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
                Thread.Sleep(500);
            }
        }

        /*
         * OpenTK
         */
        private static GameWindow gameWindow = new GameWindow(GameWindowSettings.Default, NativeWindowSettings.Default);

        private void pictureBox_robot_Click(object sender, EventArgs e)
        {
            //gameWindow.Run();
        }

        /*********************************************************
         * 扩展测试
         *********************************************************/
        int EX_res = 0, EX_power = 0, EX_SCL = 0, EX_SDA = 0;
        private void button_扩展电源_Click(object sender, EventArgs e)
        {
            EX_power = (0 == EX_power) ? 1 : 0;

            button_扩展电源.Text = "扩展电源" + ((0 == EX_power) ? "关" : "开");
            button_扩展电源.BackColor = (0 == EX_power) ? Color.White : Color.Red;

            EX_IIC_test_send();
        }

        private void button_扩展SDA_Click(object sender, EventArgs e)
        {
            EX_SDA = (0 == EX_SDA) ? 1 : 0;

            button_扩展SDA.Text = "扩展SDA" + ((0 == EX_SDA) ? "关" : "开");
            button_扩展SDA.BackColor = (0 == EX_SDA) ? Color.White : Color.Red;

            EX_IIC_test_send();
        }

        private void button_扩展SCL_Click(object sender, EventArgs e)
        {
            EX_SCL = (0 == EX_SCL) ? 1 : 0;

            button_扩展SCL.Text = "扩展SCL" + ((0 == EX_SCL) ? "关" : "开");
            button_扩展SCL.BackColor = (0 == EX_SCL) ? Color.White : Color.Red;

            EX_IIC_test_send();
        }

        void EX_IIC_test_send()
        {
            EX_res = 0;
            EX_res |= (0 == EX_power) ? 0x00 : 0x01;
            EX_res |= (0 == EX_SCL) ? 0x00 : 0x02;
            EX_res |= (0 == EX_SDA) ? 0x00 : 0x04;

            string p = "EX_IIC_test(";
            p += EX_res.ToString();
            p += ")\r\n";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void label_颜色传感器_DoubleClick(object sender, EventArgs e)
        {
            Clipboard.SetText("0x" + label_颜色传感器.Text);
            label_颜色传感器.Text = "已复制";

        }

        private void label_识别颜色_Click(object sender, EventArgs e)
        {
            Form_color_dist sw = new Form_color_dist();
            sw.Show();
        }

        private void timer_wdog_send_Tick(object sender, EventArgs e)
        {
            // 检查线程状态
            if (thread_send == null || !thread_send.IsAlive)
            {
                try
                {
                    // 如果线程为空或已停止，重新创建并启动线程
                    thread_send = new Thread(Thread_Factory_send);
                    thread_send.IsBackground = true; // 设置为后台线程，确保程序退出时线程自动结束
                    thread_send.Start();

                    // 日志或提示
                    Console.WriteLine("thread_send 已恢复正常运行");
                }
                catch (Exception ex)
                {
                    // 捕获异常并记录日志
                    Console.WriteLine("恢复 thread_send 时发生异常: " + ex.Message);
                }
            }
        }

        private void Form_Factory_Robot_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer_wdog_send.Enabled = false;
            timer_refresh.Enabled = false;
            timer_com_sta.Enabled = false;

            thread_send.Interrupt();
        }

        private void bt_标定白色_Click(object sender, EventArgs e)
        {
            string Text = "Gray_in_calib(1)";

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(Text + '\r');
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_标定黑色_Click(object sender, EventArgs e)
        {
            string Text = "Gray_in_calib(0)";

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(Text + '\r');
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_设置蓝牙通信_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "BLE_Enable\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_设置语音识别_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "ASR_Enable\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);

        }

        private void bt_设置教学场景_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "Teach_Enable\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);

        }

        private void bt_设置默认音量_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "audio_vol\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void tSSLabel_宽度展开_Click(object sender, EventArgs e)
        {
            if (this.Width < 1410)          // 扩
            {
                this.Width = 1410;
                tSSLabel_宽度展开.Text = "<<";
            }
            else if (this.Width > 1150)    // 缩
            {
                this.Width = 1150;
                tSSLabel_宽度展开.Text = ">>";
            }

        }

        private void bt_清空选择_Click(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
            checkBox8.Checked = false;
            checkBox9.Checked = false;
            checkBox10.Checked = false;
            checkBox11.Checked = false;
            checkBox12.Checked = false;
            checkBox13.Checked = false;
            checkBox14.Checked = false;
            checkBox15.Checked = false;
            checkBox16.Checked = false;
            checkBox17.Checked = false;
            checkBox18.Checked = false;
        }

        private void 小车位置_set(int x, int y)
        {
            if (x > 584 || y > 584) return;

            int offset_x = bt_00.Location.X - label_小车位置.Width / 2;
            int offset_y = bt_00.Location.Y - label_小车位置.Height / 2;

            label_小车位置.Location = new Point(offset_x + x * 30 / 146, offset_y + y * 30 / 146);
        }
        private void 小车角度_set(int angle)
        {
            string[] directions = { "→", "↗", "↑", "↖", "←", "↙", "↓", "↘" };
            int idx = (int)((angle + 22.5) / 45.0) % 8;

            label_小车位置.Text = directions[idx];
        }

        private void bt_导航_Click(object sender, EventArgs e)
        {
            Point 起点 = new Point(0, 0);
            Point 终点 = new Point(0, 0);

            // 起点
            if (sender == null) { 终点.X = 255; 终点.Y = 255; }
            else if (sender == bt_00) { 终点.X = 0; 终点.Y = 0; }
            else if (sender == bt_01) { 终点.X = 0; 终点.Y = 1; }
            else if (sender == bt_02) { 终点.X = 0; 终点.Y = 2; }
            else if (sender == bt_03) { 终点.X = 0; 终点.Y = 3; }

            else if (sender == bt_10) { 终点.X = 1; 终点.Y = 0; }
            else if (sender == bt_11) { 终点.X = 1; 终点.Y = 1; }
            else if (sender == bt_12) { 终点.X = 1; 终点.Y = 2; }
            else if (sender == bt_13) { 终点.X = 1; 终点.Y = 3; }

            else if (sender == bt_20) { 终点.X = 2; 终点.Y = 0; }
            else if (sender == bt_21) { 终点.X = 2; 终点.Y = 1; }
            else if (sender == bt_22) { 终点.X = 2; 终点.Y = 2; }
            else if (sender == bt_23) { 终点.X = 2; 终点.Y = 3; }

            else if (sender == bt_30) { 终点.X = 3; 终点.Y = 0; }
            else if (sender == bt_31) { 终点.X = 3; 终点.Y = 1; }
            else if (sender == bt_32) { 终点.X = 3; 终点.Y = 2; }
            else if (sender == bt_33) { 终点.X = 3; 终点.Y = 3; }

            // 发送导航指令
            string p = "";
            p += "OID_navigate_to(";
            p += comboBox_PB2_行驶方式.SelectedIndex.ToString() + ",";  // 行驶方式
            p += 终点.X.ToString() + ",";
            p += 终点.Y.ToString() + ");\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_设置遥控速度_Click(object sender, EventArgs e)
        {

        }

        private void bt_PB2_转向_Click(object sender, EventArgs e)
        {
            int 角度 = 0;
            if (sender == null) { 角度 = 0; return; }
            else if (sender == bt_PB2_转向0) { 角度 = 0; }
            else if (sender == bt_PB2_转向45) { 角度 = 45; }
            else if (sender == bt_PB2_转向90) { 角度 = 90; }
            else if (sender == bt_PB2_转向135) { 角度 = 135; }
            else if (sender == bt_PB2_转向180) { 角度 = 180; }
            else if (sender == bt_PB2_转向225) { 角度 = 225; }
            else if (sender == bt_PB2_转向270) { 角度 = 270; }
            else if (sender == bt_PB2_转向315) { 角度 = 315; }

            // 发送导航指令
            string p = "";
            p += "car_ga(";
            p += 角度.ToString();  // 行驶方式
            p += ");\r";

            Form_main.Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }
    }
}
