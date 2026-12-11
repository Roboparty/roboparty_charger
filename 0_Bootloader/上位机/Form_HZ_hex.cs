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
    public partial class Form_HZ_hex : Form
    {
        public Form_HZ_hex()
        {
            InitializeComponent();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        private void richTextBox_GBK编码_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox_UTF8编码_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox_汉字输入_TextChanged(object sender, EventArgs e)
        {

        }

        private void bt_转换_Click(object sender, EventArgs e)
        {
            string inputText = richTextBox_汉字输入.Text;

            // 将输入文本转换为 GBK 编码的字节数组
            Encoding gbkEncoding = Encoding.GetEncoding("GB2312");
            byte[] gbkBytes = gbkEncoding.GetBytes(inputText);
            string gbkHexString = BitConverter.ToString(gbkBytes).Replace("-", " ");

            // 将输入文本转换为 UTF8 编码的字节数组
            byte[] utf8Bytes = Encoding.UTF8.GetBytes(inputText);
            string utf8HexString = BitConverter.ToString(utf8Bytes).Replace("-", " ");

            // 将结果显示在对应的文本框中
            richTextBox_GBK编码.Text = gbkHexString;
            richTextBox_UTF8编码.Text = utf8HexString;
        }
    }
}
