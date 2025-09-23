using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Nowadays.API.Entities
{
    public class Issue
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int ProjectId { get; set; }
        
        [JsonIgnore]
        public Project Project { get; set; } = null!;

        [JsonIgnore]
        public ICollection<Employee> AssignedEmployees { get; set; } = new List<Employee>();
    }
}






