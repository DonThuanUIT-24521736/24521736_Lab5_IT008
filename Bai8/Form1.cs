using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Bật chế độ DoubleBuffered: vẽ vào bộ đệm trước khi vẽ ra màn hình , ngăn hiện tượng nhấp nháy. 
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cài đặt Timer: 
            timer1.Interval = 1000; // Cập nhật mỗi giây. 
            timer1.Tick += timer1_Tick;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Mỗi 1 giây kích hoạt Form vẽ lại. 
            this.Invalidate(); 
        }


        private void Form1_Paint(object sender, PaintEventArgs e)
        {

            Graphics g = e.Graphics;
            // bật khử răng cưa. 
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;


            //1. Tính toán tâm và bán kính dựa trên kích thước cửa sổ hiện tại
            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;
            // Bán kính bằng 80% cạnh ngắn nhất của cửa sổ để đồng hồ không bị cắt
            int radius = (int)(Math.Min(centerX, centerY) * 0.8);


            // 2. Lấy thời gian hiện tại của hệ thống
            DateTime now = DateTime.Now;
            int hour = now.Hour % 12; // Chuyển về định dạng 12 giờ thay vì 24 giờ. 
            int minute = now.Minute;
            int second = now.Second;

            // 3. Tô nền đen. 
            g.Clear(Color.Black);

            // 4. Vẽ các chấm tròn đánh dấu giờ
            DrawClockFace(g, centerX, centerY, radius);

            // Hằng số chuyển đổi từ Độ sang Radian (Math.Sin/Cos dùng Radian)
            double DegToRad = Math.PI / 180.0;


            // KIM GIÂY: 
            // Mỗi giây tương ứng 6 độ (360 độ / 60 giây)
            double secAngle = second * 6.0 * DegToRad;
            int sLen = (int)(radius * 0.85); // Kim giây dài 85% bán kính

            // Công thức Lượng giác tính tọa độ điểm cuối (X, Y):
            // X = Tâm + Độ dài * Sin(Góc)
            // Y = Tâm - Độ dài * Cos(Góc) (Dấu trừ vì trục Y trong máy tính hướng xuống dưới)
            int sX = centerX + (int)(sLen * Math.Sin(secAngle));
            int sY = centerY - (int)(sLen * Math.Cos(secAngle));
            // Vẽ đường thẳng: 
            g.DrawLine(Pens.White, centerX, centerY, sX, sY);

            // KIM PHÚT: 
            // Góc phút = (Phút * 6 độ) + (Giây * 0.1 độ) -> Cộng thêm giây để kim phút trôi mượt
            double minAngle = (minute * 6.0 + second * 0.1) * DegToRad;
            int mLen = (int)(radius * 0.7); // Kim phút dài 70% bán kính

            int mX = centerX + (int)(mLen * Math.Sin(minAngle));
            int mY = centerY - (int)(mLen * Math.Cos(minAngle));
            g.DrawLine(new Pen(Color.White, 2), centerX, centerY, mX, mY);


            // KIM GIỜ: 
            // Góc giờ = (Giờ * 30 độ) + (Phút * 0.5 độ) -> Cộng thêm phút để kim giờ trôi mượt giữa 2 s
            double hourAngle = (hour * 30.0 + minute * 0.5) * DegToRad;
            int hLen = (int)(radius * 0.5); // Chiều dài kim giờ

            int hX = centerX + (int)(hLen * Math.Sin(hourAngle));
            int hY = centerY - (int)(hLen * Math.Cos(hourAngle));
            g.DrawLine(new Pen(Color.White, 3), centerX, centerY, hX, hY);
        }

        private void DrawClockFace(Graphics g, int centerX, int centerY, int radius)
        {
            // Tạo Font chữ cho số
            using (Font font = new Font("Consolas", 14, FontStyle.Bold))
            {
                for (int i = 0; i < 12; i++)
                {
                    // Tính góc cho từng giờ (30 độ = 360/12)
                    double angle = i * 30.0 * Math.PI / 180.0;

                    // 1. VẼ CÁC CHẤM 
                    // Vị trí các chấm (nằm ở 95% bán kính)
                    int dotX = centerX + (int)(radius * 0.95 * Math.Sin(angle));
                    int dotY = centerY - (int)(radius * 0.95 * Math.Cos(angle));

                    // Kích thước chấm: Giờ chính (12, 3, 6, 9) to hơn
                    int dotSize = (i % 3 == 0) ? 12 : 8;

                    g.FillEllipse(Brushes.White, dotX - dotSize / 2, dotY - dotSize / 2, dotSize, dotSize);

                    // 2. VẼ SỐ (Chỉ vẽ tại 12, 3, 6, 9)
                    if (i % 3 == 0)
                    {
                        // Xác định số cần vẽ (0 là 12 giờ)
                        string numStr = (i == 0) ? "12" : i.ToString();

                        // Tính vị trí vẽ số (Lùi vào sâu hơn, khoảng 80% bán kính)
                        // Điều này giúp số nằm bên trong các chấm
                        int numX = centerX + (int)(radius * 0.80 * Math.Sin(angle));
                        int numY = centerY - (int)(radius * 0.80 * Math.Cos(angle));

                        // Đo kích thước chuỗi số để căn giữa chính xác
                        SizeF strSize = g.MeasureString(numStr, font);

                        // Vẽ số (Trừ đi nửa kích thước để tâm số trùng với tọa độ tính toán)
                        g.DrawString(numStr, font, Brushes.White,
                                     numX - strSize.Width / 2,
                                     numY - strSize.Height / 2);
                    }
                }
            }

            // Vẽ chấm tâm
            g.FillEllipse(Brushes.White, centerX - 4, centerY - 4, 8, 8);
        }
    }
}
