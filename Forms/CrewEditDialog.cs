using RegattaRaceOfficer.Models;
using RegattaRaceOfficer.Services;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Okno dialogowe do dodawania/edycji załogi
    /// </summary>
    public class CrewEditDialog : Form
    {
        private readonly int regattaId;
        private readonly Regatta regatta;
        private readonly Crew? existingCrew;
        private readonly bool isEditMode;
        private int nextRegistrationNumber;

        private Label lblNumerZgloszenia = null!;
        private TextBox txtNumerLodzi = null!;
        private TextBox txtNazwaLodzi = null!;
        private TextBox txtTypLodzi = null!;
        private ComboBox cmbKlasa = null!;
        private TextBox txtSternik = null!;
        private TextBox txtCzlonkowieZalogi = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public CrewEditDialog(int regattaId, Regatta regatta, Crew? crew = null)
        {
            this.regattaId = regattaId;
            this.regatta = regatta;
            this.existingCrew = crew;
            this.isEditMode = crew != null;

            InitializeComponent();
            SetupDeveloperModeHandlers();
            _ = LoadDataAsync();
        }

        private void SetupDeveloperModeHandlers()
        {
            if (Services.DeveloperDataHelper.IsEnabled())
            {
                txtSternik.Click += TxtSternik_Click_DevMode;
                txtNazwaLodzi.Click += TxtNazwaLodzi_Click_DevMode;
                txtTypLodzi.Click += TxtTypLodzi_Click_DevMode;
                txtCzlonkowieZalogi.Click += TxtCzlonkowieZalogi_Click_DevMode;
            }
        }

        private void TxtSternik_Click_DevMode(object? sender, EventArgs e)
        {
            if (Services.DeveloperDataHelper.IsEnabled() && string.IsNullOrWhiteSpace(txtSternik.Text))
            {
                txtSternik.Text = Services.DeveloperDataHelper.GetRandomFullName();
            }
        }

        private void TxtNazwaLodzi_Click_DevMode(object? sender, EventArgs e)
        {
            if (Services.DeveloperDataHelper.IsEnabled() && string.IsNullOrWhiteSpace(txtNazwaLodzi.Text))
            {
                txtNazwaLodzi.Text = Services.DeveloperDataHelper.GetRandomBoatName();
            }
        }

        private void TxtTypLodzi_Click_DevMode(object? sender, EventArgs e)
        {
            if (Services.DeveloperDataHelper.IsEnabled() && string.IsNullOrWhiteSpace(txtTypLodzi.Text))
            {
                txtTypLodzi.Text = Services.DeveloperDataHelper.GetRandomBoatType();
            }
        }

        private void TxtCzlonkowieZalogi_Click_DevMode(object? sender, EventArgs e)
        {
            if (Services.DeveloperDataHelper.IsEnabled() && string.IsNullOrWhiteSpace(txtCzlonkowieZalogi.Text))
            {
                Random rand = new Random();
                int memberCount = rand.Next(1, 4); // 1-3 members
                List<string> members = new List<string>();
                for (int i = 0; i < memberCount; i++)
                {
                    members.Add(Services.DeveloperDataHelper.GetRandomFullName());
                }
                txtCzlonkowieZalogi.Text = string.Join(", ", members);
            }
        }

        private void InitializeComponent()
        {
            this.Text = isEditMode ? "Edycja załogi" : "Dodawanie załogi";
            this.Size = new Size(700, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppColors.Background;

            int yPos = 20;
            int leftMargin = 30;
            int labelWidth = 250;
            int controlWidth = 600;

            // Nr. Zgłoszenia (tylko do wyświetlenia, auto-increment)
            AddLabel("Nr. Zgłoszenia:", leftMargin, yPos, labelWidth);
            lblNumerZgloszenia = new Label
            {
                Location = new Point(leftMargin, yPos + 25),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = AppColors.Navigation,
                Text = "..."
            };
            this.Controls.Add(lblNumerZgloszenia);
            yPos += 65;

            // Klasa - pierwsze pole, większe i wytłuszczone
            AddLabel("Klasa *:", leftMargin, yPos, labelWidth);
            cmbKlasa = new ComboBox
            {
                Location = new Point(leftMargin, yPos + 25),
                Size = new Size(controlWidth, 40),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                DropDownStyle = ComboBoxStyle.DropDownList,
                ForeColor = AppColors.Navigation
            };
            this.Controls.Add(cmbKlasa);
            yPos += 70;

            // Numer łodzi
            AddLabel("Numer łodzi lub numer zgłoszenia (max 20 znaków):", leftMargin, yPos, labelWidth);
            txtNumerLodzi = AddTextBox(leftMargin, yPos + 25, controlWidth);
            txtNumerLodzi.MaxLength = 20;
            yPos += 70;

            // Nazwa łodzi (obowiązkowe)
            AddLabel("Nazwa łodzi *:", leftMargin, yPos, labelWidth);
            txtNazwaLodzi = AddTextBox(leftMargin, yPos + 25, controlWidth);
            yPos += 70;

            // Typ łodzi (opcjonalne)
            AddLabel("Typ łodzi (opcjonalne, max 30 znaków):", leftMargin, yPos, labelWidth);
            txtTypLodzi = AddTextBox(leftMargin, yPos + 25, controlWidth);
            txtTypLodzi.MaxLength = 30;
            yPos += 70;

            // Sternik
            AddLabel("Imię i nazwisko sternika *:", leftMargin, yPos, labelWidth);
            txtSternik = AddTextBox(leftMargin, yPos + 25, controlWidth);
            txtSternik.TextChanged += TxtSternik_TextChanged;
            yPos += 70;

            // Członkowie załogi
            AddLabel("Członkowie załogi (oddzieleni przecinkami):", leftMargin, yPos, controlWidth);
            txtCzlonkowieZalogi = new TextBox
            {
                Location = new Point(leftMargin, yPos + 25),
                Size = new Size(controlWidth, 60),
                Font = new Font("Segoe UI", 11),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtCzlonkowieZalogi);
            yPos += 110;

            // Przyciski
            int btnWidth = 150;
            int btnHeight = 45;

            btnCancel = new Controls.RoundedButton
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(btnWidth, btnHeight),
                Text = "Anuluj",
                BackColor = AppColors.Error,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnCancel);

            btnSave = new Controls.RoundedButton
            {
                Location = new Point(leftMargin + controlWidth - btnWidth, yPos),
                Size = new Size(btnWidth, btnHeight),
                Text = isEditMode ? "Zapisz" : "Dodaj",
                BackColor = AppColors.Positive,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            this.CancelButton = btnCancel;
            this.AcceptButton = btnSave;
        }

        private Label AddLabel(string text, int x, int y, int width)
        {
            var label = new Label
            {
                Location = new Point(x, y),
                Size = new Size(width, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.TextHelper,
                Text = text
            };
            this.Controls.Add(label);
            return label;
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var textBox = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(textBox);
            return textBox;
        }

        private async Task LoadDataAsync()
        {
            // Załaduj klasy
            if (!string.IsNullOrEmpty(regatta.Class1Name)) cmbKlasa.Items.Add(regatta.Class1Name);
            if (!string.IsNullOrEmpty(regatta.Class2Name)) cmbKlasa.Items.Add(regatta.Class2Name);
            if (!string.IsNullOrEmpty(regatta.Class3Name)) cmbKlasa.Items.Add(regatta.Class3Name);
            if (!string.IsNullOrEmpty(regatta.Class4Name)) cmbKlasa.Items.Add(regatta.Class4Name);
            if (!string.IsNullOrEmpty(regatta.Class5Name)) cmbKlasa.Items.Add(regatta.Class5Name);

            if (cmbKlasa.Items.Count > 0)
                cmbKlasa.SelectedIndex = 0;

            // Pobierz następny numer zgłoszenia
            var service = RegattaService.Instance;
            var crews = await service.GetCrewsByRegattaAsync(regattaId);
            nextRegistrationNumber = crews.Any() ? crews.Max(c => c.NumerZgloszenia) + 1 : 1;

            // Jeśli edycja, załaduj dane
            if (existingCrew != null)
            {
                lblNumerZgloszenia.Text = existingCrew.NumerZgloszenia.ToString();
                txtNumerLodzi.Text = existingCrew.NumerLodzi;
                txtNazwaLodzi.Text = existingCrew.NazwaLodzi;
                txtTypLodzi.Text = existingCrew.TypLodzi ?? "";
                cmbKlasa.Text = existingCrew.Klasa;
                txtSternik.Text = existingCrew.Sternik;
                txtCzlonkowieZalogi.Text = existingCrew.CzlonkowieZalogi ?? "";
            }
            else
            {
                // Nowa załoga - ustaw domyślne wartości
                lblNumerZgloszenia.Text = nextRegistrationNumber.ToString();
                string defaultNumerLodzi = $"{nextRegistrationNumber}-{regatta.Signature}";
                txtNumerLodzi.Text = defaultNumerLodzi;
                txtNumerLodzi.SelectAll();
                txtNumerLodzi.Focus();
            }
        }

        private void TxtSternik_TextChanged(object? sender, EventArgs e)
        {
            // Jeśli nazwa łodzi jest pusta lub jest domyślną wartością, zaktualizuj ją
            if (!isEditMode && string.IsNullOrWhiteSpace(txtNazwaLodzi.Text))
            {
                UpdateDefaultBoatName();
            }
        }

        private void UpdateDefaultBoatName()
        {
            if (!string.IsNullOrWhiteSpace(txtSternik.Text))
            {
                string defaultName = $"{lblNumerZgloszenia.Text} {txtSternik.Text}";
                txtNazwaLodzi.Text = defaultName;
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                btnSave.Enabled = false;

                var service = RegattaService.Instance;

                if (isEditMode && existingCrew != null)
                {
                    // Edycja
                    existingCrew.NumerLodzi = txtNumerLodzi.Text.Trim();
                    existingCrew.NazwaLodzi = txtNazwaLodzi.Text.Trim();
                    existingCrew.TypLodzi = txtTypLodzi.Text.Trim();
                    existingCrew.Klasa = cmbKlasa.Text;
                    existingCrew.Sternik = txtSternik.Text.Trim();
                    existingCrew.CzlonkowieZalogi = txtCzlonkowieZalogi.Text.Trim();

                    await service.UpdateCrewAsync(existingCrew);
                    MessageBox.Show("Załoga została zaktualizowana.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Dodawanie
                    var newCrew = new Crew
                    {
                        RegattaId = regattaId,
                        NumerZgloszenia = nextRegistrationNumber,
                        NumerLodzi = txtNumerLodzi.Text.Trim(),
                        NazwaLodzi = txtNazwaLodzi.Text.Trim(),
                        TypLodzi = txtTypLodzi.Text.Trim(),
                        Klasa = cmbKlasa.Text,
                        Sternik = txtSternik.Text.Trim(),
                        CzlonkowieZalogi = txtCzlonkowieZalogi.Text.Trim()
                    };

                    await service.AddCrewAsync(newCrew);
                    MessageBox.Show("Załoga została dodana.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas zapisywania załogi: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = true;
            }
        }

        private bool ValidateForm()
        {
            if (cmbKlasa.SelectedIndex < 0)
            {
                MessageBox.Show("Wybierz klasę.", "Błąd walidacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbKlasa.Focus();
                return false;
            }

            // Sprawdź limit załóg dla wybranej klasy (tylko przy dodawaniu lub zmianie klasy)
            if (!isEditMode || (existingCrew != null && existingCrew.Klasa != cmbKlasa.Text))
            {
                string selectedClass = cmbKlasa.Text;
                int maxCrews = 0;
                
                if (selectedClass == regatta.Class1Name) maxCrews = regatta.Class1CrewCount;
                else if (selectedClass == regatta.Class2Name) maxCrews = regatta.Class2CrewCount;
                else if (selectedClass == regatta.Class3Name) maxCrews = regatta.Class3CrewCount;
                else if (selectedClass == regatta.Class4Name) maxCrews = regatta.Class4CrewCount;
                else if (selectedClass == regatta.Class5Name) maxCrews = regatta.Class5CrewCount;

                // Pobierz aktualną liczbę załóg w tej klasie
                var service = RegattaService.Instance;
                var allCrews = service.GetCrewsByRegattaAsync(regattaId).Result;
                int currentCount = allCrews.Count(c => c.Klasa == selectedClass);

                // Jeśli edytujemy i zmieniamy klasę, nie liczymy obecnej załogi
                if (isEditMode && existingCrew != null && existingCrew.Klasa != selectedClass)
                {
                    // Aktualna załoga jest w innej klasie, więc nie odejmujemy
                }
                else if (isEditMode && existingCrew != null)
                {
                    // Edytujemy w tej samej klasie, odejmij obecną załogę
                    currentCount--;
                }

                if (currentCount >= maxCrews)
                {
                    MessageBox.Show($"Osiągnięto limit załóg dla klasy {selectedClass}.\nMaksymalnie: {maxCrews}, Dodano: {currentCount}", 
                        "Limit załóg", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbKlasa.Focus();
                    return false;
                }
            }

            if (string.IsNullOrWhiteSpace(txtNumerLodzi.Text))
            {
                MessageBox.Show("Wprowadź numer łodzi.", "Błąd walidacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumerLodzi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNazwaLodzi.Text))
            {
                MessageBox.Show("Wprowadź nazwę łodzi.", "Błąd walidacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNazwaLodzi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTypLodzi.Text))
            {
                MessageBox.Show("Wprowadź typ łodzi.", "Błąd walidacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTypLodzi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSternik.Text))
            {
                MessageBox.Show("Wprowadź imię i nazwisko sternika.", "Błąd walidacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSternik.Focus();
                return false;
            }

            return true;
        }
    }
}
