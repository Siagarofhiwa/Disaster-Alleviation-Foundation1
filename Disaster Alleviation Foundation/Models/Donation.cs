using System;
using System.ComponentModel.DataAnnotations;
using Disaster_Alleviation_Foundation.Models;

namespace Disaster_Alleviation_Foundation.Models
{
    public class Donation
    {
        public int Id { get; set; }

        [Required]
        public string ItemName { get; set; }

        public string Description { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public string DonorUserId { get; set; }
        [Required]
        public string DonorName { get; set; }

        public DateTime DonatedOn { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Pending"; 
    }
}

