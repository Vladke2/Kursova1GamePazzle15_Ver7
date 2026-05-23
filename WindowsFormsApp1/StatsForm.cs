using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class StatsForm : BaseStyledForm
    {
        private Label lblTitle, lblStatsDisplay;
        private Button btnPersonal, btnGlobal, btnCloseBottom;

        public StatsForm()
        {
            this.Size = new Size(400, 450);

            if (UserManager.AllUsers == null || UserManager.AllUsers.Count == 0) try { UserManager.LoadUsers(); } catch { }

            Panel titleBar = new Panel { Height = 40, Dock = DockStyle.Top, BackColor = Color.FromArgb(45, 45, 48) };
            lblTitle = new Label { ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            titleBar.Controls.Add(lblTitle);
            AddMinimizeCloseButtons(titleBar, (s, e) => this.Close());
            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            btnPersonal = CreateButton(20, 50, 170, 35, BtnPersonal_Click);
            btnGlobal = CreateButton(210, 50, 170, 35, BtnGlobal_Click);

            Panel pnlStatsScroll = new Panel { Location = new Point(20, 100), Size = new Size(360, 280), AutoScroll = true, BackColor = Color.Transparent };

            lblStatsDisplay = CreateLabel(0, 0);
            lblStatsDisplay.MaximumSize = new Size(340, 0);
            lblStatsDisplay.Font = new Font("Consolas", 10, FontStyle.Regular);
            lblStatsDisplay.Padding = new Padding(10);
            lblStatsDisplay.ForeColor = TextPrimary;
            pnlStatsScroll.Controls.Add(lblStatsDisplay);

            btnCloseBottom = CreateButton(140, 395, 120, 35, (s, e) => this.Close());

            contentPanel.Controls.AddRange(new Control[] { btnPersonal, btnGlobal, pnlStatsScroll, btnCloseBottom });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();

            UpdateUITexts();
            ShowPersonalStats();
        }

        private void BtnPersonal_Click(object sender, EventArgs e) => ShowPersonalStats();
        private void BtnGlobal_Click(object sender, EventArgs e) => ShowGlobalStats();

        private void ShowPersonalStats()
        {
            btnPersonal.BackColor = Accent;
            btnPersonal.ForeColor = Color.White;
            btnGlobal.BackColor = ButtonNormal;
            btnGlobal.ForeColor = TextPrimary;

            if (UserManager.CurrentUser == null || UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest")
            {
                lblStatsDisplay.Text = LocalizationManager.Get("NoStats");
                return;
            }

            string timeStr = "--:--.--";
            if (UserManager.CurrentUser.BestTime > 0)
            {
                TimeSpan ts = TimeSpan.FromMilliseconds(UserManager.CurrentUser.BestTime);
                timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            }

            string movesStr = UserManager.CurrentUser.BestMoves > 0 ? UserManager.CurrentUser.BestMoves.ToString() : "-";
            string stats = string.Format(LocalizationManager.Get("PersonalStatsText"), UserManager.CurrentUser.Name, timeStr, movesStr);

            if (UserManager.CurrentUser.WinsPerSize != null && UserManager.CurrentUser.WinsPerSize.Count > 0)
            {
                bool isUa = LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian;
                string fieldWord = isUa ? "Поле" : "Grid";
                string winWord = isUa ? "Перемог:" : "Wins:";
                string startedWord = isUa ? "Почато:" : "Started:";
                string winRateWord = isUa ? "Вінрейт:" : "Win Rate:";
                string bestTimeWord = isUa ? "Найкр. час:" : "Best time:";
                string bestMovesWord = isUa ? "Мін. ходів:" : "Min moves:";

                List<string> sortedKeys = new List<string>(UserManager.CurrentUser.WinsPerSize.Keys);
                sortedKeys.Sort(delegate (string a, string b) {
                    int ia = 0, ib = 0;
                    int.TryParse(a, out ia);
                    int.TryParse(b, out ib);
                    return ia.CompareTo(ib);
                });

                foreach (string key in sortedKeys)
                {
                    int winCount = UserManager.CurrentUser.WinsPerSize[key];
                    int startedCount = (UserManager.CurrentUser.StartedPerSize != null && UserManager.CurrentUser.StartedPerSize.ContainsKey(key)) ? UserManager.CurrentUser.StartedPerSize[key] : 0;
                    int winRate = startedCount > 0 ? (int)Math.Round((double)winCount / startedCount * 100) : 0;
                    int bestT = (UserManager.CurrentUser.BestTimePerSize != null && UserManager.CurrentUser.BestTimePerSize.ContainsKey(key)) ? UserManager.CurrentUser.BestTimePerSize[key] : 0;
                    int bestM = (UserManager.CurrentUser.BestMovesPerSize != null && UserManager.CurrentUser.BestMovesPerSize.ContainsKey(key)) ? UserManager.CurrentUser.BestMovesPerSize[key] : 0;

                    string tStr = bestT > 0 ? string.Format("{0:D2}:{1:D2}.{2:D2}", TimeSpan.FromMilliseconds(bestT).Minutes, TimeSpan.FromMilliseconds(bestT).Seconds, TimeSpan.FromMilliseconds(bestT).Milliseconds / 10) : "--:--.--";
                    string mStr = bestM > 0 ? bestM.ToString() : "-";

                    stats += $"- {fieldWord} {key}x{key} ({winWord} {winCount} / {startedWord} {startedCount} | {winRateWord} {winRate}%)\n";
                    stats += $"  {bestTimeWord} {tStr} | {bestMovesWord} {mStr}\n\n";
                }
            }
            lblStatsDisplay.Text = stats;
        }

        private void ShowGlobalStats()
        {
            btnGlobal.BackColor = Accent;
            btnGlobal.ForeColor = Color.White;
            btnPersonal.BackColor = ButtonNormal;
            btnPersonal.ForeColor = TextPrimary;

            bool isUa = LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian;
            string globalStats = isUa ? "ГЛОБАЛЬНІ РЕКОРДИ:\n\n" : "GLOBAL RECORDS:\n\n";
            bool hasAnyRecords = false;

            for (int s = 3; s <= 10; s++)
            {
                string sizeKey = s.ToString();
                List<User> validUsers = new List<User>();
                foreach (User u in UserManager.AllUsers)
                {
                    if (u.Name != "Гість" && u.Name != "Guest" && u.BestTimePerSize != null && u.BestTimePerSize.ContainsKey(sizeKey))
                        validUsers.Add(u);
                }

                if (validUsers.Count > 0)
                {
                    hasAnyRecords = true;
                    string fieldWord = isUa ? "Поле" : "Grid";
                    string movesWord = isUa ? "ход." : "moves";

                    validUsers.Sort(delegate (User u1, User u2) { return u1.BestTimePerSize[sizeKey].CompareTo(u2.BestTimePerSize[sizeKey]); });
                    globalStats += $"--- {fieldWord} {sizeKey}x{sizeKey} ---\n";

                    int displayCount = Math.Min(3, validUsers.Count);
                    for (int i = 0; i < displayCount; i++)
                    {
                        int bestT = validUsers[i].BestTimePerSize[sizeKey];
                        TimeSpan ts = TimeSpan.FromMilliseconds(bestT);
                        string timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
                        int bestM = (validUsers[i].BestMovesPerSize != null && validUsers[i].BestMovesPerSize.ContainsKey(sizeKey)) ? validUsers[i].BestMovesPerSize[sizeKey] : 0;

                        globalStats += $"{i + 1}. {validUsers[i].Name.PadRight(12)} {timeStr} | {bestM} {movesWord}\n";
                    }
                    globalStats += "\n";
                }
            }
            if (!hasAnyRecords) globalStats = LocalizationManager.Get("NoStats");
            lblStatsDisplay.Text = globalStats;
        }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("StatsFormTitle");
            btnPersonal.Text = LocalizationManager.Get("TabPersonal");
            btnGlobal.Text = LocalizationManager.Get("TabGlobal");
            btnCloseBottom.Text = LocalizationManager.Get("CloseBtn");
        }
    }
}