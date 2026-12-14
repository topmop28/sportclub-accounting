using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class ScheduleForm : Form
    {
        private DateTimePicker dtpDate;
        private DataGridView dgv;

        public ScheduleForm()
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

            pnlToolbar.Controls.Add(new Label
            {
                Text = "📅",
                Font = new Font("Segoe UI Emoji", 14F),
                Location = new Point(0, 20),
                AutoSize = true
            });

            dtpDate = new DateTimePicker
            {
                Location = new Point(35, 20),
                Size = new Size(150, 32),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10.5F)
            };
            dtpDate.ValueChanged += (s, e) => LoadData();

            var btnAdd = CreateToolbarButton("➕  Добавить", Theme.Accent, 200);
            btnAdd.Click += (s, e) =>
            {
                if (new ScheduleEditForm(null).ShowDialog() == DialogResult.OK)
                    LoadData();
            };

            var btnEnroll = CreateToolbarButton("📝  Записать клиента", Theme.Primary, 320, 150);
            btnEnroll.Click += BtnEnroll_Click;

            var btnEdit = CreateToolbarButton("✏  Изменить", Theme.Warning, 480);
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                var sch = (Schedule)dgv.CurrentRow.DataBoundItem;
                if (new ScheduleEditForm(sch).ShowDialog() == DialogResult.OK)
                    LoadData();
            };

            var btnDelete = CreateToolbarButton("🗑  Удалить", Theme.Danger, 600);
            btnDelete.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                var sch = (Schedule)dgv.CurrentRow.DataBoundItem;
                if (MessageBox.Show("Удалить занятие?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteSchedule(sch.Id);
                    LoadData();
                }
            };

            pnlToolbar.Controls.Add(dtpDate);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEnroll);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);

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
            dgv.DataSource = DatabaseHelper.GetSchedule(dtpDate.Value);
            if (dgv.Columns.Count > 0)
            {
                dgv.Columns["Id"].Visible = false;
                dgv.Columns["ServiceId"].Visible = false;
                dgv.Columns["TrainerId"].Visible = false;
                dgv.Columns["Date"].Visible = false;
                dgv.Columns["StartTime"].Visible = false;
                dgv.Columns["EndTime"].Visible = false;
                dgv.Columns["ServiceName"].HeaderText = "Услуга";
                dgv.Columns["TrainerName"].HeaderText = "Тренер";
                dgv.Columns["TimeRange"].HeaderText = "Время";
                dgv.Columns["Hall"].HeaderText = "Зал";
                dgv.Columns["MaxParticipants"].HeaderText = "Макс. мест";
                dgv.Columns["CurrentParticipants"].HeaderText = "Записано";
            }
        }

        private void BtnEnroll_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Выберите занятие", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var schedule = (Schedule)dgv.CurrentRow.DataBoundItem;

            if (schedule.CurrentParticipants >= schedule.MaxParticipants)
            {
                MessageBox.Show("На это занятие нет свободных мест", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var enrollForm = new EnrollClientForm(schedule);
            if (enrollForm.ShowDialog() == DialogResult.OK)
                LoadData();
        }
    }
}