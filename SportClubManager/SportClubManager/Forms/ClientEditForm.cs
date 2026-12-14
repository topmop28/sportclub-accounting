using System;
using System.Drawing;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Models;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class ClientEditForm : Form
    {
        private Client _client;
        private TextBox txtLastName, txtFirstName, txtMiddleName, txtPhone, txtEmail, txtNotes;
        private DateTimePicker dtpBirthDate;

        public ClientEditForm(Client client)
        {
            _client = client ?? new Client { BirthDate = DateTime.Now.AddYears(-20) };
            InitializeComponent();
            if (client != null) LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = _client.Id == 0 ? "Новый клиент" : "Редактирование клиента";
            this.Size = new Size(520, 660);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;
            Theme.StyleForm(this);

            // ==================== HEADER ====================
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Theme.Primary
            };

            var lblTitle = new Label
            {
                Text = _client.Id == 0 ? "➕  Новый клиент" : "✏  Редактирование клиента",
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
                Location = new Point(470, 8),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);

            // ==================== КНОПКИ (внизу, всегда видны) ====================
            Button btnSave, btnCancel;
            var pnlButtons = Theme.CreateButtonPanel(out btnSave, out btnCancel);

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            // ==================== ФОРМА (TableLayoutPanel) ====================
            var pnlForm = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 5),
                BackColor = Color.White,
                AutoScroll = true
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 14,
                AutoSize = false,
                BackColor = Color.White
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // --- Фамилия ---
            tbl.Controls.Add(CreateLabel("Фамилия *"), 0, 0);
            txtLastName = CreateTextBox();
            tbl.Controls.Add(txtLastName, 1, 1);

            // --- Имя ---
            tbl.Controls.Add(CreateLabel("Имя *"), 0, 2);
            txtFirstName = CreateTextBox();
            tbl.Controls.Add(txtFirstName, 0, 3);

            // --- Отчество ---
            tbl.Controls.Add(CreateLabel("Отчество"), 0, 4);
            txtMiddleName = CreateTextBox();
            tbl.Controls.Add(txtMiddleName, 0, 5);

            // --- Дата рождения ---
            tbl.Controls.Add(CreateLabel("Дата рождения"), 0, 6);
            dtpBirthDate = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Format = DateTimePickerFormat.Short
            };
            tbl.Controls.Add(dtpBirthDate, 0, 7);

            // --- Телефон ---
            tbl.Controls.Add(CreateLabel("Телефон"), 0, 8);
            txtPhone = CreateTextBox();
            tbl.Controls.Add(txtPhone, 0, 9);

            // --- Email ---
            tbl.Controls.Add(CreateLabel("Email"), 0, 10);
            txtEmail = CreateTextBox();
            tbl.Controls.Add(txtEmail, 0, 11);

            // --- Примечания ---
            tbl.Controls.Add(CreateLabel("Примечания"), 0, 12);
            txtNotes = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F),
                Multiline = true,
                Height = 60,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical
            };
            tbl.Controls.Add(txtNotes, 0, 13);

            // Высоты строк: 22px — подпись, 42px — поле
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            pnlForm.Controls.Add(tbl);

            // ==================== СБОРКА ====================
            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlButtons);
            this.Controls.Add(pnlHeader);

            // Перетаскивание окна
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
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(0, 0, 0, 2)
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
            txtLastName.Text = _client.LastName;
            txtFirstName.Text = _client.FirstName;
            txtMiddleName.Text = _client.MiddleName;
            dtpBirthDate.Value = _client.BirthDate;
            txtPhone.Text = _client.Phone;
            txtEmail.Text = _client.Email;
            txtNotes.Text = _client.Notes;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _client.LastName = txtLastName.Text.Trim();
            _client.FirstName = txtFirstName.Text.Trim();
            _client.MiddleName = txtMiddleName.Text.Trim();
            _client.BirthDate = dtpBirthDate.Value;
            _client.Phone = txtPhone.Text.Trim();
            _client.Email = txtEmail.Text.Trim();
            _client.Notes = txtNotes.Text.Trim();

            try
            {
                DatabaseHelper.SaveClient(_client);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
