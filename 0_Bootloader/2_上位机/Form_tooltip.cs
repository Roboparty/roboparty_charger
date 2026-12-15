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
    public partial class Form_tooltip : Form
    {
        public Form_tooltip()
        {
            InitializeComponent();
        }

        private void Form_tooltip_Load(object sender, EventArgs e)
        {
            // 将本窗口置于右下角
            System.Drawing.Rectangle rec = Screen.GetWorkingArea(this); // 显示器分辨率
            this.Left = rec.Width - this.Width;
            this.Top = rec.Height - this.Height;

            // 显示文本
            if (Form_main.text_form_tooltip == null)
            {
                label_tooltip.Text = "这是一个提示窗口，可以在这里显示一些提示信息。";
            }
            else
            {
                label_tooltip.Text = Form_main.text_form_tooltip;
            }
        }

        private void timer_auto_close_Tick(object sender, EventArgs e)
        {
            int i;

            for (i = 0; i < 100; i++)
            {
                this.Top += 20; // 每次移动5像素
                if (this.Top > Screen.GetWorkingArea(this).Height - 40)
                {
                    this.Close();
                    return;
                }
                Thread.Sleep(1);
            }

            this.Close();
            return;
        }
    }
}
