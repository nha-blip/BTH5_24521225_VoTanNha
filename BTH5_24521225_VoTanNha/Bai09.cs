using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH5_24521225_VoTanNha
{
    public partial class Bai09 : Form
    {
        private Rectangle rect;
        private Rectangle square;
        public Bai09()
        {
            InitializeComponent();
            rect = new Rectangle(50,50,200,100);
            square = new Rectangle(50, 50, 200, 200);
        }

        private void cbPaint_SelectedIndexChanged(object sender, EventArgs e)
        {
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Random random = new Random();
            Color color= Color.FromArgb(random.Next(255),random.Next(255), random.Next(255));
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            switch (cbPaint.Text)
            {
                case "Circle":
                    g.DrawEllipse(new Pen(color), square);
                    break;
                case "Square":
                    g.DrawRectangle(new Pen(color), square);
                    break;
                case "Ellipse":
                    g.DrawEllipse(new Pen(color), rect);
                    break;
                case "Pie":
                    g.DrawPie(new Pen(color), square, 0, 100);
                    color = Color.FromArgb(random.Next(255), random.Next(255), random.Next(255));
                    g.DrawPie(new Pen(color),square, 100, 100);
                    color = Color.FromArgb(random.Next(255), random.Next(255), random.Next(255));
                    g.DrawPie(new Pen(color), square, 200, 80);
                    color = Color.FromArgb(random.Next(255), random.Next(255), random.Next(255));
                    g.DrawPie(new Pen(color), square, 280, 80);
                    break;
                case "Filled Circle":
                    g.FillEllipse(new SolidBrush(color), square);
                    break;
                case "Filled Square":
                    g.FillRectangle(new SolidBrush(color), square);
                    break;
                case "Filled Ellipse":
                    g.FillEllipse(new SolidBrush(color), rect);
                    break;
                case "Filled Pie":
                    g.FillPie(new SolidBrush(color), square,0,100);
                    color = Color.FromArgb(random.Next(255), random.Next(255), random.Next(255));
                    g.FillPie(new SolidBrush(color), square, 100, 100);
                    color = Color.FromArgb(random.Next(255), random.Next(255), random.Next(255));
                    g.FillPie(new SolidBrush(color), square, 200, 80);
                    color = Color.FromArgb(random.Next(255), random.Next(255), random.Next(255));
                    g.FillPie(new SolidBrush(color), square, 280, 80);
                    break;

            }
        }
    }
}
