using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Nowadays.API.Entities
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        
        [JsonIgnore]
        public Company Company { get; set; } = null!;
        
        [JsonIgnore]
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        
        [JsonIgnore]
        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}




