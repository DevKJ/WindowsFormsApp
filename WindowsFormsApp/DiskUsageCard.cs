using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public class DiskUsageCard : Control
    {
        private const float BaseWidth = 253F;
        private const float BaseHeight = 250F;

        private float usagePercent;
        private string driveLabel = "C:";
        private string statusText = "정상";
        private string usedText = "사용 0 GB";
        private string freeText = "여유 0 GB / 총 0 GB";
        private Color accentStart = Color.FromArgb(78, 149, 255);
        private Color accentEnd = Color.FromArgb(79, 209, 197);

        public DiskUsageCard()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            DoubleBuffered = true;
            ResizeRedraw = true;
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(49, 64, 91);
            BackColor = Color.FromArgb(240, 240, 240);
            MinimumSize = new Size(240, 250);
            Size = new Size(253, 250);
        }

        public float UsagePercent
        {
            get => usagePercent;
            set
            {
                usagePercent = Math.Max(0, Math.Min(100, value));
                UpdateAccentPalette();
                Invalidate();
            }
        }

        public string DriveLabel
        {
            get => driveLabel;
            set
            {
                driveLabel = value ?? "C:";
                Invalidate();
            }
        }

        public string StatusText
        {
            get => statusText;
            set
            {
                statusText = value ?? string.Empty;
                Invalidate();
            }
        }

        public string UsedText
        {
            get => usedText;
            set
            {
                usedText = value ?? string.Empty;
                Invalidate();
            }
        }

        public string FreeText
        {
            get => freeText;
            set
            {
                freeText = value ?? string.Empty;
                Invalidate();
            }
        }

        public void UpdateUsage(DiskUsageInfo usageInfo)
        {
            if (usageInfo == null)
            {
                return;
            }

            UsagePercent = usageInfo.UsagePercent;
            DriveLabel = usageInfo.DriveName;
            StatusText = usageInfo.StatusText;
            UsedText = $"사용 {usageInfo.UsedSpaceGb:F1} GB";
            FreeText = $"여유 {usageInfo.FreeSpaceGb:F1} GB / 총 {usageInfo.TotalSpaceGb:F1} GB";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float scale = Math.Min(ClientSize.Width / BaseWidth, ClientSize.Height / BaseHeight);
            scale = Math.Max(0.95F, scale);

            int horizontalPadding = ScaleValue(8F, scale);
            int verticalPadding = ScaleValue(8F, scale);
            var contentBounds = Rectangle.Inflate(ClientRectangle, -horizontalPadding, -verticalPadding);

            if (contentBounds.Width <= 0 || contentBounds.Height <= 0)
            {
                return;
            }

            int shadowOffsetX = ScaleValue(3F, scale);
            int shadowOffsetY = ScaleValue(5F, scale);
            var shadowRect = new Rectangle(
                contentBounds.X + shadowOffsetX,
                contentBounds.Y + shadowOffsetY,
                Math.Max(1, contentBounds.Width - shadowOffsetX),
                Math.Max(1, contentBounds.Height - shadowOffsetY));

            using (var shadowPath = CreateRoundedRectangle(shadowRect, ScaleValue(26F, scale)))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(25, 48, 72, 118)))
            {
                e.Graphics.FillPath(shadowBrush, shadowPath);
            }

            var cardRect = new Rectangle(
                contentBounds.X,
                contentBounds.Y,
                Math.Max(1, contentBounds.Width - shadowOffsetX),
                Math.Max(1, contentBounds.Height - shadowOffsetY));

            using (var cardPath = CreateRoundedRectangle(cardRect, ScaleValue(24F, scale)))
            using (var cardBrush = new LinearGradientBrush(
                cardRect,
                Color.FromArgb(252, 253, 255),
                Color.FromArgb(237, 244, 255),
                LinearGradientMode.Vertical))
            using (var borderPen = new Pen(Color.FromArgb(218, 227, 242)))
            {
                e.Graphics.FillPath(cardBrush, cardPath);
                e.Graphics.DrawPath(borderPen, cardPath);
            }

            var headerGlowRect = new Rectangle(
                cardRect.X + ScaleValue(14F, scale),
                cardRect.Y + ScaleValue(12F, scale),
                Math.Max(1, cardRect.Width - ScaleValue(28F, scale)),
                ScaleValue(38F, scale));

            using (var glowPath = CreateRoundedRectangle(headerGlowRect, ScaleValue(18F, scale)))
            using (var glowBrush = new LinearGradientBrush(
                headerGlowRect,
                Color.FromArgb(36, accentStart),
                Color.FromArgb(12, accentEnd),
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillPath(glowBrush, glowPath);
            }

            using (var titleBrush = new SolidBrush(Color.FromArgb(84, 96, 126)))
            using (var titleFont = CreateFont("Segoe UI Semibold", 8.5F, scale))
            {
                e.Graphics.DrawString("DISK STORAGE", titleFont, titleBrush, cardRect.X + ScaleValue(18F, scale), cardRect.Y + ScaleValue(17F, scale));
            }

            var driveBadgeRect = new Rectangle(
                cardRect.Right - ScaleValue(53F, scale),
                cardRect.Y + ScaleValue(14F, scale),
                ScaleValue(36F, scale),
                ScaleValue(24F, scale));

            DrawBadge(e.Graphics, driveBadgeRect, driveLabel, accentStart, accentEnd, Color.White, "Segoe UI Semibold", 8F, scale);

            int ringSize = Math.Min(cardRect.Width - ScaleValue(54F, scale), cardRect.Height - ScaleValue(124F, scale));
            ringSize = Math.Max(ScaleValue(82F, scale), ringSize);
            var ringRect = new Rectangle(
                cardRect.X + (cardRect.Width - ringSize) / 2,
                cardRect.Y + ScaleValue(44F, scale),
                ringSize,
                ringSize);

            using (var trackPen = new Pen(Color.FromArgb(223, 231, 244), Math.Max(8F, 10F * scale)))
            {
                trackPen.StartCap = LineCap.Round;
                trackPen.EndCap = LineCap.Round;
                e.Graphics.DrawArc(trackPen, ringRect, -90, 360);
            }

            using (var progressBrush = new LinearGradientBrush(ringRect, accentStart, accentEnd, LinearGradientMode.ForwardDiagonal))
            using (var progressPen = new Pen(progressBrush, Math.Max(8F, 10F * scale)))
            {
                progressPen.StartCap = LineCap.Round;
                progressPen.EndCap = LineCap.Round;
                e.Graphics.DrawArc(progressPen, ringRect, -90, (float)(360 * usagePercent / 100f));
            }

            using (var percentFont = CreateFont("Segoe UI Semibold", 23F, scale))
            using (var percentBrush = new SolidBrush(Color.FromArgb(46, 61, 94)))
            using (var detailFont = CreateFont("Segoe UI", 8.5F, scale))
            using (var detailBrush = new SolidBrush(Color.FromArgb(116, 128, 153)))
            {
                var centerFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                var percentRect = new RectangleF(
                    cardRect.X + ScaleValue(18F, scale),
                    ringRect.Y + ScaleValue(18F, scale),
                    cardRect.Width - ScaleValue(36F, scale),
                    ScaleValue(34F, scale));

                e.Graphics.DrawString($"{usagePercent:F0}%", percentFont, percentBrush, percentRect, centerFormat);
                e.Graphics.DrawString(
                    "Capacity used",
                    detailFont,
                    detailBrush,
                    new RectangleF(
                        cardRect.X + ScaleValue(18F, scale),
                        ringRect.Y + ScaleValue(58F, scale),
                        cardRect.Width - ScaleValue(36F, scale),
                        ScaleValue(18F, scale)),
                    centerFormat);
            }

            var infoRect = new Rectangle(
                cardRect.X + ScaleValue(14F, scale),
                cardRect.Bottom - ScaleValue(62F, scale),
                Math.Max(1, cardRect.Width - ScaleValue(28F, scale)),
                ScaleValue(44F, scale));

            using (var infoPath = CreateRoundedRectangle(infoRect, ScaleValue(18F, scale)))
            using (var infoBrush = new SolidBrush(Color.FromArgb(145, 255, 255, 255)))
            using (var infoBorderPen = new Pen(Color.FromArgb(226, 234, 247)))
            {
                e.Graphics.FillPath(infoBrush, infoPath);
                e.Graphics.DrawPath(infoBorderPen, infoPath);
            }

            using (var labelFont = CreateFont("Segoe UI", 8.4F, scale))
            using (var labelBrush = new SolidBrush(Color.FromArgb(85, 101, 132)))
            using (var subBrush = new SolidBrush(Color.FromArgb(118, 129, 153)))
            {
                e.Graphics.DrawString(UsedText, labelFont, labelBrush, infoRect.X + ScaleValue(10F, scale), infoRect.Y + ScaleValue(8F, scale));
                e.Graphics.DrawString(
                    FreeText,
                    labelFont,
                    subBrush,
                    new RectangleF(
                        infoRect.X + ScaleValue(10F, scale),
                        infoRect.Y + ScaleValue(23F, scale),
                        infoRect.Width - ScaleValue(74F, scale),
                        ScaleValue(16F, scale)));
            }

            var statusColor = GetStatusColor();
            var statusRect = new Rectangle(
                cardRect.Right - ScaleValue(70F, scale),
                cardRect.Bottom - ScaleValue(42F, scale),
                ScaleValue(52F, scale),
                ScaleValue(22F, scale));

            DrawBadge(
                e.Graphics,
                statusRect,
                statusText,
                Color.FromArgb(34, statusColor),
                Color.FromArgb(18, statusColor),
                statusColor,
                "Segoe UI Semibold",
                7.6F,
                scale);
        }

        private void UpdateAccentPalette()
        {
            if (usagePercent >= 85)
            {
                accentStart = Color.FromArgb(255, 107, 129);
                accentEnd = Color.FromArgb(255, 154, 118);
            }
            else if (usagePercent >= 70)
            {
                accentStart = Color.FromArgb(255, 171, 84);
                accentEnd = Color.FromArgb(255, 208, 120);
            }
            else
            {
                accentStart = Color.FromArgb(78, 149, 255);
                accentEnd = Color.FromArgb(79, 209, 197);
            }
        }

        private Color GetStatusColor()
        {
            if (usagePercent >= 85)
            {
                return Color.FromArgb(230, 88, 112);
            }

            if (usagePercent >= 70)
            {
                return Color.FromArgb(223, 138, 34);
            }

            return Color.FromArgb(39, 154, 112);
        }

        private static int ScaleValue(float value, float scale)
        {
            return Math.Max(1, (int)Math.Round(value * scale));
        }

        private static Font CreateFont(string fontName, float fontSize, float scale)
        {
            return new Font(fontName, Math.Max(7.5F, fontSize * scale), GraphicsUnit.Point);
        }

        private static void DrawBadge(Graphics graphics, Rectangle bounds, string text, Color startColor, Color endColor, Color textColor, string fontName, float fontSize, float scale)
        {
            using (var badgePath = CreateRoundedRectangle(bounds, Math.Max(1, bounds.Height / 2)))
            using (var badgeBrush = new LinearGradientBrush(bounds, startColor, endColor, LinearGradientMode.Horizontal))
            using (var badgeFont = CreateFont(fontName, fontSize, scale))
            using (var badgeTextBrush = new SolidBrush(textColor))
            {
                graphics.FillPath(badgeBrush, badgePath);

                var stringFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                graphics.DrawString(text, badgeFont, badgeTextBrush, bounds, stringFormat);
            }
        }

        private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            int clampedRadius = Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2);
            int diameter = Math.Max(2, clampedRadius * 2);
            var path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
