using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;

namespace QuanLyCuaHangMayTinh
{
    /// <summary>
    /// Borderless flat window base class modeled after Audetas/KUI's FlatWindow.
    /// Applies a 36px KUI title bar and centralized KUITheme at runtime while keeping
    /// Visual Studio Designer layouts and child control coordinates intact.
    /// </summary>
    public class FlatWindow : Form
    {
        protected const int TitleBarHeight = 36;

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private Panel _titleBar;
        private Label _lblWindowTitle;
        private Button _btnMaximize;
        private bool _chromeInitialized;

        public FlatWindow()
        {
            DoubleBuffered = true;
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime
                   || DesignMode
                   || (Site != null && Site.DesignMode);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!IsInDesignMode())
            {
                MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!IsInDesignMode() && !_chromeInitialized)
            {
                InitializeFlatChrome();
                _chromeInitialized = true;
            }
            base.OnLoad(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (_lblWindowTitle != null)
            {
                _lblWindowTitle.Text = Text;
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (_btnMaximize != null)
            {
                _btnMaximize.Text = WindowState == FormWindowState.Maximized ? "❐" : "□";
            }
            if (!IsInDesignMode())
            {
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!IsInDesignMode() && WindowState != FormWindowState.Maximized)
            {
                using var pen = new Pen(KUITheme.BorderColor, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }

        private void InitializeFlatChrome()
        {
            FormBorderStyle = FormBorderStyle.None;
            Padding = new Padding(1);
            MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;

            SuspendLayout();

            bool hasNonDocked = false;
            foreach (Control c in Controls)
            {
                if (c.Dock == DockStyle.None)
                {
                    hasNonDocked = true;
                    break;
                }
            }

            if (hasNonDocked)
            {
                var savedAnchors = new Dictionary<Control, AnchorStyles>();
                foreach (Control c in Controls)
                {
                    if (c.Dock == DockStyle.None)
                    {
                        savedAnchors[c] = c.Anchor;
                        c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    }
                }

                if (MinimumSize != Size.Empty)
                    MinimumSize = new Size(MinimumSize.Width, MinimumSize.Height + TitleBarHeight);
                if (MaximumSize != Size.Empty)
                    MaximumSize = new Size(MaximumSize.Width, MaximumSize.Height + TitleBarHeight);

                ClientSize = new Size(ClientSize.Width, ClientSize.Height + TitleBarHeight);

                foreach (var kvp in savedAnchors)
                {
                    kvp.Key.Top += TitleBarHeight;
                    kvp.Key.Anchor = kvp.Value;
                }

                if (StartPosition == FormStartPosition.CenterScreen && WindowState == FormWindowState.Normal)
                {
                    CenterToScreen();
                }
            }

            BuildTitleBar();
            Controls.Add(_titleBar);
            // Highest child index docks closest to the outer top edge (above MenuStrip/Docked controls)
            _titleBar!.SendToBack();

            ResumeLayout(true);

            KUITheme.Apply(this);
        }

        private void BuildTitleBar()
        {
            _titleBar = new Panel
            {
                Name = "kuiTitleBar",
                Tag = "KUI_SKIP",
                Dock = DockStyle.Top,
                Height = TitleBarHeight,
                BackColor = KUITheme.ForeColor,
                Margin = Padding.Empty
            };
            _titleBar.Paint += (_, args) =>
            {
                using var pen = new Pen(KUITheme.BorderColor, 1);
                args.Graphics.DrawLine(pen, 0, _titleBar.Height - 1, _titleBar.Width, _titleBar.Height - 1);
            };
            _titleBar.MouseDown += TitleBar_MouseDown;
            _titleBar.DoubleClick += TitleBar_DoubleClick;

            var accentBox = new Panel
            {
                Tag = "KUI_SKIP",
                Size = new Size(10, 10),
                Location = new Point(12, (TitleBarHeight - 10) / 2),
                BackColor = KUITheme.AccentColor
            };
            accentBox.MouseDown += TitleBar_MouseDown;

            _lblWindowTitle = new Label
            {
                Tag = "KUI_SKIP",
                AutoSize = true,
                Location = new Point(28, 9),
                Text = Text,
                Font = new Font(KUITheme.FontFamilyName, 9.5f, FontStyle.Bold),
                ForeColor = KUITheme.FontColor,
                BackColor = Color.Transparent
            };
            _lblWindowTitle.MouseDown += TitleBar_MouseDown;
            _lblWindowTitle.DoubleClick += TitleBar_DoubleClick;

            var btnClose = CreateTitleButton("✕", closeStyle: true);
            btnClose.Click += (_, _) => Close();

            _titleBar.Controls.Add(accentBox);
            _titleBar.Controls.Add(_lblWindowTitle);

            // Dock = Right adds in reverse order (first added sits rightmost)
            _titleBar.Controls.Add(btnClose);

            if (MaximizeBox)
            {
                _btnMaximize = CreateTitleButton(WindowState == FormWindowState.Maximized ? "❐" : "□", closeStyle: false);
                _btnMaximize.Click += (_, _) => ToggleMaximize();
                _titleBar.Controls.Add(_btnMaximize);
            }

            if (MinimizeBox && !Modal)
            {
                var btnMinimize = CreateTitleButton("—", closeStyle: false);
                btnMinimize.Click += (_, _) => WindowState = FormWindowState.Minimized;
                _titleBar.Controls.Add(btnMinimize);
            }
        }

        private static Button CreateTitleButton(string text, bool closeStyle)
        {
            var btn = new Button
            {
                Tag = "KUI_SKIP",
                Dock = DockStyle.Right,
                Width = 40,
                Text = text,
                FlatStyle = FlatStyle.Flat,
                TabStop = false,
                Cursor = Cursors.Hand,
                Font = new Font(KUITheme.FontFamilyName, 9.5f, FontStyle.Regular),
                BackColor = KUITheme.ForeColor,
                ForeColor = KUITheme.FontColor,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;

            if (closeStyle)
            {
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(215, 68, 68);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 50, 50);
                btn.MouseEnter += (_, _) => btn.ForeColor = Color.White;
                btn.MouseLeave += (_, _) => btn.ForeColor = KUITheme.FontColor;
            }
            else
            {
                btn.FlatAppearance.MouseOverBackColor = KUITheme.SurfaceHoverColor;
                btn.FlatAppearance.MouseDownBackColor = KUITheme.BorderColor;
            }

            return btn;
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.Clicks == 1 && WindowState != FormWindowState.Maximized)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void TitleBar_DoubleClick(object sender, EventArgs e)
        {
            if (MaximizeBox)
            {
                ToggleMaximize();
            }
        }

        private void ToggleMaximize()
        {
            MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }
    }
}
