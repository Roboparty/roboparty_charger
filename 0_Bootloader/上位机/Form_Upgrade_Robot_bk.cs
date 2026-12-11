using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static 移动机器人上位机.COM_B;
using static 移动机器人上位机.Encrypt;

namespace 移动机器人上位机
{
    public partial class Form_Upgrade_Robot_bk : Form
    {
        public Form_Upgrade_Robot_bk()
        {
            InitializeComponent();
        }

        int Form_pos = 0;

        private void Form_Robot_bk_Upgrade_Load(object sender, EventArgs e)
        {
            // 从共享内存中申请一个位置
            Form_pos = Form_main.Mmf_child_pos_get();

            // 根据标记，设置窗口位置
            int n_Width = Screen.GetWorkingArea(this).Width / this.Width;   // 宽度容量
            this.Top = Form_pos / n_Width * this.Height;
            this.Left = Form_pos % n_Width * this.Width;

            /* 打开上一次使用的文件 */
            string last_string = Form_main.File_read_text("./param/Last_firmware_bk.ini");
            if (last_string != null)
            {
                textBox_固件文件.Text = last_string;
            }
            else
            {
                textBox_固件文件.Text = "";
            }

            /* 右下角图标 */
            pictureBox_demo.Image = Image.FromFile("./image/mobilebot_bk.png");
            pictureBox_demo.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        private void bt_选择升级文件_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.InitialDirectory = Environment.CurrentDirectory + "\\BinRobot";
            OFD.Filter = "固件(*.bin)|*.bin|所有文件(*.*)|*.*";
            OFD.FilterIndex = 1;
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                // 加载脚本到文本框
                textBox_固件文件.Text = OFD.FileName;
                textBox_固件文件.SelectionStart = textBox_固件文件.Text.Length;
            }

            /* 检查文件名 */
            string FileName = textBox_固件文件.Text.Trim();
            if (FileName == "")
            {
                TextBox_日志_add("请选择文件\r\n");
                return;
            }

            if (!File.Exists(FileName))
            {
                TextBox_日志_add("文件不存在\r\n");
                return;
            }

            /* 打开文件 */
            long len = 0;
            byte[] data;
            try
            {
                FileStream fileStream = new FileStream(FileName, FileMode.Open);
                BinaryReader binaryReader = new BinaryReader(fileStream);
                len = fileStream.Length; //获取文件长度
                data = new byte[len];
                binaryReader.Read(data, 0, data.Length);//读取文件
                binaryReader.Close();
            }
            catch
            {
                TextBox_日志_add("文件载入异常\r\n");
                return;
            }

            if (len == 0)
            {
                TextBox_日志_add("文件大小异常\r\n");
                return;
            }

            TextBox_升级日志_clean();
            TextBox_日志_add("文 件 名: " + FileName.Substring(FileName.LastIndexOf("\\") + 1) + "\r\n");
            TextBox_日志_add("文件大小: " + len.ToString() + " Byte = " + ((float)len / 1024).ToString("0.000") + " KB" + "\r\n");
        }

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

        private void bt_升级_Click(object sender, EventArgs e)
        {
            if (bt_升级.Enabled == false)
            {
                return;
            }

            TextBox_升级日志_clean();

            /* 检查文件名 */
            string FileName = textBox_固件文件.Text.Trim();
            if (FileName == "")
            {
                TextBox_日志_add("请选择文件\r\n");
                return;
            }

            /* 打开文件 */
            long len = 0;
            byte[] data;
            try
            {
                FileInfo fi = new FileInfo(FileName);
                TextBox_日志_add("固件日期: " + fi.LastWriteTime.ToString() + "         ");

                FileStream fileStream = new FileStream(FileName, FileMode.Open);
                BinaryReader binaryReader = new BinaryReader(fileStream);
                len = fileStream.Length; //获取文件长度
                data = new byte[len];
                binaryReader.Read(data, 0, data.Length);//读取文件
                binaryReader.Close();
            }
            catch
            {
                TextBox_日志_add("文件载入异常\r\n");
                return;
            }

            if (len == 0)
            {
                TextBox_日志_add("文件大小异常\r\n");
                return;
            }

            /* 创建线程，发送文件 */
            FileName = FileName.Substring(FileName.LastIndexOf("\\") + 1);
            Thread t = new Thread(Thread_RobotBin_upgrade);
            object obj_file = new
            {
                name = FileName,
                data = data,
                len = len
            };
            t.Start(obj_file);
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


        private void bt_升级_Enabled_false()
        {
            Invoke((new Action(() =>
            {
                bt_升级.Enabled = false;
            })));
        }

        private void bt_升级_Enabled_true()
        {
            Invoke((new Action(() =>
            {
                bt_升级.Enabled = true;
            })));
        }

        private void Thread_RobotBin_upgrade(object obj_file)
        {
            int res;
            int crc;
            long i, j;

            DateTime time_begin, time_end;

            bt_升级_Enabled_false();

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
            p_count = f_len / 1024;
            if (f_len % 1024 > 0)
            {
                p_count += 1;
            }

            crc = CRC.CRC16_Modbus(f_data, f_len);

            TextBox_日志_add("文 件 名: " + f_name + "\r\n");
            TextBox_日志_add("文件大小: " + f_len.ToString() + " Byte = " + ((float)f_len / 1024).ToString("0.000") + " KB" + "\r\n");
            //TextBox_升级日志_add("数据包数: " + p_count.ToString() + "\r\n");
            TextBox_日志_add("CRC     : " + crc.ToString() + "\r\n");

            /* 是否加密 */
            if (f_name.IndexOf("_enc") >= 0)    // 已加密
            {

            }
            else    // 未加密
            {
                // 加密数据
                f_data = Encrypt.Whalese_EncryptData(f_data);
                crc = CRC.CRC16_Modbus(f_data, f_len);
                TextBox_日志_add("CRC加密后: " + crc.ToString() + "\r\n");

                // 保存加密后的文件
                string filePath = textBox_固件文件.Text.Trim();
                string outPath = Path.Combine(
                    Path.GetDirectoryName(filePath),
                    Path.GetFileNameWithoutExtension(filePath) + "_enc" + Path.GetExtension(filePath)
                );

                try
                {
                    File.WriteAllBytes(outPath, f_data);
                }
                catch
                {
                    TextBox_日志_add("加密文件写入失败\r\n");
                }
            }

            /***************************************** 询问设备信息 *****************************************/
            Robot_Master_HardInfo = "";
            Send_arr_clean();
            res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_AskDevInfo, Send_arr, Send_arr_n, 500, 5000);
            if (res != 0)
            {
                TextBox_日志_add("\r\n获取设备信息失败" + res.ToString() + "\r\n");
                bt_升级_Enabled_true();
                return;
            }

            if (Robot_Master_HardInfo == "")
            {
                TextBox_日志_add("\r\n设备不兼容\r\n");
                bt_升级_Enabled_true();
                return;
            }

            TextBox_日志_add("设备信息: " + Robot_Master_HardInfo + "\r\n");

            /***************************************** 传输的过程 *****************************************/
            /* 发送第1包，信息包 */
            TextBox_日志_add(".");
            Send_arr_clean();
            Send_arr_add_string("backups.bin" + ";");
            Send_arr_add_string(f_len.ToString() + ";");
            Send_arr_add_string(crc.ToString() + ";");
            Send_arr_add(0x00);
            res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_Begin, Send_arr, Send_arr_n, 2000, 10000);
            if (res != 0)
            {
                Invoke((new Action(() => { MessageBox.Show(this, "备份固件 升级失败，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); })));
                TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                bt_升级_Enabled_true();
                return;
            }

            /* 发送第1+包，数据包 */
            time_begin = DateTime.Now;  //获取当前时间
            p_count = f_len / 1024;
            for (i = 0; i < p_count; i++)
            {
                TextBox_日志_add(".");

                Send_arr_clean();
                Send_arr_add((byte)(i >> 8));
                Send_arr_add((byte)i);

                for (j = 0; j < 1024; j++)
                {
                    Send_arr_add(f_data[i * 1024 + j]);
                }

                res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_data, Send_arr, Send_arr_n, 500, 4000);
                if (res != 0)
                {
                    Invoke((new Action(() => { MessageBox.Show(this, "备份固件 升级失败，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); })));
                    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                    bt_升级_Enabled_true();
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
            long len = f_len % 1024;
            if (len > 0)
            {
                Send_arr_clean();
                Send_arr_add((byte)(p_count >> 8));
                Send_arr_add((byte)p_count);

                for (j = 0; j < len; j++)
                {
                    Send_arr_add(f_data[p_count * 1024 + j]);
                }

                res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_data, Send_arr, Send_arr_n, 400, 4000);
                if (res != 0)
                {
                    Invoke((new Action(() =>{MessageBox.Show(this, "备份固件 升级失败，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);})));
                    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                    bt_升级_Enabled_true();
                    return;
                }
            }

            /* 发送 last 1 包，结束包 */
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_End, Send_arr, 0);
            //res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_End, Send_arr, 0, 100);
            //if (res != 0)
            //{
            //    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
            //    bt_升级_Enabled_true();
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

            bt_升级_Enabled_true();
        }

        private void Form_Robot_Upgrade_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F7)
            {
                bt_升级_Click(null, null);
            }
        }

        private void Form_Upgrade_Robot_bk_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F7)
            {
                bt_升级_Click(null, null);
            }
        }

        private void Form_Upgrade_Robot_bk_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form_main.Mmf_child_pos_del(Form_pos);

            /* 保存参数 */
            Form_main.File_write_text("./param/Last_firmware_bk.ini", textBox_固件文件.Text);
        }
    }
}
