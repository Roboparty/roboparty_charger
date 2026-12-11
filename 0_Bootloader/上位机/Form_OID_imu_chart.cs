using ScottPlot.Plottables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static 移动机器人上位机.COM_B;

namespace 移动机器人上位机
{
    public partial class Form_OID_imu_chart : Form
    {
        public Form_OID_imu_chart()
        {
            InitializeComponent();
        }

        public const int BWE_pointCount = 200;
        double[] PlotBWE_xs1 = new double[BWE_pointCount];
        double[] PlotBWE_ys1 = new double[BWE_pointCount];

        double[] PlotBWE_xs2 = new double[BWE_pointCount];
        double[] PlotBWE_ys2 = new double[BWE_pointCount];

        double[] PlotBWE_xs3 = new double[BWE_pointCount];
        double[] PlotBWE_ys3 = new double[BWE_pointCount];


        private Scatter scatter1;
        private Scatter scatter2;
        private Scatter scatter3;


        private int currentIndex = 0;

        private void Form_OID_imu_chart_Load(object sender, EventArgs e)
        {
            /* 坐标 */
            this.Left = 0;
            this.Top = 0;

            // 设置标题
            //formsPlot_BWE.Plot.Title("sim demo");

            // 设置坐标轴标签
            //formsPlot_BWE.Plot.XLabel("X");
            //formsPlot_BWE.Plot.YLabel("Y");

            // 显示图例
            formsPlot_BWE.Plot.Legend.IsVisible = true;
            formsPlot_BWE.Plot.Legend.Alignment = ScottPlot.Alignment.UpperLeft; // 右上角

            // 设置坐标轴范围
            formsPlot_BWE.Plot.Axes.SetLimits(0, BWE_pointCount, -1100, 1100);

            // 绘制曲线1
            for (int i = 0; i < BWE_pointCount; i++)
            {
                PlotBWE_xs1[i] = i;
                PlotBWE_ys1[i] = 0;
            }
            scatter1 = formsPlot_BWE.Plot.Add.Scatter(PlotBWE_xs1, PlotBWE_ys1);
            scatter1.LegendText = "Front-Back";
            scatter1.Color = ScottPlot.Color.FromHex("#FF0000"); // 红色

            // 绘制曲线2
            for (int i = 0; i < BWE_pointCount; i++)
            {
                PlotBWE_xs2[i] = i;
                PlotBWE_ys2[i] = 0;
            }
            scatter2 = formsPlot_BWE.Plot.Add.Scatter(PlotBWE_xs2, PlotBWE_ys2);
            scatter2.LegendText = "Lift-Right";
            scatter2.Color = ScottPlot.Color.FromHex("#00FF00");

            // 绘制曲线3
            for (int i = 0; i < BWE_pointCount; i++)
            {
                PlotBWE_xs3[i] = i;
                PlotBWE_ys3[i] = 0;
            }
            scatter3 = formsPlot_BWE.Plot.Add.Scatter(PlotBWE_xs3, PlotBWE_ys3);
            scatter3.LegendText = "Up-Dw";
            scatter3.Color = ScottPlot.Color.FromHex("#0000FF");


            // 刷新显示
            formsPlot_BWE.Refresh();
        }


        private void PlotBWE_add_num(double num1, double num2, double num3)
        {
            // 曲线1左移
            Array.Copy(PlotBWE_ys1, 1, PlotBWE_ys1, 0, BWE_pointCount - 1);
            PlotBWE_ys1[BWE_pointCount - 1] = num1;

            // 曲线2左移
            Array.Copy(PlotBWE_ys2, 1, PlotBWE_ys2, 0, BWE_pointCount - 1);
            PlotBWE_ys2[BWE_pointCount - 1] = num2;

            // 曲线3左移
            Array.Copy(PlotBWE_ys3, 1, PlotBWE_ys3, 0, BWE_pointCount - 1);
            PlotBWE_ys3[BWE_pointCount - 1] = num3;

            // 刷新显示
            formsPlot_BWE.Refresh();
        }

        static int OID_Pen_count_last = 0;
        private void timer_refresh_Tick(object sender, EventArgs e)
        {
#if !true
            // 生成正弦波
            double num1, num2, num3;

            num1 = Math.Sin(currentIndex * 0.01 * 2 * Math.PI);
            num2 = Math.Sin(currentIndex * 0.02 * 2 * Math.PI);
            num3 = Math.Sin(currentIndex * 0.03 * 2 * Math.PI);

            currentIndex++;

            PlotBWE_add_num(num1, num2, num3);
#endif
            if (OID_Pen_count_last != OID_Pen.count)
            {
                OID_Pen_count_last = OID_Pen.count;
                PlotBWE_add_num(OID_Pen.accel_X, OID_Pen.accel_Y, OID_Pen.accel_Z);
            }
        }


        private void numericUpDown_Range_ValueChanged(object sender, EventArgs e)
        {
            // 最大不能超过max

            // 小的不能 大于 大的
            if (numericUpDown_xMin.Value > numericUpDown_xMax.Value)
            {
                numericUpDown_xMax.Value = numericUpDown_xMin.Value + 1;
            }
            if (numericUpDown_yMin.Value > numericUpDown_yMax.Value)
            {
                numericUpDown_yMax.Value = numericUpDown_yMin.Value + 1;
            }

            int xMax = (int)numericUpDown_xMax.Value;
            int xMin = (int)numericUpDown_xMin.Value;
            int yMax = (int)numericUpDown_xMax.Value;
            int yMin = (int)numericUpDown_xMin.Value;

            formsPlot_BWE.Plot.Axes.SetLimits(xMin, xMax, yMin, yMax);
        }

        private void bt_OID_隐藏X_Click(object sender, EventArgs e)
        {
            scatter1.IsVisible = !scatter1.IsVisible;
            formsPlot_BWE.Refresh();
        }

        private void bt_OID_隐藏Y_Click(object sender, EventArgs e)
        {
            scatter2.IsVisible = !scatter2.IsVisible;
            formsPlot_BWE.Refresh();
        }

        private void bt_OID_隐藏Z_Click(object sender, EventArgs e)
        {
            scatter3.IsVisible = !scatter3.IsVisible;
            formsPlot_BWE.Refresh();
        }

    }
}
