using System.Threading.Tasks;
using System.Collections.Generic;
using NedSwiss.Core.DTOs;

namespace NedSwiss.Core.Interfaces
{
    public interface IClientService
    {
        Task<ClientPagedResultDto> GetClientsPagedAsync(int pageIndex, int pageSize, string search, string category);
        Task<ClientDto> GetClientByIdAsync(int id);
        Task AddClientAsync(ClientCreateDto dto);
        Task EditClientAsync(ClientEditDto dto);

        // Add this method for autocomplete
        Task<IEnumerable<ClientDto>> SearchClientsByNameAsync(string term);
    }
}
