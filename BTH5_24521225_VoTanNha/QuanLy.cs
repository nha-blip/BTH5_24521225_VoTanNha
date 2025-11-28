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
    public partial class QuanLy : Form
    {
        public QuanLy()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            switch (cBChoose.Text)
            {
                case "Bai04":
                    Bai04 bai4 = new Bai04();
                    bai4.Show();
                    break;
                case "Bai06":
                    Bai06 bai6 = new Bai06();
                    bai6.Show();
                    break;
                case "Bai08":
                    Bai08 bai8 = new Bai08();
                    bai8.Show();
                    break;
                case "Bai09":
                    Bai09 bai9 = new Bai09();
                    bai9.Show();
                    break;
                case "Bai10":
                    Bai10 bai10 = new Bai10();
                    bai10.Show();
                    break;
                case "Bai11":
                    Bai11 bai11 = new Bai11();
                    bai11.Show();
                    break;
                default:
                    MessageBox.Show("Vui lòng chọn bài");
                    break;
            }
        }
    }
}
