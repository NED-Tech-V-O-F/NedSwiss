using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;

namespace NedSwiss.EF.Services
{
    public class ClientService : IClientService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> DeleteClientAsync(int clientId) // deletedByUserName for auditing (optional)
        {
            var client = await _unitOfWork.Clients.GetByIdAsync(clientId);
            if (client == null)
            {
                return false; // Task not found
            }


            await _unitOfWork.Clients.DeleteAsync(client); // Mark as updated for soft delete
            await _unitOfWork.CompleteAsync();
            return true;


        }

        public async Task<ClientPagedResultDto> GetClientsPagedAsync(int pageIndex, int pageSize, string search, string category)
        {
            // Use repository to get IQueryable
            var query = _unitOfWork.Clients.GetQueryable(null);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.Name.Contains(search));

            if (!string.IsNullOrWhiteSpace(category) && int.TryParse(category, out var catInt))
                query = query.Where(c => (int)c.Category == catInt);

            var total = await query.CountAsync();
            var clients = await query
                .OrderByDescending(c => c.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ClientDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Business = c.Business,
                    Recommendation = c.Recommendation,
                    Services = c.Services,
                    Contact = c.Contact,
                    Notes = c.Notes,
                    Category = c.Category,
                    LastContact = c.LastContact,
                    ContactType = c.ContactType
                })
                .OrderByDescending(c=>c.Id)
                .ToListAsync();

            return new ClientPagedResultDto
            {
                Clients = clients,
                TotalCount = total,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public async Task<ClientDto> GetClientByIdAsync(int id)
        {
            var client = await _unitOfWork.Clients.GetByIdAsync(id);
            if (client == null) return null;
            return new ClientDto
            {
                Id = client.Id,
                Name = client.Name,
                Business = client.Business,
                Recommendation = client.Recommendation,
                Services = client.Services,
                Contact = client.Contact,
                Notes = client.Notes,
                Category = client.Category,
                LastContact = client.LastContact,
                ContactType = client.ContactType,
                Address = client.Address

            };
        }

        public async System.Threading.Tasks.Task AddClientAsync(ClientCreateDto dto)
        {
            var client = new Client
            {
                Name = dto.Name,
                Business = dto.Business,
                Recommendation = dto.Recommendation,
                Services = dto.Services,
                Contact = dto.Contact,
                Notes = dto.Notes,
                Category = dto.Category,
                LastContact = "",
                ContactType = dto.ContactType,
                Address = dto.Address,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Clients.AddAsync(client);
            await _unitOfWork.CompleteAsync();
        }

        public async System.Threading.Tasks.Task EditClientAsync(ClientEditDto dto)
        {
            var client = await _unitOfWork.Clients.GetByIdAsync(dto.Id);
            if (client == null) return;
            client.Name = dto.Name;
            client.Business = dto.Business;
            client.Recommendation = dto.Recommendation;
            client.Services = dto.Services;
            client.Contact = dto.Contact;
            client.Notes = dto.Notes;
            client.Category = dto.Category;
            client.ContactType = dto.ContactType;
            client.Address = dto.Address;
            _unitOfWork.Clients.Update(client);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<ClientDto>> SearchClientsByNameAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new List<ClientDto>();

            var query = _unitOfWork.Clients.GetQueryable(null)
                .Where(c => c.Name.Contains(term));

            var clients = await query
                .OrderBy(c => c.Name)
                .Take(10)
                .Select(c => new ClientDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Contact = c.Contact
                })
                .ToListAsync();

            return clients;
        }
    }
}
