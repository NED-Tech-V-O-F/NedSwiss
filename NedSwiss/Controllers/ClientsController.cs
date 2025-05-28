using Microsoft.AspNetCore.Mvc;
using NedSwiss.Core.DTOs;
using NedSwiss.Core.Enums;
using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models.ViewModels.Client;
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
                ContactType = client.ContactType
            };
            return View(vm);
        }
    }
}
