using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class ChangePasswordForm : BaseStyledForm
    {
        private Panel titleBar;
        private Label lblTitle, lblOldPass, lblNewPass, lblConfirmPass;
        private TextBox txtOldPass, txtNewPass, txtConfirmPass;
        private Button btnSave, btnCancel;

        public ChangePasswordForm()
        {
            this.Size = new Size(300, 420);

            titleBar = new Panel { Height = 40, Dock = DockStyle.Top, BackColor = Color.FromArgb(45, 45, 48) };
            lblTitle = new Label { ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            titleBar.Controls.Add(lblTitle);
            AddCloseButton(titleBar, BtnClose_Click);
            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            lblOldPass = CreateLabel(40, 60);
            txtOldPass = CreateTextBox(40, 90, 220, true);

            lblNewPass = CreateLabel(40, 140);
            txtNewPass = CreateTextBox(40, 170, 220, true);

            lblConfirmPass = CreateLabel(40, 220);
            txtConfirmPass = CreateTextBox(40, 250, 220, true);

            btnSave = CreateButton(40, 310, 105, 40, BtnSave_Click);
            btnSave.BackColor = Accent;
            btnSave.ForeColor = Color.White;

            btnCancel = CreateButton(155, 310, 105, 40, BtnCancel_Click);

            contentPanel.Controls.AddRange(new Control[] { lblOldPass, txtOldPass, lblNewPass, txtNewPass, lblConfirmPass, txtConfirmPass, btnSave, btnCancel });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();

            UpdateUITexts();
        }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("ChangePassTitle");
            lblOldPass.Text = LocalizationManager.Get("OldPassLbl");
            lblNewPass.Text = LocalizationManager.Get("NewPassLbl");
            lblConfirmPass.Text = LocalizationManager.Get("ConfirmPassLbl");
            btnSave.Text = LocalizationManager.Get("OkBtn");
            btnCancel.Text = LocalizationManager.Get("CloseBtn");
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();
        private void BtnCancel_Click(object sender, EventArgs e) => this.Close();

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOldPass.Text) || string.IsNullOrWhiteSpace(txtNewPass.Text) || string.IsNullOrWhiteSpace(txtConfirmPass.Text))
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrFillFields"), LocalizationManager.Get("ErrorTitle"));
                return;
            }
            if (txtNewPass.Text.Length < 4)
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrPassLen"), LocalizationManager.Get("ErrorTitle"));
                return;
            }
            if (txtNewPass.Text != txtConfirmPass.Text)
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrPassMismatch"), LocalizationManager.Get("ErrorTitle"));
                return;
            }
            if (UserManager.ChangePassword(txtOldPass.Text, txtNewPass.Text))
            {
                CustomMessageForm.Show(LocalizationManager.Get("SuccPassChanged"), LocalizationManager.Get("SuccessTitle"));
                this.Close();
            }
            else
            {
                CustomMessageForm.Show(LocalizationManager.Get("ErrWrongOldPass"), LocalizationManager.Get("ErrorTitle"));
            }
        }
    }
}