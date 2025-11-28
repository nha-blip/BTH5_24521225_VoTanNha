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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BTH5_24521225_VoTanNha
{
    public partial class Bai10 : Form
    {
        private Pen pen;
        public Bai10()
        {
            InitializeComponent();
            pen = new Pen(Color.Red);
        }
        private DashStyle GetDashStyle()
        {
            switch (cBDashStyle.SelectedItem.ToString())
            {
                case "Dash": return DashStyle.Dash;
                case "Dot": return DashStyle.Dot;
                case "DashDot": return DashStyle.DashDot;
                case "DashDotDot": return DashStyle.DashDotDot;
                default: return DashStyle.Solid;
            }
        }

        private LineJoin GetLineJoin()
        {
            switch (cBLineJoin.SelectedItem.ToString())
            {
                case "Bevel": return LineJoin.Bevel;
                case "Round": return LineJoin.Round;
                case "MiterClipped": return LineJoin.MiterClipped;
                default: return LineJoin.Miter;
            }
        }

        private DashCap GetDashCap()
        {
            switch (cBDashCap.SelectedItem.ToString())
            {
                case "Round": return DashCap.Round;
                case "Triangle": return DashCap.Triangle;
                default: return DashCap.Flat;
            }
        }

        private LineCap GetLineCap(string s)
        {
            switch (s)
            {
                case "Square": return LineCap.Square;
                case "Round": return LineCap.Round;
                case "Triangle": return LineCap.Triangle;
                case "ArrowAnchor": return LineCap.ArrowAnchor;
                case "RoundAnchor": return LineCap.RoundAnchor;
                case "SquareAnchor": return LineCap.SquareAnchor;
                default: return LineCap.Flat;
            }
        }
        private void PnlRight_Paint(object sender, PaintEventArgs e)
        {
            if (cbWidth.SelectedItem == null ||
                 cBDashStyle.SelectedItem == null ||
                 cBDashCap.SelectedItem == null ||
                 cBLineJoin.SelectedItem == null ||
                 cBStartCap.SelectedItem == null ||
                 cBEndCap.SelectedItem == null)
                return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Pen pen = new Pen(Color.Black, int.Parse(cbWidth.SelectedItem.ToString()));

            pen.DashStyle = GetDashStyle();
            pen.LineJoin = GetLineJoin();
            pen.DashCap = GetDashCap();
            pen.StartCap = GetLineCap(cBStartCap.SelectedItem.ToString());
            pen.EndCap = GetLineCap(cBEndCap.SelectedItem.ToString());
            // Vẽ đường
            //g.DrawLine(pen, 20, 20, 100, 100);
            Point[] pts =
                        {
                            new Point(50,150),
                            new Point(150,50),
                            new Point(250,150)
                        };

            g.DrawLines(pen, pts);
        }

        private void cBDashStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlRight.Invalidate();
        }

        private void cbWidth_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlRight.Invalidate();
        }

        private void cBLineJoin_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlRight.Invalidate();
        }

        private void cBDashCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlRight.Invalidate();
        }

        private void cBStartCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlRight.Invalidate();
        }

        private void cBEndCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlRight.Invalidate();
        }
    }
}
