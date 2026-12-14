using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class ClientForm : Form
    {
        private DataGridView dgvClients;
        private TextBox txtSearch;

        public ClientForm()
        {
            InitializeComponent();
            LoadClients();
        }

        private void InitializeComponent()
        {
            this.BackColor = Theme.Background;

            // === Панель инструментов ===
            var pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 15, 0, 15)
            };

            // Поиск
            var pnlSearch = new Panel
            {
                Location = new Point(0, 15),
                Size = new Size(320, 40),
                BackColor = Color.White
            };
            var lblSearchIcon = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI Emoji", 12F),
                Dock = DockStyle.Left,
                Width = 35,
                TextAlign = ContentAlignment.MiddleCenter
            };
            txtSearch = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11F),
                Dock = DockStyle.Fill
            };
            txtSearch.TextChanged += (s, e) => LoadClients();
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblSearchIcon);

            // Кнопки
            var btnAdd = CreateToolbarButton("➕  Добавить", Theme.Accent, 340);
            btnAdd.Click += (s, e) =>
            {
                if (new ClientEditForm(null).ShowDialog() == DialogResult.OK)
                    LoadClients();
            };

            var btnEdit = CreateToolbarButton("✏  Редактировать", Theme.Primary, 460);
            btnEdit.Click += (s, e) =>
            {
                if (dgvClients.CurrentRow == null) return;
                var client = (Client)dgvClients.CurrentRow.DataBoundItem;
                if (new ClientEditForm(client).ShowDialog() == DialogResult.OK)
                    LoadClients();
            };

            var btnDelete = CreateToolbarButton("🗑  Удалить", Theme.Danger, 610);
            btnDelete.Click += (s, e) =>
            {
                if (dgvClients.CurrentRow == null) return;
                var client = (Client)dgvClients.CurrentRow.DataBoundItem;
                if (MessageBox.Show($"Удалить клиента {client.FullName}?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try { DatabaseHelper.DeleteClient(client.Id); LoadClients(); }
                    catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
                }
            };

            var btnRefresh = CreateToolbarButton("🔄  Обновить", Color.Gray, 720);
            btnRefresh.Click += (s, e) => LoadClients();

            pnlToolbar.Controls.Add(pnlSearch);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnRefresh);

            // === Таблица ===
            dgvClients = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 10, 0, 0)
            };
            Theme.StyleGrid(dgvClients);

            var pnlGridWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(2)
            };
            pnlGridWrapper.Controls.Add(dgvClients);

            this.Controls.Add(pnlGridWrapper);
            this.Controls.Add(pnlToolbar);
        }

        private Button CreateToolbarButton(string text, Color color, int x)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, 15),
                Size = new Size(110, 40),
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(color, 0.15f);
            btn.MouseLeave += (s, e) => btn.BackColor = color;
            return btn;
        }

        private void LoadClients()
        {
            dgvClients.DataSource = null;
            dgvClients.DataSource = DatabaseHelper.GetClients(txtSearch.Text);
            if (dgvClients.Columns.Count > 0)
            {
                dgvClients.Columns["Id"].Visible = false;
                dgvClients.Columns["FullName"].HeaderText = "ФИО";
                dgvClients.Columns["BirthDate"].HeaderText = "Дата рождения";
                dgvClients.Columns["BirthDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvClients.Columns["Phone"].HeaderText = "Телефон";
                dgvClients.Columns["Email"].HeaderText = "Email";
                dgvClients.Columns["RegistrationDate"].HeaderText = "Дата регистрации";
                dgvClients.Columns["RegistrationDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvClients.Columns["Notes"].HeaderText = "Примечания";
            }
        }
    }
}