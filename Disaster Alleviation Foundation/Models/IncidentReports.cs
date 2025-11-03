using System;
using System.ComponentModel.DataAnnotations;
using Disaster_Alleviation_Foundation.Models;

namespace Disaster_Alleviation_Foundation.Models
{
    public class IncidentReport
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string DisasterType { get; set; } 

        [Required]
        public string Location { get; set; }

        public DateTime DateReported { get; set; } = DateTime.UtcNow;

        [Required]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        public int Severity { get; set; } 

        public string ReportedByUserId { get; set; }
        public ApplicationUser ReportedBy { get; set; }

        public bool Resolved { get; set; } = false;
    }
}
