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
    public partial class Bai06 : Form
    {
        public Bai06()
        {
            InitializeComponent();
            InstalledFontCollection install = new InstalledFontCollection();
            int count = 0;
            foreach(FontFamily f in install.Families)
            {
                lVFont.Items.Add(f.Name);
                lVFont.Items[count].Font = new Font(f, 13f);
                count++;

            }
        }
    }
}
