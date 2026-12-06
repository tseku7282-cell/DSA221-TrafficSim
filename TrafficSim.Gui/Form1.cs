using TrafficSim;

namespace TrafficSim.Gui;

public partial class Form1 : Form
{
    private readonly System.Windows.Forms.Timer _timer = new();
    private Simulation? _sim;

    private readonly TextBox _txtSeed = new();
    private readonly TrackBar _trkProb = new();
    private readonly Label _lblProbValue = new();
    private readonly NumericUpDown _numGreen = new();
    private readonly NumericUpDown _numYellow = new();
    private readonly ComboBox _cmbDirection = new();
    private readonly Button _btnStartStop = new();
    private readonly Button _btnReset = new();
    private readonly Button _btnAddCar = new();
    private readonly Button _btnAccident = new();
    private readonly Button _btnClearAccident = new();
    private readonly Label _lblStep = new();
    private readonly Label _lblCenterStats = new();
    private readonly Panel[] _dirPanels = new Panel[4];
    private readonly Label[] _dirLabels = new Label[4];
    private readonly int[] _dirQueueCounts = new int[4];

    private readonly string[] _dirNames = { "Хойд", "Зүүн", "Урд", "Баруун" };

    public Form1()
    {
        InitializeComponent();
        BuildUi();
        InitSimulation();

        _timer.Interval = 500;
        _timer.Tick += (_, _) =>
        {
            if (_sim is null) return;
            _sim.StepOnce();
            RefreshView();
        };
    }

    private void BuildUi()
    {
        Text = "Замын хөдөлгөөний симуляц (DSA221 - Хувилбар B)";
        Size = new Size(920, 620);
        BackColor = Color.FromArgb(18, 18, 20);
        ForeColor = Color.White;

        _btnStartStop.Text = "Эхлүүлэх";
        _btnStartStop.Location = new Point(20, 20);
        _btnStartStop.Size = new Size(100, 34);
        _btnStartStop.BackColor = Color.FromArgb(35, 39, 46);
        _btnStartStop.FlatStyle = FlatStyle.Flat;
        _btnStartStop.Click += (_, _) => ToggleTimer();

        _btnReset.Text = "Дахин эхлүүлэх";
        _btnReset.Location = new Point(130, 20);
        _btnReset.Size = new Size(125, 34);
        _btnReset.BackColor = Color.FromArgb(35, 39, 46);
        _btnReset.FlatStyle = FlatStyle.Flat;
        _btnReset.Click += (_, _) => InitSimulation();

        var lblSeed = new Label { Text = "Seed:", Location = new Point(275, 28), AutoSize = true };
        _txtSeed.Text = "42";
        _txtSeed.Location = new Point(320, 24);
        _txtSeed.Size = new Size(80, 28);
        _txtSeed.BackColor = Color.FromArgb(30, 32, 36);
        _txtSeed.ForeColor = Color.White;

        var lblProbTitle = new Label { Text = "Ирэх магадлал:", Location = new Point(20, 68), AutoSize = true };
        _trkProb.Minimum = 0;
        _trkProb.Maximum = 100;
        _trkProb.Value = 38;
        _trkProb.TickFrequency = 10;
        _trkProb.Location = new Point(130, 64);
        _trkProb.Size = new Size(180, 30);
        _trkProb.Scroll += (_, _) =>
        {
            _lblProbValue.Text = (_trkProb.Value / 100.0).ToString("0.00");
        };

        _lblProbValue.Text = "0.38";
        _lblProbValue.Location = new Point(320, 68);
        _lblProbValue.AutoSize = true;

        var lblGreen = new Label { Text = "Ногоон (сек):", Location = new Point(425, 28), AutoSize = true };
        _numGreen.Minimum = 1;
        _numGreen.Maximum = 60;
        _numGreen.Value = 5;
        _numGreen.Location = new Point(515, 24);
        _numGreen.Size = new Size(55, 28);
        _numGreen.ValueChanged += (_, _) => ApplyLightDurations();

        var lblYellow = new Label { Text = "Шар (сек):", Location = new Point(585, 28), AutoSize = true };
        _numYellow.Minimum = 1;
        _numYellow.Maximum = 20;
        _numYellow.Value = 2;
        _numYellow.Location = new Point(660, 24);
        _numYellow.Size = new Size(55, 28);
        _numYellow.ValueChanged += (_, _) => ApplyLightDurations();

        var lblDir = new Label { Text = "Чиглэл / Осол:", Location = new Point(425, 68), AutoSize = true };
        _cmbDirection.Items.AddRange(new object[] { "Хойд", "Зүүн", "Урд", "Баруун" });
        _cmbDirection.SelectedIndex = 3; // Баруун
        _cmbDirection.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbDirection.Location = new Point(530, 64);
        _cmbDirection.Size = new Size(110, 28);
        _cmbDirection.BackColor = Color.FromArgb(30, 32, 36);
        _cmbDirection.ForeColor = Color.White;

        _btnAddCar.Text = "+ Машин";
        _btnAddCar.Location = new Point(650, 62);
        _btnAddCar.Size = new Size(80, 30);
        _btnAddCar.Click += (_, _) =>
        {
            if (_sim is null) return;
            _sim.AddManualCar(_cmbDirection.SelectedIndex);
            RefreshView();
        };

        _btnAccident.Text = "Осол хаах";
        _btnAccident.Location = new Point(738, 62);
        _btnAccident.Size = new Size(80, 30);
        _btnAccident.Click += (_, _) =>
        {
            if (_sim is null) return;
            _sim.RecordAccident(_cmbDirection.SelectedIndex);
            RefreshView();
        };

        _btnClearAccident.Text = "Осол арилгах";
        _btnClearAccident.Location = new Point(738, 22);
        _btnClearAccident.Size = new Size(110, 30);
        _btnClearAccident.Click += (_, _) =>
        {
            _sim?.ResolveLastAccident();
            RefreshView();
        };

        _lblStep.Text = "Алхам: 0";
        _lblStep.Location = new Point(20, 108);
        _lblStep.AutoSize = true;
        _lblStep.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        // 4 чиглэл ба төвийн карт
        Point[] cardLocations =
        {
            new Point(320, 140), // 0: Хойд (дээд)
            new Point(580, 275), // 1: Зүүн (баруун талд)
            new Point(320, 410), // 2: Урд (доод)
            new Point(50, 275)   // 3: Баруун (зүүн талд)
        };

        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            var pnl = new Panel
            {
                Location = cardLocations[i],
                Size = new Size(250, 115),
                BackColor = Color.FromArgb(26, 28, 32),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnl.Paint += (_, e) => DrawCars(e.Graphics, _dirQueueCounts[idx]);

            var lbl = new Label
            {
                Text = _dirNames[i],
                Location = new Point(10, 8),
                Size = new Size(230, 42),
                ForeColor = Color.White
            };

            pnl.Controls.Add(lbl);
            Controls.Add(pnl);
            _dirPanels[i] = pnl;
            _dirLabels[i] = lbl;
        }

        var pnlCenter = new Panel
        {
            Location = new Point(320, 275),
            Size = new Size(250, 115),
            BackColor = Color.FromArgb(28, 30, 35),
            BorderStyle = BorderStyle.FixedSingle
        };
        _lblCenterStats.Text = "Нийт нэвтэрсэн\n0";
        _lblCenterStats.Dock = DockStyle.Fill;
        _lblCenterStats.TextAlign = ContentAlignment.MiddleCenter;
        _lblCenterStats.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        pnlCenter.Controls.Add(_lblCenterStats);

        Controls.AddRange(new Control[]
        {
            _btnStartStop, _btnReset, lblSeed, _txtSeed,
            lblProbTitle, _trkProb, _lblProbValue,
            lblGreen, _numGreen, lblYellow, _numYellow,
            lblDir, _cmbDirection, _btnAddCar, _btnAccident, _btnClearAccident,
            _lblStep, pnlCenter
        });
    }

    private void DrawCars(Graphics g, int count)
    {
        int maxDraw = Math.Min(count, 28);
        using var brush = new SolidBrush(Color.FromArgb(30, 136, 229));
        for (int i = 0; i < maxDraw; i++)
        {
            int col = i % 14;
            int row = i / 14;
            g.FillRectangle(brush, 12 + col * 16, 54 + row * 16, 12, 12);
        }
    }

    private void ApplyLightDurations()
    {
        _sim?.UpdateLightDurations((int)_numGreen.Value, (int)_numYellow.Value);
    }

    private void ToggleTimer()
    {
        if (_timer.Enabled)
        {
            _timer.Stop();
            _btnStartStop.Text = "Эхлүүлэх";
        }
        else
        {
            _timer.Start();
            _btnStartStop.Text = "Зогсоох";
        }
    }

    private void InitSimulation()
    {
        _timer.Stop();
        _btnStartStop.Text = "Эхлүүлэх";

        int seed = int.TryParse(_txtSeed.Text.Trim(), out int s) ? s : 42;
        double prob = _trkProb.Value / 100.0;
        double[] probs = { prob, prob, prob, prob };

        _sim = new Simulation(seed, probs, (int)_numGreen.Value, (int)_numYellow.Value);
        RefreshView();
    }

    private void RefreshView()
    {
        if (_sim is null) return;

        _lblStep.Text = $"Алхам: {_sim.CurrentStep}";
        _lblCenterStats.Text = $"Нийт нэвтэрсэн\n{_sim.GetTotalPassed()}";

        for (int i = 0; i < 4; i++)
        {
            int waiting = _sim.GetWaitingCount(i);
            int passed = _sim.GetPassedCount(i);
            string cong = _sim.GetCongestionLevel(i);
            _dirQueueCounts[i] = waiting;
            _dirLabels[i].Text = $"{_dirNames[i]}  |  Түгжрэл: {cong}\nХүлээж буй: {waiting} · Нэвтэрсэн: {passed}";
            _dirPanels[i].Invalidate();
        }
    }
}