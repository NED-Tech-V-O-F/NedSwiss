using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.Core.Models.ViewModels.Client;
using NedSwiss.EF.Services;
using System.Linq;
using System.Threading.Tasks;

namespace NedSwiss.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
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
        public async Task<IActionResult> DeleteClient(string id) // Renamed from taskId to id to match route value
        {
            if (IsAdmin() == false) // Re-check admin status or use [Authorize]
            {
                TempData["Message"] = "You are not authorized to perform this action.";
                TempData["MessageType"] = "alert-danger"; // For styling the alert
                return RedirectToAction(nameof(Index));
            }

            if (!int.TryParse(id, out var clientId))
            {
                TempData["Message"] = "Invalid Expense ID.";
                TempData["MessageType"] = "alert-danger";
                return RedirectToAction(nameof(Index));
            }


            var result = await _clientService.DeleteClientAsync(clientId);

            if (result)
            {
                TempData["Message"] = $"Client (ID: {id}) has been deleted successfully.";
                TempData["MessageType"] = "alert-success";
            }
            else
            {
                TempData["Message"] = $"Error: Could not delete Client (ID: {id}). It might not exist or an error occurred.";
                TempData["MessageType"] = "alert-danger";
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string search = "", string category = "")
        {
            // category is now the int value as string, or empty
            var result = await _clientService.GetClientsPagedAsync(page, pageSize, search, category);
            var vms = result.Clients.Select(c => new ClientViewModel
            {
                ClientId = c.Id.ToString(),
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
        public IActionResult AddClient()
        {
            return View(new ClientCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AddClient(ClientCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new ClientCreateDto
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
            await _clientService.AddClientAsync(dto);
            TempData["Message"] = "Client added successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditClient(string clientId)
        {
            if (!int.TryParse(clientId, out var id)) return NotFound();
            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null) return NotFound();

            var vm = new ClientEditViewModel
            {
                ClientId = client.Id.ToString(),
                Name = client.Name,
                Business = client.Business,
                Recommendation = client.Recommendation,
                Services = client.Services,
                Contact = client.Contact,
                Notes = client.Notes,
                Category = client.Category,
                Address = client.Address,
                ContactType = client.ContactType
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> EditClient(ClientEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!int.TryParse(model.ClientId, out var id)) return NotFound();

            var dto = new ClientEditDto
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
            await _clientService.EditClientAsync(dto);
            TempData["Message"] = "Client updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ViewClient(string clientId)
        {
            if (!int.TryParse(clientId, out var id)) return NotFound();
            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null) return NotFound();

            var vm = new ClientViewModel
            {
                ClientId = client.Id.ToString(),
                Name = client.Name,
                Business = client.Business,
                Recommendation = client.Recommendation,
                Services = client.Services,
                Contact = client.Contact,
                Notes = client.Notes,
                Category = client.Category,
                LastContact = client.LastContact,
                Address = client.Address,
                ContactType = client.ContactType
            };
            return View(vm);
        }
    }
}
