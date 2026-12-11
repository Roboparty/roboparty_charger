using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 移动机器人上位机
{
    public partial class Form_set_boot_run : Form
    {
        public Form_set_boot_run()
        {
            InitializeComponent();
        }

        string path_boot_run_ini = "./param/boot_run.ini";

        private void Form_boot_run_set_Load(object sender, EventArgs e)
        {
            string boot_run = File_read_text(path_boot_run_ini);
            if (boot_run != null)
            {
                // 工具
                if (boot_run.IndexOf("机器人工厂模式") >= 0) checkBox_机器人工厂模式.Checked = true;
                if (boot_run.IndexOf("通信协议分析")   >= 0) checkBox_通信协议分析.Checked = true;
                if (boot_run.IndexOf("PID调试助手")    >= 0) checkBox_PID调试助手.Checked = true;

                // 固件升级
                if (boot_run.IndexOf("机器人固件升级") >= 0) checkBox_机器人固件升级.Checked = true;
                if (boot_run.IndexOf("备份固件升级")   >= 0) checkBox_备份固件升级.Checked = true;
                if (boot_run.IndexOf("Bootloader升级") >= 0) checkBox_Bootloader升级.Checked = true;

                // 编程
                if (boot_run.IndexOf("C语言编程")  >= 0) checkBox_C语言编程.Checked = true;
                if (boot_run.IndexOf("OTA编程")    >= 0) checkBox_OTA编程.Checked = true;
            }
        }


        private void button_保存_Click(object sender, EventArgs e)
        {
            string my_string = "";

            // 工具
            if (checkBox_机器人工厂模式.Checked) my_string += "机器人工厂模式\r\n";

            if (checkBox_通信协议分析.Checked) my_string += "通信协议分析\r\n";
            if (checkBox_PID调试助手.Checked) my_string += "PID调试助手\r\n";

            // 固件升级
            if (checkBox_机器人固件升级.Checked) my_string += "机器人固件升级\r\n";
            if (checkBox_备份固件升级.Checked) my_string += "备份固件升级\r\n";
            if (checkBox_Bootloader升级.Checked) my_string += "Bootloader升级\r\n";

            // 编程
            if (checkBox_C语言编程.Checked) my_string += "C语言编程\r\n";
            if (checkBox_OTA编程.Checked) my_string += "OTA编程\r\n";

            File_write_text(path_boot_run_ini, my_string);

            this.Close();
        }


        private void button_取消_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        /*
         * 读写文件
         */
        private string File_read_text(string path)
        {
            string text = "";
            StreamReader file = File.OpenText(path);
            text = file.ReadToEnd();
            file.Close();

            return text;
        }

        private void File_write_text(string path, string text)
        {
            FileInfo file = new FileInfo(path);
            StreamWriter wr = file.CreateText();
            wr.Write(text);
            wr.Close();
        }
    }
}
