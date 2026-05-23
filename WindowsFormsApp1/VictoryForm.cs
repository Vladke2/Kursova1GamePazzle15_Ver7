using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class VictoryForm : BaseStyledForm
    {
        public VictoryForm(string header, string message)
        {
            this.Size = new Size(350, 220);

            Panel titleBar = new Panel { Height = 35, Dock = DockStyle.Top, BackColor = Color.FromArgb(30, 30, 30) };
            Label lblTitle = new Label { Text = header, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9), Location = new Point(10, 8), AutoSize = true };
            titleBar.Controls.Add(lblTitle);
            AddCloseButton(titleBar, (s, e) => this.Close());
            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            Label lblMessage = CreateLabel(0, 40);
            lblMessage.AutoSize = false;
            lblMessage.Size = new Size(350, 120);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblMessage.ForeColor = TextPrimary;
            lblMessage.Text = message;

            Button btnOk = CreateButton(30, 160, 140, 40, null);
            btnOk.Text = LocalizationManager.Get("ContinueBtn");
            btnOk.BackColor = Accent;
            btnOk.ForeColor = Color.White;
            btnOk.DialogResult = DialogResult.OK;

            Button btnMenu = CreateButton(180, 160, 140, 40, null);
            btnMenu.Text = LocalizationManager.Get("ToMenuBtn");
            btnMenu.DialogResult = DialogResult.Abort;

            contentPanel.Controls.AddRange(new Control[] { lblMessage, btnOk, btnMenu });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();
        }
    }
}