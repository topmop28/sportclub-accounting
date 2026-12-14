using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Вход — Спортивный клуб";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Theme.Background;

            // === ЛЕВАЯ ПАНЕЛЬ (декоративная) ===
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
                BackColor = Theme.Primary
            };

            var lblLogo = new Label
            {
                Text = "🏋",
                Font = new Font("Segoe UI Emoji", 72F),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 200
            };

            var lblAppName = new Label
            {
                Text = "СПОРТИВНЫЙ\nКЛУБ",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 130
            };

            var lblSubtitle = new Label
            {
                Text = "Система управления услугами",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(220, 235, 245),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            leftPanel.Controls.Add(lblSubtitle);
            leftPanel.Controls.Add(lblAppName);
            leftPanel.Controls.Add(lblLogo);

            // === ПРАВАЯ ПАНЕЛЬ (форма входа) ===
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background
            };

            // Кнопка закрытия
            var btnClose = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Location = new Point(850, 5),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Application.Exit();
            btnClose.MouseEnter += (s, e) => btnClose.ForeColor = Theme.Danger;
            btnClose.MouseLeave += (s, e) => btnClose.ForeColor = Theme.TextDark;

            // Заголовок
            var lblWelcome = new Label
            {
                Text = "Добро пожаловать!",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(400, 50),
                Location = new Point(50, 90)
            };

            var lblHint = new Label
            {
                Text = "Войдите в свою учётную запись",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(400, 25),
                Location = new Point(50, 140)
            };

            // Логин
            var lblLogin = new Label
            {
                Text = "ЛОГИН",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(50, 190),
                Size = new Size(400, 20)
            };

            var pnlLogin = new Panel
            {
                Location = new Point(50, 210),
                Size = new Size(400, 45),
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            var lblLoginIcon = new Label
            {
                Text = "👤",
                Font = new Font("Segoe UI Emoji", 14F),
                Dock = DockStyle.Left,
                Width = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };
            txtLogin = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 12F),
                Dock = DockStyle.Fill,
                Text = "admin"
            };
            pnlLogin.Controls.Add(txtLogin);
            pnlLogin.Controls.Add(lblLoginIcon);

            // Пароль
            var lblPassword = new Label
            {
                Text = "ПАРОЛЬ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(50, 275),
                Size = new Size(400, 20)
            };

            var pnlPassword = new Panel
            {
                Location = new Point(50, 295),
                Size = new Size(400, 45),
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            var lblPassIcon = new Label
            {
                Text = "🔒",
                Font = new Font("Segoe UI Emoji", 14F),
                Dock = DockStyle.Left,
                Width = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };
            txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 12F),
                Dock = DockStyle.Fill,
                PasswordChar = '●',
                Text = "admin"
            };
            pnlPassword.Controls.Add(txtPassword);
            pnlPassword.Controls.Add(lblPassIcon);

            // Кнопка входа
            btnLogin = new Button
            {
                Text = "ВОЙТИ",
                Location = new Point(50, 370),
                Size = new Size(400, 50),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Theme.PrimaryDark;
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Theme.Primary;

            // Подсказка
            var lblTip = new Label
            {
                Text = "По умолчанию: admin / admin",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(400, 20),
                Location = new Point(50, 430)
            };

            rightPanel.Controls.AddRange(new Control[]
            {
                btnClose, lblWelcome, lblHint,
                lblLogin, pnlLogin,
                lblPassword, pnlPassword,
                btnLogin, lblTip
            });

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);

            // Перетаскивание окна
            leftPanel.MouseDown += DragWindow;
            rightPanel.MouseDown += DragWindow;
            lblWelcome.MouseDown += DragWindow;
            lblHint.MouseDown += DragWindow;

            this.AcceptButton = btnLogin;
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DatabaseHelper.Authenticate(login, password);
            if (user != null)
            {
                DatabaseHelper.LogAction(user.Id, "Вход в систему", true);
                this.Hide();
                var mainForm = new MainForm(user);
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            else
            {
                DatabaseHelper.LogAction(0, $"Неудачная попытка входа: {login}", false);
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Для перетаскивания окна без рамки
    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    }
}