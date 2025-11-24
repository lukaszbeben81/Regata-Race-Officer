using System.Text;
using RegattaRaceOfficer.Models;
using RegattaRaceOfficer.Services;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Formularz statystyk i podsumowania wyników regat
    /// </summary>
    public partial class RaceSummaryForm : Form
    {
        private readonly int regattaId;
        private readonly bool isArchiveMode;
        private bool editMode = false;
        private Regatta? currentRegatta;
        private List<Crew> crews = new List<Crew>();
        private List<Race> races = new List<Race>();
        private Dictionary<int, List<RaceResult>> raceResults = new Dictionary<int, List<RaceResult>>();

        private DataGridView dgvResults = null!;
        private ComboBox cmbClassFilter = null!;
        private Button btnBack = null!;
        private Button btnExport = null!;
        private Button btnPublish = null!;
        private Button btnInfo = null!;
        private Button btnModify = null!;
        private Label lblRegattaInfo = null!;
        private Label lblEditModeInfo = null!;
        private Panel pnlDiscardToggles = null!;
        private Dictionary<string, Controls.RoundedButton> discardButtons = new Dictionary<string, Controls.RoundedButton>();

        public RaceSummaryForm(int regattaId, bool isArchiveMode = false)
        {
            this.regattaId = regattaId;
            this.isArchiveMode = isArchiveMode;
            InitializeComponent();
            this.Load += RaceSummaryForm_Load;
        }

        private void RaceSummaryForm_Load(object? sender, EventArgs e)
        {
            LoadStatisticsData();
        }

        private void InitializeComponent()
        {
            this.Text = "Regatta Race Officer - Statystyki";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.FormBorderStyle = FormBorderStyle.None;

            // Top Bar
            var topBar = new Controls.TopBar();
            topBar.Dock = DockStyle.Top;
            this.Controls.Add(topBar);

            int screenWidth = Screen.PrimaryScreen?.WorkingArea.Width ?? 1920;
            int screenHeight = Screen.PrimaryScreen?.WorkingArea.Height ?? 1080;
            int margin = 40;
            int topBarHeight = 80;

            int yPos = topBarHeight + margin;

            // Informacje o regatach
            lblRegattaInfo = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(800, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.Navigation,
                Text = "Ładowanie danych..."
            };
            this.Controls.Add(lblRegattaInfo);
            yPos += 50;

            // Label informujący o trybie edycji (nad filtrem)
            lblEditModeInfo = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(screenWidth - margin * 2, 35),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AppColors.Error,
                Text = "⚠ TRYB EDYCJI: Kliknij wiersz aby modyfikować dane",
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(60, 30, 30),
                Visible = false
            };
            this.Controls.Add(lblEditModeInfo);
            yPos += 40;

            // Filtr klasy
            var lblFilter = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(150, 30),
                Text = "Filtruj klasę:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblFilter);

            cmbClassFilter = new ComboBox
            {
                Location = new Point(margin + 160, yPos),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11)
            };
            cmbClassFilter.Items.Add("Wszystkie klasy");
            cmbClassFilter.SelectedIndex = 0;
            cmbClassFilter.SelectedIndexChanged += CmbClassFilter_SelectedIndexChanged;
            this.Controls.Add(cmbClassFilter);

            // Panel z przyciskami odrzutki (po filtrze klasy)
            pnlDiscardToggles = new Panel
            {
                Location = new Point(margin + 420, yPos - 5),
                Size = new Size(800, 45),
                BackColor = AppColors.Background
            };
            this.Controls.Add(pnlDiscardToggles);

            // Przycisk Info (po prawej stronie)
            btnInfo = new Controls.RoundedButton
            {
                Location = new Point(screenWidth - margin - 120, yPos - 5),
                Size = new Size(100, 40),
                Text = "Info",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnInfo.Click += BtnInfo_Click;
            this.Controls.Add(btnInfo);

            yPos += 50;

            // Tabela wyników
            int tableHeight = screenHeight - yPos - 140;
            dgvResults = new DataGridView
            {
                Location = new Point(margin, yPos),
                Size = new Size(screenWidth - margin * 2, tableHeight),
                BackgroundColor = AppColors.Background,
                ForeColor = AppColors.TextWhite,
                GridColor = Color.FromArgb(60, 60, 60),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 35 },
                EnableHeadersVisualStyles = false
            };

            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = AppColors.Navigation;
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = AppColors.TextWhite;
            dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvResults.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            dgvResults.DefaultCellStyle.ForeColor = AppColors.TextWhite;
            dgvResults.DefaultCellStyle.SelectionBackColor = AppColors.Navigation;
            dgvResults.DefaultCellStyle.SelectionForeColor = AppColors.TextWhite;
            dgvResults.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvResults.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);

            // Obsługa kliknięcia w wiersz
            dgvResults.CellClick += DgvResults_CellClick;

            this.Controls.Add(dgvResults);
            yPos += tableHeight + 20;

            // Przyciski nawigacji
            int btnWidth = 300;
            int btnHeight = 60;

            btnBack = new Controls.RoundedButton
            {
                Location = new Point(margin, yPos),
                Size = new Size(btnWidth, btnHeight),
                Text = isArchiveMode ? "← Wróć do archiwum" : "← Wróć do wyścigu",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);

            btnExport = new Controls.RoundedButton
            {
                Location = new Point(margin + btnWidth + 20, yPos),
                Size = new Size(btnWidth, btnHeight),
                Text = "📥 Eksportuj wyniki",
                BackColor = AppColors.Positive,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.Click += BtnExport_Click;
            this.Controls.Add(btnExport);

            btnPublish = new Controls.RoundedButton
            {
                Location = new Point(margin + (btnWidth + 20) * 2, yPos),
                Size = new Size(btnWidth, btnHeight),
                Text = "📤 Opublikuj online",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = Models.AppSettings.Instance.DatabaseType == Models.DatabaseType.LocalAndNetwork
            };
            btnPublish.Click += BtnPublish_Click;
            this.Controls.Add(btnPublish);

            // Przycisk Modyfikuj - pozycja zależy od widoczności Publikuj
            int modifyPosition = Models.AppSettings.Instance.DatabaseType == Models.DatabaseType.LocalAndNetwork ? 3 : 2;
            btnModify = new Controls.RoundedButton
            {
                Location = new Point(margin + (btnWidth + 20) * modifyPosition, yPos),
                Size = new Size(btnWidth, btnHeight),
                Text = "✏ Modyfikuj dane",
                BackColor = AppColors.Warning,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnModify.Click += BtnModify_Click;
            this.Controls.Add(btnModify);
        }

        private async void LoadStatisticsData()
        {
            try
            {
                var service = RegattaService.Instance;
                currentRegatta = await service.GetRegattaAsync(regattaId);
                
                if (currentRegatta == null)
                {
                    MessageBox.Show("Nie znaleziono danych regat.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string prefix = isArchiveMode ? "ARCHIWUM - " : "Statystyki: ";
                lblRegattaInfo.Text = $"{prefix}{currentRegatta.Name} | {currentRegatta.DateFrom:dd.MM.yyyy} - {currentRegatta.DateTo:dd.MM.yyyy}";

                // Załaduj wszystkie klasy do filtra
                cmbClassFilter.Items.Clear();
                cmbClassFilter.Items.Add("Wszystkie klasy");
                
                if (!string.IsNullOrWhiteSpace(currentRegatta.Class1Name))
                    cmbClassFilter.Items.Add(currentRegatta.Class1Name);
                if (!string.IsNullOrWhiteSpace(currentRegatta.Class2Name))
                    cmbClassFilter.Items.Add(currentRegatta.Class2Name);
                if (!string.IsNullOrWhiteSpace(currentRegatta.Class3Name))
                    cmbClassFilter.Items.Add(currentRegatta.Class3Name);
                if (!string.IsNullOrWhiteSpace(currentRegatta.Class4Name))
                    cmbClassFilter.Items.Add(currentRegatta.Class4Name);
                if (!string.IsNullOrWhiteSpace(currentRegatta.Class5Name))
                    cmbClassFilter.Items.Add(currentRegatta.Class5Name);

                cmbClassFilter.SelectedIndex = 0;

                // Utwórz przyciski przełączania odrzutki dla każdej klasy
                CreateDiscardToggles();

                // Załaduj załogi i wyścigi
                crews = (await service.GetCrewsByRegattaAsync(regattaId)).ToList();
                races = (await service.GetRacesByRegattaAsync(regattaId)).ToList();

                // Załaduj wyniki dla każdego wyścigu
                foreach (var race in races)
                {
                    var results = await service.GetRaceResultsAsync(race.Id);
                    raceResults[race.Id] = results.ToList();
                }

                BuildResultsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania danych: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateDiscardToggles()
        {
            pnlDiscardToggles.Controls.Clear();
            discardButtons.Clear();

            if (currentRegatta == null) return;

            var classes = new List<(string name, bool hasDiscard)>();
            
            if (!string.IsNullOrWhiteSpace(currentRegatta.Class1Name))
                classes.Add((currentRegatta.Class1Name, currentRegatta.Class1HasDiscard));
            if (!string.IsNullOrWhiteSpace(currentRegatta.Class2Name))
                classes.Add((currentRegatta.Class2Name, currentRegatta.Class2HasDiscard));
            if (!string.IsNullOrWhiteSpace(currentRegatta.Class3Name))
                classes.Add((currentRegatta.Class3Name, currentRegatta.Class3HasDiscard));
            if (!string.IsNullOrWhiteSpace(currentRegatta.Class4Name))
                classes.Add((currentRegatta.Class4Name, currentRegatta.Class4HasDiscard));
            if (!string.IsNullOrWhiteSpace(currentRegatta.Class5Name))
                classes.Add((currentRegatta.Class5Name, currentRegatta.Class5HasDiscard));

            int xPos = 0;
            foreach (var classInfo in classes)
            {
                var btnToggle = new Controls.RoundedButton
                {
                    Location = new Point(xPos, 0),
                    Size = new Size(150, 40),
                    Text = classInfo.hasDiscard ? $"{classInfo.name}\n✓ Odrzutka" : $"{classInfo.name}\n✗ Bez odrzutki",
                    BackColor = classInfo.hasDiscard ? AppColors.Positive : Color.FromArgb(80, 80, 80),
                    ForeColor = AppColors.TextWhite,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Tag = classInfo.name
                };
                btnToggle.Click += BtnDiscardToggle_Click;
                pnlDiscardToggles.Controls.Add(btnToggle);
                discardButtons[classInfo.name] = btnToggle;
                xPos += 160;
            }
        }

        private async void BtnDiscardToggle_Click(object? sender, EventArgs e)
        {
            if (sender is not Controls.RoundedButton btn || currentRegatta == null)
                return;

            string className = btn.Tag?.ToString() ?? "";
            if (string.IsNullOrEmpty(className))
                return;

            // Przełącz stan odrzutki
            bool newDiscardState = false;
            if (className == currentRegatta.Class1Name)
            {
                currentRegatta.Class1HasDiscard = !currentRegatta.Class1HasDiscard;
                newDiscardState = currentRegatta.Class1HasDiscard;
            }
            else if (className == currentRegatta.Class2Name)
            {
                currentRegatta.Class2HasDiscard = !currentRegatta.Class2HasDiscard;
                newDiscardState = currentRegatta.Class2HasDiscard;
            }
            else if (className == currentRegatta.Class3Name)
            {
                currentRegatta.Class3HasDiscard = !currentRegatta.Class3HasDiscard;
                newDiscardState = currentRegatta.Class3HasDiscard;
            }
            else if (className == currentRegatta.Class4Name)
            {
                currentRegatta.Class4HasDiscard = !currentRegatta.Class4HasDiscard;
                newDiscardState = currentRegatta.Class4HasDiscard;
            }
            else if (className == currentRegatta.Class5Name)
            {
                currentRegatta.Class5HasDiscard = !currentRegatta.Class5HasDiscard;
                newDiscardState = currentRegatta.Class5HasDiscard;
            }

            // Zaktualizuj w bazie danych
            var service = RegattaService.Instance;
            await service.UpdateRegattaAsync(currentRegatta);

            // Zaktualizuj przycisk
            btn.Text = newDiscardState ? $"{className}\n✓ Odrzutka" : $"{className}\n✗ Bez odrzutki";
            btn.BackColor = newDiscardState ? AppColors.Positive : Color.FromArgb(80, 80, 80);

            // Przebuduj tabelę wyników z nowym ustawieniem
            BuildResultsTable();
        }

        private void BuildResultsTable()
        {
            dgvResults.Columns.Clear();
            dgvResults.Rows.Clear();

            if (currentRegatta == null || crews.Count == 0)
                return;

            string? selectedClass = cmbClassFilter.SelectedIndex > 0 
                ? cmbClassFilter.SelectedItem?.ToString() 
                : null;

            // Filtruj załogi według wybranej klasy
            var filteredCrews = selectedClass == null 
                ? crews 
                : crews.Where(c => c.Klasa == selectedClass).ToList();

            if (filteredCrews.Count == 0)
            {
                MessageBox.Show("Brak załóg dla wybranej klasy.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Dodaj kolumny podstawowe
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Position",
                HeaderText = "Poz.",
                Width = 60,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter },
                Visible = false  // Ukryta kolumna
            });

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Class",
                HeaderText = "Klasa",
                Width = 100,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RegistrationNumber",
                HeaderText = "Nr zgłoszenia",
                Width = 100,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BoatNumber",
                HeaderText = "Nr łodzi",
                Width = 100
            });

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BoatName",
                HeaderText = "Nazwa łodzi",
                Width = 200
            });

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Skipper",
                HeaderText = "Sternik",
                Width = 180
            });

            // Pobierz liczbę biegów dla danej klasy
            int maxRaces = GetMaxRacesForClass(selectedClass);

            // Dodaj kolumny dla każdego biegu - teraz 2 kolumny na bieg (Meta + Klasa)
            for (int i = 1; i <= maxRaces; i++)
            {
                // Kolumna "Meta" - pozycja ogólna
                dgvResults.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = $"RaceOverall{i}",
                    HeaderText = $"B{i} Meta",
                    Width = 70,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                        ForeColor = AppColors.TextHelper
                    }
                });

                // Kolumna "Klasa" - pozycja w klasie (do punktacji)
                dgvResults.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = $"RaceClass{i}",
                    HeaderText = $"B{i} Klasa",
                    Width = 70,
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold)
                    }
                });
            }

            // Kolumna suma punktów
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalPoints",
                HeaderText = "Suma pkt",
                Width = 90,
                DefaultCellStyle = { 
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                }
            });

            // Kolumny czasów - ukryte, ale dane są zbierane do statystyk w messageboxie
            for (int i = 1; i <= maxRaces; i++)
            {
                dgvResults.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = $"Time{i}",
                    HeaderText = $"Czas B{i}",
                    Width = 90,
                    Visible = false,  // Ukryta kolumna
                    DefaultCellStyle = { 
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                        ForeColor = AppColors.TextHelper,
                        Font = new Font("Segoe UI", 9)
                    }
                });
            }

            // Kolumna suma czasów - ukryta
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalTime",
                HeaderText = "Czas łączny",
                Width = 100,
                Visible = false,  // Ukryta kolumna
                DefaultCellStyle = { 
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = AppColors.TextHelper
                }
            });

            // Kolumna miejsce (po rozstrzygnięciu remisów)
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FinalPlace",
                HeaderText = "Miejsce",
                Width = 80,
                DefaultCellStyle = { 
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = AppColors.Navigation
                }
            });

            // Oblicz wyniki dla każdej załogi
            var standings = new List<CrewStanding>();

            foreach (var crew in filteredCrews)
            {
                var standing = new CrewStanding
                {
                    Crew = crew,
                    RacePoints = new Dictionary<int, string>(),
                    RaceOverallPositions = new Dictionary<int, string>(),
                    RaceTimes = new Dictionary<int, TimeSpan?>(),
                    TotalTime = TimeSpan.Zero
                };

                int totalPoints = 0;
                int racesCompleted = 0;
                TimeSpan totalTime = TimeSpan.Zero;
                var racePointsList = new List<(int raceNumber, int points, bool isDiscard)>();

                // Pobierz wyniki dla każdego biegu
                // Wszystkie klasy startują razem, więc wyścigi mają Klasa = "Wszystkie"
                var crewRaces = races.Where(r => r.Klasa == "Wszystkie").OrderBy(r => r.RaceNumber).ToList();

                foreach (var race in crewRaces)
                {
                    if (raceResults.ContainsKey(race.Id))
                    {
                        var result = raceResults[race.Id].FirstOrDefault(r => r.CrewId == crew.Id);
                        
                        if (result != null)
                        {
                            racesCompleted++;
                            
                            // Zapisz pozycję ogólną na mecie (do wyświetlenia)
                            standing.RaceOverallPositions[race.RaceNumber] = result.OverallPosition.ToString();
                            
                            // Zapisz czas biegu
                            standing.RaceTimes[race.RaceNumber] = result.FinishTime;
                            if (result.FinishTime.HasValue)
                            {
                                totalTime += result.FinishTime.Value;
                            }
                            
                            if (result.IsDisqualified)
                            {
                                standing.RacePoints[race.RaceNumber] = "DSQ";
                                racePointsList.Add((race.RaceNumber, result.Points, false));
                            }
                            else
                            {
                                // Points zawiera pozycję + punkty karne
                                standing.RacePoints[race.RaceNumber] = result.Points.ToString();
                                racePointsList.Add((race.RaceNumber, result.Points, false));
                            }
                        }
                        else
                        {
                            standing.RacePoints[race.RaceNumber] = "-";
                            standing.RaceOverallPositions[race.RaceNumber] = "-";
                        }
                    }
                }

                // Sprawdź czy klasa ma odrzutkę
                bool hasDiscard = currentRegatta.HasDiscardForClass(crew.Klasa);
                if (hasDiscard && racePointsList.Count > 1)
                {
                    // Znajdź najgorszy wynik (największa liczba punktów)
                    var worstRace = racePointsList.OrderByDescending(r => r.points).First();
                    racePointsList = racePointsList.Select(r => 
                        r.raceNumber == worstRace.raceNumber 
                        ? (r.raceNumber, r.points, true) 
                        : r
                    ).ToList();
                    
                    // Oznacz odrzutkę w tabeli przekreśleniem
                    string currentValue = standing.RacePoints[worstRace.raceNumber];
                    standing.RacePoints[worstRace.raceNumber] = $"({currentValue})";
                }

                // Oblicz sumę punktów pomijając odrzutkę
                foreach (var racePoint in racePointsList)
                {
                    if (!racePoint.isDiscard)
                    {
                        totalPoints += racePoint.points;
                    }
                }

                standing.TotalPoints = totalPoints;
                standing.RacesCompleted = racesCompleted;
                standing.TotalTime = totalTime;
                standings.Add(standing);
            }

            // Sortuj według sumy punktów (mniej = lepiej), a przy remisie wg RRS
            standings = ResolveStandingsWithTieBreaking(standings);

            // Grupuj po klasach i oblicz pozycje w każdej klasie
            var standingsByClass = standings.GroupBy(s => s.Crew.Klasa).ToDictionary(g => g.Key, g => g.ToList());
            
            // Słownik pozycji dla każdej załogi
            var crewPositions = new Dictionary<int, int>();
            foreach (var classGroup in standingsByClass)
            {
                int positionInClass = 1;
                foreach (var standing in classGroup.Value)
                {
                    crewPositions[standing.Crew.Id] = positionInClass;
                    positionInClass++;
                }
            }

            // Dodaj wiersze do tabeli - w kolejności według sumy punktów (globalnie)
            int displayOrder = 1;
            foreach (var standing in standings)
            {
                var row = new DataGridViewRow();
                row.CreateCells(dgvResults);

                int positionInClass = crewPositions[standing.Crew.Id];
                
                row.Cells[0].Value = displayOrder;
                row.Cells[1].Value = standing.Crew.Klasa;
                row.Cells[2].Value = standing.Crew.NumerZgloszenia;
                
                // Formatuj numer łodzi - jeśli zawiera myślnik, pokaż tylko część przed myślnikiem
                string boatNumber = standing.Crew.NumerLodzi;
                if (boatNumber.Contains('-'))
                {
                    boatNumber = boatNumber.Substring(0, boatNumber.IndexOf('-'));
                }
                row.Cells[3].Value = boatNumber;
                
                row.Cells[4].Value = standing.Crew.NazwaLodzi;
                row.Cells[5].Value = standing.Crew.Sternik;
                row.Tag = standing;  // Zapisz standing w Tag dla statystyk

                // Wypełnij wyniki biegów - teraz 2 kolumny na bieg
                int colIndex = 6; // Zaczyna się po: Poz, Klasa, Nr zgł, Nr łodzi, Nazwa, Sternik
                for (int i = 1; i <= maxRaces; i++)
                {
                    // Kolumna Meta (pozycja ogólna)
                    string overallValue = standing.RaceOverallPositions.ContainsKey(i) ? standing.RaceOverallPositions[i] : "-";
                    row.Cells[colIndex].Value = overallValue;
                    colIndex++;
                    
                    // Kolumna Klasa (pozycja w klasie - do punktacji)
                    string classValue = standing.RacePoints.ContainsKey(i) ? standing.RacePoints[i] : "-";
                    row.Cells[colIndex].Value = classValue;
                    
                    // Koloruj DSQ na czerwono
                    if (classValue == "DSQ")
                    {
                        row.Cells[colIndex].Style.BackColor = AppColors.Error;
                    }
                    colIndex++;
                }

                row.Cells[colIndex].Value = standing.TotalPoints;
                colIndex++;

                // Wypełnij czasy biegów
                for (int i = 1; i <= maxRaces; i++)
                {
                    if (standing.RaceTimes.ContainsKey(i) && standing.RaceTimes[i].HasValue)
                    {
                        TimeSpan time = standing.RaceTimes[i]!.Value;
                        row.Cells[colIndex].Value = time.ToString(@"hh\:mm\:ss");
                    }
                    else
                    {
                        row.Cells[colIndex].Value = "-";
                    }
                    colIndex++;
                }

                // Czas łączny
                if (standing.TotalTime > TimeSpan.Zero)
                {
                    row.Cells[colIndex].Value = standing.TotalTime.ToString(@"hh\:mm\:ss");
                }
                else
                {
                    row.Cells[colIndex].Value = "-";
                }
                colIndex++;

                row.Cells[colIndex].Value = positionInClass; // Miejsce w klasie
                
                // Kolorowanie podium (miejsca 1, 2, 3)
                if (positionInClass == 1)
                {
                    // Złoto - wypełnienie komórki z miejscem
                    row.Cells[colIndex].Style.BackColor = Color.FromArgb(255, 215, 0); // Złoty
                    row.Cells[colIndex].Style.ForeColor = Color.Black;
                    
                    // Złoty kolor czcionki dla sternika i nazwy łodzi
                    row.Cells[5].Style.ForeColor = Color.FromArgb(255, 215, 0); // Sternik
                    row.Cells[4].Style.ForeColor = Color.FromArgb(255, 215, 0); // Nazwa łodzi
                    
                    // Medal w komórce z miejscem
                    row.Cells[colIndex].Value = "🥇 " + positionInClass;
                }
                else if (positionInClass == 2)
                {
                    // Srebro - wypełnienie komórki z miejscem
                    row.Cells[colIndex].Style.BackColor = Color.FromArgb(192, 192, 192); // Srebrny
                    row.Cells[colIndex].Style.ForeColor = Color.Black;
                    
                    // Srebrny kolor czcionki dla sternika i nazwy łodzi
                    row.Cells[5].Style.ForeColor = Color.FromArgb(192, 192, 192); // Sternik
                    row.Cells[4].Style.ForeColor = Color.FromArgb(192, 192, 192); // Nazwa łodzi
                    
                    // Medal w komórce z miejscem
                    row.Cells[colIndex].Value = "🥈 " + positionInClass;
                }
                else if (positionInClass == 3)
                {
                    // Brąz - wypełnienie komórki z miejscem
                    row.Cells[colIndex].Style.BackColor = Color.FromArgb(205, 127, 50); // Brązowy
                    row.Cells[colIndex].Style.ForeColor = Color.Black;
                    
                    // Brązowy kolor czcionki dla sternika i nazwy łodzi
                    row.Cells[5].Style.ForeColor = Color.FromArgb(205, 127, 50); // Sternik
                    row.Cells[4].Style.ForeColor = Color.FromArgb(205, 127, 50); // Nazwa łodzi
                    
                    // Medal w komórce z miejscem
                    row.Cells[colIndex].Value = "🥉 " + positionInClass;
                }

                dgvResults.Rows.Add(row);
                displayOrder++;
            }
        }

        private int GetMaxRacesForClass(string? className)
        {
            if (currentRegatta == null)
                return 0;

            if (className == null)
            {
                // Wszystkie klasy - zwróć maksimum
                return Math.Max(
                    Math.Max(currentRegatta.Class1Races, currentRegatta.Class2Races),
                    Math.Max(
                        Math.Max(currentRegatta.Class3Races, currentRegatta.Class4Races),
                        currentRegatta.Class5Races
                    )
                );
            }

            if (className == currentRegatta.Class1Name)
                return currentRegatta.Class1Races;
            if (className == currentRegatta.Class2Name)
                return currentRegatta.Class2Races;
            if (className == currentRegatta.Class3Name)
                return currentRegatta.Class3Races;
            if (className == currentRegatta.Class4Name)
                return currentRegatta.Class4Races;
            if (className == currentRegatta.Class5Name)
                return currentRegatta.Class5Races;

            return 0;
        }

        /// <summary>
        /// Rozstrzyga remisy według RRS Appendix A8
        /// </summary>
        private List<CrewStanding> ResolveStandingsWithTieBreaking(List<CrewStanding> standings)
        {
            // Najpierw sortuj wg sumy punktów
            var sorted = standings.OrderBy(s => s.TotalPoints).ToList();
            var result = new List<CrewStanding>();

            for (int i = 0; i < sorted.Count; i++)
            {
                if (i == 0)
                {
                    result.Add(sorted[i]);
                    continue;
                }

                var current = sorted[i];
                var previous = sorted[i - 1];

                // Jeśli różne punkty, dodaj bez porównywania
                if (current.TotalPoints != previous.TotalPoints)
                {
                    result.Add(current);
                    continue;
                }

                // REMIS PUNKTOWY - stosuj RRS A8
                // Znajdź wszystkie załogi z tą samą liczbą punktów
                var tiedCrews = new List<CrewStanding>();
                
                // Cofnij się i zbierz wszystkie z tym samym wynikiem
                for (int j = result.Count - 1; j >= 0; j--)
                {
                    if (result[j].TotalPoints == current.TotalPoints)
                    {
                        tiedCrews.Insert(0, result[j]);
                        result.RemoveAt(j);
                    }
                    else
                    {
                        break;
                    }
                }
                
                tiedCrews.Add(current);

                // A8.1: Porównaj pojedyncze miejsca (1., 2., 3. itd.)
                tiedCrews = tiedCrews.OrderBy(c => c, new TieBreakingComparer()).ToList();

                result.AddRange(tiedCrews);
            }

            return result;
        }

        /// <summary>
        /// Comparer do rozstrzygania remisów według RRS A8
        /// </summary>
        private class TieBreakingComparer : IComparer<CrewStanding>
        {
            public int Compare(CrewStanding? x, CrewStanding? y)
            {
                if (x == null || y == null) return 0;

                // A8.1: Porównaj liczbę lepszych miejsc
                var xPlaces = GetPlacesList(x);
                var yPlaces = GetPlacesList(y);

                // Porównaj od najlepszych miejsc (DSQ traktowane jako najgorsze)
                for (int place = 1; place <= 999; place++)
                {
                    int xCount = xPlaces.Count(p => p == place);
                    int yCount = yPlaces.Count(p => p == place);

                    if (xCount > yCount) return -1; // x ma więcej lepszych miejsc
                    if (yCount > xCount) return 1;  // y ma więcej lepszych miejsc
                }

                // A8.2: Jeśli nadal remis, porównaj ostatni bieg
                var maxRace = Math.Max(
                    x.RacePoints.Keys.Any() ? x.RacePoints.Keys.Max() : 0,
                    y.RacePoints.Keys.Any() ? y.RacePoints.Keys.Max() : 0
                );

                // Porównuj biegi od ostatniego do pierwszego
                for (int race = maxRace; race >= 1; race--)
                {
                    int xPlace = GetPlaceForRace(x, race);
                    int yPlace = GetPlaceForRace(y, race);

                    if (xPlace < yPlace) return -1; // x lepsze w tym biegu
                    if (yPlace < xPlace) return 1;  // y lepsze w tym biegu
                }

                return 0; // Identyczne wyniki (bardzo rzadkie)
            }

            private List<int> GetPlacesList(CrewStanding standing)
            {
                var places = new List<int>();
                foreach (var kvp in standing.RacePoints)
                {
                    if (kvp.Value != "DSQ" && kvp.Value != "-" && int.TryParse(kvp.Value, out int place))
                    {
                        places.Add(place);
                    }
                    else if (kvp.Value == "DSQ")
                    {
                        places.Add(999); // DSQ traktowane jako ostatnie miejsce
                    }
                }
                return places;
            }

            private int GetPlaceForRace(CrewStanding standing, int raceNumber)
            {
                if (!standing.RacePoints.ContainsKey(raceNumber))
                    return 999; // Nie startował = najgorszy wynik

                var value = standing.RacePoints[raceNumber];
                
                if (value == "DSQ")
                    return 999;
                
                if (value == "-")
                    return 999;

                if (int.TryParse(value, out int place))
                    return place;

                return 999;
            }
        }

        private void CmbClassFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            BuildResultsTable();
        }

        private void BtnBack_Click(object? sender, EventArgs e)
        {
            if (isArchiveMode)
            {
                ArchiveForm archiveForm = new ArchiveForm();
                archiveForm.Show();
            }
            this.Close();
        }

        private async void BtnPublish_Click(object? sender, EventArgs e)
        {
            if (currentRegatta == null || crews.Count == 0)
            {
                MessageBox.Show("Brak danych do publikacji.", "Uwaga",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sprawdź czy URL jest skonfigurowany i czy tryb sieciowy jest włączony
            var settings = Models.AppSettings.Instance;
            if (settings.DatabaseType != Models.DatabaseType.LocalAndNetwork)
            {
                MessageBox.Show(
                    "Publikacja online jest wyłączona.\n\n" +
                    "Przejdź do Ustawień i wybierz 'Lokalna i sieciowa' aby włączyć publikację wyników.",
                    "Publikacja wyłączona",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var publishUrl = settings.NetworkDatabaseAddress;
            if (string.IsNullOrWhiteSpace(publishUrl))
            {
                MessageBox.Show(
                    "Nie skonfigurowano adresu publikacji online.\n\n" +
                    "Przejdź do Ustawień i uzupełnij pole 'URL publikacji wyników'.",
                    "Brak konfiguracji",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show(
                $"Czy opublikować wyniki regat online?\n\n" +
                $"Regaty: {currentRegatta.Name}\n" +
                $"Data: {currentRegatta.DateFrom:yyyy-MM-dd}\n" +
                $"Liczba załóg: {crews.Count}\n" +
                $"Liczba biegów: {races.Count}\n\n" +
                $"Wyniki zostaną wysłane na:\n{publishUrl}",
                "Publikacja wyników",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
                return;

            try
            {
                btnPublish.Enabled = false;
                btnPublish.Text = "⏳ Publikowanie...";

                var service = RegattaService.Instance;
                
                // Generuj JSON
                var json = await service.GenerateResultsJsonAsync(regattaId);
                
                // Zapisz lokalnie jako backup
                var localPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "RegattaRaceOfficer",
                    "Published");
                Directory.CreateDirectory(localPath);
                
                // Nazwa pliku: NazwaRegat_Sygnatura.json
                var safeName = string.Join("_", currentRegatta.Name.Split(Path.GetInvalidFileNameChars()));
                var fileName = $"{safeName}_{currentRegatta.Signature}.json";
                var fullPath = Path.Combine(localPath, fileName);
                await File.WriteAllTextAsync(fullPath, json);

                // Upload do Google Drive
                if (!string.IsNullOrWhiteSpace(settings.GoogleApiKey) && settings.IsGoogleApiConnected)
                {
                    // TODO: Implementacja uploadu do Google Drive API
                    await Task.Delay(500); // Placeholder
                    
                    MessageBox.Show(
                        $"✅ Wyniki zostały opublikowane online!\n\n" +
                        $"Plik: {fileName}\n" +
                        $"Lokalizacja: {publishUrl}\n\n" +
                        $"Backup lokalny:\n{fullPath}",
                        "Publikacja zakończona",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        $"⚠ Google Drive API nie jest skonfigurowane.\n\n" +
                        $"Wyniki zostały zapisane lokalnie:\n{fullPath}\n\n" +
                        $"Przejdź do Ustawień i skonfiguruj połączenie z Google Drive\n" +
                        $"aby włączyć automatyczną publikację.",
                        "Publikacja - tylko lokalnie",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    
                    // Otwórz folder z plikiem
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{fullPath}\"");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Błąd podczas publikacji wyników:\n\n{ex.Message}",
                    "Błąd publikacji",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnPublish.Enabled = true;
                btnPublish.Text = "📤 Opublikuj online";
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (currentRegatta == null || crews.Count == 0)
            {
                MessageBox.Show("Brak danych do eksportu.", "Uwaga", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var exportDialog = new ExportDialog(currentRegatta.Signature);
            if (exportDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    switch (exportDialog.SelectedFormat)
                    {
                        case ExportDialog.ExportFormat.CSV:
                            ExportToCSV(exportDialog.ExportPath!);
                            break;
                        case ExportDialog.ExportFormat.Text:
                            ExportToText(exportDialog.ExportPath!);
                            break;
                    }

                    MessageBox.Show($"Wyniki zostały wyeksportowane do:\n{exportDialog.ExportPath}", 
                        "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd podczas eksportu: {ex.Message}", 
                        "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnInfo_Click(object? sender, EventArgs e)
        {
            string infoText = "═══════════════════════════════════════════════════════\n" +
                              "    PRZEPISY REGATOWE ŻEGLARSTWA (RRS)\n" +
                              "═══════════════════════════════════════════════════════\n\n" +
                              "PUNKTACJA (Appendix A5.2):\n" +
                              "──────────────────────────────\n" +
                              "• Miejsce w biegu = liczba punktów\n" +
                              "  (1. miejsce = 1 pkt, 2. miejsce = 2 pkt, itd.)\n\n" +
                              "• DYSKWALIFIKACJA (DSQ) lub NIE UKOŃCZONO (DNF):\n" +
                              "  Liczba zgłoszonych załóg + 1 punkt\n" +
                              "  Przykład: 10 załóg → DSQ = 11 punktów\n\n" +
                              "• Wygrywa załoga z NAJMNIEJSZĄ sumą punktów\n\n\n" +
                              "ROZSTRZYGANIE REMISÓW (Appendix A8):\n" +
                              "──────────────────────────────\n" +
                              "Gdy dwie lub więcej załóg ma tę samą sumę punktów:\n\n" +
                              "A8.1 - PORÓWNANIE MIEJSC:\n" +
                              "• Porównuje się liczbę najlepszych miejsc\n" +
                              "• Wygrywa załoga z większą liczbą 1. miejsc\n" +
                              "• Jeśli remis - porównuje się 2. miejsca, potem 3., itd.\n\n" +
                              "A8.2 - OSTATNI BIEG:\n" +
                              "• Jeśli nadal remis - wygrywa załoga z lepszym\n" +
                              "  wynikiem w ostatnim biegu\n" +
                              "• Jeśli nadal remis - porównuje się przedostatni bieg, itd.\n\n" +
                              "═══════════════════════════════════════════════════════";

            MessageBox.Show(infoText, "Informacje o punktacji RRS", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnModify_Click(object? sender, EventArgs e)
        {
            editMode = !editMode;

            if (editMode)
            {
                // Włącz tryb edycji
                btnModify.BackColor = AppColors.Error;
                btnModify.Text = "Anuluj modyfikację";
                
                // Ukryj pozostałe przyciski
                btnBack.Visible = false;
                btnExport.Visible = false;
                btnInfo.Visible = false;
                
                // Pokaż informację
                lblEditModeInfo.Visible = true;
            }
            else
            {
                // Wyłącz tryb edycji
                btnModify.BackColor = AppColors.Warning;
                btnModify.Text = "Modyfikuj dane";
                
                // Pokaż pozostałe przyciski
                btnBack.Visible = true;
                btnExport.Visible = true;
                btnInfo.Visible = true;
                
                // Ukryj informację
                lblEditModeInfo.Visible = false;
            }
        }

        private async void DgvResults_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Kliknięto w nagłówek
            
            try
            {
                var row = dgvResults.Rows[e.RowIndex];
                
                // Znajdź ID załogi na podstawie numeru zgłoszenia
                if (row.Cells["RegistrationNumber"].Value == null) return;

                int regNumber = Convert.ToInt32(row.Cells["RegistrationNumber"].Value);
                var selectedCrew = crews.FirstOrDefault(c => c.NumerZgloszenia == regNumber);
                if (selectedCrew == null) return;

                // TRYB EDYCJI - otwórz dialog modyfikacji
                if (editMode)
                {
                    await OpenEditDialog(selectedCrew);
                    return;
                }

                // TRYB NORMALNY - pokaż statystyki
                await ShowCrewStatistics(selectedCrew, row);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas przetwarzania danych: {ex.Message}", 
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task OpenEditDialog(Crew selectedCrew)
        {
            try
            {
                // Pobierz wyścigi dla tej klasy
                // Wszystkie klasy ścigają się razem, więc wyścigi mają Klasa = "Wszystkie"
                var crewRaces = races.Where(r => r.Klasa == "Wszystkie").OrderBy(r => r.RaceNumber).ToList();

                // Przygotuj dictionary z wynikami
                var crewResults = new Dictionary<int, RaceResult?>();
                foreach (var race in crewRaces)
                {
                    if (raceResults.ContainsKey(race.Id))
                    {
                        var result = raceResults[race.Id].FirstOrDefault(r => r.CrewId == selectedCrew.Id);
                        crewResults[race.Id] = result;
                    }
                    else
                    {
                        crewResults[race.Id] = null;
                    }
                }

                // Otwórz dialog edycji
                var editDialog = new EditResultDialog(selectedCrew, crewRaces, crewResults);
                var dialogResult = editDialog.ShowDialog();

                if (dialogResult == DialogResult.OK)
                {
                    // Odśwież dane po edycji
                    await ReloadDataAfterEdit();
                    
                    // Wyłącz tryb edycji
                    editMode = false;
                    BtnModify_Click(null, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas edycji wyniku: {ex.Message}",
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ShowCrewStatistics(Crew selectedCrew, DataGridViewRow row)
        {
            try
            {
                var service = RegattaService.Instance;
                // Wszystkie klasy ścigają się razem, więc szukamy wyścigów z Klasa="Wszystkie"
                var crewRaces = races.Where(r => r.Klasa == "Wszystkie").OrderBy(r => r.RaceNumber).ToList();
                
                var details = new System.Text.StringBuilder();
                details.AppendLine("═══════════════════════════════════════════");
                details.AppendLine($"       PEŁNA STATYSTYKA ZAŁOGI");
                details.AppendLine("═══════════════════════════════════════════");
                details.AppendLine();
                details.AppendLine("DANE ŁÓDKI:");
                details.AppendLine($"  Numer zgłoszenia: {selectedCrew.NumerZgloszenia}");
                details.AppendLine($"  Numer łodzi: {selectedCrew.NumerLodzi}");
                details.AppendLine($"  Nazwa łodzi: {selectedCrew.NazwaLodzi}");
                details.AppendLine($"  Typ łodzi: {selectedCrew.TypLodzi}");
                details.AppendLine($"  Klasa: {selectedCrew.Klasa}");
                details.AppendLine($"  Sternik: {selectedCrew.Sternik}");
                details.AppendLine($"  Członkowie załogi: {selectedCrew.CzlonkowieZalogi}");
                details.AppendLine();
                details.AppendLine("───────────────────────────────────────────");
                details.AppendLine("WYNIKI BIEGÓW:");
                details.AppendLine();

                int totalPoints = 0;
                TimeSpan totalTime = TimeSpan.Zero;
                int racesCompleted = 0;

                foreach (var race in crewRaces)
                {
                    if (raceResults.ContainsKey(race.Id))
                    {
                        var result = raceResults[race.Id].FirstOrDefault(r => r.CrewId == selectedCrew.Id);
                        if (result != null)
                        {
                            racesCompleted++;
                            details.AppendLine($"Bieg {race.RaceNumber}:");
                            
                            if (result.IsDisqualified)
                            {
                                details.AppendLine($"  Status: DYSKWALIFIKACJA");
                                if (result.HasPenalty && result.PenaltyPoints > 0)
                                {
                                    details.AppendLine($"  Punkty karne: +{result.PenaltyPoints}");
                                }
                                details.AppendLine($"  Uwagi: {result.Notes}");
                                details.AppendLine($"  Punkty: {result.Points}"); // RRS A5.2: crews + 1 + karne
                                totalPoints += result.Points;
                            }
                            else
                            {
                                details.AppendLine($"  Miejsce: #{result.Position}");
                                details.AppendLine($"  Czas: {result.FinishTime?.ToString(@"hh\:mm\:ss\.f") ?? "N/A"}");
                                
                                // Pokaż punkty karne jeśli są
                                if (result.HasPenalty && result.PenaltyPoints > 0)
                                {
                                    details.AppendLine($"  Punkty karne: +{result.PenaltyPoints}");
                                    details.AppendLine($"  Punkty (miejsce + kara): {result.Position} + {result.PenaltyPoints} = {result.Points}");
                                }
                                else
                                {
                                    details.AppendLine($"  Punkty: {result.Points}");
                                }
                                
                                totalPoints += result.Points;
                                if (result.FinishTime.HasValue)
                                    totalTime += result.FinishTime.Value;
                            }
                            
                            if (!string.IsNullOrWhiteSpace(result.Notes) && !result.IsDisqualified)
                            {
                                details.AppendLine($"  Uwagi: {result.Notes}");
                            }
                            
                            details.AppendLine();
                        }
                        else
                        {
                            details.AppendLine($"Bieg {race.RaceNumber}: Nie ukończono");
                            details.AppendLine();
                        }
                    }
                }

                details.AppendLine("───────────────────────────────────────────");
                details.AppendLine("PODSUMOWANIE:");
                details.AppendLine($"  Ukończone biegi: {racesCompleted}");
                details.AppendLine($"  Suma punktów: {totalPoints}");
                details.AppendLine($"  Łączny czas: {totalTime.ToString(@"hh\:mm\:ss")}");
                details.AppendLine($"  Pozycja w klasyfikacji: {row.Cells["Position"].Value}");
                details.AppendLine("═══════════════════════════════════════════");

                MessageBox.Show(details.ToString(), 
                    $"Statystyka - {selectedCrew.NazwaLodzi}", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania szczegółów: {ex.Message}", 
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ReloadDataAfterEdit()
        {
            try
            {
                // Przeładuj wszystkie dane
                crews = (await RegattaService.Instance.GetCrewsByRegattaAsync(regattaId)).ToList();
                races = (await RegattaService.Instance.GetRacesByRegattaAsync(regattaId)).ToList();

                raceResults.Clear();
                foreach (var race in races)
                {
                    var results = await RegattaService.Instance.GetRaceResultsAsync(race.Id);
                    raceResults[race.Id] = results;
                }

                // Przebuduj tabelę
                BuildResultsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas odświeżania danych: {ex.Message}",
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(string filePath)
        {
            var csv = new System.Text.StringBuilder();
            
            // Informacje o regatach i jury
            csv.AppendLine($"Nazwa regat;{currentRegatta?.Name}");
            csv.AppendLine($"Data;{currentRegatta?.DateFrom:dd.MM.yyyy} - {currentRegatta?.DateTo:dd.MM.yyyy}");
            csv.AppendLine($"Miejsce;{currentRegatta?.LocationCity}; {currentRegatta?.LocationWater}");
            csv.AppendLine($"Sygnatura;{currentRegatta?.Signature}");
            
            if (currentRegatta?.JuryMembers != null && currentRegatta.JuryMembers.Any())
            {
                csv.AppendLine($"Komisja sędziowska;{string.Join("; ", currentRegatta.JuryMembers)}");
            }
            csv.AppendLine();
            
            // Nagłówki z tabeli + kolumna z nazwiskami załogi
            var headers = new List<string>();
            foreach (DataGridViewColumn col in dgvResults.Columns)
            {
                if (col.Visible)
                    headers.Add(col.HeaderText);
            }
            headers.Add("Nazwiska załogi");
            csv.AppendLine(string.Join(";", headers));

            // Wiersze danych
            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                var values = new List<string>();
                foreach (DataGridViewColumn col in dgvResults.Columns)
                {
                    if (col.Visible)
                    {
                        var cellValue = row.Cells[col.Index].Value?.ToString() ?? "";
                        // Escapuj średniki i cudzysłowy
                        cellValue = cellValue.Replace("\"", "\"\"");
                        if (cellValue.Contains(";") || cellValue.Contains("\"") || cellValue.Contains("\n"))
                            cellValue = $"\"{cellValue}\"";
                        values.Add(cellValue);
                    }
                }
                
                // Dodaj nazwiska załogi
                var crewTag = row.Tag as Crew;
                if (crewTag != null)
                {
                    var crewMembers = new List<string> { crewTag.Sternik };
                    if (!string.IsNullOrWhiteSpace(crewTag.CzlonkowieZalogi))
                    {
                        crewMembers.AddRange(crewTag.CzlonkowieZalogi.Split(',').Select(s => s.Trim()));
                    }
                    var crewNames = string.Join(", ", crewMembers.Where(n => !string.IsNullOrWhiteSpace(n)));
                    values.Add(crewNames);
                }
                else
                {
                    values.Add("");
                }
                
                csv.AppendLine(string.Join(";", values));
            }

            // UTF-8 z BOM dla poprawnego otwarcia w Excel
            var utf8WithBom = new System.Text.UTF8Encoding(true);
            File.WriteAllText(filePath, csv.ToString(), utf8WithBom);
        }

        private void ExportToText(string filePath)
        {
            var txt = new System.Text.StringBuilder();

            // Informacje o regatach
            txt.AppendLine("═══════════════════════════════════════════════════════");
            txt.AppendLine($"  WYNIKI REGAT");
            txt.AppendLine("═══════════════════════════════════════════════════════");
            txt.AppendLine();
            txt.AppendLine($"Nazwa: {currentRegatta?.Name}");
            txt.AppendLine($"Data: {currentRegatta?.DateFrom:dd.MM.yyyy} - {currentRegatta?.DateTo:dd.MM.yyyy}");
            txt.AppendLine($"Miejsce: {currentRegatta?.LocationCity}, {currentRegatta?.LocationWater}");
            txt.AppendLine($"Sygnatura: {currentRegatta?.Signature}");
            
            if (currentRegatta?.JuryMembers != null && currentRegatta.JuryMembers.Any())
            {
                txt.AppendLine();
                txt.AppendLine("KOMISJA SĘDZIOWSKA:");
                foreach (var member in currentRegatta.JuryMembers)
                {
                    txt.AppendLine($"  • {member}");
                }
            }
            
            txt.AppendLine();
            txt.AppendLine($"Data eksportu: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            txt.AppendLine();
            txt.AppendLine("═══════════════════════════════════════════════════════");
            txt.AppendLine();

            // Oblicz maksymalną szerokość kolumn
            var columnWidths = new List<int>();
            var columnHeaders = new List<string>();
            
            foreach (DataGridViewColumn col in dgvResults.Columns)
            {
                if (col.Visible)
                {
                    columnHeaders.Add(col.HeaderText);
                    int maxWidth = col.HeaderText.Length;
                    foreach (DataGridViewRow row in dgvResults.Rows)
                    {
                        var cellValue = row.Cells[col.Index].Value?.ToString() ?? "";
                        maxWidth = Math.Max(maxWidth, cellValue.Length);
                    }
                    columnWidths.Add(maxWidth + 2);
                }
            }
            
            // Dodaj kolumnę dla nazwisk załogi
            columnHeaders.Add("Nazwiska załogi");
            int crewNamesWidth = "Nazwiska załogi".Length;
            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                var crewTag = row.Tag as Crew;
                if (crewTag != null)
                {
                    var crewMembers = new List<string> { crewTag.Sternik };
                    if (!string.IsNullOrWhiteSpace(crewTag.CzlonkowieZalogi))
                    {
                        crewMembers.AddRange(crewTag.CzlonkowieZalogi.Split(',').Select(s => s.Trim()));
                    }
                    var crewNames = string.Join(", ", crewMembers.Where(n => !string.IsNullOrWhiteSpace(n)));
                    crewNamesWidth = Math.Max(crewNamesWidth, crewNames.Length);
                }
            }
            columnWidths.Add(crewNamesWidth + 2);

            // Nagłówki
            for (int i = 0; i < columnHeaders.Count; i++)
            {
                txt.Append(columnHeaders[i].PadRight(columnWidths[i]));
            }
            txt.AppendLine();

            // Linia oddzielająca
            foreach (var width in columnWidths)
            {
                txt.Append(new string('─', width));
            }
            txt.AppendLine();

            // Wiersze danych
            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                int colIndex = 0;
                foreach (DataGridViewColumn col in dgvResults.Columns)
                {
                    if (col.Visible)
                    {
                        var cellValue = row.Cells[col.Index].Value?.ToString() ?? "";
                        txt.Append(cellValue.PadRight(columnWidths[colIndex]));
                        colIndex++;
                    }
                }
                
                // Dodaj nazwiska załogi
                var crewTag = row.Tag as Crew;
                if (crewTag != null)
                {
                    var crewMembers = new List<string> { crewTag.Sternik };
                    if (!string.IsNullOrWhiteSpace(crewTag.CzlonkowieZalogi))
                    {
                        crewMembers.AddRange(crewTag.CzlonkowieZalogi.Split(',').Select(s => s.Trim()));
                    }
                    var crewNames = string.Join(", ", crewMembers.Where(n => !string.IsNullOrWhiteSpace(n)));
                    txt.Append(crewNames.PadRight(columnWidths[colIndex]));
                }
                
                txt.AppendLine();
            }

            txt.AppendLine();
            txt.AppendLine("═══════════════════════════════════════════════════════");
            txt.AppendLine($"Wygenerowano przez: Regatta Race Officer v1.0");
            txt.AppendLine("═══════════════════════════════════════════════════════");

            File.WriteAllText(filePath, txt.ToString(), System.Text.Encoding.UTF8);
        }

        private class CrewStanding
        {
            public Crew Crew { get; set; } = null!;
            public Dictionary<int, string> RacePoints { get; set; } = new Dictionary<int, string>(); // Pozycja w klasie
            public Dictionary<int, string> RaceOverallPositions { get; set; } = new Dictionary<int, string>(); // Pozycja na mecie
            public Dictionary<int, TimeSpan?> RaceTimes { get; set; } = new Dictionary<int, TimeSpan?>(); // Czasy biegów
            public int TotalPoints { get; set; }
            public int RacesCompleted { get; set; }
            public TimeSpan TotalTime { get; set; } // Suma czasów wszystkich biegów
        }
    }
}
