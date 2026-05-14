using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitTrackPro.Models;

namespace FitTrackPro.Controllers
{
    public class WorkoutsController : Controller
    {
        private readonly FitTrackProContext _context;
        private const int PageSize = 10;

        public WorkoutsController(FitTrackProContext context)
        {
            _context = context;
        }

        // GET: Workouts
        public async Task<IActionResult> Index(string searchString, string sortOrder, int page = 1)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentSort"] = sortOrder;
            ViewData["DateSortParm"] = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
            ViewData["DurationSortParm"] = sortOrder == "Duration" ? "duration_desc" : "Duration";

            var workouts = _context.Workouts.Include(w => w.User).AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                workouts = workouts.Where(w => w.ExerciseName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "date_desc":
                    workouts = workouts.OrderByDescending(w => w.Date);
                    break;
                case "Duration":
                    workouts = workouts.OrderBy(w => w.Duration);
                    break;
                case "duration_desc":
                    workouts = workouts.OrderByDescending(w => w.Duration);
                    break;
                default:
                    workouts = workouts.OrderBy(w => w.Date);
                    break;
            }

            int totalItems = await workouts.CountAsync();
            var items = await workouts.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

            ViewData["TotalPages"] = (int)Math.Ceiling(totalItems / (double)PageSize);
            ViewData["CurrentPage"] = page;

            return View(items);
        }

        // ...existing CRUD actions (Create, Edit, Details, Delete) would go here...
    }
}
