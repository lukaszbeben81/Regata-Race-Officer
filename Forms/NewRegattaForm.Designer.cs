namespace RegattaRaceOfficer.Forms
{
    partial class NewRegattaForm
    {
        private System.ComponentModel.IContainer components = null;
        private Controls.TopBar topBar = null!;
        private Panel scrollPanel = null!;
        private Label lblTitle = null!;
        
        // Podstawowe pola
        private Label lblDateFrom = null!;
        private DateTimePicker dtpDateFrom = null!;
        private Label lblDateTo = null!;
        private DateTimePicker dtpDateTo = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblCity = null!;
        private TextBox txtCity = null!;
        private Label lblWater = null!;
        private TextBox txtWater = null!;
        private Label lblJury = null!;
        private TextBox txtJury = null!;
        private Label lblJuryHelper = null!;
        private Label lblSignature = null!;
        private TextBox txtSignature = null!;
        private Label lblSignatureHelper = null!;
        
        // Ilość klas
        private Label lblClassCount = null!;
        private ComboBox cmbClassCount = null!;
        
        // Klasy 1-5
        private Label lblClass1 = null!;
        private ComboBox cmbClass1 = null!;
        private Label lblClass1Crew = null!;
        private NumericUpDown numClass1Crew = null!;
        private Label lblClass1Races = null!;
        private NumericUpDown numClass1Races = null!;
        private CheckBox chkClass1Discard = null!;
        
        private Label lblClass2 = null!;
        private ComboBox cmbClass2 = null!;
        private Label lblClass2Crew = null!;
        private NumericUpDown numClass2Crew = null!;
        private Label lblClass2Races = null!;
        private NumericUpDown numClass2Races = null!;
        private CheckBox chkClass2Discard = null!;
        
        private Label lblClass3 = null!;
        private ComboBox cmbClass3 = null!;
        private Label lblClass3Crew = null!;
        private NumericUpDown numClass3Crew = null!;
        private Label lblClass3Races = null!;
        private NumericUpDown numClass3Races = null!;
        private CheckBox chkClass3Discard = null!;
        
        private Label lblClass4 = null!;
        private ComboBox cmbClass4 = null!;
        private Label lblClass4Crew = null!;
        private NumericUpDown numClass4Crew = null!;
        private Label lblClass4Races = null!;
        private NumericUpDown numClass4Races = null!;
        private CheckBox chkClass4Discard = null!;
        
        private Label lblClass5 = null!;
        private ComboBox cmbClass5 = null!;
        private Label lblClass5Crew = null!;
        private NumericUpDown numClass5Crew = null!;
        private Label lblClass5Races = null!;
        private NumericUpDown numClass5Races = null!;
        private CheckBox chkClass5Discard = null!;
        
        private Controls.RoundedButton btnBack = null!;
        private Controls.RoundedButton btnNext = null!;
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

            // Scrollable Panel
            this.scrollPanel = new Panel();
            this.scrollPanel.Location = new Point(0, 80);
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.BackColor = AppColors.Background;
            this.scrollPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Tytuł
            this.lblTitle = new Label();
            this.lblTitle.Text = "Nowe Regaty";
            this.lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTitle.ForeColor = AppColors.TextWhite;
            this.lblTitle.Location = new Point(20, 10);
            this.lblTitle.AutoSize = true;

            int leftCol = 20;
            int rightCol = 520;
            int inputWidth = 400;
            int rowHeight = 70;
            int startY = 70;

            // Regaty od
            this.lblDateFrom = CreateLabel("Regaty od:", leftCol, startY);
            this.dtpDateFrom = CreateDatePicker(leftCol, startY + 25, inputWidth);
            this.dtpDateFrom.ValueChanged += OnFormFieldChanged;

            // Regaty do
            this.lblDateTo = CreateLabel("Regaty do:", rightCol, startY);
            this.dtpDateTo = CreateDatePicker(rightCol, startY + 25, inputWidth);
            this.dtpDateTo.ValueChanged += OnFormFieldChanged;

            // Nazwa Regat
            this.lblName = CreateLabel("Nazwa Regat:", leftCol, startY + rowHeight);
            this.txtName = CreateTextBox(leftCol, startY + rowHeight + 25, 900);
            this.txtName.TextChanged += OnFormFieldChanged;

            // Miejsce - miasto
            this.lblCity = CreateLabel("Miejsce Regat - miasto:", leftCol, startY + rowHeight * 2);
            this.txtCity = CreateTextBox(leftCol, startY + rowHeight * 2 + 25, inputWidth);
            this.txtCity.TextChanged += OnFormFieldChanged;

            // Miejsce - akwen
            this.lblWater = CreateLabel("Miejsce Regat - akwen:", rightCol, startY + rowHeight * 2);
            this.txtWater = CreateTextBox(rightCol, startY + rowHeight * 2 + 25, inputWidth);
            this.txtWater.TextChanged += OnFormFieldChanged;

            // Komisja sędziowska
            this.lblJury = CreateLabel("Komisja Sędziowska:", leftCol, startY + rowHeight * 3);
            this.txtJury = CreateTextBox(leftCol, startY + rowHeight * 3 + 25, 900);
            this.txtJury.Height = 60;
            this.txtJury.Multiline = true;
            
            this.lblJuryHelper = new Label();
            this.lblJuryHelper.Text = "Wpisz imiona i nazwiska, oddzielając przecinkami";
            this.lblJuryHelper.Font = new Font("Segoe UI", 9F);
            this.lblJuryHelper.ForeColor = AppColors.TextHelper;
            this.lblJuryHelper.Location = new Point(leftCol, startY + rowHeight * 3 + 90);
            this.lblJuryHelper.AutoSize = true;

            // Sygnatura
            this.lblSignature = CreateLabel("Sygnatura Regat:", leftCol, startY + rowHeight * 4 + 60);
            this.txtSignature = CreateTextBox(leftCol, startY + rowHeight * 4 + 85, inputWidth);
            this.txtSignature.ReadOnly = true;
            this.txtSignature.BackColor = Color.FromArgb(40, 40, 40);
            
            this.lblSignatureHelper = new Label();
            this.lblSignatureHelper.Text = "Pole generowane automatycznie";
            this.lblSignatureHelper.Font = new Font("Segoe UI", 9F);
            this.lblSignatureHelper.ForeColor = AppColors.TextHelper;
            this.lblSignatureHelper.Location = new Point(leftCol, startY + rowHeight * 4 + 120);
            this.lblSignatureHelper.AutoSize = true;

            // Ilość klas w regatach
            this.lblClassCount = CreateLabel("Ilość klas w regatach:", rightCol, startY + rowHeight * 4 + 60);
            this.cmbClassCount = CreateComboBox(rightCol, startY + rowHeight * 4 + 85, 150);
            for (int i = 1; i <= 5; i++)
            {
                this.cmbClassCount.Items.Add(i);
            }
            this.cmbClassCount.SelectedIndex = 0;
            this.cmbClassCount.SelectedIndexChanged += CmbClassCount_SelectedIndexChanged;

            int classStartY = startY + rowHeight * 5 + 100;

            // Klasa 1
            this.lblClass1 = CreateLabel("Nazwa klasy 1:", leftCol, classStartY);
            this.cmbClass1 = CreateComboBox(leftCol, classStartY + 25, 300);
            PopulateClassComboBox(this.cmbClass1);
            this.cmbClass1.TextChanged += OnFormFieldChanged;

            this.lblClass1Crew = CreateLabel("Załóg:", leftCol + 320, classStartY);
            this.numClass1Crew = CreateNumericUpDown(leftCol + 320, classStartY + 25, 80, 30);
            
            this.lblClass1Races = CreateLabel("Biegów:", leftCol + 420, classStartY);
            this.numClass1Races = CreateNumericUpDown(leftCol + 420, classStartY + 25, 80, 20);
            
            this.chkClass1Discard = CreateDiscardCheckBox(leftCol + 520, classStartY + 25);
            this.scrollPanel.Controls.Add(this.chkClass1Discard);

            // Klasa 2
            this.lblClass2 = CreateLabel("Nazwa klasy 2:", leftCol, classStartY + rowHeight);
            this.cmbClass2 = CreateComboBox(leftCol, classStartY + rowHeight + 25, 300);
            PopulateClassComboBox(this.cmbClass2);
            this.cmbClass2.TextChanged += OnFormFieldChanged;

            this.lblClass2Crew = CreateLabel("Załóg:", leftCol + 320, classStartY + rowHeight);
            this.numClass2Crew = CreateNumericUpDown(leftCol + 320, classStartY + rowHeight + 25, 80, 30);
            
            this.lblClass2Races = CreateLabel("Biegów:", leftCol + 420, classStartY + rowHeight);
            this.numClass2Races = CreateNumericUpDown(leftCol + 420, classStartY + rowHeight + 25, 80, 20);
            
            this.chkClass2Discard = CreateDiscardCheckBox(leftCol + 520, classStartY + rowHeight + 25);
            this.scrollPanel.Controls.Add(this.chkClass2Discard);

            // Klasa 3
            this.lblClass3 = CreateLabel("Nazwa klasy 3:", leftCol, classStartY + rowHeight * 2);
            this.cmbClass3 = CreateComboBox(leftCol, classStartY + rowHeight * 2 + 25, 300);
            PopulateClassComboBox(this.cmbClass3);
            this.cmbClass3.TextChanged += OnFormFieldChanged;

            this.lblClass3Crew = CreateLabel("Załóg:", leftCol + 320, classStartY + rowHeight * 2);
            this.numClass3Crew = CreateNumericUpDown(leftCol + 320, classStartY + rowHeight * 2 + 25, 80, 30);
            
            this.lblClass3Races = CreateLabel("Biegów:", leftCol + 420, classStartY + rowHeight * 2);
            this.numClass3Races = CreateNumericUpDown(leftCol + 420, classStartY + rowHeight * 2 + 25, 80, 20);
            
            this.chkClass3Discard = CreateDiscardCheckBox(leftCol + 520, classStartY + rowHeight * 2 + 25);
            this.scrollPanel.Controls.Add(this.chkClass3Discard);

            // Klasa 4
            this.lblClass4 = CreateLabel("Nazwa klasy 4:", leftCol, classStartY + rowHeight * 3);
            this.cmbClass4 = CreateComboBox(leftCol, classStartY + rowHeight * 3 + 25, 300);
            PopulateClassComboBox(this.cmbClass4);
            this.cmbClass4.TextChanged += OnFormFieldChanged;

            this.lblClass4Crew = CreateLabel("Załóg:", leftCol + 320, classStartY + rowHeight * 3);
            this.numClass4Crew = CreateNumericUpDown(leftCol + 320, classStartY + rowHeight * 3 + 25, 80, 30);
            
            this.lblClass4Races = CreateLabel("Biegów:", leftCol + 420, classStartY + rowHeight * 3);
            this.numClass4Races = CreateNumericUpDown(leftCol + 420, classStartY + rowHeight * 3 + 25, 80, 20);
            
            this.chkClass4Discard = CreateDiscardCheckBox(leftCol + 520, classStartY + rowHeight * 3 + 25);
            this.scrollPanel.Controls.Add(this.chkClass4Discard);

            // Klasa 5
            this.lblClass5 = CreateLabel("Nazwa klasy 5:", leftCol, classStartY + rowHeight * 4);
            this.cmbClass5 = CreateComboBox(leftCol, classStartY + rowHeight * 4 + 25, 300);
            PopulateClassComboBox(this.cmbClass5);
            this.cmbClass5.TextChanged += OnFormFieldChanged;

            this.lblClass5Crew = CreateLabel("Załóg:", leftCol + 320, classStartY + rowHeight * 4);
            this.numClass5Crew = CreateNumericUpDown(leftCol + 320, classStartY + rowHeight * 4 + 25, 80, 30);
            
            this.lblClass5Races = CreateLabel("Biegów:", leftCol + 420, classStartY + rowHeight * 4);
            this.numClass5Races = CreateNumericUpDown(leftCol + 420, classStartY + rowHeight * 4 + 25, 80, 20);
            
            this.chkClass5Discard = CreateDiscardCheckBox(leftCol + 520, classStartY + rowHeight * 4 + 25);
            this.scrollPanel.Controls.Add(this.chkClass5Discard);

            // Dodaj wszystko do panelu przewijanego
            this.scrollPanel.Controls.Add(this.lblTitle);
            this.scrollPanel.Controls.Add(this.lblDateFrom);
            this.scrollPanel.Controls.Add(this.dtpDateFrom);
            this.scrollPanel.Controls.Add(this.lblDateTo);
            this.scrollPanel.Controls.Add(this.dtpDateTo);
            this.scrollPanel.Controls.Add(this.lblName);
            this.scrollPanel.Controls.Add(this.txtName);
            this.scrollPanel.Controls.Add(this.lblCity);
            this.scrollPanel.Controls.Add(this.txtCity);
            this.scrollPanel.Controls.Add(this.lblWater);
            this.scrollPanel.Controls.Add(this.txtWater);
            this.scrollPanel.Controls.Add(this.lblJury);
            this.scrollPanel.Controls.Add(this.txtJury);
            this.scrollPanel.Controls.Add(this.lblJuryHelper);
            this.scrollPanel.Controls.Add(this.lblSignature);
            this.scrollPanel.Controls.Add(this.txtSignature);
            this.scrollPanel.Controls.Add(this.lblSignatureHelper);
            this.scrollPanel.Controls.Add(this.lblClassCount);
            this.scrollPanel.Controls.Add(this.cmbClassCount);
            this.scrollPanel.Controls.Add(this.lblClass1);
            this.scrollPanel.Controls.Add(this.cmbClass1);
            this.scrollPanel.Controls.Add(this.lblClass1Crew);
            this.scrollPanel.Controls.Add(this.numClass1Crew);
            this.scrollPanel.Controls.Add(this.lblClass1Races);
            this.scrollPanel.Controls.Add(this.numClass1Races);
            this.scrollPanel.Controls.Add(this.lblClass2);
            this.scrollPanel.Controls.Add(this.cmbClass2);
            this.scrollPanel.Controls.Add(this.lblClass2Crew);
            this.scrollPanel.Controls.Add(this.numClass2Crew);
            this.scrollPanel.Controls.Add(this.lblClass2Races);
            this.scrollPanel.Controls.Add(this.numClass2Races);
            this.scrollPanel.Controls.Add(this.lblClass3);
            this.scrollPanel.Controls.Add(this.cmbClass3);
            this.scrollPanel.Controls.Add(this.lblClass3Crew);
            this.scrollPanel.Controls.Add(this.numClass3Crew);
            this.scrollPanel.Controls.Add(this.lblClass3Races);
            this.scrollPanel.Controls.Add(this.numClass3Races);
            this.scrollPanel.Controls.Add(this.lblClass4);
            this.scrollPanel.Controls.Add(this.cmbClass4);
            this.scrollPanel.Controls.Add(this.lblClass4Crew);
            this.scrollPanel.Controls.Add(this.numClass4Crew);
            this.scrollPanel.Controls.Add(this.lblClass4Races);
            this.scrollPanel.Controls.Add(this.numClass4Races);
            this.scrollPanel.Controls.Add(this.lblClass5);
            this.scrollPanel.Controls.Add(this.cmbClass5);
            this.scrollPanel.Controls.Add(this.lblClass5Crew);
            this.scrollPanel.Controls.Add(this.numClass5Crew);
            this.scrollPanel.Controls.Add(this.lblClass5Races);
            this.scrollPanel.Controls.Add(this.numClass5Races);

            // Przyciski nawigacji
            this.btnBack = new Controls.RoundedButton();
            this.btnBack.Text = "← Wstecz";
            this.btnBack.Size = new Size(200, 60);
            this.btnBack.BackColor = AppColors.Navigation;
            this.btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnBack.Click += BtnBack_Click;

            this.btnNext = new Controls.RoundedButton();
            this.btnNext.Text = "Dalej →";
            this.btnNext.Size = new Size(200, 60);
            this.btnNext.BackColor = AppColors.Positive;
            this.btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnNext.Click += BtnNext_Click;

            // Stopka
            this.lblFooter = new Label();
            this.lblFooter.Text = "Regatta Race Officer by Łukasz Beben ©";
            this.lblFooter.Font = new Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = AppColors.TextHelper;
            this.lblFooter.AutoSize = true;

            // NewRegattaForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = AppColors.Background;
            this.ClientSize = new Size(1024, 700);
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.scrollPanel);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lblFooter);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 700);
            this.WindowState = FormWindowState.Maximized;
            this.Name = "NewRegattaForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Regatta Race Officer - Nowe Regaty";
            this.Load += NewRegattaForm_Load;
            this.Resize += NewRegattaForm_Resize;
            
            ((System.ComponentModel.ISupportInitialize)(this.numClass1Crew)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass1Races)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass2Crew)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass2Races)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass3Crew)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass3Races)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass4Crew)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass4Races)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass5Crew)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClass5Races)).EndInit();

            UpdateClassFieldsVisibility();
        }

        private Label CreateLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label.ForeColor = AppColors.TextWhite;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            return label;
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

        private DateTimePicker CreateDatePicker(int x, int y, int width)
        {
            DateTimePicker dtp = new DateTimePicker();
            dtp.Location = new Point(x, y);
            dtp.Size = new Size(width, 30);
            dtp.Format = DateTimePickerFormat.Short;
            dtp.Font = new Font("Segoe UI", 11F);
            return dtp;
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
            cmb.DropDownStyle = ComboBoxStyle.DropDown;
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
            num.Minimum = 0;
            num.Maximum = maxValue;
            return num;
        }

        private void PopulateClassComboBox(ComboBox cmb)
        {
            var settings = Models.AppSettings.Load();
            var classes = settings.GetClassNames();
            
            cmb.Items.Clear();
            foreach (var className in classes)
            {
                cmb.Items.Add(className);
            }
        }

        private CheckBox CreateDiscardCheckBox(int x, int y)
        {
            CheckBox chk = new CheckBox();
            chk.Location = new Point(x, y);
            chk.Size = new Size(150, 30);
            chk.Text = "Odrzutka";
            chk.Font = new Font("Segoe UI", 10F);
            chk.ForeColor = AppColors.TextWhite;
            chk.Checked = false;
            
            // Tooltip z wyjaśnieniem
            var tooltip = new ToolTip();
            tooltip.SetToolTip(chk, "Po wybraniu tej opcji najgorszy bieg zostanie odrzucony\ni nie będzie liczony do wyniku końcowego.");
            
            return chk;
        }
    }
}
