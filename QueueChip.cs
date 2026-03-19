using System.Drawing.Drawing2D;

namespace ImtiazQueueSimulation;

// ─────────────────────────────────────────────────────────────────────────────
// Queue chip — small pill representing a waiting customer
// ─────────────────────────────────────────────────────────────────────────────
public class QueueChip : Control
{
    private readonly Customer _customer;
    private static readonly Color BgDeep   = Color.FromArgb(15, 23, 42);
    private static readonly Color Amber    = Color.FromArgb(251, 191, 36);
    private static readonly Color TextLight = Color.FromArgb(226, 232, 240);

    public QueueChip(Customer customer, Font font)
    {
        _customer     = customer;
        Font          = font;
        Size          = new Size(88, 36);
        Margin        = new Padding(3);
        DoubleBuffered = true;
        BackColor     = Color.FromArgb(28, 40, 60);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g  = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // background
        var rc = new RectangleF(0, 0, Width - 1, Height - 1);
        using var bg = new SolidBrush(Color.FromArgb(40, Amber));
        using var path = RoundedRect(rc, 10);
        g.FillPath(bg, path);

        using var border = new Pen(Color.FromArgb(120, Amber), 1);
        g.DrawPath(border, path);

        // avatar dot
        using var dot = new SolidBrush(Color.FromArgb(200, Amber));
        g.FillEllipse(dot, 6, 10, 14, 14);
        using var initBrush = new SolidBrush(BgDeep);
        g.DrawString(_customer.Name.Substring(0, 1), new Font("Segoe UI", 7f, FontStyle.Bold),
            initBrush, new RectangleF(6, 10, 14, 14),
            new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });

        // name + id
        using var tb = new SolidBrush(TextLight);
        g.DrawString(_customer.Name, new Font("Segoe UI", 7.5f, FontStyle.Bold),
            tb, new RectangleF(24, 4, Width - 28, 16),
            new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center });

        using var idb = new SolidBrush(Color.FromArgb(160, Amber));
        g.DrawString($"#{_customer.Id}", new Font("Segoe UI", 7f),
            idb, new RectangleF(24, 19, Width - 28, 14),
            new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center });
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

// ─────────────────────────────────────────────────────────────────────────────
// Floating particle for header animation
// ─────────────────────────────────────────────────────────────────────────────
public class FloatingParticle
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public float Size { get; private set; }
    public float Alpha { get; private set; }
    private float _vx, _vy;

    public FloatingParticle(Random rng, int w, int h)
    {
        X     = (float)rng.NextDouble();
        Y     = (float)rng.NextDouble();
        Size  = rng.Next(3, 8);
        Alpha = (float)(0.2 + rng.NextDouble() * 0.5);
        _vx   = (float)((rng.NextDouble() - 0.5) * 0.002);
        _vy   = (float)((rng.NextDouble() - 0.5) * 0.002);
    }

    public void Update(Random rng, int w, int h)
    {
        X += _vx;
        Y += _vy;
        if (X < 0 || X > 1) _vx = -_vx;
        if (Y < 0 || Y > 1) _vy = -_vy;
    }
}