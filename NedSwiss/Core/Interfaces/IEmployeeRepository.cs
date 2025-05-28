using NedSwiss.Core.Models;

namespace NedSwiss.Core.Interfaces
{
    public interface IEmployeeRepository : IBaseRepository<Employee>
    {
        Task<Employee> GetByAppUserIdAsync(string id);

    }
}
