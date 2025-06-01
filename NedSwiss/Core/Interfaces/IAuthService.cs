using System.Threading.Tasks;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Models.ViewModels.Account;

namespace NedSwiss.Core.Interfaces
{
    public interface IAuthService
    {
        Task<AuthDTO> LoginAsync(LoginDto loginDto);
        Task<AuthDTO> RegisterEmployeeAsync(string name, string position, string department, string email, string password, string phone, string Address, string motes);
        Task<bool> DeleteEmployeeAsync(int employeeId);// deletedByUserName for auditing (optional)

    }
}
