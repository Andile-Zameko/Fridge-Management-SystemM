using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FridgeManagementSystem.Data;
using FridgeManagementSystem.Models;

namespace FridgeManagementSystem.Controllers
{
    public class FridgeFaultModelsController : Controller
    {
        private readonly AppDBContext _context;

        public FridgeFaultModelsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: FridgeFaultModels/Index
        public async Task<IActionResult> Index()
        {
            // Fetch all FridgeFaults including the related Fridge information
            var fridgeFaults = await _context.FridgeFaults
                .Include(f => f.FridgeOb)  // Include the fridge related to each fault
                .ToListAsync();

            return View(fridgeFaults); // Pass the list of FridgeFaultModel to the view
        }
		public async Task<IActionResult> Details(int? id)
		{

			var fridgeFaults = await _context.FridgeFaults
				.FirstOrDefaultAsync(m => m.FridgeFaultId == id);

			return View(fridgeFaults);
		}

		public IActionResult FaultTechnitianDashboard()
        {

            return View("FaultTechnitianDashboard");
        }

        // GET: FridgeFaultModels/AddFault
        [HttpGet]
        public async Task<IActionResult> AddFault()
        {
            // Fetch all fridges for dropdown
            var fridges = await _context.Fridges.ToListAsync();
            ViewBag.Fridges = fridges.Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),  // Fridge Id
                Text = f.FridgeNo          // Display the fridge serial number
            });

            return View();
        }

        // POST: FridgeFaultModels/AddFault
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFault(FridgeFaultModel fridgeFaultModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    fridgeFaultModel.Date = DateTime.Now; // Set the current date

                    // Add the fridge fault to the database
                    _context.FridgeFaults.Add(fridgeFaultModel);
                    await _context.SaveChangesAsync();

                    // Display success message using TempData
                    TempData["SuccessMessage"] = "Fault created successfully.";

                    // Redirect to the Index page
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error creating fault: {ex.Message}";
                }
            }

            // Re-populate fridges dropdown in case of errors
            var fridges = await _context.Fridges.ToListAsync();
            ViewBag.Fridges = fridges.Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),
                Text = f.FridgeNo
            });

            return View(fridgeFaultModel);  // Return view with errors
        }
        public async Task<IActionResult> ListFaults()
        {
            var fridgeFaults = await _context.FridgeFaults
                .Include(f => f.FridgeOb) // Eagerly load the FridgeOb navigation property
                .ToListAsync();
            return View(fridgeFaults);
        }
        // method fot updating status 
        public async Task<IActionResult> UpdateStatus()
        {
            var fridgeFaultModel = await _context.FridgeFaults
                  .Include(f => f.FridgeOb) // Eagerly load the FridgeOb navigation property
                  .ToListAsync();

            return View(fridgeFaultModel);
        }
        public async Task<IActionResult> TrackFault()
        {
            var fridgeFaults = await _context.FridgeFaults
               .Include(f => f.FridgeOb) // Eagerly load the FridgeOb navigation property
               .ToListAsync();
            return View(fridgeFaults);

        }
        // updates faults
        public async Task<IActionResult> Edit(int? id)
        {
            var fridgeFault = await _context.FridgeFaults
                .Include(f => f.FridgeOb) // Ensure FridgeOb is loaded
                .FirstOrDefaultAsync(f => f.FridgeFaultId == id);


            return View(fridgeFault);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FridgeFaultModel fridgeFaultModel)
        {
            //if (id != fridgeFaultModel.FridgeFaultId)
            //{
            //    return NotFound();
            //}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fridgeFaultModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FridgeFaultModelExists(fridgeFaultModel.FridgeFaultId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(UpdateStatus));
            }
            ViewBag.Fridge = fridgeFaultModel.FridgeOb.FridgeNo;
            return View(fridgeFaultModel);
        }
        // DELETE faults 
        public async Task<IActionResult> Delete(int? id)
        {
           
            var fridgeFault = await _context.FridgeFaults
                .FirstOrDefaultAsync(m => m.FridgeFaultId == id);
          

            return View(fridgeFault);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fridgeFault = await _context.FridgeFaults.FindAsync(id);
            if (fridgeFault != null)
            {
                _context.FridgeFaults.Remove(fridgeFault);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FridgeFaultModelExists(int id)
        {
            return _context.FridgeFaults.Any(e => e.FridgeFaultId == id);
        }

        // Other actions (Details, Edit, Delete, etc.)...
    }
}
