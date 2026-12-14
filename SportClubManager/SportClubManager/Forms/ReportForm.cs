using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SportClubManager.Data;
using SportClubManager.Utils;

namespace SportClubManager.Forms
{
    public partial class ReportForm : Form
    {
        private ComboBox cmbReportType;
        private DateTimePicker dtpFrom, dtpTo;
        private DataGridView dgv;
        private Label lblCount;

        public ReportForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = Theme.Background;

            var pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.Transparent
            };

            // Первая строка: тип отчёта
            var lblType = new Label
            {
                Text = "Тип отчёта:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(0, 20),
                AutoSize = true
            };
            cmbReportType = new ComboBox
            {
                Location = new Point(100, 17),
                Size = new Size(260, 32),
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cmbReportType.Items.AddRange(new object[]
            {
                "Посещаемость",
                "Доходы по услугам",
                "Популярность услуг"
            });
            cmbReportType.SelectedIndex = 0;

            // Период
            var lblFrom = new Label
            {
                Text = "Период с:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(380, 20),
                AutoSize = true
            };
            dtpFrom = new DateTimePicker
            {
                Location = new Point(465, 17),
                Size = new Size(130, 32),
                Font = new Font("Segoe UI", 10.5F),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(-1)
            };

            var lblTo = new Label
            {
                Text = "по:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(610, 20),
                AutoSize = true
            };
            dtpTo = new DateTimePicker
            {
                Location = new Point(640, 17),
                Size = new Size(130, 32),
                Font = new Font("Segoe UI", 10.5F),
                Format = DateTimePickerFormat.Short
            };

            // Вторая строка: кнопки
            var btnGenerate = new Button
            {
                Text = "📊  Сформировать",
                Location = new Point(0, 62),
                Size = new Size(170, 40),
                BackColor = Theme.Primary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += (s, e) => GenerateReport();

            var btnExport = new Button
            {
                Text = "💾  Экспорт в CSV",
                Location = new Point(180, 62),
                Size = new Size(170, 40),
                BackColor = Theme.Accent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            lblCount = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(370, 72),
                AutoSize = true
            };

            pnlToolbar.Controls.Add(lblType);
            pnlToolbar.Controls.Add(cmbReportType);
            pnlToolbar.Controls.Add(lblFrom);
            pnlToolbar.Controls.Add(dtpFrom);
            pnlToolbar.Controls.Add(lblTo);
            pnlToolbar.Controls.Add(dtpTo);
            pnlToolbar.Controls.Add(btnGenerate);
            pnlToolbar.Controls.Add(btnExport);
            pnlToolbar.Controls.Add(lblCount);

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

            // Автоматически формируем при открытии
            this.Load += (s, e) => GenerateReport();
        }

        private void GenerateReport()
        {
            DataTable dt = null;
            switch (cmbReportType.SelectedIndex)
            {
                case 0:
                    dt = DatabaseHelper.GetAttendanceReport(dtpFrom.Value, dtpTo.Value);
                    break;
                case 1:
                    dt = DatabaseHelper.GetRevenueReport(dtpFrom.Value, dtpTo.Value);
                    break;
                case 2:
                    dt = DatabaseHelper.GetPopularServicesReport();
                    break;
            }
            dgv.DataSource = dt;
            lblCount.Text = dt != null ? $"Записей: {dt.Rows.Count}" : "";
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgv.DataSource == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv",
                FileName = $"report_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var dt = (DataTable)dgv.DataSource;
                    var sb = new StringBuilder();

                    for (int i = 0; i < dt.Columns.Count; i++)
                        sb.Append(dt.Columns[i].ColumnName + (i < dt.Columns.Count - 1 ? ";" : ""));
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                            sb.Append(row[i].ToString() + (i < dt.Columns.Count - 1 ? ";" : ""));
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Отчёт экспортирован", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}