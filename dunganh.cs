using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace ClientProject // Đặt tên namespace chung cho cả folder
{
    public class MayAnh
    {
        public static byte[] ChupManHinh()
        {
            // 1. Kiểm tra màn hình chính có tồn tại không
            var screen = Screen.PrimaryScreen;
            if (screen == null) return Array.Empty<byte>();

            Rectangle bounds = screen.Bounds;

            // 2. Tạo khung ảnh (Bitmap)
            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                // 3. Tạo bút vẽ (Graphics) để chụp
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(Point.Empty, Point.Empty, bounds.Size);
                }

                // 4. Nén ảnh thành mảng byte
                using (MemoryStream ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }
    }
}