using System.Drawing.Drawing2D;

namespace ImtiazQueueSimulation;

public class MainForm : Form
{
    // ── Simulation ──────────────────────────────────────────────────────────
    private readonly QueueSimulation _sim = new();
    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly List<string> _log = new();
    private double _simSpeed = 1.0;

    // ── Colors & Fonts ──────────────────────────────────────────────────────
    private static readonly Color BgDeep     = Color.FromArgb(15, 23, 42);
    private static readonly Color BgCard     = Color.FromArgb(28, 40, 60);
    private static readonly Color BgPanel    = Color.FromArgb(22, 32, 50);
    private static readonly Color Teal       = Color.FromArgb(20, 184, 166);
    private static readonly Color TealDark   = Color.FromArgb(13, 148, 136);
    private static readonly Color Amber      = Color.FromArgb(251, 191, 36);
    private static readonly Color Rose       = Color.FromArgb(251, 113, 133);
    private static readonly Color Sky        = Color.FromArgb(56, 189, 248);
    private static readonly Color Muted      = Color.FromArgb(100, 116, 139);
    private static readonly Color TextLight  = Color.FromArgb(226, 232, 240);
    private static readonly Color TextDim    = Color.FromArgb(148, 163, 184);
    private static readonly Color Green      = Color.FromArgb(34, 197, 94);
    private static readonly Color GreenDark  = Color.FromArgb(21, 128, 61);

    private static readonly Color[] ServerColors =
    {
        Color.FromArgb(99, 102, 241),   // Indigo
        Color.FromArgb(236, 72, 153),   // Pink
        Color.FromArgb(245, 158, 11),   // Orange
    };

    private Font _fontTitle   = null!;
    private Font _fontHeading = null!;
    private Font _fontBody    = null!;
    private Font _fontSmall   = null!;
    private Font _fontMono    = null!;
    private Font _fontIcon    = null!;

    // ── Layout panels ───────────────────────────────────────────────────────
    private Panel _pnlHeader   = null!;
    private Panel _pnlLeft     = null!;
    private Panel _pnlCenter   = null!;
    private Panel _pnlRight    = null!;
    private Panel _pnlFooter   = null!;

    // ── Stat labels ─────────────────────────────────────────────────────────
    private Label _lblArrived   = null!;
    private Label _lblServed    = null!;
    private Label _lblQueue     = null!;
    private Label _lblAvgWait   = null!;
    private Label _lblAvgSvc    = null!;
    private Label _lblSpeed     = null!;

    // ── Server panels (3) ───────────────────────────────────────────────────
    private ServerPanel[] _serverPanels = null!;

    // ── Queue list ──────────────────────────────────────────────────────────
    private Panel _pnlQueue    = null!;
    private Label _lblQueueHdr = null!;
    private FlowLayoutPanel _flowQueue = null!;

    // ── Log ─────────────────────────────────────────────────────────────────
    private RichTextBox _rtbLog = null!;

    // ── Controls ────────────────────────────────────────────────────────────
    private Button _btnStart = null!;
    private Button _btnStop  = null!;
    private Button _btnReset = null!;
    private TrackBar _trkSpeed = null!;
    private TrackBar _trkArrival = null!;
    private Label _lblArrivalRate = null!;

    // ── Animation state ─────────────────────────────────────────────────────
    private int _animFrame = 0;
    private readonly List<FloatingParticle> _particles = new();
    private readonly Random _rng = new();

    public MainForm()
    {
        InitFonts();
        InitForm();
        BuildLayout();
        WireSimulation();
        WireTimer();
        SpawnParticles();
    }

    // ════════════════════════════════════════════════════════════════════════
    // INIT
    // ════════════════════════════════════════════════════════════════════════

    private void InitFonts()
    {
        _fontTitle   = new Font("Segoe UI", 20f, FontStyle.Bold);
        _fontHeading = new Font("Segoe UI", 11f, FontStyle.Bold);
        _fontBody    = new Font("Segoe UI", 9.5f);
        _fontSmall   = new Font("Segoe UI", 8.5f);
        _fontMono    = new Font("Consolas", 8.5f);
        _fontIcon    = new Font("Segoe UI Emoji", 16f);
    }

    private void InitForm()
    {
        Text            = "Imtiaz Super Store — Queue Simulation";
        Size            = new Size(1280, 820);
        MinimumSize     = new Size(1100, 750);
        BackColor       = BgDeep;
        ForeColor       = TextLight;
        StartPosition   = FormStartPosition.CenterScreen;
        DoubleBuffered  = true;
        Font            = _fontBody;
    }

    // ════════════════════════════════════════════════════════════════════════
    // LAYOUT
    // ════════════════════════════════════════════════════════════════════════

    private void BuildLayout()
    {
        // ── Header ──────────────────────────────────────────────────────────
        _pnlHeader = CreatePanel(BgCard, new Padding(18, 0, 18, 0));
        _pnlHeader.Dock = DockStyle.Top;
        _pnlHeader.Height = 72;
        _pnlHeader.Paint += PaintHeader;
        Controls.Add(_pnlHeader);

        // Title label
        var lblTitle = CreateLabel("🛒  Imtiaz Super Store — Cashier Queue Simulation",
            _fontTitle, TextLight);
        lblTitle.AutoSize = false;
        lblTitle.Size     = new Size(700, 72);
        lblTitle.Location = new Point(14, 0);
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        _pnlHeader.Controls.Add(lblTitle);

        // Control strip on right of header
        BuildControls();

        // ── Footer ──────────────────────────────────────────────────────────
        _pnlFooter = CreatePanel(BgCard, new Padding(0));
        _pnlFooter.Dock   = DockStyle.Bottom;
        _pnlFooter.Height = 36;
        _pnlFooter.Paint += (s, e) => {
            using var b = new SolidBrush(Muted);
            e.Graphics.DrawString(
                "  CS Assignment — Queue Simulation with 3 Servers (FIFO)  |  Built in C# WinForms",
                _fontSmall, b, 10, 10);
        };
        Controls.Add(_pnlFooter);

        // ── Body container ──────────────────────────────────────────────────
        var body = new TableLayoutPanel
        {
            Dock         = DockStyle.Fill,
            BackColor    = BgDeep,
            ColumnCount  = 3,
            RowCount     = 1,
            Padding      = new Padding(10, 8, 10, 8),
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(body);

        // ── Left: Stats ──────────────────────────────────────────────────────
        _pnlLeft = CreatePanel(BgPanel, new Padding(14));
        _pnlLeft.Dock  = DockStyle.Fill;
        BuildStatsPanel(_pnlLeft);
        body.Controls.Add(_pnlLeft, 0, 0);

        // ── Center: Servers + Queue ──────────────────────────────────────────
        _pnlCenter = CreatePanel(BgDeep, new Padding(0));
        _pnlCenter.Dock = DockStyle.Fill;
        BuildCenterPanel(_pnlCenter);
        body.Controls.Add(_pnlCenter, 1, 0);

        // ── Right: Log ───────────────────────────────────────────────────────
        _pnlRight = CreatePanel(BgPanel, new Padding(0));
        _pnlRight.Dock = DockStyle.Fill;
        BuildLogPanel(_pnlRight);
        body.Controls.Add(_pnlRight, 2, 0);
    }

    private void BuildControls()
    {
        // Btn Start
        _btnStart = CreateButton("▶  Start", Green);
        _btnStart.Location = new Point(730, 18);
        _btnStart.Size     = new Size(96, 36);
        _btnStart.Click   += (s, e) => StartSim();
        _pnlHeader.Controls.Add(_btnStart);

        // Btn Stop
        _btnStop = CreateButton("⏸  Pause", Amber);
        _btnStop.Location = new Point(834, 18);
        _btnStop.Size     = new Size(96, 36);
        _btnStop.Enabled  = false;
        _btnStop.Click   += (s, e) => PauseSim();
        _pnlHeader.Controls.Add(_btnStop);

        // Btn Reset
        _btnReset = CreateButton("↺  Reset", Rose);
        _btnReset.Location = new Point(938, 18);
        _btnReset.Size     = new Size(96, 36);
        _btnReset.Click   += (s, e) => ResetSim();
        _pnlHeader.Controls.Add(_btnReset);

        // Speed label
        _lblSpeed = CreateLabel("Speed: 1×", _fontSmall, TextDim);
        _lblSpeed.Location  = new Point(1048, 14);
        _lblSpeed.AutoSize  = false;
        _lblSpeed.Size      = new Size(80, 18);
        _lblSpeed.TextAlign = ContentAlignment.MiddleCenter;
        _pnlHeader.Controls.Add(_lblSpeed);

        // Speed slider
        _trkSpeed = new TrackBar
        {
            Minimum   = 1, Maximum = 10, Value = 1,
            TickFrequency = 1,
            Location  = new Point(1048, 30),
            Size      = new Size(120, 30),
            BackColor = BgCard,
        };
        _trkSpeed.ValueChanged += (s, e) =>
        {
            _simSpeed = _trkSpeed.Value;
            _lblSpeed.Text = $"Speed: {_simSpeed}×";
        };
        _pnlHeader.Controls.Add(_trkSpeed);

        // Arrival label
        _lblArrivalRate = CreateLabel("Arrival: 5s", _fontSmall, TextDim);
        _lblArrivalRate.Location  = new Point(1178, 14);
        _lblArrivalRate.AutoSize  = false;
        _lblArrivalRate.Size      = new Size(80, 18);
        _lblArrivalRate.TextAlign = ContentAlignment.MiddleCenter;
        _pnlHeader.Controls.Add(_lblArrivalRate);

        // Arrival slider
        _trkArrival = new TrackBar
        {
            Minimum   = 2, Maximum = 15, Value = 5,
            TickFrequency = 1,
            Location  = new Point(1178, 30),
            Size      = new Size(90, 30),
            BackColor = BgCard,
        };
        _trkArrival.ValueChanged += (s, e) =>
        {
            _sim.ArrivalRateSeconds = _trkArrival.Value;
            _lblArrivalRate.Text = $"Arrival: {_trkArrival.Value}s";
        };
        _pnlHeader.Controls.Add(_trkArrival);
    }

    private void BuildStatsPanel(Panel parent)
    {
        int y = 0;
        void AddSection(string title)
        {
            var lbl = CreateLabel(title, _fontHeading, Teal);
            lbl.Location  = new Point(0, y);
            lbl.AutoSize  = false;
            lbl.Size      = new Size(212, 24);
            parent.Controls.Add(lbl);
            y += 28;

            // divider
            var div = new Panel { BackColor = Color.FromArgb(40, 255, 255, 255),
                Location = new Point(0, y), Size = new Size(212, 1) };
            parent.Controls.Add(div);
            y += 10;
        }

        Label AddStat(string caption, string val, Color col)
        {
            var cap = CreateLabel(caption, _fontSmall, TextDim);
            cap.Location = new Point(0, y);
            cap.AutoSize = false;
            cap.Size     = new Size(212, 18);
            parent.Controls.Add(cap);
            y += 20;

            var v = CreateLabel(val, new Font("Segoe UI", 22f, FontStyle.Bold), col);
            v.Location  = new Point(0, y);
            v.AutoSize  = false;
            v.Size      = new Size(212, 38);
            v.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(v);
            y += 44;
            return v;
        }

        AddSection("📊  Statistics");
        _lblArrived  = AddStat("Total Customers Arrived",   "0", TextLight);
        _lblServed   = AddStat("Total Customers Served",    "0", Green);
        _lblQueue    = AddStat("Currently in Queue",        "0", Amber);

        y += 6;
        AddSection("⏱  Timing (seconds)");
        _lblAvgWait  = AddStat("Avg. Wait Time",            "0.0s", Sky);
        _lblAvgSvc   = AddStat("Avg. Service Time",         "0.0s", Color.FromArgb(167, 139, 250));

        y += 6;
        AddSection("🏪  Server Throughput");

        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            var cap = CreateLabel($"Server {(char)('A' + i)}", _fontSmall, TextDim);
            cap.Location = new Point(0, y);
            cap.AutoSize = false;
            cap.Size     = new Size(212, 18);
            parent.Controls.Add(cap);
            y += 20;

            var v = CreateLabel("0 customers", _fontBody, ServerColors[idx]);
            v.Name     = $"srvThroughput{idx}";
            v.Location = new Point(0, y);
            v.AutoSize = false;
            v.Size     = new Size(212, 22);
            parent.Controls.Add(v);
            y += 28;
        }
    }

    private void BuildCenterPanel(Panel parent)
    {
        var layout = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            RowCount    = 2,
            ColumnCount = 1,
            BackColor   = BgDeep,
            Padding     = new Padding(6),
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        parent.Controls.Add(layout);

        // ── Servers row ──────────────────────────────────────────────────────
        var serversRow = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 3,
            RowCount    = 1,
            BackColor   = BgDeep,
            Padding     = new Padding(0, 0, 0, 6),
        };
        for (int i = 0; i < 3; i++)
            serversRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        serversRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(serversRow, 0, 0);

        _serverPanels = new ServerPanel[3];
        for (int i = 0; i < 3; i++)
        {
            var sp = new ServerPanel(_sim.Servers[i], ServerColors[i], _fontHeading, _fontBody, _fontSmall);
            sp.Dock = DockStyle.Fill;
            sp.Margin = new Padding(4);
            serversRow.Controls.Add(sp, i, 0);
            _serverPanels[i] = sp;
        }

        // ── Queue panel ──────────────────────────────────────────────────────
        var queueOuter = CreatePanel(BgCard, new Padding(12, 10, 12, 10));
        queueOuter.Dock  = DockStyle.Fill;
        queueOuter.Margin = new Padding(4);
        layout.Controls.Add(queueOuter, 0, 1);

        _lblQueueHdr = CreateLabel("🕐  Waiting Queue  (0)", _fontHeading, Amber);
        _lblQueueHdr.Location  = new Point(12, 10);
        _lblQueueHdr.AutoSize  = true;
        queueOuter.Controls.Add(_lblQueueHdr);

        _flowQueue = new FlowLayoutPanel
        {
            Location         = new Point(12, 38),
            FlowDirection    = FlowDirection.LeftToRight,
            WrapContents     = true,
            BackColor        = BgCard,
            AutoScroll       = true,
            BorderStyle      = BorderStyle.None,
        };
        _flowQueue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        queueOuter.Controls.Add(_flowQueue);

        queueOuter.Resize += (s, e) =>
        {
            _flowQueue.Size = new Size(
                queueOuter.ClientSize.Width - 24,
                queueOuter.ClientSize.Height - 50);
        };
    }

    private void BuildLogPanel(Panel parent)
    {
        var hdr = CreateLabel("📋  Event Log", _fontHeading, Sky);
        hdr.Dock = DockStyle.Top;
        hdr.Height = 36;
        hdr.Padding = new Padding(12, 8, 0, 0);
        parent.Controls.Add(hdr);

        _rtbLog = new RichTextBox
        {
            Dock       = DockStyle.Fill,
            BackColor  = BgDeep,
            ForeColor  = TextLight,
            Font       = _fontMono,
            ReadOnly   = true,
            BorderStyle= BorderStyle.None,
            ScrollBars = RichTextBoxScrollBars.Vertical,
            WordWrap   = true,
            Padding    = new Padding(8),
        };
        parent.Controls.Add(_rtbLog);
    }

    // ════════════════════════════════════════════════════════════════════════
    // SIMULATION WIRING
    // ════════════════════════════════════════════════════════════════════════

    private void WireSimulation()
    {
        _sim.CustomerArrived += c =>
        {
            AppendLog($"🛒 {c.Name} arrived (#{c.Id})", Amber);
        };

        _sim.CustomerServed += (c, srv) =>
        {
            AppendLog($"✅ {c.Name} → {srv.Name} (wait: {c.WaitTime:0.0}s)", Green);
        };

        _sim.CustomerCompleted += c =>
        {
            AppendLog($"🏁 {c.Name} done  (total: {c.TotalTime:0.0}s)", Sky);
        };

        _sim.SimulationTick += RefreshUI;
    }

    private void WireTimer()
    {
        _timer.Interval = 100; // 100ms real-time
        _timer.Tick += (s, e) =>
        {
            _animFrame++;
            _sim.Tick(_simSpeed * 0.1); // each tick = speed * 0.1 sim-seconds
            AnimateParticles();
            _pnlHeader.Invalidate();
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // UI REFRESH
    // ════════════════════════════════════════════════════════════════════════

    private void RefreshUI()
    {
        if (InvokeRequired) { Invoke(RefreshUI); return; }

        // Stats
        _lblArrived.Text = _sim.TotalArrived.ToString();
        _lblServed.Text  = _sim.TotalServed.ToString();
        _lblQueue.Text   = _sim.QueueLength.ToString();
        _lblQueue.ForeColor = _sim.QueueLength > 5 ? Rose : (_sim.QueueLength > 0 ? Amber : Green);
        _lblAvgWait.Text = $"{_sim.AverageWaitTime:0.0}s";
        _lblAvgSvc.Text  = $"{_sim.AverageServiceTime:0.0}s";

        // Server throughput labels
        for (int i = 0; i < 3; i++)
        {
            var lbl = _pnlLeft.Controls[$"srvThroughput{i}"] as Label;
            if (lbl != null)
                lbl.Text = $"{_sim.Servers[i].CustomersServed} customers";
        }

        // Server panels
        foreach (var sp in _serverPanels)
            sp.Invalidate();

        // Queue chips
        _flowQueue.SuspendLayout();
        _flowQueue.Controls.Clear();

        var qList = _sim.WaitingQueue.ToArray();
        _lblQueueHdr.Text = $"🕐  Waiting Queue  ({qList.Length})";

        foreach (var c in qList)
        {
            var chip = new QueueChip(c, _fontSmall);
            _flowQueue.Controls.Add(chip);
        }
        _flowQueue.ResumeLayout();
    }

    private void AppendLog(string msg, Color col)
    {
        if (InvokeRequired) { Invoke(() => AppendLog(msg, col)); return; }
        _rtbLog.SelectionStart  = _rtbLog.TextLength;
        _rtbLog.SelectionLength = 0;
        _rtbLog.SelectionColor  = col;
        _rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}]  {msg}\n");
        _rtbLog.SelectionColor  = TextLight;
        _rtbLog.ScrollToCaret();
    }

    // ════════════════════════════════════════════════════════════════════════
    // CONTROLS
    // ════════════════════════════════════════════════════════════════════════

    private void StartSim()
    {
        if (!_sim.AllCustomers.Any()) // fresh start
        {
            _sim.ArrivalRateSeconds = _trkArrival.Value;
            _sim.Start();
            AppendLog("━━━ Simulation Started ━━━", Teal);
        }
        _timer.Start();
        _btnStart.Enabled = false;
        _btnStop.Enabled  = true;
    }

    private void PauseSim()
    {
        _timer.Stop();
        _btnStart.Text    = "▶  Resume";
        _btnStart.Enabled = true;
        _btnStop.Enabled  = false;
        AppendLog("━━━ Simulation Paused ━━━", Amber);
    }

    private void ResetSim()
    {
        _timer.Stop();
        _sim.Reset();
        _flowQueue.Controls.Clear();
        _rtbLog.Clear();
        _lblArrived.Text = "0"; _lblServed.Text = "0"; _lblQueue.Text = "0";
        _lblAvgWait.Text = "0.0s"; _lblAvgSvc.Text = "0.0s";
        for (int i = 0; i < 3; i++)
        {
            var lbl = _pnlLeft.Controls[$"srvThroughput{i}"] as Label;
            if (lbl != null) lbl.Text = "0 customers";
            _serverPanels[i].Invalidate();
        }
        _btnStart.Text    = "▶  Start";
        _btnStart.Enabled = true;
        _btnStop.Enabled  = false;
        _lblQueueHdr.Text = "🕐  Waiting Queue  (0)";
        AppendLog("━━━ Reset ━━━", Rose);
    }

    // ════════════════════════════════════════════════════════════════════════
    // PARTICLES & PAINTING
    // ════════════════════════════════════════════════════════════════════════

    private void SpawnParticles()
    {
        for (int i = 0; i < 30; i++)
            _particles.Add(new FloatingParticle(_rng, Width, Height));
    }

    private void AnimateParticles()
    {
        foreach (var p in _particles)
            p.Update(_rng, Width, Height);
    }

    private void PaintHeader(object? s, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // gradient background
        using var bg = new LinearGradientBrush(
            _pnlHeader.ClientRectangle,
            Color.FromArgb(28, 40, 60),
            Color.FromArgb(18, 28, 48),
            LinearGradientMode.Horizontal);
        g.FillRectangle(bg, _pnlHeader.ClientRectangle);

        // bottom border glow
        using var glow = new LinearGradientBrush(
            new Rectangle(0, _pnlHeader.Height - 3, _pnlHeader.Width, 3),
            Color.Transparent, Teal, LinearGradientMode.Horizontal);
        g.FillRectangle(glow, 0, _pnlHeader.Height - 2, _pnlHeader.Width, 2);

        // subtle dots
        foreach (var p in _particles.Take(8))
        {
            int px = (int)(p.X * _pnlHeader.Width);
            int py = (int)(p.Y * _pnlHeader.Height);
            using var b = new SolidBrush(Color.FromArgb((int)(p.Alpha * 60), Teal));
            g.FillEllipse(b, px, py, (int)(p.Size * 1.5f), (int)(p.Size * 1.5f));
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // HELPERS
    // ════════════════════════════════════════════════════════════════════════

    private static Panel CreatePanel(Color bg, Padding pad)
        => new DoubleBufferedPanel { BackColor = bg, Padding = pad };

    private static Label CreateLabel(string text, Font font, Color fg)
        => new() { Text = text, Font = font, ForeColor = fg, BackColor = Color.FromArgb(22, 32, 50), AutoSize = true };

    private Button CreateButton(string text, Color accent)
    {
        var b = new Button
        {
            Text      = text,
            Font      = _fontBody,
            BackColor = Color.FromArgb(40, accent),
            ForeColor = accent,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand,
        };
        b.FlatAppearance.BorderColor     = Color.FromArgb(120, accent);
        b.FlatAppearance.BorderSize      = 1;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, accent);
        b.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, accent);
        return b;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fontTitle.Dispose(); _fontHeading.Dispose(); _fontBody.Dispose();
            _fontSmall.Dispose(); _fontMono.Dispose(); _fontIcon.Dispose();
            _timer.Dispose();
        }
        base.Dispose(disposing);
    }
}

internal class DoubleBufferedPanel : Panel
{
    public DoubleBufferedPanel() { DoubleBuffered = true; }
}