using RegattaRaceOfficer.Models;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Formularz tworzenia nowych regat
    /// </summary>
    public partial class NewRegattaForm : Form
    {
        public NewRegattaForm()
        {
            InitializeComponent();
            UpdateSignature();
            SetupDeveloperModeHandlers();
        }

        private void SetupDeveloperModeHandlers()
        {
            if (Services.DeveloperDataHelper.IsEnabled())
            {
                // Auto-fill handlers dla Developer Mode
                txtName.Click += TxtName_Click_DevMode;
                txtJury.Click += TxtJury_Click_DevMode;
            }
        }

        private void TxtName_Click_DevMode(object? sender, EventArgs e)
        {
            if (Services.DeveloperDataHelper.IsEnabled() && string.IsNullOrWhiteSpace(txtName.Text))
            {
                txtName.Text = "Regaty Testowe";
            }
        }

        private void TxtJury_Click_DevMode(object? sender, EventArgs e)
        {
            if (Services.DeveloperDataHelper.IsEnabled() && string.IsNullOrWhiteSpace(txtJury.Text))
            {
                txtJury.Text = Services.DeveloperDataHelper.GetRandomFullName() + ", " + 
                               Services.DeveloperDataHelper.GetRandomFullName() + ", " + 
                               Services.DeveloperDataHelper.GetRandomFullName();
            }
        }

        private void NewRegattaForm_Load(object? sender, EventArgs e)
        {
            // Ustaw domyślne wartości dla lokalizacji
            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                txtCity.Text = "Tychy";
            }
            if (string.IsNullOrWhiteSpace(txtWater.Text))
            {
                txtWater.Text = "Paprocany";
            }
            
            PositionControls();
        }

        private void NewRegattaForm_Resize(object? sender, EventArgs e)
        {
            PositionControls();
        }

        private void PositionControls()
        {
            // Dostosuj rozmiar scrollPanel
            scrollPanel.Size = new Size(ClientSize.Width, ClientSize.Height - 160);
            
            // Pozycjonuj przyciski
            btnBack.Location = new Point(20, ClientSize.Height - 70);
            btnNext.Location = new Point(ClientSize.Width - 220, ClientSize.Height - 70);
            
            // Pozycjonuj stopkę na środku
            lblFooter.Location = new Point((ClientSize.Width - lblFooter.Width) / 2, ClientSize.Height - 30);
        }

        private void OnFormFieldChanged(object? sender, EventArgs e)
        {
            UpdateSignature();
        }

        private void CmbClassCount_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateClassFieldsVisibility();
        }

        private void UpdateClassFieldsVisibility()
        {
            int classCount = cmbClassCount.SelectedIndex + 1;

            // Klasa 1 - zawsze widoczna
            SetClassVisibility(1, true);

            // Klasy 2-5 - widoczne w zależności od wyboru
            SetClassVisibility(2, classCount >= 2);
            SetClassVisibility(3, classCount >= 3);
            SetClassVisibility(4, classCount >= 4);
            SetClassVisibility(5, classCount >= 5);
        }

        private void SetClassVisibility(int classNumber, bool visible)
        {
            switch (classNumber)
            {
                case 1:
                    lblClass1.Visible = visible;
                    cmbClass1.Visible = visible;
                    lblClass1Crew.Visible = visible;
                    numClass1Crew.Visible = visible;
                    lblClass1Races.Visible = visible;
                    numClass1Races.Visible = visible;
                    chkClass1Discard.Visible = visible;
                    break;
                case 2:
                    lblClass2.Visible = visible;
                    cmbClass2.Visible = visible;
                    lblClass2Crew.Visible = visible;
                    numClass2Crew.Visible = visible;
                    lblClass2Races.Visible = visible;
                    numClass2Races.Visible = visible;
                    chkClass2Discard.Visible = visible;
                    break;
                case 3:
                    lblClass3.Visible = visible;
                    cmbClass3.Visible = visible;
                    lblClass3Crew.Visible = visible;
                    numClass3Crew.Visible = visible;
                    lblClass3Races.Visible = visible;
                    numClass3Races.Visible = visible;
                    chkClass3Discard.Visible = visible;
                    break;
                case 4:
                    lblClass4.Visible = visible;
                    cmbClass4.Visible = visible;
                    lblClass4Crew.Visible = visible;
                    numClass4Crew.Visible = visible;
                    lblClass4Races.Visible = visible;
                    numClass4Races.Visible = visible;
                    chkClass4Discard.Visible = visible;
                    break;
                case 5:
                    lblClass5.Visible = visible;
                    cmbClass5.Visible = visible;
                    lblClass5Crew.Visible = visible;
                    numClass5Crew.Visible = visible;
                    lblClass5Races.Visible = visible;
                    numClass5Races.Visible = visible;
                    chkClass5Discard.Visible = visible;
                    break;
            }
        }

        private void UpdateSignature()
        {
            // Tymczasowy obiekt tylko do generowania sygnatury
            var tempRegatta = new Regatta
            {
                DateFrom = dtpDateFrom.Value,
                DateTo = dtpDateTo.Value,
                Name = txtName.Text,
                LocationCity = txtCity.Text,
                LocationWater = txtWater.Text,
                Class1Name = cmbClass1.Text
            };
            
            lblSignature.Text = $"Sygnatura: {tempRegatta.GenerateSignature(DateTime.Now)}";
            txtSignature.Text = tempRegatta.Signature;
        }

        private void BtnBack_Click(object? sender, EventArgs e)
        {
            StartForm startForm = new StartForm();
            startForm.Show();
            this.Close();
        }

        private async void BtnNext_Click(object? sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    // Wyłącz przycisk żeby nie klikać 2 razy
                    btnNext.Enabled = false;
                    
                    // Utwórz świeży obiekt Regatta (bez ustawionego Id)
                    var newRegatta = CreateRegattaFromForm();
                    
                    // Zapisz do bazy danych
                    var service = Services.RegattaService.Instance;
                    var savedRegatta = await service.CreateRegattaAsync(newRegatta);
                    
                    MessageBox.Show($"Regaty utworzone pomyślnie!\nSygnatura: {savedRegatta.Signature}\nID: {savedRegatta.Id}\n\nPrzechodzimy do zgłoszeń załóg.", 
                        "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Przejdź do formularza zgłoszeń załóg
                    CrewRegistrationForm crewForm = new CrewRegistrationForm(savedRegatta.Id, this);
                    this.Hide();
                    crewForm.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd podczas zapisywania regat:\n{ex.Message}\n\nInner: {ex.InnerException?.Message}", 
                        "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnNext.Enabled = true;
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Wprowadź nazwę regat.", "Błąd walidacji", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                MessageBox.Show("Wprowadź miasto.", "Błąd walidacji", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtWater.Text))
            {
                MessageBox.Show("Wprowadź akwen.", "Błąd walidacji", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtJury.Text))
            {
                MessageBox.Show("Wprowadź komisję sędziowską.", "Błąd walidacji", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpDateFrom.Value > dtpDateTo.Value)
            {
                MessageBox.Show("Data rozpoczęcia nie może być późniejsza niż data zakończenia.", 
                    "Błąd walidacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int classCount = cmbClassCount.SelectedIndex + 1;
            
            if (classCount >= 1)
            {
                if (string.IsNullOrWhiteSpace(cmbClass1.Text))
                {
                    MessageBox.Show("Wprowadź nazwę klasy 1.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass1Crew.Value == 0)
                {
                    MessageBox.Show("Liczba załóg dla klasy 1 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass1Races.Value == 0)
                {
                    MessageBox.Show("Liczba biegów dla klasy 1 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (classCount >= 2)
            {
                if (string.IsNullOrWhiteSpace(cmbClass2.Text))
                {
                    MessageBox.Show("Wprowadź nazwę klasy 2.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass2Crew.Value == 0)
                {
                    MessageBox.Show("Liczba załóg dla klasy 2 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass2Races.Value == 0)
                {
                    MessageBox.Show("Liczba biegów dla klasy 2 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (classCount >= 3)
            {
                if (string.IsNullOrWhiteSpace(cmbClass3.Text))
                {
                    MessageBox.Show("Wprowadź nazwę klasy 3.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass3Crew.Value == 0)
                {
                    MessageBox.Show("Liczba załóg dla klasy 3 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass3Races.Value == 0)
                {
                    MessageBox.Show("Liczba biegów dla klasy 3 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (classCount >= 4)
            {
                if (string.IsNullOrWhiteSpace(cmbClass4.Text))
                {
                    MessageBox.Show("Wprowadź nazwę klasy 4.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass4Crew.Value == 0)
                {
                    MessageBox.Show("Liczba załóg dla klasy 4 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass4Races.Value == 0)
                {
                    MessageBox.Show("Liczba biegów dla klasy 4 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (classCount >= 5)
            {
                if (string.IsNullOrWhiteSpace(cmbClass5.Text))
                {
                    MessageBox.Show("Wprowadź nazwę klasy 5.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass5Crew.Value == 0)
                {
                    MessageBox.Show("Liczba załóg dla klasy 5 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (numClass5Races.Value == 0)
                {
                    MessageBox.Show("Liczba biegów dla klasy 5 musi być większa od 0.", "Błąd walidacji", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            // Walidacja unikalności klas
            var selectedClasses = new List<string>();
            if (classCount >= 1 && !string.IsNullOrWhiteSpace(cmbClass1.Text))
                selectedClasses.Add(cmbClass1.Text.Trim().ToLower());
            if (classCount >= 2 && !string.IsNullOrWhiteSpace(cmbClass2.Text))
                selectedClasses.Add(cmbClass2.Text.Trim().ToLower());
            if (classCount >= 3 && !string.IsNullOrWhiteSpace(cmbClass3.Text))
                selectedClasses.Add(cmbClass3.Text.Trim().ToLower());
            if (classCount >= 4 && !string.IsNullOrWhiteSpace(cmbClass4.Text))
                selectedClasses.Add(cmbClass4.Text.Trim().ToLower());
            if (classCount >= 5 && !string.IsNullOrWhiteSpace(cmbClass5.Text))
                selectedClasses.Add(cmbClass5.Text.Trim().ToLower());

            if (selectedClasses.Count != selectedClasses.Distinct().Count())
            {
                MessageBox.Show("Nie można wybrać tej samej klasy więcej niż raz.\nKażda klasa musi być unikalna.", 
                    "Błąd walidacji", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private Regatta CreateRegattaFromForm()
        {
            var regatta = new Regatta
            {
                Name = txtName.Text,
                LocationCity = txtCity.Text,
                LocationWater = txtWater.Text,
                DateFrom = dtpDateFrom.Value,
                DateTo = dtpDateTo.Value,
                ClassCount = cmbClassCount.SelectedIndex + 1,
                Class1Name = cmbClass1.Text,
                Class1CrewCount = (int)numClass1Crew.Value,
                Class1Races = (int)numClass1Races.Value,
                Class1HasDiscard = chkClass1Discard.Checked,
                Class2Name = cmbClass2.Text,
                Class2CrewCount = (int)numClass2Crew.Value,
                Class2Races = (int)numClass2Races.Value,
                Class2HasDiscard = chkClass2Discard.Checked,
                Class3Name = cmbClass3.Text,
                Class3CrewCount = (int)numClass3Crew.Value,
                Class3Races = (int)numClass3Races.Value,
                Class3HasDiscard = chkClass3Discard.Checked,
                Class4Name = cmbClass4.Text,
                Class4CrewCount = (int)numClass4Crew.Value,
                Class4Races = (int)numClass4Races.Value,
                Class4HasDiscard = chkClass4Discard.Checked,
                Class5Name = cmbClass5.Text,
                Class5CrewCount = (int)numClass5Crew.Value,
                Class5Races = (int)numClass5Races.Value,
                Class5HasDiscard = chkClass5Discard.Checked
            };

            // Przetwarzanie członków jury
            if (!string.IsNullOrWhiteSpace(txtJury.Text))
            {
                regatta.JuryMembers = txtJury.Text
                    .Split(',')
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .ToList();
            }

            regatta.GenerateSignature(DateTime.Now);
            return regatta;
        }
    }
}
