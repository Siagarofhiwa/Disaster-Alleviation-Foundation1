using System.Linq;
using System.Threading.Tasks;
using Disaster_Alleviation_Foundation.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Disaster_Alleviation_Foundation.Data;

namespace Disaster_Alleviation_Foundation.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            
            var totalDonations = await _context.Donations.CountAsync();
            var pending = await _context.Donations.CountAsync(d => d.Status == "Pending");
            var received = await _context.Donations.CountAsync(d => d.Status == "Received");
            var distributed = await _context.Donations.CountAsync(d => d.Status == "Distributed");

            
            var totalVolunteers = await _context.Volunteers.CountAsync();

            ViewData["TotalDonations"] = totalDonations;
            ViewData["Pending"] = pending;
            ViewData["Received"] = received;
            ViewData["Distributed"] = distributed;
            ViewData["TotalVolunteers"] = totalVolunteers;

            return View();
        }
    }
}

