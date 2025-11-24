namespace RegattaRaceOfficer.Forms
{
    partial class StartForm
    {
        private System.ComponentModel.IContainer components = null;
        private Controls.TopBar topBar = null!;
        private PictureBox logoStatek = null!;
        private PictureBox logoFlagi = null!;
        private Controls.RoundedButton btnNewRegatta = null!;
        private Controls.RoundedButton btnArchive = null!;
        private Controls.RoundedButton btnSettings = null!;
        private Controls.RoundedButton btnInfo = null!;
        private Label lblVersion = null!;
        private Label lblAuthor = null!;
        private Label lblWebsite = null!;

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
            
            // Logo Statek (lewy)
            this.logoStatek = new PictureBox();
            this.logoStatek.Location = new Point(50, 190);
            this.logoStatek.Size = new Size(300, 300);
            this.logoStatek.SizeMode = PictureBoxSizeMode.Zoom;
            this.logoStatek.BackColor = Color.Transparent;

            // Logo Flagi (pod statkiem) - zwiększone 4x
            this.logoFlagi = new PictureBox();
            this.logoFlagi.Location = new Point(-400, 480);
            this.logoFlagi.Size = new Size(1200, 400);
            this.logoFlagi.SizeMode = PictureBoxSizeMode.Zoom;
            this.logoFlagi.BackColor = Color.Transparent;

            // Przyciski nawigacyjne (prawa strona)
            int buttonWidth = 400;
            int buttonHeight = 80;
            int buttonX = 500;
            int buttonStartY = 200;
            int buttonSpacing = 100;

            // Przycisk: Nowe Regaty
            this.btnNewRegatta = new Controls.RoundedButton();
            this.btnNewRegatta.Location = new Point(buttonX, buttonStartY);
            this.btnNewRegatta.Size = new Size(buttonWidth, buttonHeight);
            this.btnNewRegatta.Text = "Nowe Regaty";
            this.btnNewRegatta.BackColor = AppColors.Positive;
            this.btnNewRegatta.Click += BtnNewRegatta_Click;

            // Przycisk: Archiwum Regat
            this.btnArchive = new Controls.RoundedButton();
            this.btnArchive.Location = new Point(buttonX, buttonStartY + buttonSpacing);
            this.btnArchive.Size = new Size(buttonWidth, buttonHeight);
            this.btnArchive.Text = "Archiwum Regat";
            this.btnArchive.BackColor = AppColors.Navigation;
            this.btnArchive.Click += BtnArchive_Click;

            // Przycisk: Ustawienia
            this.btnSettings = new Controls.RoundedButton();
            this.btnSettings.Location = new Point(buttonX, buttonStartY + buttonSpacing * 2);
            this.btnSettings.Size = new Size(buttonWidth, buttonHeight);
            this.btnSettings.Text = "Ustawienia Aplikacji";
            this.btnSettings.BackColor = AppColors.Navigation;
            this.btnSettings.Click += BtnSettings_Click;

            // Przycisk: Info (dodany do TopBar, pozycja ustalana dynamicznie)
            this.btnInfo = new Controls.RoundedButton();
            this.btnInfo.Size = new Size(40, 40);
            this.btnInfo.Text = "ℹ";
            this.btnInfo.BackColor = Color.Transparent;
            this.btnInfo.ForeColor = AppColors.Navigation;
            this.btnInfo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnInfo.TextAlign = ContentAlignment.MiddleCenter;
            this.btnInfo.FlatStyle = FlatStyle.Flat;
            this.btnInfo.FlatAppearance.BorderSize = 0;
            this.btnInfo.Click += BtnInfo_Click;
            this.topBar.Controls.Add(this.btnInfo); // Dodaj do TopBar, pozycja ustawiana w OnResize TopBar

            // Stopka - Version (clickable)
            this.lblVersion = new Label();
            this.lblVersion.Text = "Regatta Race Officer v1.0.0";
            this.lblVersion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblVersion.ForeColor = Color.White;
            this.lblVersion.AutoSize = true;
            this.lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            this.lblVersion.BackColor = Color.Transparent;
            this.lblVersion.Cursor = Cursors.Hand;
            this.lblVersion.Click += LblVersion_Click;

            // Stopka - Author
            this.lblAuthor = new Label();
            this.lblAuthor.Text = "Powered by Łukasz Bęben";
            this.lblAuthor.Font = new Font("Segoe UI", 10F);
            this.lblAuthor.ForeColor = Color.White;
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.TextAlign = ContentAlignment.MiddleCenter;
            this.lblAuthor.BackColor = Color.Transparent;

            // Stopka - Website (clickable)
            this.lblWebsite = new Label();
            this.lblWebsite.Text = "darslaska.pl";
            this.lblWebsite.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
            this.lblWebsite.ForeColor = AppColors.Navigation;
            this.lblWebsite.AutoSize = true;
            this.lblWebsite.TextAlign = ContentAlignment.MiddleCenter;
            this.lblWebsite.BackColor = Color.Transparent;
            this.lblWebsite.Cursor = Cursors.Hand;
            this.lblWebsite.Click += LblWebsite_Click;

            // Ładowanie logo (placeholders)
            LoadLogos();

            // StartForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = AppColors.Background;
            this.ClientSize = new Size(1024, 700);
            this.Controls.Add(this.logoStatek);
            this.Controls.Add(this.btnNewRegatta);
            this.Controls.Add(this.btnArchive);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.lblWebsite);
            this.Controls.Add(this.logoFlagi);
            this.Controls.Add(this.topBar);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "StartForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Regatta Race Officer";
            
            ((System.ComponentModel.ISupportInitialize)(this.logoStatek)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoFlagi)).EndInit();
        }

        private void LoadLogos()
        {
            try
            {
                string resourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");
                string statekPath = Path.Combine(resourcePath, "logo_statek.png");
                string flagiPath = Path.Combine(resourcePath, "logo_flagi.png");

                if (File.Exists(statekPath))
                    this.logoStatek.Image = Image.FromFile(statekPath);
                
                if (File.Exists(flagiPath))
                    this.logoFlagi.Image = Image.FromFile(flagiPath);
            }
            catch { }
        }
    }
}
