using System;
using Disaster_Alleviation_Foundation.Models;

namespace Disaster_Alleviation_Foundation.Models
{
    public class VolunteerAssignment
    {
        public int Id { get; set; }
        public int VolunteerId { get; set; }
        public Volunteer Volunteer { get; set; }

        public int IncidentReportId { get; set; }
        public IncidentReport Incident { get; set; }

        public string TaskDescription { get; set; }
        public DateTime AssignedOn { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedOn { get; set; }
    }
}

