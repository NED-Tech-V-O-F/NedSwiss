using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.Core.Models.ViewModels.Supplier;
using NedSwiss.EF.Services;
using System.Linq;
using System.Threading.Tasks;

namespace NedSwiss.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }
        // Helper to check admin role from session
        private bool IsAdmin()
        {
            var roles = HttpContext.Session.GetString("employee_roles") ?? "";
            return roles.Split(',', StringSplitOptions.RemoveEmptyEntries).Contains("Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // [Authorize(Roles = "Admin")] // Ensure only admins can delete
        public async Task<IActionResult> DeleteSupplier(string id) // Renamed from taskId to id to match route value
        {
            if (IsAdmin() == false) // Re-check admin status or use [Authorize]
            {
                TempData["Message"] = "You are not authorized to perform this action.";
                TempData["MessageType"] = "alert-danger"; // For styling the alert
                return RedirectToAction(nameof(Index));
            }

            if (!int.TryParse(id, out var supplierId))
            {
                TempData["Message"] = "Invalid Expense ID.";
                TempData["MessageType"] = "alert-danger";
                return RedirectToAction(nameof(Index));
            }


            var result = await _supplierService.DeleteSupplierAsync(supplierId);

            if (result)
            {
                TempData["Message"] = $"Supplier (ID: {id}) has been deleted successfully.";
                TempData["MessageType"] = "alert-success";
            }
            else
            {
                TempData["Message"] = $"Error: Could not delete Supplier (ID: {id}). It might not exist or an error occurred.";
                TempData["MessageType"] = "alert-danger";
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string search = "", string category = "")
        {
            // category is now the int value as string, or empty
            var result = await _supplierService.GetSuppliersPagedAsync(page, pageSize, search, category);
            var vms = result.Suppliers.Select(c => new SupplierViewModel
            {
                SupplierId = c.Id.ToString(),
                Name = c.Name,
                Business = c.Business,
                Recommendation = c.Recommendation,
                Services = c.Services,
                Contact = c.Contact,
                Notes = c.Notes,
                Category = c.Category,
                LastContact = c.LastContact,
                ContactType = c.ContactType
            }).ToList();

            ViewBag.TotalCount = result.TotalCount;
            ViewBag.PageIndex = result.PageIndex;
            ViewBag.PageSize = result.PageSize;
            ViewBag.Search = search;
            ViewBag.Category = category; // now int as string
            return View(vms);
        }

        [HttpGet]
        public IActionResult AddSupplier()
        {
            return View(new SupplierCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplier(SupplierCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new SupplierCreateDto
            {
                Name = model.Name,
                Business = model.Business,
                Recommendation = model.Recommendation,
                Services = model.Services,
                Contact = model.Contact,
                Notes = model.Notes,
                Category = model.Category,
                Address = model.Address,
                ContactType = model.ContactType
            };
            await _supplierService.AddSupplierAsync(dto);
            TempData["Message"] = "Supplier added successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditSupplier(string supplierId)
        {
            if (!int.TryParse(supplierId, out var id)) return NotFound();
            var supplier = await _supplierService.GetSupplierByIdAsync(id);
            if (supplier == null) return NotFound();

            var vm = new SupplierEditViewModel
            {
                SupplierId = supplier.Id.ToString(),
                Name = supplier.Name,
                Business = supplier.Business,
                Recommendation = supplier.Recommendation,
                Services = supplier.Services,
                Contact = supplier.Contact,
                Notes = supplier.Notes,
                Category = supplier.Category,
                Address = supplier.Address,
                ContactType = supplier.ContactType
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> EditSupplier(SupplierEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!int.TryParse(model.SupplierId, out var id)) return NotFound();

            var dto = new SupplierEditDto
            {
                Id = id,
                Name = model.Name,
                Business = model.Business,
                Recommendation = model.Recommendation,
                Services = model.Services,
                Contact = model.Contact,
                Notes = model.Notes,
                Category = model.Category,
                Address = model.Address,
                ContactType = model.ContactType
            };
            await _supplierService.EditSupplierAsync(dto);
            TempData["Message"] = "Supplier updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ViewSupplier(string supplierId)
        {
            if (!int.TryParse(supplierId, out var id)) return NotFound();
            var supplier = await _supplierService.GetSupplierByIdAsync(id);
            if (supplier == null) return NotFound();

            var vm = new SupplierViewModel
            {
                SupplierId = supplier.Id.ToString(),
                Name = supplier.Name,
                Business = supplier.Business,
                Recommendation = supplier.Recommendation,
                Services = supplier.Services,
                Contact = supplier.Contact,
                Notes = supplier.Notes,
                Category = supplier.Category,
                LastContact = supplier.LastContact,
                Address = supplier.Address,
                ContactType = supplier.ContactType
            };
            return View(vm);
        }
    }
}
