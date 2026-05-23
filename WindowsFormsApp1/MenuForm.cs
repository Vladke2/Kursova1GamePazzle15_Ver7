using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class MenuForm : BaseStyledForm
    {
        private Panel titleBar;
        private Label labelTitle, lblProfile, lblAuthPrompt, lblSizePrompt;
        private NumericUpDown numSize;
        private Button btnContinue, btnNewGame, btnRules, btnStats, btnSettings, btnAuth;

        public MenuForm()
        {
            this.Size = new Size(450, 620);
            this.StartPosition = FormStartPosition.CenterScreen;

            titleBar = new Panel { Height = 40, Dock = DockStyle.Top, BackColor = Color.FromArgb(45, 45, 48) };
            labelTitle = new Label { ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            titleBar.Controls.Add(labelTitle);
            AddFullWindowButtons(titleBar, BtnClose_Click);
            SetupDrag(titleBar);
            SetupDrag(labelTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            lblProfile = CreateLabel(0, 70);
            lblProfile.AutoSize = false;
            lblProfile.Size = new Size(450, 25);
            lblProfile.TextAlign = ContentAlignment.MiddleCenter;
            lblProfile.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblProfile.ForeColor = Accent;

            lblAuthPrompt = CreateLabel(0, 100);
            lblAuthPrompt.AutoSize = false;
            lblAuthPrompt.Size = new Size(450, 20);
            lblAuthPrompt.TextAlign = ContentAlignment.MiddleCenter;

            lblSizePrompt = CreateLabel(0, 150);
            lblSizePrompt.AutoSize = false;
            lblSizePrompt.Size = new Size(450, 20);
            lblSizePrompt.TextAlign = ContentAlignment.MiddleCenter;
            lblSizePrompt.ForeColor = TextPrimary;

            numSize = new NumericUpDown { Location = new Point(100, 180), Size = new Size(250, 30), Minimum = 3, Maximum = 10, Value = 4, Font = new Font("Segoe UI", 12) };

            btnContinue = CreateButton(100, 230, 122, 45, BtnContinue_Click);
            btnContinue.BackColor = Accent;
            btnContinue.ForeColor = Color.White;

            btnNewGame = CreateButton(228, 230, 122, 45, BtnNewGame_Click);
            btnRules = CreateButton(100, 290, 250, 45, BtnRules_Click);
            btnStats = CreateButton(100, 350, 250, 45, BtnStats_Click);
            btnSettings = CreateButton(100, 410, 250, 45, BtnSettings_Click);
            btnAuth = CreateButton(100, 470, 250, 45, BtnAuth_Click);

            contentPanel.Controls.AddRange(new Control[] { lblProfile, lblAuthPrompt, lblSizePrompt, numSize, btnContinue, btnNewGame, btnRules, btnStats, btnSettings, btnAuth });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();

            SoundManager.PlayMenuMusic();
            UpdateUITexts();
        }

        private void BtnClose_Click(object sender, EventArgs e) => Application.Exit();
        private void BtnRules_Click(object sender, EventArgs e) => new RulesForm().ShowDialog(this);
        private void BtnStats_Click(object sender, EventArgs e) => new StatsForm().ShowDialog(this);
        private void BtnSettings_Click(object sender, EventArgs e) { new SettingsForm().ShowDialog(this); UpdateUITexts(); }

        private void BtnContinue_Click(object sender, EventArgs e)
        {
            this.Hide();
            SoundManager.StopMusic();
            new GameForm(UserManager.CurrentUser.SavedSize, true).ShowDialog();
            this.Show();
            SoundManager.PlayMenuMusic();
            UpdateUITexts();
        }

        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            int size = (int)numSize.Value;
            if ((UserManager.CurrentUser == null || UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest") && size > 4)
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrGuestSize"), LocalizationManager.Get("ErrorTitle"));
                return;
            }
            this.Hide();
            SoundManager.StopMusic();
            if (UserManager.CurrentUser != null) { UserManager.CurrentUser.HasSavedGame = false; UserManager.SaveUsers(); }
            new GameForm(size, false).ShowDialog();
            this.Show();
            SoundManager.PlayMenuMusic();
            UpdateUITexts();
        }

        private void BtnAuth_Click(object sender, EventArgs e)
        {
            if (UserManager.CurrentUser == null || UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest")
            {
                this.Hide();
                new AuthForm().ShowDialog(this);
                this.Show();
            }
            else UserManager.Logout();
            UpdateUITexts();
        }

        private void UpdateUITexts()
        {
            labelTitle.Text = LocalizationManager.Get("MenuTitle");
            lblSizePrompt.Text = LocalizationManager.Get("InputSize");
            btnRules.Text = LocalizationManager.Get("RulesBtn");
            btnStats.Text = LocalizationManager.Get("StatsBtn");
            btnSettings.Text = LocalizationManager.Get("SettingsBtn");

            bool isGuest = UserManager.CurrentUser == null || UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest";
            lblProfile.Text = isGuest ? LocalizationManager.Get("ProfileGuest") : LocalizationManager.Get("Profile") + UserManager.CurrentUser.Name;
            lblAuthPrompt.Text = isGuest ? LocalizationManager.Get("AuthPrompt") : "";
            btnAuth.Text = isGuest ? LocalizationManager.Get("AuthBtn") : LocalizationManager.Get("LogoutBtn");

            if (UserManager.CurrentUser != null && UserManager.CurrentUser.HasSavedGame)
            {
                btnContinue.Visible = true;
                btnContinue.Text = LocalizationManager.Get("ContinueBtn");
                btnNewGame.Location = new Point(228, 230);
                btnNewGame.Size = new Size(122, 45);
                btnNewGame.Text = LocalizationManager.Get("StartGame");
            }
            else
            {
                btnContinue.Visible = false;
                btnNewGame.Location = new Point(100, 230);
                btnNewGame.Size = new Size(250, 45);
                btnNewGame.Text = LocalizationManager.Get("StartGame");
            }
        }
    }
}