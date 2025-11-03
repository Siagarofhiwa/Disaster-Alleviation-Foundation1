using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Disaster_Alleviation_Foundation.Models
{
    public class ApplicationUser : IdentityUser
    {

        [Required] 
        public string FullName { get; set; }
        public string Role { get; set; }
    }
}
