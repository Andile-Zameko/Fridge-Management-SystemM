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
    public class FridgeAllocationModelsController : Controller
    {
        private readonly AppDBContext _context;

        public FridgeAllocationModelsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: FridgeAllocationModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.FridgeAllocations.ToListAsync());
        }

        // GET: FridgeAllocationModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeAllocationModel = await _context.FridgeAllocations
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fridgeAllocationModel == null)
            {
                return NotFound();
            }

            return View(fridgeAllocationModel);
        }

        // GET: FridgeAllocationModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FridgeAllocationModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ServiceDate,CreatedById,CreatedOn,ModifiedById,ModifiedOn")] FridgeAllocationModel fridgeAllocationModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fridgeAllocationModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(fridgeAllocationModel);
        }

        // GET: FridgeAllocationModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeAllocationModel = await _context.FridgeAllocations.FindAsync(id);
            if (fridgeAllocationModel == null)
            {
                return NotFound();
            }
            return View(fridgeAllocationModel);
        }

        // POST: FridgeAllocationModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ServiceDate,CreatedById,CreatedOn,ModifiedById,ModifiedOn")] FridgeAllocationModel fridgeAllocationModel)
        {
            if (id != fridgeAllocationModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fridgeAllocationModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FridgeAllocationModelExists(fridgeAllocationModel.Id))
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
            return View(fridgeAllocationModel);
        }

        // GET: FridgeAllocationModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeAllocationModel = await _context.FridgeAllocations
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fridgeAllocationModel == null)
            {
                return NotFound();
            }

            return View(fridgeAllocationModel);
        }

        // POST: FridgeAllocationModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fridgeAllocationModel = await _context.FridgeAllocations.FindAsync(id);
            if (fridgeAllocationModel != null)
            {
                _context.FridgeAllocations.Remove(fridgeAllocationModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FridgeAllocationModelExists(int id)
        {
            return _context.FridgeAllocations.Any(e => e.Id == id);
        }
    }
}
