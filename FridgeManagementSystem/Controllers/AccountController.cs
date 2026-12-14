using FridgeManagementSystem.Data;
using FridgeManagementSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Data;
using System.Security.Claims;

namespace FridgeManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDBContext _context;




        public AccountController(AppDBContext context)
        {
            _context = context;
        }

        public IActionResult login()
        {
            return View();
        }

        // POST: /Users/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if the user exists in the database
                var user = _context.GetUsers
                    .Where(u => u.Email == model.Email && u.Password == model.Password)
                    .FirstOrDefault();

                if (user != null)
                {
                    // Check the role of the user and redirect based on the role
                    if (user.Role == "Fault Technician")
                    {
                     //   HttpContext.Session.SetString("Username", user.Email);
                        return RedirectToAction("FaultTechnitianDashboard", "FridgeFaultModels");
                    }
                    else if (user.Role == "Admin")
                    {
                        return RedirectToAction("AdminDashboard", "Admin");
                    }
                    else if (user.Role == "Customer")
                    {
                        return RedirectToAction("CustomerDashboard", "CustomerModels"); // Redirect to customer dashboard
                    }
                    else
                    {
                        // If the role doesn't match any expected roles, handle it accordingly
                        ModelState.AddModelError(string.Empty, "Invalid role.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                }
            }
            HttpContext.Session.GetString("UserEmail"); // Set the user's email in session

            return View(model);
        }

        public IActionResult Logout()
        {
            // Clear the session or cookie for logging out
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


    }



}
    


    

