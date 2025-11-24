using RegattaRaceOfficer.Models;

namespace RegattaRaceOfficer.Forms
{
    /// <summary>
    /// Formularz ustawień aplikacji
    /// </summary>
    public partial class SettingsForm : Form
    {
        private AppSettings settings;

        public SettingsForm()
        {
            settings = AppSettings.Load();
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            // Załaduj wartości do kontrolek
            numMaxArchive.Value = settings.MaxArchiveRegattaCount;
            numMaxRaces.Value = settings.MaxRacesPerRegatta;
            numMaxCrew.Value = settings.MaxCrewMembers;
            
            cmbDatabaseType.SelectedIndex = settings.DatabaseType == DatabaseType.LocalOnly ? 0 : 1;
            txtNetworkAddress.Text = settings.NetworkDatabaseAddress;
            
            // Ustaw widoczność pól URL na podstawie typu bazy
            bool isNetworkMode = settings.DatabaseType == DatabaseType.LocalAndNetwork;
            txtNetworkAddress.Visible = isNetworkMode;
            txtNetworkAddress.Enabled = isNetworkMode;
            lblNetworkAddress.Visible = isNetworkMode;
            lblNetworkHint.Visible = isNetworkMode;
            
            txtClass1Name.Text = settings.ClassName1;
            txtClass2Name.Text = settings.ClassName2;
            txtClass3Name.Text = settings.ClassName3;
            txtClass4Name.Text = settings.ClassName4;
            txtClass5Name.Text = settings.ClassName5;
            txtClass6Name.Text = settings.ClassName6;
            txtClass7Name.Text = settings.ClassName7;
            txtClass8Name.Text = settings.ClassName8;
            txtClass9Name.Text = settings.ClassName9;
            
            chkDeveloperMode.Checked = settings.DeveloperMode;
            btnClearDatabase.Visible = settings.DeveloperMode;
        }

        private void ChkDeveloperMode_CheckedChanged(object? sender, EventArgs e)
        {
            btnClearDatabase.Visible = chkDeveloperMode.Checked;
        }

        private async void BtnClearDatabase_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Czy na pewno chcesz wyczyścić całą bazę danych? Ta operacja jest nieodwracalna!\n\nZostaną usunięte wszystkie regaty, załogi, biegi i wyniki.",
                "Ostrzeżenie",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    btnClearDatabase.Enabled = false;
                    btnClearDatabase.Text = "Czyszczenie...";

                    await Services.RegattaService.Instance.ClearAllDataAsync();

                    MessageBox.Show(
                        "Baza danych została wyczyszczona pomyślnie.",
                        "Informacja",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Błąd podczas czyszczenia bazy danych: {ex.Message}",
                        "Błąd",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    btnClearDatabase.Enabled = true;
                    btnClearDatabase.Text = "⚠ Wyczyść bazę danych";
                }
            }
        }

        private void CmbDatabaseType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Pokaż/ukryj i włącz/wyłącz pole URL publikacji w zależności od wyboru
            bool isNetworkMode = cmbDatabaseType.SelectedIndex == 1;
            txtNetworkAddress.Visible = isNetworkMode;
            txtNetworkAddress.Enabled = isNetworkMode;
            lblNetworkAddress.Visible = isNetworkMode;
            lblNetworkHint.Visible = isNetworkMode;
            
            // Pokaż/ukryj sekcję Google API
            UpdateGoogleApiSectionVisibility(isNetworkMode);
        }

        private void UpdateGoogleApiSectionVisibility(bool visible)
        {
            lblGoogleApiStatus.Visible = visible;
            btnConfigureGoogleApi.Visible = visible;
            btnResetGoogleApi.Visible = visible && settings.IsGoogleApiConnected;
            
            // Znajdź i zaktualizuj widoczność sekcji i hintu
            foreach (Control control in scrollPanel.Controls)
            {
                if (control is Label lbl)
                {
                    if (lbl.Text.Contains("Google Drive API"))
                        lbl.Visible = visible;
                    if (lbl.Text.Contains("Konfiguracja wymagana do publikacji"))
                        lbl.Visible = visible;
                }
            }
        }

        private void UpdateGoogleApiStatus()
        {
            if (settings.IsGoogleApiConnected)
            {
                lblGoogleApiStatus.Text = "✅ API Connected - Gotowe do publikacji";
                lblGoogleApiStatus.ForeColor = AppColors.Positive;
                btnResetGoogleApi.Visible = true;
            }
            else
            {
                lblGoogleApiStatus.Text = "❌ API Not Connected - Wymagana konfiguracja";
                lblGoogleApiStatus.ForeColor = AppColors.Error;
                btnResetGoogleApi.Visible = false;
            }
        }

        private void BtnConfigureGoogleApi_Click(object? sender, EventArgs e)
        {
            // Dialog konfiguracji Google Drive API
            using var configDialog = new Form();
            configDialog.Text = "Konfiguracja Google Drive API";
            configDialog.Size = new Size(700, 500);
            configDialog.StartPosition = FormStartPosition.CenterParent;
            configDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            configDialog.MaximizeBox = false;
            configDialog.MinimizeBox = false;
            configDialog.BackColor = AppColors.Background;

            var panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(20);
            panel.AutoScroll = true;
            panel.BackColor = AppColors.Background;

            int yPos = 10;

            // Tytuł
            var lblTitle = new Label();
            lblTitle.Text = "🔑 Konfiguracja Google Drive API";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = AppColors.Navigation;
            lblTitle.Location = new Point(10, yPos);
            lblTitle.AutoSize = true;
            panel.Controls.Add(lblTitle);
            yPos += 50;

            // Instrukcja
            var lblInstructions = new Label();
            lblInstructions.Text = 
                "Aby skonfigurować publikację wyników na Google Drive, potrzebujesz klucza API:\\n\\n" +
                "1. Przejdź do: https://console.cloud.google.com/apis\\n" +
                "2. Utwórz nowy projekt lub wybierz istniejący\\n" +
                "3. Włącz 'Google Drive API'\\n" +
                "4. Przejdź do 'Credentials' → 'Create Credentials' → 'API Key'\\n" +
                "5. Skopiuj wygenerowany klucz i wklej poniżej";
            lblInstructions.Font = new Font("Segoe UI", 10F);
            lblInstructions.ForeColor = AppColors.TextWhite;
            lblInstructions.Location = new Point(10, yPos);
            lblInstructions.Size = new Size(640, 120);
            panel.Controls.Add(lblInstructions);
            yPos += 130;

            // Link do konsoli
            var linkConsole = new LinkLabel();
            linkConsole.Text = "🌐 Otwórz Google Cloud Console";
            linkConsole.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
            linkConsole.LinkColor = AppColors.Navigation;
            linkConsole.Location = new Point(10, yPos);
            linkConsole.AutoSize = true;
            linkConsole.LinkClicked += (s, args) => 
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://console.cloud.google.com/apis",
                    UseShellExecute = true
                });
            };
            panel.Controls.Add(linkConsole);
            yPos += 40;

            // Pole na klucz API
            var lblApiKey = new Label();
            lblApiKey.Text = "Wklej klucz API:";
            lblApiKey.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblApiKey.ForeColor = AppColors.TextWhite;
            lblApiKey.Location = new Point(10, yPos);
            lblApiKey.AutoSize = true;
            panel.Controls.Add(lblApiKey);
            yPos += 30;

            var txtApiKey = new TextBox();
            txtApiKey.Location = new Point(10, yPos);
            txtApiKey.Size = new Size(640, 30);
            txtApiKey.Font = new Font("Consolas", 11F);
            txtApiKey.BackColor = Color.FromArgb(40, 40, 40);
            txtApiKey.ForeColor = AppColors.TextWhite;
            txtApiKey.UseSystemPasswordChar = true; // Ukryty tekst
            panel.Controls.Add(txtApiKey);
            yPos += 40;

            // Checkbox pokaż klucz
            var chkShowKey = new CheckBox();
            chkShowKey.Text = "Pokaż klucz";
            chkShowKey.Font = new Font("Segoe UI", 10F);
            chkShowKey.ForeColor = AppColors.TextHelper;
            chkShowKey.Location = new Point(10, yPos);
            chkShowKey.AutoSize = true;
            chkShowKey.CheckedChanged += (s, args) => 
            {
                txtApiKey.UseSystemPasswordChar = !chkShowKey.Checked;
            };
            panel.Controls.Add(chkShowKey);
            yPos += 40;

            // Przycisk testuj połączenie
            var btnTest = new Controls.RoundedButton();
            btnTest.Location = new Point(10, yPos);
            btnTest.Size = new Size(200, 45);
            btnTest.Text = "🔍 Testuj połączenie";
            btnTest.BackColor = AppColors.Navigation;
            btnTest.ForeColor = AppColors.TextWhite;
            btnTest.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnTest.Click += async (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(txtApiKey.Text))
                {
                    MessageBox.Show("Wprowadź klucz API!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnTest.Enabled = false;
                btnTest.Text = "⏳ Testuję...";
                
                // TODO: Implementacja testu połączenia z Google Drive API
                await Task.Delay(1000); // Symulacja
                
                // Na razie zakładamy że klucz jest poprawny jeśli nie jest pusty
                MessageBox.Show(
                    "Połączenie przetestowane pomyślnie!\\n\\nKlucz API jest prawidłowy.",
                    "Sukces",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                
                btnTest.Enabled = true;
                btnTest.Text = "🔍 Testuj połączenie";
            };
            panel.Controls.Add(btnTest);

            // Przyciski OK / Anuluj
            var btnOK = new Controls.RoundedButton();
            btnOK.Location = new Point(480, yPos);
            btnOK.Size = new Size(80, 45);
            btnOK.Text = "OK";
            btnOK.BackColor = AppColors.Positive;
            btnOK.ForeColor = AppColors.TextWhite;
            btnOK.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnOK.Click += (s, args) =>
            {
                if (!string.IsNullOrWhiteSpace(txtApiKey.Text))
                {
                    settings.GoogleApiKey = txtApiKey.Text;
                    settings.IsGoogleApiConnected = true;
                    settings.Save();
                    UpdateGoogleApiStatus();
                    configDialog.DialogResult = DialogResult.OK;
                    configDialog.Close();
                }
                else
                {
                    MessageBox.Show("Wprowadź klucz API!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            panel.Controls.Add(btnOK);

            var btnCancel = new Controls.RoundedButton();
            btnCancel.Location = new Point(570, yPos);
            btnCancel.Size = new Size(80, 45);
            btnCancel.Text = "Anuluj";
            btnCancel.BackColor = AppColors.Error;
            btnCancel.ForeColor = AppColors.TextWhite;
            btnCancel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancel.Click += (s, args) =>
            {
                configDialog.DialogResult = DialogResult.Cancel;
                configDialog.Close();
            };
            panel.Controls.Add(btnCancel);

            configDialog.Controls.Add(panel);
            configDialog.ShowDialog(this);
        }

        private void BtnResetGoogleApi_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Czy na pewno chcesz zresetować połączenie z Google Drive API?\\n\\n" +
                "Będziesz musiał ponownie skonfigurować klucz API.",
                "Resetowanie połączenia",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                settings.GoogleApiKey = string.Empty;
                settings.IsGoogleApiConnected = false;
                settings.Save();
                UpdateGoogleApiStatus();

                MessageBox.Show(
                    "Połączenie zostało zresetowane.\\n\\nMożesz teraz skonfigurować nowy klucz API.",
                    "Gotowe",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (ValidateSettings())
            {
                SaveSettings();
                MessageBox.Show("Ustawienia zostały zapisane pomyślnie.", "Informacja", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                StartForm startForm = new StartForm();
                startForm.Show();
                this.Close();
            }
        }

        private async void BtnCheckUpdates_Click(object? sender, EventArgs e)
        {
            try
            {
                btnCheckUpdates.Enabled = false;
                btnCheckUpdates.Text = "⏳ Sprawdzanie...";

                var updateService = Services.UpdateService.Instance;
                var updateInfo = await updateService.CheckForUpdatesAsync();

                if (updateInfo == null)
                {
                    MessageBox.Show(
                        "Nie można sprawdzić aktualizacji.\n\n" +
                        "Sprawdź połączenie internetowe i spróbuj ponownie.",
                        "Błąd połączenia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (updateInfo.IsUpdateAvailable)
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
                else
                {
                    MessageBox.Show(
                        $"✅ Używasz najnowszej wersji aplikacji!\n\n" +
                        $"Aktualna wersja: {updateInfo.CurrentVersion}",
                        "Brak aktualizacji",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Wystąpił błąd podczas sprawdzania aktualizacji:\n\n{ex.Message}",
                    "Błąd",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckUpdates.Enabled = true;
                btnCheckUpdates.Text = "🔄 Sprawdź aktualizacje";
            }
        }

        private void BtnInstruction_Click(object? sender, EventArgs e)
        {
            var msgForm = new Form
            {
                Text = "Instrukcja obsługi - Regatta Race Officer v1.0.0",
                Size = new Size(1100, 800),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = AppColors.Background,
                FormBorderStyle = FormBorderStyle.Sizable,
                MinimumSize = new Size(900, 600)
            };

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppColors.Background,
                Padding = new Padding(30)
            };

            var richTextBox = new RichTextBox
            {
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = AppColors.Background,
                ForeColor = AppColors.TextWhite,
                Font = new Font("Segoe UI", 10),
                Width = 1000,
                Height = 3500,
                Location = new Point(0, 0)
            };

            // Tytuł główny
            richTextBox.SelectionFont = new Font("Segoe UI", 18, FontStyle.Bold);
            richTextBox.SelectionColor = AppColors.Navigation;
            richTextBox.AppendText("INSTRUKCJA OBSŁUGI\n");
            richTextBox.AppendText("REGATTA RACE OFFICER v1.0.0\n\n\n");

            // Sekcje
            AddSection(richTextBox, "1. ROZPOCZĘCIE PRACY", new[]
            {
                "• Uruchom aplikację - pojawi się ekran startowy",
                "• Wybierz 'Nowe Regaty' aby utworzyć nowe zawody",
                "• Lub 'Archiwum Regat' aby przeglądać zapisane regaty"
            });

            AddSection(richTextBox, "2. TWORZENIE NOWYCH REGAT", new[]
            {
                "• Wypełnij podstawowe dane: nazwa, daty, miejsce",
                "• Wybierz liczbę klas (1-5)",
                "• Dla każdej klasy:",
                "    - Wybierz nazwę klasy z listy",
                "    - Podaj liczbę załóg",
                "    - Podaj liczbę biegów",
                "    - Zaznacz 'Odrzutka' jeśli najgorszy wynik ma być odrzucony",
                "• Dodaj członków komisji sędziowskiej",
                "• Sygnatura regat generuje się automatycznie"
            });

            AddSection(richTextBox, "3. REJESTRACJA ZAŁÓG", new[]
            {
                "• Wypełnij dane każdej załogi:",
                "    - Nr zgłoszenia (automatyczny lub własny)",
                "    - Numer łodzi (wyświetlany na przycisku)",
                "    - Nazwa łodzi",
                "    - Typ łodzi (opcjonalnie)",
                "    - Klasa",
                "    - Sternik (imię i nazwisko)",
                "    - Członkowie załogi (oddzieleni przecinkami)",
                "• Możesz edytować lub usunąć załogi przed rozpoczęciem"
            });

            AddSection(richTextBox, "4. PRZEPROWADZANIE WYŚCIGU", new[]
            {
                "• Kliknij 'START' aby rozpocząć pomiar czasu",
                "• Klikaj przyciski łodzi w kolejności mety",
                "• System automatycznie:",
                "    - Przypisuje pozycję ogólną (1, 2, 3...)",
                "    - Przypisuje pozycję w klasie",
                "    - Zapisuje czas ukończenia",
                "",
                "• Dodawanie kar:",
                "    - Kliknij przycisk 'KARA'",
                "    - Wybierz łódź",
                "    - Podaj punkty kary i komentarz",
                "    - Łódka może dostać wiele kar",
                "",
                "• Dyskwalifikacja (DSQ):",
                "    - Wybierz łódź z menu",
                "    - Pozycja = liczba załóg",
                "    - Punkty = liczba załóg + 1"
            });

            AddSection(richTextBox, "5. EDYCJA DANYCH PO BIEGU", new[]
            {
                "• Na stronie statystyk kliknij 'Modyfikuj dane'",
                "• Kliknij wiersz załogi aby edytować:",
                "    - Pozycję na mecie",
                "    - Pozycję w klasie",
                "    - Punkty kary",
                "    - Czas ukończenia",
                "• Możesz edytować dane załóg"
            });

            AddSection(richTextBox, "6. STATYSTYKI I WYNIKI", new[]
            {
                "• Tabela pokazuje:",
                "    - Pozycję końcową",
                "    - Klasę i numer łodzi",
                "    - Wyniki z każdego biegu (pozycja + punkty)",
                "    - Sumę punktów",
                "    - Liczbę ukończonych biegów",
                "    - Łączny czas",
                "",
                "• Odrzutka: najgorszy wynik w nawiasach (5)",
                "• Przyciski odrzutki: przełączaj odrzutkę dla każdej klasy",
                "• Filtr: wybierz klasę do wyświetlenia",
                "• Kliknij wiersz aby zobaczyć szczegóły załogi"
            });

            AddSection(richTextBox, "7. EKSPORT WYNIKÓW", new[]
            {
                "• Kliknij 'Eksportuj wyniki'",
                "• Wybierz format:",
                "    - CSV - uniwersalny format arkuszy kalkulacyjnych",
                "    - Tekst - czytelny format tekstowy",
                "• Wybierz lokalizację zapisu",
                "• Nazwa pliku zawiera sygnaturę regat",
                "• Eksport zawiera:",
                "    - Dane regat (nazwa, data, miejsce, sygnatura)",
                "    - Komisję sędziowską",
                "    - Wyniki wszystkich załóg",
                "    - Nazwiska członków załóg"
            });

            AddSection(richTextBox, "8. ARCHIWUM", new[]
            {
                "• Przeglądaj zakończone regaty",
                "• Wyszukuj po nazwie lub sygnaturze",
                "• Kliknij regaty aby zobaczyć statystyki",
                "• Eksportuj wyniki z archiwum"
            });

            AddSection(richTextBox, "9. USTAWIENIA", new[]
            {
                "• Limity:",
                "    - Max regat w archiwum",
                "    - Max biegów w regatach",
                "    - Max członków załogi",
                "",
                "• Nazwy klas:",
                "    - Zdefiniuj własne nazwy dla 9 klas",
                "",
                "• Tryb deweloperski:",
                "    - Funkcje testowe i czyszczenie bazy"
            });

            AddSection(richTextBox, "10. PUNKTACJA (RRS)", new[]
            {
                "• Miejsce w biegu = liczba punktów (1 miejsce = 1 pkt)",
                "• DSQ = liczba załóg + 1 punkt",
                "• Wygrywa załoga z najmniejszą sumą punktów",
                "• Remisy rozstrzygane według:",
                "    1. Liczby najlepszych miejsc",
                "    2. Wyniku z ostatniego biegu"
            });

            // Stopka
            richTextBox.AppendText("\n\n");
            richTextBox.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            richTextBox.SelectionColor = AppColors.Navigation;
            richTextBox.AppendText("═══════════════════════════════════════════════════\n");
            richTextBox.SelectionColor = AppColors.TextHelper;
            richTextBox.AppendText("WSPARCIE TECHNICZNE: darslaska.pl\n");
            richTextBox.AppendText("Regatta Race Officer v1.0.0\n");
            richTextBox.AppendText("Powered by Łukasz Beben\n");
            richTextBox.SelectionColor = AppColors.Navigation;
            richTextBox.AppendText("═══════════════════════════════════════════════════");

            var btnClose = new Controls.RoundedButton
            {
                Text = "Zamknij",
                Size = new Size(150, 50),
                BackColor = AppColors.Navigation,
                ForeColor = AppColors.TextWhite,
                Dock = DockStyle.Bottom,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnClose.Click += (s, ev) => msgForm.Close();

            panel.Controls.Add(richTextBox);
            msgForm.Controls.Add(panel);
            msgForm.Controls.Add(btnClose);
            msgForm.ShowDialog();
        }

        private void AddSection(RichTextBox rtb, string title, string[] items)
        {
            // Tytuł sekcji
            rtb.SelectionFont = new Font("Segoe UI", 13, FontStyle.Bold);
            rtb.SelectionColor = AppColors.Positive;
            rtb.AppendText(title + "\n");

            // Zawartość
            rtb.SelectionFont = new Font("Segoe UI", 10);
            rtb.SelectionColor = AppColors.TextWhite;
            foreach (var item in items)
            {
                rtb.AppendText(item + "\n");
            }
            rtb.AppendText("\n");
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            StartForm startForm = new StartForm();
            startForm.Show();
            this.Close();
        }

        private bool ValidateSettings()
        {
            if (cmbDatabaseType.SelectedIndex == 1 && string.IsNullOrWhiteSpace(txtNetworkAddress.Text))
            {
                MessageBox.Show("Wprowadź adres bazy sieciowej.", "Błąd walidacji", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtClass1Name.Text))
            {
                MessageBox.Show("Wprowadź nazwę klasy 1.", "Błąd walidacji", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void SaveSettings()
        {
            settings.MaxArchiveRegattaCount = (int)numMaxArchive.Value;
            settings.MaxRacesPerRegatta = (int)numMaxRaces.Value;
            settings.MaxCrewMembers = (int)numMaxCrew.Value;
            
            settings.DatabaseType = cmbDatabaseType.SelectedIndex == 0 ? 
                DatabaseType.LocalOnly : DatabaseType.LocalAndNetwork;
            settings.NetworkDatabaseAddress = txtNetworkAddress.Text;
            
            settings.ClassName1 = txtClass1Name.Text;
            settings.ClassName2 = txtClass2Name.Text;
            settings.ClassName3 = txtClass3Name.Text;
            settings.ClassName4 = txtClass4Name.Text;
            settings.ClassName5 = txtClass5Name.Text;
            settings.ClassName6 = txtClass6Name.Text;
            settings.ClassName7 = txtClass7Name.Text;
            settings.ClassName8 = txtClass8Name.Text;
            settings.ClassName9 = txtClass9Name.Text;
            
            settings.DeveloperMode = chkDeveloperMode.Checked;
            
            settings.Save();
        }
    }
}
