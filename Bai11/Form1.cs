using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bai11
{
    public partial class Form1 : Form
    {
        private Bitmap _bitmapCanvas;
        //Cờ (flag) để kiểm tra xem người dùng có đang giữ chuột trái để vẽ hay không.
        private bool _isDrawing = false;

        // _startPoint: Tọa độ (X, Y) tại vị trí người dùng bắt đầu nhấn chuột xuống.
        private Point _startPoint;

        // _currentPoint: Tọa độ (X, Y) hiện tại của con trỏ chuột khi đang di chuyển.
        private Point _currentPoint;

        // _drawingColor: Màu sắc được chọn để vẽ viền (mặc định là đen).
        private Color _drawingColor = Color.Black;

        // _textureImage: Một hình ảnh nhỏ dùng để làm mẫu tô cho TextureBrush.
        private Bitmap _textureImage;


        public Form1()
        {
            InitializeComponent();
            // Nạp dữ liệu vào ComboBox Hình Dạng
            cmbShape.Items.AddRange(new string[] { "Line", "Rectangle", "Ellipse" });

            // Nạp dữ liệu vào ComboBox Kiểu Tô (Brush)
            cmbBrush.Items.AddRange(new string[] { "Solid", "Hatch", "Texture", "Gradient" });

            // Chọn giá trị mặc định ban đầu
            cmbShape.SelectedIndex = 0;
            cmbBrush.SelectedIndex = 0;

            // Tạo sẵn mẫu Texture (hình bàn cờ) để dùng sau này
            CreateSampleTexture();
        }

        // Hàm tạo ra một ảnh bitmap nhỏ (20x20) có hình bàn cờ
        private void CreateSampleTexture()
        {
            _textureImage = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(_textureImage))
            {
                g.Clear(Color.White);
                g.FillRectangle(Brushes.Gray, 0, 0, 10, 10);
                g.FillRectangle(Brushes.Gray, 10, 10, 10, 10);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (ptbCanvas.Width > 0 && ptbCanvas.Height > 0)
            {
                _bitmapCanvas = new Bitmap(ptbCanvas.Width, ptbCanvas.Height);

                using (Graphics g = Graphics.FromImage(_bitmapCanvas))
                {
                    g.Clear(Color.White);
                }
                ptbCanvas.Image = _bitmapCanvas;
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                _drawingColor = colorDialog1.Color;
                pnlColorPreview.BackColor = _drawingColor; // Hiển thị màu đã chọn
            }
        }


        // Hàm này trả về một đối tượng Brush tùy chỉnh dựa trên lựa chọn của người dùng
        private Brush CreateCustomBrush(Rectangle rect)
        {
            string type = cmbBrush.SelectedItem.ToString();

            switch (type)
            {
                case "Solid":
                    // Yêu cầu: SolidBrush với màu là Green
                    return new SolidBrush(Color.Green);

                case "Hatch":
                    // Yêu cầu: HatchBrush kiểu Horizontal, màu Blue và Green
                    return new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green);

                case "Texture":
                    // Yêu cầu: TextureBrush tô với bitmap cho trước
                    return new TextureBrush(_textureImage);

                case "Gradient":
                    // Yêu cầu: LinearGradientBrush kiểu Vertical, màu Red và Green
                    return new LinearGradientBrush(rect, Color.Red, Color.Green, LinearGradientMode.Vertical);

                default:
                    return new SolidBrush(Color.Green);
            }
        }

        private void DrawShape(Graphics g, Point p1, Point p2)
        {
            // Tính toán hình chữ nhật bao quanh
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int w = Math.Abs(p1.X - p2.X);
            int h = Math.Abs(p1.Y - p2.Y);
            Rectangle rect = new Rectangle(x, y, w, h);

            // Xử lý vẽ LINE (Dùng Pen)
            if (cmbShape.SelectedItem.ToString() == "Line")
            {
                // Pen dùng màu đã chọn và độ dày từ NumericUpDown
                using (Pen p = new Pen(_drawingColor, (float)numWidth.Value))
                {
                    g.DrawLine(p, p1, p2);
                }
            }
            // Xử lý vẽ HÌNH KHỐI (Dùng Brush)
            else
            {
                // Tạo Brush dựa trên lựa chọn
                // Lưu ý: Nếu rect có kích thước 0 (vừa click) thì GradientBrush sẽ lỗi, nên cần check
                if (w > 0 && h > 0)
                {
                    using (Brush b = CreateCustomBrush(rect))
                    {
                        if (cmbShape.SelectedItem.ToString() == "Rectangle")
                        {
                            g.FillRectangle(b, rect);
                        }
                        else if (cmbShape.SelectedItem.ToString() == "Ellipse")
                        {
                            g.FillEllipse(b, rect);
                        }
                    }
                }
            }
        }

        private void ptbCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            _isDrawing = true;
            _startPoint = e.Location; 
        }

        private void ptbCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDrawing)
            {
                _currentPoint = e.Location;
                ptbCanvas.Invalidate(); 
            }
        }

        private void ptbCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            _isDrawing = false;

            using (Graphics g = Graphics.FromImage(_bitmapCanvas))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                DrawShape(g, _startPoint, e.Location);
            }

            ptbCanvas.Invalidate();
        }

        private void ptbCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (_isDrawing)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                DrawShape(e.Graphics, _startPoint, _currentPoint);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
         
            // Kiểm tra xem bitmap có tồn tại không để tránh lỗi
            if (_bitmapCanvas != null)
            {
                // 1. Tạo đối tượng Graphics từ Bitmap hiện tại
                using (Graphics g = Graphics.FromImage(_bitmapCanvas))
                {
                    // 2. Xóa sạch và tô lại màu trắng
                    g.Clear(Color.White);
                }

                // 3. Yêu cầu PictureBox vẽ lại ngay lập tức
                ptbCanvas.Invalidate();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát ứng dụng không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Nếu người dùng chọn "Yes" thì mới thoát
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
