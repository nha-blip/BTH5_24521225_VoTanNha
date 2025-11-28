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

namespace BTH5_24521225_VoTanNha
{
    
    public partial class Bai11 : Form
    {   
        private Color color;
        private Pen pen;
        private Brush brush;
        private Rectangle rect;
        private Bitmap bitmap;
        private Point startPoint,curentPoint;
        private bool isDrawing=false;
        public Bai11()
        {
            InitializeComponent();
            bitmap= new Bitmap(picMain.Width,picMain.Height);
            color=btnColor.BackColor;
        }
        private Pen GetPen()
        {
            if(int.TryParse(txtWidth.Text, out int w) && color!=null)
            {
                if (w < 1)
                {
                    MessageBox.Show("Nhập sai một số dương");
                    w = 5;
                    txtWidth.Text = "5";
                }
                return new Pen(color, w);
            }
            else
            {
                MessageBox.Show("Nhập sai định dạng");
                txtWidth.Text = "5";
            }
                return new Pen(Color.Red, 5);
        }
        private Brush GetBrush()
        {
            if (rBtnSolid.Checked)
            {
                return new SolidBrush(Color.Green);
            }
            if (rBtnHatch.Checked)
            {
                return new HatchBrush(HatchStyle.Horizontal, Color.Green,Color.Blue);
            }
            if (rBtnTextture.Checked)
            {
                return new TextureBrush(Properties.Resources.anh1);
            }
            if (rBtnLinear.Checked && rect.Width>0 && rect.Height>0)
            {
                return new LinearGradientBrush(rect, Color.Red, Color.Green,LinearGradientMode.Vertical);
            }
            return new SolidBrush(Color.Red);
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if(colorDialog.ShowDialog() == DialogResult.OK)
            {
                color = colorDialog.Color;
                btnColor.BackColor = color;
            }
        }

        private void picMain_Paint(object sender, PaintEventArgs e)
        {
            if (!isDrawing) return;
            e.Graphics.DrawImage(bitmap, 0, 0);
            if (rBtnEllipse.Checked)
                e.Graphics.FillEllipse(GetBrush(), rect);

            else if (rBtnRectangle.Checked)
                e.Graphics.FillRectangle(GetBrush(), rect);

            else
                e.Graphics.DrawLine(GetPen(), startPoint, curentPoint);
        }

        private void picMain_MouseDown(object sender, MouseEventArgs e)
        {
            
            if (e.Button == MouseButtons.Left)
            {   
                isDrawing = true;
                startPoint = e.Location;
            }
        }

        private void picMain_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            int x = Math.Min(startPoint.X, e.X);
            int y = Math.Min(startPoint.Y, e.Y);
            int w = Math.Abs(e.X - startPoint.X);
            int h = Math.Abs(e.Y - startPoint.Y);
            
            rect = new Rectangle(x, y, w, h);
            curentPoint = e.Location;
            picMain.Invalidate();
        }

        private void picMain_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            isDrawing = false;

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                if (rBtnEllipse.Checked)
                    g.FillEllipse(GetBrush(), rect);
                else if (rBtnRectangle.Checked)
                    g.FillRectangle(GetBrush(), rect);
                else
                    g.DrawLine(GetPen(), startPoint, curentPoint);
            }
            picMain.Image = bitmap;
        }
    }
}
