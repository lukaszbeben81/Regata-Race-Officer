using System.Text;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Dialog eksportu wyników regat
    /// </summary>
    public partial class ExportDialog : Form
    {
        public enum ExportFormat
        {
            CSV,
            Text
        }

        public ExportFormat SelectedFormat { get; private set; }
        public string? ExportPath { get; private set; }
        private string regattaSignature = "";

        private RadioButton rbCSV = null!;
        private RadioButton rbText = null!;
        private TextBox txtPath = null!;
        private Button btnBrowse = null!;
        private Button btnExport = null!;
        private Button btnCancel = null!;

        public ExportDialog(string signature = "")
        {
            regattaSignature = signature;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Eksport wynik\u00f3w";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppColors.Background;

            int margin = 30;
            int yPos = margin;

            // Tytuł
            var lblTitle = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(540, 40),
                Text = "Wybierz format eksportu",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.Navigation
            };
            this.Controls.Add(lblTitle);
            yPos += 60;

            // Opcje formatów
            var lblFormat = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(200, 25),
                Text = "Format pliku:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppColors.TextWhite
            };
            this.Controls.Add(lblFormat);
            yPos += 35;

            // CSV
            rbCSV = new RadioButton
            {
                Location = new Point(margin + 20, yPos),
                Size = new Size(500, 30),
                Text = "CSV (Comma-Separated Values) - uniwersalny format arkuszy",
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.TextWhite,
                Checked = true
            };
            this.Controls.Add(rbCSV);
            yPos += 40;

            // Text
            rbText = new RadioButton
            {
                Location = new Point(margin + 20, yPos),
                Size = new Size(500, 30),
                Text = "Tekst (.txt) - prosty format tekstowy",
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.TextWhite
            };
            this.Controls.Add(rbText);
            yPos += 50;

            // Ścieżka zapisu
            var lblPath = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(200, 25),
                Text = "Lokalizacja zapisu:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = AppColors.TextWhite
            };
            this.Controls.Add(lblPath);
            yPos += 35;

            txtPath = new TextBox
            {
                Location = new Point(margin, yPos),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 11),
                ReadOnly = true,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = AppColors.TextWhite
            };
            this.Controls.Add(txtPath);

            btnBrowse = new Controls.RoundedButton
            {
                Location = new Point(margin + 430, yPos - 5),
                Size = new Size(110, 40),
                Text = "Przeglądaj...",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBrowse.Click += BtnBrowse_Click;
            this.Controls.Add(btnBrowse);
            yPos += 60;

            // Przyciski akcji
            btnCancel = new Controls.RoundedButton
            {
                Location = new Point(margin, yPos),
                Size = new Size(250, 50),
                Text = "Anuluj",
                BackColor = Color.FromArgb(80, 80, 80),
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);

            btnExport = new Controls.RoundedButton
            {
                Location = new Point(margin + 260, yPos),
                Size = new Size(280, 50),
                Text = "Eksportuj wyniki",
                BackColor = AppColors.Positive,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.Click += BtnExport_Click;
            this.Controls.Add(btnExport);
        }

        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            string extension = "";
            string filter = "";

            if (rbCSV.Checked)
            {
                extension = "csv";
                filter = "CSV Files (*.csv)|*.csv";
            }
            else if (rbText.Checked)
            {
                extension = "txt";
                filter = "Text Files (*.txt)|*.txt";
            }

            string fileName = string.IsNullOrWhiteSpace(regattaSignature)
                ? $"Wyniki_Regat_{DateTime.Now:yyyy-MM-dd_HH-mm}.{extension}"
                : $"Wyniki_{regattaSignature}.{extension}";

            using var sfd = new SaveFileDialog
            {
                Filter = filter,
                DefaultExt = extension,
                FileName = fileName,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = sfd.FileName;
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPath.Text))
            {
                MessageBox.Show("Wybierz lokalizację zapisu pliku.", "Uwaga", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ExportPath = txtPath.Text;

            if (rbCSV.Checked)
                SelectedFormat = ExportFormat.CSV;
            else if (rbText.Checked)
                SelectedFormat = ExportFormat.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
