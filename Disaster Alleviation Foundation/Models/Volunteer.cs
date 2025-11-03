using System;
using System.ComponentModel.DataAnnotations;
using Disaster_Alleviation_Foundation.Models;

namespace Disaster_Alleviation_Foundation.Models
{
    public class Volunteer
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }   

        [Required, EmailAddress]
        public string Email { get; set; }      

        [Required]
        public string Skills { get; set; }

        public string Availability { get; set; } 

        public DateTime RegisteredOn { get; set; } = DateTime.UtcNow;
    }
}

