using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegattaRaceOfficer.Models
{
    /// <summary>
    /// Model danych regat
    /// </summary>
    public class Regatta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LocationCity { get; set; } = string.Empty;
        public string LocationWater { get; set; } = string.Empty;
        public string JuryMembersJson { get; set; } = string.Empty; // JSON dla listy członków jury
        public string Signature { get; set; } = string.Empty;
        
        // Klasy i załogi
        public int ClassCount { get; set; } = 1;
        public string Class1Name { get; set; } = string.Empty;
        public int Class1CrewCount { get; set; } = 0;
        public int Class1Races { get; set; } = 0;
        public bool Class1HasDiscard { get; set; } = false;
        public string Class2Name { get; set; } = string.Empty;
        public int Class2CrewCount { get; set; } = 0;
        public int Class2Races { get; set; } = 0;
        public bool Class2HasDiscard { get; set; } = false;
        public string Class3Name { get; set; } = string.Empty;
        public int Class3CrewCount { get; set; } = 0;
        public int Class3Races { get; set; } = 0;
        public bool Class3HasDiscard { get; set; } = false;
        public string Class4Name { get; set; } = string.Empty;
        public int Class4CrewCount { get; set; } = 0;
        public int Class4Races { get; set; } = 0;
        public bool Class4HasDiscard { get; set; } = false;
        public string Class5Name { get; set; } = string.Empty;
        public int Class5CrewCount { get; set; } = 0;
        public int Class5Races { get; set; } = 0;
        public bool Class5HasDiscard { get; set; } = false;

        // Relacje
        public virtual ICollection<Crew> Crews { get; set; } = new List<Crew>();
        public virtual ICollection<Race> Races { get; set; } = new List<Race>();

        // Helper property - nie mapowane do bazy
        public List<string> JuryMembers
        {
            get => string.IsNullOrWhiteSpace(JuryMembersJson) 
                ? new List<string>() 
                : System.Text.Json.JsonSerializer.Deserialize<List<string>>(JuryMembersJson) ?? new List<string>();
            set => JuryMembersJson = System.Text.Json.JsonSerializer.Serialize(value);
        }

        public Regatta()
        {
            DateFrom = DateTime.Now;
            DateTo = DateTime.Now;
        }

        /// <summary>
        /// Generuje sygnaturę regat w formacie: YYMMDD + 2 litery z nazwy + HHMM + litera miasta + litera akwenu
        /// Przykład: 2511111RN1430TP (Regaty Niepodległościowe 11.11.2025 14:30 Tychy Paprocany)
        /// </summary>
        public string GenerateSignature(DateTime currentTime)
        {
            // YYMMDD - data rozpoczęcia
            string dateCode = DateFrom.ToString("yyMMdd");
            
            // 2 litery z nazwy regat
            string nameCode = GetNameCode(Name);
            
            // HHMM - aktualna godzina i minuta (4 cyfry)
            string timeCode = currentTime.ToString("HHmm");
            
            // Pierwsza litera miasta
            string cityCode = !string.IsNullOrWhiteSpace(LocationCity) && LocationCity.Length > 0
                ? LocationCity[0].ToString().ToUpper()
                : "X";
            
            // Pierwsza litera akwenu
            string waterCode = !string.IsNullOrWhiteSpace(LocationWater) && LocationWater.Length > 0
                ? LocationWater[0].ToString().ToUpper()
                : "X";
            
            Signature = $"{dateCode}{nameCode}{timeCode}{cityCode}{waterCode}";
            return Signature;
        }

        private string GetNameCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "XX";
            
            // Usuń znaki diakrytyczne i pozostaw tylko litery i spacje
            string cleanName = RemoveDiacritics(name);
            string[] words = cleanName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (words.Length == 0)
                return "XX";
            
            if (words.Length == 1)
            {
                // Jedno słowo - 2 razy ta sama pierwsza litera
                char firstLetter = words[0][0];
                return $"{firstLetter}{firstLetter}".ToUpper();
            }
            else
            {
                // Dwa lub więcej słów - pierwsza litera z pierwszych 2 słów
                char firstLetter = words[0][0];
                char secondLetter = words[1][0];
                return $"{firstLetter}{secondLetter}".ToUpper();
            }
        }

        private string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(System.Text.NormalizationForm.FormD);
            var stringBuilder = new System.Text.StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }

        /// <summary>
        /// Zwraca czy dana klasa ma włączoną odrzutkę
        /// </summary>
        public bool HasDiscardForClass(string className)
        {
            if (className == Class1Name) return Class1HasDiscard;
            if (className == Class2Name) return Class2HasDiscard;
            if (className == Class3Name) return Class3HasDiscard;
            if (className == Class4Name) return Class4HasDiscard;
            if (className == Class5Name) return Class5HasDiscard;
            return false;
        }
    }
}
