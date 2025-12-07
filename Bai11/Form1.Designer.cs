namespace Bai11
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
            this.ptbCanvas = new System.Windows.Forms.PictureBox();
            this.btnColor = new System.Windows.Forms.Button();
            this.pnlColorPreview = new System.Windows.Forms.Panel();
            this.numWidth = new System.Windows.Forms.NumericUpDown();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.cmbShape = new System.Windows.Forms.ComboBox();
            this.Width = new System.Windows.Forms.Label();
            this.Shape = new System.Windows.Forms.Label();
            this.Brush = new System.Windows.Forms.Label();
            this.cmbBrush = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ptbCanvas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).BeginInit();
            this.SuspendLayout();
            // 
            // ptbCanvas
            // 
            this.ptbCanvas.Dock = System.Windows.Forms.DockStyle.Right;
            this.ptbCanvas.Location = new System.Drawing.Point(241, 0);
            this.ptbCanvas.Name = "ptbCanvas";
            this.ptbCanvas.Size = new System.Drawing.Size(557, 481);
            this.ptbCanvas.TabIndex = 0;
            this.ptbCanvas.TabStop = false;
            this.ptbCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.ptbCanvas_Paint);
            this.ptbCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ptbCanvas_MouseDown);
            this.ptbCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ptbCanvas_MouseMove);
            this.ptbCanvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ptbCanvas_MouseUp);
            // 
            // btnColor
            // 
            this.btnColor.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColor.Location = new System.Drawing.Point(12, 37);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(61, 45);
            this.btnColor.TabIndex = 1;
            this.btnColor.Text = "Color";
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // pnlColorPreview
            // 
            this.pnlColorPreview.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlColorPreview.Location = new System.Drawing.Point(102, 37);
            this.pnlColorPreview.Name = "pnlColorPreview";
            this.pnlColorPreview.Size = new System.Drawing.Size(55, 45);
            this.pnlColorPreview.TabIndex = 2;
            // 
            // numWidth
            // 
            this.numWidth.Location = new System.Drawing.Point(102, 128);
            this.numWidth.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numWidth.Name = "numWidth";
            this.numWidth.Size = new System.Drawing.Size(74, 22);
            this.numWidth.TabIndex = 3;
            this.numWidth.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // cmbShape
            // 
            this.cmbShape.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbShape.FormattingEnabled = true;
            this.cmbShape.Location = new System.Drawing.Point(102, 186);
            this.cmbShape.Name = "cmbShape";
            this.cmbShape.Size = new System.Drawing.Size(121, 23);
            this.cmbShape.TabIndex = 4;
            // 
            // Width
            // 
            this.Width.AutoSize = true;
            this.Width.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Width.Location = new System.Drawing.Point(13, 133);
            this.Width.Name = "Width";
            this.Width.Size = new System.Drawing.Size(42, 15);
            this.Width.TabIndex = 5;
            this.Width.Text = "Width";
            // 
            // Shape
            // 
            this.Shape.AutoSize = true;
            this.Shape.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Shape.Location = new System.Drawing.Point(13, 193);
            this.Shape.Name = "Shape";
            this.Shape.Size = new System.Drawing.Size(42, 15);
            this.Shape.TabIndex = 6;
            this.Shape.Text = "Shape";
            // 
            // Brush
            // 
            this.Brush.AutoSize = true;
            this.Brush.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Brush.Location = new System.Drawing.Point(13, 254);
            this.Brush.Name = "Brush";
            this.Brush.Size = new System.Drawing.Size(42, 15);
            this.Brush.TabIndex = 7;
            this.Brush.Text = "Brush";
            // 
            // cmbBrush
            // 
            this.cmbBrush.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBrush.FormattingEnabled = true;
            this.cmbBrush.Location = new System.Drawing.Point(102, 246);
            this.cmbBrush.Name = "cmbBrush";
            this.cmbBrush.Size = new System.Drawing.Size(121, 23);
            this.cmbBrush.TabIndex = 8;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(32, 317);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(98, 39);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Reset";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Consolas", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(32, 380);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(98, 37);
            this.btnExit.TabIndex = 10;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(798, 481);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.cmbBrush);
            this.Controls.Add(this.Brush);
            this.Controls.Add(this.Shape);
            this.Controls.Add(this.Width);
            this.Controls.Add(this.cmbShape);
            this.Controls.Add(this.numWidth);
            this.Controls.Add(this.pnlColorPreview);
            this.Controls.Add(this.btnColor);
            this.Controls.Add(this.ptbCanvas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptbCanvas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWidth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ptbCanvas;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Panel pnlColorPreview;
        private System.Windows.Forms.NumericUpDown numWidth;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.ComboBox cmbShape;
        private System.Windows.Forms.Label Width;
        private System.Windows.Forms.Label Shape;
        private System.Windows.Forms.Label Brush;
        private System.Windows.Forms.ComboBox cmbBrush;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
    }
}

