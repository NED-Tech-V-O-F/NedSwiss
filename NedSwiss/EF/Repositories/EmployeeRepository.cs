using Microsoft.EntityFrameworkCore;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.EF.Data;

namespace NedSwiss.EF.Repositories
{
    public class EmployeeRepository : BaseRepository<Employee>, IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;
        public EmployeeRepository(ApplicationDbContext context) : base(context) { _context = context; }
        public async Task<Employee> GetByAppUserIdAsync(string id)
        => await _context.Employees.SingleOrDefaultAsync(t => t.ApplicationUserId == id);
    }
}
