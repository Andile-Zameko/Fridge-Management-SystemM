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
    public class SuburbModelsController : Controller
    {
        private readonly AppDBContext _context;

        public SuburbModelsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: SuburbModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.Suburbs.ToListAsync());
        }

        // GET: SuburbModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var suburbModel = await _context.Suburbs
                .FirstOrDefaultAsync(m => m.SuburbId == id);
            if (suburbModel == null)
            {
                return NotFound();
            }

            return View(suburbModel);
        }

        // GET: SuburbModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SuburbModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SuburbId,CityId,CreatedById,CreatedOn,ModifiedById,ModifiedOn")] SuburbModel suburbModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(suburbModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(suburbModel);
        }

        // GET: SuburbModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var suburbModel = await _context.Suburbs.FindAsync(id);
            if (suburbModel == null)
            {
                return NotFound();
            }
            return View(suburbModel);
        }

        // POST: SuburbModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SuburbId,CityId,CreatedById,CreatedOn,ModifiedById,ModifiedOn")] SuburbModel suburbModel)
        {
            if (id != suburbModel.SuburbId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(suburbModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SuburbModelExists(suburbModel.SuburbId))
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
            return View(suburbModel);
        }

        // GET: SuburbModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var suburbModel = await _context.Suburbs
                .FirstOrDefaultAsync(m => m.SuburbId == id);
            if (suburbModel == null)
            {
                return NotFound();
            }

            return View(suburbModel);
        }

        // POST: SuburbModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var suburbModel = await _context.Suburbs.FindAsync(id);
            if (suburbModel != null)
            {
                _context.Suburbs.Remove(suburbModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SuburbModelExists(int id)
        {
            return _context.Suburbs.Any(e => e.SuburbId == id);
        }
    }
}
