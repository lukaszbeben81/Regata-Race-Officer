using RegattaRaceOfficer.Models;

namespace RegattaRaceOfficer.Services
{
    /// <summary>
    /// Pomocnik do generowania danych testowych w trybie developera
    /// </summary>
    public static class DeveloperDataHelper
    {
        private static readonly Random random = new Random();
        
        private static readonly string[] FirstNames = {
            "Łukasz", "Michał", "Rafał", "Zbyszek", "Mateusz", "Wiktor",
            "Monika", "Basia", "Ania", "Ewa", "Natalia",
            "Janusz", "Marek", "Zdzisław"
        };
        
        private static readonly string[] LastNames = {
            "Testowy", "Developer", "Kowalski", "Żegarz", "Kapitan", "Marynarz"
        };
        
        private static readonly string[] BoatNames = {
            "Kra", "Błyskawica", "Lisica", "Paprodyta", "Paprosejdon",
            "Zeus", "Posejdon", "Hades", "Apollo", "Atena", "Ares", "Hermes",
            "Hefajstos", "Dionizos", "Demeter", "Hera", "Artemida", "Hestia",
            "Merkury", "Wenus", "Mars", "Jowisz", "Saturn", "Uran", "Neptun", "Pluton"
        };
        
        private static readonly string[] BoatTypes = {
            "Tango", "Tes", "Antila", "Sigma", "Omega", "DZ", "Trener"
        };
        
        public static bool IsEnabled()
        {
            var settings = AppSettings.Load();
            return settings.DeveloperMode;
        }
        
        public static string GetRandomFullName()
        {
            return $"{GetRandomFirstName()} {GetRandomLastName()}";
        }
        
        public static string GetRandomFirstName()
        {
            return FirstNames[random.Next(FirstNames.Length)];
        }
        
        public static string GetRandomLastName()
        {
            return LastNames[random.Next(LastNames.Length)];
        }
        
        public static string GetRandomBoatName()
        {
            return BoatNames[random.Next(BoatNames.Length)];
        }
        
        public static string GetRandomBoatType()
        {
            return BoatTypes[random.Next(BoatTypes.Length)];
        }
    }
}
