using Microsoft.EntityFrameworkCore;
using RegattaRaceOfficer.Models;

namespace RegattaRaceOfficer.Data
{
    /// <summary>
    /// Kontekst bazy danych SQLite dla aplikacji
    /// </summary>
    public class RegattaDbContext : DbContext
    {
        public DbSet<Regatta> Regattas { get; set; } = null!;
        public DbSet<Crew> Crews { get; set; } = null!;
        public DbSet<Race> Races { get; set; } = null!;
        public DbSet<RaceResult> RaceResults { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "RegattaRaceOfficer",
                "regatta_v2.db"
            );

            // Upewnij się, że katalog istnieje
            string? directory = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Konfiguracja Regatta
            modelBuilder.Entity<Regatta>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd().IsRequired(); // Auto-increment
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.LocationCity).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LocationWater).HasMaxLength(100);
                entity.Property(e => e.Signature).IsRequired().HasMaxLength(50);
                entity.Property(e => e.JuryMembersJson).HasColumnName("JuryMembers");
                entity.Ignore(e => e.JuryMembers); // Nie mapuj property helper
                
                entity.HasMany(e => e.Crews)
                    .WithOne(e => e.Regatta)
                    .HasForeignKey(e => e.RegattaId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasMany(e => e.Races)
                    .WithOne(e => e.Regatta)
                    .HasForeignKey(e => e.RegattaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Konfiguracja Crew
            modelBuilder.Entity<Crew>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd().IsRequired();
                entity.Property(e => e.NumerLodzi).HasMaxLength(20).IsRequired();
                entity.Property(e => e.NazwaLodzi).IsRequired().HasMaxLength(200);
                entity.Property(e => e.TypLodzi).HasMaxLength(30);
                entity.Property(e => e.Klasa).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Sternik).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CzlonkowieZalogi).HasMaxLength(500);
                
                entity.HasMany(e => e.RaceResults)
                    .WithOne(e => e.Crew)
                    .HasForeignKey(e => e.CrewId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Konfiguracja Race
            modelBuilder.Entity<Race>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd().IsRequired();
                entity.Property(e => e.Klasa).IsRequired().HasMaxLength(50);
                
                entity.HasMany(e => e.Results)
                    .WithOne(e => e.Race)
                    .HasForeignKey(e => e.RaceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Konfiguracja RaceResult
            modelBuilder.Entity<RaceResult>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd().IsRequired();
                entity.Property(e => e.Notes).HasMaxLength(300);
            });
        }

        /// <summary>
        /// Inicjalizuje bazę danych (tworzy jeśli nie istnieje)
        /// </summary>
        public void Initialize()
        {
            Database.EnsureCreated();
            
            // Sprawdź czy kolumna OverallPosition istnieje, jeśli nie - dodaj
            try
            {
                using var command = Database.GetDbConnection().CreateCommand();
                command.CommandText = "PRAGMA table_info(Regattas)";
                Database.OpenConnection();
                
                bool hasClass1Discard = false;
                bool hasClass2Discard = false;
                bool hasClass3Discard = false;
                bool hasClass4Discard = false;
                bool hasClass5Discard = false;
                
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string columnName = reader.GetString(1);
                    if (columnName == "Class1HasDiscard") hasClass1Discard = true;
                    if (columnName == "Class2HasDiscard") hasClass2Discard = true;
                    if (columnName == "Class3HasDiscard") hasClass3Discard = true;
                    if (columnName == "Class4HasDiscard") hasClass4Discard = true;
                    if (columnName == "Class5HasDiscard") hasClass5Discard = true;
                }
                reader.Close();
                
                // Dodaj kolumny odrzutki jeśli nie istnieją
                if (!hasClass1Discard)
                {
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE Regattas ADD COLUMN Class1HasDiscard INTEGER NOT NULL DEFAULT 0";
                    alterCommand.ExecuteNonQuery();
                }
                if (!hasClass2Discard)
                {
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE Regattas ADD COLUMN Class2HasDiscard INTEGER NOT NULL DEFAULT 0";
                    alterCommand.ExecuteNonQuery();
                }
                if (!hasClass3Discard)
                {
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE Regattas ADD COLUMN Class3HasDiscard INTEGER NOT NULL DEFAULT 0";
                    alterCommand.ExecuteNonQuery();
                }
                if (!hasClass4Discard)
                {
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE Regattas ADD COLUMN Class4HasDiscard INTEGER NOT NULL DEFAULT 0";
                    alterCommand.ExecuteNonQuery();
                }
                if (!hasClass5Discard)
                {
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE Regattas ADD COLUMN Class5HasDiscard INTEGER NOT NULL DEFAULT 0";
                    alterCommand.ExecuteNonQuery();
                }
                
                // Sprawdź kolumny w RaceResults
                command.CommandText = "PRAGMA table_info(RaceResults)";
                
                bool hasOverallPosition = false;
                bool hasFinishTime = false;
                bool hasPenaltyPoints = false;
                
                using var reader2 = command.ExecuteReader();
                while (reader2.Read())
                {
                    string columnName = reader2.GetString(1);
                    if (columnName == "OverallPosition")
                    {
                        hasOverallPosition = true;
                    }
                    if (columnName == "FinishTime")
                    {
                        hasFinishTime = true;
                    }
                    if (columnName == "PenaltyPoints")
                    {
                        hasPenaltyPoints = true;
                    }
                }
                reader2.Close();
                
                if (!hasOverallPosition)
                {
                    // Dodaj kolumnę OverallPosition z wartością domyślną 0
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE RaceResults ADD COLUMN OverallPosition INTEGER NOT NULL DEFAULT 0";
                    alterCommand.ExecuteNonQuery();
                }
                
                if (!hasFinishTime)
                {
                    // Dodaj kolumnę FinishTime (TimeSpan zapisywany jako BIGINT - ticks)
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE RaceResults ADD COLUMN FinishTime INTEGER";
                    alterCommand.ExecuteNonQuery();
                }
                
                if (!hasPenaltyPoints)
                {
                    // Dodaj kolumnę PenaltyPoints
                    var alterCommand = Database.GetDbConnection().CreateCommand();
                    alterCommand.CommandText = "ALTER TABLE RaceResults ADD COLUMN PenaltyPoints INTEGER NOT NULL DEFAULT 0";
                    alterCommand.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Loguj błąd ale nie przerywaj działania aplikacji
                System.Diagnostics.Debug.WriteLine($"Błąd podczas aktualizacji schematu bazy: {ex.Message}");
            }
            finally
            {
                Database.CloseConnection();
            }
        }
    }
}
