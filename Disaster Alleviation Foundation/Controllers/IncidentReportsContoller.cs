using Disaster_Alleviation_Foundation.Data;
using Disaster_Alleviation_Foundation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Disaster_Alleviation_Foundation.Data;
using Disaster_Alleviation_Foundation.Models;

namespace Disaster_Alleviation_Foundation.Controllers
{
    [Authorize]
    public class IncidentReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public IncidentReportsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db; _userManager = userManager;
        }

        
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var list = await _db.IncidentReports.Include(i => i.ReportedBy).OrderByDescending(i => i.DateReported).ToListAsync();
            return View(list);
        }

        
        public IActionResult Create() => View();

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IncidentReport model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.GetUserAsync(User);
            model.ReportedByUserId = user?.Id;
            model.DateReported = DateTime.UtcNow;
            _db.IncidentReports.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _db.IncidentReports.Include(i => i.ReportedBy).FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

       
    }
}

