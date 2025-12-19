namespace GitHubService.Services;

using Octokit;
using Microsoft.Extensions.Options;
using GitHubService.Interfaces;
using GitHubService.Models;
public class GitHubServiceImplementation : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubSettings _settings;

    public GitHubServiceImplementation(IOptions<GitHubSettings> settings)
    {
        _settings = settings.Value;
        _client = new GitHubClient(new ProductHeaderValue("PortfolioApp"))
        {
            Credentials = new Credentials(_settings.ApiToken)
        };
    }

    public async Task<List<RepositoryDto>> GetPortfolioAsync()
    {
        var repos = await _client.Repository.GetAllForUser(_settings.Username);
        var result = new List<RepositoryDto>();

        foreach (var repo in repos)
        {
            var languages = await _client.Repository.GetAllLanguages(repo.Id);
            var commits = await _client.Repository.Commit.GetAll(repo.Id);
            var pulls = await _client.Repository.PullRequest.GetAllForRepository(repo.Id);

            result.Add(new RepositoryDto
            {
                Name = repo.Name,
                Languages = languages.Select(l => l.Name).ToList(),
                LastCommitDate = commits.FirstOrDefault()?.Commit.Author.Date.DateTime,
                Stars = repo.StargazersCount,
                PullRequestsCount = pulls.Count,
                Url = repo.HtmlUrl
            });
        }
        return result;
    }

    public async Task<List<RepositoryDto>> SearchRepositoriesAsync(string? name, string? language, string? user)
    {
        // 1. הגדרת מחרוזת חיפוש בסיסית - Octokit דורש לפחות תו אחד בחיפוש
        // אם לא נשלח שם, נשתמש בחיפוש כללי כדי למנוע קריסה
        var searchTerm = string.IsNullOrWhiteSpace(name) ? "is:public" : name;

        var request = new SearchRepositoriesRequest(searchTerm);

        // 2. הוספת משתמש לסינון רק אם הוא קיים
        if (!string.IsNullOrWhiteSpace(user))
        {
            request.User = user;
        }

        // 3. טיפול בבטחה בשפת הפיתוח (Enum) כדי למנוע שגיאה 500
        if (!string.IsNullOrWhiteSpace(language))
        {
            // ניסיון להמיר את המחרוזת ל-Enum של Octokit ללא רגישות לאותיות גדולות/קטנות
            if (Enum.TryParse<Language>(language, true, out var parsedLanguage))
            {
                request.Language = parsedLanguage;
            }
            // אם ההמרה נכשלה, הקוד פשוט יתעלם מהשפה ולא יקרוס
        }

        try
        {
            // ביצוע החיפוש מול ה-API של GitHub
            var searchResult = await _client.Search.SearchRepo(request);

            return searchResult.Items.Select(r => new RepositoryDto
            {
                Name = r.FullName,
                Url = r.HtmlUrl,
                Stars = r.StargazersCount
            }).ToList();
        }
        catch (Exception ex)
        {
            // במקרה של שגיאה (כמו חריגה ממכסת קריאות), נדפיס אותה ונחזיר רשימה ריקה
            Console.WriteLine($"GitHub Search Error: {ex.Message}");
            return new List<RepositoryDto>();
        }
    }
}