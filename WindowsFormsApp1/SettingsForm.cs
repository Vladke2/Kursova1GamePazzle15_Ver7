using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class SettingsForm : BaseStyledForm
    {
        public static bool IsGradientEnabled = false;
        private Label lblTitle, lblLang, lblTheme, lblSpeedrun, lblMusic, lblGradient;
        private Button btnLangToggle, btnThemeToggle, btnSpeedrunToggle, btnMusicToggle, btnGradientToggle, btnChangePass, btnCloseBottom;

        public SettingsForm()
        {
            this.Size = new Size(300, 650);

            Panel titleBar = new Panel { Height = 40, Dock = DockStyle.Top, BackColor = Color.FromArgb(45, 45, 48) };
            lblTitle = new Label { ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            titleBar.Controls.Add(lblTitle);
            AddCloseButton(titleBar, (s, e) => this.Close());
            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            lblLang = CreateCenteredLabel(60);
            btnLangToggle = CreateButton(50, 90, 200, 40, BtnLangToggle_Click);

            lblTheme = CreateCenteredLabel(150);
            btnThemeToggle = CreateButton(50, 180, 200, 40, BtnThemeToggle_Click);

            lblSpeedrun = CreateCenteredLabel(240);
            btnSpeedrunToggle = CreateButton(50, 270, 200, 40, BtnSpeedrunToggle_Click);

            lblMusic = CreateCenteredLabel(330);
            btnMusicToggle = CreateButton(50, 360, 200, 40, BtnMusicToggle_Click);

            lblGradient = CreateCenteredLabel(420);
            btnGradientToggle = CreateButton(50, 450, 200, 40, BtnGradientToggle_Click);

            btnChangePass = CreateButton(50, 510, 200, 40, BtnChangePass_Click);

            btnCloseBottom = CreateButton(90, 580, 120, 35, (s, e) => this.Close());
            btnCloseBottom.BackColor = Accent;
            btnCloseBottom.ForeColor = Color.White;

            contentPanel.Controls.AddRange(new Control[] { lblLang, btnLangToggle, lblTheme, btnThemeToggle, lblSpeedrun, btnSpeedrunToggle, lblMusic, btnMusicToggle, lblGradient, btnGradientToggle, btnChangePass, btnCloseBottom });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();

            UpdateUITexts();
        }

        private Label CreateCenteredLabel(int y)
        {
            Label l = CreateLabel(0, y);
            l.AutoSize = false;
            l.Size = new Size(300, 20);
            l.TextAlign = ContentAlignment.MiddleCenter;
            return l;
        }

        private void BtnThemeToggle_Click(object sender, EventArgs e) { IsLightTheme = !IsLightTheme; UpdateUITexts(); ApplyTheme(); }
        private void BtnGradientToggle_Click(object sender, EventArgs e) { IsGradientEnabled = !IsGradientEnabled; UpdateUITexts(); }
        private void BtnLangToggle_Click(object sender, EventArgs e) { LocalizationManager.CurrentLanguage = LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian ? AppLanguage.English : AppLanguage.Ukrainian; UpdateUITexts(); }
        private void BtnSpeedrunToggle_Click(object sender, EventArgs e) { UserManager.IsSpeedrunMode = !UserManager.IsSpeedrunMode; UpdateUITexts(); }
        private void BtnMusicToggle_Click(object sender, EventArgs e) { SoundManager.IsMusicEnabled = !SoundManager.IsMusicEnabled; SoundManager.PlayMenuMusic(); UpdateUITexts(); }
        private void BtnChangePass_Click(object sender, EventArgs e) { new ChangePasswordForm().ShowDialog(this); }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("SettingsTitle");
            lblLang.Text = LocalizationManager.Get("LangLabel");
            lblTheme.Text = LocalizationManager.Get("ThemeLabel");
            lblSpeedrun.Text = LocalizationManager.Get("SpeedrunLabel");
            lblMusic.Text = LocalizationManager.Get("MusicLabel");
            lblGradient.Text = LocalizationManager.Get("GradientLabel");
            btnChangePass.Text = LocalizationManager.Get("ChangePassBtn");
            btnCloseBottom.Text = LocalizationManager.Get("CloseBtn");

            btnLangToggle.Text = LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian ? "УКРАЇНСЬКА" : "ENGLISH";
            btnThemeToggle.Text = LocalizationManager.Get(IsLightTheme ? "ThemeLight" : "ThemeDark");

            UpdateButtonAppearance(btnSpeedrunToggle, UserManager.IsSpeedrunMode);
            UpdateButtonAppearance(btnMusicToggle, SoundManager.IsMusicEnabled);
            UpdateButtonAppearance(btnGradientToggle, IsGradientEnabled);

            bool isGuest = UserManager.CurrentUser == null || UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest";
            btnChangePass.Visible = !isGuest;
        }

        private void UpdateButtonAppearance(Button btn, bool isEnabled)
        {
            btn.Text = LocalizationManager.Get(isEnabled ? "On" : "Off");
            btn.BackColor = isEnabled ? Accent : ButtonNormal;
            btn.ForeColor = isEnabled ? Color.White : TextPrimary;
        }
    }
}