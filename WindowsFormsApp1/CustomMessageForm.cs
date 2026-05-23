using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class CustomMessageForm : BaseStyledForm
    {
        public CustomMessageForm(string message, string title)
        {
            this.Size = new Size(350, 180);

            Panel titleBar = new Panel { Height = 35, Dock = DockStyle.Top, BackColor = Color.FromArgb(30, 30, 30) };
            Label lblTitle = new Label { Text = title, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9), Location = new Point(10, 8), AutoSize = true };
            titleBar.Controls.Add(lblTitle);
            AddCloseButton(titleBar, (s, e) => this.Close());
            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            Label lblMessage = CreateLabel(0, 40);
            lblMessage.AutoSize = false;
            lblMessage.Size = new Size(350, 85);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblMessage.ForeColor = TextPrimary;
            lblMessage.Text = message;

            Button btnOk = CreateButton(115, 130, 120, 35, (s, e) => this.Close());
            btnOk.Text = LocalizationManager.Get("OkBtn");
            btnOk.BackColor = Accent;
            btnOk.ForeColor = Color.White;
            btnOk.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            contentPanel.Controls.AddRange(new Control[] { lblMessage, btnOk });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();
        }

        public static void Show(string message, string title)
        {
            using (CustomMessageForm msgForm = new CustomMessageForm(message, title))
            {
                msgForm.ShowDialog();
            }
        }
    }
}