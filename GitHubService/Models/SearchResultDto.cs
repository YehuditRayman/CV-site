using System.Collections.Generic;

namespace GitHubService.Models
{
    public class SearchResultDto
    {
        public int TotalCount { get; set; }
        public List<RepositoryDto> Items { get; set; } = new();
    }
}
