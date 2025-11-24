namespace RegattaRaceOfficer.Controls
{
    /// <summary>
    /// Górny pasek z logo i datą/czasem
    /// </summary>
    public class TopBar : Panel
    {
        private PictureBox logo1 = null!;
        private PictureBox logo2 = null!;
        private Label dateTimeLabel = null!;
        private Label developerModeLabel = null!;
        private System.Windows.Forms.Timer timer = null!;

        public TopBar()
        {
            this.Height = 80;
            this.BackColor = AppColors.Background;
            this.Dock = DockStyle.Top;

            InitializeComponents();
            InitializeTimer();
        }

        private void InitializeComponents()
        {
            // Logo 1 - Logo_kolo.png
            logo1 = new PictureBox
            {
                Location = new Point(20, 10),
                Size = new Size(60, 60),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            // Logo 2 - Logo_RR.png
            logo2 = new PictureBox
            {
                Location = new Point(90, 10),
                Size = new Size(120, 60),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            // Data i czas
            dateTimeLabel = new Label
            {
                AutoSize = false,
                Size = new Size(250, 60),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = AppColors.TextWhite,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            };

            // Developer Mode Label
            developerModeLabel = new Label
            {
                Text = "TRYB DEVELOPER",
                AutoSize = false,
                Size = new Size(220, 40),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.Orange,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Visible = Services.DeveloperDataHelper.IsEnabled()
            };

            this.Controls.Add(logo1);
            this.Controls.Add(logo2);
            this.Controls.Add(dateTimeLabel);
            this.Controls.Add(developerModeLabel);

            // Placeholder dla logo - można dodać rzeczywiste obrazy później
            try
            {
                string resourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");
                string logo1Path = Path.Combine(resourcePath, "logo_kolo.png");
                string logo2Path = Path.Combine(resourcePath, "logo_rr.png");

                if (File.Exists(logo1Path))
                    logo1.Image = Image.FromFile(logo1Path);
                
                if (File.Exists(logo2Path))
                    logo2.Image = Image.FromFile(logo2Path);
            }
            catch { }
        }

        private void InitializeTimer()
        {
            timer = new System.Windows.Forms.Timer
            {
                Interval = 1000 // Aktualizacja co sekundę
            };
            timer.Tick += Timer_Tick;
            timer.Start();
            UpdateDateTime();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateDateTime();
            UpdateDeveloperModeVisibility();
        }

        private void UpdateDateTime()
        {
            dateTimeLabel.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        private void UpdateDeveloperModeVisibility()
        {
            if (developerModeLabel != null)
            {
                developerModeLabel.Visible = Services.DeveloperDataHelper.IsEnabled();
            }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (dateTimeLabel != null)
            {
                dateTimeLabel.Location = new Point(this.Width - 290, 10);
                dateTimeLabel.Size = new Size(210, 60);
            }
            
            // Pozycja Developer Mode Label
            if (developerModeLabel != null)
            {
                developerModeLabel.Location = new Point((this.Width - developerModeLabel.Width) / 2, 20);
            }
            
            // Jeśli istnieje przycisk Info, umieść go za datą
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is RoundedButton btn && btn.Text == "ℹ")
                {
                    btn.Location = new Point(this.Width - 65, 8);
                    break;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer?.Stop();
                timer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
