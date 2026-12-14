using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class ServiceEditForm : Form
    {
        private Service _service;
        private TextBox txtName, txtDescription;
        private ComboBox cmbType;
        private NumericUpDown nudPrice, nudDuration;

        public ServiceEditForm(Service service)
        {
            _service = service ?? new Service { IsActive = true };
            InitializeComponent();
            if (service != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _service.Id == 0 ? "Новая услуга" : "Редактирование услуги";
            this.Size = new Size(480, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            Theme.StyleForm(this);

            // Header
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Theme.Primary
            };
            var lblTitle = new Label
            {
                Text = _service.Id == 0 ? "➕  Новая услуга" : "✏  Редактирование услуги",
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
                Location = new Point(430, 8),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);

            // Form fields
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
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // Название
            tbl.Controls.Add(CreateLabel("Название *"), 0, 0);
            txtName = CreateTextBox();
            tbl.Controls.Add(txtName, 1, 0);

            // Тип
            tbl.Controls.Add(CreateLabel("Тип"), 0, 1);
            cmbType = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbType.Items.AddRange(new object[] { "Групповая", "Индивидуальная" });
            cmbType.SelectedIndex = 0;
            tbl.Controls.Add(cmbType, 1, 1);

            // Стоимость
            tbl.Controls.Add(CreateLabel("Стоимость (₽)"), 0, 2);
            nudPrice = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Maximum = 1000000,
                DecimalPlaces = 2,
                ThousandsSeparator = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(nudPrice, 1, 2);

            // Длительность
            tbl.Controls.Add(CreateLabel("Длительность (мин)"), 0, 3);
            nudDuration = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Maximum = 300,
                Value = 60,
                BorderStyle = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(nudDuration, 1, 3);

            // Описание
            tbl.Controls.Add(CreateLabel("Описание"), 0, 4);
            txtDescription = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Multiline = true,
                Height = 80,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };
            tbl.Controls.Add(txtDescription, 1, 4);

            // Задаём высоту строк
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));

            pnlForm.Controls.Add(tbl);

            // Buttons
            var pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(25, 10, 25, 15)
            };

            var btnSave = new Button
            {
                Text = "💾  Сохранить",
                Dock = DockStyle.Right,
                Width = 160,
                BackColor = Theme.Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = ControlPaint.Light(Theme.Accent, 0.15f);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = Theme.Accent;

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

            // Перетаскивание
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

        private TextBox CreateTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void LoadData()
        {
            txtName.Text = _service.Name;
            cmbType.SelectedItem = _service.Type;
            nudPrice.Value = _service.Price;
            nudDuration.Value = _service.Duration;
            txtDescription.Text = _service.Description;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название услуги", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _service.Name = txtName.Text.Trim();
            _service.Type = cmbType.SelectedItem.ToString();
            _service.Price = nudPrice.Value;
            _service.Duration = (int)nudDuration.Value;
            _service.Description = txtDescription.Text.Trim();
            _service.IsActive = true;

            DatabaseHelper.SaveService(_service);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}