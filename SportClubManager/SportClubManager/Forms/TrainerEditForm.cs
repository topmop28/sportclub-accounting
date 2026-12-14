using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class TrainerEditForm : Form
    {
        private Trainer _trainer;
        private TextBox txtLastName, txtFirstName, txtMiddleName, txtSpec, txtPhone;
        private NumericUpDown nudSalary;

        public TrainerEditForm(Trainer trainer)
        {
            _trainer = trainer ?? new Trainer();
            InitializeComponent();
            if (trainer != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _trainer.Id == 0 ? "Новый тренер" : "Редактирование тренера";
            this.Size = new Size(480, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            Theme.StyleForm(this);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Theme.Primary };
            var lblTitle = new Label
            {
                Text = _trainer.Id == 0 ? "➕  Новый тренер" : "✏  Редактирование тренера",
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
                RowCount = 6,
                AutoSize = true,
                BackColor = Color.White
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            AddRow(tbl, 0, "Фамилия *", out txtLastName);
            AddRow(tbl, 1, "Имя *", out txtFirstName);
            AddRow(tbl, 2, "Отчество", out txtMiddleName);
            AddRow(tbl, 3, "Mail", out txtSpec);
            AddRow(tbl, 4, "Телефон", out txtPhone);

            tbl.Controls.Add(CreateLabel("Дата рождение"), 0, 5);
            nudSalary = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Maximum = 1000000,
                ThousandsSeparator = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(nudSalary, 1, 5);

            for (int i = 0; i < 6; i++)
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

        private void AddRow(TableLayoutPanel tbl, int row, string label, out TextBox tb)
        {
            tbl.Controls.Add(CreateLabel(label), 0, row);
            tb = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle
            };
            tbl.Controls.Add(tb, 1, row);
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
            txtLastName.Text = _trainer.LastName;
            txtFirstName.Text = _trainer.FirstName;
            txtMiddleName.Text = _trainer.MiddleName;
            txtSpec.Text = _trainer.Specialization;
            txtPhone.Text = _trainer.Phone;
            nudSalary.Value = _trainer.Salary;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Заполните ФИО", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _trainer.LastName = txtLastName.Text.Trim();
            _trainer.FirstName = txtFirstName.Text.Trim();
            _trainer.MiddleName = txtMiddleName.Text.Trim();
            _trainer.Specialization = txtSpec.Text.Trim();
            _trainer.Phone = txtPhone.Text.Trim();
            _trainer.Salary = nudSalary.Value;
            DatabaseHelper.SaveTrainer(_trainer);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}