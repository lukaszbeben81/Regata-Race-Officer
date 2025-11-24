using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegattaRaceOfficer.Models
{
    /// <summary>
    /// Model wyniku załogi w biegu
    /// </summary>
    public class RaceResult
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int RaceId { get; set; }
        public int CrewId { get; set; }
        public int Position { get; set; } // Pozycja w klasie (do punktacji)
        public int OverallPosition { get; set; } // Pozycja ogólna na mecie (statystyki)
        public TimeSpan? FinishTime { get; set; } // Czas od startu do mety
        public bool IsDisqualified { get; set; } = false;
        public bool HasPenalty { get; set; } = false;
        public int PenaltyPoints { get; set; } = 0; // Punkty karne (1-999)
        public string Notes { get; set; } = string.Empty; // Uwagi, kary, dyskwalifikacje (max 300 znaków)
        public int Points { get; set; } // Punkty za bieg (pozycja w klasie + punkty karne)
        
        // Relacje
        public virtual Race? Race { get; set; }
        public virtual Crew? Crew { get; set; }
    }
}
