using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 移动机器人上位机
{
    public partial class Form_debug_text : Form
    {
        /* ========== 单元格布局常量（public 供 DebugPanel 访问）========== */
        public const int CellWidth = 150;            // 单元格固定宽度
        public const int CellHeight = 20;            // 单元格固定高度
        public const int MarginLeft = 10;            // 左边距
        public const int MarginTop = 10;             // 上边距
        public const int ColumnSpacing = 10;         // 列间距
        public const int RowSpacing = 0;             // 行间距
        public const int MaxCells = 1000;            // 最大单元格数

        public Form_debug_text()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        /* ========== 数据存储：替代原来的 TextBox 数组 ========== */
        /// <summary>单元格文本</summary>
        public static string[] cellText = new string[MaxCells];
        /// <summary>单元格背景色</summary>
        public static Color[] cellColor = new Color[MaxCells];
        /// <summary>单元格是否已初始化</summary>
        public static bool[] cellInitialized = new bool[MaxCells];
        /// <summary>已初始化单元格的最大索引（避免 OnPaint 中 O(n) 扫描）</summary>
        public static int maxInitIndex = -1;
        /// <summary>是否有任意单元格数据变更（脏标记，驱动按需重绘）</summary>
        public static volatile bool anyDirty = false;

        /// <summary>自定义绘制面板（替代原 Panel）</summary>
        public static DebugPanel debugPanel;

        /// <summary>刷新定时器——仅在有脏数据时触发重绘</summary>
        private static System.Windows.Forms.Timer refreshTimer;

        private void Form_debug_text_Load(object sender, EventArgs e)
        {
            this.Left = 0;
            this.Top = 0;

            /* 创建自定义双缓冲绘制面板 */
            debugPanel = new DebugPanel();
            debugPanel.Dock = DockStyle.Fill;
            debugPanel.BackColor = this.BackColor;
            this.Controls.Add(debugPanel);

            /* 初始化颜色数组默认值 */
            for (int i = 0; i < MaxCells; i++)
                cellColor[i] = this.BackColor;

            /* 启动刷新定时器：5 FPS（200ms），脏数据时触发重绘 */
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 200; // 5 FPS
            refreshTimer.Tick += (s, args) =>
            {
                if (anyDirty && debugPanel != null && !debugPanel.IsDisposed)
                {
                    anyDirty = false;
                    debugPanel.Invalidate();
                }
            };
            refreshTimer.Start();
        }

        /// <summary>
        /// 根据面板可用高度，计算当前每列能容纳的行数
        /// </summary>
        public static int GetRowsPerColumn(int panelHeight)
        {
            int availHeight = panelHeight - MarginTop * 2;
            return Math.Max(1, availHeight / CellHeight);
        }

        /// <summary>
        /// 设置指定编号单元格的文本和背景色——仅数据变化时才标记脏
        /// </summary>
        public static void SetTextBoxProperties(int index, Color color, string text)
        {
            if (index < 0 || index >= MaxCells) return;

            text = text ?? "";

            /* 首次初始化 */
            if (!cellInitialized[index])
            {
                cellInitialized[index] = true;
                cellText[index] = text;
                cellColor[index] = color;
                if (index > maxInitIndex)
                    maxInitIndex = index;
                anyDirty = true;
                return;
            }

            /* 与上次数据对比，无变化则跳过 */
            if (cellText[index] == text && cellColor[index] == color)
                return;

            cellText[index] = text;
            cellColor[index] = color;
            anyDirty = true;
        }

        private void Form_debug_text_SizeChanged(object sender, EventArgs e)
        {
            /* 窗口大小变化 → 面板自动触发 OnResize → Invalidate 重绘 */
            if (debugPanel != null)
                debugPanel.Invalidate();
        }
    }

    /// <summary>
    /// 自定义双缓冲绘制面板——GDI+ 直接绘制，单 HWND，极高刷新率
    /// </summary>
    public class DebugPanel : Panel
    {
        /* 简写常量引用 */
        private static int CW => Form_debug_text.CellWidth;
        private static int CH => Form_debug_text.CellHeight;
        private static int ML => Form_debug_text.MarginLeft;
        private static int MT => Form_debug_text.MarginTop;
        private static int CS => Form_debug_text.ColumnSpacing;
        private static int RS => Form_debug_text.RowSpacing;

        /* ===== 缓存的 GDI 对象（复用，避免 per-frame 分配）===== */
        private readonly Font _cellFont = new Font("Courier New", 10f);
        private readonly SolidBrush _textBrush = new SolidBrush(Color.Black);
        private readonly SolidBrush _bgBrush = new SolidBrush(Color.White);   // 复用，仅改 .Color
        private readonly Pen _borderPen = new Pen(Color.FromArgb(200, 200, 200));
        private readonly StringFormat _stringFormat = new StringFormat
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap
        };

        /* ===== 滚动区域缓存（仅变化时才更新 AutoScrollMinSize）===== */
        private int _cachedTotalWidth = -1;
        private int _cachedRowsPerCol = -1;

        public DebugPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.ResizeRedraw |
                          ControlStyles.OptimizedDoubleBuffer, true);

            /* 仅水平滚动 */
            this.AutoScroll = true;
            this.HorizontalScroll.Enabled = true;
            this.HorizontalScroll.Visible = true;
            this.VerticalScroll.Enabled = false;
            this.VerticalScroll.Visible = false;

            /* 预置初始滚动区域，避免首次 OnPaint 设置时触发二次重绘 */
            this.AutoScrollMinSize = new Size(200, 0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            /* UserPaint 模式下无需基类绘制背景，跳过 base.OnPaint 减少开销 */

            var g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.SmoothingMode = SmoothingMode.None;

            /* 一次获取，避免重复 P/Invoke */
            int clientW = this.ClientSize.Width;
            int clientH = this.ClientSize.Height;
            int rowsPerCol = Form_debug_text.GetRowsPerColumn(clientH);
            int maxIdx = Form_debug_text.maxInitIndex;

            if (maxIdx < 0) return;

            int maxCols = maxIdx / rowsPerCol + 1;

            /* 仅在布局参数变化时更新滚动区域 */
            if (_cachedRowsPerCol != rowsPerCol || _cachedTotalWidth < 0)
            {
                int totalWidth = ML + maxCols * (CW + CS);
                if (totalWidth != _cachedTotalWidth)
                {
                    _cachedTotalWidth = totalWidth;
                    this.AutoScrollMinSize = new Size(totalWidth, 0);
                }
                _cachedRowsPerCol = rowsPerCol;
            }

            int scrollX = this.HorizontalScroll.Value;

            int visibleStartCol = Math.Max(0, (scrollX - ML) / (CW + CS));
            int visibleEndCol = Math.Min(maxCols - 1,
                (scrollX + clientW - ML) / (CW + CS) + 1);

            var font = _cellFont; // Courier New 等宽字体

            for (int col = visibleStartCol; col <= visibleEndCol; col++)
            {
                int colBaseX = ML + col * (CW + CS) - scrollX;

                for (int row = 0; row < rowsPerCol; row++)
                {
                    int index = col * rowsPerCol + row;
                    if (index > maxIdx || !Form_debug_text.cellInitialized[index])
                        continue;

                    int x = colBaseX;
                    int y = MT + row * (CH + RS);
                    var rect = new Rectangle(x, y, CW, CH);

                    /* 背景——复用画刷，只改颜色 */
                    _bgBrush.Color = Form_debug_text.cellColor[index];
                    g.FillRectangle(_bgBrush, rect);

                    /* 文本 */
                    string txt = Form_debug_text.cellText[index];
                    if (!string.IsNullOrEmpty(txt))
                    {
                        _textBrush.Color = Color.Black;
                        g.DrawString(txt, font, _textBrush,
                            new Rectangle(x + 3, y, CW - 6, CH), _stringFormat);
                    }

                    /* 边框 */
                    g.DrawRectangle(_borderPen, rect);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            /* 使缓存失效，下次 OnPaint 重算滚动区域 */
            _cachedRowsPerCol = -1;
            _cachedTotalWidth = -1;
            base.OnResize(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cellFont?.Dispose();
                _textBrush?.Dispose();
                _bgBrush?.Dispose();
                _borderPen?.Dispose();
                _stringFormat?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
