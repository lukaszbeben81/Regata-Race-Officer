using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegattaRaceOfficer.Models
{
    /// <summary>
    /// Model biegu (pojedynczy wyścig)
    /// </summary>
    public class Race
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int RegattaId { get; set; }
        public int RaceNumber { get; set; } // Numer biegu (1, 2, 3...)
        public string Klasa { get; set; } = string.Empty; // Klasa dla tego biegu
        public DateTime RaceDate { get; set; } // Data i czas biegu
        public RaceStatus Status { get; set; } = RaceStatus.NotStarted;
        public DateTime? StartTime { get; set; } // Czas startu
        public DateTime? EndTime { get; set; } // Czas zakończenia
        
        // Relacje
        public virtual Regatta? Regatta { get; set; }
        public virtual ICollection<RaceResult> Results { get; set; } = new List<RaceResult>();
    }

    public enum RaceStatus
    {
        NotStarted,   // Nie rozpoczęty
        InProgress,   // W trakcie
        Completed,    // Zakończony
        Cancelled     // Anulowany
    }
}
