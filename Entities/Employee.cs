using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Nowadays.API.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string TCKimlikNo { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Project> Projects { get; set; } = new List<Project>();
        
        [JsonIgnore]
        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}






