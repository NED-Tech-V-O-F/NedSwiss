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
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> DeleteSupplierAsync(int clientId) // deletedByUserName for auditing (optional)
        {
            var client = await _unitOfWork.Suppliers.GetByIdAsync(clientId);
            if (client == null)
            {
                return false; // Task not found
            }


            await _unitOfWork.Suppliers.DeleteAsync(client); // Mark as updated for soft delete
            await _unitOfWork.CompleteAsync();
            return true;


        }

        public async Task<SupplierPagedResultDto> GetSuppliersPagedAsync(int pageIndex, int pageSize, string search, string category)
        {
            // Use repository to get IQueryable
            var query = _unitOfWork.Suppliers.GetQueryable(null);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.Name.Contains(search));

            if (!string.IsNullOrWhiteSpace(category) && int.TryParse(category, out var catInt))
                query = query.Where(c => (int)c.Category == catInt);

            var total = await query.CountAsync();
            var clients = await query
                .OrderByDescending(c => c.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new SupplierDto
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

            return new SupplierPagedResultDto
            {
                Suppliers = clients,
                TotalCount = total,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public async Task<SupplierDto> GetSupplierByIdAsync(int id)
        {
            var client = await _unitOfWork.Suppliers.GetByIdAsync(id);
            if (client == null) return null;
            return new SupplierDto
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

        public async System.Threading.Tasks.Task AddSupplierAsync(SupplierCreateDto dto)
        {
            var client = new Supplier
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
            await _unitOfWork.Suppliers.AddAsync(client);
            await _unitOfWork.CompleteAsync();
        }

        public async System.Threading.Tasks.Task EditSupplierAsync(SupplierEditDto dto)
        {
            var client = await _unitOfWork.Suppliers.GetByIdAsync(dto.Id);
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
            _unitOfWork.Suppliers.Update(client);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<SupplierDto>> SearchSuppliersByNameAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return new List<SupplierDto>();

            var query = _unitOfWork.Suppliers.GetQueryable(null)
                .Where(c => c.Name.Contains(term));

            var clients = await query
                .OrderBy(c => c.Name)
                .Take(10)
                .Select(c => new SupplierDto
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
