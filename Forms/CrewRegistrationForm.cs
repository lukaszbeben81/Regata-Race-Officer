using RegattaRaceOfficer.Models;
using RegattaRaceOfficer.Services;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Formularz zgłaszania załóg (Tabela nr.1)
    /// </summary>
    public partial class CrewRegistrationForm : Form
    {
        private readonly int regattaId;
        private readonly Form? parentForm;
        private Regatta? currentRegatta;
        private List<Crew> crews = new List<Crew>();
        private DataGridView dgvCrews = null!;
        private ComboBox cmbClassFilter = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Button btnGenerateAuto = null!;  // Przycisk developerski
        private Button btnBack = null!;
        private Button btnNext = null!;
        private Label lblRegattaInfo = null!;
        private Label lblCrewCount = null!;

        public CrewRegistrationForm(int regattaId, Form? parentForm = null)
        {
            this.regattaId = regattaId;
            this.parentForm = parentForm;
            InitializeComponent();
            this.Load += CrewRegistrationForm_Load;
        }

        private void CrewRegistrationForm_Load(object? sender, EventArgs e)
        {
            LoadRegattaData();
            PositionControls();
        }

        private void CrewRegistrationForm_Resize(object? sender, EventArgs e)
        {
            PositionControls();
        }

        private void PositionControls()
        {
            if (btnNext != null && btnBack != null && dgvCrews != null)
            {
                // Pozycjonuj przyciski nawigacji
                btnBack.Location = new Point(40, btnBack.Location.Y);
                btnNext.Location = new Point(this.ClientSize.Width - 40 - 250, btnNext.Location.Y);
                
                // Rozciągnij tabelę na całą szerokość
                dgvCrews.Width = this.ClientSize.Width - 80;
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Regatta Race Officer - Zgłoszenia Załóg";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimizeBox = true;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 700);
            this.Resize += CrewRegistrationForm_Resize;

            // Top Bar
            var topBar = new Controls.TopBar();
            topBar.Dock = DockStyle.Top;
            this.Controls.Add(topBar);

            // Panel główny ze scrollowaniem
            var mainPanel = new Panel
            {
                BackColor = AppColors.Background,
                AutoScroll = true,
                Dock = DockStyle.Fill
            };
            
            // Dodaj kontrolki w odpowiedniej kolejności
            this.Controls.Add(mainPanel);

            int yPos = 20;
            int leftMargin = 40;

            // Informacje o regatach
            lblRegattaInfo = new Label
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(800, 50),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.TextWhite,
                Text = "Ładowanie danych regat..."
            };
            mainPanel.Controls.Add(lblRegattaInfo);
            yPos += 70;

            // Tabela nr.1 - tytuł
            var lblTitle = new Label
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = AppColors.Navigation,
                Text = "Tabela nr.1 - Lista zgłoszonych"
            };
            mainPanel.Controls.Add(lblTitle);
            yPos += 40;

            // Filtr klas
            var lblFilter = new Label
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.TextHelper,
                Text = "Filtruj klasę:"
            };
            mainPanel.Controls.Add(lblFilter);

            cmbClassFilter = new ComboBox
            {
                Location = new Point(leftMargin + 160, yPos),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbClassFilter.Items.Add("Wszystkie klasy");
            cmbClassFilter.SelectedIndex = 0;
            cmbClassFilter.SelectedIndexChanged += CmbClassFilter_SelectedIndexChanged;
            mainPanel.Controls.Add(cmbClassFilter);

            // Licznik załóg - w osobnej linii żeby pomieścić wszystkie klasy
            lblCrewCount = new Label
            {
                Location = new Point(leftMargin, yPos + 35),
                AutoSize = true,
                Font = new Font("Segoe UI", 11),
                ForeColor = AppColors.TextHelper,
                Text = "Liczba załóg: 0",
                MaximumSize = new Size(this.ClientSize.Width - leftMargin * 2, 0)
            };
            mainPanel.Controls.Add(lblCrewCount);
            yPos += 80;

            // DataGridView - lista załóg
            dgvCrews = new DataGridView
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(this.ClientSize.Width - leftMargin * 2, 550),
                BackgroundColor = Color.FromArgb(45, 45, 45),
                ForeColor = AppColors.TextWhite,
                GridColor = Color.FromArgb(60, 60, 60),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            
            dgvCrews.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvCrews.DefaultCellStyle.ForeColor = AppColors.TextWhite;
            dgvCrews.DefaultCellStyle.SelectionBackColor = AppColors.Navigation;
            dgvCrews.DefaultCellStyle.SelectionForeColor = AppColors.TextWhite;
            dgvCrews.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvCrews.ColumnHeadersDefaultCellStyle.ForeColor = AppColors.TextWhite;
            dgvCrews.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvCrews.EnableHeadersVisualStyles = false;
            
            mainPanel.Controls.Add(dgvCrews);
            yPos += 570;

            // Przyciski zarządzania załogami
            int btnWidth = 220;
            int btnHeight = 50;
            int btnSpacing = 30;
            int btnY = yPos;

            btnAdd = new Controls.RoundedButton
            {
                Location = new Point(leftMargin, btnY),
                Size = new Size(btnWidth, btnHeight),
                Text = "➕ Dodaj załogę",
                BackColor = AppColors.Positive,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;
            mainPanel.Controls.Add(btnAdd);

            btnEdit = new Controls.RoundedButton
            {
                Location = new Point(leftMargin + btnWidth + btnSpacing, btnY),
                Size = new Size(btnWidth, btnHeight),
                Text = "✏️ Edytuj załogę",
                BackColor = AppColors.Warning,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;
            mainPanel.Controls.Add(btnEdit);

            btnDelete = new Controls.RoundedButton
            {
                Location = new Point(leftMargin + (btnWidth + btnSpacing) * 2, btnY),
                Size = new Size(btnWidth, btnHeight),
                Text = "🗑️ Usuń załogę",
                BackColor = AppColors.Error,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            mainPanel.Controls.Add(btnDelete);

            // Przycisk: Generuj automatycznie (tylko w trybie developera)
            if (Models.AppSettings.Instance.DeveloperMode)
            {
                btnGenerateAuto = new Controls.RoundedButton
                {
                    Location = new Point(leftMargin + (btnWidth + btnSpacing) * 3, btnY),
                    Size = new Size(btnWidth, btnHeight),
                    Text = "⚡ Generuj auto",
                    BackColor = Color.Purple,
                    ForeColor = AppColors.TextWhite,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnGenerateAuto.FlatAppearance.BorderSize = 0;
                btnGenerateAuto.Click += BtnGenerateAuto_Click;
                mainPanel.Controls.Add(btnGenerateAuto);
            }

            dgvCrews.SelectionChanged += (s, e) =>
            {
                bool hasSelection = dgvCrews.SelectedRows.Count > 0;
                btnEdit.Enabled = hasSelection;
                btnDelete.Enabled = hasSelection;
            };

            yPos += btnHeight + 40;

            // Przyciski nawigacji
            int navBtnWidth = 250;
            int navBtnHeight = 60;

            btnBack = new Controls.RoundedButton
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(navBtnWidth, navBtnHeight),
                Text = "← Wstecz",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += BtnBack_Click;
            mainPanel.Controls.Add(btnBack);

            btnNext = new Controls.RoundedButton
            {
                Location = new Point(leftMargin + 300, yPos), // Tymczasowa pozycja, będzie aktualizowana w Load
                Size = new Size(navBtnWidth, navBtnHeight),
                Text = "Dalej →",
                BackColor = AppColors.Positive,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.Click += BtnNext_Click;
            mainPanel.Controls.Add(btnNext);
            
            yPos += navBtnHeight + 50;

            // Ustaw minimalny rozmiar obszaru scrollowania
            mainPanel.AutoScrollMinSize = new Size(1000, yPos);
        }

        private async void LoadRegattaData()
        {
            try
            {
                var service = RegattaService.Instance;
                currentRegatta = await service.GetRegattaAsync(regattaId);

                if (currentRegatta != null)
                {
                    lblRegattaInfo.Text = $"Regaty: {currentRegatta.Name} | {currentRegatta.DateFrom:dd.MM.yyyy} | {currentRegatta.LocationCity}";

                    // Załaduj klasy do filtra
                    cmbClassFilter.Items.Clear();
                    cmbClassFilter.Items.Add("Wszystkie klasy");
                    if (!string.IsNullOrEmpty(currentRegatta.Class1Name)) cmbClassFilter.Items.Add(currentRegatta.Class1Name);
                    if (!string.IsNullOrEmpty(currentRegatta.Class2Name)) cmbClassFilter.Items.Add(currentRegatta.Class2Name);
                    if (!string.IsNullOrEmpty(currentRegatta.Class3Name)) cmbClassFilter.Items.Add(currentRegatta.Class3Name);
                    if (!string.IsNullOrEmpty(currentRegatta.Class4Name)) cmbClassFilter.Items.Add(currentRegatta.Class4Name);
                    if (!string.IsNullOrEmpty(currentRegatta.Class5Name)) cmbClassFilter.Items.Add(currentRegatta.Class5Name);
                    cmbClassFilter.SelectedIndex = 0;

                    await LoadCrews();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania danych regat: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCrews()
        {
            try
            {
                var service = RegattaService.Instance;
                crews = (await service.GetCrewsByRegattaAsync(regattaId)).ToList();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania załóg: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            var filteredCrews = crews.AsEnumerable();

            // Filtrowanie po klasie
            if (cmbClassFilter.SelectedIndex > 0)
            {
                string selectedClass = cmbClassFilter.SelectedItem?.ToString() ?? "";
                filteredCrews = filteredCrews.Where(c => c.Klasa == selectedClass);
            }

            var displayData = filteredCrews.OrderBy(c => c.NumerZgloszenia).Select(c => new
            {
                NrZgloszenia = c.NumerZgloszenia,
                NumerLodzi = c.NumerLodzi,
                NazwaLodzi = c.NazwaLodzi,
                TypLodzi = c.TypLodzi,
                Klasa = c.Klasa,
                Sternik = c.Sternik,
                CzlonkowieZalogi = c.CzlonkowieZalogi,
                Id = c.Id
            }).ToList();

            dgvCrews.DataSource = displayData;
            
            // Ukryj kolumnę ID
            var idColumn = dgvCrews.Columns["Id"];
            if (idColumn != null)
                idColumn.Visible = false;

            // Ustaw polskie nazwy kolumn z dostosowanymi szerokościami
            if (dgvCrews.Columns["NrZgloszenia"] != null)
            {
                dgvCrews.Columns["NrZgloszenia"]!.HeaderText = "Nr Zgłoszenia";
                dgvCrews.Columns["NrZgloszenia"]!.Width = 80;
                dgvCrews.Columns["NrZgloszenia"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }
            if (dgvCrews.Columns["NumerLodzi"] != null)
            {
                dgvCrews.Columns["NumerLodzi"]!.HeaderText = "Numer Łodzi";
                dgvCrews.Columns["NumerLodzi"]!.Width = 240; // x2: 120 * 2
                dgvCrews.Columns["NumerLodzi"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }
            if (dgvCrews.Columns["NazwaLodzi"] != null)
            {
                dgvCrews.Columns["NazwaLodzi"]!.HeaderText = "Nazwa Łodzi";
                dgvCrews.Columns["NazwaLodzi"]!.FillWeight = 96; // +20%: 80 * 1.2
            }
            if (dgvCrews.Columns["TypLodzi"] != null)
            {
                dgvCrews.Columns["TypLodzi"]!.HeaderText = "Typ Łodzi";
                dgvCrews.Columns["TypLodzi"]!.FillWeight = 72; // +20%: 60 * 1.2
            }
            if (dgvCrews.Columns["Klasa"] != null)
            {
                dgvCrews.Columns["Klasa"]!.HeaderText = "Klasa";
                dgvCrews.Columns["Klasa"]!.Width = 300; // x3: 100 * 3
                dgvCrews.Columns["Klasa"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            }
            if (dgvCrews.Columns["Sternik"] != null)
            {
                dgvCrews.Columns["Sternik"]!.HeaderText = "Sternik";
                dgvCrews.Columns["Sternik"]!.FillWeight = 78; // +30%: 60 * 1.3
            }
            if (dgvCrews.Columns["CzlonkowieZalogi"] != null)
            {
                dgvCrews.Columns["CzlonkowieZalogi"]!.HeaderText = "Członkowie Załogi";
                dgvCrews.Columns["CzlonkowieZalogi"]!.FillWeight = 154; // Zmniejszone: 300 - (16+12+18) = 154
            }

            // Zliczanie załóg per klasa
            if (currentRegatta != null)
            {
                var classCounts = new List<string>();
                int totalAdded = 0;
                int totalExpected = 0;

                // Klasa 1
                if (!string.IsNullOrEmpty(currentRegatta.Class1Name))
                {
                    int added = crews.Count(c => c.Klasa == currentRegatta.Class1Name);
                    int expected = currentRegatta.Class1CrewCount;
                    classCounts.Add($"{currentRegatta.Class1Name} {added}/{expected}");
                    totalAdded += added;
                    totalExpected += expected;
                }

                // Klasa 2
                if (!string.IsNullOrEmpty(currentRegatta.Class2Name))
                {
                    int added = crews.Count(c => c.Klasa == currentRegatta.Class2Name);
                    int expected = currentRegatta.Class2CrewCount;
                    classCounts.Add($"{currentRegatta.Class2Name} {added}/{expected}");
                    totalAdded += added;
                    totalExpected += expected;
                }

                // Klasa 3
                if (!string.IsNullOrEmpty(currentRegatta.Class3Name))
                {
                    int added = crews.Count(c => c.Klasa == currentRegatta.Class3Name);
                    int expected = currentRegatta.Class3CrewCount;
                    classCounts.Add($"{currentRegatta.Class3Name} {added}/{expected}");
                    totalAdded += added;
                    totalExpected += expected;
                }

                // Klasa 4
                if (!string.IsNullOrEmpty(currentRegatta.Class4Name))
                {
                    int added = crews.Count(c => c.Klasa == currentRegatta.Class4Name);
                    int expected = currentRegatta.Class4CrewCount;
                    classCounts.Add($"{currentRegatta.Class4Name} {added}/{expected}");
                    totalAdded += added;
                    totalExpected += expected;
                }

                // Klasa 5
                if (!string.IsNullOrEmpty(currentRegatta.Class5Name))
                {
                    int added = crews.Count(c => c.Klasa == currentRegatta.Class5Name);
                    int expected = currentRegatta.Class5CrewCount;
                    classCounts.Add($"{currentRegatta.Class5Name} {added}/{expected}");
                    totalAdded += added;
                    totalExpected += expected;
                }

                lblCrewCount.Text = "Dodano: " + string.Join(" | ", classCounts);

                // Wyłącz przycisk dodawania jeśli wszystkie załogi zostały dodane
                btnAdd.Enabled = totalAdded < totalExpected;
            }
            else
            {
                lblCrewCount.Text = $"Liczba załóg: {filteredCrews.Count()} / {crews.Count}";
                btnAdd.Enabled = true;
            }
        }

        private void CmbClassFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (currentRegatta == null) return;

            // Sprawdź limit 42 załóg
            if (crews.Count >= 42)
            {
                MessageBox.Show("Osiągnięto maksymalny limit 42 załóg.\n\nNie można dodać więcej załóg do regat.", 
                    "Limit załóg", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sprawdź czy można jeszcze dodawać załogi
            if (!btnAdd.Enabled)
            {
                MessageBox.Show("Wszystkie zadeklarowane załogi zostały już dodane.", "Limit osiągnięty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dialog = new CrewEditDialog(regattaId, currentRegatta);
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _ = LoadCrews();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvCrews.SelectedRows.Count == 0 || currentRegatta == null) return;

            var idCell = dgvCrews.SelectedRows[0].Cells["Id"];
            if (idCell?.Value == null) return;

            int crewId = (int)idCell.Value;
            var crew = crews.FirstOrDefault(c => c.Id == crewId);

            if (crew != null)
            {
                var dialog = new CrewEditDialog(regattaId, currentRegatta, crew);
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _ = LoadCrews();
                }
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCrews.SelectedRows.Count == 0) return;

            var idCell = dgvCrews.SelectedRows[0].Cells["Id"];
            if (idCell?.Value == null) return;

            int crewId = (int)idCell.Value;
            var crew = crews.FirstOrDefault(c => c.Id == crewId);

            if (crew != null)
            {
                var result = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć załogę:\n{crew.Sternik} ({crew.NazwaLodzi})?",
                    "Potwierdzenie usunięcia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var service = RegattaService.Instance;
                        await service.DeleteCrewAsync(crewId);
                        MessageBox.Show("Załoga została usunięta.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadCrews();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Błąd podczas usuwania załogi: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnBack_Click(object? sender, EventArgs e)
        {
            if (parentForm != null)
            {
                parentForm.Show();
                this.Close();
            }
            else
            {
                NewRegattaForm newRegattaForm = new NewRegattaForm();
                newRegattaForm.Show();
                this.Close();
            }
        }

        private void BtnNext_Click(object? sender, EventArgs e)
        {
            if (crews.Count == 0)
            {
                MessageBox.Show("Dodaj przynajmniej jedną załogę przed rozpoczęciem wyścigu.", 
                    "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Walidacja liczby załóg dla każdej klasy
            if (currentRegatta != null)
            {
                var validationErrors = new List<string>();

                if (!string.IsNullOrEmpty(currentRegatta.Class1Name))
                {
                    int count = crews.Count(c => c.Klasa == currentRegatta.Class1Name);
                    if (count != currentRegatta.Class1CrewCount)
                        validationErrors.Add($"Klasa {currentRegatta.Class1Name}: zadeklarowano {currentRegatta.Class1CrewCount} załóg, zgłoszono {count}");
                }
                if (!string.IsNullOrEmpty(currentRegatta.Class2Name))
                {
                    int count = crews.Count(c => c.Klasa == currentRegatta.Class2Name);
                    if (count != currentRegatta.Class2CrewCount)
                        validationErrors.Add($"Klasa {currentRegatta.Class2Name}: zadeklarowano {currentRegatta.Class2CrewCount} załóg, zgłoszono {count}");
                }
                if (!string.IsNullOrEmpty(currentRegatta.Class3Name))
                {
                    int count = crews.Count(c => c.Klasa == currentRegatta.Class3Name);
                    if (count != currentRegatta.Class3CrewCount)
                        validationErrors.Add($"Klasa {currentRegatta.Class3Name}: zadeklarowano {currentRegatta.Class3CrewCount} załóg, zgłoszono {count}");
                }
                if (!string.IsNullOrEmpty(currentRegatta.Class4Name))
                {
                    int count = crews.Count(c => c.Klasa == currentRegatta.Class4Name);
                    if (count != currentRegatta.Class4CrewCount)
                        validationErrors.Add($"Klasa {currentRegatta.Class4Name}: zadeklarowano {currentRegatta.Class4CrewCount} załóg, zgłoszono {count}");
                }
                if (!string.IsNullOrEmpty(currentRegatta.Class5Name))
                {
                    int count = crews.Count(c => c.Klasa == currentRegatta.Class5Name);
                    if (count != currentRegatta.Class5CrewCount)
                        validationErrors.Add($"Klasa {currentRegatta.Class5Name}: zadeklarowano {currentRegatta.Class5CrewCount} załóg, zgłoszono {count}");
                }

                if (validationErrors.Any())
                {
                    MessageBox.Show(
                        "Liczba zgłoszonych załóg nie zgadza się z zadeklarowaną:\n\n" + string.Join("\n", validationErrors),
                        "Błąd walidacji",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }
            }

            RaceForm raceForm = new RaceForm(regattaId);
            raceForm.Show();
            this.Close();
        }

        private async void BtnGenerateAuto_Click(object? sender, EventArgs e)
        {
            if (currentRegatta == null) return;

            // Tablice z polskimi imionami i nazwiskami
            string[] maleFirstNames = { "Jan", "Piotr", "Andrzej", "Krzysztof", "Stanisław", "Tomasz", "Paweł", "Józef", "Marcin", "Marek", "Adam", "Wojciech", "Michał", "Jakub", "Łukasz" };
            string[] femaleFirstNames = { "Anna", "Maria", "Katarzyna", "Małgorzata", "Agnieszka", "Barbara", "Ewa", "Elżbieta", "Zofia", "Joanna", "Magdalena", "Monika", "Natalia", "Aleksandra", "Karolina" };
            string[] surnames = { "Nowak", "Kowalski", "Wiśniewski", "Wójcik", "Kowalczyk", "Kamiński", "Lewandowski", "Zieliński", "Szymański", "Woźniak", "Dąbrowski", "Kozłowski", "Jankowski", "Mazur", "Kwiatkowski", "Krawczyk", "Piotrowski", "Grabowski", "Pawłowski", "Michalski" };
            string[] boatTypes = { "Optimist", "Laser", "470", "RS Feva", "Cadet", "Hobie Cat", "Flying Dutchman", "Snipe", "Mirror" };
            string[] romanNumerals = { "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };

            Random rand = new Random();

            // Potwierdź akcję
            var confirmResult = MessageBox.Show(
                "Czy na pewno wygenerować automatycznie wszystkie załogi?\n\n" +
                "Ta operacja utworzy załogi zgodnie z zadeklarowanymi ilościami dla każdej klasy.",
                "Generowanie załóg",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult != DialogResult.Yes)
                return;

            int generatedCount = 0;
            int maxRegistrationNumber = crews.Any() ? crews.Max(c => c.NumerZgloszenia) : 0;

            var service = RegattaService.Instance;

            // Generuj załogi dla każdej klasy
            var classesToGenerate = new List<(string Name, int Count)>();

            if (!string.IsNullOrEmpty(currentRegatta.Class1Name) && currentRegatta.Class1CrewCount > 0)
                classesToGenerate.Add((currentRegatta.Class1Name, currentRegatta.Class1CrewCount));
            if (!string.IsNullOrEmpty(currentRegatta.Class2Name) && currentRegatta.Class2CrewCount > 0)
                classesToGenerate.Add((currentRegatta.Class2Name, currentRegatta.Class2CrewCount));
            if (!string.IsNullOrEmpty(currentRegatta.Class3Name) && currentRegatta.Class3CrewCount > 0)
                classesToGenerate.Add((currentRegatta.Class3Name, currentRegatta.Class3CrewCount));
            if (!string.IsNullOrEmpty(currentRegatta.Class4Name) && currentRegatta.Class4CrewCount > 0)
                classesToGenerate.Add((currentRegatta.Class4Name, currentRegatta.Class4CrewCount));
            if (!string.IsNullOrEmpty(currentRegatta.Class5Name) && currentRegatta.Class5CrewCount > 0)
                classesToGenerate.Add((currentRegatta.Class5Name, currentRegatta.Class5CrewCount));

            foreach (var (className, crewCount) in classesToGenerate)
            {
                // Sprawdź ile załóg już istnieje w tej klasie
                int existingCount = crews.Count(c => c.Klasa == className);
                int toGenerate = crewCount - existingCount;

                if (toGenerate <= 0) continue; // Już są wszystkie załogi w tej klasie

                for (int i = 0; i < toGenerate; i++)
                {
                    maxRegistrationNumber++;

                    // Losuj sternika
                    bool isMale = rand.Next(2) == 0;
                    string sternikFirstName = isMale ? maleFirstNames[rand.Next(maleFirstNames.Length)] : femaleFirstNames[rand.Next(femaleFirstNames.Length)];
                    string sternikLastName = surnames[rand.Next(surnames.Length)];
                    string sternik = $"{sternikFirstName} {sternikLastName}";

                    // Losuj członków załogi (0-2 osoby)
                    int crewMemberCount = rand.Next(3);
                    List<string> crewMembers = new List<string>();
                    for (int j = 0; j < crewMemberCount; j++)
                    {
                        bool isMaleCrew = rand.Next(2) == 0;
                        string crewFirstName = isMaleCrew ? maleFirstNames[rand.Next(maleFirstNames.Length)] : femaleFirstNames[rand.Next(femaleFirstNames.Length)];
                        string crewLastName = surnames[rand.Next(surnames.Length)];
                        crewMembers.Add($"{crewFirstName} {crewLastName}");
                    }

                    // Generuj dane łodzi
                    string boatType = boatTypes[rand.Next(boatTypes.Length)];
                    string classAbbr = className.Length >= 3 ? className.Substring(0, 3).ToUpper() : className.ToUpper();
                    string boatNumber = $"POL-{classAbbr}-{rand.Next(100, 999)}";
                    string boatName = $"{surnames[rand.Next(surnames.Length)]} {romanNumerals[rand.Next(romanNumerals.Length)]}";

                    var newCrew = new Models.Crew
                    {
                        RegattaId = regattaId,
                        NumerZgloszenia = maxRegistrationNumber,
                        NumerLodzi = boatNumber,
                        NazwaLodzi = boatName,
                        TypLodzi = boatType,
                        Klasa = className,
                        Sternik = sternik,
                        CzlonkowieZalogi = crewMembers.Any() ? string.Join(", ", crewMembers) : ""
                    };

                    await service.AddCrewAsync(newCrew);
                    generatedCount++;
                }
            }

            // Odśwież listę załóg
            await LoadCrews();

            MessageBox.Show(
                $"Wygenerowano {generatedCount} załóg.\n\nŁącznie w regatach jest teraz {crews.Count} załóg.",
                "Generowanie zakończone",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
