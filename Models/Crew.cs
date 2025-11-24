using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RegattaRaceOfficer.Models
{
    /// <summary>
    /// Model danych załogi/łodzi
    /// </summary>
    public class Crew
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int RegattaId { get; set; }
        public int NumerZgloszenia { get; set; } // Nr. Zgłoszenia (1-9999)
        public string NumerLodzi { get; set; } = string.Empty; // Numer łodzi lub numer zgłoszenia (max 20 znaków)
        public string NazwaLodzi { get; set; } = string.Empty; // Nazwa łodzi (obowiązkowe)
        public string? TypLodzi { get; set; } // Typ łodzi (opcjonalne, max 30 znaków)
        public string Klasa { get; set; } = string.Empty; // Klasa
        public string Sternik { get; set; } = string.Empty; // Imię i nazwisko sternika
        public string? CzlonkowieZalogi { get; set; } // Członkowie załogi (oddzieleni przecinkami)
        
        // Relacja
        public virtual Regatta? Regatta { get; set; }
        public virtual ICollection<RaceResult> RaceResults { get; set; } = new List<RaceResult>();
    }
}
