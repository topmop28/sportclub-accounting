using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class ServiceForm : Form
    {
        private DataGridView dgv;
        private TextBox txtSearch;

        public ServiceForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.BackColor = Theme.Background;

            var pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.Transparent
            };

            var pnlSearch = new Panel
            {
                Location = new Point(0, 15),
                Size = new Size(280, 40),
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
            txtSearch.TextChanged += (s, e) => LoadData();
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblSearchIcon);

            var btnAdd = CreateToolbarButton("➕  Добавить", Theme.Accent, 300);
            btnAdd.Click += (s, e) =>
            {
                if (new ServiceEditForm(null).ShowDialog() == DialogResult.OK)
                    LoadData();
            };

            var btnEdit = CreateToolbarButton("✏  Изменить", Theme.Primary, 420);
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                var svc = (Service)dgv.CurrentRow.DataBoundItem;
                if (new ServiceEditForm(svc).ShowDialog() == DialogResult.OK)
                    LoadData();
            };

            var btnDelete = CreateToolbarButton("🗑  Удалить", Theme.Danger, 540);
            btnDelete.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                var svc = (Service)dgv.CurrentRow.DataBoundItem;
                if (MessageBox.Show($"Удалить услугу {svc.Name}?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteService(svc.Id);
                    LoadData();
                }
            };

            var btnRefresh = CreateToolbarButton("🔄", Color.Gray, 660, 50);
            btnRefresh.Click += (s, e) => LoadData();

            pnlToolbar.Controls.Add(pnlSearch);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnRefresh);

            dgv = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(dgv);

            var pnlGridWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(2)
            };
            pnlGridWrapper.Controls.Add(dgv);

            this.Controls.Add(pnlGridWrapper);
            this.Controls.Add(pnlToolbar);
        }

        private Button CreateToolbarButton(string text, Color color, int x, int width = 110)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, 15),
                Size = new Size(width, 40),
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

        private void LoadData()
        {
            dgv.DataSource = null;
            var list = DatabaseHelper.GetServices();
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                list = list.FindAll(s => s.Name.ToLower().Contains(txtSearch.Text.ToLower()));

            dgv.DataSource = list;
            if (dgv.Columns.Count > 0)
            {
                dgv.Columns["Id"].Visible = false;
                dgv.Columns["IsActive"].Visible = false;
                dgv.Columns["Name"].HeaderText = "Название";
                dgv.Columns["Type"].HeaderText = "Тип";
                dgv.Columns["Price"].HeaderText = "Стоимость (₽)";
                dgv.Columns["Price"].DefaultCellStyle.Format = "N2";
                dgv.Columns["Duration"].HeaderText = "Длит. (мин)";
                dgv.Columns["Description"].HeaderText = "Описание";
            }
        }
    }
}