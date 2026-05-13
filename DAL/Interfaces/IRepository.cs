using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IRepository
    {
        public Task<bool> Authenticate(Admin admin);
        public Task<bool> AddEmployee(Employee newEmployee);
        Task RegisterAdmin(Admin data);
        public Task<Employee> GetDetails(int id);
        public Task<List<Employee>> GetEmployees();
    }
}
