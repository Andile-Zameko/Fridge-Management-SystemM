using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FridgeManagementSystem.Data;
using FridgeManagementSystem.Models;
using static FridgeManagementSystem.Models.FridgeRequestModel;

namespace FridgeManagementSystem.Controllers
{
    public class FridgeRequestModelsController : Controller
    {
        private readonly AppDBContext _context;

        public FridgeRequestModelsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: FridgeRequestModels
        public async Task<IActionResult> Index()
        {
            var fridgeRequests = await _context.FridgeRequests
                .Include(c => c.Customer)  // Include the fridge related to each fault
                .ToListAsync();
            return View(fridgeRequests);
        }

        // GET: FridgeRequestModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeRequestModel = await _context.FridgeRequests
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fridgeRequestModel == null)
            {
                return NotFound();
            }

            return View(fridgeRequestModel);
        }

        // GET: FridgeRequestModels/Create
        public IActionResult Create()
        {
            var customers = _context.Customers
                .Select(c => new { c.CustomerId, c.BusinessName }) // Assuming CustomerName exists
                .ToList();

            ViewBag.Customers = new SelectList(customers, "CustomerId", "BusinessName");
            return View();
        }


        // POST: FridgeRequestModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FridgeRequestModel fridgeRequest)
        {
            if (ModelState.IsValid)
            {
                // The foreign key 'CustomerId' is used here, and EF will handle linking it to the Customer entity
                _context.FridgeRequests.Add(fridgeRequest);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            // If ModelState is invalid, repopulate the dropdown and return the view
            var customers = _context.Customers
                .Select(c => new { c.CustomerId, c.BusinessName })
                .ToList();
            ViewBag.Customers = new SelectList(customers, "CustomerId", "BusinessName");

            return View(fridgeRequest);
        }



        // GET: FridgeRequestModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeRequestModel = await _context.FridgeRequests.FindAsync(id);
            if (fridgeRequestModel == null)
            {
                return NotFound();
            }

            var customers = await _context.Customers.ToListAsync();
            ViewBag.Customers = customers.Select(f => new SelectListItem
            {
                Value = f.CustomerId.ToString(),  // Fridge Id
                Text = f.BusinessName          // Display the customers busuness name
            });

            return View(fridgeRequestModel);
        }

        // POST: FridgeRequestModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FridgeStatus,Reason")] FridgeRequestModel fridgeRequestModel)
        {
            if (id != fridgeRequestModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fridgeRequestModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FridgeRequestModelExists(fridgeRequestModel.Id))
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
            return View(fridgeRequestModel);
        }

        // GET: FridgeRequestModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeRequestModel = await _context.FridgeRequests
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fridgeRequestModel == null)
            {
                return NotFound();
            }

            return View(fridgeRequestModel);
        }

        // POST: FridgeRequestModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fridgeRequestModel = await _context.FridgeRequests.FindAsync(id);
            if (fridgeRequestModel != null)
            {
                _context.FridgeRequests.Remove(fridgeRequestModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FridgeRequestModelExists(int id)
        {
            return _context.FridgeRequests.Any(e => e.Id == id);
        }
    }
}
