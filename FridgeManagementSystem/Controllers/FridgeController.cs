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
    public class FridgeController : Controller
    {
        private readonly AppDBContext _context;

        public FridgeController(AppDBContext context)
        {
            _context = context;
        }

        // GET: Fridge
        public async Task<IActionResult> Index()
        {
            return View(await _context.Fridges.ToListAsync());
        }

        // GET: FridgeMaintenanceModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fridge == null)
            {
                return NotFound();
            }

            return View(fridge);
        }

        public IActionResult Create()
        {
            // Display form initially with no messages
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FridgeNo,FridgeName")] Fridge fridge)
        {
            if (ModelState.IsValid)
            {
                // Add the fridge fault to the databa1e
                _context.Add(fridge);
                await _context.SaveChangesAsync();
                // Success message using TempData to persist after redirect
                TempData["SuccessMessage"] = "Fridge fault successfully added!";
                return RedirectToAction(nameof(Index)); // Redirect to Create to show success message
            }

            // If the model state is not valid, show error message
            ViewBag.ErrorMessage = "There was an error in your form submission. Please check your input.";
            return View(fridge); // Return the view with err*-7
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridge = await _context.Fridges.FindAsync(id);
            if (fridge == null)
            {
                return NotFound();
            }
            return View(fridge);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FridgeNo,FridgeName")] Fridge fridge)
        {
            if (id != fridge.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fridge);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FridgeExists(fridge.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(fridge);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fridge == null)
            {
                return NotFound();
            }

            return View(fridge);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fridge = await _context.Fridges.FindAsync(id);
            if (fridge != null)
            {
                _context.Fridges.Remove(fridge);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FridgeExists(int id)
        {
            return _context.Fridges.Any(e => e.Id == id);
        }
    }
}