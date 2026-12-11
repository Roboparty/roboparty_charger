using AForge.Imaging.Filters;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.MemoryMappedFiles;
using System.IO.Ports;
using System.Net.Sockets;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;
using 移动机器人上位机;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using static 移动机器人上位机.COM_B;
using static 移动机器人上位机.CRC;
using static 移动机器人上位机.Filter;
using QRCoder;
using AForge.Controls;
using ScottPlot;
using ScottPlot.Plottables;
using static 移动机器人上位机.OID_jigsaw;
using AForge.Video.DirectShow;

namespace 移动机器人上位机
{
    public partial class Form_main : Form
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "GetDoubleClickTime")]
        public extern static int GetDoubleClickTime();//重写系统API函数获取鼠标双击的有效间隔
        private DateTime dtCmbLastClick = DateTime.MinValue;//存储两次单击的时间间隔

        public static Form_main form_main = null;

        public SerialPort serialPort = null;
        Role_em My_Role = Role_em.Role_PC_USB;


        static byte[] Mmf_child_pos_arr;   // 共享内存对象，用于放置子窗口的位置

        /* 提示框内存 */
        public static Form_tooltip form_tooltip = null;
        public static string text_form_tooltip = "未定义的文本";

        public Form_main()
        {
            InitializeComponent();
            form_main = this;
        }

        /************************************************************************
         * 音乐播放
         ***********************************************************************/
        [DllImport("winmm.dll")]
        public static extern bool PlaySound(string Filename, int Mod, int Flags);
        public static int SND_SYNC = 0x0000; // play synchronously (default) / 同步
        public static int SND_ASYNC = 0x0001; // play asynchronously / 异步
        public static int SND_NODEFAULT = 0x0002; // silence (!default) if sound not found /
        public static int SND_MEMORY = 0x0004; // pszSound points to a memory file / 内存读取声音
        public static int SND_LOOP = 0x0008; // loop the sound until next sndPlaySound /
        public static int SND_NOSTOP = 0x0010; // don’t stop any currently playing sound */

        public static int SND_NOWAIT = 0x00002000; // don’t wait if the driver is busy /
        public static int SND_ALIAS = 0x00010000; // name is a registry alias /
        public static int SND_ALIAS_ID = 0x00110000; // alias is a predefined ID /
        public static int SND_FILENAME = 0x00020000; // name is file name / 文件读取声音
        public static int SND_RESOURCE = 0x00040004; // name is resource name or atom /
        public static int SND_PURGE = 0x0040; // purge non-static events for task /
        public static int SND_APPLICATION = 0x0080; // look for application specific association /
        public static int SND_SENTRY = 0x00080000; // Generate a SoundSentry event with this sound /
        public static int SND_RING = 0x00100000; // Treat this as a “ring” from a communications app - don’t duck me /
        public static int SND_SYSTEM = 0x00200000; // Treat this as a system sound */


        /************************************************************************
         * 读写文件
         ***********************************************************************/
        static public string File_read_text(string path)
        {
            string text = "";

            // 检查文件是否存在，不存在则新建
            if (!File.Exists(path))
            {
                // 确保目录存在
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                // 创建空文件
                using (File.Create(path))
                {
                }
                return "";
            }

            using (StreamReader file = File.OpenText(path))
            {
                text = file.ReadToEnd();
            }

            return text;
        }

        static public void File_write_text(string path, string text)
        {
            FileInfo file = new FileInfo(path);
            StreamWriter wr = file.CreateText();
            wr.Write(text);
            wr.Close();
        }

        static public void File_write_add_text(string path, string text)
        {
            FileInfo file = new FileInfo(path);
            StreamWriter wr = file.CreateText();
            wr.Write(text);
            wr.Close();
        }

        /************************************************************************
         * 显示日志
         * 左下角状态栏
         ************************************************************************/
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

        public static void Show_Form_tooltip(string text)
        {
            text_form_tooltip = text;
            form_tooltip = new Form_tooltip();
            form_tooltip.Show();
        }

        /************************************************************************
        * 重新封装串口发送
        ************************************************************************/
        public void my_serial_send(string data)
        {
            int i = 0;
            for (i = 0; i < 2; i++)
            {
                try
                {
                    serialPort.Write(data);//往串口写数据
                    return;
                }
                catch
                {
                    button_重启串口_Click(null, null);
                    if (i == 1)
                    {
                        ShowLog("串口发送失败");
                    }
                }
            }
        }

        public void my_serial_send(byte[] buffer, int offset, int count)
        {
            int i = 0;
            for (i = 0; i < 2; i++)
            {
                try
                {
                    serialPort.Write(buffer, offset, count);//往串口写数据
                    return;
                }
                catch
                {
                    if (i == 1)
                    {
                        ShowLog("串口发送失败");
                    }
                }
            }
        }

        /************************************************************************
         * 加载窗口
         ************************************************************************/
        private void Form1_Load(object sender, EventArgs e)
        {
            /* 共享内存对象，用于放置子窗口的位置 */
            Mmf_child_pos_init();

            /* 窗口位置 */
            System.Drawing.Rectangle rec = Screen.GetWorkingArea(this); // 显示器分辨率
            this.Left = 0;
            this.Top = rec.Height - this.Height;

            /* 通信协议初始化 */
            COM_B_init();

            /* 串口初始化 */
            serialPort_init();

            /* 右下角图片 */
            pictureBox_demo.Image = System.Drawing.Image.FromFile("./image/充电logo.ico");
            pictureBox_demo.SizeMode = PictureBoxSizeMode.StretchImage;

            /* 开机启动项 */
            string boot_run = File_read_text("./param/boot_run.ini");
            if (boot_run != null)
            {
                // 工具
                if (boot_run.IndexOf("机器人工厂模式") >= 0) 机器人工厂测试ToolStripMenuItem_Click(null, null);

                if (boot_run.IndexOf("通信协议分析") >= 0) 通信协议分析助手ToolStripMenuItem_Click(null, null);
                if (boot_run.IndexOf("PID调试助手") >= 0) 调试助手PIDPToolStripMenuItem_Click(null, null);

                // 固件升级
                if (boot_run.IndexOf("机器人固件升级") >= 0) 机器人固件升级ToolStripMenuItem_Click(null, null);
                if (boot_run.IndexOf("备份固件升级") >= 0) 机器人备份固件升级ToolStripMenuItem_Click(null, null);
                if (boot_run.IndexOf("Bootloader升级") >= 0) bootloader升级LToolStripMenuItem_Click(null, null);

                // 编程
                if (boot_run.IndexOf("C语言编程") >= 0) c语言编程CToolStripMenuItem_Click(null, null);
                if (boot_run.IndexOf("OTA编程") >= 0) 模拟OTA协议ToolStripMenuItem_Click(null, null);
            }

            init_串口插拔检测();

            ShowLog("欢迎使用");
        }

        /************************************************************************
         * 共享内存对象 初始化
         * 用于放置子窗口的位置
         * 同时也是个示例
         ************************************************************************/
        public static void Mmf_child_pos_init()
        {
            Mmf_child_pos_arr = new byte[128];
            for (int i = 0; i < 128; i++)   // 数组清零
            {
                Mmf_child_pos_arr[i] = 0;
            }
        }

        public static int Mmf_child_pos_get()
        {
            int pos = 0;

            // 从共享内存中找到空位
            int i = 0;
            for (i = 0; i < 128; i++)
            {
                if (Mmf_child_pos_arr[i] == 0)
                {
                    Mmf_child_pos_arr[i] = 1;
                    pos = i;
                    break;
                }
            }

            // 根据标记，设置窗口位置
            return pos;
        }

        public static void Mmf_child_pos_del(int Form_pos)
        {
            // 从共享内存中找到空位
            Mmf_child_pos_arr[Form_pos] = 0;
        }

        /*******************************************************************************************************
         * 串口相关
         *****************************************************************************************************/
        public void serialPort_init()   /* 串口初始化 */
        {
            serialPort = new SerialPort();

            /* 获取可用串口 */
            RegistryKey keyCom = Registry.LocalMachine.OpenSubKey("Hardware\\DeviceMap\\SerialComm");
            if (keyCom != null)
            {
                string[] sSubKeys = keyCom.GetValueNames();
                comboBox_串口号.Items.Clear();
                foreach (string sName in sSubKeys)
                {
                    string sValue = (string)keyCom.GetValue(sName);
                    comboBox_串口号.Items.Add(sValue);
                }
            }

            /* 打开上一次使用的串口 */
            string last_com = File_read_text("./param/Last_Com.ini");
            if (last_com != null)
            {
                comboBox_串口号.Text = last_com;
            }
            else
            {
                comboBox_串口号.Text = "COM1";
            }

            /* 添加波特率 */
            comboBox_波特率.Items.Add(2400);
            comboBox_波特率.Items.Add(4800);
            comboBox_波特率.Items.Add(9600);
            comboBox_波特率.Items.Add(14400);
            comboBox_波特率.Items.Add(19200);
            comboBox_波特率.Items.Add(28800);
            comboBox_波特率.Items.Add(38400);
            comboBox_波特率.Items.Add(57600);
            comboBox_波特率.Items.Add(115200);
            comboBox_波特率.Items.Add(230400);
            comboBox_波特率.Items.Add(460800);
            comboBox_波特率.Items.Add(921600);
            comboBox_波特率.Text = "115200";

            /* 使用上一次使用的波特率 */
            string Last_Baud_Rate = File_read_text("./param/Last_Baud_Rate.ini");
            if (Last_Baud_Rate != null)
            {
                comboBox_波特率.Text = Last_Baud_Rate;
            }
            else
            {
                comboBox_波特率.Text = "115200";
            }

            /* 加载发送下拉框内容 */
            StreamReader F_comboBox_tx = File.OpenText("./param/comboBox_发送下拉.txt");
            string comboBox_tx;

            while (true)
            {
                comboBox_tx = F_comboBox_tx.ReadLine();
                if (comboBox_tx == null)
                {
                    break;
                }
                else
                {
                    comboBox_发送下拉.Items.Add(comboBox_tx);
                }
            }
            F_comboBox_tx.Close();

            /* 串口初始化 */
            serialPort.DataBits = 8;
            //serialPort.ReadTimeout = 100;
            button_重启串口_Click(null, null);
            serialPort_open_sta_show();

            serialPort.DataReceived += new SerialDataReceivedEventHandler(serialPort_read_rec);
        }

        /************************************************************************
         * 用一个定时器检测串口是否断开
         ************************************************************************/
        private void timer_com_open_Tick(object sender, EventArgs e)
        {
            if (false == serialPort.IsOpen)
            {
                button_重启串口_Click(null, null);
            }

            if (serialPort_Rx_count_last != serialPort_Rx_count)
            {
                serialPort_Rx_count_last = serialPort_Rx_count;
                Invoke((new Action(() =>
                {
                    tssLabel_Rx_count.Text = serialPort_Rx_count.ToString();
                    tsslabel_ack_count.Text = Com_B_pack.ACK_count.ToString();
                })));
            }

            /* 检测串口插拔 */
            run_串口插拔检测();
        }

        /************************************************************************
         * 用一个定时器检测 串口插拔
         ************************************************************************/
        private string[] lastPorts = Array.Empty<string>();
        private void init_串口插拔检测()
        {
            lastPorts = SerialPort.GetPortNames();
            //Text_script_insert("当前串口: " + string.Join(", ", lastPorts));
        }

        private void run_串口插拔检测()
        {
            var currentPorts = SerialPort.GetPortNames();
            var added = currentPorts.Except(lastPorts).ToArray();
            var removed = lastPorts.Except(currentPorts).ToArray();

            if (added.Length > 0 || removed.Length > 0)
            {
                this.Invoke(new Action(() =>
                {
                    foreach (var port in added)
                        Text_script_insert($"Insert {port}\r\n");
                    foreach (var port in removed)
                        Text_script_insert($"Remove {port}\r\n");

                    button_扫描串口_Click(null, null);
                }));
                lastPorts = currentPorts;
            }
        }

        /************************************************************************
         * 显示串口状态
         * x  串口打开失败
         * Y))串口打开成功
         ************************************************************************/
        public void serialPort_open_sta_show()
        {
            try
            {
                serialPort.Open();     // 打开串口
                label_com_sta.Text = "Y))";
            }
            catch
            {
                label_com_sta.Text = "x";
                ShowLog("串口打开异常");
            }
            finally
            {

            }

            if (serialPort.IsOpen)
            {
                label_com_sta.Text = "Y))";
                ShowLog("串口打开成功");
            }
            else
            {
                label_com_sta.Text = "x";
                ShowLog("串口打开失败");
            }
        }


        /************************************************************************
         * 扫描串口
         ************************************************************************/
        private void label_com_sta_Click(object sender, EventArgs e)
        {
            button_扫描串口_Click(null, null);
        }

        /************************************************************************
         * 扫描串口
         ************************************************************************/
        private void button_扫描串口_Click(object sender, EventArgs e)
        {
            comboBox_串口号.Items.Clear();
            comboBox_串口号.SelectedIndex = comboBox_串口号.SelectedIndex;

            /* 获取可用串口 */
            RegistryKey keyCom = Registry.LocalMachine.OpenSubKey("Hardware\\DeviceMap\\SerialComm");
            if (keyCom != null)
            {
                string[] sSubKeys = keyCom.GetValueNames();
                comboBox_串口号.Items.Clear();
                foreach (string sName in sSubKeys)
                {
                    string sValue = (string)keyCom.GetValue(sName);
                    comboBox_串口号.Items.Add(sValue);
                }

                ShowLog("串口号已刷新");
            }

            if (serialPort.IsOpen)
            {
                label_com_sta.Text = "Y))";
            }
            else
            {
                label_com_sta.Text = "x";
            }
        }

        /************************************************************************
         * 重启串口
         ************************************************************************/
        private void button_重启串口_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort.Close();    // 关闭串口
                serialPort.PortName = comboBox_串口号.Text;
                serialPort.BaudRate = int.Parse(comboBox_波特率.Text);
                serialPort_open_sta_show();
            }
            catch
            {
                textBox_接收_add("串口操作异常\r\n");
                ShowLog("串口操作异常");
            }
        }

        /************************************************************************
         * 清空接收文本框
         ************************************************************************/
        private void button_清空接收_Click(object sender, EventArgs e)
        {
            textBox_接收.Text = "";
        }

        /************************************************************************
         * 发送文本框内容
         ************************************************************************/
        private void button_发送_Click(object sender, EventArgs e)
        {
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(textBox_发送.Text + '\r');
            Com_B_send_pack(My_Role, Role_em.Role_broadcast, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        /************************************************************************
         * 发送文本框 下拉备选项
         ************************************************************************/
        private void comboBox_发送下拉_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox_发送.Text = comboBox_发送下拉.Text;
        }

        public void textBox_接收_add(string strin)
        {
            /* 委托 添加到文本框 */
            this.Invoke(new EventHandler(delegate
            {
                textBox_接收.Text += strin;
                textBox_接收.Select(textBox_接收.TextLength, 0);//光标定位到文本最后
                textBox_接收.ScrollToCaret();//滚动到光标处
            }));
        }

        /************************************************************************
         * 串口接收
         ************************************************************************/
        Int64 serialPort_Rx_count = 0, serialPort_Rx_count_last = 0;
        private void serialPort_read_rec(object sender, SerialDataReceivedEventArgs e)
        {
            List<byte> List_rec = new List<byte>();
            List_rec.Clear();

            byte[] read_arr = new byte[serialPort.BytesToRead];//byte数组，用来接收数据
            int read_length = 0;

            Thread.Sleep(2);//超时时间

            try
            {
                while (serialPort.BytesToRead > 0)
                {
                    // 读取
                    read_length = serialPort.Read(read_arr, 0, serialPort.BytesToRead);//接收了多少字节的数据

                    serialPort_Rx_count += read_length; // 统计接收字节数

                    foreach (byte b in read_arr)
                    {
                        List_rec.Add(b);
                    }

                    //Thread.Sleep(10);//超时时间
                }
            }
            catch //(Exception se)
            {
            }

            // 重新拼接数组
            byte[] Com_B_arr = new byte[List_rec.Count];//byte数组，用来接收数据
            for (int i = 0; i < List_rec.Count; i++)
            {
                Com_B_arr[i] = List_rec[i];
            }

            if (Com_B_arr.Length > 0)
            {
                try
                {
                    // COM_B 通信协议
                    int COM_B_FLG = 0;
                    int find;
                    do
                    {
                        find = Com_B_FindPackBegin(Com_B_arr, Com_B_arr.Length);
                        if (find > -1)                               // COM_B 通信协议
                        {
                            COM_B_FLG++;

                            // 解析
                            RES_em res;
                            res = Com_B_Analyze(Com_B_arr, Com_B_arr.Length);
                            res = Com_B_Analyze_no_Role(Com_B_arr, Com_B_arr.Length);

                            // 销毁帧头
                            Com_B_arr[find + 0] = 0;
                            Com_B_arr[find + 1] = 0;
                        }
                    } while (find > -1);

                    // 转换成字符串
                    string readString = "";
                    readString += System.Text.Encoding.Default.GetString(read_arr);

                    if (COM_B_FLG > 0)
                    {

                    }
                    else
                    {
                        textBox_接收_add(readString);
                    }
                }
                catch
                {

                }
            }
        }

        /************************************************************************
         * 查找关键字，以分号结束
         * 例："A=1;"
         ************************************************************************/
        private string Search_word_vol(string strings, string word)
        {
            int head, end;
            string frame;

            head = strings.IndexOf(word); if (head < 0) return "";
            head = strings.IndexOf("=", head) + 1; if (head < 0) return "";
            end = strings.IndexOf(";", head); if (end < 0) return "";

            frame = strings.Substring(head, end - head);

            return frame;
        }

        /************************************************************************
         * 文本框中插入字符串
         ************************************************************************/
        public static void Text_script_insert(string text)
        {
            string s = Text_script.Text;        /* 备注：若 Text_script 报错，请在 Text_script 定义前加 static */
            int idx = Text_script.SelectionStart;
            s = s.Insert(idx, text);

            Text_script.Text = s;
            Text_script.SelectionStart = idx + text.Length;
            Text_script.Focus();
        }

        /*******************************************************************************************************
         * 模式 控制
         *****************************************************************************************************/
        private void bt_run_mode_Click(object sender, EventArgs e)
        {
            string p = "Pag_load(";
            p += comboBox_模式.Text;
            p += ")\r";
            Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_run_sys_Click(object sender, EventArgs e)
        {
            string p = "";
            p += comboBox_sys.Text;
            p += "\r";
            Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_set_start_up_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "set_start_up(";
            p += comboBox_set_start_up.SelectedIndex.ToString();
            p += ");\r";

            Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        private void bt_小游戏_Click(object sender, EventArgs e)
        {
            string[] arg = { "Pag_Game_Snake_eat"                ,
                            "Pag_Game_CarRace"                   ,
                            "Pag_Game_Fruit"                     ,
                            "Pag_Rmt_Piano"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            "Pag_demo"                      ,
                            };

            string p = "Pag_load(";
            p += arg[comboBox_小游戏.SelectedIndex] + ")\r";

            Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }


        private void bt_程序指令_Click(object sender, EventArgs e)
        {
            string p = "";
            p += "prog_add(";
            p += (comboBox_程序指令.SelectedIndex + 1).ToString();
            p += ");\r";
            Text_script_insert(p);

            byte[] byteArray = System.Text.Encoding.Default.GetBytes(p);
            Com_B_send_pack(My_Role, Role_em.Role_Robot, CMD_em.CMD_text, byteArray, byteArray.Length);
        }

        /*
         * 菜单栏-打开
         */
        private void 打开OToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string FileName;
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.InitialDirectory = Environment.CurrentDirectory + "\\script";
            OFD.Filter = "脚本文件(*.script)|*.script|所有文件(*.*)|*.*";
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
            }
        }

        /*
         * 菜单栏-保存
         */
        private void 保存SToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //string FileName;
            SaveFileDialog SFD = new SaveFileDialog();

            SFD.InitialDirectory = Environment.CurrentDirectory + "\\script";    // 起始路径
            SFD.Filter = "脚本文件(*.script)|*.script|所有文件(*.*)|*.*";       // 筛选文件类型
            SFD.DefaultExt = "script";                                          // 设置默认格式（可以不设）
            SFD.AddExtension = true;                                            // 自动添加扩展名
            if (SFD.ShowDialog() == DialogResult.OK)                            // 显示该对话框，返回值代表用户是否点击了确定按钮
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(SFD.FileName))
                    {
                        sw.WriteLineAsync(Text_script.Text);
                    }
                    ShowLog("保存成功");
                }
                catch
                {
                    ShowLog("保存失败");
                }
            }
        }

        /*
         * 菜单栏-关于
         */
        private void 关于AToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_About w = new Form_About();
            w.Show();
        }

        /* 菜单栏 标定 */


        private void 文本框TToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_debug_text w = new Form_debug_text();
            w.Show();
        }

        private void 折线图SToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_debug_chart w = new Form_debug_chart();
            w.Show();
        }

        private void 默认启动项设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_set_boot_run w = new Form_set_boot_run();
            w.Show();
        }

        /*
         * 程序内容改变后，状态栏显示程序长度
         */
        private void Text_script_TextChanged(object sender, EventArgs e)
        {
            // 程序长度
            tSS_Label_byte.Text = Text_script.Text.Length.ToString();
        }



        private void c语言编程CToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_Prog_c_lang w = new Form_Prog_c_lang();
            w.Show();
        }

        private void 模拟OTA协议ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_Prog_c_lang_OTA w = new Form_Prog_c_lang_OTA();
            w.Show();

        }

        Form_Factory_Pubbo wForm_Factory_Pubbo;
        private void 机器人工厂测试ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 只允许打开一个窗口
            if (wForm_Factory_Pubbo == null || wForm_Factory_Pubbo.IsDisposed)
            {
                wForm_Factory_Pubbo = new Form_Factory_Pubbo();
                wForm_Factory_Pubbo.Show();
            }
            else
            {
                wForm_Factory_Pubbo.Activate();
            }
        }

        private void 通信协议分析助手ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_COM_B_helper w = new Form_COM_B_helper();
            w.Show();
        }

        private void 汉字内码转换HToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_HZ_hex form_HZ_Hex = new Form_HZ_hex();
            form_HZ_Hex.Show();
        }

        private void 调试助手PIDPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_debug_PID w = new Form_debug_PID();
            w.Show();
        }

        private void 固件加密工具EToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_tool_固件加密 w = new Form_tool_固件加密();
            w.Show();
        }

        private void 文本加密MToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_tool_文本加密 w = new Form_tool_文本加密();
            w.Show();
        }

        private void 机器人固件升级ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_Upgrade_Robot w = new Form_Upgrade_Robot();
            w.Show();
        }

        private void 机器人备份固件升级ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_Upgrade_Robot_bk w = new Form_Upgrade_Robot_bk();
            w.Show();
        }

        private void bootloader升级LToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_Upgrade_Bootloader w = new Form_Upgrade_Bootloader();
            w.Show();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult.OK == MessageBox.Show("你确定要退出吗？", "关闭提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
            {
                this.FormClosing -= new FormClosingEventHandler(this.Form1_FormClosing); //这里是  -=

                /* 保存参数 */
                File_write_text("./param/Last_Com.ini", comboBox_串口号.Text);

                File_write_text("./param/Last_Baud_Rate.ini", comboBox_波特率.Text);

                try
                {
                    serialPort.Close();
                }
                catch
                {

                }

                System.Environment.Exit(0);     //System.Windows.Forms.Application.Exit();  //退出进程
            }
            else
            {
                e.Cancel = true;  //取消。返回窗体
            }
        }


        /* 测试功能 */
        private void pictureBox_demo_Click(object sender, EventArgs e)
        {
            Bitmap b = new Bitmap(pictureBox_demo.Image);
            b.RotateFlip(RotateFlipType.Rotate90FlipXY);//旋转90度
            pictureBox_demo.Image = b;
        }

        private void Form_main_SizeChanged(object sender, EventArgs e)
        {
            //            this.Width = 1100;
            //            this.Height = 650;
        }

        /***********************************************************************************************
         * Tab切换事件
        ***********************************************************************************************/
        TabPage TabCont_Sele_last = null;
        private void TabCont_SelectedIndexChanged(object sender, EventArgs e)
        {


            // 切换标签页时，保存上次的选中索引
            TabCont_Sele_last = TabCont.SelectedTab;
        }

    }
}
