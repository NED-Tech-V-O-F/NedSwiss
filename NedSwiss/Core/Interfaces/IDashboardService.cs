using System.Threading.Tasks;
using NedSwiss.Core.DTOs;

namespace NedSwiss.Core.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardDataAsync();
    }
}
