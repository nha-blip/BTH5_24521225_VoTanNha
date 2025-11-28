namespace BTH5_24521225_VoTanNha
{
    partial class Bai11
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
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.gBBrush = new System.Windows.Forms.GroupBox();
            this.rBtnLinear = new System.Windows.Forms.RadioButton();
            this.rBtnTextture = new System.Windows.Forms.RadioButton();
            this.rBtnHatch = new System.Windows.Forms.RadioButton();
            this.rBtnSolid = new System.Windows.Forms.RadioButton();
            this.gBPen = new System.Windows.Forms.GroupBox();
            this.btnColor = new System.Windows.Forms.Button();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.gBShapes = new System.Windows.Forms.GroupBox();
            this.rBtnEllipse = new System.Windows.Forms.RadioButton();
            this.rBtnRectangle = new System.Windows.Forms.RadioButton();
            this.rBtnLine = new System.Windows.Forms.RadioButton();
            this.picMain = new System.Windows.Forms.PictureBox();
            this.tlpMain.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.gBBrush.SuspendLayout();
            this.gBPen.SuspendLayout();
            this.gBShapes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.87195F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.12805F));
            this.tlpMain.Controls.Add(this.pnlLeft, 0, 0);
            this.tlpMain.Controls.Add(this.picMain, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMain.Size = new System.Drawing.Size(1351, 673);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlLeft.Controls.Add(this.gBBrush);
            this.pnlLeft.Controls.Add(this.gBPen);
            this.pnlLeft.Controls.Add(this.gBShapes);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(3, 3);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(303, 667);
            this.pnlLeft.TabIndex = 1;
            // 
            // gBBrush
            // 
            this.gBBrush.Controls.Add(this.rBtnLinear);
            this.gBBrush.Controls.Add(this.rBtnTextture);
            this.gBBrush.Controls.Add(this.rBtnHatch);
            this.gBBrush.Controls.Add(this.rBtnSolid);
            this.gBBrush.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gBBrush.Location = new System.Drawing.Point(27, 306);
            this.gBBrush.Name = "gBBrush";
            this.gBBrush.Size = new System.Drawing.Size(250, 174);
            this.gBBrush.TabIndex = 0;
            this.gBBrush.TabStop = false;
            this.gBBrush.Text = "Brush";
            // 
            // rBtnLinear
            // 
            this.rBtnLinear.AutoSize = true;
            this.rBtnLinear.Location = new System.Drawing.Point(29, 123);
            this.rBtnLinear.Name = "rBtnLinear";
            this.rBtnLinear.Size = new System.Drawing.Size(197, 26);
            this.rBtnLinear.TabIndex = 0;
            this.rBtnLinear.TabStop = true;
            this.rBtnLinear.Text = "LinearGradientBrush";
            this.rBtnLinear.UseVisualStyleBackColor = true;
            // 
            // rBtnTextture
            // 
            this.rBtnTextture.AutoSize = true;
            this.rBtnTextture.Location = new System.Drawing.Point(29, 91);
            this.rBtnTextture.Name = "rBtnTextture";
            this.rBtnTextture.Size = new System.Drawing.Size(140, 26);
            this.rBtnTextture.TabIndex = 0;
            this.rBtnTextture.TabStop = true;
            this.rBtnTextture.Text = "TextureBrush";
            this.rBtnTextture.UseVisualStyleBackColor = true;
            // 
            // rBtnHatch
            // 
            this.rBtnHatch.AutoSize = true;
            this.rBtnHatch.Location = new System.Drawing.Point(29, 59);
            this.rBtnHatch.Name = "rBtnHatch";
            this.rBtnHatch.Size = new System.Drawing.Size(125, 26);
            this.rBtnHatch.TabIndex = 0;
            this.rBtnHatch.TabStop = true;
            this.rBtnHatch.Text = "HatchBrush";
            this.rBtnHatch.UseVisualStyleBackColor = true;
            // 
            // rBtnSolid
            // 
            this.rBtnSolid.AutoSize = true;
            this.rBtnSolid.Location = new System.Drawing.Point(29, 27);
            this.rBtnSolid.Name = "rBtnSolid";
            this.rBtnSolid.Size = new System.Drawing.Size(118, 26);
            this.rBtnSolid.TabIndex = 0;
            this.rBtnSolid.TabStop = true;
            this.rBtnSolid.Text = "SolidBrush";
            this.rBtnSolid.UseVisualStyleBackColor = true;
            // 
            // gBPen
            // 
            this.gBPen.Controls.Add(this.btnColor);
            this.gBPen.Controls.Add(this.txtWidth);
            this.gBPen.Controls.Add(this.lblWidth);
            this.gBPen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gBPen.Location = new System.Drawing.Point(27, 180);
            this.gBPen.Name = "gBPen";
            this.gBPen.Size = new System.Drawing.Size(250, 120);
            this.gBPen.TabIndex = 0;
            this.gBPen.TabStop = false;
            this.gBPen.Text = "Pen";
            // 
            // btnColor
            // 
            this.btnColor.BackColor = System.Drawing.Color.Lime;
            this.btnColor.Location = new System.Drawing.Point(51, 69);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(75, 41);
            this.btnColor.TabIndex = 0;
            this.btnColor.Text = "Color";
            this.btnColor.UseVisualStyleBackColor = false;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // txtWidth
            // 
            this.txtWidth.Location = new System.Drawing.Point(82, 35);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(100, 28);
            this.txtWidth.TabIndex = 0;
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Location = new System.Drawing.Point(6, 35);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(56, 22);
            this.lblWidth.TabIndex = 0;
            this.lblWidth.Text = "Width";
            // 
            // gBShapes
            // 
            this.gBShapes.Controls.Add(this.rBtnEllipse);
            this.gBShapes.Controls.Add(this.rBtnRectangle);
            this.gBShapes.Controls.Add(this.rBtnLine);
            this.gBShapes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gBShapes.Location = new System.Drawing.Point(27, 23);
            this.gBShapes.Name = "gBShapes";
            this.gBShapes.Size = new System.Drawing.Size(250, 151);
            this.gBShapes.TabIndex = 0;
            this.gBShapes.TabStop = false;
            this.gBShapes.Text = "Shapes";
            // 
            // rBtnEllipse
            // 
            this.rBtnEllipse.AutoSize = true;
            this.rBtnEllipse.Location = new System.Drawing.Point(29, 91);
            this.rBtnEllipse.Name = "rBtnEllipse";
            this.rBtnEllipse.Size = new System.Drawing.Size(84, 26);
            this.rBtnEllipse.TabIndex = 0;
            this.rBtnEllipse.TabStop = true;
            this.rBtnEllipse.Text = "Ellipse";
            this.rBtnEllipse.UseVisualStyleBackColor = true;
            // 
            // rBtnRectangle
            // 
            this.rBtnRectangle.AutoSize = true;
            this.rBtnRectangle.Location = new System.Drawing.Point(29, 59);
            this.rBtnRectangle.Name = "rBtnRectangle";
            this.rBtnRectangle.Size = new System.Drawing.Size(112, 26);
            this.rBtnRectangle.TabIndex = 0;
            this.rBtnRectangle.TabStop = true;
            this.rBtnRectangle.Text = "Rectangle";
            this.rBtnRectangle.UseVisualStyleBackColor = true;
            // 
            // rBtnLine
            // 
            this.rBtnLine.AutoSize = true;
            this.rBtnLine.Location = new System.Drawing.Point(29, 27);
            this.rBtnLine.Name = "rBtnLine";
            this.rBtnLine.Size = new System.Drawing.Size(65, 26);
            this.rBtnLine.TabIndex = 0;
            this.rBtnLine.TabStop = true;
            this.rBtnLine.Text = "Line";
            this.rBtnLine.UseVisualStyleBackColor = true;
            // 
            // picMain
            // 
            this.picMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMain.Location = new System.Drawing.Point(312, 3);
            this.picMain.Name = "picMain";
            this.picMain.Size = new System.Drawing.Size(1036, 667);
            this.picMain.TabIndex = 2;
            this.picMain.TabStop = false;
            this.picMain.Paint += new System.Windows.Forms.PaintEventHandler(this.picMain_Paint);
            this.picMain.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picMain_MouseDown);
            this.picMain.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picMain_MouseMove);
            this.picMain.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picMain_MouseUp);
            // 
            // Bai11
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1351, 673);
            this.Controls.Add(this.tlpMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Bai11";
            this.Text = "Bài 11";
            this.tlpMain.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.gBBrush.ResumeLayout(false);
            this.gBBrush.PerformLayout();
            this.gBPen.ResumeLayout(false);
            this.gBPen.PerformLayout();
            this.gBShapes.ResumeLayout(false);
            this.gBShapes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.GroupBox gBBrush;
        private System.Windows.Forms.GroupBox gBPen;
        private System.Windows.Forms.GroupBox gBShapes;
        private System.Windows.Forms.RadioButton rBtnEllipse;
        private System.Windows.Forms.RadioButton rBtnSolid;
        private System.Windows.Forms.RadioButton rBtnLine;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.RadioButton rBtnLinear;
        private System.Windows.Forms.RadioButton rBtnTextture;
        private System.Windows.Forms.RadioButton rBtnHatch;
        private System.Windows.Forms.RadioButton rBtnRectangle;
        private System.Windows.Forms.PictureBox picMain;
    }
}