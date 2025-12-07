using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai09
{
    public partial class Form1 : Form
    {
        // Biến lưu trữ tên hình được chọn, mặc định là "Filled Ellipse"
        private string selectedShape = "Filled Ellipse";
        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Nạp danh sách tên các hình vào ComboBox
            cmbShapes.Items.Add("Circle");
            cmbShapes.Items.Add("Square");
            cmbShapes.Items.Add("Ellipse");
            cmbShapes.Items.Add("Pie");
            cmbShapes.Items.Add("Filled Circle");
            cmbShapes.Items.Add("Filled Square");
            cmbShapes.Items.Add("Filled Ellipse");
            cmbShapes.Items.Add("Filled Pie");


            // Chọn mục mặc định để người dùng thấy ngay khi mở lên
            cmbShapes.SelectedItem = "Filled Ellipse";
        }

        // Xử lí chọn hình mới: 
        private void cmbShapes_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedShape = cmbShapes.SelectedIndex.ToString();

        }
        // Hàm vẽ : 
        private void pnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // Bật chế độ khử răng cưa (AntiAlias) để nét vẽ mịn, không bị gãy khúc
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White); // Xóa nền

            // Kiểm tra kích thước Panel hợp lệ
            if (pnlCanvas.ClientSize.Width <= 0 || pnlCanvas.ClientSize.Height <= 0) return;

            // ---  TÍNH TOÁN VÀ DỜI GỐC TỌA ĐỘ VỀ GIỮA ---
            float cx = pnlCanvas.ClientSize.Width / 2f;
            float cy = pnlCanvas.ClientSize.Height / 2f;

            // Áp dụng phép Tịnh tiến: Gốc (0,0) bây giờ nằm ở tâm Panel
            g.TranslateTransform(cx, cy);

            // Định nghĩa vùng vẽ cố định xung quanh gốc (0,0)
            // Ví dụ: Hình vuông 200x200, nằm từ -100 đến +100
            Rectangle rectCenter = new Rectangle(-100, -100, 200, 200);
            Rectangle rectEllipseCenter = new Rectangle(-125, -75, 250, 150); // Elip 250x150

            using (Pen pen = new Pen(Color.DarkBlue, 3))
            using (Brush brush = new SolidBrush(Color.Maroon))
            {
                // 2. Thực hiện phép vẽ dựa trên lựa chọn (sử dụng rectCenter)
                switch (cmbShapes.SelectedItem.ToString())
                {
                    // Các hình cơ bản (Draw)
                    case "Circle": g.DrawEllipse(pen, rectCenter); break;
                    case "Square": g.DrawRectangle(pen, rectCenter); break;
                    case "Ellipse": g.DrawEllipse(pen, rectEllipseCenter); break;
                    case "Pie": g.DrawPie(pen, rectCenter, 0, 135); break;

                    // Các hình tô màu (Fill)
                    case "Filled Circle": g.FillEllipse(brush, rectCenter); break;
                    case "Filled Square": g.FillRectangle(brush, rectCenter); break;
                    case "Filled Ellipse": g.FillEllipse(brush, rectEllipseCenter); break;
                    case "Filled Pie": g.FillPie(brush, rectCenter, 0, 135); break;
                }
            }

           
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            pnlCanvas.Invalidate();
        }
    }
}
