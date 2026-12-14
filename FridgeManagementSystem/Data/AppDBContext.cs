using FridgeManagementSystem.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;
using System.Transactions;
using System.Configuration;


namespace FridgeManagementSystem.Data
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) 
            : base(options)
        {

        }
     
        public DbSet<CityModel> Cities { get; set; }
        public DbSet<SuburbModel> Suburbs { get; set; }
        public DbSet<CustomerModel> Customers { get; set; }
        public DbSet<CustomerServiceModel> CustomersServices { get; set; }
        public DbSet<EmployeeModel> Employees { get; set; }
        public DbSet<FridgeAllocationModel> FridgeAllocations{ get; set; }
        public DbSet<FridgeFaultModel> FridgeFaults { get; set; }
        public DbSet<FridgeRequestModel> FridgeRequests { get; set; }
        public DbSet<FridgeServiceModel> FridgeServices{ get; set; }
        public DbSet<FridgeStockModel> FridgeStocks { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Fridge> Fridges { get; set; }
        public DbSet<Users> GetUsers { get; set; }
        public DbSet<Admin>Admins { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

    }
}
