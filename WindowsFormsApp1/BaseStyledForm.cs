using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class BaseStyledForm : Form
    {
        public static bool IsLightTheme = false;

        public static Color FormBack { get { return IsLightTheme ? Color.FromArgb(240, 240, 240) : Color.FromArgb(32, 32, 32); } }
        public static Color PanelBack { get { return IsLightTheme ? Color.FromArgb(220, 220, 220) : Color.FromArgb(45, 45, 48); } }
        public static Color ButtonNormal { get { return IsLightTheme ? Color.FromArgb(200, 200, 200) : Color.FromArgb(60, 60, 65); } }
        public static Color InputBack { get { return IsLightTheme ? Color.White : Color.FromArgb(60, 60, 65); } }
        public static Color TextPrimary { get { return IsLightTheme ? Color.Black : Color.White; } }
        public static Color TextSecondary { get { return IsLightTheme ? Color.FromArgb(100, 100, 100) : Color.Gray; } }
        public static Color Accent { get { return Color.FromArgb(0, 122, 204); } }

        public static Color TileEmpty { get { return IsLightTheme ? Color.FromArgb(200, 200, 200) : Color.FromArgb(45, 45, 48); } }
        public static Color TileNormal { get { return IsLightTheme ? Color.White : Color.FromArgb(60, 60, 65); } }
        public static Color TileCorrect { get { return IsLightTheme ? Color.FromArgb(180, 230, 180) : Color.FromArgb(145, 145, 150); } }

        protected Point dragOffset;
        protected Button btnMaximize;

        public BaseStyledForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.DoubleBuffered = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ApplyTheme();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            ApplyTheme();
        }

        public void ApplyTheme()
        {
            this.BackColor = FormBack;
            ApplyThemeToControls(this.Controls);
        }

        private void ApplyThemeToControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Panel)
                {
                    Panel p = (Panel)c;
                    if (p.BackColor != Color.Transparent)
                    {
                        p.BackColor = PanelBack;
                    }
                }
                else if (c is Label)
                {
                    Label l = (Label)c;
                    if (l.ForeColor == Accent) continue;

                    if (l.ForeColor == Color.Gray || l.ForeColor == Color.FromArgb(100, 100, 100))
                    {
                        l.ForeColor = TextSecondary;
                    }
                    else
                    {
                        l.ForeColor = TextPrimary;
                    }
                }
                else if (c is TextBox)
                {
                    TextBox t = (TextBox)c;
                    t.BackColor = InputBack;
                    t.ForeColor = TextPrimary;
                }
                else if (c is NumericUpDown)
                {
                    NumericUpDown n = (NumericUpDown)c;
                    n.BackColor = InputBack;
                    n.ForeColor = TextPrimary;
                }
                else if (c is Button)
                {
                    Button b = (Button)c;
                    if (b.Tag != null && b.Tag.ToString() == "TitleBar")
                    {
                        b.ForeColor = TextPrimary;
                    }
                    else if (b.Tag is Point)
                    {

                    }
                    else if (b.BackColor != Accent &&
                             b.BackColor != Color.FromArgb(180, 50, 50) &&
                             b.BackColor != Color.FromArgb(180, 120, 0))
                    {
                        b.BackColor = ButtonNormal;
                        b.ForeColor = TextPrimary;
                    }
                }
                else if (c is PictureBox)
                {
                    PictureBox pb = (PictureBox)c;
                    pb.BackColor = PanelBack;
                }

                if (c.HasChildren)
                {
                    ApplyThemeToControls(c.Controls);
                }
            }
        }

        protected void StartDrag(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Clicks == 1)
            {
                dragOffset = this.PointToClient(Cursor.Position);
            }
        }

        protected void DoDrag(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                    if (btnMaximize != null) btnMaximize.Text = "◻";
                    dragOffset = new Point(this.Width / 2, 15);
                }

                Point newLocation = new Point();
                newLocation.X = Cursor.Position.X - dragOffset.X;
                newLocation.Y = Cursor.Position.Y - dragOffset.Y;
                this.Location = newLocation;
            }
        }

        protected void SetupDrag(Control control)
        {
            control.MouseDown += StartDrag;
            control.MouseMove += DoDrag;
            control.DoubleClick += TitleBar_DoubleClick;
        }

        private void TitleBar_DoubleClick(object sender, EventArgs e)
        {
            if (btnMaximize != null && btnMaximize.Visible)
            {
                BtnMaximize_Click(sender, e);
            }
        }

        protected void SetupButtonHover(Button btn)
        {
            btn.MouseEnter += (s, e) => {
                btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(btn.BackColor, 0.15f);
            };
        }

        protected void AddCloseButton(Panel tBar, EventHandler closeAction)
        {
            tBar.Width = this.ClientSize.Width;

            Button btnClose = new Button();
            btnClose.Tag = "TitleBar";
            btnClose.Text = "✕";
            btnClose.Size = new Size(40, 40);
            btnClose.Location = new Point(tBar.Width - 40, 0);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = TextPrimary;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += closeAction;
            SetupButtonHover(btnClose);

            tBar.Controls.Add(btnClose);
            tBar.Controls.SetChildIndex(btnClose, 0);
        }

        protected void AddMinimizeCloseButtons(Panel tBar, EventHandler closeAction)
        {
            tBar.Width = this.ClientSize.Width;

            Button btnClose = new Button();
            btnClose.Tag = "TitleBar";
            btnClose.Text = "✕";
            btnClose.Size = new Size(40, 40);
            btnClose.Location = new Point(tBar.Width - 40, 0);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = TextPrimary;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += closeAction;
            SetupButtonHover(btnClose);

            Button btnMinimize = new Button();
            btnMinimize.Tag = "TitleBar";
            btnMinimize.Text = "—";
            btnMinimize.Size = new Size(40, 40);
            btnMinimize.Location = new Point(tBar.Width - 80, 0);
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.ForeColor = TextPrimary;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.Click += BtnMinimize_Click;
            SetupButtonHover(btnMinimize);

            tBar.Controls.Add(btnClose);
            tBar.Controls.Add(btnMinimize);

            tBar.Controls.SetChildIndex(btnClose, 0);
            tBar.Controls.SetChildIndex(btnMinimize, 1);
        }

        protected void AddFullWindowButtons(Panel tBar, EventHandler closeAction)
        {
            tBar.Width = this.ClientSize.Width;

            Button btnClose = new Button();
            btnClose.Tag = "TitleBar";
            btnClose.Text = "✕";
            btnClose.Size = new Size(40, 40);
            btnClose.Location = new Point(tBar.Width - 40, 0);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = TextPrimary;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += closeAction;
            SetupButtonHover(btnClose);

            btnMaximize = new Button();
            btnMaximize.Tag = "TitleBar";
            btnMaximize.Text = "◻";
            btnMaximize.Size = new Size(40, 40);
            btnMaximize.Location = new Point(tBar.Width - 80, 0);
            btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.ForeColor = TextPrimary;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.Click += BtnMaximize_Click;
            SetupButtonHover(btnMaximize);

            Button btnMinimize = new Button();
            btnMinimize.Tag = "TitleBar";
            btnMinimize.Text = "—";
            btnMinimize.Size = new Size(40, 40);
            btnMinimize.Location = new Point(tBar.Width - 120, 0);
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.ForeColor = TextPrimary;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.Click += BtnMinimize_Click;
            SetupButtonHover(btnMinimize);

            tBar.Controls.Add(btnClose);
            tBar.Controls.Add(btnMaximize);
            tBar.Controls.Add(btnMinimize);

            tBar.Controls.SetChildIndex(btnClose, 0);
            tBar.Controls.SetChildIndex(btnMaximize, 1);
            tBar.Controls.SetChildIndex(btnMinimize, 2);
        }

        protected virtual void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.MaximumSize = Screen.FromHandle(this.Handle).WorkingArea.Size;
                this.WindowState = FormWindowState.Maximized;
                if (btnMaximize != null) btnMaximize.Text = "❐";
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                if (btnMaximize != null) btnMaximize.Text = "◻";
            }
        }

        private void BtnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        protected Label CreateLabel(int x, int y)
        {
            Label lbl = new Label();
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10);
            lbl.ForeColor = TextSecondary;
            return lbl;
        }

        protected TextBox CreateTextBox(int x, int y, int width, bool isPassword)
        {
            TextBox txt = new TextBox();
            txt.Location = new Point(x, y);
            txt.Width = width;
            txt.Font = new Font("Segoe UI", 14);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = InputBack;
            txt.ForeColor = TextPrimary;
            if (isPassword)
            {
                txt.PasswordChar = '•';
            }
            return txt;
        }

        protected Button CreateButton(int x, int y, int width, int height, EventHandler clickAction)
        {
            Button btn = new Button();
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, height);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.BackColor = ButtonNormal;
            btn.ForeColor = TextPrimary;
            if (clickAction != null)
            {
                btn.Click += clickAction;
            }
            SetupButtonHover(btn);
            return btn;
        }
    }
}