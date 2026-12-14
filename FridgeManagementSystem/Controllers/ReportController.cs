using FridgeManagementSystem.Data;
using FridgeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FridgeManagementSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDBContext _context;

        public ReportController(AppDBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult FaultReport()
        {
            // Get the current month and year
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Filter fridge faults for the current month
            var reportData = _context.FridgeFaults
                .Where(f => f.Date.Month == currentMonth && f.Date.Year == currentYear) // Filter by current month and year
                .Select(f => new FaultReport
                {
                    FaultDescription = f.FaultDescription,
                    FaultStatus = f.FaultStatus,
                    FridgeOb = f.FridgeOb,
                    Date = f.Date,
                })
                .ToList();

            // Pass the data to the view
            return View(reportData);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }
    }
}
