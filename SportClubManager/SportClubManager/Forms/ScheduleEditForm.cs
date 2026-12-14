using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class ScheduleEditForm : Form
    {
        private Schedule _schedule;
        private ComboBox cmbService, cmbTrainer;
        private DateTimePicker dtpDate, dtpStart, dtpEnd;
        private TextBox txtHall;
        private NumericUpDown nudMax;

        public ScheduleEditForm(Schedule schedule)
        {
            _schedule = schedule ?? new Schedule
            {
                Date = DateTime.Today,
                MaxParticipants = 15,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 0, 0)
            };
            InitializeComponent();
            if (schedule != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _schedule.Id == 0 ? "Новое занятие" : "Редактирование занятия";
            this.Size = new Size(500, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            Theme.StyleForm(this);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Theme.Primary };
            var lblTitle = new Label
            {
                Text = _schedule.Id == 0 ? "➕  Новое занятие" : "✏  Редактирование занятия",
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
                Location = new Point(450, 8),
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
                RowCount = 7,
                AutoSize = true,
                BackColor = Color.White
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // Услуга
            tbl.Controls.Add(CreateLabel("Услуга *"), 0, 0);
            cmbService = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            foreach (var s in DatabaseHelper.GetServices()) cmbService.Items.Add(s);
            cmbService.DisplayMember = "Name";
            tbl.Controls.Add(cmbService, 1, 0);

            // Тренер
            tbl.Controls.Add(CreateLabel("Тренер *"), 0, 1);
            cmbTrainer = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            foreach (var t in DatabaseHelper.GetTrainers()) cmbTrainer.Items.Add(t);
            cmbTrainer.DisplayMember = "FullName";
            tbl.Controls.Add(cmbTrainer, 1, 1);

            // Дата
            tbl.Controls.Add(CreateLabel("Дата"), 0, 2);
            dtpDate = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Format = DateTimePickerFormat.Short
            };
            tbl.Controls.Add(dtpDate, 1, 2);

            // Время начала
            tbl.Controls.Add(CreateLabel("Время начала"), 0, 3);
            dtpStart = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            tbl.Controls.Add(dtpStart, 1, 3);

            // Время окончания
            tbl.Controls.Add(CreateLabel("Время окончания"), 0, 4);
            dtpEnd = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            tbl.Controls.Add(dtpEnd, 1, 4);

            // Зал
            tbl.Controls.Add(CreateLabel("Зал *"), 0, 5);
            txtHall = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(txtHall, 1, 5);

            // Макс. мест
            tbl.Controls.Add(CreateLabel("Макс. мест"), 0, 6);
            nudMax = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Maximum = 100,
                Value = 15,
                BorderStyle = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(nudMax, 1, 6);

            for (int i = 0; i < 7; i++)
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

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

        private void LoadData()
        {
            foreach (Service s in cmbService.Items)
                if (s.Id == _schedule.ServiceId) cmbService.SelectedItem = s;

            foreach (Trainer t in cmbTrainer.Items)
                if (t.Id == _schedule.TrainerId) cmbTrainer.SelectedItem = t;

            dtpDate.Value = _schedule.Date;
            dtpStart.Value = DateTime.Today.Add(_schedule.StartTime);
            dtpEnd.Value = DateTime.Today.Add(_schedule.EndTime);
            txtHall.Text = _schedule.Hall;
            nudMax.Value = _schedule.MaxParticipants;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbService.SelectedItem == null || cmbTrainer.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtHall.Text))
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpStart.Value.TimeOfDay >= dtpEnd.Value.TimeOfDay)
            {
                MessageBox.Show("Время начала должно быть меньше времени окончания", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _schedule.ServiceId = ((Service)cmbService.SelectedItem).Id;
            _schedule.TrainerId = ((Trainer)cmbTrainer.SelectedItem).Id;
            _schedule.Date = dtpDate.Value.Date;
            _schedule.StartTime = dtpStart.Value.TimeOfDay;
            _schedule.EndTime = dtpEnd.Value.TimeOfDay;
            _schedule.Hall = txtHall.Text.Trim();
            _schedule.MaxParticipants = (int)nudMax.Value;

            DatabaseHelper.SaveSchedule(_schedule);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}