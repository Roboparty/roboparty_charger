using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static 移动机器人上位机.COM_B;
using static 移动机器人上位机.Form_main;

namespace 移动机器人上位机
{
    public partial class Form_Prog_c_lang : Form
    {
        public Form_Prog_c_lang()
        {
            InitializeComponent();
        }

        string script_file_name = "";
        Role_em My_Role = Role_em.Role_PC_USB;


        private void Form_c_lang_Load(object sender, EventArgs e)
        {
            // 全屏
            this.WindowState = FormWindowState.Maximized;

            comboBox00.SelectedIndex = 3;
            comboBox10.SelectedIndex = 3;
            comboBox20.SelectedIndex = 3;
            comboBox30.SelectedIndex = 5;

            comboBox01.SelectedIndex = 3;
            comboBox11.SelectedIndex = 2;
            comboBox21.SelectedIndex = 4;
            comboBox31.SelectedIndex = 2;

            comboBox02.SelectedIndex = 3;
            comboBox12.SelectedIndex = 2;
            comboBox22.SelectedIndex = 3;
            comboBox32.SelectedIndex = 3;

            comboBox03.SelectedIndex = 3;
            comboBox13.SelectedIndex = 2;
            comboBox23.SelectedIndex = 3;
            comboBox33.SelectedIndex = 3;
        }

        /*
         * 显示日志
         * 左下角状态栏
         */
        void ShowLog(string str)
        {
            try
            {
                Invoke((new Action(() =>
                {
                    tSSta_Label_log.Text = str;
                })));
            }
            catch
            {

            }
        }

        /*
         * 菜单栏-打开
         */
        private void 打开OToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string FileName = "";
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

                script_file_name = FileName.Substring(FileName.LastIndexOf("\\") + 1);
                this.Text = "C语言编程  " + script_file_name;
            }
        }

        /*
         * 菜单栏-保存
         */
        private void 保存SToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string FileName = "";
            SaveFileDialog SFD = new SaveFileDialog();

            SFD.InitialDirectory = Environment.CurrentDirectory + "\\script";    // 起始路径
            SFD.Filter = "脚本文件(*.c)|*.c|所有文件(*.*)|*.*";                 // 筛选文件类型
            SFD.DefaultExt = "c";                                               // 设置默认格式（可以不设）
            SFD.FileName = script_file_name;
            SFD.AddExtension = true;                                            // 自动添加扩展名
            if (SFD.ShowDialog() == DialogResult.OK)                            // 显示该对话框，返回值代表用户是否点击了确定按钮
            {
                FileName = SFD.FileName;
                try
                {
                    using (StreamWriter sw = new StreamWriter(FileName))
                    {
                        sw.WriteLineAsync(Text_script.Text);
                    }
                    ShowLog("保存成功");
                }
                catch
                {
                    ShowLog("保存失败");
                }

                script_file_name = FileName.Substring(FileName.LastIndexOf("\\") + 1);
                this.Text = "C语言编程  " + script_file_name;
            }
        }

        void Text_script_insert(string text)
        {
            string s = Text_script.Text;
            int idx = Text_script.SelectionStart;
            s = s.Insert(idx, text);

            Text_script.Text = s;
            Text_script.SelectionStart = idx + text.Length;
            Text_script.Focus();
        }

        private void Text_script_add(string p, int Selection_offset)
        {
            Text_script_insert(p);
            int SelectionStart = Text_script.SelectionStart;
            Text_script.Text = Format_C_Code(Text_script.Text);
            Text_script.SelectionStart = SelectionStart - Selection_offset;
        }

        /*
         * 代码格式化
         * 
         * - 运算符前后有空格，
         * - 左大括号前有换行，
         * - 根据大括号层次进行缩进
         */
        string Format_C_Code(string code)
        {
            // 替换运算符前后确保有空格
#if    !true
            string[] operators = { "+", "-", "*", "/", "=", "<", ">", "!", "&", "|" };
            foreach (var op in operators)
            {
                code = Regex.Replace(code, $@"\s*\{op}\s*", $" {op} ");
            }
#endif

            // 处理左大括号前的换行和缩进
            int indentLevel = 0;
            StringBuilder formattedCode = new StringBuilder();
            string[] lines = code.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);// 以换行符分割字符串

            foreach (var line in lines)
            {
                string trimmedLine = line.Trim();
                if (trimmedLine.StartsWith("}"))
                {
                    indentLevel--;
                }

                formattedCode.AppendLine(new string(' ', indentLevel * 4) + trimmedLine);

                if (trimmedLine.EndsWith("{"))
                {
                    indentLevel++;
                }
            }

            return formattedCode.ToString();
        }

        private void bt_格式化_Click(object sender, EventArgs e)
        {
            Text_script.Text = Format_C_Code(Text_script.Text);
        }

        private void button_清空_Click(object sender, EventArgs e)
        {
            Text_script.Text = "";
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
            byte[] data = System.Text.Encoding.UTF8.GetBytes(prog);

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

            /* 十六进制debug */
            //            TextBox_日志_add("---------\r\n");
            //            TextBox_日志_add(BitConverter.ToString(f_data).Replace("-", " ") + "\r\n");
            //            TextBox_日志_add("---------\r\n");

            long p_count;
            p_count = f_len / 1024;
            if (f_len % 1024 > 0)
            {
                p_count += 1;
            }

            int crc = CRC.CRC16_Modbus(f_data, f_len);

            TextBox_日志_add("文 件 名: " + f_name + "\r\n");
            TextBox_日志_add("文件大小: " + f_len.ToString() + " Byte = " + ((float)f_len / 1024).ToString("0.000") + " KB" + "\r\n");
            TextBox_日志_add("数据包数: " + p_count.ToString() + "\r\n");
            TextBox_日志_add("CRC     : " + crc.ToString() + "\r\n");
#if !false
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
#endif
            /***************************************** 传输的过程 *****************************************/
            /* 发送第1包，信息包 */
            TextBox_日志_add(".");
            Send_arr_clean();
            Send_arr_add_string(f_name + ";");
            Send_arr_add_string(f_len.ToString() + ";");
            Send_arr_add_string(crc.ToString() + ";");
            res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_Begin, Send_arr, Send_arr_n, 2000, 7000);
            if (res != 0)
            {
                TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                return;
            }

            /* 发送第1+包，数据包 */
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

                res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_data, Send_arr, Send_arr_n, 600, 2000);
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

                res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_data, Send_arr, Send_arr_n, 600, 2000);
                if (res != 0)
                {
                    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                    return;
                }
            }

            /* 发送 last 1 包，结束包 */
            Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_End, Send_arr, 0);
            //res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_End, Send_arr, 0, 100);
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



        private void Text_script_TextChanged(object sender, EventArgs e)
        {
            // 程序长度
            tSS_Label_byte.Text = Text_script.Text.Length.ToString();
        }

        private void button_运行_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "Picoc_run\r";

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_停止运行_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "reset\r";

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }


        private void Text_script_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F7)
            {
                button_下载_Click(null, null);
            }

            if (e.KeyCode == Keys.F8)
            {
                button_运行_Click(null, null);
            }

            if (e.KeyCode == Keys.F9)
            {
                bt_停止运行_Click(null, null);
            }
        }

        /***************************************************************************************
         * 
         ***************************************************************************************/
        private void insert_Select_prog()
        {
            if (treeView1.SelectedNode == null) return;
            if (treeView1.SelectedNode.Name.IndexOf("标题") >= 0) return;

            string p;
            p = treeView1.SelectedNode.Text + "\r\n";

            /* 大括号换行 */
            p = p.Replace("{", "\r\n{");
            p = p.Replace("}", "\r\n\r\n}");

            Text_script_add(p, 0);
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            //insert_Select_prog();
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //insert_Select_prog();
        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            insert_Select_prog();
        }

        private void treeView1_MouseMove(object sender, MouseEventArgs e)
        {
            treeView1.Width = 600;
            Text_script.Left = 606;
        }

        private void treeView1_MouseLeave(object sender, EventArgs e)
        {
            treeView1.Width = 300;
            Text_script.Left = 306;
        }

        private void toolStrip_Bt_下载_Click(object sender, EventArgs e)
        {
            button_下载_Click(null, null);
        }

        private void toolStrip_Bt_运行_Click(object sender, EventArgs e)
        {
            button_运行_Click(null, null);
        }

        private void toolStrip_Bt_停止_Click(object sender, EventArgs e)
        {
            bt_停止运行_Click(null, null);
        }

        private void toolStripBt_Save_Click(object sender, EventArgs e)
        {

        }

        private void Form_Prog_c_lang_ResizeEnd(object sender, EventArgs e)
        {

        }

        private void comboBox_map_Click(object sender, EventArgs e)
        {


        }

        private void comboBox_map_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 假设 sender 是 ComboBox 类型
            var combo = sender as ComboBox;
            if (combo == null) return;

            switch (combo.SelectedIndex)
            {
                case 0: break;
                case 1: combo.BackColor = Color.Yellow; break;
                case 2: combo.BackColor = Color.Lime; break;
                case 3: combo.BackColor = Color.Red; break;
                case 4: combo.BackColor = Color.Pink; break;
                case 5: combo.BackColor = Color.Green; break;
                default: combo.BackColor = SystemColors.Window; break;
            }
        }

        private void bt_插入地图_Click(object sender, EventArgs e)
        {
            string p = "OID_map_set(";

            p += comboBox00.SelectedIndex.ToString() + "," + comboBox10.SelectedIndex.ToString() + "," + comboBox20.SelectedIndex.ToString() + "," + comboBox30.SelectedIndex.ToString() + ", ";
            p += comboBox01.SelectedIndex.ToString() + "," + comboBox11.SelectedIndex.ToString() + "," + comboBox21.SelectedIndex.ToString() + "," + comboBox31.SelectedIndex.ToString() + ", ";
            p += comboBox02.SelectedIndex.ToString() + "," + comboBox12.SelectedIndex.ToString() + "," + comboBox22.SelectedIndex.ToString() + "," + comboBox32.SelectedIndex.ToString() + ", ";
            p += comboBox03.SelectedIndex.ToString() + "," + comboBox13.SelectedIndex.ToString() + "," + comboBox23.SelectedIndex.ToString() + "," + comboBox33.SelectedIndex.ToString();
            p += ",90);\r\n";

            Text_script_add(p, 0);
        }

    }
}
