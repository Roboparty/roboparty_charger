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
using QRCoder;
using AForge.Controls;
using ScottPlot;
using ScottPlot.Plottables;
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


            /* 开机启动项 */
            string boot_run = File_read_text("./param/boot_run.ini");
            if (boot_run != null)
            {
                // 工具
                if (boot_run.IndexOf("通信协议分析") >= 0) 通信协议分析助手ToolStripMenuItem_Click(null, null);

                // 固件升级
                if (boot_run.IndexOf("Bootloader升级") >= 0) bootloader升级LToolStripMenuItem_Click(null, null);
            }

            init_串口插拔检测();


            /* 打开上一次使用的文件 */
            string last_string = Form_main.File_read_text("./param/Last_firmware.ini");
            if (last_string != null)
            {
                textBox_固件文件.Text = last_string;
            }
            else
            {
                textBox_固件文件.Text = "";
            }

            /* 右下角图标 */
            pictureBox_demo.Image = System.Drawing.Image.FromFile("./image/logo.ico");
            pictureBox_demo.SizeMode = PictureBoxSizeMode.StretchImage;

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
                        textBox_接收_add($"Insert {port}\r\n");
                    foreach (var port in removed)
                        textBox_接收_add($"Remove {port}\r\n");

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
                while ((content = f_script.ReadLine()) != null)
                {
                    textBox_接收_add(content.ToString() + "\r\n");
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
                        //sw.WriteLineAsync(Text_script.Text);
                    }
                    ShowLog("保存??成功??");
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

        private void 通信协议分析助手ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开窗口
            Form_COM_B_helper w = new Form_COM_B_helper();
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


        private void Thread_RobotBin_upgrade(object obj_file)
        {
            int res;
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

            int crc = CRC.CRC16_Modbus(f_data, f_len);

            TextBox_日志_add("文 件 名: " + f_name + "\r\n");
            TextBox_日志_add("文件大小: " + f_len.ToString() + " Byte = " + ((float)f_len / 1024).ToString("0.000") + " KB" + "\r\n");
            //TextBox_升级日志_add("数据包数: " + p_count.ToString() + "\r\n");
            TextBox_日志_add("CRC     : " + crc.ToString() + "\r\n");

            serialPort.Write("BOOT:1;");//往串口写数据
            Thread.Sleep(200);

            TextBox_日志_add("请复位设备后继续\r\n");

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
            Send_arr_add_string("MCU.bin" + ";");
            Send_arr_add_string(f_len.ToString() + ";");
            Send_arr_add_string(crc.ToString() + ";");
            res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_Begin, Send_arr, Send_arr_n, 2000, 10000);
            if (res != 0)
            {
                Invoke((new Action(() => { MessageBox.Show(this, "\"固件 升级失败，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); })));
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

                res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_data, Send_arr, Send_arr_n, 400, 4000);
                if (res != 0)
                {
                    Invoke((new Action(() => { MessageBox.Show(this, "\"固件 升级失败，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); })));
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
                    Invoke((new Action(() => { MessageBox.Show(this, "\"固件 升级失败，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); })));
                    TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                    bt_升级_Enabled_true();
                    return;
                }
            }

            /* 发送 last 1 包，结束包 */
            //Com_B_send_pack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_End, Send_arr, 0);
            res = Com_B_send_pack_wait_ack(Role_em.Role_PC_USB, Role_em.Role_Robot, CMD_em.CMD_Upgrade_End, Send_arr, 0, 400, 1500);
            if (res != 0)
            {
                Invoke((new Action(() => { MessageBox.Show(this, "\"固件 升级失败，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error); })));
                TextBox_日志_add("\r\n升级失败 " + res.ToString() + "\r\n");
                bt_升级_Enabled_true();
                return;
            }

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

        private void tabPage_主机调试_Click(object sender, EventArgs e)
        {

        }
    }
}
