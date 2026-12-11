using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 移动机器人上位机
{
    public partial class Form_tool_文本加密 : Form
    {
        public Form_tool_文本加密()
        {
            InitializeComponent();
        }




        private void 保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filePath;
            SaveFileDialog SFD = new SaveFileDialog();

            SFD.InitialDirectory = Environment.CurrentDirectory + "\\param\\AI屏激活环境";    // 起始路径
            SFD.Filter = "脚本文件(*.ini)|*.ini|所有文件(*.*)|*.*";                 // 筛选文件类型
            SFD.DefaultExt = ".ini";                                               // 设置默认格式（可以不设）
            //SFD.FileName = script_file_name;
            SFD.AddExtension = true;                                            // 自动添加扩展名
            if (SFD.ShowDialog() == DialogResult.OK)                            // 显示该对话框，返回值代表用户是否点击了确定按钮
            {

                // 原始数据
                string text;
                text = richTextBox.Text;

                // 统一换行符为\r\n
                text = text.Replace("\r\n", "\n");// 先将所有\r\n替换为\n，避免重复
                text = text.Replace("\r", "\n");// 再将所有\r替换为\n，处理Mac旧格式
                text = text.Replace("\n", "\r\n");// 最后统一替换为\r\n
                
                byte[] f_data = System.Text.Encoding.UTF8.GetBytes(text);// 转成数组

                // 加密数据
                byte[] f_data_enc = Encrypt.Whalese_EncryptData(f_data);

                // 保存加密后的文件
                filePath = SFD.FileName;
                string outPath = Path.Combine(
                    Path.GetDirectoryName(filePath),
                    Path.GetFileNameWithoutExtension(filePath) + "_enc" + Path.GetExtension(filePath)
                );

                try
                {
                    File.WriteAllBytes(outPath, f_data_enc);
                }
                catch
                {
                    ShowLog("加密文件写入失败\r\n");
                }

                ShowLog("保存成功");
            }

        }

        private void ShowLog(string str)
        {
            try
            {
                Invoke((new Action(() =>
                {
                    tSSLabel_log.Text = str;
                })));
            }
            catch
            {

            }
        }

        private void richTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
