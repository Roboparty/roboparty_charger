using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static 移动机器人上位机.COM_B;
using String = System.String;

namespace 移动机器人上位机
{
    public partial class Form_COM_B_helper : Form
    {
        public Form_COM_B_helper()
        {
            InitializeComponent();
        }

        List<string> List_rec;
        //List<Color> List_color;

        private void Form_COM_B_helper_Load(object sender, EventArgs e)
        {
            this.Top = 0;
            this.Left = 0;

            List_rec = new List<string>();
            //List_color = new List<Color>();

            bt_粘贴_分析_Click(null, null);

            // 添加 Role_em 枚举的所有值到 comboBox_发送方
            comboBox_发送方.Items.Clear();
            foreach (Role_em role in Enum.GetValues(typeof(Role_em)))
            {
                comboBox_发送方.Items.Add(role);
                comboBox_接收方.Items.Add(role);
            }
            if (comboBox_发送方.Items.Count > 0)
            {
                comboBox_发送方.SelectedIndex = 0;
                comboBox_接收方.SelectedIndex = 0;
            }

            // 添加 CMD_em 枚举的所有值到 comboBox_CMD
            comboBox_命令字.Items.Clear();
            foreach (CMD_em cmd in Enum.GetValues(typeof(CMD_em)))
            {
                comboBox_命令字.Items.Add(cmd);
            }
            if (comboBox_命令字.Items.Count > 0)
            {
                comboBox_命令字.SelectedIndex = 0;
            }
        }

        private void bt_清空_Click(object sender, EventArgs e)
        {
            richTextBox_数据输入.Text = "";
            richTextBox_数据输出.BackColor = Color.White;
        }

        private void bt_粘贴_分析_Click(object sender, EventArgs e)
        {
            // 粘贴
            IDataObject iData = Clipboard.GetDataObject();
            if (iData.GetDataPresent(DataFormats.Text))
            {
                //如果剪贴板中的数据是文本格式 
                richTextBox_数据输入.Text = (string)iData.GetData(DataFormats.Text);//检索与指定格式相关联的数据 
            }

            bt_分析_Click(null, null);
        }

        private void bt_分析_Click(object sender, EventArgs e)
        {
            if (richTextBox_数据输入.Text == "")
            {
                richTextBox_数据输出.BackColor = Color.White;
                return;
            }

            /* 纠错 + 格式化 */
            string string_in = "";
            string_in = richTextBox_数据输入.Text;
            string_in = string_in.Replace(",", ""); // 去除逗号
            string_in = string_in.Replace("0x", ""); // 去除0x

            string_in = string_in.Replace("AE B0", "\r\nAE B0"); // +换行
            string_in = string_in.Replace("ae b0", "\r\nae b0"); // +换行

            string_in = string_in.Replace("\r\n\r\n", "\r\n"); // -重复换行
            string_in = string_in.Replace("\r\r", "\r"); // -重复换行
            string_in = string_in.Replace("\n\n", "\n"); // -重复换行

            richTextBox_数据输入.Text = string_in;

            /* 转数组 */
            byte[] data_in = HexStringToByteArray(string_in);

            /* 开始分析 */
            Com_B_Help_Analyze(data_in, data_in.Length);
        }

        /**********************************************************************
        * 输出
        **********************************************************************/
        string text_数据输出 = "";
        private void text_数据输出_clear()
        {
            text_数据输出 = "";
        }

        private void text_数据输出_add(string addin)
        {
            text_数据输出 += addin;
        }

        /**********************************************************************
        * 显示
        **********************************************************************/
        int show_frame_n = 0;
        private void richTextBox_数据输出_show_frame()
        {
            if (List_rec.Count == 0)
            {
                richTextBox_数据输出.Text = "";
                label_帧数.Text = "0" + "/" + List_rec.Count.ToString();
                return;
            }

            if (show_frame_n > List_rec.Count - 1)
            {
                show_frame_n = 0;
            }

            richTextBox_数据输出.Text = List_rec[show_frame_n];
            label_帧数.Text = (show_frame_n + 1).ToString() + "/" + List_rec.Count.ToString();
        }

        private void bt_上一帧_Click(object sender, EventArgs e)
        {
            if (show_frame_n < 1)
            {
                show_frame_n = List_rec.Count - 1;
            }
            else
            {
                show_frame_n--;
            }

            richTextBox_数据输出_show_frame();
        }

        private void bt_下一帧_Click(object sender, EventArgs e)
        {
            show_frame_n++;
            if (show_frame_n > List_rec.Count - 1)
            {
                show_frame_n = 0;
            }
            richTextBox_数据输出_show_frame();
        }

        /**********************************************************************
        * 寻找 开始标志
        **********************************************************************/
        private static int Com_B_FindPackBegin(byte[] data, int len)
        {
            int i;

            for (i = 0; i < len; i++)
            {
                if (data[i] == 0xae && data[i + 1] == 0xb0)
                {
                    return i;
                }
            }
            return -1;
        }

        private RES_em Com_B_Help_Analyze(byte[] rec_data, int len)
        {
            int Analyze_count = 0;
            byte[] frame = new byte[100 * 1024];
            byte[] ACK_data = new byte[2];

            int begin;
            int i;

            List_rec.Clear();

            do
            {
                text_数据输出_clear();

                /* 寻找 开始标志 与 结束标志 */
                begin = Com_B_FindPackBegin(rec_data, len);
                if (begin > -1)  // 找到 开始标志 与 结束标志
                {
                    for (i = 0; i < len - begin; i++)
                    {
                        frame[i] = rec_data[i + begin];
                    }

                    text_数据输出_add("帧    头: AE B0" + "\r\n");

                    /* 长度 */
                    Com_B_pack.Len = (int)(frame[2] << 8 | frame[3]);
                    text_数据输出_add("总 长 度: " + String.Format("{0:X4}", Com_B_pack.Len) + " = " + Com_B_pack.Len.ToString() + " Byte" + "\r\n");

                    if (Com_B_pack.Len > 2000)
                    {
                        text_数据输出_add("长度太长\r\n");
                        List_rec.Add(text_数据输出);
                        text_数据输出_clear();

                        /* 一帧解析完毕，销毁帧头 */
                        Analyze_count++;
                        rec_data[begin + 0] = 0;
                        rec_data[begin + 1] = 0;

                        continue;
                    }

                    /* 长度是否合法 */
                    if (rec_data.Length <= Com_B_pack.Len + 10)
                    {
                        text_数据输出_add("长度不够\r\n");
                        return RES_em.RES_short_length;
                    }

                    /* 报文方向 */
                    Com_B_pack.Role_TX = (Role_em)(frame[4]);
                    Com_B_pack.Role_RX = (Role_em)(frame[5]);

                    text_数据输出_add("发 送 方: " + String.Format("{0:X2}", (int)Com_B_pack.Role_TX) + "   = " + Com_B_pack.Role_TX + "\r\n");
                    text_数据输出_add("接 收 方: " + String.Format("{0:X2}", (int)Com_B_pack.Role_RX) + "   = " + Com_B_pack.Role_RX + "\r\n");

                    /* CMD */
                    Com_B_pack.CMD = (CMD_em)(frame[6] << 8 | frame[7]);
                    text_数据输出_add("命 令 字: " + String.Format("{0:X2}", (int)Com_B_pack.CMD) + " = " + Com_B_pack.CMD + "\r\n");

                    /* 校验 */
                    Com_B_pack.CRC_RX = frame[Com_B_pack.Len - 2] << 8 | frame[Com_B_pack.Len - 1];
                    Com_B_pack.CRC_calcu = CRC.CRC16_Modbus(frame, Com_B_pack.Len - 2);

                    if (Com_B_pack.CRC_calcu != Com_B_pack.CRC_RX)  // 校验 不正确
                    {
                        richTextBox_数据输出.BackColor = Color.FromArgb(255, 155, 0);
                        text_数据输出_add("校    验: " + String.Format("{0:X2}", Com_B_pack.CRC_RX) + " != " + String.Format("{0:X2}", Com_B_pack.CRC_calcu) + " | " + Com_B_pack.CRC_RX.ToString() + " != " + Com_B_pack.CRC_calcu.ToString() + "\r\n");
                    }
                    else                                            // 校验 正确
                    {
                        text_数据输出_add("校    验: " + String.Format("{0:X2}", Com_B_pack.CRC_RX) + " == " + String.Format("{0:X2}", Com_B_pack.CRC_calcu) + " | " + Com_B_pack.CRC_RX.ToString() + " == " + Com_B_pack.CRC_calcu.ToString() + "\r\n");

                        int Com_B_LEN = Com_B_pack.Len - 10;
                        byte[] Com_B_DATA = new byte[Com_B_LEN];
                        for (i = 0; i < Com_B_LEN; i++)
                        {
                            Com_B_DATA[i] = frame[i + 8];
                        }

                        text_数据输出_add("有效长度: " + (Com_B_pack.Len - 10).ToString() + " Byte" + "\r\n");

                        text_数据输出_add("负载内容: ");
                        for (i = 0; i < Com_B_LEN; i++)
                        {
                            text_数据输出_add(String.Format("{0:X2}", Com_B_DATA[i]) + " ");
                        }
                        text_数据输出_add("\r\n");

                        text_数据输出_add("转字符串: ");
                        for (i = 0; i < Com_B_LEN; i++)
                        {
                            text_数据输出_add(" ");
                            text_数据输出_add(NunToChar(Com_B_DATA[i]));
                            text_数据输出_add(" ");
                        }
                        text_数据输出_add("\r\n");
                        text_数据输出_add("-------------------------------\r\n");
                    }

                    List_rec.Add(text_数据输出);
                    text_数据输出_clear();

                    /* 一帧解析完毕，销毁帧头 */
                    Analyze_count++;
                    rec_data[begin + 0] = 0;
                    rec_data[begin + 1] = 0;
                }
            } while (begin > -1);

            /* 显示 */
            show_frame_n = 0;
            richTextBox_数据输出_show_frame();

            if (0 == Analyze_count)
            {
                richTextBox_数据输出.BackColor = Color.FromArgb(255, 155, 0);
                text_数据输出_add("没有找到帧头\r\n");
                return RES_em.RES_No_Begin;
            }

            return RES_em.RES_Ok;
        }

        /// 
        /// 数字转字母
        /// 
        /// 要转换成字母的数字（数字范围在闭区间[65,90]）
        /// 
        private string NunToChar(byte num)
        {
            string res = "";
            if (num >= 32 && num < 126)
            {
                byte[] dat = new byte[1];
                dat[0] = num;
                //dat[1] = 0;
                res = System.Text.Encoding.Default.GetString(dat);
            }
            else
            {
                res = ".";
            }

            return res;
        }

        // 将16进制字符串转换成byte数组
        private byte[] HexStringToByteArray(string hexString)
        {
            int i;
            int temp;

            // 去掉空格
            hexString = hexString.Trim();
            hexString = hexString.Replace(" ", "");
            hexString = hexString.Replace("\r", "");
            hexString = hexString.Replace("\n", "");

            //将16进制转成字节数组
            byte[] byteArray = new byte[hexString.Length / 2];

            for (i = 0; i < byteArray.Length; i++)
            {
                try
                {
                    temp = Convert.ToInt32(hexString.Substring(i * 2, 2), 16);
                    byteArray[i] = (byte)temp;
                }
                catch
                {

                }
            }
            return byteArray;
        }


        private string CleanHexInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // 只保留0-9, a-f, A-F, 空格
            var sb = new StringBuilder();
            foreach (char c in input)
            {
                if ((c >= '0' && c <= '9') ||
                    (c >= 'a' && c <= 'f') ||
                    (c >= 'A' && c <= 'F') ||
                    c == ' ')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private void bt_发送帧_Click(object sender, EventArgs e)
        {
            // 显式转换 comboBox_发送方.SelectedItem 为 Role_em  
            Role_em Role_TX = (Role_em)comboBox_发送方.SelectedItem;
            Role_em Role_RX = (Role_em)comboBox_接收方.SelectedItem;
            CMD_em CMD = (CMD_em)comboBox_命令字.SelectedItem;

            textBox_负载内容.Text = CleanHexInput(textBox_负载内容.Text); // 清理输入

            // 将16进制字符串转换为byte数组
            byte[] data = HexStringToByteArray(textBox_负载内容.Text);
            int data_len = data.Length;

            // 调用发送帧方法
            byte[] pack = Com_B_send_pack(Role_TX, Role_RX, CMD, data, data_len);
            label_帧长度.Text = pack.Length.ToString();
            textBox_帧HEX.Text = pack.Length > 0 ? BitConverter.ToString(pack).Replace("-", " ") : "";
        }

        private void comboBox_命令字_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
