using Microsoft.EntityFrameworkCore;
using RegattaRaceOfficer.Data;
using RegattaRaceOfficer.Models;
using System.Text.Json;

namespace RegattaRaceOfficer.Services
{
    /// <summary>
    /// Serwis do zarządzania danymi regat (offline-first)
    /// </summary>
    public class RegattaService
    {
        private static RegattaService? _instance;
        private readonly RegattaDbContext _context;

        private RegattaService()
        {
            _context = new RegattaDbContext();
            _context.Initialize();
        }

        public static RegattaService Instance
        {
            get
            {
                _instance ??= new RegattaService();
                return _instance;
            }
        }

        #region Regatta Operations

        public async Task<Regatta> CreateRegattaAsync(Regatta regatta)
        {
            // Dodaj nową encję - EF Core automatycznie wygeneruje ID
            _context.Regattas.Add(regatta);
            await _context.SaveChangesAsync();
            return regatta;
        }

        public async Task<Regatta?> GetRegattaAsync(int id)
        {
            return await _context.Regattas
                .Include(r => r.Crews)
                .Include(r => r.Races)
                    .ThenInclude(race => race.Results)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Regatta>> GetAllRegattasAsync()
        {
            return await _context.Regattas
                .OrderByDescending(r => r.DateFrom)
                .ToListAsync();
        }

        public async Task UpdateRegattaAsync(Regatta regatta)
        {
            _context.Regattas.Update(regatta);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRegattaAsync(int id)
        {
            var regatta = await _context.Regattas.FindAsync(id);
            if (regatta != null)
            {
                _context.Regattas.Remove(regatta);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearAllDataAsync()
        {
            // Usuń wszystkie dane z bazy - najpierw zależne, potem główne
            _context.RaceResults.RemoveRange(_context.RaceResults);
            _context.Races.RemoveRange(_context.Races);
            _context.Crews.RemoveRange(_context.Crews);
            _context.Regattas.RemoveRange(_context.Regattas);
            await _context.SaveChangesAsync();
        }

        #endregion

        #region Crew Operations

        public async Task<Crew> AddCrewAsync(Crew crew)
        {
            _context.Crews.Add(crew);
            await _context.SaveChangesAsync();
            return crew;
        }

        public async Task<List<Crew>> GetCrewsByRegattaAsync(int regattaId)
        {
            return await _context.Crews
                .Where(c => c.RegattaId == regattaId)
                .OrderBy(c => c.NumerZgloszenia)
                .ToListAsync();
        }

        public async Task<List<Crew>> GetCrewsByClassAsync(int regattaId, string className)
        {
            return await _context.Crews
                .Where(c => c.RegattaId == regattaId && c.Klasa == className)
                .OrderBy(c => c.NumerZgloszenia)
                .ToListAsync();
        }

        public async Task UpdateCrewAsync(Crew crew)
        {
            _context.Crews.Update(crew);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCrewAsync(int id)
        {
            var crew = await _context.Crews.FindAsync(id);
            if (crew != null)
            {
                _context.Crews.Remove(crew);
                await _context.SaveChangesAsync();
            }
        }

        #endregion

        #region Race Operations

        public async Task<Race> CreateRaceAsync(Race race)
        {
            _context.Races.Add(race);
            await _context.SaveChangesAsync();
            return race;
        }

        public async Task<Race?> GetRaceAsync(int id)
        {
            return await _context.Races
                .Include(r => r.Results)
                    .ThenInclude(rr => rr.Crew)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Race>> GetRacesByRegattaAsync(int regattaId)
        {
            return await _context.Races
                .Where(r => r.RegattaId == regattaId)
                .OrderBy(r => r.RaceNumber)
                .ToListAsync();
        }

        public async Task<int> GetNextRaceNumberAsync(int regattaId, string className)
        {
            var maxNumber = await _context.Races
                .Where(r => r.RegattaId == regattaId && r.Klasa == className)
                .MaxAsync(r => (int?)r.RaceNumber);
            
            return (maxNumber ?? 0) + 1;
        }

        public async Task UpdateRaceAsync(Race race)
        {
            _context.Races.Update(race);
            await _context.SaveChangesAsync();
        }

        #endregion

        #region Race Result Operations

        public async Task<RaceResult> AddRaceResultAsync(RaceResult result)
        {
            // Jeśli załoga jest zdyskwalifikowana, przypisz ostatnie miejsce
            if (result.IsDisqualified)
            {
                var race = await GetRaceAsync(result.RaceId);
                if (race != null)
                {
                    var crewsInRace = await GetCrewsByClassAsync(race.RegattaId, race.Klasa);
                    result.Position = crewsInRace.Count;
                    // Points dla DSQ już ustawione w RaceForm (Position + PenaltyPoints)
                }
            }
            // Dla normalnych wyników: Points już zawiera Position + PenaltyPoints z RaceForm
            // NIE nadpisuj tej wartości!

            _context.RaceResults.Add(result);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task<List<RaceResult>> GetRaceResultsAsync(int raceId)
        {
            return await _context.RaceResults
                .Include(rr => rr.Crew)
                .Where(rr => rr.RaceId == raceId)
                .OrderBy(rr => rr.Position)
                .ToListAsync();
        }

        public async Task UpdateRaceResultAsync(RaceResult result)
        {
            // Points już zawiera Position + PenaltyPoints - nie nadpisuj!
            // Tylko dla DSQ bez kary ustawiamy standardowe punkty
            if (result.IsDisqualified && result.PenaltyPoints == 0)
            {
                result.Points = 999;
            }
            _context.RaceResults.Update(result);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRaceResultAsync(int resultId)
        {
            var result = await _context.RaceResults.FindAsync(resultId);
            if (result != null)
            {
                _context.RaceResults.Remove(result);
                await _context.SaveChangesAsync();
            }
        }

        #endregion

        #region Standings and Statistics

        /// <summary>
        /// Oblicza końcową klasyfikację regat dla danej klasy
        /// </summary>
        public async Task<List<CrewStanding>> GetStandingsAsync(int regattaId, string className)
        {
            var crews = await GetCrewsByClassAsync(regattaId, className);
            var races = await _context.Races
                .Where(r => r.RegattaId == regattaId && r.Klasa == className)
                .Include(r => r.Results)
                .ToListAsync();

            var standings = new List<CrewStanding>();

            foreach (var crew in crews)
            {
                var standing = new CrewStanding
                {
                    Crew = crew,
                    TotalPoints = 0,
                    PositionCounts = new Dictionary<int, int>(),
                    RaceResults = new List<RaceResult>()
                };

                foreach (var race in races)
                {
                    var result = race.Results.FirstOrDefault(r => r.CrewId == crew.Id);
                    if (result != null)
                    {
                        standing.TotalPoints += result.Points;
                        standing.RaceResults.Add(result);
                        
                        // Zlicz pozycje
                        if (!standing.PositionCounts.ContainsKey(result.Position))
                            standing.PositionCounts[result.Position] = 0;
                        standing.PositionCounts[result.Position]++;
                    }
                }

                standings.Add(standing);
            }

            // Sortuj według zasad: punkty, remisy (więcej pierwszych miejsc, itd.), ostatni wyścig
            standings = standings.OrderBy(s => s.TotalPoints)
                .ThenByDescending(s => s.PositionCounts.GetValueOrDefault(1, 0)) // Liczba 1. miejsc
                .ThenByDescending(s => s.PositionCounts.GetValueOrDefault(2, 0)) // Liczba 2. miejsc
                .ThenByDescending(s => s.PositionCounts.GetValueOrDefault(3, 0)) // Liczba 3. miejsc
                .ThenBy(s => s.RaceResults.LastOrDefault()?.Position ?? 999) // Ostatni wyścig
                .ToList();

            // Przypisz końcowe miejsca
            for (int i = 0; i < standings.Count; i++)
            {
                standings[i].FinalPosition = i + 1;
            }

            return standings;
        }

        /// <summary>
        /// Oblicza łączny czas wszystkich biegów dla załogi
        /// </summary>
        public async Task<TimeSpan> GetTotalTimeAsync(int crewId, int regattaId)
        {
            var results = await _context.RaceResults
                .Include(rr => rr.Race)
                .Where(rr => rr.CrewId == crewId && rr.Race!.RegattaId == regattaId && rr.FinishTime.HasValue)
                .ToListAsync();

            return TimeSpan.FromTicks(results.Sum(r => r.FinishTime!.Value.Ticks));
        }

        #endregion

        #region Results Export

        /// <summary>
        /// Generuje pełny eksport wyników regat w formacie JSON
        /// </summary>
        public async Task<string> GenerateResultsJsonAsync(int regattaId)
        {
            var regatta = await GetRegattaAsync(regattaId);
            if (regatta == null)
                throw new Exception($"Regatta z ID {regattaId} nie istnieje.");

            var export = new RegattaResultsExport
            {
                RegattaId = regatta.Id,
                RegattaName = regatta.Name,
                Date = regatta.DateFrom.ToString("yyyy-MM-dd"),
                Location = $"{regatta.LocationCity}, {regatta.LocationWater}",
                OrganizerName = regatta.Signature,
                OrganizerContact = "", // Nie mamy tego pola w modelu
                MaxRaces = Math.Max(
                    Math.Max(regatta.Class1Races, regatta.Class2Races),
                    Math.Max(regatta.Class3Races, Math.Max(regatta.Class4Races, regatta.Class5Races))
                ),
                CompletedRaces = regatta.Races.Count,
                PublishedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
            };

            // Pobierz wszystkie klasy
            var classNames = new List<string>();
            if (!string.IsNullOrEmpty(regatta.Class1Name)) classNames.Add(regatta.Class1Name);
            if (!string.IsNullOrEmpty(regatta.Class2Name)) classNames.Add(regatta.Class2Name);
            if (!string.IsNullOrEmpty(regatta.Class3Name)) classNames.Add(regatta.Class3Name);
            if (!string.IsNullOrEmpty(regatta.Class4Name)) classNames.Add(regatta.Class4Name);
            if (!string.IsNullOrEmpty(regatta.Class5Name)) classNames.Add(regatta.Class5Name);

            foreach (var className in classNames)
            {
                var crewsInClass = regatta.Crews.Where(c => c.Klasa == className).ToList();
                if (!crewsInClass.Any()) continue;

                var classResults = new ClassResults
                {
                    ClassName = className,
                    CrewCount = crewsInClass.Count
                };

                // Oblicz klasyfikację końcową dla tej klasy
                var standings = await GetStandingsAsync(regattaId, className);

                foreach (var standing in standings)
                {
                    var crew = standing.Crew;
                    var crewResult = new CrewResults
                    {
                        RegistrationNumber = crew.NumerZgloszenia,
                        SailNumber = crew.NumerLodzi,
                        BoatName = crew.NazwaLodzi,
                        BoatType = crew.TypLodzi,
                        Helmsman = crew.Sternik,
                        CrewMembers = crew.CzlonkowieZalogi,
                        TotalPoints = standing.TotalPoints,
                        FinalPosition = standing.FinalPosition,
                        Disqualifications = standing.RaceResults.Count(r => r.IsDisqualified),
                        DidNotFinish = standing.RaceResults.Count(r => r.FinishTime == null && !r.IsDisqualified),
                        DidNotStart = 0 // Nie mamy tego pola w modelu
                    };

                    // Dodaj wyniki z każdego biegu
                    foreach (var raceResult in standing.RaceResults.OrderBy(r => r.RaceId))
                    {
                        string status = "OK";
                        if (raceResult.IsDisqualified)
                            status = "DSQ";
                        else if (raceResult.FinishTime == null)
                            status = "DNF";

                        crewResult.Races.Add(new RaceResultExport
                        {
                            RaceNumber = regatta.Races.First(race => race.Id == raceResult.RaceId).RaceNumber,
                            Position = raceResult.Position,
                            Points = raceResult.Points,
                            Status = status,
                            Penalties = raceResult.PenaltyPoints,
                            FinishTime = raceResult.FinishTime?.ToString(@"hh\:mm\:ss")
                        });
                    }

                    classResults.Crews.Add(crewResult);
                }

                export.Classes.Add(classResults);
            }

            // Serializuj do JSON z ładnym formatowaniem
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            return JsonSerializer.Serialize(export, options);
        }

        /// <summary>
        /// Zapisuje wyniki regat do pliku JSON
        /// </summary>
        public async Task<string> SaveResultsToFileAsync(int regattaId, string outputPath)
        {
            var json = await GenerateResultsJsonAsync(regattaId);
            var regatta = await GetRegattaAsync(regattaId);
            
            var fileName = $"regatta_{regattaId}_{regatta!.DateFrom:yyyy-MM-dd}.json";
            var fullPath = Path.Combine(outputPath, fileName);

            await File.WriteAllTextAsync(fullPath, json);
            return fullPath;
        }

        #endregion
    }

    /// <summary>
    /// Pomocnicza klasa do reprezentowania pozycji załogi w klasyfikacji
    /// </summary>
    public class CrewStanding
    {
        public Crew Crew { get; set; } = null!;
        public int TotalPoints { get; set; }
        public int FinalPosition { get; set; }
        public Dictionary<int, int> PositionCounts { get; set; } = new Dictionary<int, int>();
        public List<RaceResult> RaceResults { get; set; } = new List<RaceResult>();
    }
}
