using System;
using System.Collections.Generic;
using System.Text;

namespace GarlandFlyweight.Flyweight
{
    public sealed class BulbFlyweight : IBulbFlyweight
    {
        public string Name { get; }
        public Color BaseColor { get; }
        public int Radius { get; }

        public BulbFlyweight(string name, Color baseColor, int radius)
        {
            Name = name;
            BaseColor = baseColor;
            Radius = radius;
        }

        public void Draw(Graphics g, Point center, bool isOn, float brightness)
        {
            var r = Radius;
            var rect = new Rectangle(center.X - r, center.Y - r, r * 2, r * 2);

            Color fill;
            if (!isOn) fill = Color.FromArgb(60, BaseColor);
            else
            {
                var b = Math.Clamp(brightness, 0.05f, 1.0f);
                fill = Color.FromArgb(
                    255,
                    (int)Math.Clamp(BaseColor.R * b, 0, 255),
                    (int)Math.Clamp(BaseColor.G * b, 0, 255),
                    (int)Math.Clamp(BaseColor.B * b, 0, 255)
                );
            }

            using var brush = new SolidBrush(fill);
            using var pen = new Pen(Color.Black, isOn ? 2 : 1);

            g.FillEllipse(brush, rect);
            g.DrawEllipse(pen, rect);

            if (isOn)
            {
                var hl = new Rectangle(center.X - r / 2, center.Y - r / 2, r / 2, r / 2);
                using var highlight = new SolidBrush(Color.FromArgb(120, Color.White));
                g.FillEllipse(highlight, hl);
            }
        }
    }
}
