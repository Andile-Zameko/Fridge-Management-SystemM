using FridgeManagementSystem.Data;
using FridgeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FridgeManagementSystem.Controllers
{
    public class AppointmentController : Controller
    {
       
        private readonly AppDBContext _context;

        public AppointmentController(AppDBContext context)
        {
            _context = context;

        }


        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
            .Include(a => a.FridgeOb)   // Include related data
             .Include(a => a.CustomerA)   // Include related customer
                .ToListAsync();

            if (appointments == null || !appointments.Any())
            {
                // If no appointments, return an empty view or a message
                return View(new List<Appointment>());
            }
            return View(appointments);
        }

      
        public async Task<IActionResult> Details(int? id)
        {
          
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(m => m.AppointmentId == id);
         
            return View(appointment);
        }
        [HttpGet]
        public async Task <IActionResult> AddAppointment()
        {
             // Fetch all fridges for the dropdown (from the FridgeOb table)
            var fridges = await _context.Fridges.ToListAsync();

            // Fetch all customers (or any other related entity) for the dropdown (from the Customer table)
            var customers = await _context.Customers.ToListAsync();  // Replace Customers with the relevant table

            // Populate ViewBag.Fridges for the fridge dropdown
            ViewBag.Fridges = fridges.Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),  // Fridge Id
                Text = f.FridgeNo          // Fridge serial number or model
            }).ToList();

            // Populate ViewBag.Customers for the customer dropdown
            ViewBag.Customers = customers.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),  // Customer Id
                Text = c.CustomerAddress
            }).ToList();
            //var customer = await _context.Customers.ToListAsync();
            //ViewBag.Customers = customer.Select(a => new SelectListItem
            //{
            //    Value = a.CustomerId.ToString(),  // Customer Id
            //    Text =a.CustomerAddress
            //}).ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAppointment(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
               
                // Add the fridge fault to the databa1e
                _context.Add(appointment);
                await _context.SaveChangesAsync();
                var fridgeFaultModels = await _context.FridgeFaults.ToListAsync();
                // Success message using TempData to persist after redirect
                TempData["SuccessMessage"] = "Fridge fault successfully added!";
                return RedirectToAction(nameof(Index)); // Redirect to Create to show success message
            }

            
            var fridges = await _context.Fridges.ToListAsync();

            
            var customers = await _context.Customers.ToListAsync();  // Replace Customers with the relevant table

            // Populate ViewBag.Fridges for the fridge dropdown
            ViewBag.Fridges = fridges.Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),  // Fridge Id
                Text = f.FridgeNo          // Fridge serial number or model
            }).ToList();

            // Populate ViewBag.Customers for the customer dropdown
            ViewBag.Customers = customers.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),  // Customer Id
                Text =   c.CustomerAddress           // Customer name or other display field
            }).ToList();

            //ViewBag.Customers = customers.Select(a => new SelectListItem
            //{
            //    Value = a.CustomerId.ToString(),  // Customer Id
            //    Text = a.CustomerAddress
            //}).ToList();

            return View(appointment); // Return the view with err*-7
        }


        public async Task<IActionResult> Edit(int? id)
        {

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(A => A.AppointmentId == id);
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  Appointment appointment)
        {
            if (id != appointment.AppointmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(appointment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AppointmentExists(appointment.AppointmentId))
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
            return View(appointment);
        }
        public async Task<IActionResult> Delete(int? id)
        {
           
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(m => m.AppointmentId == id);
            
            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AppointmentExists(int id)
        {
            return _context.Appointments.Any(e => e.AppointmentId == id);
        }
    }
}
    

