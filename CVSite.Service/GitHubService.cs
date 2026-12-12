using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit;
using CVSite.Service.Models;

namespace CVSite.Service
{
    public class GitHubService
    {
        private readonly GitHubOptions _options;
        private readonly GitHubClient _client;
        private readonly IMemoryCache _cache;

        private const string CacheKey = "GitHubPortfolio";

        public GitHubService(
            IOptions<GitHubOptions> options,
            IMemoryCache cache)
        {
            _options = options.Value;
            _cache = cache;

            _client = new GitHubClient(
                new ProductHeaderValue("CVSite"));

            _client.Credentials = new Credentials(_options.Token);
        }

        public async Task<IReadOnlyList<RepositoryPortfolio>> GetPortfolio()
        {
            // בדיקת הפעולה האחרונה של המשתמש ב-GitHub
            var events = await _client.Activity.Events.GetAllUserPerformed(
                _options.Username,
                new ApiOptions { PageSize = 1 });

            string? latestEventId = events.FirstOrDefault()?.Id;

            // בדיקה אם הנתונים במטמון עדיין מעודכנים
            if (_cache.TryGetValue(
                CacheKey,
                out PortfolioCacheEntry? cached) &&
                cached != null &&
                cached.LatestEventId == latestEventId)
            {
                return cached.Portfolio;
            }

            // שליפת כל המאגרים
            var repositories = await _client.Repository.GetAllForUser(
                _options.Username);

            var portfolio = new List<RepositoryPortfolio>();

            foreach (var repo in repositories)
            {
                var languages = await _client.Repository.GetAllLanguages(
                    _options.Username,
                    repo.Name);

                DateTimeOffset? lastCommit = null;

                try
                {
                    var commits = await _client.Repository.Commit.GetAll(
                        _options.Username,
                        repo.Name,
                        new CommitRequest(),
                        new ApiOptions { PageSize = 1 });

                    if (commits.Count > 0)
                        lastCommit = commits[0].Commit.Author.Date;
                }
                catch (ApiException ex) when (
                    ex.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    // מאגר ללא קומיטים
                }

                var pullRequests = await _client.PullRequest.GetAllForRepository(
                    _options.Username,
                    repo.Name,
                    new PullRequestRequest { State = ItemStateFilter.All });

                portfolio.Add(new RepositoryPortfolio
                {
                    Name = repo.Name,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = lastCommit,
                    Stars = repo.StargazersCount,
                    PullRequests = pullRequests.Count,
                    Website = repo.Homepage
                });
            }

            // שמירת הנתונים ומזהה הפעולה האחרונה
            _cache.Set(
                CacheKey,
                new PortfolioCacheEntry(latestEventId, portfolio));

            return portfolio;
        }

        public async Task<IReadOnlyList<RepositorySearchResult>> SearchRepositories(
    string? repoName,
    string? language,
    string? username)
        {
           // בניית שאילתת החיפוש
var queryParts = new List<string>
{
    "is:public"
};

if (!string.IsNullOrWhiteSpace(repoName))
{
    queryParts.Add($"{repoName} in:name");
}

if (!string.IsNullOrWhiteSpace(language))
{
    queryParts.Add($"language:{language}");
}

if (!string.IsNullOrWhiteSpace(username))
{
    queryParts.Add($"user:{username}");
}

var query = string.Join(" ", queryParts);

            // ביצוע החיפוש ב-GitHub
            var result = await _client.Search.SearchRepo(
                new SearchRepositoriesRequest(query));

            return result.Items.Select(repo => new RepositorySearchResult
            {
                Name = repo.Name,
                FullName = repo.FullName,
                Language = repo.Language,
                Stars = repo.StargazersCount,
                Url = repo.HtmlUrl
            }).ToList();
        }
        private record PortfolioCacheEntry(
          string? LatestEventId,
          IReadOnlyList<RepositoryPortfolio> Portfolio);
    }
}