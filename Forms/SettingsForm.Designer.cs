namespace RegattaRaceOfficer.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Controls.TopBar topBar = null!;
        private Panel scrollPanel = null!;
        private Label lblTitle = null!;
        
        // Limity
        private Label lblMaxArchive = null!;
        private NumericUpDown numMaxArchive = null!;
        private Label lblMaxRaces = null!;
        private NumericUpDown numMaxRaces = null!;
        private Label lblMaxCrew = null!;
        private NumericUpDown numMaxCrew = null!;
        
        // Baza danych
        private Label lblDatabaseType = null!;
        private ComboBox cmbDatabaseType = null!;
        private Label lblNetworkAddress = null!;
        private TextBox txtNetworkAddress = null!;
        private Label lblNetworkHint = null!;
        
        // Google Drive API
        private Label lblGoogleApiStatus = null!;
        private Controls.RoundedButton btnConfigureGoogleApi = null!;
        private Controls.RoundedButton btnResetGoogleApi = null!;
        
        // Nazwy klas
        private Label lblClass1Name = null!;
        private TextBox txtClass1Name = null!;
        private Label lblClass2Name = null!;
        private TextBox txtClass2Name = null!;
        private Label lblClass3Name = null!;
        private TextBox txtClass3Name = null!;
        private Label lblClass4Name = null!;
        private TextBox txtClass4Name = null!;
        private Label lblClass5Name = null!;
        private TextBox txtClass5Name = null!;
        private Label lblClass6Name = null!;
        private TextBox txtClass6Name = null!;
        private Label lblClass7Name = null!;
        private TextBox txtClass7Name = null!;
        private Label lblClass8Name = null!;
        private TextBox txtClass8Name = null!;
        private Label lblClass9Name = null!;
        private TextBox txtClass9Name = null!;
        
        // Developer Mode
        private CheckBox chkDeveloperMode = null!;
        private Controls.RoundedButton btnClearDatabase = null!;
        
        private Controls.RoundedButton btnCheckUpdates = null!;
        private Controls.RoundedButton btnInstruction = null!;
        private Controls.RoundedButton btnSave = null!;
        private Controls.RoundedButton btnCancel = null!;
        private Label lblFooter = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            // TopBar
            this.topBar = new Controls.TopBar();

            // Main Panel (ze scrollem)
            this.scrollPanel = new Panel();
            this.scrollPanel.Location = new Point(0, 80);
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.BackColor = AppColors.Background;
            this.scrollPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Tytuł
            this.lblTitle = new Label();
            this.lblTitle.Text = "Ustawienia Aplikacji";
            this.lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTitle.ForeColor = AppColors.TextWhite;
            this.lblTitle.Location = new Point(20, 10);
            this.lblTitle.AutoSize = true;

            int leftCol = 20;
            int midCol = 360;
            int rightCol = 700;
            int inputWidth = 320;
            int rowHeight = 55;
            int startY = 60;

            // === SEKCJA LIMITÓW ===
            var lblLimitSection = CreateSectionLabel("Limity", leftCol, startY);
            this.scrollPanel.Controls.Add(lblLimitSection);

            // Informacja o limicie załóg
            var lblCrewLimitInfo = new Label();
            lblCrewLimitInfo.Text = "ℹ️ Maksymalna ilość załóg w regatach: 42";
            lblCrewLimitInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCrewLimitInfo.ForeColor = AppColors.Navigation;
            lblCrewLimitInfo.Location = new Point(leftCol, startY + 30);
            lblCrewLimitInfo.AutoSize = true;
            this.scrollPanel.Controls.Add(lblCrewLimitInfo);

            // Maksymalna ilość regat w archiwum
            this.lblMaxArchive = CreateLabel("Max regat w archiwum:", leftCol, startY + 60);
            this.numMaxArchive = CreateNumericUpDown(leftCol, startY + 78, 150, Models.AppSettings.MaxArchiveRegattaCountLimit);

            // Maksymalna ilość biegów
            this.lblMaxRaces = CreateLabel("Max biegów w regatach:", midCol, startY + 60);
            this.numMaxRaces = CreateNumericUpDown(midCol, startY + 78, 150, Models.AppSettings.MaxRacesPerRegattaLimit);

            // Maksymalna ilość zawodników
            this.lblMaxCrew = CreateLabel("Max zawodników w łódce:", rightCol, startY + 60);
            this.numMaxCrew = CreateNumericUpDown(rightCol, startY + 78, 150, Models.AppSettings.MaxCrewMembersLimit);

            // === SEKCJA BAZY DANYCH ===
            var lblDatabaseSection = CreateSectionLabel("Ustawienia bazy danych", leftCol, startY + rowHeight * 2);
            this.scrollPanel.Controls.Add(lblDatabaseSection);

            // Typ bazy danych
            this.lblDatabaseType = CreateLabel("Typ bazy danych:", leftCol, startY + rowHeight * 2 + 30);
            this.cmbDatabaseType = CreateComboBox(leftCol, startY + rowHeight * 2 + 48, inputWidth);
            this.cmbDatabaseType.Items.Add("Tylko lokalna");
            this.cmbDatabaseType.Items.Add("Lokalna i sieciowa");
            this.cmbDatabaseType.SelectedIndex = 0;
            this.cmbDatabaseType.SelectedIndexChanged += CmbDatabaseType_SelectedIndexChanged;

            // URL publikacji wyników (Google Drive / FTP)
            this.lblNetworkAddress = CreateLabel("URL publikacji wyników online:", midCol, startY + rowHeight * 2 + 30);
            this.txtNetworkAddress = CreateTextBox(midCol, startY + rowHeight * 2 + 48, inputWidth * 2);
            this.txtNetworkAddress.PlaceholderText = "https://drive.google.com/... lub ftp://server.com/...";
            this.txtNetworkAddress.Enabled = false;
            this.txtNetworkAddress.Visible = false;
            this.lblNetworkAddress.Visible = false;

            this.lblNetworkHint = new Label();
            this.lblNetworkHint.Text = "ℹ️ Adres URL do publikacji wyników w formacie JSON (aktywne w trybie 'Lokalna i sieciowa')";
            this.lblNetworkHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblNetworkHint.ForeColor = AppColors.TextHelper;
            this.lblNetworkHint.Location = new Point(midCol, startY + rowHeight * 2 + 78);
            this.lblNetworkHint.AutoSize = true;
            this.lblNetworkHint.Visible = false;
            this.scrollPanel.Controls.Add(this.lblNetworkHint);

            // === SEKCJA GOOGLE DRIVE API ===
            var lblGoogleApiSection = CreateSectionLabel("🔑 Google Drive API", leftCol, startY + rowHeight * 3 + 30);
            lblGoogleApiSection.Visible = false; // Widoczne tylko w trybie sieciowym
            this.scrollPanel.Controls.Add(lblGoogleApiSection);

            // Status połączenia
            this.lblGoogleApiStatus = new Label();
            this.lblGoogleApiStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblGoogleApiStatus.Location = new Point(leftCol, startY + rowHeight * 3 + 60);
            this.lblGoogleApiStatus.AutoSize = true;
            this.lblGoogleApiStatus.Visible = false;
            this.scrollPanel.Controls.Add(this.lblGoogleApiStatus);

            // Przycisk konfiguracji API
            this.btnConfigureGoogleApi = new Controls.RoundedButton();
            this.btnConfigureGoogleApi.Location = new Point(leftCol, startY + rowHeight * 3 + 95);
            this.btnConfigureGoogleApi.Size = new Size(280, 50);
            this.btnConfigureGoogleApi.Text = "⚙️ Konfiguruj połączenie";
            this.btnConfigureGoogleApi.BackColor = AppColors.Navigation;
            this.btnConfigureGoogleApi.ForeColor = AppColors.TextWhite;
            this.btnConfigureGoogleApi.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.btnConfigureGoogleApi.Cursor = Cursors.Hand;
            this.btnConfigureGoogleApi.Visible = false;
            this.btnConfigureGoogleApi.Click += BtnConfigureGoogleApi_Click;
            this.scrollPanel.Controls.Add(this.btnConfigureGoogleApi);

            // Przycisk resetowania API
            this.btnResetGoogleApi = new Controls.RoundedButton();
            this.btnResetGoogleApi.Location = new Point(leftCol + 300, startY + rowHeight * 3 + 95);
            this.btnResetGoogleApi.Size = new Size(280, 50);
            this.btnResetGoogleApi.Text = "🔄 Resetuj połączenie";
            this.btnResetGoogleApi.BackColor = AppColors.Error;
            this.btnResetGoogleApi.ForeColor = AppColors.TextWhite;
            this.btnResetGoogleApi.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.btnResetGoogleApi.Cursor = Cursors.Hand;
            this.btnResetGoogleApi.Visible = false;
            this.btnResetGoogleApi.Click += BtnResetGoogleApi_Click;
            this.scrollPanel.Controls.Add(this.btnResetGoogleApi);

            var lblGoogleApiHint = new Label();
            lblGoogleApiHint.Text = "ℹ️ Konfiguracja wymagana do publikacji wyników na Google Drive. Klucz API jest bezpiecznie przechowywany.";
            lblGoogleApiHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblGoogleApiHint.ForeColor = AppColors.TextHelper;
            lblGoogleApiHint.Location = new Point(leftCol, startY + rowHeight * 3 + 155);
            lblGoogleApiHint.MaximumSize = new Size(800, 0);
            lblGoogleApiHint.AutoSize = true;
            lblGoogleApiHint.Visible = false;
            this.scrollPanel.Controls.Add(lblGoogleApiHint);

            // Ustaw początkowy status po zainicjalizowaniu wszystkich kontrolek
            UpdateGoogleApiStatus();

            // === SEKCJA KLAS ===
            var lblClassSection = CreateSectionLabel("Predefiniowane nazwy klas", leftCol, startY + rowHeight * 5 + 100);
            this.scrollPanel.Controls.Add(lblClassSection);

            int classStartY = startY + rowHeight * 5 + 130;

            // Klasy w 3 kolumnach
            this.lblClass1Name = CreateLabel("Klasa 1:", leftCol, classStartY);
            this.txtClass1Name = CreateTextBox(leftCol, classStartY + 18, inputWidth);

            this.lblClass2Name = CreateLabel("Klasa 2:", midCol, classStartY);
            this.txtClass2Name = CreateTextBox(midCol, classStartY + 18, inputWidth);

            this.lblClass3Name = CreateLabel("Klasa 3:", rightCol, classStartY);
            this.txtClass3Name = CreateTextBox(rightCol, classStartY + 18, inputWidth);

            this.lblClass4Name = CreateLabel("Klasa 4:", leftCol, classStartY + rowHeight);
            this.txtClass4Name = CreateTextBox(leftCol, classStartY + rowHeight + 18, inputWidth);

            this.lblClass5Name = CreateLabel("Klasa 5:", midCol, classStartY + rowHeight);
            this.txtClass5Name = CreateTextBox(midCol, classStartY + rowHeight + 18, inputWidth);

            this.lblClass6Name = CreateLabel("Klasa 6:", rightCol, classStartY + rowHeight);
            this.txtClass6Name = CreateTextBox(rightCol, classStartY + rowHeight + 18, inputWidth);

            this.lblClass7Name = CreateLabel("Klasa 7:", leftCol, classStartY + rowHeight * 2);
            this.txtClass7Name = CreateTextBox(leftCol, classStartY + rowHeight * 2 + 18, inputWidth);

            this.lblClass8Name = CreateLabel("Klasa 8:", midCol, classStartY + rowHeight * 2);
            this.txtClass8Name = CreateTextBox(midCol, classStartY + rowHeight * 2 + 18, inputWidth);

            this.lblClass9Name = CreateLabel("Klasa 9:", rightCol, classStartY + rowHeight * 2);
            this.txtClass9Name = CreateTextBox(rightCol, classStartY + rowHeight * 2 + 18, inputWidth);

            // === SEKCJA DEVELOPER MODE ===
            var lblDevSection = CreateSectionLabel("Tryb Developera", leftCol, classStartY + rowHeight * 4 + 20);
            this.scrollPanel.Controls.Add(lblDevSection);

            this.chkDeveloperMode = new CheckBox();
            this.chkDeveloperMode.Text = "Włącz tryb developera (wypełnianie losowymi danymi testowymi)";
            this.chkDeveloperMode.Font = new Font("Segoe UI", 10F);
            this.chkDeveloperMode.ForeColor = AppColors.TextWhite;
            this.chkDeveloperMode.Location = new Point(leftCol, classStartY + rowHeight * 4 + 50);
            this.chkDeveloperMode.AutoSize = true;
            this.chkDeveloperMode.CheckedChanged += ChkDeveloperMode_CheckedChanged;

            // Podpowiedź o skrócie klawiszowym
            var lblShortcutHint = new Label();
            lblShortcutHint.Text = "Wskazówka: Możesz włączyć/wyłączyć tryb Developer skrótem Ctrl+Alt+D na ekranie startowym";
            lblShortcutHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblShortcutHint.ForeColor = AppColors.TextHelper;
            lblShortcutHint.Location = new Point(leftCol + 20, classStartY + rowHeight * 4 + 78);
            lblShortcutHint.AutoSize = true;
            this.scrollPanel.Controls.Add(lblShortcutHint);

            // Clear Database Button (widoczny tylko w trybie developera) - prawy górny róg
            this.btnClearDatabase = new Controls.RoundedButton();
            this.btnClearDatabase.Text = "⚠ Wyczyść bazę danych";
            this.btnClearDatabase.Size = new Size(280, 50);
            this.btnClearDatabase.BackColor = AppColors.Error;
            this.btnClearDatabase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnClearDatabase.Visible = false;
            this.btnClearDatabase.Click += BtnClearDatabase_Click;

            // Dodaj wszystko do panelu
            this.scrollPanel.Controls.Add(this.lblTitle);
            this.scrollPanel.Controls.Add(this.lblMaxArchive);
            this.scrollPanel.Controls.Add(this.numMaxArchive);
            this.scrollPanel.Controls.Add(this.lblMaxRaces);
            this.scrollPanel.Controls.Add(this.numMaxRaces);
            this.scrollPanel.Controls.Add(this.lblMaxCrew);
            this.scrollPanel.Controls.Add(this.numMaxCrew);
            this.scrollPanel.Controls.Add(this.lblDatabaseType);
            this.scrollPanel.Controls.Add(this.cmbDatabaseType);
            this.scrollPanel.Controls.Add(this.lblNetworkAddress);
            this.scrollPanel.Controls.Add(this.txtNetworkAddress);
            this.scrollPanel.Controls.Add(this.lblClass1Name);
            this.scrollPanel.Controls.Add(this.txtClass1Name);
            this.scrollPanel.Controls.Add(this.lblClass2Name);
            this.scrollPanel.Controls.Add(this.txtClass2Name);
            this.scrollPanel.Controls.Add(this.lblClass3Name);
            this.scrollPanel.Controls.Add(this.txtClass3Name);
            this.scrollPanel.Controls.Add(this.lblClass4Name);
            this.scrollPanel.Controls.Add(this.txtClass4Name);
            this.scrollPanel.Controls.Add(this.lblClass5Name);
            this.scrollPanel.Controls.Add(this.txtClass5Name);
            this.scrollPanel.Controls.Add(this.lblClass6Name);
            this.scrollPanel.Controls.Add(this.txtClass6Name);
            this.scrollPanel.Controls.Add(this.lblClass7Name);
            this.scrollPanel.Controls.Add(this.txtClass7Name);
            this.scrollPanel.Controls.Add(this.lblClass8Name);
            this.scrollPanel.Controls.Add(this.txtClass8Name);
            this.scrollPanel.Controls.Add(this.lblClass9Name);
            this.scrollPanel.Controls.Add(this.txtClass9Name);
            this.scrollPanel.Controls.Add(this.chkDeveloperMode);
            this.scrollPanel.Controls.Add(this.btnClearDatabase);

            // Przyciski - dokowane na dole
            this.btnCancel = new Controls.RoundedButton();
            this.btnCancel.Text = "← Anuluj";
            this.btnCancel.Size = new Size(200, 50);
            this.btnCancel.BackColor = AppColors.Navigation;
            this.btnCancel.Click += BtnCancel_Click;
            this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.btnInstruction = new Controls.RoundedButton();
            this.btnInstruction.Text = "📖 Instrukcja obsługi";
            this.btnInstruction.Size = new Size(220, 50);
            this.btnInstruction.BackColor = AppColors.Navigation;
            this.btnInstruction.Click += BtnInstruction_Click;
            this.btnInstruction.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.btnCheckUpdates = new Controls.RoundedButton();
            this.btnCheckUpdates.Text = "🔄 Sprawdź aktualizacje";
            this.btnCheckUpdates.Size = new Size(220, 50);
            this.btnCheckUpdates.BackColor = AppColors.Navigation;
            this.btnCheckUpdates.Click += BtnCheckUpdates_Click;
            this.btnCheckUpdates.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.btnCheckUpdates = new Controls.RoundedButton();
            this.btnCheckUpdates.Text = "🔄 Sprawdź aktualizacje";
            this.btnCheckUpdates.Size = new Size(220, 50);
            this.btnCheckUpdates.BackColor = AppColors.Navigation;
            this.btnCheckUpdates.Click += BtnCheckUpdates_Click;
            this.btnCheckUpdates.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.btnSave = new Controls.RoundedButton();
            this.btnSave.Text = "Zapisz";
            this.btnSave.Size = new Size(200, 50);
            this.btnSave.BackColor = AppColors.Positive;
            this.btnSave.Click += BtnSave_Click;
            this.btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // Stopka
            this.lblFooter = new Label();
            this.lblFooter.Text = "Regatta Race Officer v1.0.0\nPowered by Łukasz Bęben\ndarslaska.pl";
            this.lblFooter.Font = new Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = AppColors.TextHelper;
            this.lblFooter.AutoSize = true;
            this.lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            this.lblFooter.Anchor = AnchorStyles.Bottom;

            // SettingsForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = AppColors.Background;
            this.ClientSize = new Size(1024, 768);
            this.MinimumSize = new Size(1000, 700);
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.scrollPanel);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnInstruction);
            this.Controls.Add(this.btnCheckUpdates);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblFooter);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.WindowState = FormWindowState.Maximized;
            this.Name = "SettingsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Regatta Race Officer - Ustawienia";
            this.Load += SettingsForm_Load;
            this.Resize += SettingsForm_Resize;
            
            ((System.ComponentModel.ISupportInitialize)(this.numMaxArchive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRaces)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxCrew)).EndInit();
        }

        private Label CreateLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label.ForeColor = AppColors.TextWhite;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            return label;
        }

        private Label CreateSectionLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label.ForeColor = AppColors.Navigation;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            return label;
        }

        private void SettingsForm_Load(object? sender, EventArgs e)
        {
            PositionControls();
        }

        private void SettingsForm_Resize(object? sender, EventArgs e)
        {
            PositionControls();
        }

        private void PositionControls()
        {
            // Pozycjonowanie przycisków i stopki przy zmianie rozmiaru
            if (btnCancel != null && btnInstruction != null && btnCheckUpdates != null && btnSave != null && lblFooter != null && scrollPanel != null)
            {
                scrollPanel.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 160);
                btnCancel.Location = new Point(20, this.ClientSize.Height - 70);
                btnInstruction.Location = new Point(240, this.ClientSize.Height - 70);
                btnCheckUpdates.Location = new Point(480, this.ClientSize.Height - 70);
                btnSave.Location = new Point(this.ClientSize.Width - 220, this.ClientSize.Height - 70);
                lblFooter.Location = new Point((this.ClientSize.Width - lblFooter.Width) / 2, this.ClientSize.Height - 30);
                
                // Pozycja przycisku Clear Database w prawym górnym rogu scrollPanel
                if (btnClearDatabase != null)
                {
                    btnClearDatabase.Location = new Point(this.ClientSize.Width - 300, 100);
                }
            }
        }

        private TextBox CreateTextBox(int x, int y, int width)
        {
            TextBox textBox = new TextBox();
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, 30);
            textBox.Font = new Font("Segoe UI", 11F);
            textBox.BackColor = Color.FromArgb(40, 40, 40);
            textBox.ForeColor = AppColors.TextWhite;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            return textBox;
        }

        private ComboBox CreateComboBox(int x, int y, int width)
        {
            ComboBox cmb = new ComboBox();
            cmb.Location = new Point(x, y);
            cmb.Size = new Size(width, 30);
            cmb.Font = new Font("Segoe UI", 11F);
            cmb.BackColor = Color.FromArgb(40, 40, 40);
            cmb.ForeColor = AppColors.TextWhite;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            return cmb;
        }

        private NumericUpDown CreateNumericUpDown(int x, int y, int width, int maxValue)
        {
            NumericUpDown num = new NumericUpDown();
            num.Location = new Point(x, y);
            num.Size = new Size(width, 30);
            num.Font = new Font("Segoe UI", 11F);
            num.BackColor = Color.FromArgb(40, 40, 40);
            num.ForeColor = AppColors.TextWhite;
            num.BorderStyle = BorderStyle.FixedSingle;
            num.Minimum = 1;
            num.Maximum = maxValue;
            return num;
        }
    }
}
