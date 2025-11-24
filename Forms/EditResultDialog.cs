using RegattaRaceOfficer.Models;
using RegattaRaceOfficer.Services;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Dialog do edycji wyników załogi w wybranym biegu
    /// </summary>
    public partial class EditResultDialog : Form
    {
        private readonly Crew crew;
        private readonly List<Race> races;
        private readonly Dictionary<int, RaceResult?> raceResults;
        private readonly RegattaService service;

        private ComboBox cmbRace = null!;
        private NumericUpDown numPosition = null!;
        private NumericUpDown numPoints = null!;
        private MaskedTextBox txtFinishTime = null!;
        private CheckBox chkDisqualified = null!;
        private TextBox txtNotes = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public EditResultDialog(Crew crew, List<Race> races, Dictionary<int, RaceResult?> raceResults)
        {
            this.crew = crew;
            this.races = races;
            this.raceResults = raceResults;
            this.service = RegattaService.Instance;
            
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Edycja wyniku - Regatta Race Officer";
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = AppColors.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int yPos = 20;
            int margin = 30;
            int labelWidth = 180;
            int controlWidth = 340;

            // Tytuł
            var lblTitle = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(540, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = AppColors.Navigation,
                Text = $"Edycja wyniku: {crew.NazwaLodzi}"
            };
            this.Controls.Add(lblTitle);
            yPos += 40;

            // Informacje o załodze
            var lblCrewInfo = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(540, 70),
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.TextHelper,
                Text = $"Numer zgłoszenia: {crew.NumerZgloszenia}\n" +
                       $"Sternik: {crew.Sternik}\n" +
                       $"Klasa: {crew.Klasa}"
            };
            this.Controls.Add(lblCrewInfo);
            yPos += 80;

            var separator = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(540, 1),
                BackColor = Color.FromArgb(60, 60, 60)
            };
            this.Controls.Add(separator);
            yPos += 15;

            // Wybór biegu
            var lblRace = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(labelWidth, 25),
                Text = "Wybierz bieg:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            this.Controls.Add(lblRace);

            cmbRace = new ComboBox
            {
                Location = new Point(margin + labelWidth, yPos),
                Size = new Size(controlWidth, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            foreach (var race in races)
            {
                cmbRace.Items.Add($"Bieg {race.RaceNumber}");
            }

            if (cmbRace.Items.Count > 0)
                cmbRace.SelectedIndex = 0;

            cmbRace.SelectedIndexChanged += CmbRace_SelectedIndexChanged;
            this.Controls.Add(cmbRace);
            yPos += 40;

            // Miejsce
            var lblPosition = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(labelWidth, 25),
                Text = "Miejsce:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(lblPosition);

            numPosition = new NumericUpDown
            {
                Location = new Point(margin + labelWidth, yPos),
                Size = new Size(controlWidth, 25),
                Minimum = 1,
                Maximum = 999,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(numPosition);
            yPos += 35;

            // Punkty
            var lblPoints = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(labelWidth, 25),
                Text = "Punkty:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(lblPoints);

            numPoints = new NumericUpDown
            {
                Location = new Point(margin + labelWidth, yPos),
                Size = new Size(controlWidth, 25),
                Minimum = 1,
                Maximum = 999,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(numPoints);
            yPos += 35;

            // Czas ukończenia
            var lblTime = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(labelWidth, 25),
                Text = "Czas (hh:mm:ss):",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(lblTime);

            txtFinishTime = new MaskedTextBox
            {
                Location = new Point(margin + labelWidth, yPos),
                Size = new Size(controlWidth, 25),
                Mask = "00:00:00",
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtFinishTime);
            yPos += 35;

            // Dyskwalifikacja
            chkDisqualified = new CheckBox
            {
                Location = new Point(margin + labelWidth, yPos),
                Size = new Size(controlWidth, 25),
                Text = "DYSKWALIFIKACJA (DSQ)",
                ForeColor = AppColors.Error,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Checked = false
            };
            chkDisqualified.CheckedChanged += ChkDisqualified_CheckedChanged;
            this.Controls.Add(chkDisqualified);
            yPos += 35;

            // Notatki
            var lblNotes = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(labelWidth, 25),
                Text = "Uwagi:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(lblNotes);

            txtNotes = new TextBox
            {
                Location = new Point(margin + labelWidth, yPos),
                Size = new Size(controlWidth, 60),
                Multiline = true,
                Font = new Font("Segoe UI", 10),
                MaxLength = 300
            };
            this.Controls.Add(txtNotes);
            yPos += 75;

            // Przyciski
            btnCancel = new Controls.RoundedButton
            {
                Location = new Point(margin, yPos),
                Size = new Size(250, 50),
                Text = "Anuluj",
                BackColor = AppColors.TextHelper,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnCancel.Click += BtnCancel_Click;
            this.Controls.Add(btnCancel);

            btnSave = new Controls.RoundedButton
            {
                Location = new Point(margin + 270, yPos),
                Size = new Size(250, 50),
                Text = "Zapisz zmiany",
                BackColor = AppColors.Positive,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Załaduj dane pierwszego biegu
            LoadRaceData();
        }

        private void CmbRace_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadRaceData();
        }

        private void LoadRaceData()
        {
            if (cmbRace.SelectedIndex < 0 || cmbRace.SelectedIndex >= races.Count)
                return;

            var race = races[cmbRace.SelectedIndex];
            var result = raceResults.ContainsKey(race.Id) ? raceResults[race.Id] : null;

            if (result != null)
            {
                numPosition.Value = result.Position;
                numPoints.Value = result.Points;
                chkDisqualified.Checked = result.IsDisqualified;
                txtNotes.Text = result.Notes ?? string.Empty;

                if (result.FinishTime.HasValue)
                {
                    txtFinishTime.Text = result.FinishTime.Value.ToString(@"hh\:mm\:ss");
                }
                else
                {
                    txtFinishTime.Text = "00:00:00";
                }
            }
            else
            {
                // Brak wyniku - ustaw domyślne wartości
                numPosition.Value = 1;
                numPoints.Value = 1;
                chkDisqualified.Checked = false;
                txtNotes.Text = string.Empty;
                txtFinishTime.Text = "00:00:00";
            }
        }

        private void ChkDisqualified_CheckedChanged(object? sender, EventArgs e)
        {
            if (chkDisqualified.Checked)
            {
                numPosition.Enabled = false;
                numPoints.Enabled = false;
                txtFinishTime.Enabled = false;
            }
            else
            {
                numPosition.Enabled = true;
                numPoints.Enabled = true;
                txtFinishTime.Enabled = true;
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbRace.SelectedIndex < 0)
                {
                    MessageBox.Show("Wybierz bieg do edycji.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var race = races[cmbRace.SelectedIndex];
                var existingResult = raceResults.ContainsKey(race.Id) ? raceResults[race.Id] : null;

                TimeSpan? finishTime = null;
                if (TimeSpan.TryParse(txtFinishTime.Text, out TimeSpan parsedTime))
                {
                    finishTime = parsedTime;
                }

                if (existingResult != null)
                {
                    // Aktualizuj istniejący wynik
                    existingResult.Position = chkDisqualified.Checked ? 999 : (int)numPosition.Value;
                    existingResult.Points = chkDisqualified.Checked ? 999 : (int)numPoints.Value;
                    existingResult.FinishTime = chkDisqualified.Checked ? null : finishTime;
                    existingResult.IsDisqualified = chkDisqualified.Checked;
                    existingResult.Notes = txtNotes.Text;

                    await service.UpdateRaceResultAsync(existingResult);
                }
                else
                {
                    // Utwórz nowy wynik
                    var newResult = new RaceResult
                    {
                        RaceId = race.Id,
                        CrewId = crew.Id,
                        Position = chkDisqualified.Checked ? 999 : (int)numPosition.Value,
                        Points = chkDisqualified.Checked ? 999 : (int)numPoints.Value,
                        FinishTime = chkDisqualified.Checked ? null : finishTime,
                        IsDisqualified = chkDisqualified.Checked,
                        Notes = txtNotes.Text
                    };

                    await service.AddRaceResultAsync(newResult);
                }

                MessageBox.Show("Wynik został zapisany pomyślnie.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas zapisywania wyniku: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
