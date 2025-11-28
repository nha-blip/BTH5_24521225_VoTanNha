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
    public partial class Bai08 : Form
    {
        private Bitmap bitmap;
        public Bai08()
        {
            InitializeComponent();    
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            DateTime now = DateTime.Now;
            Brush brush = new SolidBrush(Color.White);
            
            Graphics g = Graphics.FromImage(bitmap);
            g.Clear(Color.Black);
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TranslateTransform(pictureBox1.Width / 2, pictureBox1.Height / 2);
            g.RotateTransform(-180);
            for (int i = 0; i < 12; i++)
            {
                g.FillEllipse(brush, 200, -10, 20, 20);
                g.RotateTransform(6);
                for (int j = 0; j < 4; j++)
                {
                    
                    g.FillEllipse(brush, 205, -5, 10, 10);
                    g.RotateTransform(6);
                }
                
                    
            }
            float gioAngle = (now.Hour % 12) * 30 + now.Minute * 0.5f;
            float phutAngle = now.Minute * 6 + now.Second * 0.1f;
            float giayAngle = now.Second * 6;

            Pen penGiay = new Pen(Color.Red, 4);
            penGiay.StartCap = System.Drawing.Drawing2D.LineCap.Triangle;
            penGiay.EndCap = System.Drawing.Drawing2D.LineCap.Triangle;
            Pen penPhut = new Pen(Color.Blue, 4);
            penPhut.StartCap = System.Drawing.Drawing2D.LineCap.Triangle;
            penPhut.EndCap = System.Drawing.Drawing2D.LineCap.Triangle;
            Pen penGio = new Pen(Color.Green, 4);
            penGio.StartCap = System.Drawing.Drawing2D.LineCap.Triangle;
            penGio.EndCap = System.Drawing.Drawing2D.LineCap.Triangle;

            Point[] Phut = new Point[]
            {
                new Point(0,180),
                new Point(15,0),
                new Point(0,-30),
                new Point(-15,0),
                new Point(0,180),
            };
            Point[] Gio = new Point[]
            {
                new Point(0,150),
                new Point(30,0),
                new Point(0,-30),
                new Point(-30,0),
                new Point(0,150),
            };
            // Kim giờ
            g.RotateTransform(gioAngle);
            g.DrawLines(penGio, Gio);
            g.RotateTransform(-gioAngle);

            // Kim phút
            g.RotateTransform(phutAngle);
            g.DrawLines(penPhut,Phut);
            g.RotateTransform(-phutAngle);

            // Kim giây
            g.RotateTransform(giayAngle);
            g.DrawLine(penGiay, 0, 0, 0, 180);
            g.RotateTransform(-giayAngle);
            pictureBox1.Image = bitmap;
            g.Dispose();
        }
        private void Bai08_Load(object sender, EventArgs e)
        {
            Timer timer = new Timer();
            timer.Interval = 1000; // 1 giây
            timer.Tick += (s, ev) => pictureBox1.Invalidate();
            timer.Start();
        }

        private void Bai08_Resize(object sender, EventArgs e)
        {
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
        }

        
    }
}
