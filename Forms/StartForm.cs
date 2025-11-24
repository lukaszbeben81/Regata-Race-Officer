namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Główny formularz startowy aplikacji
    /// </summary>
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += StartForm_KeyDown;
            this.Load += StartForm_Load;
        }

        private async void StartForm_Load(object? sender, EventArgs e)
        {
            // Wyśrodkuj labele w stopce
            CenterFooterLabels();
            
            // Sprawdź aktualizacje w tle
            await CheckForUpdatesAsync();
        }

        private void CenterFooterLabels()
        {
            // Wyśrodkuj lblVersion
            lblVersion.Location = new Point((this.ClientSize.Width - lblVersion.Width) / 2, 600);
            
            // Wyśrodkuj lblAuthor
            lblAuthor.Location = new Point((this.ClientSize.Width - lblAuthor.Width) / 2, 630);
            
            // Wyśrodkuj lblWebsite
            lblWebsite.Location = new Point((this.ClientSize.Width - lblWebsite.Width) / 2, 655);
        }

        private async Task CheckForUpdatesAsync()
        {
            try
            {
                var updateService = Services.UpdateService.Instance;
                var updateInfo = await updateService.CheckForUpdatesAsync();

                if (updateInfo != null && updateInfo.IsUpdateAvailable)
                {
                    var result = MessageBox.Show(
                        $"✨ Dostępna jest nowa wersja aplikacji!\n\n" +
                        $"Aktualna wersja: {updateInfo.CurrentVersion}\n" +
                        $"Nowa wersja: {updateInfo.LatestVersion}\n\n" +
                        $"{updateInfo.ReleaseName}\n\n" +
                        $"Czy chcesz przejść do strony pobierania?",
                        "Aktualizacja dostępna",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = updateInfo.DownloadUrl,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch
            {
                // Cicho ignoruj błędy sprawdzania aktualizacji
            }
        }

        private void StartForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // Ctrl + Alt + D włącza tryb developera
            if (e.Control && e.Alt && e.KeyCode == Keys.D)
            {
                var settings = Models.AppSettings.Instance;
                settings.DeveloperMode = !settings.DeveloperMode;
                settings.Save();

                string status = settings.DeveloperMode ? "WŁĄCZONY" : "WYŁĄCZONY";
                MessageBox.Show($"Tryb Developer został {status}", "Tryb Developer", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                e.Handled = true;
            }
        }

        private void BtnNewRegatta_Click(object? sender, EventArgs e)
        {
            NewRegattaForm newRegattaForm = new NewRegattaForm();
            newRegattaForm.Show();
            this.Hide();
        }

        private void BtnArchive_Click(object? sender, EventArgs e)
        {
            ArchiveForm archiveForm = new ArchiveForm();
            archiveForm.Show();
            this.Hide();
        }

        private void BtnSettings_Click(object? sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm();
            settingsForm.Show();
            this.Hide();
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

        private void LblVersion_Click(object? sender, EventArgs e)
        {
            // Okno dialogowe z listą zmian (changelog)
            Form changelogForm = new Form();
            changelogForm.Text = "Lista zmian - Regatta Race Officer";
            changelogForm.Size = new Size(900, 700);
            changelogForm.StartPosition = FormStartPosition.CenterParent;
            changelogForm.BackColor = AppColors.Background;
            changelogForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            changelogForm.MaximizeBox = false;
            changelogForm.MinimizeBox = false;

            RichTextBox rtbChangelog = new RichTextBox();
            rtbChangelog.Dock = DockStyle.Fill;
            rtbChangelog.BackColor = AppColors.Background;
            rtbChangelog.ForeColor = Color.White;
            rtbChangelog.Font = new Font("Consolas", 10F);
            rtbChangelog.ReadOnly = true;
            rtbChangelog.BorderStyle = BorderStyle.None;
            rtbChangelog.Padding = new Padding(20);

            // Dodaj nagłówek
            rtbChangelog.SelectionFont = new Font("Segoe UI", 16F, FontStyle.Bold);
            rtbChangelog.SelectionColor = AppColors.Navigation;
            rtbChangelog.AppendText("REGATTA RACE OFFICER\\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 12F);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("Historia zmian i aktualizacji\\n\\n");

            // Wersja 1.0.0
            rtbChangelog.SelectionFont = new Font("Segoe UI", 14F, FontStyle.Bold);
            rtbChangelog.SelectionColor = AppColors.Positive;
            rtbChangelog.AppendText("═══════════════════════════════════════════════════════\\n");
            rtbChangelog.AppendText("Wersja 1.0.0 - Wydanie początkowe (2024-11-24)\\n");
            rtbChangelog.AppendText("═══════════════════════════════════════════════════════\\n\\n");

            // Funkcje podstawowe
            rtbChangelog.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbChangelog.SelectionColor = Color.White;
            rtbChangelog.AppendText("FUNKCJE PODSTAWOWE:\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 10F);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("  • Tworzenie nowych regat z obsługą do 5 klas\n");
            rtbChangelog.AppendText("  • Rejestracja załóg z numerami żaglowymi\n");
            rtbChangelog.AppendText("  • Pomiar czasu biegu z możliwością ręcznego wprowadzania wyników\n");
            rtbChangelog.AppendText("  • System kar (DSQ, DNF, 1 punkt, 2 punkty, 3 punkty)\n");
            rtbChangelog.AppendText("  • Obsługa wielu kar dla jednej załogi\n");
            rtbChangelog.AppendText("  • Automatyczna punktacja według przepisów RRS\n\n");

            // System odrzutki
            rtbChangelog.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbChangelog.SelectionColor = Color.White;
            rtbChangelog.AppendText("SYSTEM ODRZUTKI:\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 10F);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("  • Możliwość włączenia odrzutki dla każdej klasy osobno\n");
            rtbChangelog.AppendText("  • Automatyczne wykluczanie najgorszego wyniku\n");
            rtbChangelog.AppendText("  • Wizualne oznaczenie odrzuconego wyniku (nawiasy)\n");
            rtbChangelog.AppendText("  • Dynamiczne przeliczanie wyników po włączeniu/wyłączeniu\n\n");

            // Export i raporty
            rtbChangelog.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbChangelog.SelectionColor = Color.White;
            rtbChangelog.AppendText("EXPORT I RAPORTY:\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 10F);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("  • Export wyników do CSV (z obsługą polskich znaków)\n");
            rtbChangelog.AppendText("  • Export do pliku tekstowego (formatowane tabele)\n");
            rtbChangelog.AppendText("  • Uwzględnienie informacji o składzie jury\n");
            rtbChangelog.AppendText("  • Uwzględnienie nazw załóg w eksporcie\n");
            rtbChangelog.AppendText("  • Nazwy plików zawierają sygnaturę regat\n\n");

            // Interfejs
            rtbChangelog.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbChangelog.SelectionColor = Color.White;
            rtbChangelog.AppendText("INTERFEJS UŻYTKOWNIKA:\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 10F);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("  • Ciemny motyw zoptymalizowany dla tabletów\n");
            rtbChangelog.AppendText("  • Orientacja pozioma (landscape)\n");
            rtbChangelog.AppendText("  • Duże, czytelne przyciski\n");
            rtbChangelog.AppendText("  • Kolorowe oznaczenia akcji (zielony, niebieski, czerwony, pomarańczowy)\n");
            rtbChangelog.AppendText("  • Instrukcja obsługi w ustawieniach\n");
            rtbChangelog.AppendText("  • Informacje o przepisach RRS (Appendix A)\n\n");

            // Baza danych
            rtbChangelog.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbChangelog.SelectionColor = Color.White;
            rtbChangelog.AppendText("ZARZĄDZANIE DANYMI:\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 10F);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("  • Automatyczna baza danych SQLite\n");
            rtbChangelog.AppendText("  • Archiwum wszystkich regat\n");
            rtbChangelog.AppendText("  • Możliwość edycji wyników\n");
            rtbChangelog.AppendText("  • Automatyczna migracja bazy przy aktualizacjach\n\n");

            // Tryb developera
            rtbChangelog.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbChangelog.SelectionColor = AppColors.Warning;
            rtbChangelog.AppendText("FUNKCJE ZAAWANSOWANE:\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 10F);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("  • Tryb developera (Ctrl+Alt+D) z danymi testowymi\n");
            rtbChangelog.AppendText("  • Unikalne sygnatury regat (YYMMDD + nazwa + czas)\n\n");

            // Licencja
            rtbChangelog.SelectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            rtbChangelog.SelectionColor = AppColors.Positive;
            rtbChangelog.AppendText("LICENCJA I UŻYTKOWANIE:\n");
            rtbChangelog.SelectionFont = new Font("Segoe UI", 10F);
            rtbChangelog.SelectionColor = Color.White;
            rtbChangelog.AppendText("  • Program jest całkowicie BEZPŁATNY\n");
            rtbChangelog.AppendText("  • Licencja MIT - wolne oprogramowanie\n");
            rtbChangelog.AppendText("  • Możesz używać, kopiować i modyfikować bez ograniczeń\n");
            rtbChangelog.AppendText("  • Brak opłat za użytkowanie komercyjne lub prywatne\n\n");

            // Stopka
            rtbChangelog.SelectionFont = new Font("Segoe UI", 9F, FontStyle.Italic);
            rtbChangelog.SelectionColor = AppColors.TextHelper;
            rtbChangelog.AppendText("\n═══════════════════════════════════════════════════════\n");
            rtbChangelog.AppendText("Powered by Łukasz Bęben | www.darslaska.pl\n");
            rtbChangelog.AppendText("Darmowe oprogramowanie na licencji MIT\n");

            changelogForm.Controls.Add(rtbChangelog);
            changelogForm.ShowDialog(this);
        }

        private void LblWebsite_Click(object? sender, EventArgs e)
        {
            // Otwórz stronę www w domyślnej przeglądarce
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://www.darslaska.pl",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie można otworzyć strony internetowej:\\n{ex.Message}", 
                    "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
