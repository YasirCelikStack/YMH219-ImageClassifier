using System.Drawing.Drawing2D;
using ImageClassifier.ML;

namespace ImageClassifier.UI
{
    /// <summary>
    /// Tüm sınıfların olasılıklarını yatay çubuklarla çizen kontrol.
    /// En yüksek olasılıklı sınıf vurgulu renkle çizilir.
    /// </summary>
    public class ScoreBarsView : Control
    {
        private IReadOnlyList<ClassScore> _scores = Array.Empty<ClassScore>();

        public Color BarColor { get; set; } = Color.FromArgb(203, 213, 225);
        public Color TopBarColor { get; set; } = Color.FromArgb(37, 99, 235);
        public Color TrackColor { get; set; } = Color.FromArgb(241, 245, 249);
        public string EmptyText { get; set; } = "Henüz tahmin yok";

        public ScoreBarsView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Gösterilecek skorlar (büyükten küçüğe sıralı gelmesi beklenir).</summary>
        public void SetScores(IReadOnlyList<ClassScore> scores)
        {
            _scores = scores;
            Invalidate();
        }

        public void Clear() => SetScores(Array.Empty<ClassScore>());

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_scores.Count == 0)
            {
                TextRenderer.DrawText(g, EmptyText, Font, ClientRectangle, Color.Gray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            const int rowHeight = 46;
            const int barHeight = 14;
            int width = ClientSize.Width - Padding.Horizontal;
            int y = Padding.Top;

            using var boldFont = new Font(Font, FontStyle.Bold);

            for (int i = 0; i < _scores.Count; i++)
            {
                var s = _scores[i];
                bool top = i == 0;
                var font = top ? boldFont : Font;

                // Etiket (solda) ve yüzde (sağda)
                var textRect = new Rectangle(Padding.Left, y, width, 20);
                TextRenderer.DrawText(g, s.DisplayName, font, textRect, ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, $"%{s.Probability * 100:0.0}", font, textRect, ForeColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

                // Çubuk: arka iz + dolu kısım
                var track = new Rectangle(Padding.Left, y + 22, width, barHeight);
                FillRounded(g, track, TrackColor);

                int fillWidth = (int)Math.Round(width * Math.Clamp(s.Probability, 0f, 1f));
                if (fillWidth > 0)
                {
                    var fill = new Rectangle(track.X, track.Y, Math.Max(fillWidth, barHeight), barHeight);
                    FillRounded(g, fill, top ? TopBarColor : BarColor);
                }

                y += rowHeight;
                if (y > ClientSize.Height) break;
            }
        }

        private static void FillRounded(Graphics g, Rectangle r, Color color)
        {
            int d = r.Height;
            using var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 90, 180);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            path.CloseFigure();
            using var brush = new SolidBrush(color);
            g.FillPath(brush, path);
        }
    }
}
