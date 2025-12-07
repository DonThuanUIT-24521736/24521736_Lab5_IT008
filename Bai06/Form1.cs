using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Nạp Font vào listBox: 
            foreach(FontFamily font in FontFamily.Families)
            {
                lstbFonts.Items.Add(font.Name); 
            }


        }

        // sự kiện DrawItem: 
        // Hàm này được gọi tự động cho MỖI MỤC trong ListBox để vẽ nội dung của nó.
        // Điều này xảy ra vì ta đã đặt DrawMode = OwnerDrawVariable.
        private void lstbFonts_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstbFonts.Items.Count)
                return;

            string fontName = lstbFonts.Items[e.Index].ToString();

            // Vẽ nền trước khi vẽ chữ: 
            e.DrawBackground();

            try
            {
                // Tạo một đối tượng Font mới dựa trên font vừa lấy được. 
                using (Font itemFont = new Font(fontName, e.Font.Size))
                {
                    // Dùng đối tượng Graphics để vẽ chuỗi văn bản lên màn hình
                    e.Graphics.DrawString(
                        fontName,
                        itemFont,
                        new SolidBrush(e.ForeColor), 
                        e.Bounds.Left + 5,           
                        e.Bounds.Top             
                    );
                }
            }
            catch (Exception)
            {
                e.Graphics.DrawString(
                    fontName,
                    e.Font,
                    new SolidBrush(Color.Red),
                    e.Bounds.Left + 5,
                    e.Bounds.Top
                );
            }

            e.DrawFocusRectangle();
        }



        // ---  sự kiện MeasureItem (Hàm đo kích thước) ---
        // Hàm này chạy TRƯỚC DrawItem. Nó tính toán xem mỗi mục cần chiều cao bao nhiêu.
        // Cần thiết vì mỗi font chữ có chiều cao khác nhau.
        private void lstbFonts_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstbFonts.Items.Count)
            {
                return; 
            }

            string fontName = lstbFonts.Items[e.Index].ToString();


            try
            {
                using (Font itemFont = new Font(fontName, lstbFonts.Font.Size))
                {
                    // Đo kích thước thực tế (chiều rộng, chiều cao) mà chuỗi văn bản sẽ chiếm
                    SizeF size = e.Graphics.MeasureString(fontName, itemFont);

                    // Gán chiều cao đã tính được cho mục hiện tại.
                    // Cộng thêm 2 đơn vị để tạo khoảng cách thoáng hơn giữa các dòng.
                    e.ItemHeight = (int)size.Height + 2;
                }
            }
            catch
            {
                e.ItemHeight = lstbFonts.ItemHeight;
            }
        }
    }
}
