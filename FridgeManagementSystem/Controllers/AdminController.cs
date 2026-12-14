using FridgeManagementSystem.Data;
using FridgeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FridgeManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDBContext _context;

        public AdminController(AppDBContext context)
        {
            _context = context;
        }
        //MANAGING CUSTOMER
        public async Task<IActionResult> CustomerIndex()
        {
            var customer = await _context.Customers.ToListAsync();
            return View(customer);
        }
         public IActionResult AdminDashboard()
        {
            return View();
        }
        public IActionResult NewCustomer()
        {
            return View();
        }

        public async Task<IActionResult> DetailsCustomer(int? id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
          
            return View(customer);
        }

        public IActionResult AddCustomer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCustomer(CustomerModel customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Admin successfully added!";
                return RedirectToAction(nameof(CustomerIndex));
            }

          
            return View(customer);
        }

        // GET: Customer/EditCustomer/5
        public async Task<IActionResult> EditCustomer(int? id)
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c=> c.CustomerId==id);

            return View(customer); //Pass the customer object to the view
        }

        // POST: Customer/EditCustomer/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCustomer(int id, CustomerModel customer)
        {
            //if (id != customer.CustomerId)
            //{
            //    return NotFound();
            //}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);  // Update the customer record
                    await _context.SaveChangesAsync();  // Save changes asynchronously
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(CustomerIndex));  // Redirect to Index after successful save
            }

            return View(customer);  // Return view with the model if validation fails
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
        public async Task<IActionResult> DeleteCustomer(int? id)
        {

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
          
            return View(customer);
        }

        [HttpPost, ActionName("DeleteCustomer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(CustomerIndex));
        }

        public bool CustomerModelExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }

        //MANAGING USERS %==-N08Y

        public async Task<IActionResult> UserIndex()
        {
            return View(await _context.GetUsers.ToListAsync());

        }
        // GET: Users/Details/5
        public async Task<IActionResult> UserDetails(int? id)
        {
           
            var users = await _context.GetUsers
                .FirstOrDefaultAsync(m => m.Id == id);
           
            return View(users);
        }

        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> CreateUser(Users users)
        {
            if (ModelState.IsValid)
            {
                _context.Add(users);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(UserIndex));
            }
            return View(users);
        }

        // GET: EmployeeModels/Edit/5
        public async Task<IActionResult> EditUser(int? id)
        {

            var users = await _context.GetUsers
                .FirstOrDefaultAsync(s => s.Id == id);
            return View(users);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(int id, Users users)
        {
            if (id != users.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(users);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GetUsersExists(users.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(UserIndex));
            }
            return View(users);
        }

        // GET: EmployeeModels/Delete/5
        public async Task<IActionResult> DeleteUser(int? id)
        {

            var users = await _context.GetUsers
                .FirstOrDefaultAsync(m => m.Id == id);
           
            return View(users);
        }

        // POST: EmployeeModels/Delete/5
        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(int id)
        {
            var users = await _context.GetUsers.FindAsync(id);
            if (users != null)
            {
                _context.GetUsers.Remove(users);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(UserIndex));
        }

        private bool GetUsersExists(int id)
        {
            return _context.GetUsers.Any(e => e.Id == id);
        }

        //MANAGE FRIDGES

        public async Task<IActionResult> FridgeIndex()
        {
            return View(await _context.Fridges.ToListAsync());
        }

        // GET: FridgeMaintenanceModels/Details/5
        public async Task<IActionResult> FridgeDetails(int? id)
        {
           
            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.Id == id);
            
            return View(fridge);
        }

        public IActionResult CreateFridge()
        {
            // Display form initially with no messages
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFridge(Fridge fridge)
        {
            if (ModelState.IsValid)
            {
                // Add the fridge fault to the databa1e
                _context.Add(fridge);
                await _context.SaveChangesAsync();
                // Success message using TempData to persist after redirect
                TempData["SuccessMessage"] = "Fridge fault successfully added!";
                return RedirectToAction(nameof(FridgeIndex)); // Redirect to Create to show success message
            }

            // If the model state is not valid, show error message
            ViewBag.ErrorMessage = "There was an error in your form submission. Please check your input.";
            return View(fridge); // Return the view with err*-7
        }
        public async Task<IActionResult> EditFridge(int? id)
        {
            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(fr => fr.Id == id);

            return View(fridge);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFridge(int id, Fridge fridge)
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
                return RedirectToAction(nameof(FridgeIndex));
            }
            return View(fridge);
        }
        public async Task<IActionResult> DeleteFridge(int? id)
        {
           
            var fridge = await _context.Fridges
                .FirstOrDefaultAsync(m => m.Id == id);
          
            return View(fridge);
        }

        [HttpPost, ActionName("DeleteFridge")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFridgeConfirmed(int id)
        {
            var fridge = await _context.Fridges.FindAsync(id);
            if (fridge != null)
            {
                _context.Fridges.Remove(fridge);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(FridgeIndex));
        }

        private bool FridgeExists(int id)
        {
            return _context.Fridges.Any(e => e.Id == id);
        }

		//MANAGE SUPPLIERS

		public async Task<IActionResult> SupplierIndex()
		{
			return View(await _context.Suppliers.ToListAsync());
		}

		// GET: FridgeMaintenanceModels/Details/5
		public async Task<IActionResult> SupplierDetails(int? id)
		{

			var suplier = await _context.Suppliers
				.FirstOrDefaultAsync(m => m.SupplierId == id);

			return View(suplier);
		}

		public IActionResult AddSupplier()
		{
			// Display form initially with no messages
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> AddSupplier(Supplier supplier)
		{
			if (ModelState.IsValid)
			{
				// Add the fridge fault to the databa1e
				_context.Add(supplier);
				await _context.SaveChangesAsync();
				// Success message using TempData to persist after redirect
				TempData["SuccessMessage"] = "Fridge fault successfully added!";
				return RedirectToAction(nameof(SupplierIndex)); // Redirect to Create to show success message
			}

			// If the model state is not valid, show error message
			ViewBag.ErrorMessage = "There was an error in your form submission. Please check your input.";
			return View(supplier); // Return the view with err*-7
		}
		public async Task<IActionResult> EditSupplier(int? id)
		{
			var supplier = await _context.Suppliers
				.FirstOrDefaultAsync(fr => fr.SupplierId == id);

			return View(supplier);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditSupplier(int id, Supplier supplier)
		{
			if (id != supplier.SupplierId)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				try
				{
					_context.Update(supplier);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!SupplierExists(supplier.SupplierId))
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}
				return RedirectToAction(nameof(SupplierIndex));
			}
			return View(supplier);
		}
		public async Task<IActionResult> DeleteSupplier(int? id)
		{

			var supplier = await _context.Suppliers
				.FirstOrDefaultAsync(m => m.SupplierId == id);

			return View(supplier);
		}

		[HttpPost, ActionName("DeleteSupplier")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteSupplierConfirmed(int? id )
		{
			var supplier = await _context.Suppliers.FindAsync(id);
			if (supplier != null)
			{
				_context.Suppliers.Remove(supplier);
			}

			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(SupplierIndex));
		}

		private bool SupplierExists(int id)
		{
			return _context.Suppliers.Any(e => e.SupplierId == id);
		}
	}
}
