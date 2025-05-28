using NedSwiss.Core.DTOs;

namespace NedSwiss.Core.Interfaces
{
    public interface ICompanyDataService
    {
        Task<CompanyDataSnapshotDto> GetCompanyDataSnapshotAsync();
    }
}
