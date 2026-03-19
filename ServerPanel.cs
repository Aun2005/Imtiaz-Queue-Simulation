using System.Drawing.Drawing2D;

namespace ImtiazQueueSimulation;

/// <summary>
/// A custom drawn panel representing one cashier station.
/// </summary>
public class ServerPanel : Control
{
    private readonly CashierServer _server;
    private readonly Color _accent;
    private readonly Font _fontHeading;
    private readonly Font _fontBody;
    private readonly Font _fontSmall;

    private static readonly Color BgCard   = Color.FromArgb(28, 40, 60);
    private static readonly Color BgDeep   = Color.FromArgb(15, 23, 42);
    private static readonly Color TextLight = Color.FromArgb(226, 232, 240);
    private static readonly Color TextDim   = Color.FromArgb(148, 163, 184);
    private static readonly Color Green     = Color.FromArgb(34, 197, 94);
    private static readonly Color Rose      = Color.FromArgb(251, 113, 133);
    private static readonly Color Amber     = Color.FromArgb(251, 191, 36);

    // Pulse animation
    private float _pulse = 0f;
    private bool _pulseUp = true;

    public ServerPanel(CashierServer server, Color accent,
        Font fontHeading, Font fontBody, Font fontSmall)
    {
        _server      = server;
        _accent      = accent;
        _fontHeading = fontHeading;
        _fontBody    = fontBody;
        _fontSmall   = fontSmall;

        DoubleBuffered = true;
        BackColor      = BgDeep;
        ResizeRedraw   = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g  = e.Graphics;
        var rc = ClientRectangle;
        g.SmoothingMode     = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // ── Pulse animation update ──────────────────────────────────────────
        if (_pulseUp) { _pulse += 0.03f; if (_pulse >= 1f) _pulseUp = false; }
        else          { _pulse -= 0.03f; if (_pulse <= 0f) _pulseUp = true;  }

        // ── Card background ─────────────────────────────────────────────────
        var cardRect = new RectangleF(4, 4, rc.Width - 8, rc.Height - 8);
        DrawRoundRect(g, BgCard, cardRect, 14);

        // ── Accent glow border ───────────────────────────────────────────────
        if (_server.IsBusy)
        {
            int alpha = Math.Clamp((int)(60 + _pulse * 80), 0, 255);
            DrawRoundRectBorder(g, Color.FromArgb(alpha, _accent), cardRect, 14, 2);
        }
        else
        {
            DrawRoundRectBorder(g, Color.FromArgb(40, _accent), cardRect, 14, 1);
        }

        // ── Header band ─────────────────────────────────────────────────────
        var headerRect = new RectangleF(cardRect.X, cardRect.Y, cardRect.Width, 44);
        DrawRoundRect(g, Color.FromArgb(50, _accent), headerRect, 14);
        // flatten bottom of header
        g.FillRectangle(new SolidBrush(Color.FromArgb(50, _accent)),
            cardRect.X, cardRect.Y + 30, cardRect.Width, 14);

        // ── Server name ──────────────────────────────────────────────────────
        DrawText(g, _server.Name.ToUpper(), _fontHeading, _accent,
            new RectangleF(cardRect.X + 12, cardRect.Y + 10, cardRect.Width - 80, 26),
            ContentAlignment.MiddleLeft);

        // ── Status badge ─────────────────────────────────────────────────────
        var status    = _server.IsBusy ? "BUSY" : "FREE";
        var statusClr = _server.IsBusy ? Rose : Green;
        var badgeRect = new RectangleF(cardRect.Right - 66, cardRect.Y + 10, 58, 22);
        DrawRoundRect(g, Color.FromArgb(40, statusClr), badgeRect, 8);
        DrawRoundRectBorder(g, Color.FromArgb(160, statusClr), badgeRect, 8, 1);
        DrawText(g, status, _fontSmall, statusClr, badgeRect, ContentAlignment.MiddleCenter);

        // ── Body ─────────────────────────────────────────────────────────────
        float bodyY = cardRect.Y + 54;

        if (_server.IsBusy && _server.CurrentCustomer != null)
        {
            var c = _server.CurrentCustomer;

            // Avatar circle
            float avatarR  = 34f;
            float avatarCx = cardRect.X + cardRect.Width / 2f;
            float avatarCy = bodyY + avatarR + 8;
            int avatarAlpha = Math.Clamp((int)(180 + _pulse * 75), 0, 255);
            DrawCircle(g, Color.FromArgb(avatarAlpha, _accent), avatarCx, avatarCy, avatarR);
            DrawText(g, c.Name.Substring(0, 1).ToUpper(),
                new Font("Segoe UI", 20f, FontStyle.Bold), BgDeep,
                new RectangleF(avatarCx - avatarR, avatarCy - avatarR, avatarR * 2, avatarR * 2),
                ContentAlignment.MiddleCenter);

            bodyY = avatarCy + avatarR + 10;

            // Name
            DrawText(g, c.Name, _fontBody, TextLight,
                new RectangleF(cardRect.X + 8, bodyY, cardRect.Width - 16, 22),
                ContentAlignment.MiddleCenter);
            bodyY += 24;

            // Customer ID
            DrawText(g, $"Customer #{c.Id}", _fontSmall, TextDim,
                new RectangleF(cardRect.X + 8, bodyY, cardRect.Width - 16, 18),
                ContentAlignment.MiddleCenter);
            bodyY += 24;

            // Progress bar
            float pbW  = cardRect.Width - 32;
            float pbH  = 10f;
            float pbX  = cardRect.X + 16;
            var   pbBg = new RectangleF(pbX, bodyY, pbW, pbH);
            DrawRoundRect(g, Color.FromArgb(50, _accent), pbBg, 5);

            float fillW = (float)(_server.ServiceProgress * pbW);
            if (fillW > 0)
            {
                var pbFill = new RectangleF(pbX, bodyY, fillW, pbH);
                DrawRoundRect(g, _accent, pbFill, 5);
            }
            bodyY += 18;

            DrawText(g, $"{_server.ServiceProgress * 100:0}%  |  {c.ServiceDuration}s task",
                _fontSmall, TextDim,
                new RectangleF(cardRect.X + 8, bodyY, cardRect.Width - 16, 16),
                ContentAlignment.MiddleCenter);
        }
        else
        {
            // Idle illustration
            DrawText(g, "🟢", new Font("Segoe UI Emoji", 28f), Color.White,
                new RectangleF(cardRect.X, bodyY + 10, cardRect.Width, 50),
                ContentAlignment.MiddleCenter);
            bodyY += 66;

            DrawText(g, "Available", _fontHeading, Color.FromArgb(120, Green),
                new RectangleF(cardRect.X, bodyY, cardRect.Width, 26),
                ContentAlignment.MiddleCenter);
            bodyY += 28;

            DrawText(g, "Waiting for next\ncustomer...", _fontSmall, TextDim,
                new RectangleF(cardRect.X + 8, bodyY, cardRect.Width - 16, 36),
                ContentAlignment.MiddleCenter);
        }

        // ── Footer: served count ──────────────────────────────────────────────
        var footerY = cardRect.Bottom - 32;
        DrawText(g, $"Served: {_server.CustomersServed}", _fontSmall,
            Color.FromArgb(160, _accent),
            new RectangleF(cardRect.X, footerY, cardRect.Width, 24),
            ContentAlignment.MiddleCenter);
    }

    // ── Drawing helpers ───────────────────────────────────────────────────────

    private static void DrawRoundRect(Graphics g, Color c, RectangleF r, float radius)
    {
        using var b = new SolidBrush(c);
        using var path = RoundedRect(r, radius);
        g.FillPath(b, path);
    }

    private static void DrawRoundRectBorder(Graphics g, Color c, RectangleF r, float radius, float thick)
    {
        using var pen  = new Pen(c, thick);
        using var path = RoundedRect(r, radius);
        g.DrawPath(pen, path);
    }

    private static void DrawCircle(Graphics g, Color c, float cx, float cy, float r)
    {
        using var b = new SolidBrush(c);
        g.FillEllipse(b, cx - r, cy - r, r * 2, r * 2);
    }

    private static void DrawText(Graphics g, string text, Font font, Color c,
        RectangleF r, ContentAlignment align)
    {
        var sf = new StringFormat
        {
            Alignment     = align.HasFlag(ContentAlignment.MiddleLeft)    ? StringAlignment.Near
                          : align.HasFlag(ContentAlignment.MiddleRight)   ? StringAlignment.Far
                          : StringAlignment.Center,
            LineAlignment = align.HasFlag(ContentAlignment.TopCenter)     ? StringAlignment.Near
                          : align.HasFlag(ContentAlignment.BottomCenter)  ? StringAlignment.Far
                          : StringAlignment.Center,
        };
        using var b = new SolidBrush(c);
        g.DrawString(text, font, b, r, sf);
    }

    private static GraphicsPath RoundedRect(RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}