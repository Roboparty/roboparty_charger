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
    public partial class Form_tool_固件加密 : Form
    {
        public Form_tool_固件加密()
        {
            InitializeComponent();
        }

        private void Form_tool_固件加密_Load(object sender, EventArgs e)
        {
            /* 打开上一次使用的文件 */
            string last_string = Form_main.File_read_text("./param/Last_firmware_lock.ini");
            if (last_string != null)
            {
                textBox_未加密固件.Text = last_string;
            }
            else
            {
                textBox_未加密固件.Text = "";
            }

            last_string = Form_main.File_read_text("./param/Last_firmware_unlock.ini");
            if (last_string != null)
            {
                textBox_已加密固件.Text = last_string;
            }
            else
            {
                textBox_已加密固件.Text = "";
            }

            /* 加密算法初始化 */
            Encrypt_init();

            /* 右下角图标 */
            pictureBox_加密.Image = Image.FromFile("./image/lock.ico");
            pictureBox_加密.SizeMode = PictureBoxSizeMode.StretchImage;

            pictureBox_解密.Image = Image.FromFile("./image/unlock.ico");
            pictureBox_解密.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        // 32字节密钥，需与加密一致
        public byte[] xorKey;

        private void Encrypt_init()
        {
            xorKey = new byte[128] {
                0xb1, 0xa2, 0x74, 0x27, 0xea, 0x17, 0xc7, 0xb2, 0x38, 0x5a, 0xef, 0xc4, 0x5d, 0x8b, 0xa4, 0x10,
                0xa0, 0x33, 0xbe, 0xcc, 0x9c, 0x58, 0xbd, 0x91, 0x2d, 0xab, 0x25, 0x09, 0xe6, 0x4b, 0xa3, 0x00,
                0x35, 0x4d, 0xba, 0xd3, 0x7c, 0x70, 0x77, 0xce, 0x3a, 0x9e, 0x9a, 0xdf, 0xd9, 0xaa, 0xdb, 0xd1,
                0x3f, 0x83, 0x01, 0x14, 0x92, 0xc5, 0x46, 0x1d, 0x63, 0xbc, 0x3c, 0xf8, 0x37, 0x61, 0x7b, 0xf9,
                0xa8, 0x4a, 0xe3, 0xf3, 0x42, 0xb7, 0xd2, 0x36, 0x68, 0x1c, 0x94, 0x69, 0x51, 0xfe, 0x1f, 0x52,
                0x1a, 0xcb, 0x6d, 0x85, 0xe9, 0x8c, 0xf2, 0x0c, 0xc6, 0xd4, 0x71, 0xd8, 0x50, 0xad, 0x39, 0xfc,
                0x6f, 0xee, 0xe0, 0xc9, 0x78, 0x03, 0x02, 0x5b, 0x40, 0xec, 0xb9, 0x23, 0x95, 0x62, 0x7a, 0xf7,
                0x76, 0x84, 0x1e, 0x15, 0x49, 0xa1, 0xf6, 0x32, 0xd5, 0x93, 0xb5, 0x96, 0xe5, 0x65, 0x4f, 0x47,
            };
        }

        /// <summary>
        /// 使用指定密钥对数据进行循环异或加密/解密
        /// </summary>
        /// <param name="data">待加密/解密的数据</param>
        /// <param name="key">密钥（字节数组）</param>
        /// <returns>加密/解密后的数据</returns>
        private byte[] EncryptData(byte[] data, byte[] key)
        {
            byte[] result = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ key[i % key.Length]);
            }
            return result;
        }

        /************************************************************************
         * 读写文件
         ***********************************************************************/
        static public string File_read_text(string path)
        {
            string text = "";
            StreamReader file = File.OpenText(path);
            text = file.ReadToEnd();
            file.Close();

            return text;
        }

        static public void File_write_text(string path, string text)
        {
            FileInfo file = new FileInfo(path);
            StreamWriter wr = file.CreateText();
            wr.Write(text);
            wr.Close();
        }

        private void TextBox_加密日志_clean()
        {
            try
            {
                Invoke((new Action(() =>
                {
                    TextBox_加密日志.Text = "";
                })));
            }
            catch
            {

            }
        }

        private void TextBox_加密日志_add(string str)
        {
            try
            {
                Invoke((new Action(() =>
                {
                    TextBox_加密日志.Text += str;
                })));
            }
            catch
            {

            }
        }

        private void bt_选择文件以加密_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.InitialDirectory = Environment.CurrentDirectory + "\\BinRobot";
            OFD.Filter = "固件(*.bin)|*.bin|所有文件(*.*)|*.*";
            OFD.FilterIndex = 1;
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                // 加载脚本到文本框
                textBox_未加密固件.Text = OFD.FileName;
                textBox_未加密固件.SelectionStart = textBox_未加密固件.Text.Length;
            }

            /* 检查文件名 */
            string FileName = textBox_未加密固件.Text.Trim();
            if (FileName == "")
            {
                TextBox_加密日志_add("请选择文件\r\n");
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
                TextBox_加密日志_add("文件载入异常\r\n");
                return;
            }

            if (len == 0)
            {
                TextBox_加密日志_add("文件大小异常\r\n");
                return;
            }

            TextBox_加密日志_clean();
            TextBox_加密日志_add("文 件 名: " + FileName.Substring(FileName.LastIndexOf("\\") + 1) + "\r\n");
            TextBox_加密日志_add("文件大小: " + len.ToString() + " Byte = " + ((float)len / 1024).ToString("0.000") + " KB" + "\r\n");
        }

        private void bt_加密_Click(object sender, EventArgs e)
        {
            progressBar_加密.Value = 0;

            string filePath = textBox_未加密固件.Text.Trim();
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                TextBox_加密日志_add("请选择有效的文件\r\n");
                return;
            }

            byte[] fileData;
            try
            {
                fileData = File.ReadAllBytes(filePath);
            }
            catch
            {
                TextBox_加密日志_add("文件读取失败\r\n");
                return;
            }

            // 加密
            fileData = EncryptData(fileData, xorKey);

            string outPath = Path.Combine(
                Path.GetDirectoryName(filePath),
                Path.GetFileNameWithoutExtension(filePath) + "_enc" + Path.GetExtension(filePath)
            );

            try
            {
                File.WriteAllBytes(outPath, fileData);
            }
            catch
            {
                TextBox_加密日志_add("加密文件写入失败\r\n");
                return;
            }

            TextBox_加密日志_add($"加密完成\r\n输出文件: {outPath}\r\n");

            progressBar_加密.Value = 100;
        }

        private void bt_解密_Click(object sender, EventArgs e)
        {
            progressBar_解密.Value = 0;

            string filePath = textBox_已加密固件.Text.Trim();
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                TextBox_解密日志_add("请选择有效的解密文件\r\n");
                return;
            }

            byte[] fileData;
            try
            {
                fileData = File.ReadAllBytes(filePath);
            }
            catch
            {
                TextBox_解密日志_add("解密文件读取失败\r\n");
                return;
            }

            // 解密
            fileData = EncryptData(fileData, xorKey);

            // 输出解密文件，去掉.enc后缀
            string outPath = Path.Combine(
                Path.GetDirectoryName(filePath),
                Path.GetFileNameWithoutExtension(filePath) + "_dec" + Path.GetExtension(filePath)
            );

            try
            {
                File.WriteAllBytes(outPath, fileData);
            }
            catch
            {
                TextBox_解密日志_add("解密文件写入失败\r\n");
                return;
            }

            TextBox_解密日志_add($"解密完成\r\n输出文件: {outPath}\r\n");
            progressBar_解密.Value = 100;
        }

        private void TextBox_解密日志_clean()
        {
            try
            {
                Invoke((new Action(() =>
                {
                    TextBox_解密日志.Text = "";
                })));
            }
            catch
            {

            }
        }

        private void TextBox_解密日志_add(string str)
        {
            try
            {
                Invoke((new Action(() =>
                {
                    TextBox_解密日志.Text += str;
                })));
            }
            catch
            {

            }
        }

        private void bt_选择文件以解密_Click(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();
            OFD.InitialDirectory = Environment.CurrentDirectory + "\\BinRobot";
            OFD.Filter = "固件(*.bin)|*.bin|所有文件(*.*)|*.*";
            OFD.FilterIndex = 1;
            if (OFD.ShowDialog() == DialogResult.OK)
            {
                // 加载脚本到文本框
                textBox_已加密固件.Text = OFD.FileName;
                textBox_已加密固件.SelectionStart = textBox_已加密固件.Text.Length;
            }

            /* 检查文件名 */
            string FileName = textBox_已加密固件.Text.Trim();
            if (FileName == "")
            {
                TextBox_解密日志_add("请选择文件\r\n");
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
                TextBox_解密日志_add("文件载入异常\r\n");
                return;
            }

            if (len == 0)
            {
                TextBox_解密日志_add("文件大小异常\r\n");
                return;
            }

            TextBox_解密日志_clean();
            TextBox_解密日志_add("文 件 名: " + FileName.Substring(FileName.LastIndexOf("\\") + 1) + "\r\n");
            TextBox_解密日志_add("文件大小: " + len.ToString() + " Byte = " + ((float)len / 1024).ToString("0.000") + " KB" + "\r\n");
        }

        private void Form_tool_固件加密_FormClosing(object sender, FormClosingEventArgs e)
        {
            /* 保存参数 */
            File_write_text("./param/Last_firmware_lock.ini", textBox_未加密固件.Text);
            File_write_text("./param/Last_firmware_unlock.ini", textBox_已加密固件.Text);
        }
    }
}
