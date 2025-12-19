using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GitHubService.Models;

namespace GitHubService.Interfaces
{
    public interface IGitHubService
    {
        Task<List<RepositoryDto>> GetPortfolioAsync();
        Task<List<RepositoryDto>> SearchRepositoriesAsync(string? name, string? language, string? user);
    }
}
