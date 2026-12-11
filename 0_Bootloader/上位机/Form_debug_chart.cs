using AForge.Controls;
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
    public partial class Form_debug_chart : Form
    {
        public Form_debug_chart()
        {
            InitializeComponent();
        }

        // 1. 成员变量
        private const int MaxPointCount = 500;
        private const int RefreshBatchSize = 5;             // 每累积N次添加后才刷新一次图表
        private static readonly object _lockObj = new();            // 线程安全锁
        private static Dictionary<int, List<double>> lineDataDict = new();
        private static Dictionary<int, ScottPlot.Plottables.Scatter> linePlotDict = new();
        private static Dictionary<int, double[]> _yArrays = new();  // 自维护Y数组引用（兼容各版本ScottPlot）
        private static int _pendingAddCount = 0;                    // 累积未刷新的添加次数

        // ScottPlot 5 跨版本兼容的10色调色板（避免依赖 Palette.Category10）
        private static readonly ScottPlot.Color[] _palette = new[]
        {
            new ScottPlot.Color(0x1F, 0x77, 0xB4),
            new ScottPlot.Color(0xFF, 0x7F, 0x0E),
            new ScottPlot.Color(0x2C, 0xA0, 0x2C),
            new ScottPlot.Color(0xD6, 0x27, 0x28),
            new ScottPlot.Color(0x94, 0x67, 0xBD),
            new ScottPlot.Color(0x8C, 0x56, 0x4B),
            new ScottPlot.Color(0xE3, 0x77, 0xC2),
            new ScottPlot.Color(0x7F, 0x7F, 0x7F),
            new ScottPlot.Color(0xBC, 0xBD, 0x22),
            new ScottPlot.Color(0x17, 0xBE, 0xCF),
        };

        /*
         * 2. 添加数据点方法（高频调用优化版）
         * index: 线条编号, num: 新数据值
         * 自动初始化线条，线程安全，批量刷新减少UI重绘开销
         * 容忍 formsPlot_BWE 尚未初始化的情况（仅缓冲数据）
         */
        public static void Form_debug_chart_add_point(int index, double num)
        {
            bool needsFullRefresh = false;
            lock (_lockObj)
            {
                // --- 懒初始化数据容器（始终执行，不受控件状态影响）---
                if (!lineDataDict.ContainsKey(index))
                {
                    lineDataDict[index] = new List<double>();
                }

                // --- 维护数据队列 ---
                var dataList = lineDataDict[index];
                dataList.Add(num);
                if (dataList.Count > MaxPointCount)
                    dataList.RemoveAt(0);

                // --- 若控件已就绪，初始化/更新曲线 ---
                if (formsPlot_BWE != null)  // 若此处报错，请添加 static 到声明
                {
                    // 懒初始化 Scatter（控件就绪后才创建）
                    if (!linePlotDict.ContainsKey(index))
                    {
                        double[] xs = Enumerable.Range(0, MaxPointCount)
                                                .Select(i => (double)i)
                                                .ToArray();
                        double[] ys = new double[MaxPointCount];
                        // 用已有数据回填 Y 数组
                        int start = Math.Max(0, dataList.Count - MaxPointCount);
                        for (int i = 0; i < dataList.Count && i < MaxPointCount; i++)
                            ys[i] = dataList[start + i];

                        _yArrays[index] = ys;
                        var scatter = formsPlot_BWE.Plot.Add.Scatter(xs, ys);
                        scatter.LegendText = $"Line{index}";
                        scatter.Color = _palette[index % _palette.Length];
                        linePlotDict[index] = scatter;
                    }
                    else
                    {
                        // 增量更新Y数组
                        var ysArr = _yArrays[index];
                        int count = dataList.Count;
                        if (count < MaxPointCount)
                        {
                            ysArr[count - 1] = num;
                        }
                        else
                        {
                            Array.Copy(ysArr, 1, ysArr, 0, MaxPointCount - 1);
                            ysArr[MaxPointCount - 1] = num;
                        }
                    }

                    // --- 节流刷新 ---
                    _pendingAddCount++;
                    if (_pendingAddCount >= RefreshBatchSize)
                    {
                        _pendingAddCount = 0;
                        needsFullRefresh = true;
                    }
                }
            }

            // 在锁外执行刷新，避免死锁
            if (needsFullRefresh)
            {
                if (formsPlot_BWE.InvokeRequired)
                    formsPlot_BWE.BeginInvoke(() => formsPlot_BWE.Refresh());
                else
                    formsPlot_BWE.Refresh();
            }
        }

        /// <summary>
        /// 强制立即刷新图表（供外部定时器或手动调用）
        /// </summary>
        public void ForceRefreshChart()
        {
            if (formsPlot_BWE == null) return;
            lock (_lockObj)
            {
                _pendingAddCount = 0;
            }
            if (formsPlot_BWE.InvokeRequired)
                formsPlot_BWE.BeginInvoke(() => formsPlot_BWE.Refresh());
            else
                formsPlot_BWE.Refresh();
        }

        // 3. 导出CSV方法（假设有一个按钮bt_export_csv）
        private void bt_export_csv_Click(object sender, EventArgs e)
        {
            if (lineDataDict.Count == 0)
            {
                MessageBox.Show("无数据可导出！");
                return;
            }

            // 计算最大长度
            int maxLen = lineDataDict.Values.Max(list => list.Count);

            // 构建CSV
            var sb = new StringBuilder();
            // 表头
            sb.AppendLine(string.Join(",", lineDataDict.Keys.Select(i => $"Line{i}")));
            // 数据
            for (int row = 0; row < maxLen; row++)
            {
                var line = new List<string>();
                foreach (var key in lineDataDict.Keys)
                {
                    var list = lineDataDict[key];
                    if (row < list.Count)
                        line.Add(list[row].ToString());
                    else
                        line.Add(""); // 补空
                }
                sb.AppendLine(string.Join(",", line));
            }

            // 保存
            using var sfd = new SaveFileDialog { Filter = "CSV文件|*.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("导出成功！");
            }
        }

        // 4. 窗体加载：初始化图表样式并启动定时刷新
        private void Form_debug_chart_Load(object sender, EventArgs e)
        {
            formsPlot_BWE.Plot.ShowLegend();
            formsPlot_BWE.Plot.Legend.Alignment = ScottPlot.Alignment.UpperLeft;
            formsPlot_BWE.Plot.Axes.AutoScale();
            formsPlot_BWE.Refresh();
            numericUpDown_Range_ValueChanged(null, null);
            timer_refresh.Start();
        }

        // 5. XY轴范围调节
        private void numericUpDown_Range_ValueChanged(object sender, EventArgs e)
        {
            double xMin = (double)numericUpDown_xMin.Value;
            double xMax = (double)numericUpDown_xMax.Value;
            double yMin = (double)numericUpDown_yMin.Value;
            double yMax = (double)numericUpDown_yMax.Value;

            if (xMin < xMax && yMin < yMax)
            {
                formsPlot_BWE.Plot.Axes.SetLimitsX(xMin, xMax);
                formsPlot_BWE.Plot.Axes.SetLimitsY(yMin, yMax);
                formsPlot_BWE.Refresh();
            }
        }

        // 6. 清空图表
        private void bt_chart_clean_Click(object sender, EventArgs e)
        {
            lock (_lockObj)
            {
                formsPlot_BWE.Plot.Clear();
                lineDataDict.Clear();
                linePlotDict.Clear();
                _yArrays.Clear();
                _pendingAddCount = 0;
            }
            formsPlot_BWE.Refresh();
        }

        // 7. 定时器：定期强制刷新图表（兜底机制）
        private void timer_refresh_Tick(object sender, EventArgs e)
        {
            ForceRefreshChart();
        }

        private void Form_debug_chart_SizeChanged(object sender, EventArgs e)
        {
            formsPlot_BWE.Width = this.Width - 124;
            formsPlot_BWE.Height = this.Height - 60;
        }
    }
}

