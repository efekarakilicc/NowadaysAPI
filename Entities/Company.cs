using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Nowadays.API.Entities
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        
        [JsonIgnore]
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}




