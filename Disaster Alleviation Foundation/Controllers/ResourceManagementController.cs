using System.Linq;
using System.Threading.Tasks;
using Disaster_Alleviation_Foundation.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Disaster_Alleviation_Foundation.Data; 

namespace Disaster_Alleviation_Foundation.Controllers
{
    public class ResourceManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResourceManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index(string status)
        {
            var donations = from d in _context.Donations
                            select d;

            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                donations = donations.Where(d => d.Status == status);
            }

            ViewData["SelectedStatus"] = status;
            return View(await donations.ToListAsync());
        }
    }
}
