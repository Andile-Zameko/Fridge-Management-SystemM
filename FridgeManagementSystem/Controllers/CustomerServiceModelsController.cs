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
    public class CustomerServiceModelsController : Controller
    {
        private readonly AppDBContext _context;

        public CustomerServiceModelsController(AppDBContext context)
        {
            _context = context;
        }

        // GET: CustomerServiceModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.CustomersServices.ToListAsync());
        }

        // GET: CustomerServiceModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerServiceModel = await _context.CustomersServices
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customerServiceModel == null)
            {
                return NotFound();
            }

            return View(customerServiceModel);
        }

        // GET: CustomerServiceModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CustomerServiceModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,name,surname,email,CreatedById,CreatedOn,ModifiedById,ModifiedOn")] CustomerServiceModel customerServiceModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customerServiceModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customerServiceModel);
        }

        // GET: CustomerServiceModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerServiceModel = await _context.CustomersServices.FindAsync(id);
            if (customerServiceModel == null)
            {
                return NotFound();
            }
            return View(customerServiceModel);
        }

        // POST: CustomerServiceModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,name,surname,email,CreatedById,CreatedOn,ModifiedById,ModifiedOn")] CustomerServiceModel customerServiceModel)
        {
            if (id != customerServiceModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customerServiceModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerServiceModelExists(customerServiceModel.Id))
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
            return View(customerServiceModel);
        }

        // GET: CustomerServiceModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customerServiceModel = await _context.CustomersServices
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customerServiceModel == null)
            {
                return NotFound();
            }

            return View(customerServiceModel);
        }

        // POST: CustomerServiceModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customerServiceModel = await _context.CustomersServices.FindAsync(id);
            if (customerServiceModel != null)
            {
                _context.CustomersServices.Remove(customerServiceModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerServiceModelExists(int id)
        {
            return _context.CustomersServices.Any(e => e.Id == id);
        }
    }
}
