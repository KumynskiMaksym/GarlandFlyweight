using GarlandFlyweight.Flyweight;
using GarlandFlyweight.Model;

namespace GarlandFlyweight
{
    public partial class Form1 : Form
    {
        private readonly BulbFlyweightFactory _factory = new();
        private readonly Garland _garland = new();
        private readonly Random _rng = new();

        private bool _allOn = true;
        public Form1()
        {
            InitializeComponent();

            typeof(Panel).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(PanelCanvas, true, null);

            PanelCanvas.Paint += PanelCanvas_Paint;
            PanelCanvas.MouseClick += PanelCanvas_MouseClick;

            btnGenerate.Click += (_, __) => GenerateGarland();
            btnToggleAll.Click += (_, __) => ToggleAll();
            btnRandomBlink.Click += (_, __) => RandomBlink();

            UpdateStats();
        }
        private void GenerateGarland()
        {
            var count = (int)numCount.Value;
            var area = PanelCanvas.ClientRectangle;

            var allowed = GetAllowedTypes();

            _garland.Generate(count, area, _factory, allowed, _rng);
            _allOn = _garland.Bulbs.All(b => b.IsOn);

            UpdateStats();
            PanelCanvas.Invalidate();
        }
        private List<BulbTypeKey> GetAllowedTypes()
        {
            if (chkOnlyWarm.Checked)
            {
                return new List<BulbTypeKey> { BulbTypeKey.WarmWhite, BulbTypeKey.Yellow };
            }

            return Enum.GetValues<BulbTypeKey>().ToList();
        }

        private void ToggleAll()
        {
            _allOn = !_allOn;
            foreach (var b in _garland.Bulbs)
                b.IsOn = _allOn;

            PanelCanvas.Invalidate();
        }

        private void RandomBlink()
        {
            foreach (var b in _garland.Bulbs)
            {
                if (_rng.NextDouble() < 0.35)
                    b.IsOn = !b.IsOn;

                if (b.IsOn)
                    b.Brightness = 0.5f + (float)_rng.NextDouble() * 0.5f;
            }

            _allOn = _garland.Bulbs.All(b => b.IsOn);
            PanelCanvas.Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void UpdateStats()
        {
            lblStats.Text =
                "Статистика:\r\n" +
                $"- Лампочки (екземпляри): {_garland.Bulbs.Count}\r\n" +
                $"- Створені Flyweight (типи): {_factory.CreatedCount}\r\n";
        }

        private void PanelCanvas_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.Clear(Color.White);

            _garland.Draw(e.Graphics);

            var text = $"Лампочки: {_garland.Bulbs.Count} | Flyweight-об’єктів: {_factory.CreatedCount}";
            using var font = new Font("Segoe UI", 9);
            using var brush = new SolidBrush(Color.Black);
            e.Graphics.DrawString(text, font, brush, new PointF(8, PanelCanvas.Height - 22));
        }

        private void PanelCanvas_MouseClick(object? sender, MouseEventArgs e)
        {
            var hit = _garland.HitTest(e.Location);
            if (hit is null) return;

            hit.IsOn = !hit.IsOn;
            if (hit.IsOn)
                hit.Brightness = 0.6f + (float)_rng.NextDouble() * 0.4f;

            PanelCanvas.Invalidate();
        }
    }
}
