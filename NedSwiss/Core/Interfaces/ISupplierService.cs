using System.Threading.Tasks;
using System.Collections.Generic;
using NedSwiss.Core.DTOs;

namespace NedSwiss.Core.Interfaces
{
    public interface ISupplierService
    {
        Task<bool> DeleteSupplierAsync(int clientId); // deletedByUserName for auditing (optional)

        Task<SupplierPagedResultDto> GetSuppliersPagedAsync(int pageIndex, int pageSize, string search, string category);
        Task<SupplierDto> GetSupplierByIdAsync(int id);
        Task AddSupplierAsync(SupplierCreateDto dto);
        Task EditSupplierAsync(SupplierEditDto dto);

        // Add this method for autocomplete
        Task<IEnumerable<SupplierDto>> SearchSuppliersByNameAsync(string term);
    }
   
}
