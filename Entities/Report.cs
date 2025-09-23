using System;

namespace Nowadays.API.Entities
{
    public class Report
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReportType { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
