namespace BTH5_24521225_VoTanNha
{
    partial class Bai10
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
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.cBEndCap = new System.Windows.Forms.ComboBox();
            this.cBStartCap = new System.Windows.Forms.ComboBox();
            this.cBDashCap = new System.Windows.Forms.ComboBox();
            this.cBLineJoin = new System.Windows.Forms.ComboBox();
            this.lblEndCap = new System.Windows.Forms.Label();
            this.cbWidth = new System.Windows.Forms.ComboBox();
            this.lblDashStyle = new System.Windows.Forms.Label();
            this.cBDashStyle = new System.Windows.Forms.ComboBox();
            this.lblStartCap = new System.Windows.Forms.Label();
            this.lblWitdh = new System.Windows.Forms.Label();
            this.lblDashCap = new System.Windows.Forms.Label();
            this.lblLinejoin = new System.Windows.Forms.Label();
            this.tblMain.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblMain
            // 
            this.tblMain.ColumnCount = 2;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.25F));
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.75F));
            this.tblMain.Controls.Add(this.pnlRight, 1, 0);
            this.tblMain.Controls.Add(this.pnlLeft, 0, 0);
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Location = new System.Drawing.Point(0, 0);
            this.tblMain.Name = "tblMain";
            this.tblMain.RowCount = 1;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblMain.Size = new System.Drawing.Size(1114, 450);
            this.tblMain.TabIndex = 0;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(406, 3);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(705, 444);
            this.pnlRight.TabIndex = 0;
            this.pnlRight.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlRight_Paint);
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlLeft.Controls.Add(this.cBEndCap);
            this.pnlLeft.Controls.Add(this.cBStartCap);
            this.pnlLeft.Controls.Add(this.cBDashCap);
            this.pnlLeft.Controls.Add(this.cBLineJoin);
            this.pnlLeft.Controls.Add(this.lblEndCap);
            this.pnlLeft.Controls.Add(this.cbWidth);
            this.pnlLeft.Controls.Add(this.lblDashStyle);
            this.pnlLeft.Controls.Add(this.cBDashStyle);
            this.pnlLeft.Controls.Add(this.lblStartCap);
            this.pnlLeft.Controls.Add(this.lblWitdh);
            this.pnlLeft.Controls.Add(this.lblDashCap);
            this.pnlLeft.Controls.Add(this.lblLinejoin);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(3, 3);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(397, 444);
            this.pnlLeft.TabIndex = 1;
            // 
            // cBEndCap
            // 
            this.cBEndCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBEndCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBEndCap.FormattingEnabled = true;
            this.cBEndCap.Items.AddRange(new object[] {
            "Flat",
            "Square",
            "Round",
            "Triangle",
            "ArrowAnchor",
            "RoundAnchor",
            "SquareAnchor"});
            this.cBEndCap.Location = new System.Drawing.Point(142, 235);
            this.cBEndCap.Name = "cBEndCap";
            this.cBEndCap.Size = new System.Drawing.Size(184, 30);
            this.cBEndCap.TabIndex = 8;
            this.cBEndCap.TabStop = false;
            this.cBEndCap.SelectedIndexChanged += new System.EventHandler(this.cBEndCap_SelectedIndexChanged);
            // 
            // cBStartCap
            // 
            this.cBStartCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBStartCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBStartCap.FormattingEnabled = true;
            this.cBStartCap.Items.AddRange(new object[] {
            "Flat",
            "Square",
            "Round",
            "Triangle",
            "ArrowAnchor",
            "RoundAnchor",
            "SquareAnchor"});
            this.cBStartCap.Location = new System.Drawing.Point(142, 192);
            this.cBStartCap.Name = "cBStartCap";
            this.cBStartCap.Size = new System.Drawing.Size(184, 30);
            this.cBStartCap.TabIndex = 7;
            this.cBStartCap.TabStop = false;
            this.cBStartCap.SelectedIndexChanged += new System.EventHandler(this.cBStartCap_SelectedIndexChanged);
            // 
            // cBDashCap
            // 
            this.cBDashCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBDashCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBDashCap.FormattingEnabled = true;
            this.cBDashCap.Items.AddRange(new object[] {
            "Flat",
            "Round",
            "Triangle"});
            this.cBDashCap.Location = new System.Drawing.Point(142, 152);
            this.cBDashCap.Name = "cBDashCap";
            this.cBDashCap.Size = new System.Drawing.Size(184, 30);
            this.cBDashCap.TabIndex = 6;
            this.cBDashCap.TabStop = false;
            this.cBDashCap.SelectedIndexChanged += new System.EventHandler(this.cBDashCap_SelectedIndexChanged);
            // 
            // cBLineJoin
            // 
            this.cBLineJoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBLineJoin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBLineJoin.FormattingEnabled = true;
            this.cBLineJoin.Items.AddRange(new object[] {
            "Miter",
            "Bevel",
            "Round",
            "MiterClipped"});
            this.cBLineJoin.Location = new System.Drawing.Point(142, 108);
            this.cBLineJoin.Name = "cBLineJoin";
            this.cBLineJoin.Size = new System.Drawing.Size(184, 30);
            this.cBLineJoin.TabIndex = 2;
            this.cBLineJoin.TabStop = false;
            this.cBLineJoin.SelectedIndexChanged += new System.EventHandler(this.cBLineJoin_SelectedIndexChanged);
            // 
            // lblEndCap
            // 
            this.lblEndCap.AutoSize = true;
            this.lblEndCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndCap.Location = new System.Drawing.Point(24, 243);
            this.lblEndCap.Name = "lblEndCap";
            this.lblEndCap.Size = new System.Drawing.Size(80, 22);
            this.lblEndCap.TabIndex = 5;
            this.lblEndCap.Text = "End Cap";
            // 
            // cbWidth
            // 
            this.cbWidth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbWidth.FormattingEnabled = true;
            this.cbWidth.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20"});
            this.cbWidth.Location = new System.Drawing.Point(142, 65);
            this.cbWidth.Name = "cbWidth";
            this.cbWidth.Size = new System.Drawing.Size(184, 30);
            this.cbWidth.TabIndex = 1;
            this.cbWidth.TabStop = false;
            this.cbWidth.SelectedIndexChanged += new System.EventHandler(this.cbWidth_SelectedIndexChanged);
            // 
            // lblDashStyle
            // 
            this.lblDashStyle.AutoSize = true;
            this.lblDashStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashStyle.Location = new System.Drawing.Point(22, 29);
            this.lblDashStyle.Name = "lblDashStyle";
            this.lblDashStyle.Size = new System.Drawing.Size(97, 22);
            this.lblDashStyle.TabIndex = 0;
            this.lblDashStyle.Text = "Dash Style";
            // 
            // cBDashStyle
            // 
            this.cBDashStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBDashStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBDashStyle.FormattingEnabled = true;
            this.cBDashStyle.Items.AddRange(new object[] {
            "Solid",
            "Dash",
            "Dot",
            "DashDot",
            "DashDotDot"});
            this.cBDashStyle.Location = new System.Drawing.Point(142, 21);
            this.cBDashStyle.Name = "cBDashStyle";
            this.cBDashStyle.Size = new System.Drawing.Size(184, 30);
            this.cBDashStyle.TabIndex = 0;
            this.cBDashStyle.TabStop = false;
            this.cBDashStyle.SelectedIndexChanged += new System.EventHandler(this.cBDashStyle_SelectedIndexChanged);
            // 
            // lblStartCap
            // 
            this.lblStartCap.AutoSize = true;
            this.lblStartCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartCap.Location = new System.Drawing.Point(23, 200);
            this.lblStartCap.Name = "lblStartCap";
            this.lblStartCap.Size = new System.Drawing.Size(81, 22);
            this.lblStartCap.TabIndex = 4;
            this.lblStartCap.Text = "StartCap";
            // 
            // lblWitdh
            // 
            this.lblWitdh.AutoSize = true;
            this.lblWitdh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWitdh.Location = new System.Drawing.Point(22, 73);
            this.lblWitdh.Name = "lblWitdh";
            this.lblWitdh.Size = new System.Drawing.Size(56, 22);
            this.lblWitdh.TabIndex = 1;
            this.lblWitdh.Text = "Width";
            // 
            // lblDashCap
            // 
            this.lblDashCap.AutoSize = true;
            this.lblDashCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashCap.Location = new System.Drawing.Point(22, 160);
            this.lblDashCap.Name = "lblDashCap";
            this.lblDashCap.Size = new System.Drawing.Size(90, 22);
            this.lblDashCap.TabIndex = 3;
            this.lblDashCap.Text = "Dash Cap";
            // 
            // lblLinejoin
            // 
            this.lblLinejoin.AutoSize = true;
            this.lblLinejoin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLinejoin.Location = new System.Drawing.Point(22, 116);
            this.lblLinejoin.Name = "lblLinejoin";
            this.lblLinejoin.Size = new System.Drawing.Size(82, 22);
            this.lblLinejoin.TabIndex = 2;
            this.lblLinejoin.Text = "Line Join";
            // 
            // Bai10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 450);
            this.Controls.Add(this.tblMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Bai10";
            this.Text = "Bai10";
            this.tblMain.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblEndCap;
        private System.Windows.Forms.Label lblDashStyle;
        private System.Windows.Forms.Label lblStartCap;
        private System.Windows.Forms.Label lblWitdh;
        private System.Windows.Forms.Label lblDashCap;
        private System.Windows.Forms.Label lblLinejoin;
        private System.Windows.Forms.ComboBox cBEndCap;
        private System.Windows.Forms.ComboBox cBStartCap;
        private System.Windows.Forms.ComboBox cBDashCap;
        private System.Windows.Forms.ComboBox cBLineJoin;
        private System.Windows.Forms.ComboBox cbWidth;
        private System.Windows.Forms.ComboBox cBDashStyle;
    }
}