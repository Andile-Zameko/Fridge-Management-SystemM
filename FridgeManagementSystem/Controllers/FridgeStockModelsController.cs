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
    public class FridgeStockModelsController : Controller
    {
        private readonly AppDBContext _context;

        public FridgeStockModelsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: FridgeStockModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.FridgeStocks.ToListAsync());
        }

        // GET: FridgeStockModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeStockModel = await _context.FridgeStocks
                .FirstOrDefaultAsync(m => m.FridgeStockId == id);
            if (fridgeStockModel == null)
            {
                return NotFound();
            }

            return View(fridgeStockModel);
        }

        // GET: FridgeStockModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FridgeStockModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FridgeStockId,FridgeCondition,QtyOnHand,FridgeAvailability,CreatedById,CreatedOn,ModifiedById,ModifiedOn")] FridgeStockModel fridgeStockModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fridgeStockModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(fridgeStockModel);
        }

        // GET: FridgeStockModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeStockModel = await _context.FridgeStocks.FindAsync(id);
            if (fridgeStockModel == null)
            {
                return NotFound();
            }
            return View(fridgeStockModel);
        }

        // POST: FridgeStockModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  FridgeStockModel fridgeStockModel)
        {
            if (id != fridgeStockModel.FridgeStockId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fridgeStockModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FridgeStockModelExists(fridgeStockModel.FridgeStockId))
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
            return View(fridgeStockModel);
        }

        // GET: FridgeStockModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fridgeStockModel = await _context.FridgeStocks
                .FirstOrDefaultAsync(m => m.FridgeStockId == id);
            if (fridgeStockModel == null)
            {
                return NotFound();
            }

            return View(fridgeStockModel);
        }

        // POST: FridgeStockModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fridgeStockModel = await _context.FridgeStocks.FindAsync(id);
            if (fridgeStockModel != null)
            {
                _context.FridgeStocks.Remove(fridgeStockModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FridgeStockModelExists(int id)
        {
            return _context.FridgeStocks.Any(e => e.FridgeStockId == id);
        }
    }
}
