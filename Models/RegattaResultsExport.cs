using System.Text.Json.Serialization;

namespace RegattaRaceOfficer.Models
{
    /// <summary>
    /// Model danych do eksportu wyników regat w formacie JSON
    /// </summary>
    public class RegattaResultsExport
    {
        [JsonPropertyName("regattaId")]
        public int RegattaId { get; set; }

        [JsonPropertyName("regattaName")]
        public string RegattaName { get; set; } = string.Empty;

        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("organizerName")]
        public string OrganizerName { get; set; } = string.Empty;

        [JsonPropertyName("organizerContact")]
        public string OrganizerContact { get; set; } = string.Empty;

        [JsonPropertyName("maxRaces")]
        public int MaxRaces { get; set; }

        [JsonPropertyName("completedRaces")]
        public int CompletedRaces { get; set; }

        [JsonPropertyName("classes")]
        public List<ClassResults> Classes { get; set; } = new List<ClassResults>();

        [JsonPropertyName("publishedAt")]
        public string PublishedAt { get; set; } = string.Empty;

        [JsonPropertyName("version")]
        public string Version { get; set; } = "1.0";
    }

    public class ClassResults
    {
        [JsonPropertyName("className")]
        public string ClassName { get; set; } = string.Empty;

        [JsonPropertyName("crewCount")]
        public int CrewCount { get; set; }

        [JsonPropertyName("crews")]
        public List<CrewResults> Crews { get; set; } = new List<CrewResults>();
    }

    public class CrewResults
    {
        [JsonPropertyName("registrationNumber")]
        public int RegistrationNumber { get; set; }

        [JsonPropertyName("sailNumber")]
        public string SailNumber { get; set; } = string.Empty;

        [JsonPropertyName("boatName")]
        public string BoatName { get; set; } = string.Empty;

        [JsonPropertyName("boatType")]
        public string BoatType { get; set; } = string.Empty;

        [JsonPropertyName("helmsman")]
        public string Helmsman { get; set; } = string.Empty;

        [JsonPropertyName("crewMembers")]
        public string CrewMembers { get; set; } = string.Empty;

        [JsonPropertyName("races")]
        public List<RaceResultExport> Races { get; set; } = new List<RaceResultExport>();

        [JsonPropertyName("totalPoints")]
        public int TotalPoints { get; set; }

        [JsonPropertyName("finalPosition")]
        public int FinalPosition { get; set; }

        [JsonPropertyName("disqualifications")]
        public int Disqualifications { get; set; }

        [JsonPropertyName("didNotFinish")]
        public int DidNotFinish { get; set; }

        [JsonPropertyName("didNotStart")]
        public int DidNotStart { get; set; }
    }

    public class RaceResultExport
    {
        [JsonPropertyName("raceNumber")]
        public int RaceNumber { get; set; }

        [JsonPropertyName("position")]
        public int Position { get; set; }

        [JsonPropertyName("points")]
        public int Points { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty; // "OK", "DSQ", "DNF", "DNS"

        [JsonPropertyName("penalties")]
        public int Penalties { get; set; }

        [JsonPropertyName("finishTime")]
        public string? FinishTime { get; set; }
    }
}
