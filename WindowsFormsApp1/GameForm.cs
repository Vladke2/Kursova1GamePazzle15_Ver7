using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Puzzle15
{
    public class GameForm : BaseStyledForm
    {
        private GameEngine engine;
        private Button[,] buttons;
        private int size;
        private Panel titleBar;
        private Label labelTitle;
        private TableLayoutPanel gameGrid;

        private Panel statsPanel;
        private PictureBox statsBox;
        private Button btnPause;
        private Button btnAutoSolve;
        private Button btnUndo;
        private Panel pausePanel;
        private Label lblPauseMsg;

        private Timer uiTimer;
        private Stopwatch gameStopwatch;
        private int baseTimeMs = 0;

        private Timer autoTimer;
        private bool isPaused = false;
        private bool isAutoSolving = false;
        private List<Point> autoSolutionPath = null;
        private string lastStatsText = "";

        public GameForm(int size, bool loadSave = false)
        {
            this.size = size;
            engine = new GameEngine(size);
            gameStopwatch = new Stopwatch();

            if (loadSave && UserManager.CurrentUser != null)
            {
                engine.LoadState(UserManager.CurrentUser.SavedMoves, UserManager.CurrentUser.SavedBoard);
                baseTimeMs = UserManager.CurrentUser.SavedTime;
            }

            if (!loadSave && UserManager.CurrentUser != null && UserManager.CurrentUser.Name != "Гість" && UserManager.CurrentUser.Name != "Guest")
            {
                string sKey = size.ToString();
                if (UserManager.CurrentUser.StartedPerSize == null) UserManager.CurrentUser.StartedPerSize = new Dictionary<string, int>();
                if (!UserManager.CurrentUser.StartedPerSize.ContainsKey(sKey)) UserManager.CurrentUser.StartedPerSize[sKey] = 0;
                UserManager.CurrentUser.StartedPerSize[sKey]++;
                UserManager.SaveUsers();
            }

            buttons = new Button[size, size];
            this.DoubleBuffered = true;

            InitializeCustomUI();
            UpdateUITexts();
            UpdateUI();
            UpdateStats();

            uiTimer = new Timer { Interval = 40 };
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();

            gameStopwatch.Start();

            autoTimer = new Timer { Interval = 120 };
            autoTimer.Tick += AutoTimer_Tick;
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(550, 700);
            this.MinimumSize = new Size(550, 700);
            this.Padding = new Padding(4);

            this.MaximumSize = Screen.FromHandle(this.Handle).WorkingArea.Size;
            this.LocationChanged += (s, e) => this.MaximumSize = Screen.FromHandle(this.Handle).WorkingArea.Size;

            titleBar = new Panel { Height = 40, Dock = DockStyle.Top, BackColor = Color.FromArgb(45, 45, 48) };
            labelTitle = new Label { ForeColor = Color.White, Font = new Font("Segoe UI", 10), Location = new Point(10, 10), AutoSize = true };
            titleBar.Controls.Add(labelTitle);
            AddFullWindowButtons(titleBar, BtnClose_Click);
            SetupDrag(titleBar);
            SetupDrag(labelTitle);

            statsPanel = new Panel { Width = this.ClientSize.Width, Height = 45, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(45, 45, 48) };

            btnUndo = CreateButton(statsPanel.Width - 90, 0, 90, 45, BtnUndo_Click);
            btnUndo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;

            btnPause = CreateButton(statsPanel.Width - 180, 0, 90, 45, TogglePause);
            btnPause.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;

            btnAutoSolve = CreateButton(statsPanel.Width - 290, 0, 110, 45, BtnAutoSolve_Click);
            btnAutoSolve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnAutoSolve.BackColor = Accent;
            btnAutoSolve.ForeColor = Color.White;
            btnAutoSolve.Font = new Font("Segoe UI", 8, FontStyle.Bold);

            statsBox = new PictureBox { Size = new Size(statsPanel.Width - 290, 45), Location = Point.Empty, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.FromArgb(45, 45, 48) };
            statsBox.Paint += StatsBox_Paint;
            statsBox.Resize += (s, e) => { if (statsBox != null && !statsBox.IsDisposed) statsBox.Invalidate(); };

            statsPanel.Controls.AddRange(new Control[] { statsBox, btnAutoSolve, btnPause, btnUndo });

            gameGrid = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), RowCount = size, ColumnCount = size };
            typeof(TableLayoutPanel).InvokeMember("DoubleBuffered", System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, gameGrid, new object[] { true });

            gameGrid.Resize += (s, e) => {
                if (size == 0 || buttons == null) return;
                float newSize = Math.Max(8f, Math.Min(48f, (gameGrid.Height / size) * 0.25f));
                Font newFont = new Font("Segoe UI", newSize, FontStyle.Bold);
                for (int r = 0; r < size; r++) for (int c = 0; c < size; c++) if (buttons[r, c] != null) buttons[r, c].Font = newFont;
            };

            float percent = 100f / size;
            int tileMargin = size <= 5 ? 3 : (size <= 7 ? 2 : 1);

            for (int i = 0; i < size; i++)
            {
                gameGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));
                gameGrid.RowStyles.Add(new RowStyle(SizeType.Percent, percent));
            }

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    buttons[i, j] = new Button { Dock = DockStyle.Fill, Margin = new Padding(tileMargin), FlatStyle = FlatStyle.Flat, Tag = new Point(i, j) };
                    buttons[i, j].FlatAppearance.BorderSize = 0;
                    buttons[i, j].Click += Button_Click;
                    buttons[i, j].MouseEnter += Button_MouseEnter;
                    buttons[i, j].MouseEnter += Tile_MouseEnterVisibilityFix;
                    buttons[i, j].MouseLeave += Tile_MouseLeaveVisibilityFix;
                    gameGrid.Controls.Add(buttons[i, j], j, i);
                }
            }

            pausePanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(32, 32, 32), Visible = false };
            lblPauseMsg = new Label { ForeColor = Color.Gray, Font = new Font("Segoe UI", 20, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            pausePanel.Controls.Add(lblPauseMsg);

            this.Controls.AddRange(new Control[] { pausePanel, gameGrid, titleBar, statsPanel });
            pausePanel.BringToFront();
        }

        private Color GetTileColor(int val)
        {
            if (val == 0) return BaseStyledForm.TileEmpty;
            int targetR = (val - 1) / size, targetC = (val - 1) % size;
            float u = size > 1 ? (float)targetC / (size - 1) : 0, v = size > 1 ? (float)targetR / (size - 1) : 0;
            int r = (int)Math.Max(0, Math.Min(255, (1 - v) * ((1 - u) * 46 + u * 249) + v * ((1 - u) * 21 + u * 198)));
            int g = (int)Math.Max(0, Math.Min(255, (1 - v) * ((1 - u) * 125 + u * 168) + v * ((1 - u) * 101 + u * 40)));
            int b = (int)Math.Max(0, Math.Min(255, (1 - v) * ((1 - u) * 50 + u * 37) + v * ((1 - u) * 192 + u * 40)));
            return Color.FromArgb(r, g, b);
        }

        private void UiTimer_Tick(object sender, EventArgs e) => UpdateStats();

        private void StatsBox_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(BaseStyledForm.PanelBack);
            using (Font f = new Font("Consolas", 10, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, lastStatsText, f, statsBox.ClientRectangle, BaseStyledForm.TextPrimary, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            if (UserManager.IsSpeedrunMode && !isPaused && !isAutoSolving) Button_Click(sender, e);
        }

        private void Tile_MouseEnterVisibilityFix(object sender, EventArgs e)
        {
            if (!SettingsForm.IsGradientEnabled && !isPaused && !isAutoSolving)
            {
                Button btn = (Button)sender;
                if (BaseStyledForm.IsLightTheme)
                {
                    btn.BackColor = Color.FromArgb(100, 100, 100);
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(BaseStyledForm.TileNormal, 0.15f);
                    btn.ForeColor = Color.White;
                }
            }
        }

        private void Tile_MouseLeaveVisibilityFix(object sender, EventArgs e)
        {
            if (!SettingsForm.IsGradientEnabled) UpdateUI();
        }

        private void UpdateUITexts()
        {
            labelTitle.Text = LocalizationManager.Get("GameTitle") + " (" + size + "x" + size + ")";
            btnPause.Text = isPaused ? LocalizationManager.Get("ResumeBtn") : LocalizationManager.Get("PauseBtn");
            btnAutoSolve.Text = LocalizationManager.Get("AutoSolveBtn");
            lblPauseMsg.Text = LocalizationManager.Get("PauseOverlay");
            btnUndo.Text = LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian ? "НАЗАД" : "UNDO";

            btnPause.BackColor = BaseStyledForm.ButtonNormal;
            btnPause.ForeColor = BaseStyledForm.TextPrimary;
            btnUndo.BackColor = BaseStyledForm.ButtonNormal;
            btnUndo.ForeColor = BaseStyledForm.TextPrimary;

            UpdateStats();
        }

        private void TogglePause(object sender, EventArgs e)
        {
            if (isAutoSolving) return;
            isPaused = !isPaused;
            if (isPaused)
            {
                gameStopwatch.Stop(); uiTimer.Stop(); pausePanel.Visible = true;
                btnPause.Text = LocalizationManager.Get("ResumeBtn");
                btnPause.BackColor = BaseStyledForm.Accent; btnPause.ForeColor = Color.White;
            }
            else
            {
                gameStopwatch.Start(); uiTimer.Start(); pausePanel.Visible = false;
                btnPause.Text = LocalizationManager.Get("PauseBtn");
                btnPause.BackColor = BaseStyledForm.ButtonNormal; btnPause.ForeColor = BaseStyledForm.TextPrimary;
            }
        }

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            if (isPaused || isAutoSolving || engine.History.Count == 0) return;
            Point lastPos = engine.History[engine.History.Count - 1];
            engine.History.RemoveAt(engine.History.Count - 1);
            engine.ReverseMove(lastPos.X, lastPos.Y);
            UpdateUI(); UpdateStats();
        }

        private async void BtnAutoSolve_Click(object sender, EventArgs e)
        {
            if (isAutoSolving || isPaused || engine.CheckWin()) return;
            isAutoSolving = true; gameStopwatch.Stop(); uiTimer.Stop();
            btnPause.Enabled = false; btnUndo.Enabled = false;
            btnAutoSolve.BackColor = Color.FromArgb(180, 120, 0); btnAutoSolve.Text = "ДУМАЮ...";

            autoSolutionPath = await Task.Run(() => engine.SolveAStar());
            if (this.IsDisposed || !this.Visible) return;

            if (autoSolutionPath == null)
            {
                isAutoSolving = false; btnPause.Enabled = true; btnUndo.Enabled = true;
                btnAutoSolve.BackColor = BaseStyledForm.Accent; btnAutoSolve.Text = LocalizationManager.Get("AutoSolveBtn");
                gameStopwatch.Start(); uiTimer.Start();
                CustomMessageForm.Show("Позиція занадто складна для ідеального алгоритму. Зробіть пару ходів власноруч!", "Алгоритм не впорався");
                return;
            }
            btnAutoSolve.BackColor = Color.FromArgb(180, 50, 50); btnAutoSolve.Text = LocalizationManager.Get("AutoSolveBtn");
            autoTimer.Start();
        }

        private void AutoTimer_Tick(object sender, EventArgs e)
        {
            if (autoSolutionPath != null && autoSolutionPath.Count > 0)
            {
                Point nextMove = autoSolutionPath[0]; autoSolutionPath.RemoveAt(0);
                engine.TryMove(nextMove.X, nextMove.Y);
                UpdateUI(); UpdateStats();
            }
            else { autoTimer.Stop(); CheckVictoryLogic(); }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (isPaused || isAutoSolving) return;
            Point p = (Point)((Button)sender).Tag;
            if (engine.TryMove(p.X, p.Y))
            {
                UpdateUI(); UpdateStats();
                if (engine.CheckWin()) CheckVictoryLogic();
            }
        }

        private void CheckVictoryLogic()
        {
            gameStopwatch.Stop(); uiTimer.Stop();
            int totalMs = baseTimeMs + (int)gameStopwatch.ElapsedMilliseconds;
            TimeSpan ts = TimeSpan.FromMilliseconds(totalMs);
            string timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            DialogResult result;

            if (isAutoSolving)
            {
                isAutoSolving = false; btnPause.Enabled = true; btnUndo.Enabled = true; btnAutoSolve.BackColor = BaseStyledForm.Accent;
                if (UserManager.CurrentUser != null) { UserManager.CurrentUser.HasSavedGame = false; UserManager.SaveUsers(); }
                result = new VictoryForm(LocalizationManager.Get("SuccessTitle"), LocalizationManager.Get("AutoSolveComplete")).ShowDialog(this);
            }
            else
            {
                if (UserManager.CurrentUser != null)
                {
                    bool recordUpdated = false;
                    if (UserManager.CurrentUser.BestMoves == 0 || engine.Moves < UserManager.CurrentUser.BestMoves) { UserManager.CurrentUser.BestMoves = engine.Moves; recordUpdated = true; }
                    if (UserManager.CurrentUser.BestTime == 0 || totalMs < UserManager.CurrentUser.BestTime) { UserManager.CurrentUser.BestTime = totalMs; recordUpdated = true; }

                    string sizeKey = size.ToString();
                    if (UserManager.CurrentUser.WinsPerSize == null) UserManager.CurrentUser.WinsPerSize = new Dictionary<string, int>();
                    if (UserManager.CurrentUser.BestTimePerSize == null) UserManager.CurrentUser.BestTimePerSize = new Dictionary<string, int>();
                    if (UserManager.CurrentUser.BestMovesPerSize == null) UserManager.CurrentUser.BestMovesPerSize = new Dictionary<string, int>();

                    if (!UserManager.CurrentUser.WinsPerSize.ContainsKey(sizeKey)) UserManager.CurrentUser.WinsPerSize[sizeKey] = 0;
                    UserManager.CurrentUser.WinsPerSize[sizeKey]++; recordUpdated = true;

                    if (!UserManager.CurrentUser.BestTimePerSize.ContainsKey(sizeKey) || totalMs < UserManager.CurrentUser.BestTimePerSize[sizeKey]) { UserManager.CurrentUser.BestTimePerSize[sizeKey] = totalMs; recordUpdated = true; }
                    if (!UserManager.CurrentUser.BestMovesPerSize.ContainsKey(sizeKey) || engine.Moves < UserManager.CurrentUser.BestMovesPerSize[sizeKey]) { UserManager.CurrentUser.BestMovesPerSize[sizeKey] = engine.Moves; recordUpdated = true; }

                    UserManager.CurrentUser.HasSavedGame = false;
                    if (recordUpdated) UserManager.SaveUsers();
                }
                SoundManager.PlayWin();
                result = new VictoryForm(LocalizationManager.Get("VicTitle"), string.Format(LocalizationManager.Get("VicMsg"), timeStr, engine.Moves)).ShowDialog(this);
            }

            if (result == DialogResult.Abort) this.Close();
            else
            {
                baseTimeMs = 0; gameStopwatch.Restart(); uiTimer.Start(); engine.StartNewGame();
                if (UserManager.CurrentUser != null && UserManager.CurrentUser.Name != "Гість" && UserManager.CurrentUser.Name != "Guest")
                {
                    string sKey = size.ToString();
                    if (UserManager.CurrentUser.StartedPerSize == null) UserManager.CurrentUser.StartedPerSize = new Dictionary<string, int>();
                    if (!UserManager.CurrentUser.StartedPerSize.ContainsKey(sKey)) UserManager.CurrentUser.StartedPerSize[sKey] = 0;
                    UserManager.CurrentUser.StartedPerSize[sKey]++; UserManager.SaveUsers();
                }
                UpdateUI(); UpdateStats();
            }
        }

        private void UpdateUI()
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    int val = engine.GetValue(i, j);
                    if (val == 0) { buttons[i, j].Text = ""; buttons[i, j].Visible = false; }
                    else
                    {
                        buttons[i, j].Text = val.ToString(); buttons[i, j].Visible = true;
                        bool isCorrect = (val == i * size + j + 1);

                        if (SettingsForm.IsGradientEnabled) { buttons[i, j].BackColor = GetTileColor(val); buttons[i, j].ForeColor = Color.White; }
                        else { buttons[i, j].BackColor = isCorrect ? BaseStyledForm.TileCorrect : BaseStyledForm.TileNormal; buttons[i, j].ForeColor = BaseStyledForm.TextPrimary; }

                        if (isCorrect) { buttons[i, j].FlatAppearance.BorderSize = 3; buttons[i, j].FlatAppearance.BorderColor = Color.FromArgb(0, 200, 100); }
                        else buttons[i, j].FlatAppearance.BorderSize = 0;
                    }
                }
            }
        }

        private void UpdateStats()
        {
            int totalMs = baseTimeMs + (int)gameStopwatch.ElapsedMilliseconds;
            TimeSpan ts = TimeSpan.FromMilliseconds(totalMs);
            string timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            string currentText = string.Format(LocalizationManager.Get("StatsFmt"), engine.Moves, timeStr);
            if (currentText != lastStatsText) { lastStatsText = currentText; if (statsBox != null && !statsBox.IsDisposed) statsBox.Invalidate(); }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (autoTimer != null) autoTimer.Stop(); if (uiTimer != null) uiTimer.Stop(); if (gameStopwatch != null) gameStopwatch.Stop();
            isAutoSolving = false; base.OnFormClosing(e);
            if (UserManager.CurrentUser != null)
            {
                if (!engine.CheckWin())
                {
                    UserManager.CurrentUser.HasSavedGame = true; UserManager.CurrentUser.SavedSize = size;
                    UserManager.CurrentUser.SavedMoves = engine.Moves; UserManager.CurrentUser.SavedTime = baseTimeMs + (int)gameStopwatch.ElapsedMilliseconds;
                    UserManager.CurrentUser.SavedBoard = engine.GetFlatBoard();
                }
                UserManager.SaveUsers();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x84)
            {
                Point pt = PointToClient(new Point((int)(m.LParam.ToInt64() & 0xFFFF), (int)((m.LParam.ToInt64() & 0xFFFF0000) >> 16)));
                int b = 5;
                if (pt.X <= b && pt.Y <= b) { m.Result = (IntPtr)13; return; }
                if (pt.X >= ClientSize.Width - b && pt.Y <= b) { m.Result = (IntPtr)14; return; }
                if (pt.X <= b && pt.Y >= ClientSize.Height - b) { m.Result = (IntPtr)16; return; }
                if (pt.X >= ClientSize.Width - b && pt.Y >= ClientSize.Height - b) { m.Result = (IntPtr)17; return; }
                if (pt.X <= b) { m.Result = (IntPtr)10; return; }
                if (pt.X >= ClientSize.Width - b) { m.Result = (IntPtr)11; return; }
                if (pt.Y <= b) { m.Result = (IntPtr)12; return; }
                if (pt.Y >= ClientSize.Height - b) { m.Result = (IntPtr)15; return; }
            }
            base.WndProc(ref m);
        }
    }
}