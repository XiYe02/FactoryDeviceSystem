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
using Zhaoxi.FactoryDeviceSystem.Utils;

namespace Zhaoxi.FactoryDeviceSystem.UControls
{
    public partial class CircleButton : Button
    {
        Rectangle rect;//绘制区域
        public CircleButton()
        {
            InitializeComponent();
            SetStyle(ControlStyles.Selectable, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);//忽略窗口消息，减少闪烁
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);//绘制到缓冲区，减少闪烁
            SetStyle(ControlStyles.UserPaint, true);//控件由其自身而不是操作系统绘制
            SetStyle(ControlStyles.ResizeRedraw, true);//控件调整其大小时重绘
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);//支持透明背景
            this.BackColor = Color.Transparent;
            rect = this.ClientRectangle;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            rect = this.ClientRectangle;
            this.Region = new Region(rect);
            rect.Width -= 1;
            rect.Height -= 1;
        }

        private Color bgColor = Color.Gray;
        /// <summary>
        /// 背景色（渐变色中，颜色1）
        /// </summary>
        [DefaultValue(typeof(Color), "Gray"), Description("控件背景色")]
        public Color BgColor
        {
            get { return bgColor; }
            set
            {
                bgColor = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(Color), "Transparent"), Description("控件背景颜色2")]
        private Color bgColor2 = Color.Transparent;
        public Color BgColor2
        {
            get { return bgColor2; }
            set
            {
                bgColor2 = value;
                Invalidate();
            }
        }

        private int borderWidth = 0;
        [DefaultValue(typeof(int), "0"), Description("控件边框粗细")]
        public int BorderWidth
        {
            get { return borderWidth; }
            set
            {
                borderWidth = value;
                Invalidate();
            }
        }

        private Color borderColor = Color.Gray;
        [DefaultValue(typeof(Color), "Gray"), Description("控件边框颜色")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                Invalidate();
            }
        }

        private Color selectedColor = Color.Red;
        [DefaultValue(typeof(Color), "Red"), Description("选中的文字颜色")]
        public Color SelectedColor
        {
            get { return selectedColor; }
            set
            {
                selectedColor = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(int), "5"), Description("圆角弧度大小")]
        private int radius = 5;
        public int Radius
        {
            get { return radius; }
            set
            {
                radius = value;
                Invalidate();
            }
        }

        [DefaultValue(typeof(LinearGradientMode), "Vertical"), Description("渐变方式")]
        private LinearGradientMode gradientMode = LinearGradientMode.Vertical;
        public LinearGradientMode GradientMode
        {
            get { return gradientMode; }
            set
            {
                gradientMode = value;
                Invalidate();
            }
        }

        protected override bool ShowFocusCues
        {
            get
            {
                return false;
            }
        }

        bool isMouseDown = false;
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            isMouseDown = true;
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            isMouseDown = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            //绘制边框、背景、文本
            Graphics g = e.Graphics;//绘图对象           
            g.SmoothingMode = SmoothingMode.HighQuality;  //呈现质量--高质量呈现 

            //边框、填充
            Rectangle rect1;
            GraphicsPath path=new GraphicsPath();
            GraphicsPath path2= new GraphicsPath(); 
            if(radius>0)
            {
                path=PaintClass.GetRoundRectangle(rect,radius);
                if(BorderWidth>0)
                {
                    g.FillPath(new SolidBrush(borderColor), path);//填充边框圆角矩形
                    //背景矩形
                    rect1 = new Rectangle(rect.X + borderWidth, rect.Y + borderWidth, rect.Width - 2 * borderWidth, rect.Height - 2 * borderWidth);
                    path2=PaintClass.GetRoundRectangle(rect1,radius);//背景的圆角矩形
                }
                else
                {
                    path2 = path;
                    rect1 = rect;
                }
                //背景色填充
                if(bgColor2!=Color.Transparent)
                {
                    //渐变画刷
                    LinearGradientBrush bgBrush = new LinearGradientBrush(rect1, bgColor, bgColor2, gradientMode);
                    g.FillPath(bgBrush, path2);//填充背景
                }
                else
                {
                    Brush b = new SolidBrush(bgColor);
                    g.FillPath(b, path2);
                }
            }
            else
            {
                if (BorderWidth > 0)
                {
                    g.FillRectangle(new SolidBrush(borderColor), rect);//填充边框矩形
                    //背景矩形
                    rect1 = new Rectangle(rect.X + borderWidth, rect.Y + borderWidth, rect.Width - 2 * borderWidth, rect.Height - 2 * borderWidth);
                }
                else
                {
                    rect1 = rect;
                }
                //背景色填充
                if (bgColor2 != Color.Transparent)
                {
                    //渐变画刷
                    LinearGradientBrush bgBrush = new LinearGradientBrush(rect1, bgColor, bgColor2, gradientMode);
                    g.FillRectangle(bgBrush, rect1);//填充背景
                }
                else
                {
                    Brush b = new SolidBrush(bgColor);
                    g.FillRectangle(b, rect1);
                }
            }

            //绘制文本----正中央
            StringFormat format = new StringFormat();
            format.LineAlignment = StringAlignment.Center;
            format.Alignment = StringAlignment.Center;
            Rectangle rect2 = new Rectangle(2, 2, rect.Width - 4, rect.Height - 4);
            //文字颜色
            SolidBrush fontBrush = new SolidBrush(this.ForeColor);
            if (this.isMouseDown)
            {
                fontBrush = new SolidBrush(this.SelectedColor);
            }
            //绘制文字
            g.DrawString(this.Text, this.Font, fontBrush, rect2, format);
        }
    }
}
