using RegattaRaceOfficer.Models;
using RegattaRaceOfficer.Services;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Formularz archiwum wszystkich regat
    /// </summary>
    public partial class ArchiveForm : Form
    {
        private List<Regatta> regattas = new List<Regatta>();

        private DataGridView dgvArchive = null!;
        private Button btnBack = null!;
        private Label lblTitle = null!;

        public ArchiveForm()
        {
            InitializeComponent();
            this.Load += ArchiveForm_Load;
        }

        private void ArchiveForm_Load(object? sender, EventArgs e)
        {
            LoadArchiveData();
        }

        private void InitializeComponent()
        {
            this.Text = "Regatta Race Officer - Archiwum";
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

            // Tytuł
            lblTitle = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(800, 40),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = AppColors.Navigation,
                Text = "ARCHIWUM REGAT"
            };
            this.Controls.Add(lblTitle);
            yPos += 60;

            // Informacja pomocnicza
            var lblInfo = new Label
            {
                Location = new Point(margin, yPos),
                Size = new Size(600, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = AppColors.TextHelper,
                Text = "Kliknij dwukrotnie na regaty, aby zobaczyć szczegóły i wyniki"
            };
            this.Controls.Add(lblInfo);
            yPos += 40;

            // Tabela archiwum
            int tableHeight = screenHeight - yPos - 140;
            dgvArchive = new DataGridView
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
                RowTemplate = { Height = 40 },
                EnableHeadersVisualStyles = false
            };

            dgvArchive.ColumnHeadersDefaultCellStyle.BackColor = AppColors.Navigation;
            dgvArchive.ColumnHeadersDefaultCellStyle.ForeColor = AppColors.TextWhite;
            dgvArchive.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvArchive.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvArchive.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
            dgvArchive.DefaultCellStyle.ForeColor = AppColors.TextWhite;
            dgvArchive.DefaultCellStyle.SelectionBackColor = AppColors.Navigation;
            dgvArchive.DefaultCellStyle.SelectionForeColor = AppColors.TextWhite;
            dgvArchive.DefaultCellStyle.Font = new Font("Segoe UI", 11);
            dgvArchive.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgvArchive.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);

            // Obsługa podwójnego kliknięcia
            dgvArchive.CellDoubleClick += DgvArchive_CellDoubleClick;
            
            // Obsługa kliknięć na przyciski (Delete)
            dgvArchive.CellContentClick += DgvArchive_CellContentClick;

            this.Controls.Add(dgvArchive);
            yPos += tableHeight + 20;

            // Przycisk powrotu
            btnBack = new Controls.RoundedButton
            {
                Location = new Point(margin, yPos),
                Size = new Size(300, 60),
                Text = "← Wróć do menu",
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBack.Click += BtnBack_Click;
            this.Controls.Add(btnBack);
        }

        private async void LoadArchiveData()
        {
            try
            {
                var service = RegattaService.Instance;
                regattas = await service.GetAllRegattasAsync();

                // Skonfiguruj kolumny
                dgvArchive.Columns.Clear();
                dgvArchive.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Id",
                    HeaderText = "ID",
                    Width = 60,
                    Visible = false
                });

                dgvArchive.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Name",
                    HeaderText = "Nazwa Regat",
                    Width = 350
                });

                dgvArchive.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Location",
                    HeaderText = "Miejsce",
                    Width = 300
                });

                dgvArchive.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "DateFrom",
                    HeaderText = "Data rozpoczęcia",
                    Width = 150
                });

                dgvArchive.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "DateTo",
                    HeaderText = "Data zakończenia",
                    Width = 150
                });

                dgvArchive.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TotalCrews",
                    HeaderText = "Liczba załóg",
                    Width = 120
                });

                dgvArchive.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "TotalRaces",
                    HeaderText = "Liczba biegów",
                    Width = 120
                });

                // Kolumna Delete (tylko w trybie Developer)
                if (DeveloperDataHelper.IsEnabled())
                {
                    var deleteColumn = new DataGridViewButtonColumn
                    {
                        Name = "Delete",
                        HeaderText = "Akcje",
                        Text = "🗑 Usuń",
                        UseColumnTextForButtonValue = true,
                        Width = 100
                    };
                    dgvArchive.Columns.Add(deleteColumn);
                }

                // Wypełnij dane
                foreach (var regatta in regattas)
                {
                    // Pobierz liczbę załóg i biegów
                    var crews = await service.GetCrewsByRegattaAsync(regatta.Id);
                    var races = await service.GetRacesByRegattaAsync(regatta.Id);

                    string location = $"{regatta.LocationCity}, {regatta.LocationWater}";

                    dgvArchive.Rows.Add(
                        regatta.Id,
                        regatta.Name,
                        location,
                        regatta.DateFrom.ToString("dd.MM.yyyy"),
                        regatta.DateTo.ToString("dd.MM.yyyy"),
                        crews.Count(),
                        races.Count()
                    );
                }

                // Aktualizuj tytuł
                lblTitle.Text = $"ARCHIWUM REGAT ({regattas.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania archiwum: {ex.Message}",
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvArchive_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Kliknięto w nagłówek

            try
            {
                var row = dgvArchive.Rows[e.RowIndex];
                if (row.Cells["Id"].Value == null) return;

                int regattaId = Convert.ToInt32(row.Cells["Id"].Value);

                // Otwórz formularz podsumowania dla wybranej regaty (tryb archiwum)
                RaceSummaryForm summaryForm = new RaceSummaryForm(regattaId, isArchiveMode: true);
                summaryForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas otwierania wyników: {ex.Message}",
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void DgvArchive_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Kliknięto w nagłówek

            // Sprawdź czy kliknięto w kolumnę Delete
            if (dgvArchive.Columns[e.ColumnIndex].Name == "Delete")
            {
                try
                {
                    var row = dgvArchive.Rows[e.RowIndex];
                    if (row.Cells["Id"].Value == null) return;

                    int regattaId = Convert.ToInt32(row.Cells["Id"].Value);
                    string regattaName = row.Cells["Name"].Value?.ToString() ?? "?";

                    var result = MessageBox.Show(
                        $"Czy na pewno chcesz usunąć regaty \"{regattaName}\"?\\n\\nZostaną usunięte wszystkie załogi, biegi i wyniki związane z tymi regatami.\\n\\nTa operacja jest nieodwracalna!",
                        "Potwierdzenie usunięcia",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (result == DialogResult.Yes)
                    {
                        var service = RegattaService.Instance;
                        await service.DeleteRegattaAsync(regattaId);
                        
                        MessageBox.Show(
                            "Regaty zostały usunięte pomyślnie.",
                            "Informacja",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Odśwież listę
                        LoadArchiveData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Błąd podczas usuwania regat: {ex.Message}",
                        "Błąd",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void BtnBack_Click(object? sender, EventArgs e)
        {
            StartForm startForm = new StartForm();
            startForm.Show();
            this.Close();
        }
    }
}
