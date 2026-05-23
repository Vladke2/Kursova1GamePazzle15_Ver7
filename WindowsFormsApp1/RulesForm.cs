using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class RulesForm : BaseStyledForm
    {
        private Label lblTitle, lblRulesText;
        private Button btnCloseBottom;

        public RulesForm()
        {
            this.Size = new Size(400, 480);

            Panel titleBar = new Panel { Height = 40, Dock = DockStyle.Top, BackColor = Color.FromArgb(45, 45, 48) };
            lblTitle = new Label { ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 10) };
            titleBar.Controls.Add(lblTitle);
            AddMinimizeCloseButtons(titleBar, (s, e) => this.Close());
            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Panel contentPanel = new Panel { Size = this.Size, Location = Point.Empty, Anchor = AnchorStyles.None, BackColor = Color.Transparent };

            Panel pnlTextScroll = new Panel { Location = new Point(20, 60), Size = new Size(360, 350), AutoScroll = true, BackColor = Color.Transparent };

            lblRulesText = CreateLabel(0, 0);
            lblRulesText.MaximumSize = new Size(340, 0);
            lblRulesText.Padding = new Padding(5);
            lblRulesText.ForeColor = TextPrimary;
            pnlTextScroll.Controls.Add(lblRulesText);

            btnCloseBottom = CreateButton(140, 425, 120, 35, (s, e) => this.Close());
            btnCloseBottom.BackColor = Accent;
            btnCloseBottom.ForeColor = Color.White;

            contentPanel.Controls.AddRange(new Control[] { pnlTextScroll, btnCloseBottom });
            this.Controls.Add(contentPanel);
            this.Controls.Add(titleBar);
            contentPanel.SendToBack();

            UpdateUITexts();
        }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("RulesTitle");
            lblRulesText.Text = LocalizationManager.Get("RulesText");
            btnCloseBottom.Text = LocalizationManager.Get("CloseBtn");
        }
    }
}