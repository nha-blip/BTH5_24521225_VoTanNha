namespace BTH5_24521225_VoTanNha
{
    partial class Bai09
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
            this.cbPaint = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // cbPaint
            // 
            this.cbPaint.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPaint.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPaint.FormattingEnabled = true;
            this.cbPaint.Items.AddRange(new object[] {
            "Circle",
            "Square",
            "Ellipse",
            "Pie",
            "Filled Circle",
            "Filled Square",
            "Filled Ellipse",
            "Filled Pie"});
            this.cbPaint.Location = new System.Drawing.Point(40, 35);
            this.cbPaint.Name = "cbPaint";
            this.cbPaint.Size = new System.Drawing.Size(132, 30);
            this.cbPaint.TabIndex = 0;
            this.cbPaint.SelectedIndexChanged += new System.EventHandler(this.cbPaint_SelectedIndexChanged);
            // 
            // Bai09
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cbPaint);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Bai09";
            this.Text = "Bài 9";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbPaint;
    }
}