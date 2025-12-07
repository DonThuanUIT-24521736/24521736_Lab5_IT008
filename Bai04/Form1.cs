using System;
using System.Windows.Forms;
using System.Drawing; 

namespace Bai04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Khởi tạo dữ liệu: 
        private void Form1_Load(object sender, EventArgs e)
        {
            // Nạp Font: 
            foreach(FontFamily font in FontFamily.Families)
            {
                cmbFont.Items.Add(font.Name);
            }

            cmbFont.SelectedItem = "Consolas";

            // Nạp kích thước: 
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

            foreach(int size in sizes)
            {
                cmbSize.Items.Add(size);
            }

            cmbSize.SelectedItem = 28;

            UpdateFormat();
        }

        // Hàm cập nhật Font chung: 
        private void UpdateFormat()
        {
            if (cmbFont.SelectedItem == null || cmbSize.SelectedItem == null) return; 

            string fontName = cmbFont.SelectedItem.ToString();
            float fontSize = float.Parse(cmbSize.SelectedItem.ToString());

            FontStyle style = FontStyle.Regular;

            if (chkBold.Checked) style |= FontStyle.Bold; 
            if (chkItalic.Checked) style |= FontStyle.Italic;
            if (chkUnderline.Checked) style |= FontStyle.Underline;

            lblDisplay.Font = new Font(fontName, fontSize, style); 
        }

        //=== Sự kiện thay đổi font ===
        private void chkBold_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFormat(); 
        }

        private void chkItalic_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFormat(); 
        }

        private void chkUnderline_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFormat(); 
        }
        private void cmbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFormat();
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFormat();
        }

        //=== === 

        // Xử lí canh lề: 
        private void radLeft_CheckedChanged(object sender, EventArgs e)
        {
            if (radLeft.Checked) lblDisplay.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void radCenter_CheckedChanged(object sender, EventArgs e)
        {
            if (radCenter.Checked) lblDisplay.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void radRight_CheckedChanged(object sender, EventArgs e)
        {
            if (radRight.Checked) lblDisplay.TextAlign = ContentAlignment.MiddleRight;
        }

        // chọn màu: 
        private void btnColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = btnColor.BackColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Color selectedColor = colorDialog1.Color;

                btnColor.BackColor = selectedColor;

                lblDisplay.ForeColor = selectedColor;
            }
        }

        
    }
}
