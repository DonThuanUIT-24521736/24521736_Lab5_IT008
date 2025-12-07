namespace Bai06
{
    partial class Form1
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
            this.lstbFonts = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lstbFonts
            // 
            this.lstbFonts.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lstbFonts.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstbFonts.FormattingEnabled = true;
            this.lstbFonts.Location = new System.Drawing.Point(32, 18);
            this.lstbFonts.Name = "lstbFonts";
            this.lstbFonts.Size = new System.Drawing.Size(517, 563);
            this.lstbFonts.TabIndex = 0;
            this.lstbFonts.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstbFonts_DrawItem);
            this.lstbFonts.MeasureItem += new System.Windows.Forms.MeasureItemEventHandler(this.lstbFonts_MeasureItem);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(587, 598);
            this.Controls.Add(this.lstbFonts);
            this.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "All Font";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstbFonts;
    }
}

