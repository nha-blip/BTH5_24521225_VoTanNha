namespace BTH5_24521225_VoTanNha
{
    partial class Bai04
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblFont = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblColor = new System.Windows.Forms.Label();
            this.cBFont = new System.Windows.Forms.ComboBox();
            this.cBSize = new System.Windows.Forms.ComboBox();
            this.checkBold = new System.Windows.Forms.CheckBox();
            this.checkItalic = new System.Windows.Forms.CheckBox();
            this.checkUnderline = new System.Windows.Forms.CheckBox();
            this.btnColor = new System.Windows.Forms.Button();
            this.gbAlighn = new System.Windows.Forms.GroupBox();
            this.rBtnRight = new System.Windows.Forms.RadioButton();
            this.rBtnLeft = new System.Windows.Forms.RadioButton();
            this.rBtnCenter = new System.Windows.Forms.RadioButton();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.gbAlighn.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFont
            // 
            this.lblFont.AutoSize = true;
            this.lblFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFont.Location = new System.Drawing.Point(73, 55);
            this.lblFont.Name = "lblFont";
            this.lblFont.Size = new System.Drawing.Size(46, 22);
            this.lblFont.TabIndex = 0;
            this.lblFont.Text = "Font";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.Location = new System.Drawing.Point(384, 55);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(44, 22);
            this.lblSize.TabIndex = 1;
            this.lblSize.Text = "Size";
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColor.Location = new System.Drawing.Point(384, 96);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(53, 22);
            this.lblColor.TabIndex = 2;
            this.lblColor.Text = "Color";
            // 
            // cBFont
            // 
            this.cBFont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBFont.FormattingEnabled = true;
            this.cBFont.Location = new System.Drawing.Point(125, 53);
            this.cBFont.Name = "cBFont";
            this.cBFont.Size = new System.Drawing.Size(121, 24);
            this.cBFont.TabIndex = 3;
            this.cBFont.SelectedIndexChanged += new System.EventHandler(this.cBFont_SelectedIndexChanged);
            // 
            // cBSize
            // 
            this.cBSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBSize.FormattingEnabled = true;
            this.cBSize.Items.AddRange(new object[] {
            "8",
            "9",
            "10",
            "11",
            "12",
            "14",
            "16",
            "18",
            "20",
            "22",
            "24",
            "26",
            "28",
            "36",
            "48",
            "72"});
            this.cBSize.Location = new System.Drawing.Point(434, 53);
            this.cBSize.Name = "cBSize";
            this.cBSize.Size = new System.Drawing.Size(121, 24);
            this.cBSize.TabIndex = 4;
            this.cBSize.SelectedIndexChanged += new System.EventHandler(this.cBSize_SelectedIndexChanged);
            // 
            // checkBold
            // 
            this.checkBold.AutoSize = true;
            this.checkBold.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBold.Location = new System.Drawing.Point(77, 92);
            this.checkBold.Name = "checkBold";
            this.checkBold.Size = new System.Drawing.Size(45, 26);
            this.checkBold.TabIndex = 5;
            this.checkBold.Text = "B";
            this.checkBold.UseVisualStyleBackColor = true;
            this.checkBold.CheckedChanged += new System.EventHandler(this.checkBold_CheckedChanged);
            // 
            // checkItalic
            // 
            this.checkItalic.AutoSize = true;
            this.checkItalic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkItalic.Location = new System.Drawing.Point(146, 92);
            this.checkItalic.Name = "checkItalic";
            this.checkItalic.Size = new System.Drawing.Size(36, 26);
            this.checkItalic.TabIndex = 6;
            this.checkItalic.Text = "I";
            this.checkItalic.UseVisualStyleBackColor = true;
            this.checkItalic.CheckedChanged += new System.EventHandler(this.checkItalic_CheckedChanged);
            // 
            // checkUnderline
            // 
            this.checkUnderline.AutoSize = true;
            this.checkUnderline.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkUnderline.Location = new System.Drawing.Point(201, 92);
            this.checkUnderline.Name = "checkUnderline";
            this.checkUnderline.Size = new System.Drawing.Size(45, 26);
            this.checkUnderline.TabIndex = 7;
            this.checkUnderline.Text = "&U";
            this.checkUnderline.UseVisualStyleBackColor = true;
            this.checkUnderline.CheckedChanged += new System.EventHandler(this.checkUnderline_CheckedChanged);
            // 
            // btnColor
            // 
            this.btnColor.Location = new System.Drawing.Point(469, 83);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(45, 33);
            this.btnColor.TabIndex = 8;
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // gbAlighn
            // 
            this.gbAlighn.Controls.Add(this.rBtnRight);
            this.gbAlighn.Controls.Add(this.rBtnLeft);
            this.gbAlighn.Controls.Add(this.rBtnCenter);
            this.gbAlighn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbAlighn.Location = new System.Drawing.Point(77, 161);
            this.gbAlighn.Name = "gbAlighn";
            this.gbAlighn.Size = new System.Drawing.Size(200, 124);
            this.gbAlighn.TabIndex = 9;
            this.gbAlighn.TabStop = false;
            this.gbAlighn.Text = "Allign Text";
            this.gbAlighn.Enter += new System.EventHandler(this.gbAlighn_Enter);
            // 
            // rBtnRight
            // 
            this.rBtnRight.AutoSize = true;
            this.rBtnRight.Location = new System.Drawing.Point(32, 91);
            this.rBtnRight.Name = "rBtnRight";
            this.rBtnRight.Size = new System.Drawing.Size(73, 26);
            this.rBtnRight.TabIndex = 12;
            this.rBtnRight.TabStop = true;
            this.rBtnRight.Text = "Right";
            this.rBtnRight.UseVisualStyleBackColor = true;
            this.rBtnRight.CheckedChanged += new System.EventHandler(this.rBtnRight_CheckedChanged);
            // 
            // rBtnLeft
            // 
            this.rBtnLeft.AutoSize = true;
            this.rBtnLeft.Location = new System.Drawing.Point(32, 27);
            this.rBtnLeft.Name = "rBtnLeft";
            this.rBtnLeft.Size = new System.Drawing.Size(61, 26);
            this.rBtnLeft.TabIndex = 10;
            this.rBtnLeft.TabStop = true;
            this.rBtnLeft.Text = "Left";
            this.rBtnLeft.UseVisualStyleBackColor = true;
            this.rBtnLeft.CheckedChanged += new System.EventHandler(this.rBtnLeft_CheckedChanged);
            // 
            // rBtnCenter
            // 
            this.rBtnCenter.AutoSize = true;
            this.rBtnCenter.Location = new System.Drawing.Point(32, 59);
            this.rBtnCenter.Name = "rBtnCenter";
            this.rBtnCenter.Size = new System.Drawing.Size(85, 26);
            this.rBtnCenter.TabIndex = 11;
            this.rBtnCenter.TabStop = true;
            this.rBtnCenter.Text = "Center";
            this.rBtnCenter.UseVisualStyleBackColor = true;
            this.rBtnCenter.CheckedChanged += new System.EventHandler(this.rBtnCenter_CheckedChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(388, 161);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(270, 124);
            this.textBox1.TabIndex = 10;
            // 
            // Bai04
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.gbAlighn);
            this.Controls.Add(this.btnColor);
            this.Controls.Add(this.checkUnderline);
            this.Controls.Add(this.checkItalic);
            this.Controls.Add(this.checkBold);
            this.Controls.Add(this.cBSize);
            this.Controls.Add(this.cBFont);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblFont);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Bai04";
            this.Text = "Bài 4";
            this.gbAlighn.ResumeLayout(false);
            this.gbAlighn.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFont;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.ComboBox cBFont;
        private System.Windows.Forms.ComboBox cBSize;
        private System.Windows.Forms.CheckBox checkBold;
        private System.Windows.Forms.CheckBox checkItalic;
        private System.Windows.Forms.CheckBox checkUnderline;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.GroupBox gbAlighn;
        private System.Windows.Forms.RadioButton rBtnRight;
        private System.Windows.Forms.RadioButton rBtnLeft;
        private System.Windows.Forms.RadioButton rBtnCenter;
        private System.Windows.Forms.TextBox textBox1;
    }
}

