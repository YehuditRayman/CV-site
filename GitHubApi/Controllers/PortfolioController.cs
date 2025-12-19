using GitHubService.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PortfolioController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public PortfolioController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPortfolio() => Ok(await _gitHubService.GetPortfolioAsync());

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? name, [FromQuery] string? lang, [FromQuery] string? user)
        => Ok(await _gitHubService.SearchRepositoriesAsync(name, lang, user));
}