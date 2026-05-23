using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class AuthForm : BaseStyledForm
    {
        private Panel titleBar;
        private Label lblTitle, lblName, lblPass;
        private TextBox txtName, txtPassword;
        private Button btnLogin, btnRegister;

        public AuthForm()
        {
            this.Size = new Size(300, 360);

            titleBar = new Panel { Height = 40, Dock = DockStyle.Top, BackColor = Color.FromArgb(45, 45, 48) };
            lblTitle = new Label { ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            titleBar.Controls.Add(lblTitle);
            AddCloseButton(titleBar, BtnClose_Click);
            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            lblName = CreateLabel(40, 60);
            txtName = CreateTextBox(40, 90, 220, false);

            lblPass = CreateLabel(40, 140);
            txtPassword = CreateTextBox(40, 170, 220, true);

            btnLogin = CreateButton(40, 230, 105, 40, BtnLogin_Click);
            btnLogin.BackColor = Accent;
            btnLogin.ForeColor = Color.White;

            btnRegister = CreateButton(155, 230, 105, 40, BtnRegister_Click);

            contentPanel.Controls.AddRange(new Control[] { lblName, txtName, lblPass, txtPassword, btnLogin, btnRegister });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();

            UpdateUITexts();
        }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("AuthTitle");
            lblName.Text = LocalizationManager.Get("NameLbl");
            lblPass.Text = LocalizationManager.Get("PassLbl");
            btnLogin.Text = LocalizationManager.Get("LoginBtn");
            btnRegister.Text = LocalizationManager.Get("RegBtn");
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (ValidateInput() && UserManager.Login(txtName.Text.Trim(), txtPassword.Text))
                this.Close();
            else if (ValidateInput())
                CustomMessageForm.Show(LocalizationManager.Get("ErrLogin"), LocalizationManager.Get("ErrorTitle"));
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (ValidateInput() && UserManager.Register(txtName.Text.Trim(), txtPassword.Text))
            {
                CustomMessageForm.Show(LocalizationManager.Get("SuccReg"), LocalizationManager.Get("SuccessTitle"));
                this.Close();
            }
            else if (ValidateInput())
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrRegExists"), LocalizationManager.Get("ErrorTitle"));
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrFillFields"), LocalizationManager.Get("ErrorTitle"));
                return false;
            }
            if (txtPassword.Text.Length < 4)
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrPassLen"), LocalizationManager.Get("ErrorTitle"));
                return false;
            }
            return true;
        }
    }
}