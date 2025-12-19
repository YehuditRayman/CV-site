using System;
using System.Collections.Generic;

namespace GitHubService.Models
{
    public class RepositoryDto
    {
        public string? Name { get; set; }
        public List<string> Languages { get; set; } = new();
        public DateTime? LastCommitDate { get; set; }
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
        public string? Url { get; set; }
    }
}
