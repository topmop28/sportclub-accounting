using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class SubscriptionForm : Form
    {
        private DataGridView dgv;

        public SubscriptionForm()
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

            var btnCreate = CreateToolbarButton("➕  Оформить абонемент", Theme.Accent, 0, 180);
            btnCreate.Click += (s, e) =>
            {
                if (new SubscriptionEditForm().ShowDialog() == DialogResult.OK)
                    LoadData();
            };

            var btnRefresh = CreateToolbarButton("🔄  Обновить", Color.Gray, 190);
            btnRefresh.Click += (s, e) => LoadData();

            pnlToolbar.Controls.Add(btnCreate);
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
            dgv.DataSource = DatabaseHelper.GetSubscriptions();
            if (dgv.Columns.Count > 0)
            {
                dgv.Columns["Id"].Visible = false;
                dgv.Columns["ClientId"].Visible = false;
                dgv.Columns["ServiceId"].Visible = false;
                dgv.Columns["ClientName"].HeaderText = "Клиент";
                dgv.Columns["ServiceName"].HeaderText = "Услуга";
                dgv.Columns["StartDate"].HeaderText = "Дата начала";
                dgv.Columns["StartDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgv.Columns["EndDate"].HeaderText = "Дата окончания";
                dgv.Columns["EndDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgv.Columns["TotalVisits"].HeaderText = "Всего";
                dgv.Columns["UsedVisits"].HeaderText = "Исп.";
                dgv.Columns["RemainingVisits"].HeaderText = "Остаток";
                dgv.Columns["Price"].HeaderText = "Стоимость (₽)";
                dgv.Columns["Price"].DefaultCellStyle.Format = "N2";
                dgv.Columns["Status"].HeaderText = "Статус";
            }
        }
    }
}