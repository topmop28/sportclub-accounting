using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class EnrollClientForm : Form
    {
        private Schedule _schedule;
        private ListBox lstClients;

        public EnrollClientForm(Schedule schedule)
        {
            _schedule = schedule;
            InitializeComponent();
            LoadClients();
        }

        private void InitializeComponent()
        {
            this.Text = "Запись клиента";
            this.Size = new Size(480, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            Theme.StyleForm(this);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Theme.Primary };
            var lblTitle = new Label
            {
                Text = "📝  Запись клиента на занятие",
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

            var pnlInfo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(240, 248, 255),
                Padding = new Padding(20, 10, 20, 10)
            };
            var lblInfo = new Label
            {
                Text = $"Услуга: {_schedule.ServiceName}\n" +
                       $"Время: {_schedule.TimeRange}  •  Зал: {_schedule.Hall}\n" +
                       $"Свободных мест: {_schedule.MaxParticipants - _schedule.CurrentParticipants} из {_schedule.MaxParticipants}",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Fill,
                AutoSize = false
            };
            pnlInfo.Controls.Add(lblInfo);

            var pnlList = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.White
            };
            lstClients = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 30,
                IntegralHeight = false
            };
            pnlList.Controls.Add(lstClients);

            var pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 15)
            };

            var btnEnroll = new Button
            {
                Text = "✓  Записать",
                Dock = DockStyle.Right,
                Width = 160,
                BackColor = Theme.Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEnroll.FlatAppearance.BorderSize = 0;
            btnEnroll.Click += BtnEnroll_Click;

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

            pnlButtons.Controls.Add(btnEnroll);
            pnlButtons.Controls.Add(btnCancel);

            this.Controls.Add(pnlList);
            this.Controls.Add(pnlInfo);
            this.Controls.Add(pnlButtons);
            this.Controls.Add(pnlHeader);

            pnlHeader.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            };
        }

        private void LoadClients()
        {
            lstClients.Items.Clear();
            foreach (var c in DatabaseHelper.GetClients())
                lstClients.Items.Add(c);
            lstClients.DisplayMember = "FullName";
        }

        private void BtnEnroll_Click(object sender, EventArgs e)
        {
            if (lstClients.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var client = (Client)lstClients.SelectedItem;
            if (DatabaseHelper.EnrollClient(client.Id, _schedule.Id))
            {
                MessageBox.Show($"Клиент {client.FullName} успешно записан", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Невозможно записать: нет мест, нет активного абонемента " +
                    "или клиент уже записан на это занятие", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}