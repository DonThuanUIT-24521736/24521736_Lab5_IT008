using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bai10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Pen Demo";
            this.DoubleBuffered = true;

            // Khởi tạo các ComboBox
            PopulateControls();

            // Nối dây sự kiện thay đổi tham số
            cmbDashStyle.SelectedIndexChanged += OnParamChanged;
            numWidth.ValueChanged += OnParamChanged;
            cmbLineJoin.SelectedIndexChanged += OnParamChanged;
            cmbDashCap.SelectedIndexChanged += OnParamChanged;
            cmbStartCap.SelectedIndexChanged += OnParamChanged;
            cmbEndCap.SelectedIndexChanged += OnParamChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Kích hoạt vẽ lần đầu tiên
            pnlCanvas.Invalidate();
        }

        // --- HÀM NẠP DỮ LIỆU BAN ĐẦU ---
        private void PopulateControls()
        {
            // Lấy tên các enum và nạp vào ComboBox
            cmbDashStyle.Items.AddRange(Enum.GetNames(typeof(DashStyle)));
            cmbLineJoin.Items.AddRange(Enum.GetNames(typeof(LineJoin)));
            cmbDashCap.Items.AddRange(Enum.GetNames(typeof(DashCap)));

            // LineCap có nhiều giá trị, chỉ lấy những giá trị hay dùng làm Start/End Cap
            cmbStartCap.Items.AddRange(Enum.GetNames(typeof(LineCap)));
            cmbEndCap.Items.AddRange(Enum.GetNames(typeof(LineCap)));

            // Thiết lập giá trị mặc định 
            cmbDashStyle.SelectedItem = DashStyle.DashDot.ToString();
            cmbLineJoin.SelectedItem = LineJoin.Round.ToString();
            cmbDashCap.SelectedItem = DashCap.Triangle.ToString();
            cmbStartCap.SelectedItem = LineCap.ArrowAnchor.ToString();
            cmbEndCap.SelectedItem = LineCap.RoundAnchor.ToString();
            numWidth.Value = 9;
        }

        // --- HÀM VẼ (Paint Event) ---
        private void pnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            // Lấy tham số Pen
            DashStyle dashStyle = (DashStyle)Enum.Parse(typeof(DashStyle), cmbDashStyle.Text);
            LineJoin lineJoin = (LineJoin)Enum.Parse(typeof(LineJoin), cmbLineJoin.Text);
            DashCap dashCap = (DashCap)Enum.Parse(typeof(DashCap), cmbDashCap.Text);
            LineCap startCap = (LineCap)Enum.Parse(typeof(LineCap), cmbStartCap.Text);
            LineCap endCap = (LineCap)Enum.Parse(typeof(LineCap), cmbEndCap.Text);
            float width = (float)numWidth.Value;

            using (Pen pen = new Pen(Color.Red, width))
            {
                // Gán các thuộc tính đã lấy được ở trên: 
                pen.DashStyle = dashStyle;
                pen.LineJoin = lineJoin;
                pen.DashCap = dashCap;
                pen.StartCap = startCap;
                pen.EndCap = endCap;

                // Lấy kích thước khung vẽ để tính toán tọa độ: 
                int W = pnlCanvas.Width;
                int H = pnlCanvas.Height;

                // --- Demo 1: Đường ngang ở trên (Minh họa StartCap và EndCap) ---
                int topMargin = 40;
                int leftMargin = 40;

                PointF start = new PointF(leftMargin, topMargin);
                PointF mid = new PointF(W / 2f, topMargin + 20);
                PointF end = new PointF(W - leftMargin, topMargin + 40);

                PointF[] demo1 = { start, mid, end };
                g.DrawLines(pen, demo1);

                // --- Demo 2: Hình chữ V ở dưới (Minh họa LineJoin và DashStyle) ---
                float bottomY = H - 80;       // Khoảng cách đáy panel
                float midY = bottomY - 100;   // Nhô lên để thành chữ V

                PointF[] demo2 =
                {
                    new PointF(W / 2f - 100, midY),
                    new PointF(W / 2f, bottomY),
                    new PointF(W / 2f + 100, midY)
                };

                g.DrawLines(pen, demo2);
            }
        }



        // --- HÀM KÍCH HOẠT VẼ LẠI ---
        private void OnParamChanged(object sender, EventArgs e)
        {
            pnlCanvas.Invalidate(); // Yêu cầu Panel vẽ lại với Pen mới
        }
    }
}