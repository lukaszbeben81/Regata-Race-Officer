using RegattaRaceOfficer.Models;
using RegattaRaceOfficer.Services;
using System.Runtime.InteropServices;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Formularz wyścigu z stoperem i przyciskami łodzi
    /// </summary>
    public partial class RaceForm : Form
    {
        // Windows API do blokowania wygaszacza
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern uint SetThreadExecutionState(uint esFlags);

        private const uint ES_CONTINUOUS = 0x80000000;
        private const uint ES_SYSTEM_REQUIRED = 0x00000001;
        private const uint ES_DISPLAY_REQUIRED = 0x00000002;

        private readonly int regattaId;
        private Regatta? currentRegatta;
        private List<Crew> crews = new List<Crew>();
        private Race? currentRace;
        private Dictionary<int, RaceResult> raceResults = new Dictionary<int, RaceResult>();
        private Dictionary<string, int> classPositions = new Dictionary<string, int>(); // Pozycje w każdej klasie
        private int overallPosition = 1; // Pozycja ogólna na mecie
        
        private TextBox txtTimer = null!;
        private Button btnStartRace = null!;
        private Button btnNewRace = null!;
        private Button btnPenalty = null!;
        private Button btnShowBoatData = null!;
        private Button btnStatistics = null!;
        private Button btnBackAbort = null!;
        private Button btnUndoFinish = null!;  // Nowy przycisk
        private TextBox txtRaceInfo = null!;    // Info o biegu
        private Panel boatPanel = null!;
        
        private System.Windows.Forms.Timer raceTimer = null!;
        private System.Windows.Forms.Timer blinkTimer = null!;
        private TimeSpan elapsedTime = TimeSpan.Zero;
        private bool isRunning = false;
        private bool isFirstRace = true;
        private bool timerBlink = false;
        private int finishedBoats = 0;
        private Stack<int> finishHistory = new Stack<int>(); // Historia przekroczeń mety

        public RaceForm(int regattaId)
        {
            this.regattaId = regattaId;
            InitializeComponent();
            this.Load += RaceForm_Load;
            this.FormClosing += RaceForm_FormClosing;
        }

        private void RaceForm_Load(object? sender, EventArgs e)
        {
            // Zablokuj wygaszacz ekranu na czas wyścigu
            SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED);
            
            LoadRaceData();
        }

        private void RaceForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Przywróć normalną politykę energii
            SetThreadExecutionState(ES_CONTINUOUS);
        }

        private void InitializeComponent()
        {
            this.Text = "Regatta Race Officer - Wyścig";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = AppColors.Background;
            this.FormBorderStyle = FormBorderStyle.None;

            // Top Bar
            var topBar = new Controls.TopBar();
            topBar.Dock = DockStyle.Top;
            this.Controls.Add(topBar);

            int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            int rightPanelWidth = 300;
            int margin = 20;
            int topBarHeight = 80;

            // Panel na przyciski łodzi (lewa strona)
            boatPanel = new Panel
            {
                Location = new Point(margin, topBarHeight + margin),
                Size = new Size(screenWidth - rightPanelWidth - margin * 3, screenHeight - topBarHeight - margin * 2),
                BackColor = AppColors.Background,
                AutoScroll = false
            };
            this.Controls.Add(boatPanel);

            // Panel prawy z przyciskami sterowania
            int rightPanelX = screenWidth - rightPanelWidth - margin;
            int yPos = topBarHeight + margin;
            int btnHeight = 60;
            int btnSpacing = 15;

            // Pole tekstowe z stoperem (nieedytowalne)
            txtTimer = new TextBox
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, 80),
                Font = new Font("Consolas", 28, FontStyle.Bold),
                ForeColor = AppColors.Navigation,
                BackColor = Color.FromArgb(40, 40, 40),
                Text = "00:00:00.00",
                TextAlign = HorizontalAlignment.Center,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtTimer);
            yPos += 80 + btnSpacing;

            // Start Wyścigu
            btnStartRace = new Controls.RoundedButton
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, btnHeight),
                Text = "Start Wyścigu",
                BackColor = AppColors.Positive,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnStartRace.Click += BtnStartRace_Click;
            this.Controls.Add(btnStartRace);
            yPos += btnHeight + btnSpacing;

            // Nowy bieg
            btnNewRace = new Controls.RoundedButton
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, btnHeight),
                Text = "Nowy bieg",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false,
                Visible = false  // Ukryty na starcie
            };
            btnNewRace.Click += BtnNewRace_Click;
            this.Controls.Add(btnNewRace);
            yPos += btnHeight + btnSpacing;

            // Kara / dyskwalifikacja
            btnPenalty = new Controls.RoundedButton
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, btnHeight),
                Text = "Kara / dyskwalifikacja",
                BackColor = AppColors.Warning,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnPenalty.Click += BtnPenalty_Click;
            this.Controls.Add(btnPenalty);
            yPos += btnHeight + btnSpacing;

            // Odznacz metę (cofnij ostatnie przekroczenie)
            btnUndoFinish = new Controls.RoundedButton
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, btnHeight),
                Text = "Odznacz metę",
                BackColor = AppColors.Warning,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false,
                Visible = false  // Ukryty na start
            };
            btnUndoFinish.Click += BtnUndoFinish_Click;
            this.Controls.Add(btnUndoFinish);
            yPos += btnHeight + btnSpacing;

            // Pokaż dane łódki
            btnShowBoatData = new Controls.RoundedButton
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, btnHeight),
                Text = "Pokaż dane łódki",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnShowBoatData.Click += BtnShowBoatData_Click;
            this.Controls.Add(btnShowBoatData);
            yPos += btnHeight + btnSpacing;

            // Statystyki
            btnStatistics = new Controls.RoundedButton
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, btnHeight),
                Text = "Statystyki",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnStatistics.Click += BtnStatistics_Click;
            this.Controls.Add(btnStatistics);
            yPos += btnHeight + btnSpacing;

            // Wstecz / przerwij
            btnBackAbort = new Controls.RoundedButton
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, btnHeight),
                Text = "Wstecz / przerwij",
                BackColor = AppColors.Error,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBackAbort.Click += BtnBackAbort_Click;
            this.Controls.Add(btnBackAbort);
            yPos += btnHeight + btnSpacing * 2;

            // Info o numerze biegu
            txtRaceInfo = new TextBox
            {
                Location = new Point(rightPanelX, yPos),
                Size = new Size(rightPanelWidth, 80),
                Font = new Font("Consolas", 28, FontStyle.Bold),
                ForeColor = AppColors.Navigation,
                BackColor = Color.FromArgb(40, 40, 40),
                Text = "Bieg 0/?",
                TextAlign = HorizontalAlignment.Center,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtRaceInfo);

            // Timer stopera
            raceTimer = new System.Windows.Forms.Timer();
            raceTimer.Interval = 10; // Update co 10ms dla dokładniejszego pomiaru
            raceTimer.Tick += RaceTimer_Tick;

            // Timer mrugania
            blinkTimer = new System.Windows.Forms.Timer();
            blinkTimer.Interval = 500; // Mruganie co 500ms
            blinkTimer.Tick += BlinkTimer_Tick;
        }

        private async void LoadRaceData()
        {
            try
            {
                var service = RegattaService.Instance;
                currentRegatta = await service.GetRegattaAsync(regattaId);
                crews = (await service.GetCrewsByRegattaAsync(regattaId)).ToList();

                // Zainicjalizuj liczniki pozycji dla każdej klasy
                classPositions.Clear();
                foreach (var crew in crews)
                {
                    if (!classPositions.ContainsKey(crew.Klasa))
                    {
                        classPositions[crew.Klasa] = 1;
                    }
                }

                if (currentRegatta != null)
                {
                    this.Text = $"Regatta Race Officer - Wyścig: {currentRegatta.Name} | {currentRegatta.DateFrom:dd.MM.yyyy}";
                    CreateBoatButtons();
                    
                    // Ustaw numer biegu w txtRaceInfo
                    await UpdateRaceInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania danych: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateRaceInfo()
        {
            if (currentRegatta == null)
                return;

            try
            {
                var service = RegattaService.Instance;
                
                // Pobierz wszystkie ukończone biegi
                var allRaces = await service.GetRacesByRegattaAsync(regattaId);
                int completedRaces = allRaces.Count(); // Liczba ukończonych biegów
                
                // Maksymalna liczba biegów to największa wartość z Class1Races...Class5Races
                int maxRaces = Math.Max(currentRegatta.Class1Races,
                    Math.Max(currentRegatta.Class2Races,
                    Math.Max(currentRegatta.Class3Races,
                    Math.Max(currentRegatta.Class4Races, currentRegatta.Class5Races))));

                txtRaceInfo.Text = $"Bieg {completedRaces}/{maxRaces}";
            }
            catch (Exception)
            {
                txtRaceInfo.Text = "Bieg 0/?";
            }
        }

        private void CreateBoatButtons()
        {
            boatPanel.Controls.Clear();

            int crewCount = crews.Count;
            int columns, rows;

            // Automatyczne dopasowanie siatki
            if (crewCount <= 12)
            {
                columns = 4;
                rows = 3;
            }
            else if (crewCount <= 20)
            {
                columns = 5;
                rows = 4;
            }
            else if (crewCount <= 30)
            {
                columns = 6;
                rows = 5;
            }
            else
            {
                columns = 7;
                rows = 6;
            }

            int availableWidth = boatPanel.Width - 20;
            int availableHeight = boatPanel.Height - 20;
            int spacing = 10;
            
            int btnWidth = (availableWidth - (spacing * (columns + 1))) / columns;
            int btnHeight = (availableHeight - (spacing * (rows + 1))) / rows;

            for (int i = 0; i < crews.Count && i < (columns * rows); i++)
            {
                var crew = crews[i];
                int col = i % columns;
                int row = i / columns;

                // Formatuj numer łodzi - jeśli zawiera myślnik, pokaż tylko część przed myślnikiem
                string boatNumber = crew.NumerLodzi;
                if (boatNumber.Contains('-'))
                {
                    boatNumber = boatNumber.Substring(0, boatNumber.IndexOf('-'));
                }
                
                var btn = new Controls.RoundedButton
                {
                    Location = new Point(spacing + col * (btnWidth + spacing), spacing + row * (btnHeight + spacing)),
                    Size = new Size(btnWidth, btnHeight),
                    Text = $"{boatNumber}\n{crew.NazwaLodzi}\n{crew.Sternik}",
                    BackColor = Color.FromArgb(60, 60, 60),
                    ForeColor = AppColors.HelperText,
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Tag = crew,
                    Enabled = false
                };
                btn.Click += BoatButton_Click;
                boatPanel.Controls.Add(btn);
            }
        }

        private async void BoatButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Controls.RoundedButton btn) return;
            
            // Pobierz Crew z Tag (może być Crew lub PenaltyInfo)
            Crew? crew = null;
            if (btn.Tag is Crew c)
            {
                crew = c;
            }
            else if (btn.Tag is PenaltyInfo penaltyInfo)
            {
                crew = penaltyInfo.Crew;
            }
            
            if (crew == null) return;
            
            // Nie sprawdzamy trybu - kliknięcie w wyścigu oznacza finish
            // Jeśli wyścig nie trwa, ignoruj kliknięcie
            if (!isRunning)
                return;

            // Jeśli łódka już ukończyła, ignoruj
            if (raceResults.ContainsKey(crew.Id))
                return;

            // Pobierz aktualną pozycję w klasie
            string crewClass = crew.Klasa;
            int positionInClass = classPositions[crewClass];

            // Sprawdź czy łódka ma kary zapisane w Tag
            int penaltyPoints = 0;
            string penaltyComment = string.Empty;
            
            // Sprawdź typ Tag - jeśli to PenaltyInfo, użyj kar
            if (btn.Tag is PenaltyInfo penaltyData)
            {
                penaltyPoints = penaltyData.TotalPenaltyPoints;
                penaltyComment = penaltyData.GetPenaltySummary();
            }

            // Zapisz czas dotarcia do mety
            var result = new RaceResult
            {
                CrewId = crew.Id,
                RaceId = currentRace?.Id ?? 0,
                FinishTime = elapsedTime,
                Position = positionInClass,        // Pozycja w klasie (do punktacji)
                OverallPosition = overallPosition, // Pozycja ogólna na mecie (statystyki)
                Points = positionInClass + penaltyPoints,  // Punkty = pozycja + suma kar
                HasPenalty = penaltyPoints > 0,
                PenaltyPoints = penaltyPoints,
                Notes = penaltyComment
            };

            // Zapisz do bazy danych
            var service = RegattaService.Instance;
            await service.AddRaceResultAsync(result);
            
            raceResults[crew.Id] = result;
            
            // Formatuj numer łodzi
            string boatNumber = crew.NumerLodzi;
            if (boatNumber.Contains('-'))
            {
                boatNumber = boatNumber.Substring(0, boatNumber.IndexOf('-'));
            }
            
            // Aktualizuj przycisk
            if (penaltyPoints > 0)
            {
                // Łódka z karą - zielone tło (ukończone), czerwony tekst dla kary
                btn.BackColor = AppColors.Positive;
                btn.ForeColor = AppColors.Error; // Czerwony tekst
                btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                btn.Text = $"{boatNumber}\n{crew.NazwaLodzi}\n{crew.Sternik}\nKlasa: #{positionInClass}\nKARA: +{penaltyPoints} pkt";
            }
            else
            {
                btn.BackColor = AppColors.Positive;
                btn.ForeColor = AppColors.TextWhite;
                btn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                btn.Text = $"{boatNumber}\n{crew.NazwaLodzi}\n{crew.Sternik}\nKlasa: #{positionInClass}";
            }
            
            // Zwiększ liczniki
            classPositions[crewClass]++;
            overallPosition++;
            finishedBoats++;
            
            // Dodaj do historii przekroczeń mety
            finishHistory.Push(crew.Id);
            btnUndoFinish.Enabled = true; // Włącz przycisk odznaczania
            btnUndoFinish.Visible = true; // Pokaż przycisk

            // Sprawdź czy wszystkie łodzie ukończyły
            CheckIfAllBoatsFinished();
        }

        private async void BtnStartRace_Click(object? sender, EventArgs e)
        {
            // Utwórz nowy wyścig jeśli nie istnieje
            if (currentRace == null && currentRegatta != null)
            {
                var service = RegattaService.Instance;
                // Wyścig dla wszystkich klas - używamy "Wszystkie" jako nazwę
                int raceNumber = await service.GetNextRaceNumberAsync(regattaId, "Wszystkie");
                
                currentRace = new Race
                {
                    RegattaId = regattaId,
                    RaceNumber = raceNumber,
                    Klasa = "Wszystkie",
                    RaceDate = DateTime.Now,
                    Status = RaceStatus.InProgress
                };
                
                currentRace = await service.CreateRaceAsync(currentRace);
                
                // Aktualizuj numer biegu
                await UpdateRaceInfo();
            }
            
            // Rozpocznij wyścig
            raceTimer.Start();
            blinkTimer.Start();
            isRunning = true;
            btnStartRace.Visible = false; // Ukryj przycisk Start
            btnNewRace.Enabled = false;
            btnNewRace.Visible = false;
            btnPenalty.Enabled = true;

            // Aktywuj przyciski łodzi
            foreach (Control control in boatPanel.Controls)
            {
                if (control is Controls.RoundedButton btn)
                {
                    btn.Enabled = true;
                    btn.BackColor = AppColors.Navigation;
                    btn.ForeColor = AppColors.TextWhite;
                }
            }
        }

        private void BtnNewRace_Click(object? sender, EventArgs e)
        {
            // Reset dla nowego biegu
            elapsedTime = TimeSpan.Zero;
            txtTimer.Text = "00:00:00.0";
            finishedBoats = 0;
            overallPosition = 1;
            raceResults.Clear();
            finishHistory.Clear(); // Wyczyść historię
            btnUndoFinish.Enabled = false;
            btnUndoFinish.Visible = false;
            isFirstRace = false;
            currentRace = null; // Resetuj wyścig - nowy zostanie utworzony przy starcie

            // Resetuj pozycje w każdej klasie
            foreach (var key in classPositions.Keys.ToList())
            {
                classPositions[key] = 1;
            }

            // Przywróć przycisk Start
            btnStartRace.Visible = true;
            btnStartRace.Enabled = true;
            btnNewRace.Enabled = false;
            btnNewRace.Visible = false;

            // Reset przycisków łodzi
            foreach (Control control in boatPanel.Controls)
            {
                if (control is Controls.RoundedButton btn)
                {
                    // Pobierz Crew z Tag (może być Crew lub PenaltyInfo)
                    Crew? crew = null;
                    if (btn.Tag is Crew c)
                    {
                        crew = c;
                    }
                    else if (btn.Tag is PenaltyInfo penaltyInfo)
                    {
                        crew = penaltyInfo.Crew;
                    }
                    
                    if (crew != null)
                    {
                        // Formatuj numer łodzi
                        string boatNumber = crew.NumerLodzi;
                        if (boatNumber.Contains('-'))
                        {
                            boatNumber = boatNumber.Substring(0, boatNumber.IndexOf('-'));
                        }
                        
                        btn.BackColor = Color.FromArgb(60, 60, 60);
                        btn.ForeColor = AppColors.HelperText;
                        btn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                        btn.Text = $"{boatNumber}\n{crew.NazwaLodzi}\n{crew.Sternik}";
                        btn.Tag = crew; // Przywróć Tag do Crew (usuń PenaltyInfo)
                        btn.Enabled = false;
                    }
                }
            }
        }

        private async void BtnPenalty_Click(object? sender, EventArgs e)
        {
            // Otwórz dialog kary/dyskwalifikacji
            using (var penaltyForm = new PenaltyDialog())
            {
                penaltyForm.SetCrews(crews);
                
                if (penaltyForm.ShowDialog() == DialogResult.OK)
                {
                    var selectedCrew = penaltyForm.SelectedCrew;
                    var isPenalty = penaltyForm.IsPenalty;
                    var penaltyPoints = penaltyForm.PenaltyPoints;
                    var comment = penaltyForm.Comment;

                    if (selectedCrew != null)
                    {
                        // Znajdź przycisk łodzi
                        foreach (Control control in boatPanel.Controls)
                        {
                            if (control is Controls.RoundedButton btn)
                            {
                                // Pobierz Crew z Tag (może być Crew lub PenaltyInfo)
                                Crew? crew = null;
                                if (btn.Tag is Crew c)
                                {
                                    crew = c;
                                }
                                else if (btn.Tag is PenaltyInfo penaltyInfo)
                                {
                                    crew = penaltyInfo.Crew;
                                }
                                
                                if (crew != null && crew.Id == selectedCrew.Id)
                                {
                                    // Formatuj numer łodzi
                                    string boatNumber = crew.NumerLodzi;
                                if (boatNumber.Contains('-'))
                                {
                                    boatNumber = boatNumber.Substring(0, boatNumber.IndexOf('-'));
                                }
                                
                                if (isPenalty)
                                {
                                    // KARA - dodaj do listy kar
                                    PenaltyInfo penaltyInfo;
                                    if (btn.Tag is PenaltyInfo existing)
                                    {
                                        // Już są kary - dodaj kolejną
                                        penaltyInfo = existing;
                                    }
                                    else
                                    {
                                        // Pierwsza kara - stwórz nową listę
                                        penaltyInfo = new PenaltyInfo { Crew = crew };
                                    }
                                    
                                    penaltyInfo.Penalties.Add(new PenaltyEntry 
                                    { 
                                        Points = penaltyPoints, 
                                        Comment = comment,
                                        IsDisqualification = false
                                    });
                                    
                                    // Jeśli łódka już ukończyła - aktualizuj wynik
                                    if (raceResults.ContainsKey(crew.Id))
                                    {
                                        var result = raceResults[crew.Id];
                                        result.HasPenalty = true;
                                        result.PenaltyPoints = penaltyInfo.TotalPenaltyPoints;
                                        result.Notes = penaltyInfo.GetPenaltySummary();
                                        result.Points = result.Position + penaltyInfo.TotalPenaltyPoints;
                                        
                                        var service = RegattaService.Instance;
                                        await service.UpdateRaceResultAsync(result);
                                    }
                                    
                                    // Zapisz w Tag
                                    btn.Tag = penaltyInfo;
                                    // NIE zmieniaj koloru tła - zostaw niebieski
                                    // Zmień tylko kolor tekstu na czerwony
                                    btn.ForeColor = AppColors.Error;
                                    btn.Text = $"{boatNumber}\n{crew.NazwaLodzi}\n{crew.Sternik}\n\nKARA\n+{penaltyInfo.TotalPenaltyPoints} pkt";
                                }
                                else // Dyskwalifikacja
                                {
                                    // Dodaj DSQ do listy kar
                                    PenaltyInfo penaltyInfo;
                                    if (btn.Tag is PenaltyInfo existing)
                                    {
                                        penaltyInfo = existing;
                                    }
                                    else
                                    {
                                        penaltyInfo = new PenaltyInfo { Crew = crew };
                                    }
                                    
                                    penaltyInfo.Penalties.Add(new PenaltyEntry 
                                    { 
                                        Points = 1, 
                                        Comment = comment,
                                        IsDisqualification = true
                                    });
                                    
                                    btn.BackColor = AppColors.Error;
                                    btn.ForeColor = AppColors.TextWhite; // Biały tekst na czerwonym tle
                                    btn.Text = $"{boatNumber}\n{crew.NazwaLodzi}\n{crew.Sternik}\nDSQ";
                                    
                                    // Dodaj jako DSQ - ostatnie miejsce + suma kar
                                    if (!raceResults.ContainsKey(crew.Id))
                                    {
                                        // DSQ = liczba załóg w DANEJ KLASIE + 1
                                        int crewsInClass = crews.Count(c => c.Klasa == crew.Klasa);
                                        int dsfPosition = crewsInClass; // Ostatnie miejsce w klasie
                                        int totalPenalties = penaltyInfo.TotalPenaltyPoints;
                                        int dsfPoints = dsfPosition + totalPenalties; // Miejsce + suma kar
                                        
                                        var result = new RaceResult
                                        {
                                            CrewId = crew.Id,
                                            RaceId = currentRace?.Id ?? 0,
                                            IsDisqualified = true,
                                            HasPenalty = true,
                                            PenaltyPoints = totalPenalties,
                                            Notes = penaltyInfo.GetPenaltySummary(),
                                            Position = dsfPosition, // Miejsce = liczba załóg w klasie (ostatnie)
                                            Points = dsfPoints    // Punkty = miejsce + suma kar
                                        };
                                        
                                        // Zapisz do bazy danych
                                        var service = RegattaService.Instance;
                                        await service.AddRaceResultAsync(result);
                                        
                                        raceResults[crew.Id] = result;
                                        finishedBoats++;
                                        CheckIfAllBoatsFinished();
                                    }
                                    
                                    // Zapisz w Tag
                                    btn.Tag = penaltyInfo;
                                }
                                break;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void BtnShowBoatData_Click(object? sender, EventArgs e)
        {
            // Otwórz dialog z wyborem łódki
            using (var boatDataDialog = new BoatDataDialog())
            {
                boatDataDialog.SetCrews(crews);
                boatDataDialog.ShowDialog();
            }
        }

        private void BtnStatistics_Click(object? sender, EventArgs e)
        {
            var statsForm = new RaceSummaryForm(regattaId);
            statsForm.ShowDialog();
        }

        private void BtnBackAbort_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Czy na pewno chcesz przerwać i zatrzymać zegar?\n\nWszystkie wyniki z tego biegu nie będą zapisane.\nPoprzednie biegi są zapisane bez zmian.",
                "Potwierdzenie",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                raceTimer.Stop();
                blinkTimer.Stop();
                
                CrewRegistrationForm crewForm = new CrewRegistrationForm(regattaId);
                crewForm.Show();
                this.Close();
            }
        }

        private async void BtnUndoFinish_Click(object? sender, EventArgs e)
        {
            // Sprawdź czy jest coś do cofnięcia
            if (finishHistory.Count == 0)
            {
                MessageBox.Show("Brak przekroczeń mety do cofnięcia.", "Informacja", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmResult = MessageBox.Show(
                "Czy na pewno chcesz cofnąć ostatnie przekroczenie mety?",
                "Potwierdzenie",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
                return;

            try
            {
                // Pobierz ID ostatniej załogi która przekroczyła metę
                int crewId = finishHistory.Pop();
                
                // Znajdź załogę
                var crew = crews.FirstOrDefault(c => c.Id == crewId);
                if (crew == null)
                    return;

                // Usuń wynik z bazy danych
                if (raceResults.ContainsKey(crewId))
                {
                    var result = raceResults[crewId];
                    var service = RegattaService.Instance;
                    await service.DeleteRaceResultAsync(result.Id);
                    raceResults.Remove(crewId);
                }

                // Zmniejsz liczniki
                finishedBoats--;
                overallPosition--;
                if (classPositions.ContainsKey(crew.Klasa) && classPositions[crew.Klasa] > 1)
                {
                    classPositions[crew.Klasa]--;
                }

                // Znajdź przycisk załogi i przywróć do stanu "w biegu"
                foreach (Control control in boatPanel.Controls)
                {
                    if (control is Controls.RoundedButton btn)
                    {
                        // Sprawdź czy to przycisk tej załogi
                        Crew? btnCrew = null;
                        if (btn.Tag is Crew c)
                        {
                            btnCrew = c;
                        }
                        else if (btn.Tag is PenaltyInfo penaltyInfo)
                        {
                            btnCrew = penaltyInfo.Crew;
                        }

                        if (btnCrew != null && btnCrew.Id == crewId)
                        {
                            // Przywróć stan początkowy przycisku
                            string boatNumber = crew.NumerLodzi;
                            if (boatNumber.Contains('-'))
                            {
                                boatNumber = boatNumber.Substring(0, boatNumber.IndexOf('-'));
                            }

                            btn.BackColor = AppColors.Navigation;
                            btn.ForeColor = AppColors.TextWhite;
                            btn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                            btn.Text = $"{boatNumber}\n{crew.NazwaLodzi}\n{crew.Sternik}";
                            btn.Enabled = true;
                            btn.Tag = crew; // Przywróć oryginalny Tag
                            break;
                        }
                    }
                }

                // Wyłącz przycisk jeśli nie ma więcej w historii
                if (finishHistory.Count == 0)
                {
                    btnUndoFinish.Enabled = false;
                    btnUndoFinish.Visible = false;
                }

                // Sprawdź ponownie czy wszystkie ukończyły
                CheckIfAllBoatsFinished();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas cofania przekroczenia mety: {ex.Message}", 
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RaceTimer_Tick(object? sender, EventArgs e)
        {
            elapsedTime = elapsedTime.Add(TimeSpan.FromMilliseconds(10));
            // Format: HH:MM:SS.ms (dwie cyfry milisekund)
            int centiseconds = elapsedTime.Milliseconds / 10;
            txtTimer.Text = $"{elapsedTime.Hours:D2}:{elapsedTime.Minutes:D2}:{elapsedTime.Seconds:D2}.{centiseconds:D2}";
        }

        private void BlinkTimer_Tick(object? sender, EventArgs e)
        {
            // Mruganie stopera podczas wyścigu
            if (isRunning)
            {
                timerBlink = !timerBlink;
                txtTimer.ForeColor = timerBlink ? AppColors.TextWhite : AppColors.Navigation;
            }
        }

        private void CheckIfAllBoatsFinished()
        {
            if (finishedBoats >= crews.Count)
            {
                // Wszystkie łodzie ukończyły
                raceTimer.Stop();
                blinkTimer.Stop();
                isRunning = false;
                timerBlink = false;
                txtTimer.ForeColor = AppColors.Navigation;
                
                btnPenalty.Enabled = false;

                MessageBox.Show("Wszystkie łodzie ukończyły bieg!", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Aktualizuj numer biegu po zakończeniu
                UpdateRaceInfo().Wait();
                
                // Sprawdź czy można rozpocząć kolejny bieg
                if (currentRegatta != null && currentRace != null)
                {
                    // Znajdź maksymalną liczbę biegów zadeklarowaną dla którejkolwiek klasy
                    // (każdy bieg obejmuje wszystkie klasy jednocześnie)
                    int maxRaces = Math.Max(currentRegatta.Class1Races,
                                   Math.Max(currentRegatta.Class2Races,
                                   Math.Max(currentRegatta.Class3Races,
                                   Math.Max(currentRegatta.Class4Races,
                                            currentRegatta.Class5Races))));
                    
                    // Pobierz liczbę ukończonych biegów z bazy danych
                    var service = RegattaService.Instance;
                    var allRaces = service.GetRacesByRegattaAsync(regattaId).Result;
                    int completedCount = allRaces.Count();
                    
                    // Pokaż "Nowy bieg" tylko jeśli są jeszcze biegi do wykonania
                    if (completedCount < maxRaces)
                    {
                        btnNewRace.Enabled = true;
                        btnNewRace.Visible = true;
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                raceTimer?.Dispose();
                blinkTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Klasa pomocnicza do przechowywania informacji o karze
    /// </summary>
    public class PenaltyInfo
    {
        public Crew Crew { get; set; } = null!;
        public List<PenaltyEntry> Penalties { get; set; } = new List<PenaltyEntry>();
        
        public int TotalPenaltyPoints => Penalties.Sum(p => p.Points);
        
        public string GetPenaltySummary()
        {
            var summary = new System.Text.StringBuilder();
            foreach (var penalty in Penalties)
            {
                summary.AppendLine($"{penalty.Points} pkt - {penalty.Comment}");
            }
            return summary.ToString().TrimEnd();
        }
    }
    
    public class PenaltyEntry
    {
        public int Points { get; set; }
        public string Comment { get; set; } = string.Empty;
        public bool IsDisqualification { get; set; }
    }

    /// <summary>
    /// Dialog do wprowadzania kary lub dyskwalifikacji
    /// </summary>
    public class PenaltyDialog : Form
    {
        private ComboBox cmbCrews = null!;
        private RadioButton rbPenalty = null!;
        private RadioButton rbDisqualification = null!;
        private NumericUpDown numPenaltyPoints = null!;
        private Label lblPenaltyPoints = null!;
        private TextBox txtComment = null!;
        private Button btnOK = null!;
        private Button btnCancel = null!;

        public Crew? SelectedCrew { get; private set; }
        public bool IsPenalty { get; private set; }
        public int PenaltyPoints { get; private set; }
        public string Comment { get; private set; } = string.Empty;

        private List<Crew> crews;

        public PenaltyDialog()
        {
            crews = new List<Crew>();
            InitializeDialog();
        }

        public void SetCrews(List<Crew> crewList)
        {
            crews = crewList;
            cmbCrews.Items.Clear();
            foreach (var crew in crews)
            {
                cmbCrews.Items.Add($"{crew.NumerLodzi} - {crew.NazwaLodzi}");
            }
        }

        private void InitializeDialog()
        {
            this.Text = "Kara / Dyskwalifikacja";
            this.Size = new Size(600, 600);
            this.BackColor = AppColors.Background;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int yPos = 20;
            int margin = 20;

            // Wybór łodzi
            var lblCrew = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(510, 30),
                Text = "Wybierz łódkę:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            this.Controls.Add(lblCrew);
            yPos += 35;

            cmbCrews = new ComboBox
            {
                Location = new Point(margin, yPos),
                Size = new Size(510, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(cmbCrews);
            yPos += 55;

            // Typ
            var lblType = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(510, 30),
                Text = "Typ:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            this.Controls.Add(lblType);
            yPos += 35;

            rbPenalty = new RadioButton
            {
                Location = new Point(margin, yPos),
                Size = new Size(200, 30),
                Text = "Kara",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11),
                Checked = true
            };
            rbPenalty.CheckedChanged += RbType_CheckedChanged;
            this.Controls.Add(rbPenalty);

            rbDisqualification = new RadioButton
            {
                Location = new Point(margin + 250, yPos),
                Size = new Size(260, 30),
                Text = "Dyskwalifikacja",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11)
            };
            rbDisqualification.CheckedChanged += RbType_CheckedChanged;
            this.Controls.Add(rbDisqualification);
            yPos += 50;

            // Punkty karne (tylko dla kary)
            lblPenaltyPoints = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(510, 30),
                Text = "Punkty karne (1-999):",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            this.Controls.Add(lblPenaltyPoints);
            yPos += 35;

            numPenaltyPoints = new NumericUpDown
            {
                Location = new Point(margin, yPos),
                Size = new Size(150, 35),
                Font = new Font("Segoe UI", 11),
                Minimum = 1,
                Maximum = 999,
                Value = 1
            };
            this.Controls.Add(numPenaltyPoints);
            yPos += 55;

            // Komentarz
            var lblComment = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(510, 30),
                Text = "Komentarz (max 300 znaków):",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            this.Controls.Add(lblComment);
            yPos += 35;

            txtComment = new TextBox
            {
                Location = new Point(margin, yPos),
                Size = new Size(510, 80),
                Multiline = true,
                MaxLength = 300,
                Font = new Font("Segoe UI", 11),
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(txtComment);
            yPos += 100;

            // Przyciski
            btnCancel = new Controls.RoundedButton
            {
                Location = new Point(margin, yPos),
                Size = new Size(240, 50),
                Text = "Anuluj",
                BackColor = AppColors.Error,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            this.Controls.Add(btnCancel);

            btnOK = new Controls.RoundedButton
            {
                Location = new Point(margin + 270, yPos),
                Size = new Size(240, 50),
                Text = "OK",
                BackColor = AppColors.Positive,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOK.Click += BtnOK_Click;
            this.Controls.Add(btnOK);

            this.CancelButton = btnCancel;
        }

        private void RbType_CheckedChanged(object? sender, EventArgs e)
        {
            // Pokaż pole punktów karnych tylko dla kary, ukryj dla dyskwalifikacji
            bool isPenalty = rbPenalty.Checked;
            lblPenaltyPoints.Visible = isPenalty;
            numPenaltyPoints.Visible = isPenalty;
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            if (cmbCrews.SelectedIndex == -1)
            {
                MessageBox.Show("Wybierz łódkę.", "Ostrzeżenie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedCrew = crews[cmbCrews.SelectedIndex];
            IsPenalty = rbPenalty.Checked;
            
            // Dla kary: użyj wpisanej wartości, dla dyskwalifikacji: zawsze 1 punkt
            PenaltyPoints = rbPenalty.Checked ? (int)numPenaltyPoints.Value : 1;
            
            Comment = txtComment.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    /// <summary>
    /// Dialog do podglądu danych łódki
    /// </summary>
    public class BoatDataDialog : Form
    {
        private ComboBox cmbCrews = null!;
        private Label lblBoatInfo = null!;
        private Button btnView = null!;
        private Button btnCancel = null!;
        private List<Crew> crews = new List<Crew>();

        public BoatDataDialog()
        {
            InitializeComponent();
        }

        public void SetCrews(List<Crew> crewList)
        {
            crews = crewList;
            cmbCrews.Items.Clear();
            foreach (var crew in crews)
            {
                cmbCrews.Items.Add($"{crew.NumerLodzi} - {crew.NazwaLodzi} ({crew.Sternik})");
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Podgląd danych łódki";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppColors.Background;

            int yPos = 20;
            int leftMargin = 20;
            int controlWidth = 460;

            // Label: Wybierz łódkę
            var lblCrew = new Label
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(controlWidth, 25),
                Text = "Wybierz łódkę:",
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            this.Controls.Add(lblCrew);
            yPos += 30;

            // ComboBox z łódkami
            cmbCrews = new ComboBox
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(controlWidth, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(cmbCrews);
            yPos += 45;

            // Label z danymi łódki
            lblBoatInfo = new Label
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(controlWidth, 200),
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 10),
                Text = "Wybierz łódkę z listy aby zobaczyć szczegóły..."
            };
            this.Controls.Add(lblBoatInfo);
            yPos += 215;

            // Przycisk Podgląd
            btnView = new Button
            {
                Location = new Point(leftMargin, yPos),
                Size = new Size(220, 50),
                Text = "Podgląd danych",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnView.Click += BtnView_Click;
            this.Controls.Add(btnView);

            // Przycisk Anuluj
            btnCancel = new Button
            {
                Location = new Point(leftMargin + 240, yPos),
                Size = new Size(220, 50),
                Text = "Anuluj",
                BackColor = AppColors.Error,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            this.CancelButton = btnCancel;
        }

        private void BtnView_Click(object? sender, EventArgs e)
        {
            if (cmbCrews.SelectedIndex == -1)
            {
                MessageBox.Show("Wybierz łódkę z listy.", "Ostrzeżenie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var crew = crews[cmbCrews.SelectedIndex];
            lblBoatInfo.Text = $"Numer zgłoszenia: {crew.NumerZgloszenia}\n" +
                              $"Numer łodzi: {crew.NumerLodzi}\n" +
                              $"Nazwa łodzi: {crew.NazwaLodzi}\n" +
                              $"Typ łodzi: {crew.TypLodzi}\n" +
                              $"Klasa: {crew.Klasa}\n" +
                              $"Sternik: {crew.Sternik}\n" +
                              $"Członkowie załogi: {crew.CzlonkowieZalogi}";
        }
    }
}
