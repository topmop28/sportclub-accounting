using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class SubscriptionEditForm : Form
    {
        private ComboBox cmbClient, cmbService, cmbType;
        private NumericUpDown nudVisits;
        private DateTimePicker dtpStart;
        private Label lblPrice;

        public SubscriptionEditForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Оформление абонемента";
            this.Size = new Size(540, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            Theme.StyleForm(this);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Theme.Primary };
            var lblTitle = new Label
            {
                Text = "🎫  Оформление абонемента",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 16),
                AutoSize = true
            };
            var btnClose = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Theme.Primary,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Location = new Point(490, 8),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);

            var pnlForm = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 15),
                BackColor = Color.White
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                RowCount = 5,
                AutoSize = true,
                BackColor = Color.White
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // Клиент
            tbl.Controls.Add(CreateLabel("Клиент *"), 0, 0);
            cmbClient = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            foreach (var c in DatabaseHelper.GetClients()) cmbClient.Items.Add(c);
            cmbClient.DisplayMember = "FullName";
            tbl.Controls.Add(cmbClient, 1, 0);

            // Услуга
            tbl.Controls.Add(CreateLabel("Услуга *"), 0, 1);
            cmbService = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            foreach (var s in DatabaseHelper.GetServices()) cmbService.Items.Add(s);
            cmbService.DisplayMember = "Name";
            cmbService.SelectedIndexChanged += (s, e) => CalculatePrice();
            tbl.Controls.Add(cmbService, 1, 1);

            // Тип
            tbl.Controls.Add(CreateLabel("Тип абонемента"), 0, 2);
            cmbType = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbType.Items.AddRange(new object[] { "Разовый", "Месячный", "Годовой" });
            cmbType.SelectedIndex = 1;
            cmbType.SelectedIndexChanged += (s, e) => CalculatePrice();
            tbl.Controls.Add(cmbType, 1, 2);

            // Кол-во посещений
            tbl.Controls.Add(CreateLabel("Кол-во посещений"), 0, 3);
            nudVisits = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Minimum = 1,
                Maximum = 365,
                Value = 12,
                BorderStyle = BorderStyle.FixedSingle
            };
            nudVisits.ValueChanged += (s, e) => CalculatePrice();
            tbl.Controls.Add(nudVisits, 1, 3);

            // Дата начала
            tbl.Controls.Add(CreateLabel("Дата начала"), 0, 4);
            dtpStart = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Format = DateTimePickerFormat.Short
            };
            tbl.Controls.Add(dtpStart, 1, 4);

            for (int i = 0; i < 5; i++)
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            // Панель с ценой
            var pnlPrice = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = Color.FromArgb(240, 248, 255),
                Padding = new Padding(20, 10, 20, 10),
                Margin = new Padding(0, 15, 0, 0)
            };
            lblPrice = new Label
            {
                Text = "Стоимость: 0 ₽",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Theme.Primary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlPrice.Controls.Add(lblPrice);

            pnlForm.Controls.Add(pnlPrice);
            pnlForm.Controls.Add(tbl);

            var pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(25, 10, 25, 15)
            };

            var btnSave = new Button
            {
                Text = "✓  Оформить",
                Dock = DockStyle.Right,
                Width = 180,
                BackColor = Theme.Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "Отмена",
                Dock = DockStyle.Right,
                Width = 120,
                BackColor = Color.FromArgb(220, 220, 220),
                ForeColor = Theme.TextDark,
                Font = new Font("Segoe UI", 10.5F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);

            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlButtons);

            pnlHeader.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };
        }

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private void CalculatePrice()
        {
            if (cmbService.SelectedItem == null) return;
            var service = (Service)cmbService.SelectedItem;
            decimal basePrice = service.Price * nudVisits.Value;
            decimal discount = 0;

            switch (cmbType.SelectedItem?.ToString())
            {
                case "Месячный": discount = 0.10m; break;
                case "Годовой": discount = 0.20m; break;
            }

            decimal finalPrice = basePrice * (1 - discount);
            lblPrice.Text = $"{finalPrice:N2} ₽";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedItem == null || cmbService.SelectedItem == null || cmbType.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var service = (Service)cmbService.SelectedItem;
            var client = (Client)cmbClient.SelectedItem;
            decimal basePrice = service.Price * nudVisits.Value;
            decimal discount = cmbType.SelectedItem.ToString() == "Месячный" ? 0.10m :
                               cmbType.SelectedItem.ToString() == "Годовой" ? 0.20m : 0m;

            var sub = new Subscription
            {
                ClientId = client.Id,
                ServiceId = service.Id,
                StartDate = dtpStart.Value.Date,
                EndDate = dtpStart.Value.Date.AddMonths(
                    cmbType.SelectedItem.ToString() == "Годовой" ? 12 : 1),
                TotalVisits = (int)nudVisits.Value,
                UsedVisits = 0,
                Price = basePrice * (1 - discount),
                Status = "Активен"
            };

            DatabaseHelper.SaveSubscription(sub);
            MessageBox.Show("Абонемент успешно оформлен", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}