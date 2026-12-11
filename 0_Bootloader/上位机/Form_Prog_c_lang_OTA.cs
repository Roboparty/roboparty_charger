using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static 移动机器人上位机.COM_B;
using static 移动机器人上位机.Form_main;

namespace 移动机器人上位机
{
    public partial class Form_Prog_c_lang_OTA : Form
    {
        public Form_Prog_c_lang_OTA()
        {
            InitializeComponent();
        }

        Role_em My_Role = Role_em.Role_PC_USB;

        private void TextBox_升级日志_clean()
        {
            try
            {
                Invoke((new Action(() =>
                {
                    TextBox_升级日志.Text = "";
                })));
            }
            catch
            {

            }
        }

        private void TextBox_日志_add(string str)
        {
            try
            {
                Invoke((new Action(() =>
                {
                    TextBox_升级日志.Text += str;
                })));
            }
            catch
            {

            }
        }


        /*****************************************************************************************
         * 固件升级
         * obj_RobotBin.name 固件名称
         * obj_RobotBin.data 固件数组
         * obj_RobotBin.len  固件大小
         *****************************************************************************************/
        static byte[] Send_arr = null;
        static int Send_arr_n = 0;

        static void Send_arr_clean()
        {
            Send_arr = new byte[2048];
            Send_arr_n = 0;
        }

        static void Send_arr_add(byte ch)
        {
            Send_arr[Send_arr_n] = ch;
            Send_arr_n++;
        }

        static void Send_arr_add_string(string str)
        {
            int i;
            byte[] arr = System.Text.Encoding.Default.GetBytes(str);

            for (i = 0; i < arr.Length; i++)
            {
                Send_arr_add(arr[i]);
            }
        }


        private void button_下载_Click(object sender, EventArgs e)
        {
            TextBox_日志_add("升级开始\r\n");

            /* 打开文件 */
            string prog = Text_script.Text + "\0\0\0\0";
            if (prog.Length % 2 != 0) prog = prog + "\0";
            byte[] data = System.Text.Encoding.Default.GetBytes(prog);

            if (data.Length <= 4)
            {
                TextBox_日志_add("文件大小异常\r\n");
                return;
            }

            /* 创建线程，发送文件 */
            Thread t = new Thread(Thread_RobotBin_upgrade);
            object obj_file = new
            {
                name = "Pico.c",
                data = data,
                len = data.Length
            };
            t.Start(obj_file);
        }


        private void Thread_RobotBin_upgrade(object obj_file)
        {
            int res;
            long i, j;

            DateTime time_begin, time_end;
            time_begin = DateTime.Now;  //获取当前时间

            TextBox_升级日志_clean();

            Invoke((new Action(() =>
            {
                label_升级进度.Text = "0%";
                progressBar_升级.Value = 0;
            })));

            /***************************************** 获取参数 *****************************************/
            string f_name = ((dynamic)obj_file).name;
            long f_len = ((dynamic)obj_file).len;
            byte[] f_data = ((dynamic)obj_file).data;

            long p_count;
            p_count = f_len / 128;
            if (f_len % 128 > 0)
            {
                p_count += 1;
            }

            int crc = CRC.CRC16_Modbus(f_data, f_len);

            TextBox_日志_add("文 件 名: " + f_name + "\r\n");
            TextBox_日志_add("文件大小: " + f_len.ToString() + " Byte = " + ((float)f_len / 1024).ToString("0.000") + " KB" + "\r\n");
            TextBox_日志_add("数据包数: " + p_count.ToString() + "\r\n");
            TextBox_日志_add("CRC     : " + crc.ToString() + "\r\n");

            /***************************************** 询问设备信息 *****************************************/
            Robot_Master_HardInfo = "";
            Send_arr_clean();
            res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_AskDevInfo, Send_arr, Send_arr_n, 500, 5000);
            if (res != 0)
            {
                TextBox_日志_add("\r\n获取设备信息失败" + res.ToString() + "\r\n");
                return;
            }

            if (Robot_Master_HardInfo == "")
            {
                TextBox_日志_add("\r\n设备不兼容\r\n");
                return;
            }

            TextBox_日志_add("设备信息: " + Robot_Master_HardInfo + "\r\n");

            /***************************************** 传输的过程 *****************************************/
            /* 发送第1包，信息包 */
            TextBox_日志_add(".");
            Send_arr_clean();
            Send_arr_add_string(f_name + ";");
            Send_arr_add_string(f_len.ToString() + ";");
            Send_arr_add_string(crc.ToString() + ";");
            res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_OTA_Begin, Send_arr, Send_arr_n, 2000, 7000);
            if (res != 0)
            {
                TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                return;
            }

            /* 发送第1+包，数据包 */
            p_count = f_len / 128;
            for (i = 0; i < p_count; i++)
            {
                TextBox_日志_add(".");

                Send_arr_clean();
                Send_arr_add((byte)(i >> 8));
                Send_arr_add((byte)i);

                for (j = 0; j < 128; j++)
                {
                    Send_arr_add(f_data[i * 128 + j]);
                }

                res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_OTA_data, Send_arr, Send_arr_n, 600, 2000);
                if (res != 0)
                {
                    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                    return;
                }

                /* 显示进度 */
                int Value = (int)(i * 100 / p_count);
                Invoke((new Action(() =>
                {
                    label_升级进度.Text = Value.ToString() + "%";
                    progressBar_升级.Value = Value > 100 ? 100 : Value;
                })));
            }

            /* 数据余数包 */
            long len = f_len % 128;
            if (len > 0)
            {
                Send_arr_clean();
                Send_arr_add((byte)(p_count >> 8));
                Send_arr_add((byte)p_count);

                for (j = 0; j < len; j++)
                {
                    Send_arr_add(f_data[p_count * 128 + j]);
                }

                res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_OTA_data, Send_arr, Send_arr_n, 600, 2000);
                if (res != 0)
                {
                    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                    return;
                }
            }

            /* 发送 last 1 包，结束包 */
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_OTA_End, Send_arr, 0);
            //res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_OTA_End, Send_arr, 0, 100);
            //if (res != 0)
            //{
            //    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
            //    return;
            //}

            /* 升级成功 */
            TextBox_日志_add("\r\n升级成功");
            time_end = DateTime.Now;	//获取当前时间
            TimeSpan ts = time_end - time_begin;	//计算时间差
            TextBox_日志_add(" (用时: " + ts.TotalSeconds.ToString("0") + "s)\r\n");

            Invoke((new Action(() =>
            {
                label_升级进度.Text = "100%";
                progressBar_升级.Value = 100;
            })));
        }

        private void button_清空_Click(object sender, EventArgs e)
        {

        }

        private void button_运行_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "Picoc_run\r";

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_格式化_Click(object sender, EventArgs e)
        {

        }

        private void Text_script_TextChanged(object sender, EventArgs e)
        {
            // 程序长度
            tSS_Label_byte.Text = Text_script.Text.Length.ToString();
        }

        private void 打开OToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string FileName;
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.InitialDirectory = Environment.CurrentDirectory + "\\script";
            OFD.Filter = "脚本文件(*.c)|*.c|所有文件(*.*)|*.*";
            OFD.DefaultExt = "c";                                          // 设置默认格式（可以不设）
            OFD.FilterIndex = 1;
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                // 加载脚本到文本框
                FileName = OFD.FileName;
                StreamReader f_script = new StreamReader(FileName);
                string content;
                Text_script.Text = "";
                while ((content = f_script.ReadLine()) != null)
                {
                    Text_script.Text += content.ToString() + "\r\n";
                }
                f_script.Close();
            }
        }

        private void button_下载_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F7)
            {
                button_下载_Click(null, null);
            }
        }
    }
}
