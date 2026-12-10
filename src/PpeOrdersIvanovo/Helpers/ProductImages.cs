using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;

namespace PpeOrdersIvanovo.Helpers
{
    internal static class ProductImages
    {
        public static Image? Decode(byte[]? data)
        {
            if (data == null || data.Length == 0)
                return null;

            try
            {
                using (MemoryStream stream = new MemoryStream(data))
                {
                    using (Image source = Image.FromStream(stream))
                    {
                        return new Bitmap(source);
                    }
                }
            }
            catch (ArgumentException)
            {
                return null;
            }
            catch (ExternalException)
            {
                return null;
            }
        }

        public static Image CreatePlaceholder()
        {
            Bitmap bitmap = new Bitmap(200, 140);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.FromArgb(239, 246, 244));

                using (Pen pen = new Pen(Color.FromArgb(133, 165, 159), 2F))
                {
                    graphics.DrawRectangle(pen, 65, 18, 70, 48);
                    graphics.DrawEllipse(pen, 113, 26, 12, 12);
                    graphics.DrawLines(pen, new Point[]
                    {
                        new Point(66, 58),
                        new Point(91, 36),
                        new Point(112, 54),
                        new Point(121, 46),
                        new Point(134, 60)
                    });
                }

                using (Font font = new Font("Calibri", 14F))
                using (Brush brush = new SolidBrush(Color.FromArgb(57, 91, 87)))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    graphics.DrawString("Нет фото", font, brush, new RectangleF(0, 76, 200, 48), format);
                }
            }

            return bitmap;
        }
    }
}
