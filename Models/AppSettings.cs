using System.Text.Json;

namespace RegattaRaceOfficer.Models
{
    /// <summary>
    /// Ustawienia aplikacji
    /// </summary>
    public class AppSettings
    {
        private static AppSettings? _instance;
        
        // Maksymalna ilość regat w archiwum
        public int MaxArchiveRegattaCount { get; set; } = 50;
        public const int MaxArchiveRegattaCountLimit = 100;
        
        // Maksymalna ilość biegów w jednych regatach
        public int MaxRacesPerRegatta { get; set; } = 12;
        public const int MaxRacesPerRegattaLimit = 30;
        
        // Maksymalna ilość zawodników w jednej łódce (wraz ze sternikiem)
        public int MaxCrewMembers { get; set; } = 3;
        public const int MaxCrewMembersLimit = 20;
        
        // Ustawienia bazy danych
        public DatabaseType DatabaseType { get; set; } = DatabaseType.LocalOnly;
        public string NetworkDatabaseAddress { get; set; } = string.Empty;
        
        // Google Drive API
        public string GoogleApiKey { get; set; } = string.Empty;
        public bool IsGoogleApiConnected { get; set; } = false;
        
        // Predefiniowane nazwy klas (do wyboru w formularzach)
        public string ClassName1 { get; set; } = "Open";
        public string ClassName2 { get; set; } = "Kabinowe";
        public string ClassName3 { get; set; } = "Otwarto pokładowe";
        public string ClassName4 { get; set; } = "Omega";
        public string ClassName5 { get; set; } = "Omega Sport";
        public string ClassName6 { get; set; } = string.Empty;
        public string ClassName7 { get; set; } = string.Empty;
        public string ClassName8 { get; set; } = string.Empty;
        public string ClassName9 { get; set; } = string.Empty;
        
        // Tryb developera
        public bool DeveloperMode { get; set; } = false;

        public List<string> GetClassNames()
        {
            var classes = new List<string>
            {
                ClassName1,
                ClassName2,
                ClassName3,
                ClassName4,
                ClassName5,
                ClassName6,
                ClassName7,
                ClassName8,
                ClassName9
            };
            return classes.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
        }

        public static AppSettings Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = LoadFromFile();
                }
                return _instance;
            }
        }

        public static AppSettings Load()
        {
            return Instance;
        }

        private static AppSettings LoadFromFile()
        {
            try
            {
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string configFolder = Path.Combine(appDataPath, "RegattaRaceOfficer");
                string configFile = Path.Combine(configFolder, "settings.json");

                if (File.Exists(configFile))
                {
                    string json = File.ReadAllText(configFile);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                    
                    // ZAWSZE resetuj DeveloperMode do false przy starcie aplikacji
                    settings.DeveloperMode = false;
                    
                    return settings;
                }
            }
            catch
            {
                // W przypadku błędu zwróć domyślne ustawienia
            }
            
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string configFolder = Path.Combine(appDataPath, "RegattaRaceOfficer");
                string configFile = Path.Combine(configFolder, "settings.json");

                // Utwórz folder jeśli nie istnieje
                if (!Directory.Exists(configFolder))
                {
                    Directory.CreateDirectory(configFolder);
                }

                // Zapisz do JSON z wcięciami dla czytelności
                // DeveloperMode NIE jest resetowany przed zapisem - zapisujemy aktualną wartość
                // Ale Load() zawsze zwróci false dla DeveloperMode
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(this, options);
                File.WriteAllText(configFile, json);
            }
            catch
            {
                // Błąd zapisu - zignoruj (może brak uprawnień)
            }
        }
    }

    public enum DatabaseType
    {
        LocalOnly,
        LocalAndNetwork
    }
}
