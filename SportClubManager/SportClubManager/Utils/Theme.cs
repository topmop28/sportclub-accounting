using System;
using System.Drawing;
using System.Windows.Forms;

namespace SportClubManager.Utils
{
    public static class Theme
    {
        // ==================== ЦВЕТА ====================
        public static readonly Color Primary = Color.FromArgb(41, 128, 185);
        public static readonly Color PrimaryDark = Color.FromArgb(31, 97, 141);
        public static readonly Color Accent = Color.FromArgb(46, 204, 113);
        public static readonly Color Danger = Color.FromArgb(231, 76, 60);
        public static readonly Color Warning = Color.FromArgb(241, 196, 15);

        public static readonly Color SidebarBg = Color.FromArgb(44, 62, 80);
        public static readonly Color SidebarHover = Color.FromArgb(52, 73, 94);
        public static readonly Color Background = Color.FromArgb(236, 240, 241);
        public static readonly Color CardBg = Color.White;
        public static readonly Color TextDark = Color.FromArgb(44, 62, 80);
        public static readonly Color TextLight = Color.White;
        public static readonly Color Border = Color.FromArgb(189, 195, 199);

        // ==================== ШРИФТЫ ====================
        public static readonly Font FontNormal = new Font("Segoe UI", 10F);
        public static readonly Font FontBold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontSubtitle = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font FontMenu = new Font("Segoe UI", 11F);

        // ==================== СТИЛИЗАЦИЯ ====================

        public static void StyleButton(Button btn, Color backColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Font = FontBold;
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;

            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(backColor, 0.1f);
            btn.MouseLeave += (s, e) => btn.BackColor = backColor;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Border;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersHeight = 40;
            dgv.RowTemplate.Height = 36;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextLight;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgv.DefaultCellStyle.BackColor = CardBg;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = FontNormal;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 230, 245);
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.Font = FontNormal;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
        }

        public static void StyleComboBox(ComboBox cmb)
        {
            cmb.Font = FontNormal;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = Color.White;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public static void StyleNumeric(NumericUpDown nud)
        {
            nud.Font = FontNormal;
            nud.BorderStyle = BorderStyle.FixedSingle;
        }

        public static Label CreateTitle(string text)
        {
            return new Label
            {
                Text = text,
                Font = FontTitle,
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(20, 15)
            };
        }

        public static Panel CreateCard()
        {
            return new Panel
            {
                BackColor = CardBg,
                Padding = new Padding(15)
            };
        }

        public static void StyleForm(Form form)
        {
            form.BackColor = Background;
            form.Font = FontNormal;
            form.ForeColor = TextDark;
        }

        // ==================== КНОПКИ ====================

        public static Button CreateSaveButton(string text = "💾  Сохранить")
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(150, 40),
                BackColor = Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(Accent, 0.15f);
            btn.MouseLeave += (s, e) => btn.BackColor = Accent;
            return btn;
        }

        public static Button CreateCancelButton(string text = "Отмена")
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(220, 220, 220),
                ForeColor = TextDark,
                Font = new Font("Segoe UI", 10.5F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(200, 200, 200);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(220, 220, 220);
            return btn;
        }

        public static Panel CreateButtonPanel(out Button btnSave, out Button btnCancel,
     string saveText = "💾  Сохранить", string cancelText = "Отмена")
        {
            var panel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.White
            };

            // Локальные переменные для захвата в лямбду
            var saveBtn = CreateSaveButton(saveText);
            var cancelBtn = CreateCancelButton(cancelText);

            // Расположение кнопок
            EventHandler positionButtons = (s, e) =>
            {
                int rightMargin = 20;
                int gap = 15;
                saveBtn.Location = new Point(panel.Width - saveBtn.Width - rightMargin, 15);
                cancelBtn.Location = new Point(saveBtn.Left - cancelBtn.Width - gap, 15);
            };

            panel.Resize += positionButtons;
            panel.HandleCreated += positionButtons;  // чтобы выставить позицию сразу

            panel.Controls.Add(saveBtn);
            panel.Controls.Add(cancelBtn);

            // Присваиваем out-параметрам значения ТОЛЬКО в конце метода
            btnSave = saveBtn;
            btnCancel = cancelBtn;

            return panel;
        }
    }
}