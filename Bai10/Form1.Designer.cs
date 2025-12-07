namespace Bai10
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
            this.pnlCanvas = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbDashStyle = new System.Windows.Forms.ComboBox();
            this.cmbLineJoin = new System.Windows.Forms.ComboBox();
            this.cmbDashCap = new System.Windows.Forms.ComboBox();
            this.cmbStartCap = new System.Windows.Forms.ComboBox();
            this.cmbEndCap = new System.Windows.Forms.ComboBox();
            this.numWidth = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCanvas
            // 
            this.pnlCanvas.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlCanvas.Cursor = System.Windows.Forms.Cursors.No;
            this.pnlCanvas.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCanvas.Location = new System.Drawing.Point(305, 0);
            this.pnlCanvas.Name = "pnlCanvas";
            this.pnlCanvas.Size = new System.Drawing.Size(545, 405);
            this.pnlCanvas.TabIndex = 0;
            this.pnlCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCanvas_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Dash Style";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Width";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Line Join";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 18);
            this.label4.TabIndex = 4;
            this.label4.Text = "Dash Cap";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 283);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 18);
            this.label5.TabIndex = 5;
            this.label5.Text = "Start Cap";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 349);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 18);
            this.label6.TabIndex = 6;
            this.label6.Text = "End Cap";
            // 
            // cmbDashStyle
            // 
            this.cmbDashStyle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbDashStyle.FormattingEnabled = true;
            this.cmbDashStyle.Location = new System.Drawing.Point(119, 27);
            this.cmbDashStyle.Name = "cmbDashStyle";
            this.cmbDashStyle.Size = new System.Drawing.Size(161, 24);
            this.cmbDashStyle.TabIndex = 7;
            // 
            // cmbLineJoin
            // 
            this.cmbLineJoin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbLineJoin.FormattingEnabled = true;
            this.cmbLineJoin.Location = new System.Drawing.Point(119, 148);
            this.cmbLineJoin.Name = "cmbLineJoin";
            this.cmbLineJoin.Size = new System.Drawing.Size(161, 24);
            this.cmbLineJoin.TabIndex = 8;
            // 
            // cmbDashCap
            // 
            this.cmbDashCap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbDashCap.FormattingEnabled = true;
            this.cmbDashCap.Location = new System.Drawing.Point(119, 217);
            this.cmbDashCap.Name = "cmbDashCap";
            this.cmbDashCap.Size = new System.Drawing.Size(161, 24);
            this.cmbDashCap.TabIndex = 9;
            // 
            // cmbStartCap
            // 
            this.cmbStartCap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbStartCap.FormattingEnabled = true;
            this.cmbStartCap.Location = new System.Drawing.Point(119, 288);
            this.cmbStartCap.Name = "cmbStartCap";
            this.cmbStartCap.Size = new System.Drawing.Size(161, 24);
            this.cmbStartCap.TabIndex = 10;
            // 
            // cmbEndCap
            // 
            this.cmbEndCap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbEndCap.FormattingEnabled = true;
            this.cmbEndCap.Location = new System.Drawing.Point(119, 347);
            this.cmbEndCap.Name = "cmbEndCap";
            this.cmbEndCap.Size = new System.Drawing.Size(161, 24);
            this.cmbEndCap.TabIndex = 11;
            // 
            // numWidth
            // 
            this.numWidth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.numWidth.Location = new System.Drawing.Point(119, 85);
            this.numWidth.Name = "numWidth";
            this.numWidth.Size = new System.Drawing.Size(160, 22);
            this.numWidth.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 405);
            this.Controls.Add(this.numWidth);
            this.Controls.Add(this.cmbEndCap);
            this.Controls.Add(this.cmbStartCap);
            this.Controls.Add(this.cmbDashCap);
            this.Controls.Add(this.cmbLineJoin);
            this.Controls.Add(this.cmbDashStyle);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlCanvas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlCanvas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbDashStyle;
        private System.Windows.Forms.ComboBox cmbLineJoin;
        private System.Windows.Forms.ComboBox cmbDashCap;
        private System.Windows.Forms.ComboBox cmbStartCap;
        private System.Windows.Forms.ComboBox cmbEndCap;
        private System.Windows.Forms.NumericUpDown numWidth;
    }
}

