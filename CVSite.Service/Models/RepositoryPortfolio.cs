using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVSite.Service.Models
{
    public class RepositoryPortfolio
    {
        public string Name { get; set; } = "";
        public List<string> Languages { get; set; } = new();
        public DateTimeOffset? LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }
        public string? Website { get; set; }
    }
}
