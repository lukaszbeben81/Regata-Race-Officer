using System.Net.Http;
using System.Text.Json;

namespace RegattaRaceOfficer.Services
{
    /// <summary>
    /// Serwis do sprawdzania aktualizacji aplikacji z GitHub Releases
    /// </summary>
    public class UpdateService
    {
        private static readonly string CurrentVersion = "1.0.0";
        private static readonly string GitHubRepoOwner = "darslaska"; // Twoja nazwa użytkownika GitHub
        private static readonly string GitHubRepoName = "regatta-race-officer"; // Nazwa repo
        private static readonly string GitHubApiUrl = $"https://api.github.com/repos/{GitHubRepoOwner}/{GitHubRepoName}/releases/latest";
        
        private static UpdateService? _instance;
        public static UpdateService Instance => _instance ??= new UpdateService();

        private UpdateService() { }

        /// <summary>
        /// Sprawdza dostępność aktualizacji na GitHub
        /// </summary>
        public async Task<UpdateInfo?> CheckForUpdatesAsync()
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "RegattaRaceOfficer");
                client.Timeout = TimeSpan.FromSeconds(10);

                var response = await client.GetAsync(GitHubApiUrl);
                
                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                var release = JsonSerializer.Deserialize<GitHubRelease>(json);

                if (release == null || string.IsNullOrWhiteSpace(release.tag_name))
                    return null;

                // Usuń prefix "v" z tagu jeśli istnieje
                string latestVersion = release.tag_name.TrimStart('v');
                
                // Porównaj wersje
                bool isNewer = IsNewerVersion(CurrentVersion, latestVersion);

                return new UpdateInfo
                {
                    CurrentVersion = CurrentVersion,
                    LatestVersion = latestVersion,
                    IsUpdateAvailable = isNewer,
                    ReleaseName = release.name ?? $"Wersja {latestVersion}",
                    ReleaseNotes = release.body ?? "Brak informacji o zmianach.",
                    DownloadUrl = release.html_url ?? string.Empty,
                    PublishedAt = release.published_at
                };
            }
            catch (HttpRequestException)
            {
                // Brak połączenia internetowego
                return null;
            }
            catch (TaskCanceledException)
            {
                // Timeout
                return null;
            }
            catch (Exception)
            {
                // Inny błąd
                return null;
            }
        }

        /// <summary>
        /// Porównuje dwie wersje w formacie "X.Y.Z"
        /// </summary>
        private bool IsNewerVersion(string current, string latest)
        {
            try
            {
                var currentParts = current.Split('.').Select(int.Parse).ToArray();
                var latestParts = latest.Split('.').Select(int.Parse).ToArray();

                // Porównaj major.minor.patch
                for (int i = 0; i < Math.Max(currentParts.Length, latestParts.Length); i++)
                {
                    int currentPart = i < currentParts.Length ? currentParts[i] : 0;
                    int latestPart = i < latestParts.Length ? latestParts[i] : 0;

                    if (latestPart > currentPart)
                        return true;
                    if (latestPart < currentPart)
                        return false;
                }

                return false; // Wersje są identyczne
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Zwraca aktualną wersję aplikacji
        /// </summary>
        public string GetCurrentVersion() => CurrentVersion;
    }

    /// <summary>
    /// Informacje o dostępnej aktualizacji
    /// </summary>
    public class UpdateInfo
    {
        public string CurrentVersion { get; set; } = string.Empty;
        public string LatestVersion { get; set; } = string.Empty;
        public bool IsUpdateAvailable { get; set; }
        public string ReleaseName { get; set; } = string.Empty;
        public string ReleaseNotes { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
    }

    /// <summary>
    /// Model odpowiedzi z GitHub API (tylko potrzebne pola)
    /// </summary>
    internal class GitHubRelease
    {
        public string tag_name { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public string body { get; set; } = string.Empty;
        public string html_url { get; set; } = string.Empty;
        public DateTime published_at { get; set; }
    }
}
