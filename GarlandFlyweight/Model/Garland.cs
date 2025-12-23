using GarlandFlyweight.Flyweight;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarlandFlyweight.Model
{
    public sealed class Garland
    {
        private readonly List<BulbInstance> _bulbs = new();
        public IReadOnlyList<BulbInstance> Bulbs => _bulbs;

        public void Clear() => _bulbs.Clear();

        public void Generate(
            int count,
            Rectangle area,
            BulbFlyweightFactory factory,
            IReadOnlyList<BulbTypeKey> allowedTypes,
            Random rng)
        {
            _bulbs.Clear();
            if (count <= 0) return;

            int padding = 20;
            int usableWidth = Math.Max(1, area.Width - padding * 2);
            int startX = area.Left + padding;
            int centerY = area.Top + area.Height / 2;

            for (int i = 0; i < count; i++)
            {
                var key = allowedTypes[rng.Next(allowedTypes.Count)];
                var fly = factory.Get(key);

                float t = count == 1 ? 0 : (float)i / (count - 1);
                int x = startX + (int)(usableWidth * t);

                double wave = Math.Sin(t * Math.PI * 2.0) * 35.0;
                int y = centerY + (int)wave;

                var bulb = new BulbInstance(fly, new Point(x, y))
                {
                    IsOn = rng.NextDouble() > 0.15,
                    Brightness = 0.6f + (float)rng.NextDouble() * 0.4f
                };

                _bulbs.Add(bulb);
            }
        }

        public void Draw(Graphics g)
        {
            if (_bulbs.Count >= 2)
            {
                using var pen = new Pen(Color.DimGray, 3);
                g.DrawLines(pen, _bulbs.Select(b => b.Center).ToArray());
            }

            foreach (var b in _bulbs)
                b.Flyweight.Draw(g, b.Center, b.IsOn, b.Brightness);
        }

        public BulbInstance? HitTest(Point p, int radiusTolerance = 14)
        {
            BulbInstance? best = null;
            double bestDist = double.MaxValue;

            foreach (var b in _bulbs)
            {
                double dx = p.X - b.Center.X;
                double dy = p.Y - b.Center.Y;
                double d = Math.Sqrt(dx * dx + dy * dy);
                if (d <= radiusTolerance && d < bestDist)
                {
                    best = b;
                    bestDist = d;
                }
            }

            return best;
        }
    }
}
