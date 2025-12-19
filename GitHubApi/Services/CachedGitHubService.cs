using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit;
using GitHubService.Interfaces; // וודאי שזה תואם ל-Namespace בפרויקט ה-Service
using GitHubService.Models;     // וודאי שזה תואם ל-Namespace בפרויקט ה-Service

namespace GitHubApi.Services
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _inner; // השירות המקורי שמביא נתונים מ-GitHub
        private readonly IMemoryCache _cache;
        private readonly GitHubClient _gitHubClient;
        private readonly GitHubSettings _settings;

        private const string PortfolioKey = "PortfolioData";
        private const string LastUpdateKey = "LastCacheUpdateTimestamp";

        public CachedGitHubService(IGitHubService inner, IMemoryCache cache, IOptions<GitHubSettings> settings)
        {
            _inner = inner;
            _cache = cache;
            _settings = settings.Value;

            // יצירת קליינט קל לבדיקת ה-Activity בלבד
            _gitHubClient = new GitHubClient(new ProductHeaderValue("PortfolioAppCheck"))
            {
                Credentials = new Credentials(_settings.ApiToken)
            };
        }

        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            // 1. נבדוק מתי הייתה הפעילות האחרונה ב-GitHub (בפורמט UTC)
            var events = await _gitHubClient.Activity.Events.GetAllUserPerformed(_settings.Username);
            var lastGitHubActivity = events.FirstOrDefault()?.CreatedAt.UtcDateTime;

            // 2. נבדוק מתי עדכנו את ה-Cache בפעם האחרונה
            _cache.TryGetValue(LastUpdateKey, out DateTime? lastCacheUpdate);

            // 3. תנאי הריענון: 
            // א. אם המידע לא קיים ב-Cache
            // ב. או אם הייתה פעילות ב-GitHub שקרתה אחרי העדכון האחרון שלנו
            bool isCacheEmpty = !_cache.TryGetValue(PortfolioKey, out List<RepositoryDto> portfolio);
            bool hasNewActivity = lastGitHubActivity.HasValue && lastCacheUpdate.HasValue && lastGitHubActivity > lastCacheUpdate;

            if (isCacheEmpty || hasNewActivity)
            {
                // שליפת נתונים חדשים מהשירות המקורי (זה שלוקח זמן)
                portfolio = await _inner.GetPortfolioAsync();

                // שמירה ב-Cache ללא הגבלת זמן (כי אנחנו מרעננים לפי Activity)
                _cache.Set(PortfolioKey, portfolio);

                // שמירת זמן העדכון הנוכחי ב-UTC
                _cache.Set(LastUpdateKey, DateTime.UtcNow);

                Console.WriteLine("Cache Refreshed from GitHub due to new activity.");
            }
            else
            {
                Console.WriteLine("Serving from Cache - No new activity detected.");
            }

            return portfolio!;
        }

        // פונקציית החיפוש - בדרך כלל לא נשמור ב-Cache כי היא משתנה לפי קלט משתמש
        public Task<List<RepositoryDto>> SearchRepositoriesAsync(string? name, string? language, string? user)
        {
            return _inner.SearchRepositoriesAsync(name, language, user);
        }
    }
}