using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static 移动机器人上位机.COM_B;

namespace 移动机器人上位机
{
    public partial class Form_color_dist : Form
    {
        public Form_color_dist()
        {
            InitializeComponent();
        }

        struct COLOR_HSL//HSL格式颜色
        {
            public int H;       // [0,240]
            public int S;       // [0,240]
            public int L;       // [0,240]
        }

        private void Form_color_dist_Load(object sender, EventArgs e)
        {

        }

        //RGB转HSL
        private int min3v(int v1, int v2, int v3)
        {
            return ((v1) > (v2) ? ((v2) > (v3) ? (v3) : (v2)) : ((v1) > (v3) ? (v3) : (v1)));
        }
        private int max3v(int v1, int v2, int v3)
        {
            return ((v1) < (v2) ? ((v2) < (v3) ? (v3) : (v2)) : ((v1) < (v3) ? (v3) : (v1)));
        }
        private COLOR_HSL RGBtoHSL(Color Rgb)
        {
            COLOR_HSL Hsl = new COLOR_HSL();
            int h = 0, s = 0, l = 0, maxVal = 0, minVal = 0, difVal = 0;
            int r = Rgb.R;
            int g = Rgb.G;
            int b = Rgb.B;

            maxVal = max3v(r, g, b);
            minVal = min3v(r, g, b);

            difVal = maxVal - minVal;

            //计算亮度
            l = (maxVal + minVal) * 240 / 255 / 2;

            if (maxVal == minVal)//若r=g=b
            {
                h = 0;
                s = 0;
            }
            else
            {
                try
                {
                    //计算色调
                    if (maxVal == r)
                    {
                        if (g >= b)
                            h = 40 * (g - b) / (difVal);
                        else
                            h = 40 * (g - b) / (difVal) + 240;
                    }
                    else if (maxVal == g)
                        h = 40 * (b - r) / (difVal) + 80;
                    else if (maxVal == b)
                        h = 40 * (r - g) / (difVal) + 160;

                    //计算饱和度
                    if (l == 0)
                        s = 0;
                    else if (l <= 120)
                        s = (difVal) * 240 / (maxVal + minVal);
                    else
                        s = (difVal) * 240 / (480 - (maxVal + minVal));
                }
                catch //(Exception se)
                {
                    //ShowLog(se.ToString());
                }
            }

            Hsl.H = (((h > 240) ? 240 : ((h < 0) ? 0 : h)));
            Hsl.S = (((s > 240) ? 240 : ((s < 0) ? 0 : s)));
            Hsl.L = (((l > 240) ? 240 : ((l < 0) ? 0 : l)));

            return Hsl;
        }

        private void timer_refresh_Tick(object sender, EventArgs e)
        {
            COLOR_HSL HSL = new COLOR_HSL();
            HSL = RGBtoHSL(Color.FromArgb(Sta_Robot_Master.RGB_in_0, Sta_Robot_Master.RGB_in_1, Sta_Robot_Master.RGB_in_2));

            /* rgb */
            label_PR.Width   = Sta_Robot_Master.RGB_in_0;
            label_VR.Text = Sta_Robot_Master.RGB_in_0.ToString();

            label_PG.Width   = Sta_Robot_Master.RGB_in_1;
            label_VG.Text = Sta_Robot_Master.RGB_in_1.ToString();

            label_PB.Width   = Sta_Robot_Master.RGB_in_2;
            label_VB.Text = Sta_Robot_Master.RGB_in_2.ToString();

            /* hsl */
            label_PH.Width   = HSL.H;
            label_PH.BackColor = Color.FromArgb(Sta_Robot_Master.RGB_in_0, Sta_Robot_Master.RGB_in_1, Sta_Robot_Master.RGB_in_2);
            label_H.Text = HSL.H.ToString();

            label_PS.Width   = HSL.S;
            label_S.Text = HSL.S.ToString();

            label_PL.Width   = HSL.L;
            label_L.Text = HSL.L.ToString();

            /*  颜色识别 */
            Int64 color_in = Sta_Robot_Master.RGB_in_0 << 16 | Sta_Robot_Master.RGB_in_1 << 8 | Sta_Robot_Master.RGB_in_2;
            bt_color_show.Text = color_in.ToString("X6");
            bt_color_show.BackColor = Color.FromArgb(Sta_Robot_Master.RGB_in_0, Sta_Robot_Master.RGB_in_1, Sta_Robot_Master.RGB_in_2);

            /* 颜色识别结果 */
            string[] color_string = { "红色", "橙色", "黄色", "绿色", "青色", "蓝色", "紫色", "白色", "黑色" };
            Color[] Color_code = { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Cyan, Color.Blue, Color.Purple, Color.White, Color.Black };
            if ((int)Sta_Robot_Master.color_res <= 6)
            {
                bt_color_res.BackColor = Color_code[(int)Sta_Robot_Master.color_res];
                bt_color_res.Text = color_string[(int)Sta_Robot_Master.color_res];
            }
            else
            {
                bt_color_res.BackColor = this.BackColor;
                bt_color_res.Text = "未知";
            }
        }

    }
}
