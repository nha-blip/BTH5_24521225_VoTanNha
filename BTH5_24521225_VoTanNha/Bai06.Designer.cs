namespace BTH5_24521225_VoTanNha
{
    partial class Bai06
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
            this.lVFont = new System.Windows.Forms.ListView();
            this.columnFonr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // lVFont
            // 
            this.lVFont.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnFonr});
            this.lVFont.HideSelection = false;
            this.lVFont.Location = new System.Drawing.Point(119, 42);
            this.lVFont.Name = "lVFont";
            this.lVFont.Size = new System.Drawing.Size(535, 409);
            this.lVFont.TabIndex = 0;
            this.lVFont.TabStop = false;
            this.lVFont.UseCompatibleStateImageBehavior = false;
            this.lVFont.View = System.Windows.Forms.View.SmallIcon;
            // 
            // columnFonr
            // 
            this.columnFonr.Text = "";
            this.columnFonr.Width = 500;
            // 
            // Bai06
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 495);
            this.Controls.Add(this.lVFont);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Bai06";
            this.Text = "Bài 6";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lVFont;
        private System.Windows.Forms.ColumnHeader columnFonr;
    }
}