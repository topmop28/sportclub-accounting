using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class MainForm : Form
    {
        private User _currentUser;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Button _activeMenuButton;

        public MainForm(User user)
        {
            _currentUser = user;
            InitializeComponent();
            ApplyPermissions();
        }

        private void InitializeComponent()
        {
            this.Text = "Спортивный клуб — Управление услугами";
            this.Size = new Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Theme.Background;
            this.MinimumSize = new Size(1000, 600);

            // === HEADER (верхняя полоса) ===
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White
            };

            lblHeaderTitle = new Label
            {
                Text = "Панель управления",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(20, 18),
                AutoSize = true
            };

            // Берем имя напрямую, без эмодзи
            string userDisplay = $"{_currentUser.FullName}  •  {_currentUser.Role}";
            // Если вдруг имя все еще null, ставим заглушку
            if (string.IsNullOrWhiteSpace(_currentUser.FullName)) userDisplay = "Пользователь";

            var lblUserInfo = new Label
            {
                Text = userDisplay,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Right,
                Width = 350,
                Padding = new Padding(0, 0, 20, 0)
            };

            var pnlHeaderLine = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Theme.Border
            };

            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(pnlHeaderLine);

            // === SIDEBAR (боковое меню) ===
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = Theme.SidebarBg
            };

            // Логотип
            var pnlLogo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Theme.SidebarBg
            };
            var lblLogoIcon = new Label
            {
                Text = "🏋",
                Font = new Font("Segoe UI Emoji", 24F),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                AutoSize = true
            };
            var lblLogoText = new Label
            {
                Text = "СПОРТ\nКЛУБ",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(65, 20),
                AutoSize = true
            };
            pnlLogo.Controls.Add(lblLogoIcon);
            pnlLogo.Controls.Add(lblLogoText);

            // Меню
            var pnlMenu = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            AddMenuItem(pnlMenu, "🏠  Главная", () => ShowDashboard());
            AddMenuSeparator(pnlMenu, "СПРАВОЧНИКИ");
            AddMenuItem(pnlMenu, "👥  Клиенты", () => OpenForm(new ClientForm(), "Клиенты"));
            AddMenuItem(pnlMenu, "🏊  Услуги", () => OpenForm(new ServiceForm(), "Услуги"));
            AddMenuItem(pnlMenu, "🧑‍🏫  Тренеры", () => OpenForm(new TrainerForm(), "Тренеры"));
            AddMenuSeparator(pnlMenu, "РАБОТА");
            AddMenuItem(pnlMenu, "📅  Расписание", () => OpenForm(new ScheduleForm(), "Расписание"));
            AddMenuItem(pnlMenu, "🎫  Абонементы", () => OpenForm(new SubscriptionForm(), "Абонементы"));
            AddMenuSeparator(pnlMenu, "АНАЛИТИКА");
            AddMenuItem(pnlMenu, "📊  Отчёты", () => OpenForm(new ReportForm(), "Отчёты"));

            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(pnlLogo);

            // === CONTENT (рабочая область) ===
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(20)
            };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
            this.Controls.Add(pnlHeader);

            // Показать главную при запуске
            ShowDashboard();
        }

        private void AddMenuItem(Panel parent, string text, Action onClick)
        {
            var btn = new Button
            {
                Text = "   " + text,
                Font = Theme.FontMenu,
                ForeColor = Color.FromArgb(200, 210, 220),
                BackColor = Theme.SidebarBg,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Top,
                Height = 45,
                Cursor = Cursors.Hand,
                Padding = new Padding(15, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;

            btn.Click += (s, e) =>
            {
                SetActiveButton(btn);
                onClick();
            };

            // Вставляем перед последним элементом
            parent.Controls.Add(btn);
            btn.BringToFront();
        }

        private void AddMenuSeparator(Panel parent, string title)
        {
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 140, 160),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(15, 0, 0, 5)
            };
            parent.Controls.Add(lbl);
            lbl.BringToFront();
        }

        private void SetActiveButton(Button btn)
        {
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = Theme.SidebarBg;
                _activeMenuButton.ForeColor = Color.FromArgb(200, 210, 220);
            }
            _activeMenuButton = btn;
            _activeMenuButton.BackColor = Theme.Primary;
            _activeMenuButton.ForeColor = Color.White;
        }

        private void ApplyPermissions()
        {
            // Тренер — ограниченный доступ
            if (_currentUser.Role == "Тренер")
            {
                foreach (Control c in pnlSidebar.Controls[0].Controls)
                {
                    if (c is Button btn)
                    {
                        if (btn.Text.Contains("Клиенты") || btn.Text.Contains("Услуги") ||
                            btn.Text.Contains("Тренеры") || btn.Text.Contains("Абонементы") ||
                            btn.Text.Contains("Отчёты"))
                        {
                            btn.Enabled = false;
                            btn.ForeColor = Color.FromArgb(90, 100, 110);
                        }
                    }
                }
            }
        }

        private void OpenForm(Form form, string title)
        {
            lblHeaderTitle.Text = title;
            pnlContent.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.BackColor = Theme.Background;
            pnlContent.Controls.Add(form);
            form.Show();
        }

        private void ShowDashboard()
        {
            lblHeaderTitle.Text = "Панель управления";
            pnlContent.Controls.Clear();

            // Карточки статистики
            var pnlCards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 140,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            pnlCards.Controls.Add(CreateStatCard("👥", "Клиенты", "0", Theme.Primary), 0, 0);
            pnlCards.Controls.Add(CreateStatCard("🏊", "Услуги", "0", Theme.Accent), 1, 0);
            pnlCards.Controls.Add(CreateStatCard("📅", "Занятия", "0", Theme.Warning), 2, 0);
            pnlCards.Controls.Add(CreateStatCard("🎫", "Абонементы", "0", Theme.Danger), 3, 0);

            // Приветствие
            var pnlWelcome = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
                BackColor = Color.White,
                Padding = new Padding(30),
                Margin = new Padding(0, 20, 0, 0)
            };

            // Формируем строку отдельно
            string helloText = "Здравствуйте, " + _currentUser.FullName + "!";
            if (string.IsNullOrWhiteSpace(_currentUser.FullName)) helloText = "Здравствуйте!";

            var lblHello = new Label
            {
                Text = helloText,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(30, 30),
                AutoSize = true
            };

            var lblDesc = new Label
            {
                Text = "Добро пожаловать в систему управления спортивным клубом.\n" +
                       "Выберите раздел в меню слева, чтобы начать работу.",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.Gray,
                Location = new Point(30, 80),
                AutoSize = true
            };

            var lblDate = new Label
            {
                Text = $"📅  Сегодня: {DateTime.Now:dd MMMM yyyy, dddd}",
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Theme.Primary,
                Location = new Point(30, 140),
                AutoSize = true
            };

            pnlWelcome.Controls.Add(lblHello);
            pnlWelcome.Controls.Add(lblDesc);
            pnlWelcome.Controls.Add(lblDate);

            pnlContent.Controls.Add(pnlWelcome);
            pnlContent.Controls.Add(pnlCards);
            pnlWelcome.BringToFront();
        }

        private Panel CreateStatCard(string icon, string title, string value, Color accent)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(20)
            };

            var lblAccent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = accent
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 24F),
                ForeColor = accent,
                Location = new Point(25, 15),
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = title.ToUpper(),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(85, 20),
                AutoSize = true
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(83, 40),
                AutoSize = true
            };

            card.Controls.Add(lblAccent);
            card.Controls.Add(lblIcon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            return card;
        }
    }
}