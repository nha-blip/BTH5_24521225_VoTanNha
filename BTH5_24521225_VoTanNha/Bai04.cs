using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH5_24521225_VoTanNha
{
    public partial class Bai04 : Form
    {
        public Bai04()
        {
            InitializeComponent();
            InstalledFontCollection fontCollection = new InstalledFontCollection();
            foreach (FontFamily fontFamily in fontCollection.Families)
            {
                cBFont.Items.Add(fontFamily.Name);
            }
        }

        private void cBFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cBFont.SelectedItem != null)
            {
                textBox1.Font = new Font(cBFont.SelectedItem.ToString(),textBox1.Font.Size);
            }
        }

        private void cBSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cBSize.SelectedItem != null)
            {
                textBox1.Font = new Font(textBox1.Font.FontFamily,float.Parse(cBSize.Text));
                
            }
        }

        private void checkBold_CheckedChanged(object sender, EventArgs e)
        {
                FontStyle style = textBox1.Font.Style ^ FontStyle.Bold;
                textBox1.Font = new Font(textBox1.Font, style);
        }

        private void checkItalic_CheckedChanged(object sender, EventArgs e)
        {
                FontStyle style = textBox1.Font.Style ^ FontStyle.Italic;
                textBox1.Font = new Font(textBox1.Font, style);
        }

        private void checkUnderline_CheckedChanged(object sender, EventArgs e)
        {
                FontStyle style = textBox1.Font.Style ^ FontStyle.Underline;
                textBox1.Font = new Font(textBox1.Font, style);
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if(colorDialog.ShowDialog() == DialogResult.OK)
            {
                btnColor.BackColor = colorDialog.Color;
                textBox1.ForeColor = colorDialog.Color;
            }
        }

        private void gbAlighn_Enter(object sender, EventArgs e)
        {

        }

        private void rBtnLeft_CheckedChanged(object sender, EventArgs e)
        {
            if (rBtnLeft.Checked)
            {
                textBox1.TextAlign = HorizontalAlignment.Left;
            }
        }

        private void rBtnCenter_CheckedChanged(object sender, EventArgs e)
        {
            if (rBtnCenter.Checked)
            {
                textBox1.TextAlign = HorizontalAlignment.Center;
            }
        }

        private void rBtnRight_CheckedChanged(object sender, EventArgs e)
        {
            if (rBtnRight.Checked)
            {
                textBox1.TextAlign= HorizontalAlignment.Right;
            }
        }
    }
}
