using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repository
{
    public class EmployeeService : IRepository
    {
        public readonly AppDb _context;
        public EmployeeService(AppDb context)
        {
            _context = context;
        }
        public async Task<bool> Authenticate(Admin data)
        {
            var res = await (from e in _context.Admin select e).AnyAsync(x => x.Email == data.Email && x.Password == data.Password);
            return res;
        }
        public async Task<bool> AddEmployee(Employee newEmployee)
        {
            await _context.Employee.AddAsync(newEmployee);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task RegisterAdmin(Admin data)
        {
            await _context.Admin.AddAsync(data);

            await _context.SaveChangesAsync();
        }
        public async Task<Employee> GetDetails(int id)
        {
            var res = await (from e in _context.Employee select e).FirstOrDefaultAsync(x => x.Id == id);
            return res;
        }
        public async Task<List<Employee>> GetEmployees()
        {
            var res = await (from e in _context.Employee select e).ToListAsync();
            return res;
        }
    }
}
