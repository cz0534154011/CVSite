using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CVSite.Service.Models
{
    public class RepositorySearchResult
    {
        public string Name { get; set; } = "";
        public string FullName { get; set; } = "";
        public string? Description { get; set; }
        public string? Language { get; set; }
        public int Stars { get; set; }
        public string Url { get; set; } = "";
    }
}