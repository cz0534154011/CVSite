using CVSite.Service;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly GitHubService _gitHubService;

        public GitHubController(GitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var repositories = await _gitHubService.GetPortfolio();
            return Ok(repositories);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
    [FromQuery] string? repoName,
    [FromQuery] string? language,
    [FromQuery] string? username)
        {
            var repositories = await _gitHubService.SearchRepositories(
                repoName, language, username);

            return Ok(repositories);
        }

    }
}